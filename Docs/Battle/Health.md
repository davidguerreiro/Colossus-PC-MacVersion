# Health

This document covers how health is managed in battle for both enemies and player.

In this game, health is the amount of points of life that an entity (player, enemy or destructible) can have before changing to death state.

Health can only be always a round number (1,2,3, etc) or a half decimal (1.5, 2.5, 3.5) -- this is because damage and recovery can only be those numbers, always rounded.

For player, health is represented as **hearths** in the UI, similar to The Legend of Zelda games. A full hearth is 1 point of health and 0.5 is half heart.

For normal enemies or destructible enviroment elements, health is not represented in the UI.

For bosses and mid-bosses, health will be represented with a top-bar in the UI displayed only during boss battle.

The player will start the game with 3 hearts (3 points of health). The maximun is 20 hearts (20 points of life).