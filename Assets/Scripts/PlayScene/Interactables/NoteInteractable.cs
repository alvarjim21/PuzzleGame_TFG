using UnityEngine;
using UnityEngine.Localization;
using TMPro;
using UnityEngine.Events;
using System.Collections;

public class NoteInteractable : InteractableObject
{
    // Referencia al texto de la nota
    [SerializeField] private LocalizedString localizedNote;

    // Referencia al panel de la nota
    [SerializeField] private GameObject notePanel;

    // Referencia al texto del Canvas
    [SerializeField] private TMP_Text noteText;

    // Tiempo mínimo de lectura
    [SerializeField] private float minNoteDuration = 5f;

    // Velocidad estimada de lectura
    [SerializeField] private float charsPerSecond = 15f;

    // Evento al cerrar la nota
    public UnityEvent onClosed;

    // Comprueba si la nota sigue abierta
    private bool isOpen;

    // Referencia al jugador que interactúa con la nota
    private PlayerInteractor playerInteractor;

    // Corrutina del cierre automático
    private Coroutine closeCoroutine;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        if (notePanel != null)
            notePanel.SetActive(false);
    }

    public override void Interact(PlayerInteractor player)
    {
        if (!isOpen)
        {
            OpenNote(player);
        }
        else
        {
            CloseNote();
        }
    }

    private void OpenNote(PlayerInteractor player)
    {
        if (localizedNote.IsEmpty || notePanel == null || noteText == null)
        {
            Debug.LogError("Faltan referencias en NoteInteractable.");
            return;
        }

        playerInteractor = player;

        // Cargamos el texto localizado
        string text = localizedNote.GetLocalizedString();
        noteText.text = text;

        // Mostramos la nota
        notePanel.SetActive(true);
        isOpen = true;

        // Convertimos la nota en el único objetivo de interacción
        playerInteractor.SetExclusiveTarget(this);

        // Activamos el cierre automático si está habilitado
        if (Manager != null && Data.notifications)
        {
            closeCoroutine = StartCoroutine(AutoCloseNote(text));
        }
    }

    private IEnumerator AutoCloseNote(string text)
    {
        // Calculamos el tiempo de lectura
        float duration = Mathf.Max(minNoteDuration, text.Length / Mathf.Max(0.1f, charsPerSecond));

        Debug.Log("Duración de la nota: " + duration);

        yield return new WaitForSecondsRealtime(duration);

        closeCoroutine = null;

        CloseNote();
    }

    private void CloseNote()
    {
        if (!isOpen)
            return;

        // Detenemos el cierre automático si sigue activo
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

        // Ocultamos la nota
        notePanel.SetActive(false);
        isOpen = false;

        // Recuperamos la interacción normal
        if (playerInteractor != null)
        {
            playerInteractor.ClearExclusiveTarget(this);
        }

        playerInteractor = null;

        // Avisamos de que se ha terminado de leer
        onClosed?.Invoke();
    }

    private void OnDisable()
    {
        // Detenemos el cierre automático
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

        if (notePanel != null)
            notePanel.SetActive(false);

        if (isOpen && playerInteractor != null)
            playerInteractor.ClearExclusiveTarget(this);

        isOpen = false;
        playerInteractor = null;
    }
}