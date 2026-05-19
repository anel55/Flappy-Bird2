using UnityEngine;

[RequireComponent(typeof(BirdMovement))]
public class BirdCollision : MonoBehaviour
{
    [Header("Hit Effect")]
    [SerializeField] float knockbackZ = 25f;  
    [SerializeField] float knockbackY = 6f;  

    bool isDead;
    BirdMovement bird;
    Rigidbody rb;

    void Start()
    {
        bird = GetComponent<BirdMovement>();
        rb   = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision c) => Check(c.gameObject);
    void OnTriggerEnter(Collider c)    => Check(c.gameObject);

    void Check(GameObject other)
    {
        bool side = bird != null && bird.IsSideMode();

        if (side)
        {
            if (other.CompareTag("SideObstacle")) Hit();
            return;
        }

        if (other.CompareTag("Pipe")   ||
            other.CompareTag("Ground") ||
            other.CompareTag("Piranha"))
            Hit();
    }

    void Hit()
    {
        if (isDead) return;
        isDead = true;

       
        if (rb != null)
            rb.linearVelocity = new Vector3(0f, knockbackY, knockbackZ);

       
        if (bird != null && bird.ConsumeShield())
        {
            Invoke(nameof(Reset), 1f);
            return;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (VFXManager.Instance   != null) VFXManager.Instance.PlayHit(transform.position);
        if (LifeManager.Instance  != null) LifeManager.Instance.LoseLife();

        Invoke(nameof(Reset), 1f);
    }

    void Reset() => isDead = false;
}