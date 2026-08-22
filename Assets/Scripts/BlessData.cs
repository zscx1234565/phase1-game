using UnityEngine;

[CreateAssetMenu(menuName = "TD/Blessing Data")]
public class BlessingData : ScriptableObject
{
    public string blessingName;

    [TextArea]
    public string description;

    public BlessingType blessingType;

    public float value;

    public int sanityCost;

    public int hpCost;
}