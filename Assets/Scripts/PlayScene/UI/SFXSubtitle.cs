using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class SFXSubtitle : MonoBehaviour
{
    // Referencia al texto del sonido
    [SerializeField] private TMP_Text subtitleText;

    private LocalizedString currentLine;

    public void SetLine(LocalizedString line)
    {
        currentLine = line;
        currentLine.StringChanged += UpdateText;
    }

    private void UpdateText(string text)
    {
        subtitleText.text = text;
    }

    private void OnDestroy()
    {
        if (currentLine != null)
        {
            currentLine.StringChanged -= UpdateText;
        }
    }
}