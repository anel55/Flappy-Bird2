using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Offer Panel")]
    public GameObject offerPanel;
    public Button yesButton;
    public Button noButton;

    [Header("SideMode Timer")]
    public GameObject timerPanel;
    public TextMeshProUGUI timerText;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (offerPanel != null) offerPanel.SetActive(false);
        if (timerPanel != null) timerPanel.SetActive(false);
    }

    public void ShowOfferDialog(System.Action onYes, System.Action onNo)
    {
        if (offerPanel == null) { onNo?.Invoke(); return; }
        offerPanel.SetActive(true);

        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(() =>
            {
                offerPanel.SetActive(false);
                onYes?.Invoke();
            });
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(() =>
            {
                offerPanel.SetActive(false);
                onNo?.Invoke();
            });
        }
    }

    public void ShowTimer(float duration)
    {
        if (timerPanel != null) timerPanel.SetActive(true);
        UpdateTimer(duration);
    }

    public void UpdateTimer(float remaining)
    {
        if (timerText != null)
            timerText.text = $"{Mathf.CeilToInt(remaining)}s";
    }

    public void HideTimer()
    {
        if (timerPanel != null) timerPanel.SetActive(false);
    }
}
