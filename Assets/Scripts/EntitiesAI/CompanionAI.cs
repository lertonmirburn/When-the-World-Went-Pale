using System.Collections;
using UnityEngine;

public class CompanionAI : BaseEnemy, IShootable
{
    [Header("Identity")]
    public bool isUninvited = false;

    [Header("Encounter in Fog (Before Recruitment)")]
    public float revealDistance = 25f;  // Distance when their sprite appears in the fog
    [Header("Beside Player Positioning & Slide")]
    public Vector3 besideOffset = new Vector3(-3f, 0.43f, -1.5f);      
    public Vector3 walkUpStartOffset = new Vector3(-5.5f, 0.43f, -4.5f); 
    private Vector3 currentOffset;

    [Header("Visuals & Anomaly")]
    public SpriteRenderer spriteRenderer;
    public Sprite normalSprite;
    public Sprite[] anomalySprites;
    public float minAnomalyInterval = 6f;
    public float maxAnomalyInterval = 14f;
    public float anomalyDuration = 0.45f;

    [Header("Noise Behavior")]
    public float minQuietTime = 15f;
    public float maxQuietTime = 30f;

    [Header("Audio")]
    public AudioClip[] wildSounds;
    public AudioClip[] soundsClip;
    public AudioClip[] greetSounds;

    private float crowdVolume = 0.2f;
    private float besideVolume = 0.5f;
    [HideInInspector] public bool isRecruited = false;
    [HideInInspector] public bool isBesidePlayer = false;
    private bool isMakingNoise = false;
    private float quietTimer = 0f;
    private float anomalyTimer = 0f;
    private CameraSnap cs;
    protected override void Awake()
    {
        base.Awake();
        cs = FindFirstObjectByType<CameraSnap>();
    }
    protected override void Start()
    {
        base.Start();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (normalSprite != null)
            spriteRenderer.sprite = normalSprite;

        // Start hidden in the fog until the player gets close
        //if (!isRecruited && spriteRenderer != null)
        //{
        //    PlayMonsterOneShot(SoundManager.Instance.GetRandomRandomSound(greetSounds));
        //    spriteRenderer.enabled = false;
        //}
            

        currentOffset = walkUpStartOffset;

        //ResetQuietTimer();
        ResetAnomalyTimer();
    }

    void Update()
    {
        if (player == null) return;

        if (!isRecruited)
        {
            HandleWaitingInLane();
            return;
        }

        //HandleNoiseBehavior();

        if (isUninvited && isBesidePlayer)
        {
            HandleAnomaly();
        }
    }
    void LateUpdate()
    {
        if (!isRecruited || player == null) return;
        if (isBesidePlayer)
        {
            currentOffset = Vector3.MoveTowards(currentOffset, besideOffset, 6f * Time.deltaTime);
        }
        transform.position = new Vector3(
            player.position.x + currentOffset.x,
            transform.position.y,
            player.position.z + currentOffset.z
        );
    }
    private void HandleWaitingInLane()
    {
        float distanceToPlayer = transform.position.z - player.position.z;

        // Appear visibly once the player walks close enough
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = (distanceToPlayer <= revealDistance && distanceToPlayer >= -2f);
        }

        // Only recruit when looking
        if (spriteRenderer.enabled)
        {
            if (cs != null && cs.GetAimedLane() == CurrentLane && Input.GetKeyDown(KeyCode.F))
            {
                RecruitCompanion();
                return;
            }
        }
        // If ignore
        if (distanceToPlayer < -3f)
        {
            Destroy(gameObject);
        }
    }

    private void RecruitCompanion()
    {
        isRecruited = true;

        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);
        }

        SetLane(EnemyLane.Besides);
        CompanionManager.Instance.AddCompanionToList(this);
        Debug.Log($"Offered help to {gameObject.name}! They joined your group.");
    }

    private void HandleNoiseBehavior()
    {
        if (!isMakingNoise)
        {
            quietTimer -= Time.deltaTime;
            if (quietTimer <= 0f)
            {
                isMakingNoise = true;
                if (soundsClip != null && soundsClip.Length > 0)
                {
                    int randomIndex = Random.Range(0, soundsClip.Length);
                    PlayLoopingSound(soundsClip[randomIndex], isBesidePlayer ? besideVolume : crowdVolume);
                }
            }
        }
        else
        {
            if (NoiseManager.Instance != null)
            {
                NoiseManager.Instance.AddNoise(1.5f * Time.deltaTime);
            }
        }
    }

    // Called when the player presses the Shush key while looking at them
    public void Shush()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.shushSound);
        isMakingNoise = false;
        StopLoopingSound();
        ResetQuietTimer();
        Debug.Log($"{gameObject.name} was shushed and stopped making noise.");
    }

    private void HandleAnomaly()
    {
        anomalyTimer -= Time.deltaTime;
        if (anomalyTimer <= 0f)
        {
            StartCoroutine(FlashAnomalyRoutine());
            ResetAnomalyTimer();
        }
    }

    private IEnumerator FlashAnomalyRoutine()
    {
        if (spriteRenderer != null && anomalySprites != null && anomalySprites.Length > 0)
        {
            int randomIndex = Random.Range(0, anomalySprites.Length);
            spriteRenderer.sprite = anomalySprites[randomIndex];

            yield return new WaitForSeconds(anomalyDuration);

            spriteRenderer.sprite = normalSprite;
        }
    }

    // Toggled by CompanionManager when cycling who stands beside the player
    public void SetBesideState(bool beside)
    {
        isBesidePlayer = beside;
        if (beside)
        {
            // Start back at the walk-up position so they slide into view
            currentOffset = walkUpStartOffset;
        }
        else if (spriteRenderer != null && normalSprite != null)
        {
            // Ensure sprite resets to normal if player presses Tab mid-anomaly
            spriteRenderer.sprite = normalSprite;
        }
        if (spriteRenderer != null)
            spriteRenderer.enabled = beside; // Only the active one is visible beside you

        if (isMakingNoise && enemyAudio != null)
            enemyAudio.volume = beside ? besideVolume : crowdVolume;
    }

    private void ResetQuietTimer() => quietTimer = Random.Range(minQuietTime, maxQuietTime);
    private void ResetAnomalyTimer() => anomalyTimer = Random.Range(minAnomalyInterval, maxAnomalyInterval);

    public void OnShot()
    {
        if (isUninvited)
        {
            Debug.Log("You executed the Uninvited!");
            int randomIndex = Random.Range(0,soundsClip.Length);
            SoundManager.Instance.PlaySFX(soundsClip[randomIndex]);
            NoiseManager.Instance.AddNoise(20f);
            EnemySpawner.Instance.SpawnFrightened();
        }
        else
        {
            Debug.Log("You shot an innocent NPC!");
        }

        CompanionManager.Instance.RemoveCompanion(this);
        Destroy(gameObject);
    }
    public override void StopWorking()
    {
        // If they are already recruited in your group, DO NOT destroy them during an attack!
        if (isRecruited)
        {
            return;
        }

        base.StopWorking();
    }
    protected override void ExecutePlayerInteraction() { }
}