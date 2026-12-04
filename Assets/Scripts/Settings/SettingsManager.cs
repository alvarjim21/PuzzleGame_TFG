using UnityEngine;
using System;
using UnityEngine.Audio;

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

    private void Start()
    {
        ApplyAudio();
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
        ApplyAudio();
        OnChanged?.Invoke();
    }

    public void NotifyChanges()
    {
        ApplyAudio();
        Save();
        OnChanged?.Invoke();
    }

    public void ApplyAudio()
    {       
        SetMixer("MasterVolume", Data.masterVolume);
        SetMixer("SFXVolume", Data.sfxVolume);
        SetMixer("MusicVolume", Data.musicVolume);
        SetMixer("NarratorVolume", Data.narratorVolume);
    }

    void SetMixer(string name, float dataValue)
    {
        // Cada uno de los sliders están protegidos para que nunca sea 0 ya que Mathf.Log10(0) da como resultado infinito negativo.
        float value = Mathf.Max(dataValue, 0.001f);
        mixer.SetFloat(name, Mathf.Log10(value) * 20);
    }
}
