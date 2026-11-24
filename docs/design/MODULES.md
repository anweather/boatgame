# The modular approach, on one page

**The goal:** every system should move as fast as a new project. A change to the sea shouldn't need you to touch, rebuild or re-test the boats, the network or the menu.

**Why it was slow:** when we measured it, all 15 systems were in one loop, each reaching into the others' code in 187 places. A handful of shared files were edited by almost every task: the scene builder (31 tasks), island raising (22), the network session (19), the sky's update (19).

## The five moves

1. **A map of modules, written down.** One file (`tools/work/modules.txt`) says which module each source file belongs to and which modules it may use. The map runs one way: the world at the bottom (clock, settings, world size), then sea, sky, land, boats, player, sound, network, menu on top.

2. **A ratchet, not a rewrite.** Every existing coupling that breaks the map sits on a list (`tools/work/modules-known.txt`). The lint fails any new one, and the list may only shrink. It was 187 at the start of the night of 2026-11-22 and is 131 now.

3. **Modules register themselves instead of being listed in shared files.** This is what removes the files everyone edits:
   - The scene is built from parts each module brings.
   - An island is raised in steps each land feature brings.
   - Sounds are asked for by name.
   - Boats ask for "a crew member", not the player's class.
   - Boats and land talk to the network through one small port.
   - The clock's speed is requested, never set from outside.

4. **Rules and numbers live in plain code with no Unity.** The sailing, weather, ship plan and oars are built and tested in the core in seconds, by a builder with no Editor open. Unity only draws them and wires them in.

5. **Each module gets its own small scene, pictures and frame-rate line** (in progress). The sea and sky alone, or an island alone, can then be opened, checked and timed without the whole game.

**Last step, not yet done:** one compiled assembly per module, so the compiler enforces the map and Unity only recompiles the module you changed. It comes last because it only works once the couplings above are gone.

## How a change is checked

- The tools name which layers and modules a change touches, and only those checks run before merging (about 15 minutes on the PC; the Mac is taking 25 to 45).
- The slow checks run after the merge in a separate clone, and a failure is bisected to the task at fault.

## Where it stands (2026-11-23)

| Piece | State |
|---|---|
| Map, lint and ratchet | In |
| Scene from parts, island in steps, player in parts | Merged |
| Sounds, settings, clock, crew, network port | Merged |
| Sky stops pushing weather into everyone | Core half merged; Unity half queued |
| Two-player tests register themselves | Blocked: the two players stop agreeing |
| A scene per module | In progress on the Mac |
| An assembly per module | Queued, last |

The decision behind this is ADR 0022 (`docs/design/adr/0022-*.md`); the measurements are in `docs/design/studies/modules-2026-11-22.md`.
