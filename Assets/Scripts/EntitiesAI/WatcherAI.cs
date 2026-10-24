using UnityEngine;

public class WatcherAI : BaseEnemy, IShootable
{
    [Header("Stalker Settings")]
    [Tooltip("How many seconds the player must stare to make it vanish")]
    public float timeToBanish = 8f;

    [Tooltip("How many seconds of ignoring it before it attacks")]
    public float timeToAttack = 12f;

    [Header("Audio")]
    public AudioClip attackSound;
    public Sprite AttackSprite;
    public Animator animator;
    private CameraSnap cs;
    private float watchedTimer;
    private float ignoredTimer;
    private bool hasAttacked = false;
    private int currentAnimState = 3;

    protected override void Awake()
    {
        base.Awake();
        cs = FindFirstObjectByType<CameraSnap>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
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
        if (hasAttacked || cs == null || (isAttacking))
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
        UpdateAnimationState();

    }
    private void UpdateAnimationState()
    {
        if (animator == null) return;

        float timeLeft = timeToAttack - ignoredTimer;
        int targetState = 3;

        if (timeLeft <= 3f)
            targetState = 3; 
        
        else if (timeLeft <= 8f)
            targetState = 2; 
        
        else
            targetState = 1; 
        

        // Only tell the Animator to play if the state actually needs to change
        if (targetState != currentAnimState)
        {
            currentAnimState = targetState;
            animator.Play("state" + targetState);
        }
    }
    void LateUpdate()
    {
        if (player == null || hasAttacked || isAttacking)
            return;

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            player.position.z + 60
        );
    }
    protected override void ExecutePlayerInteraction()
    {
        if (animator != null) animator.Play("state4");
        TriggerStruggleAttack(AttackSprite, attackSound, Random.Range(15, 26), 5f, 2, false);
    }

    public void OnShot()
    {
        if (isAttacking) return; 

        if (animator != null) animator.Play("state4");
        TriggerStruggleAttack(AttackSprite, attackSound, Random.Range(15, 26), 5f, 2, false);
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
