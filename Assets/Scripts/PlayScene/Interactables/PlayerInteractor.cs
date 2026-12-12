using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    // Referencia a la cámara
    private Camera cam;

    // Datos de interacción
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private LayerMask interactionLayers;
    private PauseManager pauseManager;

    // Objeto con el que interactuas
    private InteractableObject target;

    // Sistema para coger y soltar objetos
    private PlayerCarry playerCarry;

    private void Awake()
    {
        cam = Camera.main;
        pauseManager = FindFirstObjectByType<PauseManager>();
        playerCarry = GetComponent<PlayerCarry>();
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

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        // Si llevamos un objeto, E siempre lo suelta
        if (playerCarry != null && playerCarry.IsCarrying())
        {
            playerCarry.Drop();
            return;
        }

        // Si no llevamos nada, interactuamos con el objetivo
        if (target != null)
        {
            target.Interact(this);
        }
    }

    public void TryPickUp(PickableObject pickable)
    {
        if(playerCarry != null && !playerCarry.IsCarrying())
        {
            playerCarry.PickUp(pickable);
        }
    }
}
