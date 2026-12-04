using UnityEngine;

/// <summary>
/// Coordinates initialization of the player's input, movement, and locomotion animation.
/// Initializes <see cref="PlayerInput"/> before passing it to <see cref="PlayerMovement"/>.
/// </summary>
public class PlayerInit : MonoBehaviour
{
    [Header("Dependencies")]
    public PlayerInput playerInput;
    public PlayerMovement playerMovement;
    public LocomotionAnimation playerAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // TODO: This will be called from Level initialization and must
        // be called afeter player spawn.
        InitPlayerModules();
    }

    /// <summary>
    ///  Init player modules.
    /// </summary>
    public void InitPlayerModules()
    {
        // init read module input from player.
        playerInput.Init();

        // init movement player module.
        playerMovement.Init(playerInput);

        // init player animation module.
        playerAnimation.Init();
    }
}
