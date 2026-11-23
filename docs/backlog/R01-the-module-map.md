# R01. The module map: who uses whom, written down and held by lint

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22** (D22)

## Goal

D22: every system a module that moves alone. First measure the coupling and stop it growing. No Unity is needed.

## Build

1. `tools/modules.txt`: the modules (the sea, the sky and weather, the far field, the land, the boats, the ship, the player, life, look, sound, the network, the save, the clock and the world, the measurers and test players) by folder and file, and for each which others it may use. Start from `docs/studies/architecture-review.md`, `tools/layers.txt` and the audit's notes (`docs/studies/audit-2026-11-22/code-health.md`, `horizon-pipeline.md` section 3).
2. `node tools/modules.mjs`: from the C# under `unity/Assets/Boat/Scripts` and `Editor` (which file defines each type, which files name it) and the shaders (includes, globals written and read), the references between modules: a table module by module, the cycles, the twenty worst reach-ins by count with file and line, and the shared functions most modules edit.
3. Lint: a reference the map does not allow fails when new; the old ones are kept in a list whose count may only fall (`tools/modules-known.txt`, the curator's).
4. `node tools/modules.mjs <base>`: the modules a branch touches, beside `layers.mjs`'s layers.

## Done when

- The table, the cycles and the twenty worst reach-ins, in `docs/studies/modules-2026-11-22.md`, with a plain paragraph a module on what would have to move for it to stand alone.
- A reference added on purpose across the map fails lint; one taken out lowers the count (tool tests).
- The tools' tests and lint on the tip: no errors (the old reaches listed, their count in the log).
- The check layers the change touches.

## Not in this task

- Moving any game code.
