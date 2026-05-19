using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UpgradeButton : MonoBehaviour
{
    public enum UpgradeType { Damage, FireRate }

    [Header("Type")]
    public UpgradeType upgradeType = UpgradeType.Damage;

    [Header("Refs")]
    public Button button;
    public TextMeshProUGUI label;

    void Start()
    {
        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }

        if (CoinManager.Instance != null)
            CoinManager.Instance.OnCoinsChanged += _ => Refresh();
        if (WeaponUpgrade.Instance != null)
            WeaponUpgrade.Instance.OnUpgraded += Refresh;

        Refresh();
    }

    void Update() => Refresh();

    void OnClick()
    {
        if (WeaponUpgrade.Instance == null) return;

        if (upgradeType == UpgradeType.Damage)
            WeaponUpgrade.Instance.TryUpgradeDamage();
        else
            WeaponUpgrade.Instance.TryUpgradeFireRate();
    }

    void Refresh()
    {
        if (WeaponUpgrade.Instance == null || CoinManager.Instance == null) return;
        var wu = WeaponUpgrade.Instance;
        var cm = CoinManager.Instance;

        bool isMaxed = (upgradeType == UpgradeType.Damage) ? wu.IsDamageMaxed : wu.IsFireRateMaxed;
        int level = (upgradeType == UpgradeType.Damage) ? wu.DamageLevel : wu.FireRateLevel;
        int cost = (upgradeType == UpgradeType.Damage) ? wu.NextDamageCost : wu.NextFireRateCost;
        string name = (upgradeType == UpgradeType.Damage) ? "DMG" : "Rate";

        if (isMaxed)
        {
            if (label != null) label.text = $"{name} MAX";
            if (button != null) button.interactable = false;
        }
        else
        {
            if (label != null) label.text = $"{name}({cost})";
            if (button != null) button.interactable = cm.CoinCount >= cost;
        }
    }
}
