using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlessingCardUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Button selectButton;

    private BlessingData blessingData;

    public void Setup(BlessingData data)
    {
        blessingData = data;

        if (nameText != null)
            nameText.text = data.blessingName;

        if (descriptionText != null)
            descriptionText.text = data.description;

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(OnClickSelect);
        }

        gameObject.SetActive(true);
    }

    public void Clear()
    {
        blessingData = null;

        if (nameText != null)
            nameText.text = "";

        if (descriptionText != null)
            descriptionText.text = "";

        if (selectButton != null)
            selectButton.onClick.RemoveAllListeners();

        gameObject.SetActive(false);
    }

    private void OnClickSelect()
    {
        if (blessingData == null)
        {
            Debug.LogWarning("BlessingCardUI 没有 blessingData。");
            return;
        }

        if (BlessingManager.Instance == null)
        {
            Debug.LogError("场景中没有 BlessingManager。");
            return;
        }

        BlessingManager.Instance.ApplyBlessing(blessingData);

        if (BlessingPanelUI.Instance != null)
        {
            BlessingPanelUI.Instance.Hide();
        }
    }
}