using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Start, Flappy, Offer, SideMode, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Refs")]
    public BirdMovement bird;
    public Infinite infiniteSpawner;

    [Header("UI")]
    public GameObject startPanel;
    public GameObject gameOverPanel;

    [Header("Side Mode")]
    public float sideModeDuration = 15f;

    public GameState CurrentState { get; private set; } = GameState.Start;
    public System.Action<GameState> OnStateChanged;

    private float sideModeTimer;
    private int sideModeCount = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (bird != null)
        {
            bird.enabled = false;
            var rb = bird.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }
    }

    void Start()
    {
        SaveSystem.Load();
        ChangeState(GameState.Start);
    }

    void Update()
    {
        if (CurrentState == GameState.Start)
        {
            if (Time.timeScale > 0 && AnyInputPressed())
            {
                ChangeState(GameState.Flappy);
            }
            return;
        }

        if (CurrentState == GameState.SideMode)
        {
            sideModeTimer -= Time.deltaTime;
            UIManager.Instance?.UpdateTimer(sideModeTimer);
            if (sideModeTimer <= 0f) ChangeState(GameState.Flappy);
        }
    }

    bool AnyInputPressed()
    {
        var kb = UnityEngine.InputSystem.Keyboard.current;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        var touch = UnityEngine.InputSystem.Touchscreen.current;
        bool space = kb != null && kb.spaceKey.wasPressedThisFrame;
        bool m = mouse != null && mouse.leftButton.wasPressedThisFrame;
        bool t = touch != null && touch.primaryTouch.press.wasPressedThisFrame;
        return space || m || t;
    }

    public void ChangeState(GameState newState)
    {
        if (newState == CurrentState && newState != GameState.Flappy) return;

        Debug.Log($"[GameManager] {CurrentState} -> {newState}");
        CurrentState = newState;

        switch (newState)
        {
            case GameState.Start:
                if (startPanel != null) startPanel.SetActive(true);
                FreezeBird();
                Time.timeScale = 1f;
                break;

            case GameState.Flappy:
                if (startPanel != null) startPanel.SetActive(false);
                UnfreezeBird();
                if (bird != null) { bird.enabled = true; bird.DisableSideMode(); }
                if (infiniteSpawner != null) infiniteSpawner.DisableSideMode();
                UIManager.Instance?.HideTimer();
                Time.timeScale = 1f;
                break;

            case GameState.SideMode:
                sideModeCount++;
                sideModeTimer = sideModeDuration;
                UnfreezeBird();
                if (bird != null) { bird.enabled = true; bird.EnableSideMode(); }
                if (infiniteSpawner != null) infiniteSpawner.EnableSideMode(sideModeCount);
                UIManager.Instance?.ShowTimer(sideModeDuration);
                Time.timeScale = 1f;
                break;

            case GameState.Offer:
                Time.timeScale = 0f;
                break;

            case GameState.GameOver:
                HandleGameOver();
                break;
        }

        OnStateChanged?.Invoke(newState);
    }

    void FreezeBird()
    {
        if (bird == null) return;
        bird.enabled = false;
        var rb = bird.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    void UnfreezeBird()
    {
        if (bird == null) return;
        var rb = bird.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    void HandleGameOver()
    {
        if (bird != null)
        {
            bird.enabled = false;
            var rb = bird.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOver();

        if (ScoreManager.Instance != null)
        {
            int s = ScoreManager.Instance.score;
            if (s > SaveSystem.Data.highScore) SaveSystem.Data.highScore = s;
        }
        SaveSystem.Data.totalGamesPlayed++;
        SaveSystem.Save();

        Time.timeScale = 0f;
    }

    public void GameOver() => ChangeState(GameState.GameOver);

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(int idx)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(idx);
    }

    public void LoadSceneByName(string name)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(name);
    }
}