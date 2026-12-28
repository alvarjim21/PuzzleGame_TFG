using UnityEngine;
using System;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class SettingsManager : MonoBehaviour
{
    // Singleton
    public static SettingsManager Instance { get; private set; }

    public static event Action OnChanged; // Evento que actúa como Observer para los cambios en la interfaz

    [SerializeField] private AudioMixer mixer;

    [NonSerialized]
    public SettingsData Data = new SettingsData();
   
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Load();
    }

    private IEnumerator Start()
    {
        if (Instance != this) yield break;

        ApplyAudio();
        yield return LocalizationSettings.InitializationOperation;
        ApplyLanguage();
    }


    public void Save()
    {        
        PlayerPrefs.SetString("settings", JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey("settings"))
        {
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("settings"), Data);
        }       
        OnChanged?.Invoke();
    }

    public void NotifyChanges()
    {
        ApplyAudio();
        ApplyLanguage();
        Save();
        OnChanged?.Invoke();
    }

    public void ApplyAudio()
    {       
        SetMixer("MasterVolume", Data.masterVolume);
        SetMixer("SFXVolume", Data.sfxVolume);
        SetMixer("MusicVolume", Data.musicVolume);
        SetMixer("NarratorVolume", Data.narratorVolume);
        mixer.SetFloat("SFXPitch", Data.highPitch ? 1f : 0.4f);
    }

    public void ApplyLanguage()
    {
        Locale local = LocalizationSettings.AvailableLocales.GetLocale(Data.language);
        if(local != null)
        {
            if(LocalizationSettings.SelectedLocale != local)
            {
                LocalizationSettings.SelectedLocale = local;
            }
        }
    }

    void SetMixer(string name, float dataValue)
    {
        // Cada uno de los sliders están protegidos para que nunca sea 0 ya que Mathf.Log10(0) da como resultado infinito negativo.
        float value = Mathf.Max(dataValue, 0.001f);
        mixer.SetFloat(name, Mathf.Log10(value) * 27);        
    }
}
