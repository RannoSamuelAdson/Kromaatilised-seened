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
        textObject.text = games[Random.Range(0, games.Length)] + " pirated!";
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
