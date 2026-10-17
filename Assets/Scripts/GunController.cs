using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Gun References")]
    public Animator gunAnimator;

    [Header("Gun Stats")]
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;
    private CameraSnap cs;
    void Awake()
    {
        cs = FindFirstObjectByType<CameraSnap>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    void Shoot()
    {
        // Fire rate
        nextFireTime = Time.time + fireRate;
        gunAnimator.SetTrigger("Shoot");

        EnemyLane aimedLane = cs.GetAimedLane();

        // Find the closest enemy in the targeted lane
        BaseEnemy firstEnemy = EnemySpawner.Instance.GetFirstInLane(aimedLane);

        if (firstEnemy != null && firstEnemy.TryGetComponent<IShootable>(out var shootable))
        {
            Debug.Log("You shot it");
            shootable.OnShot();
        }

        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.AddNoise(30f);
        }
    }
    void Reload()
    {
        gunAnimator.SetTrigger("Reload");
    }
}
