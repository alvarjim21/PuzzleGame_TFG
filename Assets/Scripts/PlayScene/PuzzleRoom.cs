using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

public class PuzzleRoom : MonoBehaviour
{

    /*
        SE TRATA DE UNA SECUENCIA DE ÓRDENES QUE PUEDE TRATARSE COMO UNA MÁQUINA DE ESTADOS
        PODRÍA HACERSE CON EL PATRÓN STATE, PERO AL SER UNA SECUENCIA, SE PUEDE HACER ÚNICAMENTE CON FUNCIONES QUE SE EJECUTEN DESPUÉS DE CADA ESTADO
     */

    // Secuencia de ejecución de una sala al acabar: Atraviesa un trigger -> Habla el narrador -> Lee la nota -> Habla el narrador -> Juega
    private enum RoomState
    {
        Trigger,
        FirstDialogue,
        ReadingNote,
        SecondDialogue,
        Completed
    }

    // Referencia al estado del jugador
    [SerializeField] private PlayerStateManager stateManager;

    // Referencia al narrador
    [SerializeField] private NarratorManager narratorManager;

    // Referencia al objetivo
    [SerializeField] private ObjectiveManager objectiveManager;

    // Referencia al PlayerCarry
    private PlayerCarry playerCarry;

    // Línea correspondiente para el siguiente objetivo
    [SerializeField] private LocalizedString objectiveLine;

    // Líneas correspondientes del narrador
    [SerializeField] private LocalizedString firstLine;
    [SerializeField] private LocalizedString secondLine;

    // Audio de las líneas del narrador
    [SerializeField] private AudioClip narratorFirstVoiceLine;
    [SerializeField] private AudioClip narratorSecondVoiceLine;

    // Nota relacionada con el puzle
    [SerializeField] private GameObject note;

    // Eventos relacionados 
    public UnityEvent onNoteRead;
    public UnityEvent onPuzzleCompleted;

    private RoomState currentState = RoomState.Trigger;

    private void Awake()
    {
        if (note != null) note.SetActive(false);

        if (objectiveManager != null) Debug.Log("Error en PuzzleRoom: No hay referencia al ObjectiveManager.");

        playerCarry = FindAnyObjectByType<PlayerCarry>();
    }

    // Se ejecuta al atravesar el trigger de la puerta
    public void OnDoorCrossed()
    {
        if (currentState != RoomState.Trigger)
            return;

        currentState = RoomState.FirstDialogue;

        // Fuerza al jugador a soltar el objeto que lleva
        playerCarry.Drop();

        // Bloquea al jugador hasta finalizar
        stateManager.LockMovement();
        stateManager.LockInteraction();

        // Quita el objetivo (está completado)
        objectiveManager.ShowPanel(false);

        // Primera linea: narrator.pX.end
        narratorManager.Play(firstLine, narratorFirstVoiceLine, OnFirstDialogueFinished);
    }

    // Se ejecuta al terminar el primer diálogo
    private void OnFirstDialogueFinished()
    {
        if (currentState != RoomState.FirstDialogue)
            return;

        currentState = RoomState.ReadingNote;

        // Libera la interacción para usar la nota
        stateManager.UnlockInteraction();

        if (note != null) note.SetActive(true);
    }

    // Se ejecuta cuando el jugador termina de leer la nota
    public void OnNoteRead()
    {
        if (currentState != RoomState.ReadingNote)
            return;

        if(!secondLine.IsEmpty)
        {
            currentState = RoomState.SecondDialogue;
        }
        else
        {
            currentState = RoomState.Completed;
        }

        // Bloqueamos de nuevo la interacción
        stateManager.LockInteraction();

        if (note != null) note.SetActive(false);

        onNoteRead?.Invoke();

        // Si hay segunda línea, la reproducimos (comprueba si es el último puzle indirectamente)
        if (!secondLine.IsEmpty)
        {
            narratorManager.Play(secondLine, narratorSecondVoiceLine, OnSecondDialogueFinished);
        }
        else
        {
            CompletePuzzle();
        }
    }

    // Se ejecuta al terminar el segundo diálogo
    private void OnSecondDialogueFinished()
    {
        if (currentState != RoomState.SecondDialogue)
            return;

        CompletePuzzle();
    }

    private void CompletePuzzle()
    {
        currentState = RoomState.Completed;

        // Devolvemos el control al jugador
        stateManager.UnlockMovement();
        stateManager.UnlockInteraction();
        objectiveManager.ChangeLine(objectiveLine);
        objectiveManager.ShowPanel(true);

        onPuzzleCompleted?.Invoke();
    }

    private void OnDisable()
    {
        if (currentState == RoomState.Completed || currentState == RoomState.Trigger)
            return;

        stateManager.UnlockMovement();
        stateManager.UnlockInteraction();
    }
}
