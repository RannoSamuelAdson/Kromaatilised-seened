using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadProgress : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Scrollbar bar;
    public TextMeshProUGUI percent;

    public GameObject downloadedPopupPrefab;
    public TutorialController tutorialController;
    public AudioManager audioManager;

    float maxProgress = 100f;

    Player player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        bar.size = player.progress / maxProgress;
        percent.text = Math.Round(player.progress, 1).ToString() + "%";
    }

    public void GameDownloadedPopup()
    {
        GameObject newPopup = Instantiate(downloadedPopupPrefab, gameObject.transform.position, Quaternion.identity);
        newPopup.SetActive(true);
        Destroy(newPopup, 3);
        tutorialController.ActivateAvoidTutorial();
        AudioManager.instance.PlaySucessfulDownloadSound();
        
    }
}
