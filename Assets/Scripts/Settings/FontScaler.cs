using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class FontScaler : MonoBehaviour
{
    // Escalas de texto
    static readonly float[] scales = { 0.85f, 1f, 1.15f};

    // Referencias al texto
    private TMP_Text text;
    private float baseSize;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        baseSize = text.fontSize;
    }

    private void OnEnable()
    {
        SettingsManager.OnChanged += SetFontSize;
        SetFontSize();
    }

    private void OnDisable()
    {
        SettingsManager.OnChanged -= SetFontSize;
    }

    private void SetFontSize()
    {
        if(Manager == null)
        {
            Debug.LogWarning($"Error en FontScaler de {name}: Manager no disponible.", this);
            return;
        }
        
        int indice = Mathf.Clamp(Data.fontSize, 0, scales.Length - 1);
        text.fontSize = baseSize * scales[indice];
    }
}
