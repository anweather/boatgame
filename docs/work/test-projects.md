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
  With every file in a row it builds no test, and `dotnet test` says "No test is available in ... Boat.Rest.Tests.dll":
  the one project the merge gate lets run none (`tools/work/merge.mjs`, `judgeCore`), so since T104 it is empty but for a
  file still waiting for its row.
- `node tools/check/test-projects.mjs --check` (in `picked.mjs --check` and the tools' tests): the module file fresh, a
  test file in one project, every module a project's files use compiled by it, a module the map does not allow with
  its `Why`, none compiled for nothing. `--table` prints the table below.

- **A type found by reflection is a use** (found merging the integration line (now `develop`)): a file that looks up the
  implementations of an interface (`typeof(I).IsAssignableFrom`) uses every game file that implements it
  (`tools/lib/picked.mjs`, `foundByReflection`), and so does a file that registers itself on load (`registersItself`).
  Since R35 the home lane's city is handed in, not registered: `INearestCity` is the world's face (`World/LaneFaces.cs`),
  `MadeIslands/HomeLaneFilled.cs` hands the island maker's `NearestCity` to `HomeLane` as the game loads, and a project
  without the island maker builds with no lane. The sky's tests weigh the game's own weather, so `HomeLaneTests.cs`
  hands it in for the whole project (`HomeLaneHanded`, a set-up fixture): without it `StormTests` counts 303 storms where
  the game makes 255. A project whose tests weigh storms does the same; the others no longer compile the island maker.
- **A stand-in** (R40): a `BoatStandIn` row (with `Why`) names a module the project's own test stands in for, a module
  that fills a face as the game loads (`planfaces`: `Play/PlanFacesFilled.cs` fills the far view's `IslandsSeen` and the
  sky's `SkyFaces.Plan` from the islands' plan). The check neither asks for it nor follows its files, so
  `Tests.Integration.Free` compiles world, air, far, sky and sea alone, fills their faces with a world of its own, and
  fails to build if any of the five names the islands' plan.
- **An integration project** (T141): `core/Tests.Integration.<Area>/Tests.Integration.<Area>.csproj`, its `TestModule`
  `integration.<area>`, holds the tests that prove modules together on purpose (the patches on the real boats, the
  islands with the sky and the sea, the core's boats sailed, the whole game saved). It may compile any module without a
  `Why` on its `BoatModule` rows; each of its test files' rows in `core/Tests.props` says `Why`, the modules it proves
  together (`--check` fails one that does not). A module's own project keeps its module's own tests.
- **A piece's project** (D41, `chemistry`): `core/Tests.Chemistry` compiles `world` as every project does and references the
  piece's own projects (`core/Chemistry`, `core/ChemLand`, which build `packages/com.anweather.chemistry-core`); the
  files those compile count as the test project's helpers (`readProject`), so a change to the piece runs it.

A new test file: give it a `BoatTest` row in `core/Tests.props` (an Editor test file is also named in
`core/Tests/Tests.csproj`, as before); run `--check`, which says what `BoatModule` rows its project needs. A new game
file in `core/World`: `--write`, then `--check`.

## Each project's modules, and why (T141, 2026-12-03)

What each project compiles beyond its own module and the modules the map lets it use, and the first use that forces
each (`node tools/check/test-projects.mjs --table`). "Before" is develop at T138's baseline (`docs/work/baseline-2026-12.md`);
"after" is T141's. A **test reach** is a test file naming another module's type; a **game chain** is a game file the
project compiles that reaches it (production code: left as it is); an **integration** test is about modules together on
purpose, and now runs in an integration project.

| Project | Modules before | After | Beyond the map now, and why |
|---|---|---|---|
| World | 1 | 1 | none |
| Air, Net, Sound | 2 | 2 | none |
| **Patches** | 14 | **2** | none |
| **Save** | 12 | **2** | none |
| **Landplan** | 14 | **4** | islandmaker, citykindfaces: landplan's own `HomeLane.cs` finds the nearest great city by `INearestCity` (islandmaker's `NearestCity`), and islandmaker names the city kind's words (game chain); `MadeIslandsBackgroundTests` names `MadeIslands` too |
| Chemistry | 4 | 4 | the piece's own projects, the strike and the meteor (above) |
| Chart | 6 | 6 | islandmaker: `ChartTests` (MadeIslands); citykindfaces: game chain |
| Citykind | 7 | 7 | landplan: islandmaker's `Growth` uses `ForestTrees` (game chain) |
| Goals | 8 | 8 | landplan, islandmaker, sky: `PlayedCrewTests`; far, air, citykindfaces: game chain |
| Look | 8 | 8 | islandmaker, citykindfaces: `HomeLane` (game chain) |
| **Sky** | 16 | **10** | islandmaker, citykindfaces: `HomeLane` (game chain; without it `StormTests` counts 303 storms where 255); sea: `CalmTests` and the storms' tests read the sea their weather raises (test reach); editor: the Editor's kept tables, `WeatherTables` (test support, in the editor module); save: `WeatherKindTests` saves the kinds (one test in the file) |
| Far | 10 | 10 | look, life: `ForestFarTests`; save, sky: `WorldShapeTests`; islandmaker, citykindfaces: `HomeLane` |
| Life | 10 | 10 | goals: `FishingTests` (Goods); islandmaker, citykindfaces: `HomeLane` |
| Land | 12 | 12 | islandmaker, citykindfaces: `HomeLane` |
| Games | 13 | 13 | land: `SandcastleContestTests`; the rest land's game chain (`LooseGrips`, `CanoeBuild`, `BuildingPatches`, `ThatchShape`) |
| Player | 14 | 14 | islandmaker, citykindfaces: `HomeLane` |
| Islandmaker | 15 | 15 | boatplan, far, goals, talk, city: its tests (`CityBuildingsTests`, `MadeIslandStepsCostTests`, `PeopleCityTests`); the rest landplan's game chain (`IslandPlan`, `InlandPlants`, `BeachPlants`) |
| Sea | 15 | 15 | boatplan, boats: `WhirlpoolTests` (a crew in the whirlpool); player: `BreakingCrestsTests` (QuickRun); editor: `StormSwellTests`; islandmaker: `SeaRingsTests`; look, land, patches: game chain |
| Ship | 15 | 15 | player: `ShipInAStormTests` (QuickRun); islandmaker, citykindfaces: `HomeLane` |
| Boats | 16 | 16 | player: `HullWindTests` (QuickRun); strike, meteor: `MeteorHolesTests`; islandmaker, citykindfaces: `HomeLane` |
| Measure, Editor | 16 | 16 | none (they may use every module) |
| **Integration.Patches** | | 12 | (any module) the patches on the real boats, a hut, the ship's mast and the weather: `PatchCutTests`, `PatchFireTests`, `PatchPackTests`, `PatchRulesTests`, `PatchWeatherTests`, `PatchPackCostTests` |
| **Integration.Islands** | | 29 | islands raised whole: the islands' plan with the land, the look, the kit, the sky, the sea and the far view (30 classes; "The islands' tests in a small machine", below) |
| **Integration.Homes** | | 24 | the ordinary islands' homes laid, walked, lived in and rained on: seven classes that share eleven laid islands (`HomesLandTests.Made`); and the made islands' outlines (`MadeIslandsOutlineSeenTests`) |
| **Integration.Villages** | | 28 | the home village, the near isle's and the new home: their people, talk, storms, animals and ship (37 classes) |
| **Integration.Digests** | | 24 | the kept prints of whole islands (`RaisedTheSameTests`, `GrownDressingTests`): all long but seed 1's near isle |
| **Integration.Story** | | 25 | the whole voyage on the game's own rules: `TheWholeVoyageTests` (`docs/design/studies/the-whole-voyage.md`) |
| **Integration.Sailing** | | 13 | the core's boats sailed on the sky's sea: `CrossingSeaTests`, `QuickRunTests`, `StormSeaRaftTests` |
| **Integration.Save** | | 11 | the whole game saved and loaded: `SaveGameTests` |
| **Integration.Voyage** | | 20 | the whole voyage played by the rules of every module the story stands on: `PlayedVoyageTests` (`docs/design/studies/the-voyage-played/README.md`) |
| **Integration.Free** | | 5 | the far view, the sky and the sea on their faces alone, without the islands' plan (R40): `FreeOfThePlanTests` |

**Where each extra of the three widest came from** (T138's table, read file by file):

| Project | Module | The file that pulled it in | Production or test | Cross-module test? | Now |
|---|---|---|---|---|---|
| Patches | boats, boatplan | `PatchCutTests`, `PatchFireTests`, `PatchPackTests`, `PatchRulesTests`, `PatchWeatherTests`, `PatchPackCostTests` (`BoatPatches`, `ShipPlan`): every one but `PatchesTests` and `PatchCostTests` | test | yes: the patches on the real boats | Integration.Patches |
| Patches | land | `PatchCutTests`, `PatchPackTests` (`HutPlan`) | test | yes | Integration.Patches |
| Patches | save | `PatchPackTests` (`SaveJson`) | test | yes | Integration.Patches |
| Patches | sky, sea | `PatchFireTests`, `PatchWeatherTests` (`SeaWeather`, `SeaWaves`) | test | yes | Integration.Patches |
| Patches | landplan, far, look, air, islandmaker, citykindfaces | boats' and land's own files (`LashPlan`, `CanoeBuild`, `ThatchShape`, `WeatherHereNow`, `HomeLane`) | production, from the above | no | gone with them |
| Landplan | far, air | `MadeIslandsOutlineSeenTests` (`ForestFar`, `Reach`) | test | yes | Integration.Islands |
| Landplan | sky, sea, look | `ForestIslandTests` (`PaceSettings`, `WeatherCells`, `SeaWaves`, `GroundLayers`); `MadeLookTests` (`GrassPlan`) | test | yes (three of `ForestIslandTests`' twelve; all of `MadeLookTests`) | Integration.Islands |
| Landplan | player, and with `QuickRun` boatplan, boats, patches | `InlandPlantTests` (`Footing`: one test of thirteen, how dense the plants stand reaching the walk) | test | yes | Integration.Islands |
| Landplan | land | `StrewnTests` (`Strewn`), a land test run here only for `BeachPlantTests.Seeded` | test, and a test-only helper | yes: land's strewn things among landplan's beach plants | Integration.Islands; the helper is `SeededIslands.cs` |
| Landplan | islandmaker, citykindfaces | landplan's own `HomeLane.cs` (`INearestCity`) | production | no | stays: a follow-up |
| Sky | boatplan, boats, player, patches, look, land | `CrossingSeaTests`, `QuickRunTests` (`QuickRun`, `CoreBody`); `StormSeaRaftTests` (`ICrew`), here only for `GreatStormTests.BiggestSeas`; `WeatherHereTests` (two constants of `QuickRun`) | test, and a test-only helper | yes but `WeatherHereTests` | Integration.Sailing; the helper is `GreatStormSeas.cs`; `WeatherHereTests` keeps its own seed and clock |
| Sky | save | `WeatherKindTests` (`SaveGame`: one test of eight) | test | yes | stays: a follow-up |
| Sky | sea, editor | `CalmTests`, `FogTests`, `GreatStormTests`, `WeatherTests`, `HomeLaneTests`, `StormPassTests` (`SeaWaves`, `WeatherTables`) | test, and test support (`WeatherTables` is the Editor's test kit, in the editor module) | the sky's own seas | stays |
| Sky | islandmaker, citykindfaces | landplan's `HomeLane.cs` | production | no | stays: a follow-up |

**Test-only helpers** (T141): a helper two projects' tests share is a file of its own, which each project names as a
`Compile` (`readProject`'s helpers), never another project's test file: `core/Tests/SeededIslands.cs` (in Unity's `LandPlan/Tests/` until #1548)
(a seed's islands, `BeachPlantTests.Seeded` before; Landplan and Integration.Islands) and
`unity/Assets/Boat/Scripts/Sky/Tests/GreatStormSeas.cs` (the great storms' hearts and seas, half of the `partial`
`GreatStormTests`; Sky and Integration.Sailing). The sky's sits in its module's Unity test folder, in the same test
assembly as before; the islands' left Unity with the tests that use it (#1548).

Still to do (follow-ups): landplan's `HomeLane.cs` reaches the island maker (`INearestCity`) and with it the city kind's
words: it is the named reason for islandmaker in 9 projects' rows (Landplan's own among them), and 21 of the 28 projects compile islandmaker; it needs a production change (the nearest city handed in,
or the lane's face moved below landplan). `ForestIslandTests`, `InlandPlantTests` and `WeatherKindTests` each hold a few
cross-module tests among their module's own; split, the rest would go back to Landplan and the save out of Sky (a Unity
compile is needed: they are Editor test files too).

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

## On the PC (16 threads, 2026-11-27, merged at 72b550c9)

- The plain set: 680 tests by name before and after the split, the same names, none twice, all passing; one project
  282 s (4 min 42 s, at 27d1bbd2), a project a module 97 and 95 s (two runs after one build).
- The long set: 112 tests by name before (batch 5's run) and after, the same names, none twice. Split, one fixture at
  a time in each project, it took 92 min (5,506 s): `Tests.Boats` alone 1 h 31 min, every other project done by 22
  min (`Tests.Sky`), so the boats' project was the whole of it (its classes 91.7 min end to end: `ShipSailsTests` 20.3,
  `ShipPlanTests` 13.1, `SeaAnchorTests` 10.9, `HullWindTests` 7.8, `WhichSeaTests` 7.7, `ShipOarsTests` 7.6).
- **The boats' fixtures four at a time (T107):** `Tests.Boats` sets `BoatFixturesAtOnce` (`core/TestParallel.cs`:
  `LevelOfParallelism(4)` there, 1 in every other project). Its fixtures share nothing (no pace, no weather kind, no
  other seed's island; `QuickRun` keeps no state between runs, and its long tests already sail their runs side by side
  in threads). Its long set alone: 47 min 31 s (from 91 min), its 25 tests' every printed line the same to the
  character as one at a time. The whole long set after: 55 min 39 s (3,339 s; `Tests.Boats` 55.6 min, `Tests.Sky` 53.7), with a
  game build, the body guard and the stale-library starts running beside it the whole time, so it is the most it took, not
  what it takes; the same 112 tests by name. The after-batch run's deadline for it is 90 minutes (`tools/make/nightly.mjs`;
  60 before, against 116 minutes in batch 5). Past four the heavy tests (`ShipPlanTests`, `ShipSailsTests`, `SeaAnchorTests`), each
  many threads of its own, only share the same cores.
- **`WheelOrdersTests`' own tests side by side (T143):** it was 122 s of the plain set's 175 s, its three plain sailing
  tests one after another with legs of 60 to 120 s. It carries `[Parallelizable(ParallelScope.Children)]`, so its tests
  share the project's four threads, and its plain legs settle 30 s and measure 30 s: the ship's, the raft's and the
  canoe's speeds there are the long legs' within 0.4 knot (the raft on a reach 7.48 against 7.60, the canoe 4.37 against
  4.33, the ship rowed 5.48 against 6.14), far over their checks. The canoe paddled head to wind keeps 60 and 60: her
  speed there swings with the leg (0.00 at 20 and 20, 1.45 at 30 and 30, 0.73 at 60 and 60). On a 4-core machine the class
  went from 192 s to 31 s and the plain set from 3 min 53 s to 2 min 42 s (both without the build).
- The Editor's NUnit (Unity's own 3.5) has no `NonParallelizable` and its `Property` is ambiguous beside UnityEngine's:
  the Editor's tests hold a stand-in (`unity/Assets/Boat/Editor/TestKit/NonParallelizableAttribute.cs`, in the tests' kit `Boat.TestKit` every module's test assembly references, R26) and the six
  marked Editor test files name `NUnit.Framework.Property` in full.
- A test that timed itself across processes: `MadeIslandsBackgroundTests.AnOutlineAtOnceThenTheMadeIsland` (long,
  `Tests.Landplan`) held the asking thread's milliseconds (under 100 ms and 2 a stand-in: 370 for its 135), and with the
  other projects running beside it on a loaded machine read 638 ms and failed, twice. Since T125 it counts instead (the
  user: the order and the work done, not a clock): the island maker's worker held until the test has seen the outlines,
  no island made on the asking thread, every island asked for a stand-in and none made or coarsened before them; then the
  coarse island before the whole one. Its `NonParallelizable` keeps it alone only in its own project. Since T109 its wait
  is counted too: the city whole within three jobs begun on the worker, not within 120 s; 540 s only ends a hung worker.
  On 2026-12-23, 10 of 10 on a 4-core cloud machine with five copies at once beside four busy loops (load 12 to 18):
  29 to 39 s each against 14 s alone, 2 jobs begun every time.

## The islands' tests in a small machine (#348, 2026-12-24)

`Tests.Integration.Islands` had grown to 77 classes and 1,082 plain tests in one process, and ran out of memory on a 16 GB machine.
It is five projects now, parted by the islands their classes share (the files stay in `core/Tests.Integration.Islands/`; a row in
`core/Tests.props` says which project runs each). To run them:

| What | Command |
|---|---|
| the plain set of all five | `dotnet test tools/check/islands.slnf` |
| the long set of all five, the great prints among it: once a round | `dotnet test tools/check/islands.slnf --settings core/Tests/long.runsettings` |
| one project | `dotnet test core/Tests.Integration.Homes` (or `Islands`, `Villages`, `Story`, `Digests`) |
| one class | `dotnet test core/Tests.Integration.Islands -- "NUnit.Where=cat != Long && class == DrawsTests"` |

The numbers are in `docs/work/test-costs.md`. What made it fit, dearest first:

- **The garbage collector.** `core/Tests.props` gives every project the server's collector, which lets each process fill the machine before
  it clears up. These five import `core/HeapHeld.props`: the ordinary collector, and a most the heap may take (`HeapMost`: 1.25 GB, Digests
  2, Islands 2.25), about twice what their classes hold alive. The other test projects still have the server's; nothing measured since T104 says they need it.
- **A leak in the game's own code.** A background maker of islands (`MadeIslands.Use(true)`) that was stopped in the middle of a job, or
  replaced by another, slept for good on one of `LowWork`'s few threads. After three such makers nothing queued there ran, and the queue held
  every island raised since: from 1 GB to 8. It leaves now (`MadeIslandsLetGoTests.AMakerThatIsStoppedOrReplacedLeavesItsThread`).
- **The voyage's weather.** The storms, the showers and the breeze ask how wide and how high the islands near them are; the voyage answered by making each
  island whole, cities and all. `core/Islands/Voyage/IslandsUnmade.cs` fits an island's recipe and stops there.
- **Islands made once** in `EverythingNewTests` (home) and `IslandPlantsTests` (its plants worked out once too), and let go after the class (`LetGo`).

When a test here says `OutOfMemoryException`, look for what holds its islands before raising `HeapMost`: `dotnet-dump collect`, then
`dumpheap -live -short -type RaisedIsland` and `gcroot` on one of them named the leak above in a minute. A forced collection
(`GC.GetTotalMemory(true)`) hid it. **A run whose process the machine killed can still print "Passed!"**, with fewer tests than there are:
hold the total against `docs/work/test-costs.md`.

## Merging with the integration line (now `develop`)

`git merge --no-commit` of that branch into this one is clean, and the merged tree builds: its 32 new game files are not
in `core/GameModules.props`, so every module project compiles every module, with the warning. Its 1,167 tests are the
same set by name as the same merge without the split, none twice; its 54 new test classes (the patches, the talk, the
games, the charts, the fishing, the people) run in the rest. After the merge, `--write` then `--check` names 24
`BoatModule` rows to add, for the branch's new modules (patches, talk, chart) and goals and islandmaker in Save, Sea,
Editor and Measure.

Done on the Mac (2026-11-27): the 24 rows, then the reflection rule above (7 more projects compile the island maker for
the home lane; without it `StormTests` failed in `Tests.Sky`), then a project for each of -29's 55 test files that the
real projects' test asks for (`tools/lib/testprojects.test.mjs`: every test file runs in a project): three new projects
(`Tests.Games`, with the `VillageRounds` helper; `Tests.Patches`; `Tests.Chart`), and the talk's four test files beside
the city's in `Tests.Islandmaker` (`PeopleCityTests` and `TalkCityTests` use `CityPlanTests` and `CityThemesTests`,
`PeopleTests` and `TalkTests` each other), so no `Tests.Talk`; `ShipFireTests` beside `BoatFireTests` in `Tests.Boats`.
21 projects, 1,000 tests, all passed; the rest builds none.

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
| landplan (`LandPlan/IslandPlan.cs`) | 132, about 425 s | 14, 646, 147 s |
| far (`Air/FarHaze.cs`) | 132, about 425 s | 14, 646, 147 s (232 the first time, with a full rebuild) |
| sky (`Sky/Storms.cs`) | 132, about 425 s | 14, 646, 160 s |
| sea (`Sea/SeaWaves.cs`) | 132, 646 tests, 425 s measured | 14, 646, 163 s |
| look (`LandPlan/PalmPlan.cs`) | 132, about 425 s | 14, 646, 151 s |
| land (`Land/DockDeck.cs`) | 132, about 425 s | 14, 646, 144 s |
| boats (`Boats/Sail.cs`) | 132, about 425 s | 14, 646, 163 s |
| islandmaker (`IslandMaker/Gorge.cs`) | 18, 36 tests, 66 s measured | 2, 93, 115 s |
| player (`Play/Footing.cs`) | 26, 135 tests, 57 s measured | 5, 430, 203 s |
| editor (`Editor/WeatherTables.cs`) | 9, 41 tests, 51 s measured | 4, 176, 99 s |
| save (`Save/SaveGame.cs`) | 3, about 4 s | 3, 151, 89 s |
| measure (`Measure/ViewList.cs`) | 1, about 4 s | 2, 22, 38 s |
| life (`Life/Colony.cs`) | 4, 22 tests, 7 s measured | 2, 67, 9 s |
| goals (`Goals/Deed.cs`) | 1, 11 tests, 4 s measured | 1, 11, 2 s |
| ship (`Boats/ShipClimb.cs`) | 1, about 4 s | 1, 5, 2 s |
| sound (`Sound/Muffle.cs`) | 2, about 4 s | 1, 11, 2 s |
| net (`Net/NetVersion.cs`) | 1, about 4 s | 1, 1, 2 s |
| menu (`Menu/PauseMenu.cs`, not in the core) | none | none |
| tests (`World/Tests/SettingsTests.cs`, not in the core) | none | none |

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
only in the batch's own regression test), so a fault a stop let through is found there and bisected. GitHub's checks (T140,
`.github/workflows/checks.yml`; `docs/work/how-we-work.md`, "GitHub's checks") run the picked set on every push to
`develop` and every pull request into it, and the whole plain set on `develop` once a day; never the long set.
