using Rewired;
using UnityEngine;
using UnityEngine.Events;

public class GameInit : MonoBehaviour
{
    [Header("Game Modules")]   
    public PlayerInit PlayerInit;

    [Header("Event Hooks")]
    public UnityEvent onBeforeLoadingEvents;
    public UnityEvent onAfterLoadingEvents;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitGame();   
    }

    /// <summary>
    /// Init game modules before gameplay and level init starts.
    /// </summary>
    public void InitGame()
    {   onBeforeLoadingEvents?.Invoke();
        // TODO: Pull data from current save game file to player and any other module that require saved data.

        // Init player modules.
        PlayerInit.InitPlayerModules();

        // TODO: Add here all the other game modules initialization.

        onAfterLoadingEvents?.Invoke();
    }
}
