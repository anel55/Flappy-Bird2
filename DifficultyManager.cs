using UnityEngine;


public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    [Header("Score at max difficulty")]
    public int scoreForMaxDifficulty = 30;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public float GetDifficulty01()
    {
        int s = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
        return Mathf.Clamp01((float)s / Mathf.Max(1, scoreForMaxDifficulty));
    }
}
