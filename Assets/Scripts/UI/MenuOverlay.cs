using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MenuOverlay : MonoBehaviour
{

    public GameObject SettingsPanel;
    public GameObject CreditsPanel;
    public void ToggleSettings()
    {
        bool isActive = !SettingsPanel.activeSelf;
        SettingsPanel.SetActive(isActive);
    }
    public void ToggleCredits()
    {
        bool isActive = !CreditsPanel.activeSelf;
        CreditsPanel.SetActive(isActive);
    }
    public void CloseGame()
    {
        Debug.Log("Quitting game...");

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

}
