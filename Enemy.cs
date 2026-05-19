using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Параметры")]
    public int maxHP = 1;
    public float moveSpeed = 8f;
    [Tooltip("Очки за убийство")]
    public int scoreReward = 2;

    int currentHP;
    Transform target;
    bool isDead;

    void Start()
    {
        currentHP = maxHP;
        var bird = GameObject.FindGameObjectWithTag("Player");
        if (bird != null) target = bird.transform;
    }

    void Update()
    {
        if (isDead || target == null) return;

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHP -= amount;

        if (VFXManager.Instance != null)
            VFXManager.Instance.PlayHit(transform.position);

        if (currentHP <= 0) Die();
    }

    void Die()
    {
        isDead = true;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(scoreReward);

        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        if (!other.CompareTag("Player")) return;

        var bird = other.GetComponent<BirdMovement>();

        if (bird != null && bird.HasShield)
        {
            if (VFXManager.Instance != null) VFXManager.Instance.PlayHit(transform.position);
            isDead = true;
            Destroy(gameObject);
            return;
        }

        if (LifeManager.Instance != null) LifeManager.Instance.LoseLife();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (VFXManager.Instance != null) VFXManager.Instance.PlayHit(transform.position);

        isDead = true;
        Destroy(gameObject);
    }
}