using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 
using UnityEngine.UI; // REQUIRED for accessing Buttons

public class RestartGame : MonoBehaviour
{
    public static RestartGame instance;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";
    public string gameSceneName = "V.2";

    // Internal variables
    private GameObject gameOverPanel;
    private TextMeshProUGUI finalTimeText;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f; 

        // 1. Find the Panel
        gameOverPanel = GameObject.Find("GameOverPanel");

        if (gameOverPanel != null)
        {
            // 2. Find the Text
            finalTimeText = gameOverPanel.GetComponentInChildren<TextMeshProUGUI>();

            // 3. AUTO-WIRE THE BUTTONS (The Fix)
            // We look for the buttons inside the panel by their specific names.
            // This replaces the manual "On Click" drag-and-drop.
            
            Transform panelTrans = gameOverPanel.transform;

            // Find Restart Button
            Transform restartTrans = panelTrans.Find("End_RestartBtn");
            if (restartTrans != null)
            {
                Button restartBtn = restartTrans.GetComponent<Button>();
                restartBtn.onClick.RemoveAllListeners(); // Clear old links
                restartBtn.onClick.AddListener(RestartLevel); // Add new link
            }

            // Find Menu Button
            Transform menuTrans = panelTrans.Find("End_MenuBtn");
            if (menuTrans != null)
            {
                Button menuBtn = menuTrans.GetComponent<Button>();
                menuBtn.onClick.RemoveAllListeners();
                menuBtn.onClick.AddListener(ToMainMenu);
            }

            // 4. Hide Panel
            gameOverPanel.SetActive(false); 
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) RestartLevel();
        if (Input.GetKeyDown(KeyCode.Escape)) ToMainMenu();
        if (Input.GetKeyDown(KeyCode.Q)) Application.Quit();
        if (Input.GetKeyDown(KeyCode.Return)) SceneManager.LoadScene(gameSceneName);
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel == null) gameOverPanel = GameObject.Find("GameOverPanel");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();

            if (finalTimeText == null) finalTimeText = gameOverPanel.GetComponentInChildren<TextMeshProUGUI>();
            
            if (finalTimeText != null)
            {
                float rawTime = Time.timeSinceLevelLoad;
                float minutes = Mathf.FloorToInt(rawTime / 60);
                float seconds = Mathf.FloorToInt(rawTime % 60);
                finalTimeText.text = string.Format("You Survived: {0:00}:{1:00}", minutes, seconds);
            }
        }
        Time.timeScale = 0f; 
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(mainMenuSceneName);
    }
}