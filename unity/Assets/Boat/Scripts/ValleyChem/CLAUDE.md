# The valley's chemistry

Code in `Assets/Boat/Scripts/ValleyChem/`: the valley isle as a chemistry world (I26a, D41, D55), plain C# over the
chemistry core (`packages/com.anweather.chemistry-core`), proved without Unity.

- `ValleyCells`: the isle's file (`StreamingAssets/ValleyIsle`, read by `IsleFileGround`) as the core's source
  (`IChunkSource`). Each cell's look made as the core's ground by the user's ruling (RULINGS.md, "The valley isle's
  chemistry", 2026-12-05): Low, Mid and Field grass, High brush, Beach sand, Cliff stone, Road dirt, Lake (`pit`),
  River (`river`) and Sea (`pit`) under 4 of water. Its `Version` is `valley-isle:` and the file's `inputs`, so a
  world made from another file is another world. Heights are not taken yet.
- `ValleyChemistry`: the game's rules (`StreamingAssets/Chemistry`, `ReadRules`) with the valley's own settings
  (`ValleyRules`), a world of 1728 x 1728 cells (27 x 27 chunks) made from `ValleyCells` with every chunk asleep;
  `CellOf` turns world metres into the isle's cells around `IslandPlan.ValleyCentre`, `MetresOf` back; `Step(players)`
  plans with the core's `ChunkPlanner`, applies the switches and steps the world once (six steps a second of play).
- **The valley's settings**, set on its rules and not in `sim.json`: a chunk wakes within 4 chunks of a player (about
  400 m) and stays awake to 6 (about 580 m), twice the core's (the user, 2026-12-05); no chunk lingers past the keep
  (`LingerChunks` 0: the core's linger would carry a fire away from everyone 16 chunks at a time, 5 minutes each), so
  a fire freezes at the last awake chunk and goes on when someone comes back; the 5e game's own weather (rain,
  storms, meteor showers) never acts (`CalmPeriods` for ever). With nobody given, everything sleeps and the world steps
  with nothing awake.
- Not here yet: drawing the cells (I26b), Unity play and its host, torches, meteors, rain, joiners, saving a burn (the
  isle comes back fresh on a reload).

## As a module (R25)

- **Is:** `Boat.ValleyChem`, the module `valleychem` (`uses world landplan chemistry`): the first game assembly that
  names the chemistry's assemblies (`Chemistry`, `Chem.Land`).
- **Faces:** none yet; the game will call `ValleyChemistry.Step` with the players' places. **May reference:**
  `Boat.LandPlan`, `Chemistry`, `Chem.Land` and `Boat.Analyzers` (it names no type of `Boat.World` yet, so it does not reference it).
- **Shaders:** none. **Tests:** `core/Tests.Valleychem/ValleyChemistryTests.cs` (the project `Tests.Valleychem`,
  which references `core/Chemistry`); no Unity tests. `core/World/World.csproj` compiles this folder and so references
  `core/Chemistry`.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs`,
  `dotnet test core/Tests.Valleychem` and its long test (`--settings core/Tests/long.runsettings`).
- **Gotchas:** the core's own world is `Chem.World`; the game's `World` wins a bare name in a file here, so name the
  core's by an alias (`using CellWorld = Chem.World;`). A test's first `Step` wakes 81 chunks and holds about 46 MB more
  (their cells unpacked with the ring round them).
