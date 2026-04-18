using TMPro;
using UnityEngine;

public class EndContentGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject EndTextPrefab;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GenerateEndContent()
    {

        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        Player player = GameObject.FindWithTag("Player").GetComponent<Player>();
        for (int i = 0; i < player.gamesDownloaded; i++)
        {
            GameObject gameName = Instantiate(EndTextPrefab, gameObject.transform.position, Quaternion.identity);
            gameName.GetComponent<TextMeshProUGUI>().text = player.games[i];
            gameName.transform.SetParent(transform);
        }
    }
}
