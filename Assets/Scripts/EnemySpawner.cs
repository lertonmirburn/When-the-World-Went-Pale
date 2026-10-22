using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }
    [Header("Entitiy Prefabs")]
    public GameObject npcPrefab;
    public GameObject frightenedPrefab;
    public GameObject watcherPrefab;
    public GameObject verminPrefab;
    public GameObject uninvitedPrefab;
    public GameObject homesickPrefab;
    [Header("Spawning Settings")]
    private Transform player;
    private float laneWidth = 20f;
    private bool stopAllSpawning = false;
    [Header("Timer Settings")]
    public float baseSpawnDelay = 30f;
    public float minimumSpawnDelay = 8f;
    private float spawnTimer = 0f;
    [Header("Shared Fog Sounds (Fright, NPC, Uninvited)")]
    public AudioClip[] wildSounds;
    public AudioClip[] FrightWildSounds;
    public AudioClip[] UninvitedWildSounds;

    // A dictionary holding a separate list of enemies for each lane, ordered by spawn time
    private Dictionary<EnemyLane, List<BaseEnemy>> laneQueues = new Dictionary<EnemyLane, List<BaseEnemy>>();
    private HashSet<EnemyLane> blockedLanes = new HashSet<EnemyLane>();
    //------------------------------INIT------------------------------
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Initialize the lists for each lane
        laneQueues[EnemyLane.Left] = new List<BaseEnemy>();
        laneQueues[EnemyLane.Center] = new List<BaseEnemy>();
        laneQueues[EnemyLane.Right] = new List<BaseEnemy>();
        laneQueues[EnemyLane.Besides] = new List<BaseEnemy>();
    }
    void Start()
    {
        if (player == null)
        {
            player = GameObject.Find("Player").transform;
        }
    }

    void Update()
    {
        if (stopAllSpawning) return;
        spawnTimer += Time.deltaTime;

        // Calculate current threshold: as noise goes up, the required delay goes down
        float noisePercent = NoiseManager.Instance.currentNoise / NoiseManager.Instance.maxNoise;
        float currentRequiredDelay = Mathf.Lerp(baseSpawnDelay, minimumSpawnDelay, noisePercent);

        if (spawnTimer >= currentRequiredDelay)
        {
            Debug.Log("spawned sth");
            PickRandomToSpawn();
            spawnTimer = 0f; // Reset timer
        }
    }

    //------------------------------SPAWNING SYSTEM------------------------------
    void PickRandomToSpawn()
    {
        switch (Random.Range(0, 4))
        {
            case 0: SpawnFrightened(); break;
            case 1: SpawnWatcher(); break;
            case 2: StartCoroutine(SpawnVermin()); break;
            case 3: SpawnUninvited(); break;
            case 4: SpawnHomesick(); break;
        }
    }

    // Monster Spawners
    void SpawnFrightened()
    {
        EnemyLane randomLane = (EnemyLane)Random.Range(0, 3);
        SpawnMonster(frightenedPrefab, randomLane);
    }

    void SpawnWatcher()
    {
        if (blockedLanes.Count > 0) return;
        EnemyLane flankLane = Random.value < 0.5f ? EnemyLane.Left : EnemyLane.Right;
        SpawnMonster(watcherPrefab, flankLane, 60f);
    }

    IEnumerator SpawnVermin()
    {
        int count = Random.Range(2, 7);
        for (int i = 0; i < count; i++)
        {
            EnemyLane randomLane = (EnemyLane)Random.Range(0, 3);
            SpawnMonster(verminPrefab, randomLane);

            yield return new WaitForSeconds(Random.Range(0.5f, 2f));
        }
    }

    void SpawnUninvited()
    {
        // 50% chance to sneak directly into the player's group and shuffle the list
        if (Random.value < 0.25f && CompanionManager.Instance.GetCount() > 0)
        {
            if (uninvitedPrefab == null) return;

            Vector3 sneakPos = new Vector3(player.position.x, 0.43f, player.position.z);
            GameObject sneakObj = Instantiate(uninvitedPrefab, sneakPos, Quaternion.identity);
            CompanionAI com = sneakObj.GetComponent<CompanionAI>();

            if (com != null)
            {
                com.isUninvited = true;
                com.isRecruited = true;
                com.SetLane(EnemyLane.Besides);

                CompanionManager.Instance.AddAndShuffle(com);
            }
            return;
        }

        // Spawn an Innocent NPC or Uninvited 
        EnemyLane randomLane = (EnemyLane)Random.Range(0, 3);
        GameObject prefabToSpawn = Random.value < 0.5f ? npcPrefab : uninvitedPrefab;

        SpawnMonster(prefabToSpawn, randomLane); 
    }

    void SpawnHomesick()
    {
        //SpawnMonster(behemothPrefab, EnemyLane.Center);
    }
    void SpawnMonster(GameObject enemyPrefab, EnemyLane lane, float spawnZ = 40f)
    {
        if (stopAllSpawning) return;
        if (blockedLanes.Contains(lane))
        {
            lane = (lane == EnemyLane.Left) ? EnemyLane.Right : EnemyLane.Left;
        }
        // Determine X position based on lane
        float xPos = 0f;
        if (lane == EnemyLane.Left) xPos = -laneWidth;
        else if (lane == EnemyLane.Right) xPos = laneWidth;
        else if (lane == EnemyLane.Besides) xPos = -laneWidth;

        Vector3 spawnPos = new Vector3(xPos, 0.43f, player.position.z + spawnZ);

        // Spawn the prefab and add to queue
        GameObject newEnemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        BaseEnemy newEnemy = newEnemyObj.GetComponent<BaseEnemy>();

        if (newEnemy != null)
        {
            newEnemy.SetLane(lane);
            laneQueues[lane].Add(newEnemy);
        }
        Debug.Log("Monster Spawned! Current Noise: " + NoiseManager.Instance.currentNoise);
    }

    //------------------------------LANE SYSTEM------------------------------
    public BaseEnemy GetFirstInLane(EnemyLane lane)
    {
        if (lane == EnemyLane.Besides && CompanionManager.Instance != null)
        {
            return CompanionManager.Instance.GetActiveCompanion();
        }
        List<BaseEnemy> queue = laneQueues[lane];

        // Clean up any null entries (enemies that already died or were destroyed)
        while (queue.Count > 0 && queue[0] == null)
        {
            queue.RemoveAt(0);
        }

        // Return the oldest living enemy in this lane
        if (queue.Count > 0)
        {
            return queue[0];
        }

        return null; // Lane is empty
    }
    public void RemoveFromLane(EnemyLane lane, BaseEnemy enemy)
    {
        if (laneQueues.ContainsKey(lane))
        {
            laneQueues[lane].Remove(enemy);
        }
    }
    public void StopLaneSpawning(EnemyLane laneToStop)
    {
        blockedLanes.Add(laneToStop);
        Debug.Log($"Stopped spawning in lane: {laneToStop}");
    }

    public void ResumeLaneSpawning(EnemyLane laneToResume)
    {
        blockedLanes.Remove(laneToResume);
        Debug.Log($"Resumed spawning in lane: {laneToResume}");
    }

    public void StopAllSpawningAndMonsters()
    {
        stopAllSpawning = true;
        spawnTimer = 0f; 

        // Stops multi-spawn coroutines like Vermin
        StopAllCoroutines();
        laneQueues[EnemyLane.Left].Clear();
        laneQueues[EnemyLane.Center].Clear();
        laneQueues[EnemyLane.Right].Clear();
        blockedLanes.Clear();

        BaseEnemy[] allMonsters = FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None);
        foreach (BaseEnemy monster in allMonsters)
        {
            if (monster != null)
            {
                monster.StopWorking();
            }
        }

        Debug.Log("All spawning stopped and all active monsters cleared!");
    }
    public void ResumeSpawning()
    {
        stopAllSpawning = false;
        Debug.Log("Attack finished! Spawning resumed.");
    }
}