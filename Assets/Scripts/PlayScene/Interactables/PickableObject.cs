using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PickableObject : InteractableObject
{
    override public void Interact(PlayerInteractor player)
    {
        player.TryPickUp(this);
    }
}
