using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization;

public class GameIntro : MonoBehaviour
{
    // Referencia al estado del jugador
    [SerializeField] private PlayerStateManager stateManager;

    // Referencia al narrador
    [SerializeField] private NarratorManager narratorManager;

    // Referencia al objetivo
    [SerializeField] private ObjectiveManager objectiveManager;

    // Linea del primer objetivo
    [SerializeField] private LocalizedString firstObjectiveLine;

    // Lineas del narrador
    [SerializeField] private LocalizedString welcomeLine;
    [SerializeField] private LocalizedString firstPuzzleLine;

    // Audios de las líneas del narrador
    [SerializeField] private AudioClip narratorFirstVoice;
    [SerializeField] private AudioClip narratorSecondVoice;

    // Comrpueba si ha acabado ya la intro
    private bool introFinished;

    private void Start()
    {
        StartIntro();
    }

   public void StartIntro()
    {
        if (introFinished)
            return;

        if (stateManager == null || welcomeLine.IsEmpty || firstPuzzleLine.IsEmpty || narratorFirstVoice == null || narratorSecondVoice == null)
        {
            Debug.LogError("Faltan referencias en GameIntro.");
            return;
        }

        // Bloqueamos al jugador durante la introducción
        stateManager.LockMovement();
        stateManager.LockInteraction();

        // Primera línea: narrator.start
        narratorManager.Play(welcomeLine, narratorFirstVoice, OnWelcomeFinished);
    }

    private void OnWelcomeFinished()
    {
        // Segunda línea: narrator.p1.start
        narratorManager.Play(firstPuzzleLine, narratorSecondVoice, OnIntroFinished);
    }

    private void OnIntroFinished()
    {
        introFinished = true;

        // Permitimos jugar
        stateManager.UnlockMovement();
        stateManager.UnlockInteraction();
        objectiveManager.ShowPanel(true);
        objectiveManager.ChangeLine(firstObjectiveLine);
    }

    private void OnDisable()
    {
        if (introFinished || stateManager == null)
            return;

        stateManager.UnlockMovement();
        stateManager.UnlockInteraction();
    }
}
