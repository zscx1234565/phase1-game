using System.Collections.Generic;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    [CreateAssetMenu(fileName = "Profession_New", menuName = "守望灯塔/Phase 1/Profession Data")]
    public sealed class ProfessionData : ScriptableObject
    {
        [SerializeField] private string professionId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private TowerData[] startingTowers = new TowerData[0];
        [SerializeField] private TowerData[] completeTowerPool = new TowerData[0];

        public string ProfessionId { get { return professionId; } }
        public string DisplayName { get { return displayName; } }
        public string Description { get { return description; } }
        public IReadOnlyList<TowerData> StartingTowers { get { return startingTowers; } }
        public IReadOnlyList<TowerData> CompleteTowerPool { get { return completeTowerPool; } }

        public void Configure(string id, string name, string details, TowerData[] initialTowers, TowerData[] allTowers)
        {
            professionId = id;
            displayName = name;
            description = details;
            startingTowers = initialTowers ?? new TowerData[0];
            completeTowerPool = allTowers ?? new TowerData[0];
        }
    }
}
