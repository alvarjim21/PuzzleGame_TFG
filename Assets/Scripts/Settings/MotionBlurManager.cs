using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MotionBlurManager : MonoBehaviour
{
    // Referencia al VolumeProfile
    [SerializeField] private VolumeProfile volumeProfile;

    // Intensidad del desenfoque de movimiento
    [SerializeField, Range(0.0f, 1.0f)] private float activeIntensity = 0.3f;

    // Referencia al MotionBlur del VolumeProfile
    private MotionBlur motionBlur;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        if(volumeProfile == null)
        {
            Debug.Log("No hay un Volume asignado");
            return;
        }

        if(!volumeProfile.TryGet(out motionBlur))
        {
            Debug.LogWarning("No se encuentra Motion Blur en el perfil de Volume");
            return;
        }

        motionBlur.intensity.overrideState = true;
    }

    private void OnEnable()
    {
        SettingsManager.OnChanged += ApplyMotionBlur;

        ApplyMotionBlur();
    }

    private void OnDisable()
    {
        SettingsManager.OnChanged -= ApplyMotionBlur;
    }

    private void ApplyMotionBlur()
    {
        if (Manager == null || motionBlur == null) return;

        motionBlur.intensity.value = Data.motionBlur ? activeIntensity : 0.0f;

        Debug.Log($"Motion Blur: {motionBlur.intensity.value}");
    }
}
