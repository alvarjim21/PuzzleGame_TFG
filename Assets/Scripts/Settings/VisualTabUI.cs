using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VisualTabUI : MonoBehaviour
{
    // Referencias a la UI
    [SerializeField] private TMP_Dropdown daltonismDropdown;
    [SerializeField] private Toggle contrastToggle;
    [SerializeField] private TMP_Dropdown fontSizeDropdown;
    [SerializeField] private Toggle motionBlurToggle;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider fovSlider;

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

    private void InteractionLanguage(Locale locale)
    {
        Refresh();
    }

    private void Refresh()
    {
        daltonismDropdown.SetValueWithoutNotify(Data.daltonism);
        contrastToggle.SetIsOnWithoutNotify(Data.highContrast);
        fontSizeDropdown.SetValueWithoutNotify(Data.fontSize);
        motionBlurToggle.SetIsOnWithoutNotify(Data.motionBlur);
        sensitivitySlider.SetValueWithoutNotify(Data.cameraSens);
        fovSlider.SetValueWithoutNotify(Data.fov);
    }

    public void SetDaltonismType(int value)
    {
        Data.daltonism = value;
        Manager.NotifyChanges();
    }

    public void SetHighContrastOn(bool value)
    {
        Data.highContrast = value;
        Manager.NotifyChanges();
    }

    public void SetFontSize(int value)
    {
        Data.fontSize = value;
        Manager.NotifyChanges();
    }

    public void SetMotionBlurOn(bool value)
    {
        Data.motionBlur = value;
        Manager.NotifyChanges();
    }

    public void SetSensitivity(float value)
    {
        Data.cameraSens = value;
        Manager.NotifyChanges();
    }

    public void SetFOV(float value)
    {
        Data.fov = value;
        Manager.NotifyChanges();
    }
    public void OnOptionsUpdate(List<string> list)
    {
        Refresh();
    }
}
