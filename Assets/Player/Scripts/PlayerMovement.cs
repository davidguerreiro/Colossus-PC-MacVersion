using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Uses <see cref="PlayerInput"/> to move the player through a
/// <see cref="CharacterController"/> and turn toward the input direction
/// while movement is enabled.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Configurables")]
    public bool canMove;
    public float moveSpeed;
    public float rotateSpeed;
    public float gravity;

    private PlayerInput playerInput;
    private CharacterController characterController;

    private UnityEngine.Vector3 velocity;

    private void FixedUpdate()
    {
        if (canMove)
        {
            MovePlayer();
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

        UnityEngine.Vector3 moveInput = playerInput.GetFieldMovementVector();

        // TODO: Check how to get the speed to be passed to LocomotionAnimation

        if (moveInput.sqrMagnitude > 0.01f)
        {
            RotatePlayer(moveInput);
        }

        velocity.y = gravity * Time.deltaTime;

        UnityEngine.Vector3 movement = moveInput.normalized * moveSpeed * Time.deltaTime + velocity * Time.deltaTime;
        characterController.Move(movement);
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
        canMove = true;
    }

    /// <summary>
    /// Restrict player movement in game scene.
    /// </summary>
    public void RestrictPlayerFieldMovement()
    {
        canMove = false;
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
