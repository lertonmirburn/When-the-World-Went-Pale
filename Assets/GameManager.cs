using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Screens")]
    public GameObject loseMenuPanel;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Make sure the lose screen is hidden when the game loads
        if (loseMenuPanel != null)
            loseMenuPanel.SetActive(false);
    }

    void Update()
    {
        // Restart Game on Enter if dead
        if (isGameOver && Input.GetKeyDown(KeyCode.Return))
        {
            // Reloads the current game scene, giving you a fresh start!
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (loseMenuPanel != null)
            loseMenuPanel.SetActive(true); // Show Game Over screen

        // Freeze movement and stop spawns
        if (PlayerScript.Instance != null) PlayerScript.Instance.stop = true;
        if (EnemySpawner.Instance != null) EnemySpawner.Instance.StopAllSpawningAndMonsters();
    }
}