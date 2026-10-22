using UnityEngine;

public class WatcherAI : BaseEnemy, IShootable
{
    [Header("Stalker Settings")]
    [Tooltip("How many seconds the player must stare to make it vanish")]
    public float timeToBanish = 8f;

    [Tooltip("How many seconds of ignoring it before it attacks")]
    public float timeToAttack = 15f;

    [Header("Audio")]
    public AudioClip attackClip;
    public Sprite AttackSprite;
    private CameraSnap cs;
    private float watchedTimer;
    private float ignoredTimer;
    private bool hasAttacked = false;

    protected override void Awake()
    {
        base.Awake();
        cs = FindFirstObjectByType<CameraSnap>();
    }
    protected override void Start()
    {
        base.Start();

        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.StopLaneSpawning(CurrentLane);
        }
    }
    void Update()
    {
        if (hasAttacked || cs == null)
            return;

        if (cs.GetAimedLane() == CurrentLane)
        {
            // Slowly reset the attack timer while they stare it down
            ignoredTimer = Mathf.Max(0, ignoredTimer - Time.deltaTime);
            watchedTimer += Time.deltaTime;
            if (watchedTimer >= timeToBanish)
            {
                Debug.Log("Watcher vanished into the fog.");
                Destroy(gameObject);
            }
        }

        else
        {
            ignoredTimer += Time.deltaTime;

            // The banish progress slowly resets if they look away
            watchedTimer = Mathf.Max(0, watchedTimer - Time.deltaTime);

            if (ignoredTimer >= timeToAttack)
            {
                hasAttacked = true;
                ExecutePlayerInteraction();
            }
        }

    }
    void LateUpdate()
    {
        if (player == null || hasAttacked)
            return;

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            player.position.z + 60
        );
    }
    protected override void ExecutePlayerInteraction()
    {
        Debug.Log("Watcher attacked you! -1 Health");
        if (PointBlankUI.Instance != null)
        {
            PointBlankUI.Instance.TriggerAttack(AttackSprite);
        }
        if (attackClip != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(attackClip);
        }
        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.TakeDamage(1);
        }

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);

        Destroy(gameObject);
    }

    public void OnShot()
    {
        Debug.Log("You shot Stalker so it took your arm");
    }

    public void OnDestroy()
    {
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.ResumeLaneSpawning(CurrentLane);
        }
    }

}
