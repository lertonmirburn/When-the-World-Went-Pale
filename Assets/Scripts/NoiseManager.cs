using UnityEngine;

public class NoiseManager : MonoBehaviour
{
    // The Singleton instance allows any script to call NoiseManager.Instance
    public static NoiseManager Instance { get; private set; }

    [Header("Noise Meter Settings")]
    public float currentNoise = 0f;
    public float maxNoise = 100f;
    public float noiseDecayRate = 5f; 

    void Awake()
    {
        // Set up the Singleton
        if (Instance == null) 
            Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        // Gradually reduce noise over time if the player is being quiet
        if (currentNoise > 0)
        {
            currentNoise -= noiseDecayRate * Time.deltaTime;
            currentNoise = Mathf.Max(currentNoise, 0f); 
        }
    }

    // Other scripts call this to spike the meter
    public void AddNoise(float amount)
    {
        currentNoise += amount;
        currentNoise = Mathf.Min(currentNoise, maxNoise); 
    }
}