using UnityEngine;

public class MenuOpenButton : MonoBehaviour
{
    public GameObject targetObject;

    public void Toggle()
    {
        bool isActive = !targetObject.activeSelf;
        targetObject.SetActive(isActive);

        // Pause or resume the game
        Time.timeScale = isActive ? 0f : 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Toggle();
        }
    }
}