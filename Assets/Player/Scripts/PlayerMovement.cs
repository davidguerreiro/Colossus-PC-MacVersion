using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

/// <summary>
/// Uses <see cref="PlayerInput"/> to move the player through a
/// <see cref="CharacterController"/> and turn toward the input direction
/// while movement is enabled.
/// </summary>
public class PlayerMovement : MonoBehaviour, ILocomotionState
{
    [Header("Configurables")]
    public bool CanMove;

    /// <inheritdoc />
    public float PlanarSpeed { get; private set; }

    /// <inheritdoc />
    public bool IsGrounded { get; private set; }

    /// <inheritdoc />
    public bool IsDashing => dashTimeRemaining > 0f;

    [Header("Movement Settings")] 
    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float rotateSpeed;

    [SerializeField]
    private float gravity;

    [SerializeField, Min(0f)]
    private float groundedDownSpeed = 4.5f;

    [Header("Dash Settings")]

    [SerializeField, Min(0.01f)]
    private float dashSpeed = 8f;

    [SerializeField, Min(0.01f)]
    private float dashDuration = 0.25f;

    [Header("Events")]
    public UnityEvent OnAllowMovement;
    public UnityEvent OnRestrictMovement;
    public UnityEvent onDashAction;


    private PlayerInput playerInput;
    private CharacterController characterController;
    private UnityEngine.Vector3 velocity;
    private const float MinimumDashPlanarSpeed = 0.1f;
    private bool dashRequested;
    private float dashTimeRemaining;
    private UnityEngine.Vector3 dashDirection;

    private void FixedUpdate()
    {
        if (dashRequested)
        {
            dashRequested = false;
            TryStartDash();
        }

        if (dashTimeRemaining > 0f)
        {
            MoveDash();
        }
        else if (CanMove)
        {
            Move();
        } else
        {
            ResetPlanarSpeed();
        }
    }

    /// <summary>
    /// Calculate player movement and rotation
    /// based on given player input.
    /// </summary>
    private void Move()
    {
        if (playerInput == null)
        {
            return;
        }

        const float minImput = 0.1f;
        UnityEngine.Vector3 moveInput = playerInput.GetFieldMovementVector();

        // calculate rotation.
        if (moveInput.sqrMagnitude <= minImput * minImput)
        {
            moveInput = UnityEngine.Vector3.zero;
        } else
        {
            moveInput = UnityEngine.Vector3.ClampMagnitude(moveInput, 1f);
            RotatePlayer(moveInput);
        }

        // apply movement to player gameObject.
        MoveCharacter(moveInput.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    /// <summary>
    /// Applies horizontal displacement and gravity, then records actual movement.
    /// </summary>
    private void MoveCharacter(UnityEngine.Vector3 planarDisplacement)
    {
        float deltaTime = Time.fixedDeltaTime;

        // apply gravity.
        if (characterController.isGrounded && velocity.y < 0f)
        {
            velocity.y = -groundedDownSpeed;
        }
        else
        {
            velocity.y += gravity * deltaTime;
        }

        UnityEngine.Vector3 startPosition = transform.position;
        characterController.Move(planarDisplacement + velocity * deltaTime);

        // TODO: Check if it is worthy to move this to OnMoving Unity Event to avoid the direct call in MovePlayer
        // and allow other events to be triggered when moving.
        PlanarSpeed = PlanarMovement.CalculateSpeed(transform.position - startPosition, deltaTime);
        IsGrounded = characterController.isGrounded;
}

    /// <summary>
    /// Rotate player towards given Vector3.
    /// </summary>
    /// <param name="towards">Vector3</param>
    public void RotatePlayer(UnityEngine.Vector3 towards)
    {
        UnityEngine.Quaternion targetRotation = UnityEngine.Quaternion.LookRotation(towards);
        transform.rotation = UnityEngine.Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    /// <summary>
    /// Allow player movement in game scene.
    /// </summary>
    public void AllowPlayerFieldMovement()
    {
        CanMove = true;
        OnAllowMovement?.Invoke();
    }

    /// <summary>
    /// Restrict player movement in game scene.
    /// </summary>
    public void RestrictPlayerFieldMovement()
    {
        CanMove = false;
        ClearDash();

        OnRestrictMovement?.Invoke();
    }

    /// <summary>
    /// Reset planar speed - player real speed on
    /// movement.
    /// </summary>
    public void ResetPlanarSpeed()
    {
        PlanarSpeed = 0;
    }

    /// <summary>
    /// Stops the current dash and discards any pending
    /// dash request.
    /// </summary>
    private void ClearDash()
    {
        dashRequested = false;
        dashTimeRemaining = 0;
    }

    /// <summary>
    /// Moves player to given position and rotation. Usually used for
    /// spawning player across the game scenes.
    /// </summary>
    /// <param name="position">Vector3</param>
    /// <param name="rotation">Quaternion</param>
    public void WarpTo(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        Physics.SyncTransforms();
        velocity = UnityEngine.Vector3.zero;

        ResetPlanarSpeed();
        IsGrounded = false;
    }

    /// <summary>
    /// Queues one dash attempt for the next physics step.
    /// </summary>
    public void RequestDash()
    {
        dashRequested = true;
    }

    /// <summary>
    /// Starts a dash in the current facing direction when movement permits it.
    /// </summary>
    private void TryStartDash()
    {
        if (!CanMove || dashTimeRemaining > 0f || PlanarSpeed <= MinimumDashPlanarSpeed)
        {
            return;
        }

        dashDirection = UnityEngine.Vector3
            .ProjectOnPlane(transform.forward, UnityEngine.Vector3.up)
            .normalized;

        dashTimeRemaining = dashDuration;

        onDashAction?.Invoke();
    }

    /// <summary>
    /// Advances the dash along the heading captured when it began.
    /// </summary>
    private void MoveDash()
    {
        float dashStep = Mathf.Min(dashTimeRemaining, Time.fixedDeltaTime);
        MoveCharacter(dashDirection * dashSpeed * dashStep);
        dashTimeRemaining -= dashStep;
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    /// <param name="playerInput">PlayerInput</param>
    public void Init(PlayerInput playerInput)
    {
        this.playerInput = playerInput;
        characterController = GetComponent<CharacterController>();
    }
}
