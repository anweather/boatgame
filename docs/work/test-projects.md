# The core's tests, a project a module (T104)

The core's tests were one project (`core/Tests/Tests.csproj`) that compiled every test file and referenced all of the
game's core code (`core/World`). They are now a project a module of `tools/work/modules.txt` that has core tests, each
compiling the **same files** as before: no test file moved; thirteen got a mark that says they cannot share a process's
threads (below).

## How it is put together

- `core/Tests.props`: what every test project shares (NUnit, `core/Tests/default.runsettings`, server garbage
  collection, `core/TestParallel.cs`), and a `BoatTest` row a test file naming the project it runs in (`Project`),
  with `Why` where it is not its own module's.
- `core/Tests.<Module>/Tests.<Module>.csproj`: its `TestModule`, and a `BoatModule` row for each module whose game
  files it compiles; a module `tools/work/modules.txt` does not let it use carries `Why`. It compiles the game's
  files directly (it references no other project), so a test, or a game file, that uses a module the project does not
  name fails to build: the coupling made visible.
- `core/GameModules.props`: the module of every file the test projects build on (the game's files `core/World`
  compiles, `core/UnityMath`, and the core's own files the tests reach, each in the lowest module allowed to use all it
  uses). Made by `node tools/check/test-projects.mjs --write`. A file `core/World` compiles and this file does not
  name makes every module's project compile every module, with a warning, until it is made again: a branch that adds
  game files still builds.
- **The rest**: `core/Tests/Tests.csproj` builds every test file it always did (its own folder and the Editor test
  files it names, which `tools/check/tests.mjs` reads) less those a `BoatTest` row names, on the whole of
  `core/World`. A test file added on another branch runs there, once, until a row gives it a project.
