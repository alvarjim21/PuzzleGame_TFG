using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public virtual void Interact(PlayerInteractor player)
    {
        Debug.Log("Interactuando con: " + gameObject.name);
    }
}
