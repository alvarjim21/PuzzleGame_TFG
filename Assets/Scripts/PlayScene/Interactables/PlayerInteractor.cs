using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    // Referencia a la cámara
    private Camera cam;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    // Referencia al gestor de estado
    private PlayerStateManager stateManager;

    // Referencia al narrador
    [SerializeField] private NarratorManager narratorManager;

    // Datos de interacción
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private LayerMask interactionLayers;
    private PauseManager pauseManager;

    // Objeto con el que interactuas
    private InteractableObject target;

    // Sistema para coger y soltar objetos
    private PlayerCarry playerCarry;

    // Se activa si hay una nota activa en pantalla
    private InteractableObject exclusiveTarget;

    // Tiempo necesario para activar una palanca
    [SerializeField] private float holdDuration = 1.0f;

    // Tiempo que llevamos manteniendo una tecla
    private float holdTime;

    // Comprueba si hemos activado la interacción
    private bool interactionPerformed;

    private void Awake()
    {
        cam = Camera.main;
        pauseManager = FindFirstObjectByType<PauseManager>();
        playerCarry = GetComponent<PlayerCarry>();
        stateManager = GetComponent<PlayerStateManager>();

        if (playerCarry == null)
            Debug.LogError("Falta PlayerCarry en el jugador.");
    }

    private void Update()
    {
        DetectInteractables();
        HandleInteraction();
    }

    private void DetectInteractables()
    {
        if (playerCarry.IsCarrying())
        {
            return;
        }

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        InteractableObject detected = null;

        Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.green);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionLayers, QueryTriggerInteraction.Ignore))
        {            
            detected = hit.collider.GetComponentInParent<InteractableObject>();            
        }

        if (detected != target)
        {
            target = detected;
            if (target != null)
            {
                Debug.Log("Mirando a " + target.name);
            }
            else
            {
                Debug.Log("No miras nada interactuable");
            }
        }
    }

    private void HandleInteraction()
    {
        if (pauseManager != null && pauseManager.IsPaused())
            return;

        if (Keyboard.current == null)
            return;

        // Comprobación para saber si hay que mantener o pulsar
        bool pressed = Keyboard.current.eKey.wasPressedThisFrame;
        bool held = Keyboard.current.eKey.isPressed;
        bool released = Keyboard.current.eKey.wasReleasedThisFrame;

        bool maintain = Data.interactionType == 1;

        bool interactionLocked = stateManager != null &&
                                 stateManager.InteractionLocked;

        // Si hay una nota abierta, cerramos con una pulsación
        if (exclusiveTarget != null)
        {
            if (!interactionLocked && pressed)
                exclusiveTarget.Interact(this);

            return;
        }

        // Permitir saltar la narración aunque la interacción esté bloqueada
        if (interactionLocked || (target == null && !playerCarry.IsCarrying()))
        {
            holdTime = 0f;
            interactionPerformed = false;

            if (pressed &&
                !Data.notifications &&
                narratorManager != null &&
                narratorManager.IsPlaying)
            {
                narratorManager.NextLine();
            }

            return;
        }

        // Si llevamos un objeto
        if (playerCarry.IsCarrying())
        {
            if ((!maintain && pressed) || (maintain && released))
                playerCarry.Drop();

            return;
        }

        // Modo tocar
        if (!maintain)
        {
            if (pressed)
                target.Interact(this);

            return;
        }

        // Coger objetos en el modo Mantener
        if (target is PickableObject)
        {
            if (pressed)
                target.Interact(this);

            return;
        }

        // Accionar palancas en el modo Mantener
        if (target is Lever)
        {
            if (held && !interactionPerformed)
            {
                holdTime += Time.deltaTime;

                if (holdTime >= holdDuration)
                {
                    interactionPerformed = true;
                    target.Interact(this);
                }
            }

            if (!held)
            {
                holdTime = 0f;
                interactionPerformed = false;
            }

            return;
        }

        // Resto de objetos interactuables
        if (pressed)
            target.Interact(this);
    }

    public void TryPickUp(PickableObject pickable)
    {
        if(playerCarry != null && !playerCarry.IsCarrying())
        {
            playerCarry.PickUp(pickable);
        }
    }

    public void SetExclusiveTarget(InteractableObject target)
    {
        exclusiveTarget = target;
    }

    public void ClearExclusiveTarget(InteractableObject target)
    {
        if (exclusiveTarget == target)
            exclusiveTarget = null;
    }
}
