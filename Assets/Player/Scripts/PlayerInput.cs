using UnityEngine;
using Rewired;

/// <summary>
/// Handles user input during gameplay.
/// Uses Rewired package for decoupling user input from real hardware.
/// </summary>
/// <seealso cref="https://guavaman.com/projects/rewired/docs/QuickStart.html"/>
/// Rewired documentation
/// </seealso>
public class PlayerInput : MonoBehaviour
{
    private Rewired.Player rePlayer;
    private Vector3 movementAxis;

    // Update is called once per frame
    void Update()
    {
        if (rePlayer != null)
        {
            // reads field input movement from player.
            ReadInputFieldMovement();
        }
    }

    /// <summary>
    /// Read input for player scene movement.
    /// </summary>
    private void ReadInputFieldMovement()
    {
        float moveX = rePlayer.GetAxis(RewiredConsts.Action.MoveHorizontal);
        float moveZ = rePlayer.GetAxis(RewiredConsts.Action.MoveVertical);

        movementAxis = new Vector3(moveX, 0, moveZ);
    }

    /// <summary>
    /// Exposes player field movement vector 3.
    /// </summary>
    /// <returns></returns>
    public Vector3 GetFieldMovementVector()
    {
        return movementAxis;
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    public void Init()
    {
        rePlayer = ReInput.players.GetPlayer(0);    // single player, hardcode reference to player ID 0.
    }
}
