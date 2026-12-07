using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ControlsTabUI : MonoBehaviour
{
    // Referencias a la UI
    [SerializeField] private TMP_Dropdown interactionDropdown;
    [SerializeField] private Toggle dpadToggle;

    // Datos de los ajustes
    private SettingsData Data => SettingsManager.Instance.Data;
    private SettingsManager Manager => SettingsManager.Instance;

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += InteractionLanguage;
        SettingsManager.OnChanged += Refresh;       
        Refresh();
    }    

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= InteractionLanguage;
        SettingsManager.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        interactionDropdown.SetValueWithoutNotify(Data.interactionType);
        dpadToggle.SetIsOnWithoutNotify(Data.dpad);
    }

    public void SetInteractionType(int value)
    {
        Data.interactionType = value;
        Manager.NotifyChanges();
    }

    private void InteractionLanguage(Locale locale)
    {
        Refresh();
    }

    public void SetDpadOn(bool value) 
    { 
        Data.dpad = value;
        Manager.NotifyChanges();
    }

    public void OnOptionsUpdate(List<string> interaction)
    {
        Refresh();
    }
}
