using Fusion;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -20f;
    public float lookSensitivity = 0.1f;
    public float attackCooldown = 0.45f;
    public AttackHitbox swordHitbox;

    private CharacterController controller;
    private NetworkCharacterController networkController;
    private Animator animator;
    private Vector3 velocity;
    private bool isDead;
    private int renderedAttackSequence;

    [Networked] private float SyncedMoveSpeed { get; set; }
    [Networked] private int AttackSequence { get; set; }
    [Networked] private TickTimer AttackCooldownTimer { get; set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        networkController = GetComponent<NetworkCharacterController>();
        animator = GetComponent<Animator>();
        velocity.y = -2f;
        ApplyMovementSettings();
    }

    public override void Spawned()
    {
        ApplyMovementSettings();

        if (!Object.HasInputAuthority)
            return;

        Camera cameraObject = Camera.main;
        if (cameraObject == null)
            return;

        FirstPersonLook cameraLook = cameraObject.GetComponent<FirstPersonLook>();
        if (cameraLook != null)
            cameraLook.playerBody = transform;
    }

    void ApplyMovementSettings()
    {
        if (networkController == null)
            return;

        networkController.maxSpeed = moveSpeed;
        networkController.jumpImpulse = jumpForce;
        networkController.gravity = gravity;
    }

    public override void FixedUpdateNetwork()
    {
        if (isDead)
            return;

        if (!GetInput(out NetworkInputData data))
            return;

        if (data.look.x != 0f)
            transform.Rotate(Vector3.up, data.look.x * lookSensitivity);

        Vector3 move = transform.forward * data.move.y + transform.right * data.move.x;

        if (networkController != null)
        {
            if (data.jump)
                networkController.Jump();

            networkController.Move(move);
        }
        else
        {
            controller.Move(move * moveSpeed * Runner.DeltaTime);

            if (controller.isGrounded && velocity.y < 0)
                velocity.y = -2f;

            if (data.jump && controller.isGrounded)
                velocity.y = jumpForce;

            velocity.y += gravity * Runner.DeltaTime;
            controller.Move(velocity * Runner.DeltaTime);
        }

        SyncedMoveSpeed = data.move.magnitude;

        if (data.attack && AttackCooldownTimer.ExpiredOrNotRunning(Runner))
        {
            AttackCooldownTimer = TickTimer.CreateFromSeconds(Runner, attackCooldown);
            AttackSequence++;
        }
    }

    public override void Render()
    {
        if (animator != null)
            animator.SetFloat("Speed", SyncedMoveSpeed);

        if (renderedAttackSequence == AttackSequence)
            return;

        renderedAttackSequence = AttackSequence;

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    public void EnableHitbox()
    {
        if (swordHitbox != null)
            swordHitbox.EnableHitbox();
    }

    public void DisableHitbox()
    {
        if (swordHitbox != null)
            swordHitbox.DisableHitbox();
    }

    public void SetDead()
    {
        isDead = true;
    }
}
