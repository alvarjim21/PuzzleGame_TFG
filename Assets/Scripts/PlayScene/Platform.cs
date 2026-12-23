using UnityEngine;
using StarterAssets;

public class Platform : MonoBehaviour
{
    // Referencia al jugador
    private FirstPersonController characterController;

    // GameObject de barreras
    [SerializeField] private GameObject barriers;

    // Controla si el jugador está dentro de la plataforma
    private bool playerIn;

    // Estado de las barreras
    private bool barriersEnabled;

    private void Awake()
    {
        playerIn = false;
        barriersEnabled = false;
        SetBarriers(false);
    }

    private void Update()
    {
        if (characterController == null) return;

        // Comprueba si las barreras deben estar activadas
        bool shouldEnable = playerIn && characterController.Grounded;

        if (shouldEnable != barriersEnabled)
        {
            SetBarriers(shouldEnable);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name, this);

        // Comprueba el collider del jugador
        FirstPersonController isIn = other.GetComponentInParent<FirstPersonController>();

        if (isIn != null)
        {
            characterController = isIn;
            playerIn = true;
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        // Comprueba el collider del jugador
        FirstPersonController isIn = other.GetComponentInParent<FirstPersonController>();

        if (isIn != null && isIn == characterController)
        {
            characterController = null;
            playerIn = false;
            SetBarriers(false);
        }
    }
    

    private void OnDisable()
    {
        playerIn = false;
        characterController = null;
        SetBarriers(false);
    }

    private void SetBarriers(bool active)
    {
        barriers.SetActive(active);
        barriersEnabled = active;
    }
}
