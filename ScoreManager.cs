using UnityEngine;
using TMPro;



public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Tooltip("Очков для разблокировки Christmas-уровня")]
    public int christmasUnlockScore = 20;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start() => UpdateUI();

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();

        if (AudioManager.Instance != null) AudioManager.Instance.PlayScore();

        if (score >= christmasUnlockScore && !SaveSystem.Data.christmasUnlocked)
        {
            SaveSystem.Data.christmasUnlocked = true;
            SaveSystem.Save();
            Debug.Log("[ScoreManager] Christmas level UNLOCKED!");
        }
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }
}
