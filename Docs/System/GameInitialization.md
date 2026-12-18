# Game Initialization

Game initialization happens every time a gameplay scene is initialized. A gameplay scene is a scene with a GameInit prefab with a GameInit script.

MainMenu, splash screen menu and those scenes with no gamplay does not have GameInit and thus initialization and logic is handled diferently in those scenes.

## Resposabilities

Game init handles the following:

- Checks if DontDestroyObjects (Player, UI, gameplay CAMERA) are set and initialized
- If not, reads save game data and initalizes player and all the Dont Destroy objects
- Calls Level init, which handles level initialization once the DontDestroy objects are initialized

## Dont destroy objects

These objects (or entities) must not be destroyed between scenes during gameplay, so their state is kept bewtween the duration of the game session. These elements must not be destroyed after initialization:

- Player
- Player Cameras
- GameplayUI
- Rewired