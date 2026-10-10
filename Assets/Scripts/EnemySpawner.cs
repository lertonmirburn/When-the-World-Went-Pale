using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public GameObject enemyPrefab; 
    public float baseSpawnDelay = 30f; 
    public float minimumSpawnDelay = 8f;

    private float spawnTimer = 0f;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        // Calculate current threshold: as noise goes up, the required delay goes down
        float noisePercent = NoiseManager.Instance.currentNoise / NoiseManager.Instance.maxNoise;
        float currentRequiredDelay = Mathf.Lerp(baseSpawnDelay, minimumSpawnDelay, noisePercent);

        if (spawnTimer >= currentRequiredDelay)
        {
            SpawnMonster();
            spawnTimer = 0f; // Reset timer
        }
    }

    void SpawnMonster()
    {
        // TODO: Instantiate your enemy prefab around the player
        Debug.Log("Monster Spawned! Current Noise: " + NoiseManager.Instance.currentNoise);
    }
}