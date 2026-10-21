using UnityEngine;
using UnityEngine.UI;
public class NoiseManager : MonoBehaviour
{
    // The Singleton instance allows any script to call NoiseManager.Instance
    public static NoiseManager Instance { get; private set; }

    [Header("Noise Meter Settings")]
    public float currentNoise = 0f;
    public float maxNoise = 100f;
    public float noiseDecayRate = 2f;
    [Header("UI References")]
    public Image noiseBarFill;
    public Color quietColor = Color.white;
    public Color loudColor = Color.red;
    private AutoRunner ar;

    void Awake()
    {
        // Set up the Singleton
        if (Instance == null) 
            Instance = this;
        else Destroy(gameObject);

        ar = FindFirstObjectByType<AutoRunner>();
    }

    void Update()
    {
        if (ar != null && ar.currentSpeed != 0)
        {
            currentNoise += noiseDecayRate * Time.deltaTime;
        }
        // Gradually reduce noise over time if the player is being quiet
        if (currentNoise > 0 && ar.currentSpeed == 0)
        {
            currentNoise -= noiseDecayRate * Time.deltaTime;
        }

        currentNoise = Mathf.Max(currentNoise, 0f);
        UpdateNoiseUI();
    }

    // Other scripts call this to spike the meter
    public void AddNoise(float amount)
    {
        currentNoise += amount;
        currentNoise = Mathf.Min(currentNoise, maxNoise);
        // currentNoise = Mathf.Clamp(currentNoise + amount, 0f, maxNoise);
        UpdateNoiseUI();
    }

    private void UpdateNoiseUI()
    {
        if (noiseBarFill == null) return;

        // Converts currentNoise into a 0.0 to 1.0 percentage
        float noisePercent = currentNoise / maxNoise;

        noiseBarFill.fillAmount = noisePercent;
        noiseBarFill.color = Color.Lerp(quietColor, loudColor, noisePercent);
    }
}