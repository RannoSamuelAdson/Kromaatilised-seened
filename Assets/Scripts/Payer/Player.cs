using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    static public Player instance;

    public float MoveSpeed = 1.0f;
    public float progress = 0;
    public int gamesDownloaded = 0;
    public AudioManager audioManager;
    public GameObject FailurePanel;
    
    public List<string> games = new List<string>();

    private void Start()
    {
        instance = this;
    }

    void Update()
    {
        Movement();
        UpdateProgress();
    }


    // player input movement
    void Movement()
    {
        Vector2 dir = new Vector2();
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            dir.y = 1;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            dir.y = -1;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            dir.x = 1;
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            dir.x = -1;
        }
        GetComponent<Rigidbody>().MovePosition(transform.position + new Vector3(dir.x, 0.0f, dir.y) * MoveSpeed);
    }


    void UpdateProgress() 
    {
        if (progress > 100)
        {
            progress = 0;
            gamesDownloaded += 1;
            GameObject.FindWithTag("DownloadCanvas").GetComponent<DownloadProgress>().GameDownloadedPopup();
            audioManager.PlaySucessfulDownloadSound();
        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Police")
        {
            Debug.Log("Bonk!");  
            FailurePanel.SetActive(true);
            audioManager.PlayFailedEndSounds();
            Time.timeScale = 0f;
        }
    }

}
