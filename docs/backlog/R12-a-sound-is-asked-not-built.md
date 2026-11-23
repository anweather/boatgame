# R12. A sound is asked of the sound module, not built by the land and boat code

**Size:** S · **Milestone:** M1 · **Needs:** R01 · **Found by R01 (D22)**

## Goal

The land builds its own sounds 20 times (`WorldSwitch`, `DockBell`) and the boat does too (`Boat.cs:1438`, `Noise.Once` and its `Maker`), and the sound module reaches back into the land 8 times. `docs/studies/modules-2026-11-22.md` names each reach and its line.

## Build

1. One plain call low in the map: play this named sound here, this loud, once or held; the sound module registers itself as what answers it. The land, the boats and the player call it.
2. What the sound module needs of the land (where the surf, the fire, the bell are) it is told through a registered list, not by reaching into the land's types.
3. The lines this takes off `tools/modules-known.txt` are removed from it.

## Done when

- Reaches between the sound and the land, boats and player in `modules-known.txt`: the count before and after.
- The sound guards (`node tools/guards.mjs` for the sounds the spec of B05 names): the same levels within 1 dB.
- Nothing a player sees or hears changes: the quick scripted run's answer, the golden views and two players the same before and after.
- The check layers the change touches.

## Not in this task

- Any sound made louder, quieter or new (B272 is the user's).
