using UnityEngine;

public class VerminAI : BaseEnemy, IShootable
{
    [Header("Stats")]
    public float rushSpeed = 12f;
    public float aggroDistance = 2f;

    [Header("Audio")]
    public AudioClip walkClip;
    public AudioClip attackClip;
    public AudioClip deathClip;
    public Sprite AttackSprite;
    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        base.Start();

        if (walkClip)
        {
            PlayLoopingSound(walkClip,0.2f);
        }
    }
    void Update()
    {
        transform.Translate(Vector3.back * rushSpeed * Time.deltaTime, Space.World);
        float distanceToPlayer = transform.position.z - player.position.z;
        // Check if it reached the player
        if (distanceToPlayer <= aggroDistance && distanceToPlayer >= -2f)
        {
            ExecutePlayerInteraction();
        }

        if (distanceToPlayer < -3f)
        {
            if (EnemySpawner.Instance != null)
                EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);

            Destroy(gameObject);
        }
    }
    protected override void ExecutePlayerInteraction()
    {
        Debug.Log("Vermin attacked you! -1 Health");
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
        if (deathClip != null)
        {
            SoundManager.Instance.PlaySFX(deathClip);
        }
        Debug.Log("You shot Vermin");
        Destroy(gameObject);
    }
}
