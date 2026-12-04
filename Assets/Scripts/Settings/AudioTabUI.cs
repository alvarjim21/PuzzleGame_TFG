using UnityEngine;
using UnityEngine.UI;

public class AudioTabUI : MonoBehaviour
{
    // Referencias a los sliders
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider narratorSlider;
    [SerializeField] private Toggle subtitleToggle;
    [SerializeField] private Toggle highPitchToggle;

    // Datos de los ajustes
    private SettingsData Data => SettingsManager.Instance.Data;
    private SettingsManager Manager => SettingsManager.Instance;

    private void OnEnable()
    {
        SettingsManager.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        SettingsManager.OnChanged -= Refresh;
    }

    private void Refresh()
    {        
        masterSlider.SetValueWithoutNotify(Data.masterVolume);
        musicSlider.SetValueWithoutNotify(Data.musicVolume);
        sfxSlider.SetValueWithoutNotify(Data.sfxVolume);
        narratorSlider.SetValueWithoutNotify(Data.narratorVolume);
        subtitleToggle.SetIsOnWithoutNotify(Data.subtitles);
        highPitchToggle.SetIsOnWithoutNotify(Data.highPitch);
    }

    public void SetMasterVolume(float value)
    {
        Data.masterVolume = value;
        Manager.NotifyChanges();
    }

    public void SetMusicVolume(float value)
    {
        Data.musicVolume = value;
        Manager.NotifyChanges();
    }

    public void SetSFXVolume(float value)
    {
        Data.sfxVolume = value;
        Manager.NotifyChanges();
    }

    public void SetNarratorVolume(float value)
    {
        Data.narratorVolume = value;
        Manager.NotifyChanges();
    }

    public void SetSubtitlesOn(bool value)
    {
        Data.subtitles = value;
        Manager.NotifyChanges();
    }

    public void SetHighPitchOn(bool value)
    {
        Data.highPitch = value;
        Manager.NotifyChanges();
    }
}
