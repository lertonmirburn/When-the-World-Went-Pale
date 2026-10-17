using UnityEngine;

public class VerminAI : BaseEnemy, IShootable
{
    [Header("Stats")]
    public float rushSpeed = 12f;
    public float aggroDistance = 2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip warningScream;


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
    protected override void ExecutePlayerInteraction()
    {
        Debug.Log("Charger snapped your neck!");
    }

    public void OnShot()
    {
        Debug.Log("You shot Charger");
        Destroy(gameObject);
    }
}
