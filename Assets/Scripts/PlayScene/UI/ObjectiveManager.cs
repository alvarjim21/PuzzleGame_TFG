using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class ObjectiveManager : MonoBehaviour
{
    // Referencia al panel de los objetivos
    [SerializeField] private GameObject objectivePanel;

    // Referencia al texto del Canvas
    [SerializeField] private TMP_Text objectiveText;

    private LocalizedString currentLine;

    private void Awake()
    {
        if (objectivePanel != null) objectivePanel.SetActive(false);
    }

    public void ShowPanel(bool showing)
    {
        objectivePanel.SetActive(showing);
    }

    public void ChangeLine(LocalizedString line)
    {
        if (line == null || line.IsEmpty || objectiveText == null)
            return;

        // Carga el texto localizado
        currentLine = line;
        objectiveText.text = currentLine.GetLocalizedString();
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(Locale locale)
    {
        if (currentLine != null && !currentLine.IsEmpty)
        {
            objectiveText.text = currentLine.GetLocalizedString();
        }
    }
}

    
