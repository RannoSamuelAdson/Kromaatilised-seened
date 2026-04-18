using System;
using TMPro;
using UnityEngine;
public enum GameState
{
    Lose,
    Win
}

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    public static event Action OnTimerEnd;
    public GameObject SuccessEndPanel;

    // timer will count down time from a specified amount. when game is paused it shall not count time because why would it.
    // when timer runs 0 it will send an action saying everything is over we are all dead
    // when it feels like it it will either play some sound effect or mess with lantern lights (TODO)

    public float initialTime;
    public float gameTimer;
    bool timerActive = true;
    private GameState gameState;
    public AudioManager audioManager;


    public void ActivateSuccessEndPanel()
    {
        SuccessEndPanel.SetActive(true);

        GameObject.FindWithTag("EndContent").GetComponent<EndContentGenerator>().GenerateEndContent();
        audioManager.PlayEndSucessSounds();

        // Pause or resume the game
        Time.timeScale = 0f;
    }
    private void ResetTimer(bool finished)
    {
        if (finished)
            gameTimer = initialTime;
    }

    void Update()
    {
        if (timerActive)
        {
            gameTimer -= Time.deltaTime;
            UpdateTimerDisplay(gameTimer);
            if (gameTimer <= 0f)
            {
                ActivateSuccessEndPanel();
                OnTimerEnd?.Invoke();
                gameTimer = initialTime + 1f;
                timerActive = false;
            }
        }
    }

    void UpdateTimerDisplay(float time)
    {
        time = Mathf.Max(0, time);
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
