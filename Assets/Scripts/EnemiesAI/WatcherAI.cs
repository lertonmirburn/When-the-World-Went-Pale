using Unity.VisualScripting;
using UnityEngine;

public class StalkerAI : BaseEnemy, IShootable
{
    [Header("Stats")]
    public float watchTime = 8f;
    public float aggroTime = 20f;
    public float aggroDistance = 2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip warningScream;

    private CameraSnap cs;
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
            watchTime -= Time.deltaTime;
            if (watchTime <= 0)
            {
                Destroy(gameObject);
            }
        }

        else
        {
            watchTime += Time.deltaTime;
        }

        if (watchTime > aggroTime)
        {
            hasAttacked = true;
            ExecutePlayerInteraction();
        }

    }
    void LateUpdate()
    {
        if (player == null)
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
