using UnityEngine;
using UnityEngine.UI;
public class NoiseManager : MonoBehaviour
{
    // The Singleton instance allows any script to call NoiseManager.Instance
    public static NoiseManager Instance { get; private set; }

    [Header("Noise Meter Settings")]
    public float currentNoise = 0f;
    public float maxNoise = 100f;
    public float noiseDecayRate = 0.5f;
    private PlayerScript ps;

    void Awake()
    {
        // Set up the Singleton
        if (Instance == null) 
            Instance = this;
        else Destroy(gameObject);

        ps = FindFirstObjectByType<PlayerScript>();
    }

    void Update()
    {
        if (ps != null && ps.currentSpeed > 3)
        {
            currentNoise += 2f * Time.deltaTime;
        }

        // Gradually reduce noise over time if the player is being quiet
        if (currentNoise > 0 && ps.currentSpeed == 0)
        {
            currentNoise -= noiseDecayRate * Time.deltaTime;
        }

        currentNoise = Mathf.Max(currentNoise, 0f);
        UIManager.Instance.UpdateNoise(currentNoise,maxNoise);
    }

    public void AddNoise(float amount)
    {
        currentNoise += amount;
        currentNoise = Mathf.Min(currentNoise, maxNoise);
        // currentNoise = Mathf.Clamp(currentNoise + amount, 0f, maxNoise);
        UIManager.Instance.UpdateNoise(currentNoise, maxNoise);
    }
}