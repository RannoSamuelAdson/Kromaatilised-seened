using UnityEngine;

public class MenuOpenButton : MonoBehaviour
{
    public GameObject targetObject;

    public void Toggle()
    {
        Debug.Log("Toggled");
        bool isActive = !targetObject.activeSelf;
        targetObject.SetActive(isActive);

        // Pause or resume the game
        Time.timeScale = isActive ? 0f : 1f;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Toggle();
    }

}