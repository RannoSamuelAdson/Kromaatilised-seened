using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{

    static public AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("SFX")]
    public AudioClip[] buttonSounds;
    public AudioClip[] DownloadSucessfulSounds;    
    public AudioClip[] SuccessEndSounds;
    public AudioClip[] FailureEndSounds;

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
            b.onClick.AddListener(() => PlayRandomSFX(buttonSounds));
        }

        volumeSlider.onValueChanged.AddListener(SetVolume);
        muteToggle.onValueChanged.AddListener(SetMute);

        SetVolume(volumeSlider.value);

        instance = this;

    }

    public void PlayRandomSFX(AudioClip[] clips)
    {
        if (isMuted || buttonSounds.Length == 0) return;

        int index = Random.Range(0, clips.Length);
        sfxSource.PlayOneShot(clips[index]);
    }

    public void PlaySucessfulDownloadSound()
    {
        PlayRandomSFX(DownloadSucessfulSounds);
    }

    public void PlayEndSucessSounds()
    {
        PlayRandomSFX(SuccessEndSounds);
    }

    public void PlayFailedEndSounds()
    {
        PlayRandomSFX(FailureEndSounds);
    }

    public void SetVolume(float value)
    {
        //sfxSource.volume = isMuted ? 0f : value;
        musicSource.volume = isMuted ? 0f : value;
    }

    public void SetMute(bool muted)
    {
        isMuted = muted;

        sfxSource.mute = muted;
        musicSource.mute = muted;

        if (!muted)
        {
            SetVolume(volumeSlider.value);
        }
    }
}