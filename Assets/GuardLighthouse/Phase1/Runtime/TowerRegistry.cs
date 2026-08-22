using System;
using System.Collections.Generic;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    [DefaultExecutionOrder(-800)]
    public sealed class TowerRegistry : MonoBehaviour
    {
        public static TowerRegistry Instance { get; private set; }

        private readonly List<TowerBase> towers = new List<TowerBase>();

        public event Action Changed;
        public IReadOnlyList<TowerBase> Towers { get { return towers; } }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Register(TowerBase tower)
        {
            if (tower != null && !towers.Contains(tower))
            {
                towers.Add(tower);
                RaiseChanged();
            }
        }

        public void Unregister(TowerBase tower)
        {
            if (tower != null && towers.Remove(tower))
            {
                RaiseChanged();
            }
        }

        public void NotifyTowerChanged()
        {
            RemoveMissingEntries();
            RaiseChanged();
        }

        public bool HasTowerAtLevel(TowerData requiredTower, int level)
        {
            if (requiredTower == null)
            {
                return false;
            }

            TowerData requiredLineage = requiredTower.LineageRoot;
            for (int i = 0; i < towers.Count; i++)
            {
                TowerBase tower = towers[i];
                if (tower == null || tower.Data == null)
                {
                    continue;
                }

                if (tower.Data.LineageRoot == requiredLineage && tower.CurrentLevel >= level)
                {
                    return true;
                }
            }

            return false;
        }

        public int CountDistinctLineages()
        {
            HashSet<TowerData> roots = new HashSet<TowerData>();
            for (int i = 0; i < towers.Count; i++)
            {
                TowerBase tower = towers[i];
                if (tower != null && tower.Data != null)
                {
                    roots.Add(tower.Data.LineageRoot);
                }
            }

            return roots.Count;
        }

        public int CountWithTag(TowerTag tag)
        {
            int count = 0;
            for (int i = 0; i < towers.Count; i++)
            {
                TowerBase tower = towers[i];
                if (tower != null && tower.Data != null && tower.Data.HasTag(tag))
                {
                    count++;
                }
            }

            return count;
        }

        private void RemoveMissingEntries()
        {
            towers.RemoveAll(tower => tower == null);
        }

        private void RaiseChanged()
        {
            if (Changed != null)
            {
                Changed();
            }
        }
    }
}
