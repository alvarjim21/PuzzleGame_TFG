using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

public class Lever : InteractableObject
{
    // Variables
    private bool isOn; // Comprueba si la palanca está activada 
    Vector3 pivotAngles; // Angulos predeterminados
    float onAngle = 25f;
    float offAngle = -25f;

    // Referencias
    private AudioSource source;
    [SerializeField] private Transform leverPivot;

    // Evento para la puerta
    public UnityEvent OnActivated;
    public UnityEvent OnDeactivated;

    // Subtitulos de los sonidos
    private SFXSubtitleManager sfxManager;
    [SerializeField] private LocalizedString activatedSubtitle;
    [SerializeField] private LocalizedString deactivatedSubtitle;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        pivotAngles = leverPivot.localEulerAngles;
    }

    private void Start()
    {
        sfxManager = FindFirstObjectByType<SFXSubtitleManager>();

        isOn = false;
        SetAngle(offAngle);
    }

    override public void Interact(PlayerInteractor player)
    {
        isOn = !isOn;
        if(isOn)
        {
            SetAngle(onAngle);
            if (sfxManager != null) sfxManager.ShowSubtitle(activatedSubtitle);
            OnActivated?.Invoke();
        } 
        else 
        {
            SetAngle(offAngle);
            if (sfxManager != null) sfxManager.ShowSubtitle(deactivatedSubtitle);
            OnDeactivated?.Invoke();
        }

            Debug.Log("La palanca está en " + isOn);

        if(source != null)
        {
            source.Play();
        }        
    }

    private void SetAngle(float angle)
    {
        leverPivot.localRotation = Quaternion.Euler(angle, pivotAngles.y, pivotAngles.z);
    }
}
