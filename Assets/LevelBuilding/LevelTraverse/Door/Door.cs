using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour
{
    private enum DestinationType
    {
        SameScene,
        OtherScene
    }

    [SerializeField] 
    private Collider doorCollider;

    [SerializeField] 
    private DestinationType destinationType;

    [Header("Same Scene")]
    [SerializeField] 
    private PlayerSpawn destinationSpawn;

    [Header("Other Scene")]
    [SerializeField] 
    private string destinationSceneName;

    [SerializeField] 
    private string destinationSpawnId;

    [Header("Event hooks")]
    public UnityEvent onBeforeTraversingDoor;

    private Collider activatingPlayer;

    /// <summary>
    /// Checks wheter the player can interact with the door.
    /// </summary>
    /// <param name="other">Collider</param>
    private void OnTriggerStay(Collider other)
    {
        if (!isActiveAndEnabled || activatingPlayer != null
            || other is not CharacterController
            || !other.TryGetComponent<PlayerInit>(out var player)
            || !player.PlayerMovement.CanMove
            || !player.TryGetComponent<ForwardRaycast>(out var detector)
            || !detector.TryGetHit(out var hit)
            || hit.collider != doorCollider)
        {
            return;
        }

        activatingPlayer = other;
        Travel(player.PlayerMovement);
    }

    /// <summary>
    /// Let´s the player to reuse the door after leaving the
    /// dooor trigger collider
    /// </summary>
    /// <param name="other">Collider</param>
    private void OnTriggerExit(Collider other)
    {
        if (other == activatingPlayer)
        {
            activatingPlayer = null;
        }
    }

    /// <summary>
    /// Sends the player to the configured destination.
    /// </summary>
    /// <param name="playerMovement"></param>
    private void Travel(PlayerMovement playerMovement)
    {
        if (destinationType == DestinationType.OtherScene)
        {
            SceneTransition.Load(destinationSceneName, destinationSpawnId);
            return;
        }

        if (destinationSpawn == null)
        {
            Debug.LogError("Assign a destination spawn to this door.", this);
            return;
        }
        
        onBeforeTraversingDoor?.Invoke();
        playerMovement.WarpTo(destinationSpawn.Position, destinationSpawn.Rotation);
    }
}
