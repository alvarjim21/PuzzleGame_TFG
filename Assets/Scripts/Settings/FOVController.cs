using UnityEngine;
using Unity.Cinemachine;

public class FOVController : MonoBehaviour
{
    // Referencias a la cámara
    CinemachineVirtualCamera camara;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        camara = GetComponent<CinemachineVirtualCamera>();
    }

    private void OnEnable()
    {
        SettingsManager.OnChanged += SetFOV;
        SetFOV();
    }

    private void OnDisable()
    {
        SettingsManager.OnChanged -= SetFOV;
    }

    private void SetFOV()
    {
        if (camara == null) 
        {
            Debug.LogWarning("Error en FOVController: Cámara no referenciada.");
            return;
        }
        camara.m_Lens.FieldOfView = Data.fov;
    }
}
