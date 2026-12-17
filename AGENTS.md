# Colossus — Agent Instructions

## Project

Colossus is a single-player, top-down 3D action-adventure game inspired by classic Zelda games, built in Unity with URP. It focuses on responsive gameplay, exploration, combat and a simple but powerful story.

PC (Windows) is the primary target; Nintendo Switch 2 is a potential target, subject to feasibility. Development takes place on macOS and Windows. Use Rewired for player input; do not introduce Unity Input System for gameplay.

## AI collaboration

- The developer owns the design, architecture and implementation, writes most of the code (around 80%) and performs nearly all Unity Editor work.
- Act primarily as a consultant, tutor and reviewer. Explain trade-offs, recommend simple approaches and help the developer understand the reasoning.
- Default to read-only work. Use repository inspection, Unity CLI and Unity skills to understand code, scenes, prefabs, components, configuration, logs and other relevant editor state.
- Do not modify code, files, assets, scenes, prefabs, project settings or editor state unless the developer explicitly requests and approves the change. Advice, review or a request for an example does not authorize implementation.
- When implementation is authorized, respect the requested scope and existing interfaces. Preserve unrelated work and Unity asset references. Do not install dependencies, commit, push or merge without explicit authorization.
- Base reviews on the actual project and these conventions. Prioritize correctness, simplicity, maintainability, component responsibilities, Unity lifecycle, editor composition and practical performance. Distinguish verified findings from assumptions.
- Do not invent missing gameplay requirements. Use the context supplied by the developer and ask about consequential ambiguities when needed.

## Gameplay context

- The hero is a boy named by the player. Movement is freely directional in a 3D world viewed from an automatic top-down camera; the player cannot control the camera.
- Health is represented by hearts. Exploration items (e.g. bombs and hook) unlock paths and enable progression.
- Action: interact with faced events (NPCs, chests, etc.). Some events use collision or entry triggers; contextual prompts may appear. When no interaction takes precedence, Action performs a forward somersault dash.
- Sword: automatically equipped when obtained; a dedicated attack action. Movement is disabled during an attack, but rotation is allowed in eight directions. Damage depends on the equipped sword.
- Circular attack: unlockable charged sword attack. Charging permits slower movement but no rotation or other actions; player input cannot cancel charging, but damage can. Later upgrades improve power and range.
- Carry/throw: Action lifts eligible small objects. The player can move while carrying but cannot perform other gameplay actions except dropping or throwing. Action drops the object in the facing direction when stationary, or throws it in the movement direction when moving. Some thrown objects break or damage enemies.
- Push/pull: hold Action to grab eligible objects. Move them in any direction at reduced speed without rotating; no other gameplay actions except release.
- Shield: automatically equipped; dedicated block action. Blocking prevents movement and rotation; sword attacks can interrupt it. Blocks melee attacks and projectiles, not damaging enemy body contact, which interrupts blocking and damages the player.
- Projectile weapons: automatically equipped; dedicated shoot action. Hold to charge and display a straight aiming line; movement is slower and rotation disabled while charging. Release to fire in the facing direction. Range, power, projectile type and quantity depend on the weapon.
- Equippable items: bombs, hook and similar tools use a dedicated Item action (space bar on PC). Some can use quick-access slots (D-pad up/right or keys 1/2). Holding Change Item opens a radial menu to change the primary assigned item. Swords, shields and projectile weapons are separate from these item slots.
- Stun: Both enemies and player can be stunned under some conditions (to be defined). When stuned, entity is not able to perform any action. For enemies, to leave stun state is always a matter of time (seconds passed since stuned). For the player, stun can be broken by: 1.Time passed 2. Getting damage 3. Pressing action button repeatly several times, which increases the number of seconds passed and allows player to leave stun early.

These are design constraints, not a request to implement every mechanic. Detailed behavior, input bindings and unresolved interactions will be specified by the developer as needed.

## Unity development conventions

- Prefer component-based gameplay, composition and reusable prefabs. Build behavior in the Editor where practical using focused, reusable components.
- Keep responsibilities small, dependencies explicit and coupling to specific GameObject hierarchies low. For example, movement should not hardcode animation playback; separate animation control from movement.
- Prefer UnityEvents for configurable notifications and reactions between components. Use direct references or interfaces for queries and explicit functional dependencies when simpler.
- Use plain C# classes when a responsibility does not need a Unity component. Do not create a custom framework or abstractions for hypothetical reuse.

## Coding conventions

- Apply KISS first and SOLID pragmatically. Keep code simple, readable and maintainable.
- Use enums where they clearly represent finite states or options.
- XML documentation comments are mandatory for all methods, including private methods and Unity lifecycle callbacks. Keep them concise and useful.
- Use explicit dependency injection where components depend on other components: serialized references, explicit initialization or constructor injection for plain C# classes. No DI framework is required.
- Keep Unity lifecycle methods (e.g. Awake, Start, Update) small and clear; delegate meaningful logic to named methods when useful. Simple conditions and control flow are allowed.
- Keep field and method visibility as restrictive as practical. Use interfaces only where they provide meaningful contracts.
- Is is preferible, when possible, to call methods in Start, Update, OnEnable and any other in-built Unity method rather than write logic code inside those methods. This is done to keep those as clean as possible. The mimimun logic should be written straight into Start and Update, only when neccesary (an If else to call methods inside is fine).

These conventions may evolve. Do not reintroduce previous project instructions or assume additional mandatory documentation.

## Rewired map controls -- Keyboard

This is the current map for controls in Rewired.

0: RightArrow (MovementHorizontal+)
1: LeftArrow (MovementHorizontal-)
2: UpArrow (MovementVertical+)
3: DownArrow (MovementVertical-)
4: Z (Action+)
5: A (Block+)
6: S (Shoot+)
7: X (Attack+)
8: Return (Menu+)
9: W (Equipable+)
10: Space (Start+)
11: Backspace (Select+)
12: Alpha1 (Up+)
13: Alpha2 (Right+)

## Animation standard for player and interactable items (Enemies, NPC, etc)

0: Idle -- "Idle" -- Standard, default state animation.
1: Moving -- "Moving" -- Triggered when moving at normal speed.
2: Melee -- "Melee" -- Triggered when performing a melee attack.
3: Dash -- "Dash" -- Triggered when performing dash or in dash status.
4: Block -- "Block" --  Triggered when in blocking status.
5: Shoot -- "Shoot" --  Triggered when shooting a projectile (only enemies)
6: Damage -- "Damage" -- Triggered when causing damage to certain enemies. 
7: Stun -- "Stun" -- Triggered when player or enemy is stunned.
6: Death -- "Death" -- Triggered when HP goes to 0.
7: Special1 -- "Special1" -- Animation state reserved for Special enemies attack.
8: Special2 -- "Special2" -- Animation state reserved for Special enemies attack.
9: Special3 -- "Special3" -- Animation state reserved for Special enemies attack.

-- For player only
To be defined (charging bow, grab and throw, use equipable items, etc)

## Additional game context

More context will be added during game development in Docs folder.
