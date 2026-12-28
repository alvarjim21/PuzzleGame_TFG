using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class SprintController : MonoBehaviour
{
    // Referencia a StarterAssetsInputs
    private StarterAssetsInputs inputs;

    // Referencia al PlayerInput
    private PlayerInput playerInput;

    // Acción de esprintar
    private InputAction sprintAction;

    // Saber si en ese momento está corriendo
    private bool isSprinting;

    // Último tipo de interacción
    private int lastInteractionType;

    // Datos de los ajustes
    SettingsManager Manager => SettingsManager.Instance;
    SettingsData Data => Manager.Data;

    private void Awake()
    {
        inputs = GetComponent<StarterAssetsInputs>();
        playerInput = GetComponent<PlayerInput>();
        isSprinting = false;
        lastInteractionType = Data.interactionType;


        if (inputs == null) 
        { 
            Debug.LogWarning("Error en SprintController: No hay StarterAssetsInputs referenciado.");
            return;
        } 

        if (playerInput == null) 
        { 
            Debug.LogWarning("Error en SprintController: No hay PlayerInput referenciado.");
            return;
        } 

        sprintAction = playerInput.actions.FindAction("Sprint");
    }

    private void Update()
    {
        if(inputs == null || playerInput == null || sprintAction == null) return;

        OnValueChanged();

        // Modo tocar
        if (Data.interactionType == 0)
        {
            
            if (sprintAction.WasPressedThisFrame())
            {
                isSprinting = !isSprinting; // Cambia el valor del sprint tras tocar la tecla de Sprint
            }
        }

        // Modo mantener
        else
        {
            isSprinting = sprintAction.IsPressed();
        }

        // Aplica el sprint
        inputs.SprintInput(isSprinting);
    }

    private void OnValueChanged()
    {        
        if(lastInteractionType != Data.interactionType)
        {            
            isSprinting = false;
            lastInteractionType = Data.interactionType;
        }
    }
}
