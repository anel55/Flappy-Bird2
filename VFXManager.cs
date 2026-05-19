using UnityEngine;


public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance;

    [Header("Particle Prefabs")]
    public GameObject coinCollectVFX;
    public GameObject shieldActivateVFX;
    public GameObject shieldBreakVFX;
    public GameObject hitVFX;         

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void PlayCoinCollect(Vector3 pos)    => Spawn(coinCollectVFX,    pos);
    public void PlayShieldActivate(Vector3 pos) => Spawn(shieldActivateVFX, pos);
    public void PlayShieldBreak(Vector3 pos)    => Spawn(shieldBreakVFX,    pos);
    public void PlayHit(Vector3 pos)            => Spawn(hitVFX,            pos);

    void Spawn(GameObject prefab, Vector3 pos)
    {
        if (prefab == null)
        {
            Debug.LogWarning("[VFXManager] Prefab is not assigned! Check Inspector.");
            return;
        }
        Instantiate(prefab, pos, Quaternion.identity);
       
    }
}