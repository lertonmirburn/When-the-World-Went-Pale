using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Health UI")]
    [SerializeField] private Image[] hearts;

    [Header("Noise UI")]
    [SerializeField] private Image noiseBarFill;
    [SerializeField] private Color quietColor = Color.white;
    [SerializeField] private Color loudColor = Color.red;

    [Header("Tutorial UI")]
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private GameObject qPrompt;
    [SerializeField] private GameObject ePrompt;
    private Coroutine tutorialCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // HEALTH
    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        if (hearts == null)
            return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].enabled = i < currentHealth;
        }
    }

    // NOISE
    public void UpdateNoise(float currentNoise, float maxNoise)
    {
        if (noiseBarFill == null) return;

        // Converts currentNoise into a 0.0 to 1.0 percentage
        float noisePercent = currentNoise / maxNoise;

        noiseBarFill.fillAmount = noisePercent;
        noiseBarFill.color = Color.Lerp(quietColor, loudColor, noisePercent);
    }

    // RELOAD
    public void ShowReloadTutorial()
    {
        if (qPrompt != null) qPrompt.SetActive(true);
        if (ePrompt != null) ePrompt.SetActive(true);
        UIManager.Instance?.ShowTutorial("Press R again to close the cylinder");
    }

    public void HideReloadTutorial()
    {
        if (qPrompt != null) qPrompt.SetActive(false);
        if (ePrompt != null) ePrompt.SetActive(false);
        UIManager.Instance?.HideTutorial();
    }


    // TUTORIAL
    public void ShowTutorial(string message, float duration = 3f)
    {
        if (tutorialText == null)
            return;

        if (tutorialCoroutine != null)
            StopCoroutine(tutorialCoroutine);

        tutorialText.text = message;
        tutorialText.gameObject.SetActive(true);

        tutorialCoroutine = StartCoroutine(
            HideTutorialAfter(duration)
        );
    }

    private IEnumerator HideTutorialAfter(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);

        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);

        tutorialCoroutine = null;
    }

    public void HideTutorial()
    {
        if (tutorialCoroutine != null)
        {
            StopCoroutine(tutorialCoroutine);
            tutorialCoroutine = null;
        }

        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);
    }
}