using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Name of your game scene exactly as it appears in your project folder
    public string gameSceneName = "SampleScene";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // Loads the game!
            SceneManager.LoadScene(gameSceneName);
        }
    }
}