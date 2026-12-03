# The baseline of develop before the hardening (T138, 2026-12-03)

What the hardening rounds (`docs/work/RULINGS.md`, "Architecture hardening, from the outside review") are measured
against. Every number below is from a run on 2026-12-03 on the PC (Ryzen 7 7700X, 8 cores and 16 threads, 32 GB, RTX 4080
SUPER, Windows 11, .NET SDK 10.0.403 running the net8.0 test projects, Unity 6000.3.27f1), develop at `0f4548a8`, no code
changed. One heavy job at a time; the Editor closed for the core's runs. Times are wall times unless a line says otherwise.

## The checks

| Check | Result | Takes |
|---|---|---|
| `node tools/work/lint.mjs` | no errors; 1,655 old comment warnings in 86 files (C02), 0 clock, 0 initializer | 5.0 s |
| `node tools/work/modules.mjs` | 866 files, 13,876 references between modules, 15 reaches the map does not allow (15 uses), all in `modules-known.txt`, 0 new; one knot of 6 modules (boatplan, far, land, look, sea, sky), no cycle once the 15 are cut | 3.7 s |
| `node tools/work/modules.mjs --known` | the 15 reaches, every one a shader global (`_SeaLevel`, `_SeaBed`, `_FireAt`, the grass and sway globals) | 0.9 s |
| `node tools/work/modules.mjs --assemblies` | 62 assemblies; 2 upward crossings, `Boat.CityLook` into `Boat.Land` (1 file, 2 uses) and `Boat.CityScene` into `Boat.Goals` (1 file, 2 uses); no loop in the references | 1.6 s |
| `node tools/check/test-projects.mjs --check` | the test projects hold | 1.6 s |
| `node tools/check/test-projects.mjs --table` | 24 projects; below | 1.4 s |
| `node tools/check/picked.mjs --check` | 24 projects, every file each compiles selects it, 0 stops | 1.7 s |
| `node --test "tools/**/*.test.mjs"` | 333 pass, 0 fail | 54 s |
| `node tools/work/layers.mjs` (no base: since `9ddcaeff73`) | exits 1: 26 files of the sea and sky cut (`ISea.cs`, `SeaInScene.cs`, `ISky.cs`, `SkyInScene.cs`, the `Editor/` parts and their `.meta`s, 3 `CLAUDE.md.meta`s) are in no row of `tools/work/layers.txt` | 0.5 s |

CI: at `0f4548a8` none; `.github/` held only `ISSUE_TEMPLATE/idea.yml`. While this was measured T140 landed
`.github/workflows/checks.yml` (ubuntu-latest, every push to develop and every pull request into it): the lint against
the base, `test-projects.mjs --check`, the tools' tests and the core's picked tests; the whole core set on a schedule or
by hand. Its times are not in this baseline.

## The tests

| Set | Tests | Pass | Fail | Skipped | Takes |
|---|---|---|---|---|---|
| The core's plain set, `dotnet test core` (24 projects side by side, build included) | 1,377 | 1,377 | 0 | 0 | **2 min 55 s** |
| The core's long set, `dotnet test core --settings core/Tests/long.runsettings` | 325 | 319 | 0 | 6 | **35 min 41 s** |
| The Editor's default, `node tools/check/tests.mjs` (37 of 97 classes, no long ones) | 143 | 143 | 0 | | 59 s |
| The Editor's all, `node tools/check/tests.mjs --all` (97 classes) | 548 | 544 | **4** | | **18.0 min** |
| `tools/make/build.mjs` (Windows, from the open Editor) | | | | | 34 s (16 s the build) |

The plain set's projects, by their own time (each its own process, so the set's wall time is about its slowest):
Boats 209 tests 2 min 12 s, Islandmaker 261 / 1 min 23 s, Landplan 69 / 55 s, Sky 115 / 40 s, Sea 70 / 13 s, Editor 16 /
12 s, Games 93 / 11 s, the other 17 under 10 s each. **One class is the set's critical path: `WheelOrdersTests` (Boats),
7 tests, 122 s of the Boats project's 132 s.** Next: `IslandGrowthTests` 20 s, `MadeLookTests` 19 s, `EditorNumbersTests`
13 s, `MadeIslandsCityTests` 11 s. The 1,377 tests' own times sum to 448 s.