- `node tools/check/test-projects.mjs --check` (in `picked.mjs --check` and the tools' tests): the module file fresh, a
  test file in one project, every module a project's files use compiled by it, a module the map does not allow with
  its `Why`, none compiled for nothing. `--table` prints the table below.

A new test file: give it a `BoatTest` row in `core/Tests.props` (an Editor test file is also named in
`core/Tests/Tests.csproj`, as before); run `--check`, which says what `BoatModule` rows its project needs. A new game
file in `core/World`: `--write`, then `--check`.

## The ring, by test project (2026-11-27)

What each project compiles beyond its own module and the modules the map lets it use, and the first use that forces
each (`node tools/check/test-projects.mjs --table`). Seven modules (landplan, far, sky, sea, look, land, boats) use
each other in a ring, so a project for any of them, or for one that uses any of them, compiles all seven.

| Project | Files | Compiles | Beyond the map, and why |
|---|---|---|---|
| World | 3 | world | none |
| Goals | 1 | goals world | none |
| Sound | 2 | sound world | none |
| Net | 1 | net world | none |
| Save | 1 | save + the ring | landplan, far, sky, boats: `SaveGameTests` itself (IslandPlan, WorldShapes, PaceSettings, BoatDesign); sea, look, land through the ring |
| Landplan | 15 | landplan islandmaker player + the ring | islandmaker: `MadeIslandsBackgroundTests` (MadeIslands); far, sky, sea, look, land: `ForestIslandTests`, `BeachPlantTests`, `MadeIslandsOutlineSeenTests`; player: `InlandPlantTests` (Footing); boats: land's `LooseGrips` uses `Grips` |
| Islandmaker | 12 | islandmaker + the ring | far: `MadeIslandStepsCostTests` (ForestFar); sky: landplan's `IslandPlan` uses `WeatherCells`; sea: look's `SwayPlan` uses `SeaWaves`; look: landplan's `InlandPlants` uses `GroundLayers`; land: landplan's `BeachPlants` uses `FootprintBook`; boats: land's `LooseGrips` uses `Grips` |
| Far | 8 | far save life + the ring | save: `WorldShapeTests` (SaveJson); sky: `FarHazeTests` (Atmosphere); look: `IslandFarTests` (PalmGroves); life: `ForestFarTests` (Colony); sea: sky's `LandAndSeaBreeze` uses `SeaWaves`; land: landplan's `BeachPlants` uses `FootprintBook`; boats: land's `LooseGrips` uses `Grips` |
| Sky | 21 | sky save player editor + the ring | save: `WeatherKindTests` (SaveGame); sea: `CalmTests` (SeaWaves); boats, player: `CrossingSeaTests` (CoreBody, QuickRun); editor: `CalmTests` (WeatherTables); look, land: landplan's `InlandPlants`, `BeachPlants` |
| Sea | 9 | sea player editor + the ring | boats: `WhirlpoolTests` (ICrew); player: `BreakingCrestsTests` (QuickRun); editor: `StormSwellTests` (WeatherTables); look: far's `IslandFar` uses `PalmGroves`; land: landplan's `BeachPlants` uses `FootprintBook` |
| Look | 10 | look + the ring | land: landplan's `BeachPlants` uses `FootprintBook`; boats: land's `LooseGrips` uses `Grips` |
| Land | 9 | land + the ring | boats: land's `LooseGrips` uses `Grips` |
| Life | 3 | life + the ring | boats: land's `LooseGrips` uses `Grips` |
| Boats | 31 | boats player + the ring | player: `HullWindTests` (QuickRun) |
| Ship | 1 | ship + the ring | none |
| Player | 10 | player + the ring | none |
| Measure | 1 | measure editor + the ring | none (measure may use every module) |
| Editor | 2 | editor measure + the ring | none (editor may use every module) |

Two test files run in a project not their own, because they use another test file's helpers: `StormSeaRaftTests`
(boats) in Sky, beside `GreatStormTests`; `StrewnTests` (land) in Landplan, beside `BeachPlantTests`. `QuickRun`
(`core/World`) lands in player, the lowest module allowed to use what it uses; six projects compile player for it.

Two reaches pull most of the ring into the projects that would otherwise stay small: landplan's `BeachPlants` uses
land's `FootprintBook`, and land's `LooseGrips` uses boats' `Grips`. Breaking those two (and far's `IslandFar` using
look's `PalmGroves`) is what would let a sea, sky or far change stop rebuilding and rerunning the boats.

## Side by side

Measured on a 4-core Linux machine, 2026-11-27 (`dotnet test core`, the plain set, 680 tests, every run the same 680
by name, none twice):

| Run | Wall |
|---|---|
| Before: one project, one fixture at a time | 6 min 54 s |
| A project a module, one at a time (`-m:1`), one fixture at a time | 7 min 29 s |
| A project a module, side by side (the default), one fixture at a time | 2 min 25 s; three runs in a row 145, 149 and 146 s |
| The same with the workstation collector (`DOTNET_gcServer=0`) | 2 min 25 s |
| Side by side, two fixtures at a time a project | 2 min 25 s, three tests failed (below); a second run hung |
| Side by side, four fixtures at a time a project | hung in `Tests.Sky` (over 8 minutes on one core) |

So `core/TestParallel.cs` marks fixtures parallelizable but sets `LevelOfParallelism(1)`: the projects themselves, a
process each, are what run side by side. More threads in a project gained nothing and broke runs, for one reason above
all: the game keeps one seed's home, wreck and forest island (`IslandPlan.Home` and its siblings, under one lock), so a
fixture on seed 2 beside one on seed 1 makes the island again on every ask, and the run stops moving. The fixtures
found that cannot share carry `[NonParallelizable, Property("Alone", "<why>")]`: `WeatherTests` (sets the pace),
`WeatherKindTests` (adds a kind of weather), `StormSightTests` and `WorldWrapTests` (other seeds' home islands),
the six `MadeIslands*` fixtures and `MadeLookTests` (swap the islands' source), `BirdTests` (lets the hour run) and
`StormSwellTests.ItCostsLittle` (times itself). Before raising the thread count, the islands' one-seed cache is the
thing to change.

Each project builds alone (`dotnet build core/Tests.<Module>`, from no `bin` or `obj` anywhere): the rest 9.1 s (it builds
`core/World`, `core/Weather` and `core/SeaLook`), Boats 5.6, Editor 4.2, Far 3.3, Islandmaker 3.1, the others 1.9 to 2.9.

## Merging with `integrate/core-waiting-2026-11-29`

`git merge --no-commit` of that branch into this one is clean, and the merged tree builds: its 32 new game files are not
in `core/GameModules.props`, so every module project compiles every module, with the warning. Its 1,167 tests are the
same set by name as the same merge without the split, none twice; its 54 new test classes (the patches, the talk, the
games, the charts, the fishing, the people) run in the rest. After the merge, `--write` then `--check` names 24
`BoatModule` rows to add, for the branch's new modules (patches, talk, chart) and goals and islandmaker in Save, Sea,
Editor and Measure.
