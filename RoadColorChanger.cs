using UnityEngine;

public class RoadColorChanger : MonoBehaviour
{
    [Header("Материалы дороги")]
    public Material roadMaterial1;
    public Material roadMaterial2;

    [Header("Обычные цвета (Flappy)")]
    public Color normalColor1 = new Color(0.4f, 0.8f, 0.2f);
    public Color normalColor2 = new Color(0.2f, 0.6f, 0.1f);

    [Header("Ледяные цвета (SideMode)")]
    public Color iceColor1 = Color.white;
    public Color iceColor2 = new Color(0.4f, 0.8f, 1f);

    void Start()
    {
        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    void OnStateChanged(GameState state)
    {
        if (state == GameState.SideMode)
        {
            roadMaterial1.color = iceColor1;
            roadMaterial2.color = iceColor2;
        }
        else if (state == GameState.Flappy)
        {
            roadMaterial1.color = normalColor1;
            roadMaterial2.color = normalColor2;
        }
    }
}