using UnityEngine;
using System.Collections;

public class FrightAI : BaseEnemy, IShootable, IHearNoise
{
    [Header("Stats")]
    public float revealDistance = 25f;
    public float minWaitTime = 5f;
    public float maxWaitTime = 10f;
    private float waitTime;

    public SpriteRenderer spriteRenderer;
    [Header("Audio")]
    public AudioClip warningScream;
    public AudioClip[] wildSounds;
    public AudioClip rushingSound;
    public AudioClip attackSound;
    [Header("Attack UI")]
    public Sprite AttackSprite;
    private bool isRushing = false;
    private float timer = 0f;
    private bool hasAttacked = false;
    protected override void Awake()
    {
        base.Awake();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }
    protected override void Start()
    {
        base.Start();
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        PlayMonsterOneShot(SoundManager.Instance.GetRandomRandomSound(wildSounds));

        waitTime = Random.Range(minWaitTime, maxWaitTime);
    }

    void Update()
    {
        if (player == null || hasAttacked) return;
        if (!isRushing)
        {
            // Wait in the fog
            timer += Time.deltaTime;
            if (timer >= waitTime)
            {
                TriggerRush();
            }
        }
    }
    // ATTACK
    private void TriggerRush()
    {
        if (isRushing) return;

        isRushing = true;
        StartCoroutine(RushSequenceRoutine());
    }
    private IEnumerator RushSequenceRoutine()
    {
        if (warningScream != null)
            PlayMonsterOneShot(warningScream);

        if (rushingSound != null)
            PlayMonsterOneShot(rushingSound);
        yield return new WaitForSeconds(2.5f);

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                player.position.z + 20f
            );
        }

        yield return new WaitForSeconds(0.5f);

        if (!hasAttacked)
        {
            hasAttacked = true;
            ExecutePlayerInteraction();
        }
    }

    protected override void ExecutePlayerInteraction()
    {
        TriggerStruggleAttack(AttackSprite, attackSound, Random.Range(10, 20), 4f);
    }

    public void OnShot()
    {
        Debug.Log("You shot Charger");
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);
        }

        Destroy(gameObject);
    }
    public void OnNoiseDetected(Vector3 location)
    {
        // if a loud noise happens, the Charger could skip its wait timer
        if (!isRushing)
        {
            TriggerRush();
            Debug.Log("Noise startled the Charger into rushing early!");
        }
    }


}
