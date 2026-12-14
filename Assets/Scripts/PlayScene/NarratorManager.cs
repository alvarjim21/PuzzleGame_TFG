using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Events;
using System.Collections;

public class NarratorManager : MonoBehaviour
{
    // Panel de los subtítulos
    [SerializeField] private GameObject narratorPanel;

    // Referencia al texto de los subtítulos
    [SerializeField] private TMP_Text narratorText;

    // Referencia a los audios
    [SerializeField] private AudioSource narratorVoiceLine;

    // Tiempo minimo por línea sin audio
    [SerializeField] private float minLineDuration = 2.5f;

    // Velocidad estimada de lectura del narrador
    [SerializeField] private float charsPerSecond = 15f;

    // Evento al parar una línea
    [SerializeField] private UnityEvent onLineFinished;

    private Coroutine currentLine;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {        
       narratorPanel.SetActive(false);
    }

    public void Play(LocalizedString line)
    {
        if (currentLine != null)
        {
            StopCoroutine(currentLine);
            currentLine = null;
        }

        string text = line.GetLocalizedString();

        if (string.IsNullOrWhiteSpace(text))
        {
            Debug.LogWarning("La línea del narrador está vacía.");
            return;
        }

        // Comprueba si hay que mostrar subtítulos
        bool showSubtitles = Manager == null || Data.subtitles || narratorVoiceLine.clip == null;

        currentLine = StartCoroutine(PlayLine(text, showSubtitles));
    }

    private IEnumerator PlayLine(string text, bool showSubtitles)
    {
        if (showSubtitles)
        {
            narratorText.text = text;
            narratorPanel.SetActive(true);
        }

        float duration = Mathf.Max(minLineDuration, (float)text.Length / charsPerSecond);

        yield return new WaitForSeconds(duration);

        narratorPanel.SetActive(false);
        currentLine = null;

        onLineFinished?.Invoke();
    }

    private void OnDisable()
    {
        if (currentLine != null)
        {
            StopCoroutine(currentLine);
            currentLine = null;
        }

        if (narratorPanel != null)
            narratorPanel.SetActive(false);
    }
}
