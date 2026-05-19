using UnityEngine;

public class WeaponUpgrade : MonoBehaviour
{
    public static WeaponUpgrade Instance;

    [Header("Урон по уровням (5 уровней: 0,1,2,3,4)")]
    public int[] damageByLevel = { 1, 2, 3, 5, 8 };

    [Header("Скорострельность (выстрелов в секунду) по уровням")]
    public float[] fireRateByLevel = { 2f, 3f, 4f, 6f, 10f };

    [Header("Цена улучшения по уровням")]
    public int[] damageUpgradeCost = { 15, 30, 60, 120 };
    public int[] fireRateUpgradeCost = { 10, 25, 50, 100 };

    public System.Action OnUpgraded;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public int CurrentDamage =>
        damageByLevel[Mathf.Clamp(SaveSystem.Data.weaponDamageLevel, 0, damageByLevel.Length - 1)];

    public float CurrentFireRate =>
        fireRateByLevel[Mathf.Clamp(SaveSystem.Data.weaponFireRateLevel, 0, fireRateByLevel.Length - 1)];

    public int DamageLevel => SaveSystem.Data.weaponDamageLevel;
    public int FireRateLevel => SaveSystem.Data.weaponFireRateLevel;

    public bool IsDamageMaxed => DamageLevel >= damageByLevel.Length - 1;
    public bool IsFireRateMaxed => FireRateLevel >= fireRateByLevel.Length - 1;

    public int NextDamageCost
    {
        get
        {
            if (IsDamageMaxed) return -1;
            return damageUpgradeCost[Mathf.Clamp(DamageLevel, 0, damageUpgradeCost.Length - 1)];
        }
    }

    public int NextFireRateCost
    {
        get
        {
            if (IsFireRateMaxed) return -1;
            return fireRateUpgradeCost[Mathf.Clamp(FireRateLevel, 0, fireRateUpgradeCost.Length - 1)];
        }
    }

    public bool TryUpgradeDamage()
    {
        if (IsDamageMaxed) return false;
        if (CoinManager.Instance == null) return false;
        if (!CoinManager.Instance.SpendCoins(NextDamageCost)) return false;

        SaveSystem.Data.weaponDamageLevel++;
        SaveSystem.Save();
        OnUpgraded?.Invoke();
        Debug.Log($"[WeaponUpgrade] Damage -> level {DamageLevel} ({CurrentDamage} dmg)");
        return true;
    }

    public bool TryUpgradeFireRate()
    {
        if (IsFireRateMaxed) return false;
        if (CoinManager.Instance == null) return false;
        if (!CoinManager.Instance.SpendCoins(NextFireRateCost)) return false;

        SaveSystem.Data.weaponFireRateLevel++;
        SaveSystem.Save();
        OnUpgraded?.Invoke();
        Debug.Log($"[WeaponUpgrade]{FireRateLevel} ({CurrentFireRate}/s)");
        return true;
    }
}
