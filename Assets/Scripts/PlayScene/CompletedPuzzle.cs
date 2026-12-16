using UnityEngine;
using UnityEngine.Events;

public class CompletedPuzzle : MonoBehaviour
{
    // Evento tras cada puzle
    public UnityEvent onTriggered;

    private bool alreadyTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;

        if(other.GetComponentInParent<CharacterController>() != null)
        {
            onTriggered?.Invoke();
            alreadyTriggered = true;
        }
    }
}
