using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Required for TextMeshPro!

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Screens")]
    public GameObject loseMenuPanel;
    public GameObject winMenuPanel;
    public GameObject pauseMenuPanel;

    [Header("UI Text Elements")]
    public TMP_Text deathReasonText; // Drag your "Killed by..." Text object here!

    private bool isGameOver = false;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (loseMenuPanel != null) loseMenuPanel.SetActive(false);
        if (winMenuPanel != null) winMenuPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Return))
        {
            RestartLevel();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                PlayerScript.Instance.stop = false;
                isPaused = false;
                Time.timeScale = 1f; 

                if (pauseMenuPanel != null)
                {
                    pauseMenuPanel.SetActive(false);
                }
            }
            else
            {
                PlayerScript.Instance.stop = true;
                isPaused = true;
                Time.timeScale = 0f; 

                if (pauseMenuPanel != null)
                {
                    pauseMenuPanel.SetActive(true);
                }
            }
        }
    }

    // Now requires a string telling it what killed you
    public void TriggerLose(string killerName)
    {
        if (isGameOver) return;
        isGameOver = true;

        // Update the text before showing the panel
        if (deathReasonText != null)
        {
            deathReasonText.text = "Killed by: " + killerName;
        }

        if (loseMenuPanel != null)
            loseMenuPanel.SetActive(true);

        FreezeGame();
    }

    public void TriggerWin()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (winMenuPanel != null)
            winMenuPanel.SetActive(true);

        FreezeGame();
    }

    private void FreezeGame()
    {
        if (PlayerScript.Instance != null) PlayerScript.Instance.stop = true;
        if (EnemySpawner.Instance != null) EnemySpawner.Instance.StopAllSpawningAndMonsters();

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopAllAudio();
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}