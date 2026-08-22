using System.Collections.Generic;
using UnityEngine;

public class RitualFormationManager : MonoBehaviour
{
    public static RitualFormationManager Instance;

    [Header("Formation Collection")]
    public bool autoCollectFormations = true;

    public List<RitualFormation> formations =
        new List<RitualFormation>();

    [Header("Optional UI")]
    public RitualGuideUI ritualGuideUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        CollectFormationsIfNeeded();
        RefreshAllFormations();

        Debug.Log(
            "RitualFormationManager 初始化成功，法阵数量：" +
            formations.Count
        );
    }

    private void CollectFormationsIfNeeded()
    {
        if (!autoCollectFormations &&
            formations.Count > 0)
        {
            return;
        }

        RitualFormation[] foundFormations =
            FindObjectsOfType<RitualFormation>();

        formations.Clear();
        formations.AddRange(foundFormations);
    }

    public void RefreshAllFormations()
    {
        foreach (RitualFormation formation in formations)
        {
            if (formation != null)
            {
                formation.EvaluateFormation();
            }
        }

        RefreshGuideUI();
    }

    public void OnFormationStateChanged(
        RitualFormation formation
    )
    {
        if (formation == null)
            return;

        RefreshGuideUI();
    }

    public RitualFormation GetBestFormationForGuide()
    {
        RitualFormation bestIncomplete = null;
        int bestProgress = -1;

        foreach (RitualFormation formation in formations)
        {
            if (formation == null)
                continue;

            if (formation.IsActive)
                continue;

            int progress =
                formation.GetOccupiedNodeCount();

            if (progress > bestProgress)
            {
                bestProgress = progress;
                bestIncomplete = formation;
            }
        }

        if (bestIncomplete != null)
            return bestIncomplete;

        foreach (RitualFormation formation in formations)
        {
            if (formation != null &&
                formation.IsActive)
            {
                return formation;
            }
        }

        return null;
    }

    public List<RitualFormation> GetActiveFormations()
    {
        List<RitualFormation> result =
            new List<RitualFormation>();

        foreach (RitualFormation formation in formations)
        {
            if (formation != null &&
                formation.IsActive)
            {
                result.Add(formation);
            }
        }

        return result;
    }

    public int GetActiveFormationCount()
    {
        int count = 0;

        foreach (RitualFormation formation in formations)
        {
            if (formation != null &&
                formation.IsActive)
            {
                count++;
            }
        }

        return count;
    }

    private void RefreshGuideUI()
    {
        if (ritualGuideUI != null)
        {
            ritualGuideUI.Refresh();
        }
    }
}