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

    // Evento al finalizar una línea
    [SerializeField] private UnityEvent onLineFinished;

    // Comprueba si el narrador está esperando interacción
    private bool waitingForInput;

    // Comprueba si el narrador está pausado
    private bool isPaused;

    // Comprueba si se ha solicitado saltar la línea
    private bool skipRequested;

    // Comprueba si hay una línea de diálogo activa
    public bool IsPlaying => currentLocalizedLine != null;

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
        Play(line, null, null);
    }

    public void Play(LocalizedString line, Action onFinished)
    {
        Play(line, null, onFinished);
    }

    public void Play(LocalizedString line, AudioClip audioClip, Action onFinished)
    {
        // Detener una línea anterior si todavía está reproduciéndose
        if (currentLine != null)
        {
            StopCoroutine(currentLine);
            currentLine = null;
        }

        // Detener el audio anterior
        if (narratorVoiceLine != null)
            narratorVoiceLine.Stop();

        waitingForInput = false;
        isPaused = false;
        skipRequested = false;

        currentLocalizedLine = line;

        string text = line.GetLocalizedString();

        if (string.IsNullOrWhiteSpace(text))
        {
            Debug.LogWarning("La línea del narrador está vacía.");

            currentLocalizedLine = null;
            narratorPanel.SetActive(false);

            onFinished?.Invoke();
            return;
        }

        // Asignar el audio correspondiente a la línea
        if (narratorVoiceLine != null)
        {
            narratorVoiceLine.clip = audioClip;

            if (audioClip != null)
                narratorVoiceLine.Play();
        }

        // Comprueba si hay que mostrar los subtítulos
        bool hasAudio = narratorVoiceLine != null && audioClip != null && Data.narratorVolume > 0.02f;

        showingSubtitles = Manager == null || Data.subtitles || !hasAudio;

        currentCallback = onFinished;
        currentLine = StartCoroutine(PlayLine(text, showingSubtitles, hasAudio));
    }

    private IEnumerator PlayLine(string text, bool showSubtitles, bool hasAudio)
    {
        if (showSubtitles)
        {
            narratorText.text = text;
            narratorPanel.SetActive(true);
        }

        // Duración estimada de lectura
        float duration = Mathf.Max(minLineDuration, text.Length / Mathf.Max(0.1f, charsPerSecond));

        bool timedNotifications = Manager == null || Data.notifications;

        // Si hay audio, esperamos a que termine la voz
        if (hasAudio)
        {
            yield return null;

            while (!skipRequested && (narratorVoiceLine.isPlaying || isPaused))
            {
                yield return null;
            }
        }

        // Si las notificaciones tienen tiempo
        if (timedNotifications)
        {
            // Si no hay audio, esperamos el tiempo de lectura
            if (!hasAudio)
            {
                float elapsedTime = 0f;

                while (elapsedTime < duration)
                {
                    if (!isPaused)
                        elapsedTime += Time.deltaTime;

                    yield return null;
                }
            }
        }
        else
        {
            // Esperamos a que el jugador pulse E salvo que ya haya saltado la línea
            if (!skipRequested)
            {
                waitingForInput = true;

                while (waitingForInput)
                {
                    yield return null;
                }
            }
        }

        narratorPanel.SetActive(false);
        currentLine = null;

        currentLocalizedLine = null;
        showingSubtitles = false;
        waitingForInput = false;
        skipRequested = false;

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
        isPaused = true;

        if (narratorVoiceLine != null)
            narratorVoiceLine.Pause();
    }

    // Reanuda la voz del narrador
    public void ResumeNarrator()
    {
        isPaused = false;

        if (narratorVoiceLine != null)
            narratorVoiceLine.UnPause();
    }

    // Permite saltar la línea actual
    public void NextLine()
    {
        if (!IsPlaying || isPaused)
            return;

        // Solo se puede saltar con las notificaciones desactivadas
        if (Manager == null || Data.notifications)
            return;

        skipRequested = true;
        waitingForInput = false;

        // Detenemos el audio
        if (narratorVoiceLine != null)
            narratorVoiceLine.Stop();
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

        waitingForInput = false;
        isPaused = false;
    }
}