using UnityEngine;


public class Coin : MonoBehaviour
{
    public int coinValue = 1;
    public float rotateSpeed = 180f;

    void Update() => transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (CoinManager.Instance != null) CoinManager.Instance.AddCoin(coinValue);
        if (VFXManager.Instance != null)  VFXManager.Instance.PlayCoinCollect(transform.position);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayScore(); // звук монеты

        Destroy(gameObject);
    }
}