The long set's projects: Boats 41 tests 35 min 36 s, Ship 7 / 32 min 42 s, Islandmaker 207 (6 skipped) / 26 min 53 s,
Sky 38 / 23 min 15 s, Sea 11 / 15 min 52 s, Patches 5 / 6 min 5 s, Landplan 5 / 4 min 50 s, Editor 5 / 3 min 23 s, Goals
3 / 2 min 56 s, Measure 1 / 39 s, Life 2 / 26 s. Its dearest classes (tests' own seconds): `ShipInAStormTests` (Ship) 1,957,
`ShipSailsTests` 1,269, `ShipOarsTests` 1,266, `ShipPlanTests` 1,156, `SeaAnchorTests` 1,124 (all Boats),
`BreakingCrestsTests` (Sea) 657, `WheelOrdersTests` 490.

## Known failures and flakes

| Task | What | Today |
|---|---|---|
| T135 | four Editor tests outside the default set | the same four fail in `--all`: `InlandPlantTests.HowDenseTheyStandSlowsTheWalk` (expected 0.0f), `ReachTests.TheIslandsWantedRoundAnEyeNearestFirst` (High at (29671, -7172) left out), `SwellBendTests.TheOpenSeaIsUnchangedBeyond` (an island felt not among those handed to the sea), `WorldWrapTests.TheIslandsAcrossTheSeam` (seed 1 row -10). `TheOpenSeaIsUnchangedBeyond` passes in the core's plain set; only the Editor's run fails it |
| T136 | golden views moving below the horizon | 3 takes of its four views from the build (`golden.mjs take --only storm-edge,home-from-sea,forest-trees,whitecaps`, 37 s each): takes 1 and 2 all PASS; take 3 `whitecaps` MOVED below (mean/most 4.8/24.0 against 3.8/18.6 and 3.4/15.3 in the others); `storm-edge` below 2.9 to 3.5 mean across takes |
| B364 | two players and the ship's laying | `net.mjs <folder> 40 local ship`, once, 48 s: exits 1 on the pennant (at most 20.9 degrees apart in a breeze, mean 0.8). The ship laid 0.00 m apart on both at 37 moments: the 455 m was not seen in this run. Boats at most 2.67 m, headings 6.4 degrees apart |

## The widest test projects

`test-projects.mjs --table`: how many game modules each project compiles, and how many of them the module map does not
explain from its own module (each with its reason in the table).

| Project | Modules compiled | Beyond the map's |
|---|---|---|
| Tests.Patches | 14 | 12 |
| Tests.Landplan | 14 | 12 |
| Tests.Sky | 16 | 11 |
| Tests.Islandmaker | 15 | 11 |
| Tests.Games | 13 | 11 |
| Tests.Save | 12 | 10 |
| Tests.Sea | 15 | 9 |
| Tests.Far | 10 | 6 |
| Tests.Goals | 8 | 6 |
| Tests.Boats | 16 | 5 |
| the other 14 | 1 to 16 | 0 to 4 |

(Tests.Measure and Tests.Editor compile 16 too, all of it allowed by their place in the map.)

The three widest, each extra module's cause. "Test reach": a test file names a type in that module. "Game chain": no test
names it; a game file the project compiles reaches it, so it comes along. "Integration": the test is about two modules
together on purpose.

**Tests.Patches** (8 test files; 12 beyond the map's):

| Module | Cause | Through |
|---|---|---|
| boatplan | test reach (integration: boats cut into patches) | `PatchCutTests.cs` uses `ShipPlan.cs` |
| boats | test reach (integration) | `PatchCutTests.cs` uses `BoatPatches.cs` |
| land | test reach (integration: a hut and the dock cut into patches) | `PatchCutTests.cs` uses `HutPlan.cs` |
| save | test reach | `PatchPackTests.cs` uses `SaveJson.cs` |
| sky | test reach (the deck's wet from the weather) | `PatchFireTests.cs` uses `SeaWeather.cs` |
| sea | test reach | `PatchFireTests.cs` uses `SeaWaves.cs` |
| landplan | game chain | land's `CanoeBuild.cs` uses `IslandPlan.cs` |
| far | game chain | boats' `LashPlan.cs` uses `Reach.cs` |
| look | game chain | land's `ThatchShape.cs` uses `ForestShapes.cs` |
| air | game chain | sky's `WeatherHereNow.cs` uses `Air.cs` |
| islandmaker | game chain | landplan's `HomeLane.cs` uses `NearestCity.cs` (it registers itself, `INearestCity`) |
| citykindfaces | game chain | islandmaker names the city kind's words, `BuildingRole`, the kit's face |

Six from three test files, `PatchCutTests.cs` (an integration test of the patches on the real boats and buildings) and
`PatchFireTests.cs`, `PatchPackTests.cs` (test reaches); six follow from them through game code.

**Tests.Landplan** (16 test files; 12 beyond):

| Module | Cause | Through |
|---|---|---|
| islandmaker | test reach | `MadeIslandsBackgroundTests.cs` uses `MadeIslands.cs` |
| far | test reach | `MadeIslandsOutlineSeenTests.cs` uses `ForestFar.cs` |
| sky | test reach | `ForestIslandTests.cs` uses `PaceSettings.cs` |
| sea | test reach | `ForestIslandTests.cs` uses `SeaWaves.cs` |
| look | test reach | `ForestIslandTests.cs` uses `GroundLayers.cs` |
| land | test reach | `BeachPlantTests.cs` uses `FootprintBook.cs` |
| player | test reach | `InlandPlantTests.cs` uses `Footing.cs` |
| boatplan | game chain | player's `QuickRun.cs` uses `CoreBody.cs` |
| boats | game chain | land's `LooseGrips.cs` uses `Grips.cs` |
| patches | game chain | land's `BuildingPatches.cs` uses `Patches.cs` |
| air | game chain | sky's `WeatherHereNow.cs` uses `Air.cs` |
| citykindfaces | game chain | as above |

Seven test reaches from five files; `ForestIslandTests.cs` alone brings three (sky, sea, look). `InlandPlantTests.cs`'
reach into player (`Footing`) brings player's `QuickRun.cs`, and with it boatplan. A shared helper: `StrewnTests.cs` uses
`BeachPlantTests`.

**Tests.Sky** (28 test files; 11 beyond):

| Module | Cause | Through |
|---|---|---|
| boatplan | test reach (integration: the core's raft on the crossing's sea, T28) | `CrossingSeaTests.cs` uses `CoreBody.cs` |
| boats | test reach (integration) | `CrossingSeaTests.cs` uses `CoreBody.cs` |
| player | test reach (integration) | `CrossingSeaTests.cs` uses `QuickRun.cs` |
| save | test reach | `WeatherKindTests.cs` uses `SaveGame.cs` |
| sea | test reach | `CalmTests.cs` uses `SeaWaves.cs` |
| editor | test reach | `CalmTests.cs` uses `WeatherTables.cs` |
| look | game chain | landplan's `InlandPlants.cs` uses `GroundLayers.cs` |
| land | game chain | landplan's `BeachPlants.cs` uses `FootprintBook.cs` |
| patches | game chain | player's `QuickRunSeas.cs` uses `Patches.cs` |
| islandmaker | game chain, needed by a test's number | landplan's `HomeLane.cs` is handed the nearest city by `NearestCity` (`INearestCity`): without it `StormTests` counts 303 storms where 255 |
| citykindfaces | game chain | as above |

Six test reaches from three files; `CrossingSeaTests.cs` is the true integration test and brings three modules and, by
`QuickRun`, a fourth (patches). A shared helper: `StormSeaRaftTests.cs` uses `GreatStormTests`.

Across all three, two game chains recur: landplan's `HomeLane.cs` pulls in islandmaker and citykindfaces (in 10 of the 24
projects' tables), and sky's `WeatherHereNow.cs` pulls in air.

## The hot paths' costs

No measurer times these four alone; these are what the existing ones give.

**In the build, a frame** (`node tools/measure/bench.mjs`, one round, 31 views of 30 to 60 s, 2560x1440; the
`.costs.txt` the bench writes beside its table, from `Cost.Of` round each of our Update, LateUpdate and FixedUpdate; ms a
frame on the main thread, the mean over the view):

| Hot path | Its scopes | Most views | Dearest view |
|---|---|---|---|
| the hull's water | `Hull.FixedUpdate` | 0.27 to 0.36 | 0.39 (seam-sea) |
| waiting on the sea's heights for the hull | `Hull.SeaWait` | 0.05 to 0.07 | 0.15 (seam-sea), 0.14 (seam-off) |
| the sea | `Sea.Update`, `Sea.Publish` | 0.08 to 0.11 | 0.11 (hurricane) |
| the weather and sky | `Sky.Update`, `Sky.Region` (`Sky.Cells` 0.01 where it shows) | 0.19 to 0.22 | **1.31 (village-weather), 1.23 (under-way)**, 0.34 (the-storm) |
| the islands, on the main thread | `Islands.Update` | 0.00 to 0.04 | 0.04 (dock-night) |
| all of ours | | 1.6 to 2.2 | 3.18 (village-weather, under-way) |

The frame rate: 31 views, lowest 253 fps (village-weather), median 296 (glass), highest 375 (looking-down); main thread
median 2.32 ms, at most 3.19. Every one of the 27 views with a kept line passed, 7% to 96% over it (the lines were
set 2026-11-26); 4 have no line yet (seam-sea, seam-off, village-weather, under-way). The dearest of ours in most views is
`Birds.Update`, 0.78 ms in fair-sea.

**Off the frame, in the core's tests** (their own timed lines, Debug build, 4 fixtures at once):

| Hot path | Measurer | Number |
|---|---|---|
| sea sampling, the bent swell | `SwellBendTests` (plain set) | 100,000 places' lee and both bent swells in 7.6 ms: 76 ns a place |
| the weather, finding storms | `StormSwellTests` (plain set) | 0.29 ms each 2 s from 3,852 kept storms; 2.70 ms when it gathers them again (every 300 s or 5 km) |
| island making, step by step | `MadeIslandStepsCostTests` (long set) | city (841x841 grid): shape 43 ms, sites and earthworks 954 ms, ground's 729 tiles 681 ms; gorge: 26, 564, 242 (225 tiles); pines: 34, 422, 134 (121 tiles); islet: 11, 73, 41 (49 tiles); a stand-in's outline 0.4 to 0.8 ms, its far shape 12 to 23 ms |
| island making, the ground | `ForestIslandTests` (plain set) | home island 257x257 points in 162 ms, forest island 301x301 in 31 ms (the fastest of 3) |
| island making, plants | `BeachPlantTests`, `InlandPlantTests`, `ForestTreeTests`, `PalmGroveTests` | slowest island's beach plants 135 ms, inland 27 ms; seed 1's trees placed in 97 ms (2.65 times the reference loop); home palms 135 ms (33 ms the old way) |
| patches, a step | `PatchCostTests` (plain set) | 158,204 links: 0.113 ms a step (worst 0.136) none burning, 0.172 ms (worst 1.669) with 500 burning |

**The core's own runs** (wall time, the .NET start included):

| Measurer | Takes |
|---|---|
| `node tools/check/sailing.mjs` (the raft's first trip, a calm's coasting, the swell's roll and pitch: hull's water on the core's sea) | 22 s; 9 of 14 within 15% of Unity's |
| `node tools/measure/weather/weather.mjs storms --core` (7 places, 180 days of the pace) | 16 s |
| `node tools/measure/weather/weather.mjs --core` (the weather ahead at the village, 3 hours) | 4 s |
| `core/SeaLook stats` (Release; a 512 m square at 1 m, 64 waves, 4 buoys 30 min each) | 2.3 s |

## What surprised

- The core's plain set waits on one class: `WheelOrdersTests` is 122 s of a 175 s run. Split or slimmed, the plain set
  would be about a minute and a half.
- The long set's Boats and Ship projects take 33 to 36 minutes each; the island maker's 27.
- `sailing.mjs`' before-the-wind lines are now 102% to 133% over Unity's (0.89 to 0.97 m/s in Unity, 1.92 to 2.07 in the
  core), where `docs/work/how-we-work.md` names 15% to 27%: the core's raft went faster down the wind since that was written.
- The bench's views run 7% to 96% over their kept lines; `looking-down` is the only one near its line.
- The sky and weather (`Sky.Update` 0.74, `Sky.Region` 0.56 ms) cost about 1.3 ms a frame in the two views that move through the weather (village-weather, under-way), six
  times their cost elsewhere (0.2); `Sky.Update` once took 4.73 ms in one frame there.
- `SwellBendTests.TheOpenSeaIsUnchangedBeyond` passes in the core and fails in the Editor.
- `layers.mjs` with no base exits 1 on 26 files of the sea and sky cut that no layer row holds.
