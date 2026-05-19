using UnityEngine;
using System.Linq;


public class Pipe3D : MonoBehaviour
{
    public Transform top;
    public Transform bottom;

    [Header("Gap by score")]
    public float easyGap = 15f;
    public float hardGap = 9f;

    [Header("Bottom offset from ground")]
    public float minBottomY = 0.1f;
    public float maxBottomY = 0.6f;
    public float groundY = 0f;

    [Header("Whole pair vertical offset")]
    public float minGapOffset = -1f;
    public float maxGapOffset = 1f;

    [Header("Fade after passing")]
    public float fadeDuration = 0.5f;
    public float targetAlpha = 0.2f;

    [Header("Coin")]
    public GameObject coinPrefab;
    [Range(0f, 1f)] public float coinSpawnChance = 0.3f;
    public float coinYOffset = 0f;

    bool fading;
    float fadeTimer;
    Material[] pipeMaterials;

    void Awake()
    {
        pipeMaterials = GetComponentsInChildren<MeshRenderer>()
            .SelectMany(r => r.materials).ToArray();
    }

    void Start()
    {
        float diff = DifficultyManager.Instance != null
            ? DifficultyManager.Instance.GetDifficulty01() : 0f;
        float currentGap = Mathf.Lerp(easyGap, hardGap, diff);

        float bottomY = Random.Range(minBottomY, maxBottomY) + groundY
                        + Random.Range(minGapOffset, maxGapOffset);
        bottom.localPosition = new Vector3(0f, bottomY, 0f);
        top.localPosition    = new Vector3(0f, bottomY + currentGap, 0f);

        if (coinPrefab != null && Random.value <= coinSpawnChance)
        {
            float coinY = (bottom.localPosition.y + top.localPosition.y) / 2f + coinYOffset;
            var c = Instantiate(coinPrefab, transform);
            c.transform.localPosition = new Vector3(0f, coinY, 0f);
        }
    }

    public void FadeOut()
    {
        fading = true;
        fadeTimer = 0f;
    }

    void Update()
    {
        if (!fading) return;
        fadeTimer += Time.deltaTime;
        float a = Mathf.Lerp(1f, targetAlpha, Mathf.Clamp01(fadeTimer / fadeDuration));

        foreach (var m in pipeMaterials)
        {
            if (m == null || !m.HasProperty("_Color")) continue;
            var c = m.color; c.a = a; m.color = c;
        }
    }
}
