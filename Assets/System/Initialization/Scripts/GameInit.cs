using Rewired;
using UnityEngine;
using UnityEngine.Events;

public class GameInit : MonoBehaviour
{
    [Header("Game Modules")]   
    public PlayerInit PlayerInit;

    [Header("Scene Level Init Reference")]
    [SerializeField]
    private LevelInit levelInit;

    [Header("Event Hooks")]
    public UnityEvent onBeforeLoadingEvents;
    public UnityEvent onAfterLoadingEvents;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitGame();
        InitLevel();
    }

    /// <summary>
    /// Init game modules before gameplay and level init starts.
    /// </summary>
    private void InitGame()
    {   onBeforeLoadingEvents?.Invoke();
        // TODO: Pull data from current save game file to player and any other module that require saved data.

        // Init player modules.
        PlayerInit.InitPlayerModules();

        // Review if GameplayUI is needed

        // TODO: Add here all the other game modules initialization.

        onAfterLoadingEvents?.Invoke();
    }

    /// <summary>
    /// Init level.
    /// </summary>
    private void InitLevel()
    {
        levelInit.Init(PlayerInit.PlayerMovement);


        string spawnId = SceneTransition.TakeSpawnId(gameObject.scene) ?? "DefaultScene";
        levelInit.InitLevel("DefaultScene");
    }
}
