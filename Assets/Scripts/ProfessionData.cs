using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Profession_New",
    menuName = "Guard Lighthouse/Profession Data"
)]
public class ProfessionData : ScriptableObject
{
    [Header("Identity")]
    public string professionId;
    public string professionName;

    [TextArea(3, 6)]
    public string description;

    [Header("Starting Tower Pool")]
    [Tooltip("这个职业开局可以建造的基础塔。不同职业使用完全不同的列表。")]
    public List<TowerData> startingTowers = new List<TowerData>();
}
