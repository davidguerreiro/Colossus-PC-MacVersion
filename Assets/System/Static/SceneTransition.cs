using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneTransition 
{
    private static (string SceneName, string SpawnId)? pendingArrival;
    
    /// <summary>
    /// Load scene async. Scene name and playerspawn ID are passed from event in the
    /// exiter scene.
    /// </summary>
    /// <param name="sceneName">string</param>
    /// <param name="spawnId">string</param>
    /// <exception cref="ArgumentException"></exception>
    public static void Load(string sceneName, string spawnId)
    {
        if (pendingArrival.HasValue)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName) || string.IsNullOrWhiteSpace(spawnId))
        {
            throw new ArgumentException("A destination scene path and spawn ID are required.");
        }

        pendingArrival = (sceneName, spawnId);

        try
        {
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        }
        catch
        {
            pendingArrival = null;
            throw;
        }
    }

    /// <summary>
    /// Returns and clears the spawn ID for current scene.
    /// Usually called on initialization to spawn player at
    /// selected playerspawn,
    /// </summary>
    /// <param name="scene">Scene</param>
    /// <returns>string</returns>
    public static string TakeSpawnId(Scene scene)
    {
        if (!pendingArrival.HasValue || pendingArrival.Value.SceneName != scene.name)
        {
            return null;
        }

        string spawnId = pendingArrival.Value.SpawnId;
        pendingArrival = null;
        return spawnId;
    }

    /// <summary>
    /// Reset pending arrival on each PlayMode session.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPendingArrival()
    {
        pendingArrival = null;
    }
}
