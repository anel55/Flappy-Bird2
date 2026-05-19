using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShieldShopButton : MonoBehaviour
{
    [Header("Refs")]
    public Button button;
    public TextMeshProUGUI label;
    public BirdMovement bird;

    void Start()
    {
        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.OnCoinsChanged += _ => Refresh();
        }
        Refresh();
    }

    void Update() => Refresh();

    void OnClick()
    {
        if (CoinManager.Instance == null || bird == null) return;
        CoinManager.Instance.TryBuyAndActivateShield(bird);
    }

    void Refresh()
    {
        if (CoinManager.Instance == null || bird == null) return;
        var cm = CoinManager.Instance;

        if (bird.HasShield)
        {
            
            int sec = Mathf.CeilToInt(bird.ShieldTimeLeft);
            if (label != null) label.text = $"Shield {sec}s";
            if (button != null) button.interactable = false;
        }
        else if (cm.CoinCount >= cm.shieldCost)
        {
            if (label != null) label.text = $"Buy Shield {cm.shieldCost}";
            if (button != null) button.interactable = true;
        }
        else
        {
            if (label != null) label.text = $"Need {cm.shieldCost}";
            if (button != null) button.interactable = false;
        }
    }
}