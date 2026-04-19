using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTutorial : MonoBehaviour
{
    public void LoadGame()
    {
        Time.timeScale = 1f; // important if you paused the game
        SceneManager.LoadScene("MainGame");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
