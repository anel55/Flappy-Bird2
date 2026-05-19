using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI shieldsText;

    [Header("Покупки")]
    public int shieldCost = 10;

    public int CoinCount    { get; private set; }
    public int ShieldsOwned { get; private set; }

    public System.Action<int> OnCoinsChanged;
    public System.Action<int> OnShieldsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        CoinCount    = SaveSystem.Data.coins;
        ShieldsOwned = SaveSystem.Data.shieldsOwned;
        UpdateUI();
    }

    public void AddCoin(int amount = 1)
    {
        CoinCount += amount;
        SaveSystem.Data.coins = CoinCount;
        SaveSystem.Data.totalCoinsCollected += amount;
        SaveSystem.Save();
        OnCoinsChanged?.Invoke(CoinCount);
        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (CoinCount < amount) return false;
        CoinCount -= amount;
        SaveSystem.Data.coins = CoinCount;
        SaveSystem.Save();
        OnCoinsChanged?.Invoke(CoinCount);
        UpdateUI();
        return true;
    }

   
    public bool TryBuyAndActivateShield(BirdMovement bird)
    {
        if (bird == null) return false;
        if (bird.HasShield) return false; 
        if (!SpendCoins(shieldCost)) return false;

        bird.ActivateShield();
        return true;
    }

    public int GetCoins() => CoinCount;

    void UpdateUI()
    {
        if (coinsText   != null) coinsText.text   = CoinCount.ToString();
        if (shieldsText != null) shieldsText.text = ShieldsOwned.ToString();
    }
}