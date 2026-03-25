using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonLook : MonoBehaviour
{
    public Transform playerBody;
    public float sensitivity = 0.1f;

    private Vector2 lookInput;
    private float xRotation;
    private NetworkInputHandler networkInputHandler;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();

        if (networkInputHandler == null)
            networkInputHandler = FindFirstObjectByType<NetworkInputHandler>();

        if (networkInputHandler != null)
            networkInputHandler.lookInput = lookInput;
    }

    void Update()
    {
        if (playerBody == null)
            return;

        float mouseY = lookInput.y * sensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
