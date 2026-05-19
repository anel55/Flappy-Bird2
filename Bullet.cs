using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;
    private Vector3 direction;
    private float speed;
    
    // Метод для инициализации пули из BirdShooter
    public void Init(Vector3 shootDirection, float bulletSpeed, int bulletDamage)
    {
        direction = shootDirection.normalized;
        speed = bulletSpeed;
        damage = bulletDamage;
    }
    
    void Update()
    {
        
        transform.position += direction * speed * Time.deltaTime;
    }
    
    void OnTriggerEnter(Collider other)
    {
        var enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        
        var penguin = other.GetComponent<Penguin>();
        if (penguin != null)
        {
            penguin.Die();
            Destroy(gameObject);
            return;
        }
        
        Destroy(gameObject);
    }
}