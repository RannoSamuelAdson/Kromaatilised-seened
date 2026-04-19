using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadedPopup : MonoBehaviour
{
    [SerializeField]
    Texture2D[] textures;

    static string[] games = {"Hotspot Pirate", "Vägilase kapsaaed", "Critter Journal", "WereWich", "RootofEvil", "Cawlector",
    "Octirion", "Organ Harvest", "Folk in the feed", "The water of lake peipsi", "The Contract", "HackerMan"};

    RawImage ImageShower;
    TextMeshProUGUI textObject;
    float internalTimer = 0;
    void Start()
    {
        textObject = GetComponentInParent<TextMeshProUGUI>();
        ImageShower = textObject.GetComponentInParent<RawImage>();
        int gameIdx = Random.Range(0, games.Length);

        textObject.text = games[gameIdx] + " pirated!";
        ImageShower.texture = textures[gameIdx];

        GameObject.FindWithTag("Player").GetComponent<Player>().games.Add(games[gameIdx]);
    }

    // Update is called once per frame
    void Update()
    {
        //textObject.transform.position += new Vector3(0, 1, 0) * 30 * Time.deltaTime;
        internalTimer += Time.deltaTime;

        if (internalTimer > 2)
        {
            textObject.alpha -= Time.deltaTime;
            Color c = ImageShower.color;
            c.a -= Time.deltaTime;
            ImageShower.color = c;
        }
    }
}
