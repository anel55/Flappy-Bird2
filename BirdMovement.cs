using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BirdMovement : MonoBehaviour
{
    [Header("Flappy Mode")]
    [SerializeField] float jumpForce = 8f;
    [SerializeField] float baseForwardSpeed = 20f;
    [SerializeField] float speedIncreasePerLevel = 2f;
    [SerializeField] int scorePerSpeedUp = 5;
    [SerializeField] float maxForwardSpeed = 50f;
    [SerializeField] float tiltUp = 7f;
    [SerializeField] float tiltDown = -15f;
    [SerializeField] float cooldownTime = 0.3f;

    [Header("Side Mode")]
    [SerializeField] float sideMoveSpeed = 8f;
    [SerializeField] float sideMinX = -8f, sideMaxX = 8f;
    [SerializeField] float sideMinY = -3f, sideMaxY = 4f;

    [Header("Shield")]
    public float shieldDuration = 20f;
    public GameObject shieldVisual;

    [Header("VFX")]
    public ParticleSystem trailVFX;

    Rigidbody rb;
    Animator anim;
    bool cooldown, isSideMode;

    bool hasShield;
    float shieldTimer;
    public bool HasShield => hasShield;
    public float ShieldTimeLeft => shieldTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        if (rb != null)
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;

        if (trailVFX != null) trailVFX.Play();

        if (shieldVisual == null) shieldVisual = CreateAutoShieldVisual();
        shieldVisual.SetActive(false);
    }

    GameObject CreateAutoShieldVisual()
    {
        var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        s.name = "AutoShieldVisual";
        s.transform.SetParent(transform, false);
        s.transform.localPosition = Vector3.zero;
        s.transform.localScale = Vector3.one * 2f;

        var col = s.GetComponent<Collider>();
        if (col != null) Destroy(col);

        var mr = s.GetComponent<MeshRenderer>();
        var mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(0.3f, 0.7f, 1f, 0.4f);
        mr.material = mat;
        return s;
    }

    void OnEnable()
    {
        if (rb != null) rb.useGravity = true;
    }

    void Update()
    {
        if (hasShield)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f) DeactivateShield();
        }

        if (isSideMode) UpdateSideMode();
        else UpdateFlappyMode();
    }

    float CurrentForwardSpeed()
    {
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
        int level = score / Mathf.Max(1, scorePerSpeedUp);
        return Mathf.Min(baseForwardSpeed + level * speedIncreasePerLevel, maxForwardSpeed);
    }

    void UpdateFlappyMode()
    {
        float speed = CurrentForwardSpeed();
        if (rb != null)
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, -speed);

        if (JumpPressed() && !cooldown) Jump(speed);

        transform.rotation = Quaternion.Euler(
            (rb != null && rb.linearVelocity.y > 0) ? tiltUp : tiltDown, 0, 0);
    }

    bool JumpPressed()
    {
        bool space = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool touch = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        return space || mouse || touch;
    }

    void Jump(float speed)
    {
        if (rb != null)
            rb.linearVelocity = new Vector3(0, jumpForce, -speed);
        if (anim != null) anim.SetBool("Fly", true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayFlap();

        cooldown = true;
        Invoke(nameof(ResetCooldown), cooldownTime);
    }

    void ResetCooldown()
    {
        cooldown = false;
        if (anim != null) anim.SetBool("Fly", false);
    }

    void UpdateSideMode()
    {
        float speed = CurrentForwardSpeed();
        if (rb != null)
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, -speed);

        float h = ReadHorizontal();
        Vector3 p = transform.position;
        p.x += h * sideMoveSpeed * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, sideMinX, sideMaxX);
        p.y = Mathf.Clamp(p.y, sideMinY, sideMaxY);
        transform.position = p;

        if (h > 0.1f)       transform.rotation = Quaternion.Euler(0, 10, 0);
        else if (h < -0.1f) transform.rotation = Quaternion.Euler(0, -10, 0);
        else                transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    float ReadHorizontal()
    {
        if (Keyboard.current == null) return 0f;
        float h = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)  h -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
        return h;
    }

    public void EnableSideMode()
    {
        isSideMode = true;
        if (rb != null) rb.constraints = RigidbodyConstraints.FreezeRotation;
        var p = transform.position; p.x = 0; transform.position = p;
        if (trailVFX != null) trailVFX.Stop();
    }

    public void DisableSideMode()
    {
        isSideMode = false;
        if (rb != null)
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;
        var p = transform.position; p.x = 0; transform.position = p;
        if (trailVFX != null) trailVFX.Play();
    }

    public bool IsSideMode() => isSideMode;

    public void ActivateShield()
    {
        hasShield = true;
        shieldTimer = shieldDuration;
        if (shieldVisual != null) shieldVisual.SetActive(true);
        if (VFXManager.Instance != null) VFXManager.Instance.PlayShieldActivate(transform.position);
    }

    void DeactivateShield()
    {
        hasShield = false;
        shieldTimer = 0f;
        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (VFXManager.Instance != null) VFXManager.Instance.PlayShieldBreak(transform.position);
    }

    public bool ConsumeShield()
    {
        return hasShield;
    }
}