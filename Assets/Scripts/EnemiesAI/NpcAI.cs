using UnityEngine;

public class NpcAI : BaseEnemy, IShootable
{
    [Header("Visuals & Audio")]
    public SpriteRenderer spriteRenderer;
    public AudioSource audioSource;
    public AudioClip chatterClip;

    [Header("Positioning (Beside Player at -120 deg)")]
    public float besideDistance = 5f;
    public float heightOffset = 2.77f;

    [Header("Noise Settings")]
    public float minQuietTime = 6f;
    public float maxQuietTime = 14f;
    public float noiseDuration = 5f;
    [Tooltip("Noise added per second when hidden in the group list")]
    public float listNoiseRate = 2f;
    [Tooltip("Noise added per second when actively standing beside the player")]
    public float besideNoiseRate = 8f;

    public bool IsBesidePlayer { get; private set; }
    public bool IsMakingNoise { get; private set; }
    public virtual bool IsUninvited => false; // Overridden by UninvitedAI

    private float noiseTimer;
    private float activeNoiseTimeRemaining;

    protected override void Start()
    {
        base.Start();
        ResetNoiseTimer();
    }

    protected virtual void Update()
    {
        HandleNoiseLogic();
    }

    void LateUpdate()
    {
        if (player == null || !IsBesidePlayer) return;

        // Places the character directly in line with CameraSnap's -120 degree "Beside" angle
        Vector3 besideDirection = Quaternion.Euler(0f, -120f, 0f) * Vector3.forward;
        Vector3 targetPos = player.position + (besideDirection * besideDistance);
        targetPos.y = heightOffset;

        transform.position = targetPos;
    }

    private void HandleNoiseLogic()
    {
        if (!IsMakingNoise)
        {
            noiseTimer -= Time.deltaTime;
            if (noiseTimer <= 0f)
            {
                StartMakingNoise();
            }
        }
        else
        {
            activeNoiseTimeRemaining -= Time.deltaTime;

            // Add small noise if in the list, or noticeable noise if beside the player
            float currentRate = IsBesidePlayer ? besideNoiseRate : listNoiseRate;
            if (NoiseManager.Instance != null)
            {
                NoiseManager.Instance.AddNoise(currentRate * Time.deltaTime);
            }

            if (activeNoiseTimeRemaining <= 0f)
            {
                StopMakingNoise();
            }
        }
    }

    private void StartMakingNoise()
    {
        IsMakingNoise = true;
        activeNoiseTimeRemaining = noiseDuration;

        if (audioSource != null && chatterClip != null)
        {
            audioSource.clip = chatterClip;
            audioSource.loop = true;
            audioSource.volume = IsBesidePlayer ? 1.0f : 0.25f; // Noticeable beside you, faint in list
            audioSource.Play();
        }
    }

    public void Shush()
    {
        if (!IsMakingNoise) return;

        Debug.Log($"Shushed {gameObject.name}!");
        StopMakingNoise();
    }

    private void StopMakingNoise()
    {
        IsMakingNoise = false;
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        ResetNoiseTimer();
    }

    private void ResetNoiseTimer()
    {
        noiseTimer = Random.Range(minQuietTime, maxQuietTime);
    }

    // Called by EnemySpawner when switching which follower is visible beside the player
    public void SetBesideState(bool isBeside)
    {
        IsBesidePlayer = isBeside;

        if (spriteRenderer != null)
            spriteRenderer.enabled = isBeside;

        // Immediately adjust volume if they are currently making noise when you switch to/from them
        if (IsMakingNoise && audioSource != null)
        {
            audioSource.volume = isBeside ? 1.0f : 0.25f;
        }
    }

    public virtual void OnShot()
    {
        Debug.Log("You shot an innocent NPC!");
        EnemySpawner.Instance.RemoveFollower(this);
        Destroy(gameObject);
    }

    protected override void ExecutePlayerInteraction() { }
}