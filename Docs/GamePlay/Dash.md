# Dash

## Summary

Player can dash at the current looking direction with a quick somersault pressing the action button when the button is free of any event interaction. 

## Can be used by

- Player
- Enemies

## Implementation rules

- Dash can only be performed when moving.
- Dash can only be performed in the looking direction.
- Dash state cannot be canceled by player input.
- Dash state can be canceled by damage.
- Dash state can be canceled by death (get damage and die while in dash)
- Dash execution depends of CanMove state.
- Event interaction with action button has priority over dash
- We will review how Dash can cancel other states as block, shot, etc later in development. 