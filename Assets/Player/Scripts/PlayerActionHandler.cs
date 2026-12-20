using UnityEngine;

/// <summary>
/// Gives player interactions first claim on each Action press.
/// </summary>
public sealed class PlayerActionHandler : MonoBehaviour
{
    [SerializeField]
    private PlayerMovement playerMovement;

    private IActionInteraction actionInteraction;

    /// <summary>
    /// Tries a contextual interaction before requesting a dash.
    /// </summary>
    public void HandleActionPressed()
    {
        if (actionInteraction?.TryInteract() == true)
        {
            return;
        }

        // playerMovement.RequestDash();
    }

    /// <summary>
    /// Supplies the component that handles the player's contextual interactions.
    /// </summary>
    public void Init(IActionInteraction actionInteraction)
    {
        this.actionInteraction = actionInteraction;
    }
}
