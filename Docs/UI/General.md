# General description of UI in this project.

For this project, UIs will be separated into different canvas, each of them holding a separate responsability, independet draw calls and separate layer order.

These are as follow:

- **PlayerGameplayCanvas**: Hearts, equipped item, and quick slots. This is the HUD the player sees while exploring.
- **EventCanvas**: Dialogue boxes, item pickup messages, and area names. Give dialogue its own panel so it can handle input independently of passive notifications.
- **MapCanvas**: The full-screen map if the player can open it independently. If the map is a tab in the pause menu, I’d put it in MenuCanvas as a panel. A minimap would belong in the HUD.
- **MenuCanvas**: Equipment, status, options, and save screens. Start with one canvas and a panel per page.
- **TransitionCanvas**: The black cover, with the highest sort order. Keep it alive across gameplay scene loads so it can cover the entire swap.
