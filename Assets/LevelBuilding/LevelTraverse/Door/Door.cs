using System.Collections;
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
    [SerializeField]
    private float secondsBeforeWarp = 1f;    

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
    public UnityEvent onAfterTraversingDoorSameScene;

    private Collider activatingPlayer;
    private PlayerMovement playerMovement;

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
        playerMovement = player.PlayerMovement;

        onBeforeTraversingDoor?.Invoke();
        Travel();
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
    /// Triggers player warp logic in game scene.
    /// </summary>
    public void Travel()
    {
        StartCoroutine(TravelRoutine());
    }

    /// <summary>
    /// Sends the player to the configured destination.
    /// </summary>
    private IEnumerator TravelRoutine()
    {
        if (destinationType == DestinationType.OtherScene)
        {
            SceneTransition.Load(destinationSceneName, destinationSpawnId);
            yield return null;
        }

        if (destinationSpawn == null)
        {
            Debug.LogError("Assign a destination spawn to this door.", this);
            yield return null;
        }
        
        yield return new WaitForSeconds(secondsBeforeWarp);
        playerMovement.WarpTo(destinationSpawn.Position, destinationSpawn.Rotation);

        onAfterTraversingDoorSameScene?.Invoke();
    }
}
