using UnityEngine;

public class ChargerAI : BaseEnemy, IShootable, IHearNoise
{
    [Header("Stats")]
    public float rushSpeed = 12f;
    public float waitBeforeRush = 5f;
    public float aggroDistance = 2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip warningScream;

    private bool isRushing = false; 
    private float timer = 0f;

    protected override void Start()
    {
        base.Start(); 

        if (audioSource && warningScream)
        {
            audioSource.PlayOneShot(warningScream);
        }
    }
    void Update()
    {
        if (!isRushing)
        {
            // Wait in the fog
            timer += Time.deltaTime;
            if (timer >= waitBeforeRush)
            {
                isRushing = true;
            }
        }
        else
        {
            // Charges at player
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; // Keep movement strictly horizontal

            transform.Translate(direction * rushSpeed * Time.deltaTime, Space.World);

            // Check if it reached the player
            if (Vector3.Distance(transform.position, player.position) < aggroDistance)
            {
                ExecutePlayerInteraction();
            }
        }


    }
    protected override void ExecutePlayerInteraction()
    {
        Debug.Log("Charger snapped your neck!");
    }

    public void OnShot()
    {
        Debug.Log("You shot Charger");
        Destroy(gameObject);
    }
    public void OnNoiseDetected(Vector3 location)
    {
        // Reacts to noise[cite: 1]
        // Example logic: if a loud noise happens, the Charger could skip its wait timer
        if (!isRushing)
        {
            isRushing = true;
            Debug.Log("Noise startled the Charger into rushing early!");
        }
    }
}
