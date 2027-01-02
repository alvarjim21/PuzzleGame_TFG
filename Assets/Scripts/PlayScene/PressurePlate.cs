using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

public class PressurePlate : MonoBehaviour
{
    // Colliders detectados
    private HashSet<Collider> detectedColliders = new HashSet<Collider>();

    // Eventos
    public UnityEvent onPressed;
    public UnityEvent onReleased;

    // Estado de la placa
    public bool IsPressed { get; private set; }

    // Sonidos de activación y desactivación
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clipActivated;
    [SerializeField] private AudioClip clipDeactivated;

    // Subtitulos de los sonidos
    private SFXSubtitleManager sfxManager;
    [SerializeField] private LocalizedString activatedSubtitle;
    [SerializeField] private LocalizedString deactivatedSubtitle;

    private void Start()
    {
        sfxManager = FindFirstObjectByType<SFXSubtitleManager>();
    }


    private void FixedUpdate()
    {
        // Eliminar colliders destruidos o desactivados
        detectedColliders.RemoveWhere(collider =>
            collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy
        );

        UpdatePlateState();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Comprueba los colliders del cubo y jugador
        bool isPickable = other.GetComponentInParent<PickableObject>() != null; 
        bool isPlayer = other.GetComponentInParent<CharacterController>() != null;

        if (isPickable || isPlayer)
        {
            detectedColliders.Add(other);
            Debug.Log($"Ahora mismo hay {detectedColliders.Count} cosas en la placa.");
            UpdatePlateState();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        detectedColliders.Remove(other);
        Debug.Log($"Ahora mismo hay {detectedColliders.Count} cosas en la placa.");
        UpdatePlateState();
    }

    private void UpdatePlateState()
    {
        bool newState = detectedColliders.Count > 0;

        // Evitar lanzar eventos si el estado no ha cambiado
        if (newState == IsPressed)
            return;

        IsPressed = newState;

        if (IsPressed)
        {            
            source.clip = clipActivated;
            source.Play();
            if (sfxManager != null) sfxManager.ShowSubtitle(activatedSubtitle);
            onPressed?.Invoke();
            Debug.Log("Placa pulsada");
        }
        else
        {
            source.clip = clipDeactivated;
            source.Play();
            if(sfxManager != null) sfxManager.ShowSubtitle(deactivatedSubtitle);
            onReleased?.Invoke();
            Debug.Log("Placa liberada");
        }
    }

    private void OnDisable()
    {
        detectedColliders.Clear();
        UpdatePlateState();
    }
}
