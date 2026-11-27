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

**The long set** (`--settings core/Tests/long.runsettings`), once on the same machine, 2026-11-27: Editor 5 tests 3 min
43 s, Landplan 4 in 3 min 46 s, Life 2 in 1 min 28 s, Islandmaker 29 in 27 min 55 s, Sea 10 in 30 min 49 s, Sky 37 in 37
min 37 s, all passed but one; Boats was still running on one core when the run was stopped at two hours, so its long
tests were not seen to end here. The one failure, `MadeIslandsBackgroundTests.AnOutlineAtOnceThenTheMadeIsland`
(558 ms on the asker's thread against 370), times itself: it passed twice alone. A timed test can miss its limit with
other projects' processes on the same cores, which no `[NonParallelizable]` prevents.

Each project builds alone (`dotnet build core/Tests.<Module>`, from no `bin` or `obj` anywhere): the rest 9.1 s (it builds
`core/World`, `core/Weather` and `core/SeaLook`), Boats 5.6, Editor 4.2, Far 3.3, Islandmaker 3.1, the others 1.9 to 2.9.

## Merging with `integrate/core-waiting-2026-11-29`

`git merge --no-commit` of that branch into this one is clean, and the merged tree builds: its 32 new game files are not
in `core/GameModules.props`, so every module project compiles every module, with the warning. Its 1,167 tests are the
same set by name as the same merge without the split, none twice; its 54 new test classes (the patches, the talk, the
games, the charts, the fishing, the people) run in the rest. After the merge, `--write` then `--check` names 24
`BoatModule` rows to add, for the branch's new modules (patches, talk, chart) and goals and islandmaker in Save, Sea,
Editor and Measure.

## What a change runs (T105)

`node tools/check/picked.mjs` reads the projects themselves (`docs/work/how-we-work.md`, "Without Unity"); the class
rows of `tools/work/test-modules.txt` are gone, its path rows stay. Its check: every file a project compiles selects
that project. Put `Goals/Deed.cs` in the sound module by hand in `core/GameModules.props` and `picked.mjs --check` says:

```
core/GameModules.props is stale (a file core/World compiles, or its module, changed): node tools/check/test-projects.mjs --write
unity/Assets/Boat/Scripts/Goals/Deed.cs is compiled by Tests.Sound, but a change to it runs Tests.Goals: it is in the wrong project (or the wrong module in core/GameModules.props)
2 problems
```

A change of one file in each module, before (T97's picked classes in the one project, `dotnet test core --filter`) and
after (`picked.mjs --as <file> --run`'s lines), on the same 4-core machine on 2026-11-27. After includes the incremental
build of the projects run. Before is measured where it says so; the ring's rows pick the same 132 of 139 classes as
sea's, so they are taken as sea's 425 s, and world's 136 of 139 as the whole run's 414 s; a row of a few classes whose
tests sum under a second is taken as goals' 4 s.

| A change in | Before: classes, wall | After: projects, tests, wall |
|---|---|---|
| docs (`docs/work/HANDOFF.md`) | none | none (the tools' tests run when docs or tools change, as before) |
| tools (`tools/check/tour.mjs`) | none | none, and the tools' tests |
| world (`Sea/Seeded.cs`) | 136, about 414 s | 18, 680, 194 s (235 the first time) |
| landplan (`Sea/IslandPlan.cs`) | 132, about 425 s | 14, 646, 147 s |
| far (`Sea/FarHaze.cs`) | 132, about 425 s | 14, 646, 147 s (232 the first time, with a full rebuild) |
| sky (`Sea/Storms.cs`) | 132, about 425 s | 14, 646, 160 s |
| sea (`Sea/SeaWaves.cs`) | 132, 646 tests, 425 s measured | 14, 646, 163 s |
| look (`Look/PalmPlan.cs`) | 132, about 425 s | 14, 646, 151 s |
| land (`Land/DockDeck.cs`) | 132, about 425 s | 14, 646, 144 s |
| boats (`Boats/Sail.cs`) | 132, about 425 s | 14, 646, 163 s |
| islandmaker (`IslandMaker/Gorge.cs`) | 18, 36 tests, 66 s measured | 2, 93, 115 s |
| player (`Play/Footing.cs`) | 26, 135 tests, 57 s measured | 5, 430, 203 s |
| editor (`Editor/WeatherTables.cs`) | 9, 41 tests, 51 s measured | 4, 176, 99 s |
| save (`Save/SaveGame.cs`) | 3, about 4 s | 3, 151, 89 s |
| measure (`Play/ViewList.cs`) | 1, about 4 s | 2, 22, 38 s |
| life (`Life/Colony.cs`) | 4, 22 tests, 7 s measured | 2, 67, 9 s |
| goals (`Goals/Deed.cs`) | 1, 11 tests, 4 s measured | 1, 11, 2 s |
| ship (`Boats/ShipClimb.cs`) | 1, about 4 s | 1, 5, 2 s |
| sound (`Sound/Muffle.cs`) | 2, about 4 s | 1, 11, 2 s |
| net (`Net/NetVersion.cs`) | 1, about 4 s | 1, 1, 2 s |
| menu (`Play/PauseMenu.cs`, not in the core) | none | none |
| tests (`Editor/Tests/SettingsTests.cs`, not in the core) | none | none |

So the ring's changes, most of the work, run in about a third of the time, from the projects running side by side,
not from running less: they still run 14 of 18 projects. The modules just outside the ring got slower: a project runs
all its classes, where T97 picked classes, so islandmaker (Landplan's 64 tests), player (Boats, Landplan, Sea and Sky
compile player for `QuickRun` and `Footing`), editor, save and measure each run more. The stops below are what would
give that back.

## The stops one could set (the curator's; none set)

`node tools/check/picked.mjs --stops <run>/*.trx` lists, for each module, the projects that compile it only through a
reach (their `Why` rows): a stop there runs their smoke instead of all their tests. The seconds are their tests'
summed seconds in the plain run; the wall saved is inferred from those, not measured.

| Stop | Cuts (s of tests) | Wall, about | What it risks |
|---|---|---|---|
| `stop islandmaker Tests.Landplan` | 120 | 115 s to 40 | the made islands' plan (`MadeIslands*`, `MadeLookTests`) broken by an island maker change, found only after the push |
| `stop save Tests.Far Tests.Sky` | 102 | 89 s to 15 | the world's shape and a weather kind as saved (`WorldShapeTests`, `WeatherKindTests`) broken by a save change |
| `stop editor Tests.Sea Tests.Sky` | 142 | 99 s to 40 | the kept weather tables (`WeatherTables`) that `CalmTests` and `StormSwellTests` ask, broken by a change to them |
| `stop player Tests.Boats Tests.Landplan Tests.Sea Tests.Sky` | 374 | 203 s to 20 | `QuickRun` (the core's sailing run, in player by the lowest-module rule) and `Footing` changes seen by the boats', the sea's and the crossing's tests only after the push: the most cut and the most risk |
| a stop in the ring (sea, look, land, boats ...) | 250 to 320 | 160 s to about 110 | the ring is where the faults cross modules: not proposed |

Wherever a stop is set, the after-batch run's `core` step still runs the whole plain set and the long set after the push
(`tools/make/nightly.mjs --after-batch`, T105 added the plain set: before, it ran only the long set, and the plain set ran
only in the batch's own regression test), so a fault a stop let through is found there and bisected. No GitHub workflow
runs the core's tests (`.github/workflows` has none).
