using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateManager : MonoBehaviour
{
    // Referencias al jugador
    private StarterAssetsInputs inputs;
    private PlayerInteractor interactor;

    // Estados de bloqueo
    public bool MovementLocked {  get; private set; }
    public bool InteractionLocked { get; private set; }

    private void Awake()
    {
        inputs = GetComponent<StarterAssetsInputs>();
        interactor = GetComponent<PlayerInteractor>();
    }

    private void Update()
    {
        if (MovementLocked)
        {
            inputs.sprint = false;
            inputs.move = Vector2.zero;
            inputs.jump = false;
        }

        TestLockMovement();
        TestUnlockMovement();
    }

    public void LockMovement()
    {
        MovementLocked = true;
    }

    public void UnlockMovement()
    {
        MovementLocked = false;
    }

    public void LockInteraction()
    {
        InteractionLocked = true;
    }

    public void UnlockInteraction()
    {
        InteractionLocked = false;
    }

    private void TestLockMovement()
    {
        if (Keyboard.current == null || !Keyboard.current.mKey.wasPressedThisFrame)
            return;
        LockMovement();
    }

    private void TestUnlockMovement()
    {
        if (Keyboard.current == null || !Keyboard.current.nKey.wasPressedThisFrame)
            return;
        UnlockMovement();
    }
}
