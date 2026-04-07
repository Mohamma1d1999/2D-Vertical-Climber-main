using UnityEngine;
using TMPro; // For TextMeshProUGUI

public class GameTimer : MonoBehaviour
{
    public float totalTime = 60f; // Set time limit in seconds
    private float timeRemaining;
    public TextMeshProUGUI timerText;

    private bool timerRunning = true;

    private GameUIManager uiManager;

    void Start()
    {
        timeRemaining = totalTime;
        uiManager = FindObjectOfType<GameUIManager>();
    }

    void Update()
    {
        if (timerRunning)
        {
            timeRemaining -= Time.deltaTime;
            timeRemaining = Mathf.Max(0, timeRemaining);
            UpdateTimerDisplay();

            if (timeRemaining <= 0)
            {
                TimerEnded();
            }
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    void TimerEnded()
    {
        timerRunning = false;
        Debug.Log("Time's up! You died.");

        if (uiManager != null)
        {
            uiManager.ShowDeathPanel();
        }

        Time.timeScale = 0f;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }
}
