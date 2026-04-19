using System;
using System.Collections;
using System.Collections.Generic;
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
    public bool timerActive = true;
    private GameState gameState;
    public AudioManager audioManager;

    // What type of police will be spawned, in order.
    private Queue<Police.PoliceType> nextPolice = new Queue<Police.PoliceType>();
    private float nextPoliceSpawnTime = 0f;

    // Every X secounds, spawn moving hotspot
    private float nextHotspotSpawnTime = 0f;
    private float averageHotspotSpawnTime = 5f;

    bool stationaryHotspotExists = false;

    private void Start()
    {
        gameTimer = initialTime;
        nextPoliceSpawnTime = initialTime - (initialTime * 0.1f);
        nextHotspotSpawnTime += initialTime - 2f;
        nextPolice.Enqueue(Police.PoliceType.Chase);
        nextPolice.Enqueue(Police.PoliceType.Cutoff);
        nextPolice.Enqueue(Police.PoliceType.Dash);
    }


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

            PoliceSpawning();
            HotspotSpawning();
            //StationaryHotspotSpawning();
        }
    }

    void UpdateTimerDisplay(float time)
    {
        time = Mathf.Max(0, time);
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void PoliceSpawning()
    {
        if (nextPolice.Count == 0) return;
        if (gameTimer < nextPoliceSpawnTime)
        {
            nextPoliceSpawnTime -= initialTime * 0.2f;


            var nextType = nextPolice.Dequeue();
           
            Spawner.instance.SpawnPolice(nextType);
        }
        
    }

    void HotspotSpawning()
    {
        if (gameTimer < nextHotspotSpawnTime) {
            nextHotspotSpawnTime -= averageHotspotSpawnTime;

            Spawner.instance.SpawnMovingHotspot();
        }
    }


    void StationaryHotspotSpawning()
    {
        if (gameTimer < initialTime / 2 && !stationaryHotspotExists)
        {
            Spawner.instance.SpawnStationaryHotspot();
            stationaryHotspotExists = true;
        }
    }
}
