using System;
using UnityEngine;

public class LevelInit : MonoBehaviour
{  
    [SerializeField] 
    private PlayerSpawn[] entryPoints;

    /// <summary>
    /// Find entry point to spawn player in level initialization.
    /// </summary>
    /// <param name="spawnId"></param>
    /// <returns>PlayerSpawn</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public PlayerSpawn FindEntryPoint(string spawnId)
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
}
