using UnityEngine;



public class EnemySpawner : MonoBehaviour
{
    [Header("Активация")]
    public int activationScore = 20;

    [Header("Префабы врагов")]
    public GameObject[] enemyPrefabs;

    [Header("Интервал спавна")]
    public float spawnInterval = 3f;
    public float minSpawnInterval = 1f;
    public int scoreForFastSpawn = 100;

    [Header("Flappy — спавн спереди")]
    [Tooltip("На сколько вперёд по Z спавнить")]
    public float flappySpawnZ = 20f;
    [Tooltip("Диапазон Y относительно птицы")]
    public float flappyYMin = -5f;
    public float flappyYMax = 5f;
    [Tooltip("Сколько врагов в волне")]
    public int flappyWaveCount = 2;

    [Header("SideMode — спавн сбоку")]
    [Tooltip("На сколько сбоку по X спавнить")]
    public float sideModeSpawnX = 20f;
    [Tooltip("Диапазон Y в SideMode")]
    public float sideModeYMin = 0f;
    public float sideModeYMax = 4f;

    float timer;
    Transform target;

    void Start()
    {
        var bird = GameObject.FindGameObjectWithTag("Player");
        if (bird != null) target = bird.transform;
        timer = spawnInterval;
    }

    void Update()
    {
        if (target == null) return;
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        if (GameManager.Instance == null) return;

        var state = GameManager.Instance.CurrentState;
        if (state != GameState.Flappy && state != GameState.SideMode) return;

        int score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
        if (score < activationScore) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (state == GameState.Flappy)
                SpawnFlappyWave();
            else
                SpawnSideEnemy();

            float t = Mathf.Clamp01((float)score / scoreForFastSpawn);
            timer = Mathf.Lerp(spawnInterval, minSpawnInterval, t);
        }
    }

    // Flappy: несколько врагов спереди на разных Y, один слот пустой — можно пролететь
    void SpawnFlappyWave()
    {
        int totalSlots = flappyWaveCount + 1;
        float range = flappyYMax - flappyYMin;
        float slotSize = range / totalSlots;
        int emptySlot = Random.Range(0, totalSlots);

        for (int i = 0; i < totalSlots; i++)
        {
            if (i == emptySlot) continue;

            float y = target.position.y + flappyYMin + slotSize * i + slotSize * 0.5f;
            Vector3 pos = new Vector3(
                target.position.x,
                y,
                target.position.z - flappySpawnZ
            );
            SpawnAt(pos);
        }
    }

    // SideMode: ОДИН враг, случайный X, летит на птицу
    void SpawnSideEnemy()
    {
        float x = Random.Range(target.position.x - sideModeSpawnX, target.position.x + sideModeSpawnX);
        float y = Random.Range(sideModeYMin, sideModeYMax);
        Vector3 pos = new Vector3(x, y, target.position.z);
        SpawnAt(pos);
    }

    void SpawnAt(Vector3 pos)
    {
        var prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab != null) Instantiate(prefab, pos, Quaternion.identity);
    }
}