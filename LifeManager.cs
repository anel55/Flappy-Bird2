using UnityEngine;
using System.Collections.Generic;

public class LifeManager : MonoBehaviour
{
    public static LifeManager Instance;

    [Header("Lives")]
    public int maxLives = 3;
    int currentLives;

    [Header("UI - перетащи 3 сердечка")]
    public List<GameObject> hearts = new List<GameObject>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        currentLives = maxLives;
        UpdateUI();
    }

   
    public bool IsLastLife() => currentLives <= 1;

    public void LoseLife()
    {
        currentLives = Mathf.Max(0, currentLives - 1);
        UpdateUI();

        if (currentLives <= 0)
        {
            if (GameManager.Instance != null) GameManager.Instance.GameOver();
            else Time.timeScale = 0f;
        }
    }

    void UpdateUI()
    {
        for (int i = 0; i < hearts.Count; i++)
            if (hearts[i] != null) hearts[i].SetActive(i < currentLives);
    }
}