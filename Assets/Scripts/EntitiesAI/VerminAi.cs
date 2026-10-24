using UnityEngine;

public class VerminAI : BaseEnemy, IShootable
{
    [Header("Stats")]
    public float rushSpeed = 12f;
    public float aggroDistance = 2f;

    [Header("Audio")]
    public AudioClip walkSound;
    public AudioClip attackSound;
    public AudioClip deathSound;
    public Sprite AttackSprite;
    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        base.Start();

        if (walkSound)
        {
            PlayLoopingSound(walkSound, 0.4f);
        }
    }
    void Update()
    {
        if (isAttacking || player == null) return;

        transform.Translate(Vector3.back * rushSpeed * Time.deltaTime, Space.World);
        float distanceToPlayer = transform.position.z - player.position.z;
        // Movement logic
        if (distanceToPlayer > 20f)
        {
            transform.Translate(Vector3.back * rushSpeed * Time.deltaTime, Space.World);
        }
        else
        {
            Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, rushSpeed * Time.deltaTime);
        }
        // attack logic
        if (distanceToPlayer <= aggroDistance && distanceToPlayer >= -2f)
        {
            ExecutePlayerInteraction();
        }
        else if (distanceToPlayer < -3f)
        {
            if (EnemySpawner.Instance != null)
                EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);

            Destroy(gameObject);
        }
    }
    protected override void ExecutePlayerInteraction()
    {
        TriggerStruggleAttack(AttackSprite, attackSound, Random.Range(8, 15), 4f);
    }

    public void OnShot()
    {
        if (isAttacking) return;
        if (deathSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(deathSound);
        }
        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);
        Debug.Log("You shot Vermin");
        Destroy(gameObject);
    }
}
