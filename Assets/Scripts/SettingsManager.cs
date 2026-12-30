using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] LanguageDropdown dropdown;
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    public void Start()
    {
        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume("Master", volume);
    }

    public void SetMusicVolume(float volume)
    {
        SetVolume("Music", volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("SFX", volume);
    }

    void SetVolume(string name, float value)
    {
        float decibels = value > 0.0001f
            ? Mathf.Log10(value) * 20
            : -80f;

        audioMixer.SetFloat(name, decibels);
    }

    public void Reset()
    {
        masterSlider.value = 0.5f;
        musicSlider.value = 0.5f;
        sfxSlider.value = 0.5f;

        SetMasterVolume(masterSlider.value);
        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);
        dropdown.ResetDefault();
    }
}
