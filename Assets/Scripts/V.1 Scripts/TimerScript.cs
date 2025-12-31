using UnityEngine;
using TMPro; // Required for TextMeshPro

public class TimerScript : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Drag your TMP object here
    private float timeElapsed = 0;
    public bool isTimerRunning = true;

    void Update()
    {
        if (isTimerRunning)
        {
            // Time.deltaTime adds the time passed between frames
            timeElapsed += Time.deltaTime;
            DisplayTime(timeElapsed);
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        // Math to calculate minutes and seconds
        float minutes = Mathf.FloorToInt(timeToDisplay / 60); 
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        // Format the string as 00:00
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}