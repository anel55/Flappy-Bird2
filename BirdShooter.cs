using UnityEngine;

public class BirdShooter : MonoBehaviour
{
    [Header("Настройки стрельбы")]
    public GameObject bulletPrefab;      
    public Transform shootPoint;        
    public float shootCooldown = 0.5f;   
    public float bulletSpeed = 20f;      
    public int bulletDamage = 1;         
    
    private float lastShootTime;
    
    void Update()
    {
        
        if (Input.GetMouseButtonDown(0) && Time.time >= lastShootTime + shootCooldown)
        {
            Shoot();
            lastShootTime = Time.time;
        }
    }
    
    void Shoot()
    {
        if (bulletPrefab == null || shootPoint == null)
        {
            Debug.LogError("BulletPrefab или ShootPoint не назначены в инспекторе!");
            return;
        }
        
       
        GameObject bulletObj = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        
        if (bullet != null)
        {
            
            bullet.Init(shootPoint.forward, bulletSpeed, bulletDamage);
        }
        else
        {
            Debug.LogError("У префаба пули нет компонента Bullet!");
        }
    }
}