using UnityEngine;
using UnityEngine.InputSystem;

public class InputBridge : MonoBehaviour
{
    public NetworkInputHandler networkInputHandler;

    void Awake()
    {
        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();

        if (networkInputHandler == null)
            return;

        networkInputHandler.moveInput = ctx.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();

        if (networkInputHandler == null)
            return;

        networkInputHandler.lookInput = ctx.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();

        if (networkInputHandler == null)
            return;

        if (ctx.performed)
            networkInputHandler.attackInput = true;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();

        if (networkInputHandler == null)
            return;

        if (ctx.performed)
            networkInputHandler.jumpInput = true;
    }
}
