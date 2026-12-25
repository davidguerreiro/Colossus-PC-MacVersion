# Player Damage

This file describes how and what happens when the player gets damage.

First of all, player gets damage from:

- Colliding with a **hazard** (fire, an enemy body, spikes, etc)
- Getting impacted an enemy melee attack
- Getting impacted by a proyectile
- Falling into the water, lave or to an empty endless space (usually in dungeons)

When getting damage, the formula to apply the damage to the player is the following:

damage = damage source - player defense

If, after applying the formula, damage is < 0.5, 0.5 is applyed as the minumun damage. Player has no inmmunities, so
always receive a minimun of 0.5 from damage.

Get damage will always trigger damage animation. Damage animation has the following consecuences:

- Player enters state **"Damage"**.
- In Damage, player cannot move, which means CanMove is false, no dash can be performed.
- Triggers damage anim.
- Pushes sligtly the player in the contrary direction to the damage source.
- Lasts 0.3 seconds.
- Enters CanMove state straight, unless the player dies (which triggers **Death** state)

Damage can be received during dash state. Damage received during a Dash breaks the dash and damage the player as normal.