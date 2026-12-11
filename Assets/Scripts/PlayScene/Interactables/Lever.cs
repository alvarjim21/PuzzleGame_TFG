using System;
using UnityEngine;
using UnityEngine.Events;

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

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        pivotAngles = leverPivot.localEulerAngles;
    }

    private void Start()
    {
        isOn = false;
        SetAngle(offAngle);
    }

    override public void Interact(PlayerInteractor player)
    {
        isOn = !isOn;
        if(isOn)
        {
            SetAngle(onAngle);
        } 
        else 
        {
            SetAngle(offAngle);
        }

            Debug.Log("La palanca está en " + isOn);

        if(source != null)
        {
            source.Play();
        }
        OnActivated?.Invoke();
    }

    private void SetAngle(float angle)
    {
        leverPivot.localRotation = Quaternion.Euler(angle, pivotAngles.y, pivotAngles.z);
    }
}
