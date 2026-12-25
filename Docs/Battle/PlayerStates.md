# Player States

This file as a description of every state the player can have during gameplay:

- **Normal**: The default state, CanMove is enabled and the player can perform all kind of actions during gameplay (attack, move, dash, grab, carry, interact, etc)

- **CannotMove**: CanMove is disabled. This is the state when in events, in menu, etc.
- **DashState**: Player is performing a dash, which blocks any other kind of interaction.
- **Damage**: Player is getting damage. Cannot move or get any damage in this state.
- **Stuned**: Player cannot perform any action. Stun animation is displayed. Pressing action button repeteadly removes this state sooner. Getting damage from enemy or proyectile also removes this state.
- **Death**: Player cannot move or perform any action. This state is triggering when health is 0 and does recover or change to any other state, 