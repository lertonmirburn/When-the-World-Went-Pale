using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Gun References")]
    public Animator gunAnimator;

    [Header("Gun Stats")]
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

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
        Debug.Log("SHOOT");

        nextFireTime = Time.time + fireRate;
        gunAnimator.SetTrigger("Shoot");

        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.AddNoise(30f);
        }

        // to detect if we hit a monster in the fog.
    }
    void Reload()
    {
        gunAnimator.SetTrigger("Reload");
    }
}
