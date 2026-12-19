using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class LevelInit : MonoBehaviour
{  
    [SerializeField] 
    private PlayerSpawn[] entryPoints;

    [Header("Event Hooks")]
    [SerializeField]
    private UnityEvent onLevelInitialized;  

    private PlayerMovement playerMovement;

    /// <summary>
    /// Init level entry point.
    /// </summary>
    /// <param name="spawnId">string</param>
    public void InitLevel(string spawnId)
    {
        SpawnPlayer(spawnId);

        onLevelInitialized?.Invoke();
    }

    /// <summary>
    /// Find entry point to spawn player in level initialization.
    /// </summary>
    /// <param name="spawnId"></param>
    /// <returns>PlayerSpawn</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    private PlayerSpawn FindEntryPoint(string spawnId)
    {
        if (string.IsNullOrWhiteSpace(spawnId))
        {
            throw new ArgumentException("An entry point ID is required.", nameof(spawnId));
        }

        PlayerSpawn match = null;

        foreach (PlayerSpawn entryPoint in entryPoints)
        {
            if (entryPoint == null || entryPoint.SpawnId != spawnId)
            {
                continue;
            }

            if (match != null)
            {
                throw new InvalidOperationException($"Duplicate entry point '{spawnId}' in '{gameObject.scene.name}'.");
            }

            match = entryPoint;
        }

        return match ?? throw new InvalidOperationException($"Entry point '{spawnId}' was not found in '{gameObject.scene.name}'.");
    }

    /// <summary>
    /// Spawn player in the game scene using a player spawn
    /// marker.
    /// </summary>
    /// <param name="spawnId">spawnId</param>
    private void SpawnPlayer(string spawnId)
    {
        PlayerSpawn spawn = FindEntryPoint(spawnId);
        playerMovement.WarpTo(spawn.Position, spawn.Rotation);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    /// <param name="playerMovement">PlayerMovement</param>
    public void Init(PlayerMovement playerMovement)
    {
        this.playerMovement = playerMovement;
    }
}
