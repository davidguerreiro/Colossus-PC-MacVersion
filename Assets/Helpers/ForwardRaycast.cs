using UnityEngine;

public class ForwardRaycast : MonoBehaviour
{
    [SerializeField] 
    private Transform rayOrigin;

    [SerializeField, Min(0f)] 
    private float distance = 1f;

    [SerializeField] 
    private LayerMask hitLayers = Physics.DefaultRaycastLayers;

    private Transform Origin => rayOrigin != null ? rayOrigin : transform;

    /// <summary>
    /// Returns the first/closests solid collider in front of the origin.
    /// </summary>
    /// <param name="hit"></param>
    /// <returns></returns>
    public bool TryGetHit(out RaycastHit hit)
    {
        Transform origin = Origin;

        return Physics.Raycast(
            origin.position,
            origin.forward,
            out hit,
            distance,
            hitLayers,
            QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Draws the configured ray when the object is selected.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Transform origin = Origin;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(origin.position, origin.forward * distance);
    }
}
