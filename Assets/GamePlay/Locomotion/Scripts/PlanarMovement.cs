using UnityEngine;

/// <summary>
/// Calculates horizontal movement speed from XZ displacement and elapsed time.
/// </summary>
internal static class PlanarMovement
{
    /// <summary>
    /// Calculates XZ speed from displacement over a positive time step.
    /// </summary>
    /// <param name="displacement"></param>
    /// <param name="deltaTime"></param>
    /// <returns></returns>
    internal static float CalculateSpeed(Vector3 displacement, float deltaTime)
    {
        displacement.y = 0f;
        return displacement.magnitude / deltaTime;
    }
}
