using UnityEngine;
using StarterAssets;

public class SensitivityController : MonoBehaviour
{
    // Referencia al controller del jugador
    FirstPersonController controller;
    float originalSens;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        controller = GetComponent<FirstPersonController>();
        originalSens = controller.RotationSpeed;
    }

    private void OnEnable()
    {
        SettingsManager.OnChanged += SetSens;
        SetSens();
    }

    private void OnDisable()
    {
        SettingsManager.OnChanged -= SetSens;
    }

    private void SetSens()
    {
        if (controller == null)
        {
            Debug.LogWarning("Error en SensitivityController: FirstPersonController no referenciado.");
            return;
        }
        float newSens = Data.cameraSens * originalSens;
        controller.RotationSpeed = newSens;
    }
}
