# R14. The player's settings are a plain value low in the map

**Size:** S · **Milestone:** M1 · **Needs:** R01 · **Found by R01 (D22)**

## Goal

The sky reaches the menu 9 times for `Settings` (`Sea/Pace.cs`), the network's voice does too, and `SaveGame.cs:32` holds a `PaceSettings`. Settings are read by everything, so they belong at the bottom, with the menu only editing them. `docs/studies/modules-2026-11-22.md` names each reach and its line.

## Build

1. The settings as a plain value in the world's module, with what loads and saves them; the menu edits it through that, and whoever reads a setting reads the value.
2. The lines this takes off `tools/modules-known.txt` are removed from it.

## Done when

- Reaches to the menu for settings in `modules-known.txt`: the count before, 0 after.
- A setting changed in the menu, saved, the game started again: read back the same (the script and its line).
- Nothing a player sees or hears changes: the quick scripted run's answer, the golden views and two players the same before and after.
- The check layers the change touches.

## Not in this task

- Any new setting.
