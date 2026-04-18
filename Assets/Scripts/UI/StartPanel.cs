using UnityEngine;

public class StartPanel : MonoBehaviour
{
    public void CloseStartPanel()
    {
        this.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
