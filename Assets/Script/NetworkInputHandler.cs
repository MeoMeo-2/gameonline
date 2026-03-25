using UnityEngine;

public class NetworkInputHandler : MonoBehaviour
{
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public Vector2 lookInput;
    [HideInInspector] public bool jumpInput;
    [HideInInspector] public bool attackInput;

    void Awake()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterInputHandler(this);
    }

    void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterInputHandler(this);
    }

    public NetworkInputData GetNetworkInput()
    {
        return new NetworkInputData
        {
            move = moveInput,
            look = lookInput,
            jump = jumpInput,
            attack = attackInput
        };
    }

    public void AfterInputSent()
    {
        lookInput = Vector2.zero;
        jumpInput = false;
        attackInput = false;
    }
}
