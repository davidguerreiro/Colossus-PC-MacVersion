
/// <summary>
/// Provides locomotion state contract.
/// </summary>
public interface ILocomotionState
{
    /// <summary>
    /// Gets the magnitude of the current velocity along the XZ plane, in Unity units per second.
    /// </summary>
    float PlanarSpeed { get; }

    /// <summary>
    /// Checks whether the entity is grounded in the floor.
    /// </summary>
    bool IsGrounded { get; }

    /// <summary>
    /// Gets whether the entity is dashing.
    /// </summary>
    bool IsDashing { get; }
}
