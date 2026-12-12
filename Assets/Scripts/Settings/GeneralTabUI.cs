using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GeneralTabUI : MonoBehaviour
{
    // Referencias a la UI
    [SerializeField] private Toggle hintsToggle;
    [SerializeField] private Toggle notificationsToggle;
    [SerializeField] private Toggle visualPresetToggle;
    [SerializeField] private Toggle audioPresetToggle;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private Button resetButton;
    [SerializeField] private GameObject resetPanel;

    // Datos de los ajustes
    private SettingsData Data => SettingsManager.Instance.Data;
    private SettingsManager Manager => SettingsManager.Instance;

    // Códigos de idioma
    private static readonly string[] languageCodes = { "es", "en" };    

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
        hintsToggle.SetIsOnWithoutNotify(Data.hints);
        notificationsToggle.SetIsOnWithoutNotify(Data.notifications);
        visualPresetToggle.SetIsOnWithoutNotify(Data.visualPreset);
        audioPresetToggle.SetIsOnWithoutNotify(Data.audioPreset);
        languageDropdown.SetValueWithoutNotify(System.Array.IndexOf(languageCodes, Data.language));              
    }
    
    public void SetHintsOn(bool value)
    {
        Data.hints = value;
        Manager.NotifyChanges();
    }

    public void SetNotificationsOn(bool value)
    {
        Data.notifications = value;
        Manager.NotifyChanges();
    }

    public void SetVisualPresetOn(bool value)
    {
        Data.SetVisualPreset(value);
        Manager.NotifyChanges();
    }

    public void SetAudioPresetOn(bool value)
    {
        Data.SetAudioPreset(value);
        Manager.NotifyChanges();
    }

    public void SetLanguage(int index)
    {
        Data.language = languageCodes[index];        
        Manager.NotifyChanges();
    }

    public void EnterResetting()
    {
        resetPanel.SetActive(true);
    }

    public void ExitResetting()
    {
        resetPanel.SetActive(false);
    }

    public void ResetEverything()
    {
        Data.ResetAll();
        ExitResetting();
        Manager.NotifyChanges();
    }
}
