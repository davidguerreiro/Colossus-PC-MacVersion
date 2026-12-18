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
    public float PlanarSpeed { get; private set; }
    public bool IsGrounded { get; private set; }

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float rotateSpeed;

    [SerializeField]
    private float gravity;

    [SerializeField, Min(0f)]
    private float groundedDownSpeed = 4.5f;

   [Header("Events")]
    public UnityEvent OnAllowMovement;
    public UnityEvent OnRestrictMovement;


    private PlayerInput playerInput;
    private CharacterController characterController;

    private UnityEngine.Vector3 velocity;

    private void FixedUpdate()
    {
        if (CanMove)
        {
            MovePlayer();
        } else
        {
            ResetPlanarSpeed();
        }
    }

    /// <summary>
    /// Calculate player movement and rotation
    /// based on given player input.
    /// </summary>
    private void MovePlayer()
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

        // apply gravity.
        float deltaTime = Time.fixedDeltaTime;

        if (characterController.isGrounded && velocity.y < 0f)
        {
            velocity.y = -groundedDownSpeed;
        } else
        {
            velocity.y += gravity * deltaTime;
        }

        UnityEngine.Vector3 movement = (moveInput.normalized * moveSpeed + velocity) * deltaTime;
        UnityEngine.Vector3 startPosition = transform.position;

        characterController.Move(movement);

        // TODO: Check if it is worthy to move this to OnMoving Unity Event to avoid the direct call in MovePlayer
        // and allow other events to be triggered when moving.
        PlanarSpeed = PlanarMovement.CalculateSpeed(transform.position - startPosition, Time.deltaTime);
        IsGrounded = characterController != null && characterController.isGrounded;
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
    /// Init class method.
    /// </summary>
    /// <param name="playerInput">PlayerInput</param>
    public void Init(PlayerInput playerInput)
    {
        this.playerInput = playerInput;
        characterController = GetComponent<CharacterController>();
    }
}
