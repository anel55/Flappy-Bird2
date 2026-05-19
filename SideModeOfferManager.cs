using UnityEngine;

public class SideModeOfferManager : MonoBehaviour
{
    [Header("Settings")]
    public int coinsRequiredForOffer = 5;
    [Tooltip("Минимальный score чтобы оффер вообще мог появиться (защита от старта)")]
    public int minScoreForOffer = 3;

    bool offerShown;
    int nextOfferThreshold;

    void Start()
    {
        
        if (CoinManager.Instance != null)
            nextOfferThreshold = CoinManager.Instance.GetCoins() + coinsRequiredForOffer;
        else
            nextOfferThreshold = coinsRequiredForOffer;
    }

    void Update()
    {
        if (offerShown) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Flappy) return;
        if (CoinManager.Instance == null) return;

        
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
        if (score < minScoreForOffer) return;

        if (CoinManager.Instance.GetCoins() >= nextOfferThreshold)
        {
            offerShown = true;
            GameManager.Instance.ChangeState(GameState.Offer);

            if (UIManager.Instance == null)
            {
                Debug.LogError("[OfferManager] UIManager.Instance == null!");
                Time.timeScale = 1f;
                GameManager.Instance.ChangeState(GameState.Flappy);
                offerShown = false;
                return;
            }

            UIManager.Instance.ShowOfferDialog(
                onYes: () =>
                {
                    Debug.Log("[OfferManager] YES clicked");
                    Time.timeScale = 1f;
                    if (CoinManager.Instance.SpendCoins(coinsRequiredForOffer))
                    {
                        GameManager.Instance.ChangeState(GameState.SideMode);
                        nextOfferThreshold = CoinManager.Instance.GetCoins() + coinsRequiredForOffer;
                    }
                    else
                    {
                        GameManager.Instance.ChangeState(GameState.Flappy);
                    }
                    offerShown = false;
                },
                onNo: () =>
                {
                    Debug.Log("[OfferManager] NO clicked");
                    Time.timeScale = 1f;
                    GameManager.Instance.ChangeState(GameState.Flappy);
                    nextOfferThreshold = CoinManager.Instance.GetCoins() + coinsRequiredForOffer;
                    offerShown = false;
                }
            );
        }
    }

    public void ResetOfferFlag()
    {
        offerShown = false;
        if (CoinManager.Instance != null)
            nextOfferThreshold = CoinManager.Instance.GetCoins() + coinsRequiredForOffer;
    }
}