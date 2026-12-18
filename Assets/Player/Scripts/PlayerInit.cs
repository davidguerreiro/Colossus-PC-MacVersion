using UnityEngine;

/// <summary>
/// Coordinates initialization of the player's input, movement, and locomotion animation.
/// Initializes <see cref="PlayerInput"/> before passing it to <see cref="PlayerMovement"/>.
/// </summary>
public class PlayerInit : MonoBehaviour
{
    [Header("Dependencies")]
    public PlayerInput PlayerInput;
    public PlayerMovement PlayerMovement;
    public LocomotionAnimation PlayerAnimation;
    public FootstepTrigger FootstepTrigger;

    /// <summary>
    ///  Init player modules.
    /// </summary>
    public void InitPlayerModules()
    {
        // init read module input from player.
        PlayerInput.Init();

        // init movement player module.
        PlayerMovement.Init(PlayerInput);

        // init player animation module.
        PlayerAnimation.Init(PlayerMovement);

        // init player footsteps sound trigger.
        FootstepTrigger.Init(PlayerMovement);
    }
}
