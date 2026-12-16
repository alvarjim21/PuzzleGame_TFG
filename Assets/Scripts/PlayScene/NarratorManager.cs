using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Events;
using System.Collections;
using System;

public class NarratorManager : MonoBehaviour
{
    // Panel de los subtítulos
    [SerializeField] private GameObject narratorPanel;

    // Referencia al texto de los subtítulos
    [SerializeField] private TMP_Text narratorText;

    // Referencia a los audios
    [SerializeField] private AudioSource narratorVoiceLine;

    // Tiempo mínimo por línea sin audio
    [SerializeField] private float minLineDuration = 2.5f;

    // Velocidad estimada de lectura del narrador
    [SerializeField] private float charsPerSecond = 15f;

    // Evento al parar una línea
    [SerializeField] private UnityEvent onLineFinished;

    private Coroutine currentLine;
    private Action currentCallback;

    // Línea localizada que se está reproduciendo
    private LocalizedString currentLocalizedLine;

    // Comprueba si hay que mostrar subtítulos
    private bool showingSubtitles;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        narratorPanel.SetActive(false);
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    public void Play(LocalizedString line)
    {
        Play(line, null);
    }

    public void Play(LocalizedString line, Action onFinished)
    {
        // Detener una línea anterior si todavía está reproduciéndose
        if (currentLine != null)
        {
            StopCoroutine(currentLine);
            currentLine = null;
        }

        currentLocalizedLine = line;

        string text = line.GetLocalizedString();

        if (string.IsNullOrWhiteSpace(text))
        {
            Debug.LogWarning("La línea del narrador está vacía.");
            currentLocalizedLine = null;
            return;
        }

        // Comprueba si hay que mostrar los subtítulos
        bool hasAudio = narratorVoiceLine != null && narratorVoiceLine.clip != null;
        showingSubtitles = Manager == null || Data.subtitles || !hasAudio;

        currentCallback = onFinished;
        currentLine = StartCoroutine(PlayLine(text, showingSubtitles));
    }

    private IEnumerator PlayLine(string text, bool showSubtitles)
    {
        if (showSubtitles)
        {
            narratorText.text = text;
            narratorPanel.SetActive(true);
        }

        // Duración mínima de los subtítulos
        float duration = Mathf.Max(minLineDuration, text.Length / Mathf.Max(0.1f, charsPerSecond));

        Debug.Log("Duración de este mensaje: " + duration);

        yield return new WaitForSeconds(duration);

        narratorPanel.SetActive(false);
        currentLine = null;

        currentLocalizedLine = null;
        showingSubtitles = false;

        // Guardar y limpiar el callback de esta línea
        Action callback = currentCallback;
        currentCallback = null;

        // Avisar de que la línea ha terminado
        onLineFinished?.Invoke();
        callback?.Invoke();
    }

    // Actualiza los subtítulos cuando cambia el idioma
    private void OnLocaleChanged(Locale locale)
    {
        if (currentLocalizedLine == null || !showingSubtitles)
            return;

        narratorText.text = currentLocalizedLine.GetLocalizedString();
    }

    // Pausa la voz del narrador
    public void PauseNarrator()
    {
        if (narratorVoiceLine != null)
            narratorVoiceLine.Pause();
    }

    // Reanuda la voz del narrador
    public void ResumeNarrator()
    {
        if (narratorVoiceLine != null)
            narratorVoiceLine.UnPause();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

        if (currentLine != null)
        {
            StopCoroutine(currentLine);
            currentLine = null;
        }

        currentCallback = null;
        currentLocalizedLine = null;
        showingSubtitles = false;

        if (narratorVoiceLine != null)
            narratorVoiceLine.Stop();

        if (narratorPanel != null)
            narratorPanel.SetActive(false);
    }
}
