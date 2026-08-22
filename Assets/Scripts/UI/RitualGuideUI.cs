using TMPro;
using UnityEngine;

public class RitualGuideUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject guidePanel;
    public TMP_Text guideText;

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        RefreshVisibility();
    }

    public void Refresh()
    {
        if (guidePanel == null || guideText == null)
            return;

        if (RitualFormationManager.Instance == null)
        {
            guidePanel.SetActive(false);
            return;
        }

        RitualFormation formation =
            RitualFormationManager.Instance
                .GetBestFormationForGuide();

        if (formation == null)
        {
            guidePanel.SetActive(false);
            return;
        }

        guideText.text = formation.GetGuideText();

        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        if (guidePanel == null)
            return;

        bool shouldShow = true;

        if (RunManager.Instance != null)
        {
            shouldShow = RunManager.Instance.IsPrepare();
        }

        guidePanel.SetActive(shouldShow);
    }
}