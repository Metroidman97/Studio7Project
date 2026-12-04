using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;

public class EndlessModeTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI highScoreText;

    private float elapsedTime;
    private bool isRunning = false;

    private float highScore;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);

        timerText.text = string.Format("Current Time: {0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }

    public void StartTimer() => isRunning = true;
    public void StopTimer() => isRunning = false;
    public void ResetTimer()
    {
        isRunning = false;
        elapsedTime = 0f;
        UpdateTimerDisplay();
    }

    public float GetTime()
    {
        return elapsedTime;
    }

    public void DisplayHighScore(float highScore)
    {
        if (highScore != float.NaN)
        {
            int minutes = Mathf.FloorToInt(highScore / 60f);
            int seconds = Mathf.FloorToInt(highScore % 60f);
            int milliseconds = Mathf.FloorToInt((highScore * 100f) % 100f);

            highScoreText.text = string.Format("High Score: {0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
        }
        else
        {
            highScoreText.text = "";
        }
    }
}
