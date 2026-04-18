using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("SFX")]
    public AudioClip[] buttonSounds;

    [Header("UI")]
    public Button[] buttons;
    public Slider volumeSlider;
    public Toggle muteToggle;

    private bool isMuted = false;

    void Start()
    {
        // Hook all buttons
        foreach (Button b in buttons)
        {
            b.onClick.AddListener(PlayRandomButtonSound);
        }

        volumeSlider.onValueChanged.AddListener(SetVolume);
        muteToggle.onValueChanged.AddListener(SetMute);

        SetVolume(volumeSlider.value);
    }

    public void PlayRandomButtonSound()
    {
        if (isMuted || buttonSounds.Length == 0) return;

        int index = Random.Range(0, buttonSounds.Length);
        sfxSource.PlayOneShot(buttonSounds[index]);
    }

    public void SetVolume(float value)
    {
        sfxSource.volume = isMuted ? 0f : value;
    }

    public void SetMute(bool muted)
    {
        isMuted = muted;

        sfxSource.mute = muted;
        musicSource.mute = muted;
    }
}