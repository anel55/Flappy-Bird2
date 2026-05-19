using UnityEngine;

public class Penguin : MonoBehaviour
{
    [Tooltip("Перетащи префаб монеты сюда")]
    public GameObject coinPrefab;

    public void Die()
    {
        
        if (coinPrefab != null)
            Instantiate(coinPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}