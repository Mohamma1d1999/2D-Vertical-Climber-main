using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    // ==================== VARIABLES ====================

    [Header("Panels")]
    public GameObject pausePanel;   // Pause menu panel
    public GameObject deathPanel;   // Death screen panel
    public GameObject winPanel;     // Win screen panel

    [Header("Button References")]
    public Button pauseRestartButton;  // Restart button in pause menu
    public Button pauseQuitButton;     // Quit button in pause menu
    public Button deathRestartButton;  // Restart button in death screen
    public Button deathQuitButton;     // Quit button in death screen
    public Button winRestartButton;    // Restart button in win screen
    public Button quitRestartButton;   // Quit button in win screen

    // Private variables
    private bool isPaused = false;  // Is game currently paused?
    private bool isDead = false;    // Is player currently dead?

    // ==================== START ====================
    private void Start()
    {
        // Make sure all panels are hidden at start
        pausePanel.SetActive(false);
        deathPanel.SetActive(false);
        winPanel.SetActive(false);

        // Make sure time is running at start
        Time.timeScale = 1f;

        // Add button click listeners
        pauseRestartButton.onClick.AddListener(RestartGame);
        pauseQuitButton.onClick.AddListener(QuitGame);
        deathRestartButton.onClick.AddListener(RestartGame);
        deathQuitButton.onClick.AddListener(QuitGame);
        winRestartButton.onClick.AddListener(RestartGame);
        quitRestartButton.onClick.AddListener(RestartGame);
    }

    // ==================== UPDATE ====================
    private void Update()
    {
        // Toggle pause menu with Escape key (only when not dead)
        if (Input.GetKeyDown(KeyCode.Escape) && !isDead)
        {
            TogglePause();
        }
    }

    // ==================== PAUSE ====================
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            // Pause the game
            pausePanel.SetActive(true);
            StartCoroutine(FreezeAfterFrame());
        }
        else
        {
            // Resume the game
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
        }
    }

    // ==================== SHOW PANELS ====================

    // Show death panel when player dies
    public void ShowDeathPanel()
    {
        isDead = true;
        deathPanel.SetActive(true);
        StartCoroutine(FreezeAfterFrame());
    }

    // Show win panel when player wins
    public void ShowWinPanel()
    {
        winPanel.SetActive(true);
        StartCoroutine(FreezeAfterFrame());
    }

    // Freeze game after one frame so UI buttons still work
    IEnumerator FreezeAfterFrame()
    {
        yield return new WaitForEndOfFrame();
        Time.timeScale = 0f;
    }

    // ==================== BUTTONS ====================

    // Restart the current scene — public so Unity Inspector can see it
    public void RestartGame()
    {
        // Reset timescale before reloading
        Time.timeScale = 1f;
        isDead = false;
        isPaused = false;

        // Reload current scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    // Quit the game — public so Unity Inspector can see it
    public void QuitGame()
    {
        // Reset timescale before quitting
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}