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
    [Header("UI References")]
    public Image noiseBarFill;
    public Color quietColor = Color.white;
    public Color loudColor = Color.red;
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
        if (ps != null && ps.currentSpeed != 0)
        {
            currentNoise += 0.1f * Time.deltaTime;
        }
        // Gradually reduce noise over time if the player is being quiet
        if (currentNoise > 0 && ps.currentSpeed == 0)
        {
            currentNoise -= noiseDecayRate * Time.deltaTime;
        }

        currentNoise = Mathf.Max(currentNoise, 0f);
        UpdateNoiseUI();
    }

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