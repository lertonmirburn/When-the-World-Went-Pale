using UnityEngine;

public class HomesickAI : BaseEnemy
{
    [Header("Behemoth Settings")]
    [Tooltip("If the player moves this many meters, they die.")]
    public float maxAllowedMovement = 20f;

    [Tooltip("How many seconds the player must freeze to survive.")]
    public float timeToSurvive;

    [Header("Audio & UI")]
    public AudioClip heavyStompLoop;

    private float startPlayerZ;
    private float timer = 0f;
    public float shakeIntensity = 0.2f;
    private CameraSnap cs;
    protected override void Awake()
    {
        base.Awake();
        cs = FindFirstObjectByType<CameraSnap>();
    }

    protected override void Start()
    {
        base.Start();
        timeToSurvive = Random.Range(10, 21);
        if (enemyAudio != null)
        {
            enemyAudio.spatialBlend = 0f;
            // Start the footsteps entirely in the right ear
            enemyAudio.panStereo = 1f;
        }
        PlayLoopingSound(heavyStompLoop, 1f);

        if (cs != null)
        {
            cs.TriggerShake(timeToSurvive, shakeIntensity);
        }
        else
        {
            Debug.LogError("HomesickAI could not find CameraSnap in the scene!");
        }

        if (player != null)
        {
            startPlayerZ = player.position.z;
        }

        isAttacking = true;
        if (EnemySpawner.Instance != null)
        {
            // This instantly wipes all other monsters off the street
            EnemySpawner.Instance.StopAllSpawningAndMonsters();
        }
        isAttacking = false;
    }

    void Update()
    {
        if (player == null || isAttacking) return;

        float distanceMoved = Mathf.Abs(player.position.z - startPlayerZ);

        if (distanceMoved >= maxAllowedMovement)
        {
            ExecutePlayerInteraction();
        }
        else
        {
            timer += Time.deltaTime;

            // --- AUDIO PANNING ---
            // Smoothly shifts the sound from 1f (Right) to -1f (Left) as the timer counts up
            if (enemyAudio != null)
            {
                enemyAudio.panStereo = Mathf.Lerp(1f, -1f, timer / timeToSurvive);
            }

            if (timer >= timeToSurvive)
            {
                Debug.Log("Homesick wanders away into the deep fog. You survived.");

                if (EnemySpawner.Instance != null)
                {
                    // Starts the normal game back up
                    EnemySpawner.Instance.ResumeSpawning();
                }

                Destroy(gameObject);
            }
        }
    }

    protected override void ExecutePlayerInteraction()
    {
        Debug.Log("You moved too much! Homesick CRUSHED you!");

        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.TakeDamage(99,"Homeick");
        }

        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        if (cs != null)
        {
            cs.StopShake();
        }
    }
}