
/// <summary>
/// Provides the current movement speed along the ground plane.
/// </summary>
public interface ILocomotionSpeed
{
    /// <summary>
    /// Gets the magnitude of the current velocity along the XZ plane, in Unity units per second.
    /// </summary>
    float PlanarSpeed { get; }    
}
