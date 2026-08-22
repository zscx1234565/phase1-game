using System.Collections;
using TMPro;
using UnityEngine;

public class BossWarningUI : MonoBehaviour
{
    public static BossWarningUI Instance;

    [Header("UI References")]
    public GameObject warningPanel;
    public TMP_Text warningText;

    [Header("Settings")]
    public float showDuration = 2f;

    private Coroutine hideCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (warningPanel != null)
        {
            warningPanel.SetActive(false);
        }

        Debug.Log("BossWarningUI 初始化成功");
    }

    public void ShowWarning(string message)
    {
        if (warningPanel == null)
        {
            Debug.LogWarning("BossWarningUI 没有绑定 warningPanel。");
            return;
        }

        if (warningText == null)
        {
            Debug.LogWarning("BossWarningUI 没有绑定 warningText。");
            return;
        }

        warningText.text = message;
        warningPanel.SetActive(true);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showDuration);

        Hide();
    }

    public void Hide()
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(false);
        }

        hideCoroutine = null;
    }
}