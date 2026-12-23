using UnityEngine;
using UnityEngine.UI;

public class SettingsLoader : MonoBehaviour
{
    public AudioMixerManager mixer;

    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        // Load saved values
        float master = PlayerPrefs.GetFloat("masterVolume", 1f);
        float music = PlayerPrefs.GetFloat("musicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("sfxVolume", 1f);

        // Set sliders WITHOUT firing the events
        masterSlider.SetValueWithoutNotify(master);
        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        // Apply volumes
        mixer.ApplySavedSettings();

        // Connect sliders to mixer
        masterSlider.onValueChanged.AddListener(mixer.SetMasterVolume);
        musicSlider.onValueChanged.AddListener(mixer.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(mixer.SetSFXVolume);
    }
}
