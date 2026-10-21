using UnityEngine;

public class WatcherAI : BaseEnemy, IShootable
{
    [Header("Stalker Settings")]
    [Tooltip("How many seconds the player must stare to make it vanish")]
    public float timeToBanish = 8f;

    [Tooltip("How many seconds of ignoring it before it attacks")]
    public float timeToAttack = 15f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip warningScream;

    private CameraSnap cs;
    private float watchedTimer;
    private float ignoredTimer;
    private bool hasAttacked = false;

    void Awake()
    {
        cs = FindFirstObjectByType<CameraSnap>();
    }
    protected override void Start()
    {
        base.Start(); 

        //if (audioSource && warningScream)
        //{
        //    audioSource.PlayOneShot(warningScream);
        //}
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
        Debug.Log("Watcher took your arm!");
    }

    public void OnShot()
    {
        Debug.Log("You shot Stalker so it took your arm");
    }

}
