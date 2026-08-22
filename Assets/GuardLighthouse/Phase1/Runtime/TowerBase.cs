using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GuardLighthouse.Phase1
{
    public sealed class TowerBase : MonoBehaviour
    {
        [SerializeField] private TowerData towerData;
        [SerializeField, Min(1)] private int currentLevel = 1;
        [SerializeField, Min(0)] private int totalInvested;

        private readonly List<TowerData> evolutionCandidates = new List<TowerData>();
        private BuildSpot ownerSpot;
        private bool initialized;
        private bool warnedAboutAttackAdapter;

        public TowerData Data { get { return towerData; } }
        public int CurrentLevel { get { return currentLevel; } }
        public int TotalInvested { get { return totalInvested; } }
        public IReadOnlyList<TowerData> EvolutionCandidates { get { return evolutionCandidates; } }
        public bool IsAtBottleneck
        {
            get
            {
                return towerData != null &&
                       towerData.Stage == TowerStage.Basic &&
                       currentLevel >= towerData.MaxDirectUpgradeLevel;
            }
        }

        private void OnEnable()
        {
            TryRegister();
        }

        private void Start()
        {
            if (!initialized && towerData != null)
            {
                ownerSpot = GetComponentInParent<BuildSpot>();
                currentLevel = Mathf.Max(currentLevel, towerData.StartingLevel);
                if (totalInvested <= 0)
                {
                    totalInvested = towerData.BuildCost;
                }
                initialized = true;
            }

            TryRegister();
            ApplyAttackStats();
            EnsureEvolutionCandidates();
        }

        private void OnDisable()
        {
            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.Unregister(this);
            }
        }

        private void OnMouseDown()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (TowerActionUI.Instance != null)
            {
                TowerActionUI.Instance.OpenMenu(this);
            }
        }

        public void ConfigureDefinition(TowerData data)
        {
            towerData = data;
            if (data != null)
            {
                currentLevel = data.StartingLevel;
                totalInvested = data.BuildCost;
            }
        }

        public void Initialize(TowerData data)
        {
            Initialize(data, GetComponentInParent<BuildSpot>(), data == null ? 0 : data.BuildCost);
        }

        public void Initialize(TowerData data, BuildSpot spot, int investedGold)
        {
            towerData = data;
            ownerSpot = spot;
            currentLevel = data == null ? 1 : data.StartingLevel;
            totalInvested = Mathf.Max(0, investedGold);
            evolutionCandidates.Clear();
            initialized = true;

            TryRegister();
            ApplyAttackStats();
            EnsureEvolutionCandidates();

            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.NotifyTowerChanged();
            }
        }

        public bool TryUpgrade()
        {
            if (towerData == null || currentLevel >= towerData.MaxDirectUpgradeLevel)
            {
                return false;
            }

            if (!Phase1EconomyBridge.TrySpend(towerData.UpgradeCost))
            {
                Debug.LogWarning("[Phase 1] Not enough gold to upgrade " + towerData.DisplayName + ".");
                return false;
            }

            totalInvested += towerData.UpgradeCost;
            currentLevel++;
            ApplyAttackStats();
            EnsureEvolutionCandidates();

            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.NotifyTowerChanged();
            }

            return true;
        }

        public bool CanEvolveInto(TowerData target)
        {
            return IsAtBottleneck &&
                   target != null &&
                   evolutionCandidates.Contains(target) &&
                   target.AreEvolutionRequirementsMet(TowerRegistry.Instance);
        }

        public bool TryEvolve(TowerData target)
        {
            if (!CanEvolveInto(target))
            {
                return false;
            }

            int cost = target.EvolutionCost;
            if (!Phase1EconomyBridge.TrySpend(cost))
            {
                Debug.LogWarning("[Phase 1] Not enough gold to evolve into " + target.DisplayName + ".");
                return false;
            }

            if (ownerSpot == null || !ownerSpot.ReplaceTower(this, target, totalInvested + cost))
            {
                Phase1EconomyBridge.Add(cost);
                Debug.LogError("[Phase 1] Evolution failed. The original tower was kept and the cost was refunded.");
                return false;
            }

            return true;
        }

        public int GetSellRefund()
        {
            if (towerData == null)
            {
                return 0;
            }

            return Mathf.FloorToInt(totalInvested * towerData.SellRefundRate);
        }

        public void Sell()
        {
            int refund = GetSellRefund();
            Phase1EconomyBridge.Add(refund);

            if (ownerSpot != null)
            {
                ownerSpot.RemoveTower(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void EnsureEvolutionCandidates()
        {
            if (!IsAtBottleneck || evolutionCandidates.Count > 0 || towerData.EvolutionPool.Count == 0)
            {
                return;
            }

            RunContext context = RunContext.Instance;
            if (context != null)
            {
                evolutionCandidates.AddRange(context.DrawEvolutionCandidates(towerData.EvolutionPool, 3));
            }
            else
            {
                int count = Mathf.Min(3, towerData.EvolutionPool.Count);
                for (int i = 0; i < count; i++)
                {
                    if (towerData.EvolutionPool[i] != null)
                    {
                        evolutionCandidates.Add(towerData.EvolutionPool[i]);
                    }
                }
            }
        }

        private void TryRegister()
        {
            if (TowerRegistry.Instance != null)
            {
                TowerRegistry.Instance.Register(this);
            }
        }

        private void ApplyAttackStats()
        {
            if (towerData == null)
            {
                return;
            }

            int levelsAboveStart = Mathf.Max(0, currentLevel - towerData.StartingLevel);
            int damage = towerData.BaseDamage + towerData.DamageIncreasePerLevel * levelsAboveStart;
            float interval = Mathf.Max(
                towerData.MinimumAttackInterval,
                towerData.BaseAttackInterval - towerData.AttackIntervalDecreasePerLevel * levelsAboveStart);

            MonoBehaviour attack = FindExistingTowerAttack();
            if (attack == null)
            {
                WarnAttackAdapterOnce("No existing TowerAttack component was found. Progression still works, but this prefab will not attack.");
                return;
            }

            Type attackType = attack.GetType();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            MethodInfo setStats = attackType.GetMethod(
                "SetStats",
                flags,
                null,
                new[] { typeof(int), typeof(float) },
                null);

            try
            {
                if (setStats != null)
                {
                    setStats.Invoke(attack, new object[] { damage, interval });
                    return;
                }

                bool wroteDamage = TryWriteNumber(attack, "damage", damage);
                bool wroteInterval = TryWriteNumber(attack, "attackInterval", interval);
                if (!wroteDamage || !wroteInterval)
                {
                    WarnAttackAdapterOnce("TowerAttack exists, but it has neither SetStats(int, float) nor compatible damage/attackInterval fields.");
                }
            }
            catch (Exception exception)
            {
                WarnAttackAdapterOnce("Could not pass stats to TowerAttack: " + exception.GetBaseException().Message);
            }
        }

        private MonoBehaviour FindExistingTowerAttack()
        {
            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour != null && behaviour.GetType().Name == "TowerAttack")
                {
                    return behaviour;
                }
            }

            return null;
        }

        private static bool TryWriteNumber(object target, string memberName, object value)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            Type type = target.GetType();
            FieldInfo field = type.GetField(memberName, flags);
            if (field != null)
            {
                field.SetValue(target, Convert.ChangeType(value, field.FieldType));
                return true;
            }

            PropertyInfo property = type.GetProperty(memberName, flags);
            if (property != null && property.CanWrite)
            {
                property.SetValue(target, Convert.ChangeType(value, property.PropertyType), null);
                return true;
            }

            return false;
        }

        private void WarnAttackAdapterOnce(string message)
        {
            if (warnedAboutAttackAdapter)
            {
                return;
            }

            warnedAboutAttackAdapter = true;
            Debug.LogWarning("[Phase 1] " + name + ": " + message, this);
        }
    }
}
