using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadProgress : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Scrollbar bar;
    public TextMeshProUGUI percent;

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
        percent.text = player.progress.ToString() + "%";
    }
}
