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

**Last step, begun (T111, 2026-11-27):** one compiled assembly per module, so the compiler enforces the map and Unity only recompiles the module you changed. The first three: `Boat.World` (`World`, `Seeded`), `Boat.IslandMaker` (the island maker, its four game-facing files moved out to `Scripts/MadeIslands/`) and `Boat.CityLook` (the city's look: the kit's drawer, the paving, the blocks, the furniture; `Scripts/City/Look/`, sealed by the lint to `Scripts/City/`). The rest of the game is still one assembly, and it uses all three, so a change in them still recompiles it (`unity/Assets/Boat/Scripts/City/CLAUDE.md`, "Its assemblies"). The map for the rest, assembly by assembly with its crossings and the rounds in order: `docs/design/studies/T118/README.md` (T118; R07 is the split).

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
| An assembly per module | Begun: the world, the island maker and the city's look (T111) |

The decision behind this is ADR 0022 (`docs/design/adr/0022-*.md`); the measurements are in `docs/design/studies/modules-2026-11-22.md`.

## Cutting a module into an assembly of its own (T111, T114: how the city was cut; the next follows it)

1. **Find what it stands on.** List every type its files name outside the module (the scan: `node tools/work/modules.mjs
   --reaches <module>`, or the core's own: `tools/lib/picked.mjs`'s `survey`). What is plain and depends on nothing
   (the city's `World`, `Seeded`, `GameClock`, `Cost`, `Every`) moves down into `Scripts/World/` (`Boat.World`); what is
   the module's own and plain goes in its folder.
2. **Bottom up.** An assembly is a folder with an `.asmdef`; it can use only other assemblies, never the game's
   (`Assembly-CSharp`). Cut the lowest first (`Boat.World`, then `Boat.IslandMaker`), each compiling on its own, then the
   module. A file in the folder that faces the game (the island maker's `MadeIslands`, `Growth`, `NearestCity`) moves out
   to a folder beside it, staying the module's in `tools/work/modules.txt`.
3. **A face for each thing the module needs from the game.** A face is a small interface in an assembly the module
   uses (the city's in `Scripts/City/Faces/`, `Boat.CityFaces`), with a static holder (`CityFaces.Sea`, `.Islands`,
   `.Crew`, `.Boats`) the module reads and nothing more: the sea's level, not the `Sea`. The game fills it before the
   first scene loads (`[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]` in a file of the module's own in the game's
   assembly: `City/Game/CityFacesFilled`), and that file is the only place the two meet. Code the module does for the
   game (the city's boats) moves out to the game's side (`City/Game/CityBoats`) rather than becoming a face of its own.
4. **What the game asks of the module** goes through a registered part: a scene part (the builders, `Editor/`) or a
   list in the world the game reads (`MenuRows.Debug`, the city's Debug row), never the game naming the module.
5. **Seal it.** A row in `tools/work/rules/assemblies.mjs` (`Sealed`): the assembly, its folder and who may name it;
   the lint fails anything else that names its types. Show it failing once.
6. **Say what a change runs.** `picked.mjs` (`CityLook` for the city) and how-we-work: a change only inside the module runs
   its own test project, the lint and its own pictures.
7. **Check it once**, since files move: the game builds, the Editor's tests, the quick scripted run's number, the
   module's own walk or pictures, and two players if the module is in the network's scenes; then Unity's compile after a
   change in it, before and after (the Editor's log: `Tundra build success (n seconds)`).

