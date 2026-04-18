using TMPro;
using UnityEngine;

public class DownloadedPopup : MonoBehaviour
{
    static string[] games = {"GTA8", "Hotspot Pirate"};

    TextMeshProUGUI textObject;
    float internalTimer = 0;
    void Start()
    {
        textObject = GetComponentInParent<TextMeshProUGUI>();
        int gameIdx = Random.Range(0, games.Length);

        textObject.text = games[gameIdx] + " pirated!";

        GameObject.FindWithTag("Player").GetComponent<Player>().games.Add(games[gameIdx]);
    }

    // Update is called once per frame
    void Update()
    {
        textObject.transform.position += new Vector3(0, 1, 0) * 30 * Time.deltaTime;
        internalTimer += Time.deltaTime;

        if (internalTimer > 2)
        {
            textObject.alpha -= Time.deltaTime;
        }
    }
}
