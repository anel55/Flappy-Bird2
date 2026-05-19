using UnityEngine;


public class DebugCheck : MonoBehaviour
{
    void Start()
    {
        Debug.Log("===== DEBUG CHECK =====");
        Debug.Log($"Time.timeScale = {Time.timeScale}");
        Debug.Log($"GameManager.Instance = {GameManager.Instance}");
        if (GameManager.Instance != null)
            Debug.Log($"GameManager state = {GameManager.Instance.CurrentState}");
        Debug.Log($"ScoreManager.Instance = {ScoreManager.Instance}");
        Debug.Log($"CoinManager.Instance = {CoinManager.Instance}");
        Debug.Log($"LifeManager.Instance = {LifeManager.Instance}");

        var bird = GameObject.FindGameObjectWithTag("Player");
        Debug.Log($"Player by tag = {bird}");
        if (bird != null)
        {
            Debug.Log($"  has BirdMovement: {bird.GetComponent<BirdMovement>() != null}");
            Debug.Log($"  has BirdCollision: {bird.GetComponent<BirdCollision>() != null}");
            Debug.Log($"  has Rigidbody: {bird.GetComponent<Rigidbody>() != null}");
            var col = bird.GetComponent<Collider>();
            Debug.Log($"  has Collider: {col != null}, isTrigger: {col?.isTrigger}");
        }

        var go = GameObject.Find("OfferPanel");
        Debug.Log($"OfferPanel active at start = {(go != null ? go.activeInHierarchy.ToString() : "not found")}");

        var gop = GameObject.Find("Game Over Screen");
        Debug.Log($"GameOverPanel active at start = {(gop != null ? gop.activeInHierarchy.ToString() : "not found")}");
    }

    float lastLog;
    void Update()
    {
        if (Time.unscaledTime - lastLog > 1f)
        {
            lastLog = Time.unscaledTime;
            Debug.Log($"[1s tick] timeScale={Time.timeScale}, " +
                      $"state={GameManager.Instance?.CurrentState}, " +
                      $"score={ScoreManager.Instance?.score}, " +
                      $"coins={CoinManager.Instance?.GetCoins()}");
        }
    }
}
