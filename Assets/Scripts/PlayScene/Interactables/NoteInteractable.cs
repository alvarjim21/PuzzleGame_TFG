using UnityEngine;
using UnityEngine.Localization;
using TMPro;
using UnityEngine.Events;

public class NoteInteractable : InteractableObject
{
    // Referencia al texto de la nota
    [SerializeField] private LocalizedString localizedNote;

    // Referencia al panel de la nota
    [SerializeField] private GameObject notePanel;

    // Referencia al texto del Canvas
    [SerializeField] private TMP_Text noteText;

    // Evento que dispara el segundo diálogo del narrador
    public UnityEvent onClosed;

    // Comprueba si la nota sigue abierta
    private bool isOpen;

    // Referencia al jugador que interactúa con la nota
    private PlayerInteractor playerInteractor;

    private void Awake()
    {
        if (notePanel != null) notePanel.SetActive(false);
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
        noteText.text = localizedNote.GetLocalizedString();

        // Mostramos la nota
        notePanel.SetActive(true);
        isOpen = true;

        // Convertimos la nota en el único objetivo de interacción
        playerInteractor.SetExclusiveTarget(this);
    }

    private void CloseNote()
    {
        // Ocultamos la nota
        notePanel.SetActive(false);
        isOpen = false;

        // Recuperamos la interacción normal
        if (playerInteractor != null)
        {
            playerInteractor.ClearExclusiveTarget(this);
        }

        // Avisamos de que se ha terminado de leer
        onClosed?.Invoke();
    }

    private void OnDisable()
    {
        if (notePanel != null) notePanel.SetActive(false);

        if (isOpen && playerInteractor != null) playerInteractor.ClearExclusiveTarget(this);

        isOpen = false;
        playerInteractor = null;
    }
}
