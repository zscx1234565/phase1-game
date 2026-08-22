using System;
using System.Collections.Generic;
using UnityEngine;

public static class TowerRegistry
{
    public static event Action OnChanged;

    private static readonly HashSet<TowerBase> Towers = new HashSet<TowerBase>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry()
    {
        Towers.Clear();
        OnChanged = null;
    }

    public static void Register(TowerBase tower)
    {
        if (tower == null)
            return;

        if (Towers.Add(tower))
        {
            OnChanged?.Invoke();
        }
    }

    public static void Unregister(TowerBase tower)
    {
        if (tower == null)
            return;

        if (Towers.Remove(tower))
        {
            OnChanged?.Invoke();
        }
    }

    public static void NotifyTowerProgressChanged()
    {
        CleanupDestroyedTowers();
        OnChanged?.Invoke();
    }

    public static bool HasTowerLineageAtLevel(TowerData lineage, int minimumLevel)
    {
        if (lineage == null)
            return false;

        TowerData targetRoot = lineage.LineageRoot;

        foreach (TowerBase tower in Towers)
        {
            if (tower == null || tower.Data == null)
                continue;

            if (tower.Data.LineageRoot == targetRoot && tower.Level >= minimumLevel)
            {
                return true;
            }
        }

        return false;
    }

    public static int CountDistinctLineages()
    {
        HashSet<TowerData> lineages = new HashSet<TowerData>();

        foreach (TowerBase tower in Towers)
        {
            if (tower == null || tower.Data == null)
                continue;

            lineages.Add(tower.Data.LineageRoot);
        }

        return lineages.Count;
    }

    public static int CountTowersWithTag(TowerTag tag)
    {
        int count = 0;

        foreach (TowerBase tower in Towers)
        {
            if (tower == null || tower.Data == null)
                continue;

            if (tower.Data.HasTag(tag))
            {
                count++;
            }
        }

        return count;
    }

    private static void CleanupDestroyedTowers()
    {
        Towers.RemoveWhere(tower => tower == null);
    }
}
