using UnityEngine;

public class RevolverReloadController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject heldBulletVisual;
    [SerializeField]
    private GameObject[] chamberBulletVisuals =
        new GameObject[6];

    [Header("Starting Ammo")]
    [SerializeField] private int startingLoadedAmmo = 6;

    private int loadedAmmo;
    private bool holdingBullet;
    private bool actionInProgress;
    private bool pendingExit;

    public bool IsReloading { get; private set; }

    public int LoadedAmmo => loadedAmmo;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("RevolverReloadController needs an Animator.");
            enabled = false;
            return;
        }

        loadedAmmo = Mathf.Clamp(
            startingLoadedAmmo, 0, chamberBulletVisuals.Length);

        if (heldBulletVisual != null)
            heldBulletVisual.SetActive(false);

        UpdateChamberVisuals();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!IsReloading)
                BeginReload();
            else if (actionInProgress)
                pendingExit = true;
            else
                BeginClose();

            return;
        }

        if (!IsReloading || actionInProgress)
            return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!holdingBullet &&
                loadedAmmo < chamberBulletVisuals.Length)
            {
                actionInProgress = true;
                animator.SetTrigger("TakeBullet");
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (holdingBullet &&
                loadedAmmo < chamberBulletVisuals.Length)
            {
                actionInProgress = true;
                animator.SetTrigger("InsertBullet");
            }
        }
    }

    private void BeginReload()
    {
        IsReloading = true;
        actionInProgress = true;
        pendingExit = false;

        animator.SetTrigger("StartReload");
    }

    private void BeginClose()
    {
        pendingExit = false;
        actionInProgress = true;

        animator.SetTrigger("EndReload");
    }

    // Animation Event: opening animation finishes.
    public void OnReloadOpenFinished()
    {
        FinishReloadAction();
    }

    // Animation Event: the bullet reaches the player's hand.
    public void TakeBulletFromReserve()
    {
        if (!IsReloading || holdingBullet ||
            loadedAmmo >= chamberBulletVisuals.Length)
            return;

        holdingBullet = true;

        if (heldBulletVisual != null)
            heldBulletVisual.SetActive(true);
    }

    // Animation Event: the bullet enters the cylinder.
    public void InsertHeldBullet()
    {
        if (!IsReloading || !holdingBullet ||
            loadedAmmo >= chamberBulletVisuals.Length)
            return;

        holdingBullet = false;
        loadedAmmo++;

        if (heldBulletVisual != null)
            heldBulletVisual.SetActive(false);

        UpdateChamberVisuals();
    }

    // Animation Event: take/insert animation finishes.
    public void OnReloadActionFinished()
    {
        FinishReloadAction();
    }

    private void FinishReloadAction()
    {
        actionInProgress = false;

        if (pendingExit)
            BeginClose();
    }

    // Animation Event: closing animation finishes.
    public void OnReloadCloseFinished()
    {
        // An uninserted bullet is simply discarded visually.
        holdingBullet = false;

        if (heldBulletVisual != null)
            heldBulletVisual.SetActive(false);

        IsReloading = false;
        actionInProgress = false;
        pendingExit = false;
    }

    // Called by GunController when firing.
    public bool TryConsumeRound()
    {
        if (IsReloading || loadedAmmo <= 0)
            return false;

        loadedAmmo--;
        UpdateChamberVisuals();

        return true;
    }

    private void UpdateChamberVisuals()
    {
        for (int i = 0; i < chamberBulletVisuals.Length; i++)
        {
            if (chamberBulletVisuals[i] != null)
                chamberBulletVisuals[i].SetActive(i < loadedAmmo);
        }
    }
}