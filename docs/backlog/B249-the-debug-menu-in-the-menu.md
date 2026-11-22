# B249. The debug panel in the menu, worked with a controller

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10**

## Goal

The user: "We need to move the debug mode to the menu so it's controller friendly." The debug panel is reached
and worked with the keyboard and mouse only.

## Build

1. A Debug page in the pause menu with every debug panel item (your own raft, the time, the weather; later flying,
   the view and the ship), each reached and worked with a controller's stick and buttons.
2. The old key still opens it.

## Done when

- A film working the page with a controller.
- The check layers the change touches.

## Changed by the user (2026-11-22): simple, not every dial

The user: "Simplifying the debug menu and the teleporting stuff, all those dials, is also important. I don't want
to bring that complexity into the pause menu... If you're not touching those, hide them behind another layer, an
Advanced menu, or don't make them tunable in the game at all; if we tune them, we'll tune them from outside the
game."

1. The pause menu's Debug page holds only a few plain actions, each one press: your own raft, go to the village /
   the forest island / open sea, time of day (dawn, noon, dusk, night), a storm in 10 minutes, and later flying,
   the view and the ship.
2. The pace's and the weather's dials leave the game: set from outside (the settings file or the command line,
   as the tools do). If any must stay, they go behind an Advanced page, not on the Debug page.
