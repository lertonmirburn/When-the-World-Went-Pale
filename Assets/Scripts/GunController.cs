using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Gun References")]
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private GameObject heldBulletVisual;
    [SerializeField] private GameObject[] chamberBulletVisuals = new GameObject[6];

    [Header("Gun Stats")]
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;
    public float reloadStepDelay = 0.25f; // Prevents spamming Q/E/R instantly
    private float nextActionTime = 0f;

    // Reload stuff
    private int loadedAmmo = 6;
    private bool actionInProgress;

    public bool isReloading = false;
    private bool holdingBullet = false;
    private bool cylinderVisuallyOpen = false;
    private CameraSnap cs;
    void Awake()
    {
        cs = FindFirstObjectByType<CameraSnap>();
    }

    void Update()
    {
        if (PlayerScript.Instance.isStruggling) return;
        //COMPANION STUFF
        // Only allow cycling or shushing when the player is looking at the Besides lane (S)
        //if (cs.GetAimedLane() == EnemyLane.Besides)
        //{
        //    if (Input.GetKeyDown(KeyCode.Tab))
        //    {
        //        CompanionManager.Instance.CycleNextCompanion();
        //    }

        //    if (Input.GetKeyDown(KeyCode.F))
        //    {
        //        Debug.Log("You shushed npc");
        //        CompanionManager.Instance.GetActiveCompanion()?.Shush();
        //    }
        //}
        // GUN STUFF
        if (Time.time < nextActionTime) return;
        if (Input.GetKeyDown(KeyCode.R))
        {
            ToggleReload();
            return;
        }

        if (!isReloading)
        {
            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                Shoot();
            }
            return;
        }

        if (!cylinderVisuallyOpen) return;

        if (Input.GetKeyDown(KeyCode.Q) && !holdingBullet && loadedAmmo < chamberBulletVisuals.Length)
        {
            holdingBullet = true;

            //gunAnimator.SetBool("HoldingBullet", true);
            if (heldBulletVisual != null)
                heldBulletVisual.SetActive(true);
        }
        else if (Input.GetKeyDown(KeyCode.E) && holdingBullet)
        {
            holdingBullet = false;
            loadedAmmo++;
            SoundManager.Instance.PlaySFX(SoundManager.Instance.reloadInsertSound);
            //gunAnimator.SetBool("HoldingBullet", false);
            if (heldBulletVisual != null)
                heldBulletVisual.SetActive(false);

            UpdateVisuals(); // Or even simpler: chamberBulletVisuals[loadedAmmo - 1].SetActive(true);
        }




    }
    // --- ANIMATION EVENTS FOR VISUAL SYNC ---

    // Put this event on the LAST frame of reload_open
    public void OnCylinderOpened()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.reloadOpenSound);
        if (!isReloading) return; // Safety check in case player canceled early
        cylinderVisuallyOpen = true;
        UIManager.Instance.ShowReloadTutorial();
        UpdateVisuals();
    }

    // Put this event on the frame of reload_close where the cylinder snaps shut (or last frame)
    public void OnCylinderClosed()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.reloadCloseSound);
        cylinderVisuallyOpen = false;
        UIManager.Instance.HideReloadTutorial();
        UpdateVisuals();
    }

    // ----------------------------------------
    void Shoot()
    {
        if (!TryConsumeRound())
        {
            if (loadedAmmo <= 0) SoundManager.Instance.PlaySFX(SoundManager.Instance.reloadCloseSound);
            return;
        }
        // Fire rate
        nextFireTime = Time.time + fireRate;
        gunAnimator.SetTrigger("Shoot");
        SoundManager.Instance.PlaySFX(SoundManager.Instance.shootSound);
        EnemyLane aimedLane = cs.GetAimedLane();

        // Find the closest enemy in the targeted lane
        BaseEnemy firstEnemy = EnemySpawner.Instance.GetFirstInLane(aimedLane);

        if (firstEnemy != null && firstEnemy.TryGetComponent<IShootable>(out var shootable))
        {
            Debug.Log("You shot it");
            if (NoiseManager.Instance != null)
            {
                NoiseManager.Instance.AddNoise(10f);
            }
            shootable.OnShot();
            return;
        }
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.AddNoise(30f);
        }
    }
    private void ToggleReload()
    {
        isReloading = !isReloading;
        holdingBullet = false; // Drop any bullet in hand if closing
        nextActionTime = Time.time + reloadStepDelay;

        gunAnimator.SetBool("IsReloading", isReloading);
        //gunAnimator.SetBool("HoldingBullet", false);

        // If closing the gun while holding a bullet in hand, hide ONLY the hand bullet.
        // Do NOT touch the chamber loop yet—let the Animation Events handle the chamber!
        if (heldBulletVisual != null)
            heldBulletVisual.SetActive(isReloading && holdingBullet);
    }

    public bool TryConsumeRound()
    {
        if (isReloading || loadedAmmo <= 0)
            return false;

        loadedAmmo--;

        return true;
    }

    private void UpdateVisuals()
    {
        // Only show chamber bullets while the cylinder is open (isReloading)
        for (int i = 0; i < chamberBulletVisuals.Length; i++)
        {
            if (chamberBulletVisuals[i] != null)
                chamberBulletVisuals[i].SetActive(cylinderVisuallyOpen && i < loadedAmmo);
        }
    }
}
