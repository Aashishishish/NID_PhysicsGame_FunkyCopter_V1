using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Settings")]
    public string gameSceneName = "Game"; // Make sure this matches the actual Game Scene name!

    void Update()
    {
        // 1. Left Mouse Click (0) to Start
        
        if (Input.GetMouseButtonDown(0))
        {
            StartGame();
        }

        // 2. 'Q' key to Quit
        if (Input.GetKeyDown(KeyCode.Q))
        {
            QuitGame();
        }
    }

    void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    void QuitGame()
    {
        // This logs a message so you know it works in the Editor
        Debug.Log("Quitting Game...");
        
        // This closes the window in the final built game
        Application.Quit();
    }
}