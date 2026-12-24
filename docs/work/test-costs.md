# What the core's tests cost

## The islands' tests (#348, 2026-12-24)

Measured on a cloud machine (4 cores, 16 GB, Linux, .NET 8.0.428, Debug), `stack/1224-after` at `203eb0004` and
`chore/island-tests-that-fit` cut from it. Memory is the test processes' own, summed, at its highest. How they are parted, and how
to run them: `docs/work/test-projects.md`, "The islands' tests in a small machine".

| `dotnet test tools/check/islands.slnf` | Tests | Takes | Memory |
|---|---|---|---|
| the plain set | 1,083, and 2 skipped (#1691) | **9 min 38 s** (without the build) | **4.9 GB** |
| the long set (`--settings core/Tests/long.runsettings`), once a round | 111 | **22 min 30 s** | **5.5 GB** |

| Project | Plain: tests, takes, memory | Long: tests, takes, memory |
|---|---|---|
| Islands | 221, 9 min 24 s, 2.4 GB | 15, 18 min 52 s, 2.3 GB |
| Homes | 445, 9 min 18 s, 1.4 GB | 2, 2 min 9 s, 0.9 GB |
| Villages | 406, 9 min 23 s, 1.4 GB | 5, 18 min 6 s, 0.4 GB |
| Story | 10, 3 min 6 s, 0.7 GB | 3, 18 min 24 s side by side (5 min 35 s alone), 1.4 GB |
| Digests | 1, 6 s, 0.3 GB | 86, 22 min 26 s, 2.2 GB |

**Before:** one project of 77 classes. A class at a time, four side by side, its plain tests sum to 43 minutes, and with the ordinary
collector no class took over 2.1 GB plain. In one process with the ordinary collector it climbed to 8 GB and was killed; with the server's, which it
had, it was not tried whole. Of the long set the whole voyage alone took 28 minutes and 7.5 GB.

**The dearest left**, seconds beside the others: `FullSheMakesHerPlansSpeeds` 782 (the full ship sailed on every course), a great city's
print 25 to 105 each, twenty of them, `VillageWeatherTests` 260. The long set is held by the four cores, not by any one test.

**What was red, and what is now.** On `203eb0004` every class was run to its end, plain and long. One was red:
`MadeLookTests.NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook`, 467 rocks "in no stone of their biome". `4dbdca350` (#1700, round 3)
made it so on purpose, and its parent passes: dark boulders, slabs and scree are drawn weathered, grey with old crust, where they were
black. The test was old; it holds each stone to its weathered colour now. The others named in the brief had been mended before this branch was cut:

| Test | Mended by |
|---|---|
| `RaisedTheSameTests`, home's twenty, the near isle's and the cities' | `7efe921dc` and `17847b180`, which took them again and say why; all 60 pass, the cities' other nineteen run to the end here for the first time |
| `VillageSeatsTests.AnOrdinaryIslandsHomeHasASeat` | `39e22439f`: a seat may be 45 m off since D63 made the islands larger |
| `ShipMadeTests.EveryDressOfHerIsWithinItsTriangles` (Boats) | `30695c100`: the nest in fewer pieces |

Run to the end and green, that nobody had: `SheSailsAsWellFullAsEmpty`, `FullSheMakesHerPlansSpeeds`, and `MakingAnIslandTakesNoMoreThanATenthLonger`
(alone on the machine: a median of 14.4 plain sums, the limit 17.6).

**Seen on the way, not mended:** the weather asks an island for its width and height (`Showers`, `LandAndSeaBreeze`, `AfternoonStorms`), and in play an
island not yet made answers from the recipe it was laid with, a made one from the recipe as fitted, which can be another size. In the played
voyages that difference moved the weather by minutes in worlds 2 and 3. Two players, one near an island and one far, may so have
different weather there. Read from the code and the voyages, not seen in play.

## What a landing's checks cost (T97, 2026-11-26)

**History.** This is the 2026-11-26 report, kept as it was. The current numbers are `docs/work/baseline-2026-12.md`
(T138, 2026-12-03).

Measured on a cloud machine (4 cores, Linux, .NET 8.0.428, the Debug build `dotnet test core` makes), the tip of
the old U1 line (now in `develop`) at `05f0d4e7`. A Unity machine's times are its own (`docs/work/how-we-work.md`); the Mac's whole set
was about 4 minutes in T39's day, and has grown since. Every core test runs one after another, on one core.

## Before: every landing ran the whole core set

| Check | Takes |
|---|---|
| `node tools/work/lint.mjs` | 1.2 s |
| `node --test "tools/**/*.test.mjs"` (219 tests on the tip; 4 fail on Linux, there being no game build for it, on the tip as after) | 1.9 s |
| `work/layers.mjs`, `work/modules.mjs`, `work/doc-paths.mjs`, `work/tool-paths.mjs`, each | under 1 s |
| `dotnet build core`: from clean / nothing changed / one game file changed | 9.0 s / 1.6 s / 4.5 s |
| `dotnet test core`, the whole plain set: 710 tests in 127 classes (10 more classes are long ones only) | **13 min 24 s** |
| `dotnet test core --settings core/Tests/long.runsettings`, the long set (the batch's, the nightly's; not a landing's) | over 2 h here, stopped unfinished (28 min on the Mac); three of its tests had failed by then, on the tip, with no game code changed |
| a landing, whatever it changed | **about 13.5 min** |

The core's time by class: six classes are 63% of it, five of them the island maker's.

| Test class | Module | Tests | Seconds |
|---|---|---|---|
| GorgeTests | islandmaker | 5 | 182 |
| ViewsTests | islandmaker | 6 | 148 |
| WhirlpoolTests | sea | 6 | 68 |
| SiteTests | islandmaker | 5 | 38 |
| WaysTests | islandmaker | 8 | 37 |
| ShipAccessTests | islandmaker | 4 | 29 |
| EditorNumbersTests | sky | 14 | 22 |
| SeaLookTests | sea | 24 | 18 |
| MadeIslandsTests | landplan | 4 | 18 |
| RaftTests | boats | 10 | 16 |
| the other 117 | | 628 | 227 |

**What the landings were** (`tools/telemetry/feature-costs.mjs --since 2026-11-05`: 476 features with cost trailers from
2026-11-20 to 2026-11-26, 7,355 agent minutes, 15.5 minutes a feature; the trailers' "tests:" counts name the Unity checks,
not `dotnet test`, so the core's share is counted from what each landing changed). The 877 commits on
the old U1 line's first-parent line since 2026-11-19, each picked by `tools/check/picked.mjs` and costed by the
classes' seconds above:

| A landing that changed | Landings | Core minutes each: whole | picked by module | picked by file |
|---|---|---|---|---|
| docs only | 399 | 13.4 | 0 | 0 |
| tools (and docs) only | 131 | 13.4 | 0 | 0 |
| game files the core does not compile | 129 | 13.4 | 0 | 0 |
| core code, some classes | 206 | 13.4 | 8.7 | 2.2 |
| core code that moves every test (`core/UnityMath`, a project file beyond its links, the solution) | 12 | 13.4 | 13.4 | 13.4 |
| **all of them** | 877 | 11,733 min | **1,949 min** | 624 min |

## After: the picked set

`node tools/work/lint.mjs` and `node tools/check/picked.mjs <base> --run`, timed whole on the same machine, a change of one
line in one file each:

| A change to | Classes picked | Tests run | Takes | Before |
|---|---|---|---|---|
| a doc (`docs/work/HANDOFF.md`) | 0 (the build and the tools' tests) | 0 | 8 s | 13.5 min |
| a tool (`tools/work/layers.mjs`) | 0 (the build and the tools' tests) | 0 | 5 s | 13.5 min |
| one small core module, the goals (`Goals/Deed.cs`) | 1 (GoalsTests) | 11 | 6 s | 13.5 min |
| one small core module, the sounds (`Sound/Muffle.cs`) | 2 | 11 | 5 s | 13.5 min |
| the island maker (`IslandMaker/Biome.cs`) | 18 | 64 | **7 min 58 s** | 13.5 min |
| the islands' plan (`landplan`) | 130 by module; by file 22 (a median file) | | 13.4 min by module; 1.0 min by file (counted) | 13.5 min |

Every module, a file of it changed, by module (what the rule picks) and by file (`--by-file`, the median file of the
module), counted from the classes' seconds:

| Module | Classes by module | Minutes by module | Minutes by file (median file) |
|---|---|---|---|
| world | 134 | 13.4 | 13.3 |
| landplan, far, sky, sea, look, land, boats | 130 | 13.4 | 1.0, 7.0, 7.0, 2.7, 0.0, 0.0, 2.4 |
| islandmaker | 18 | 8.0 | 8.0 |
| player | 25 | 0.6 | 0.0 |
| editor | 9 | 0.6 | 0.6 |
| goals, save, life, ship, sound, net, measure | 1 to 4 | under 0.1 | under 0.1 |
| menu, tests | none in the core | 0 | 0 |

Why seven modules pick nearly everything: in the core's own code they lean on each other in a ring, every one of them
through a reach the module map does not allow (`tools/work/modules-known.txt`): sky uses sea (`SeaWaves`, `SeaWeather`
in six of its files), landplan uses sky (`IslandPlan` names `WeatherCells`), land (`BeachPlants`, `InlandPlants` name
`FootprintBook`'s types), look and far; far uses sky and look; land uses boats (`LooseGrips`). A change to any one of
them reaches all seven, so by module it is the whole set. When those reaches are gone the picked set falls by itself.

## The replay

Ten of the last thirty commits on the old U1 line (`node tools/check/picked-replay.mjs <folder> <commits>`): each
commit's changes to the code the core compiles taken back out, its tests and project files kept, the whole set run on
that, and the classes that failed held against those the picked set names for the commit.

| Commit | What it did | Code taken back | The whole set on that | Failed | Picked by module / by file | Missed |
|---|---|---|---|---|---|---|
| `d0f6e178` | B67, B272: home found by ear in fog | none (its code is new files) | built, 707 ran | 0 | 2 / 1 | 0 |
| `f9c15c24` | T92: a third of the garbage | none the core compiles | built, 707 ran | 0 | 0 / 0 | 0 |
| `1607675c` | B71: the weather map baked 4 rows a frame | none the core compiles | built, 707 ran | 0 | 0 / 0 | 0 |
| `cb0ae50a` | T93: the hulls' sea jobs at the step's start | none the core compiles | built, 707 ran | 0 | 0 / 0 | 0 |
| `7f58b9e5` | B340: two lashed boats are one craft | `LashPlan.cs` | does not build (`LashPlan.Strength`): the build, which both sets run, catches it | | 130 / 27 | 0 |
| `70a86dcb` | T90: no long frame from the reef | none the core compiles | built, 704 ran | 0 | 0 / 0 | 0 |
| `bcea9ce5` | T88: the forest's timing test holds its work | `ForestTrees.cs` | does not build (`ForestTrees.Tally`) | | 129 / 11 | 0 |
| `97a9c67b` | T85: every hull's sea asked once a step | `HullWater.cs` | built, 704 ran | 0 | 129 / 37 | 0 |
| `dd2ab5b4` | L19: a sandcastle sits on the sand | `SandcastleBook.cs` | built, 704 ran | 0 | 129 / 2 | 0 |
| `871d805a` | L18: the forest's tree tops vary | `ForestTrees.cs` | does not build (`ForestTrees.HollowAcross`) | | 129 / 11 | 0 |

No test failure to miss: of the ten, none left a test failing once its code was out but for three whose tests do not
build without it (the build catches those in both sets). So the replay was run a second way, on purpose (`--as-is`):
eight one-line faults at the tip, a constant changed in a file of each of eight modules, the whole set on each.

| The fault | Failed in the whole set | Picked by module / by file | Missed |
|---|---|---|---|
| `SeaWaves.MaxStrength` 6 to 5 (sea) | EditorNumbersTests | 130 / 104 | 0 |
| `HullWater.WallSteepness` 24 to 20 (boats) | none | 130 / 38 | 0 |
| `Storms.EarlierAtMost` 1.5 to 1.2 (sky) | EditorNumbersTests, StormTests | 130 / 104 | 0 |
| `IslandPlan.WreckAway` 650 to 600 (landplan) | EditorNumbersTests, HomeWindTests | 130 / 104 | 0 |
| `HutPlan.Huts` 6 to 5 (land) | none | 130 / 1 | 0 |
| `PalmPlan.Shapes` 5 to 4 (look) | none | 130 / 25 | 0 |
| `FarHaze.AirSteps` 24 to 20 (far) | none | 130 / 104 | 0 |
| `WorldSites.LargeIsWorth` 30000 to 20000 (islandmaker) | none | 18 / 15 | 0 |

Every class that failed was in the picked set, by module and by file. Five of the eight faults no core test noticed.

## How to keep it

- `node tools/check/picked.mjs --check` (and the tools' tests) fails a test class in no module; `--write` proposes the
  row of a new one from the code.
- A task's own proof is its picked set; a batch before it merges, the nightly and a release run the whole set
  (`docs/work/how-we-work.md`, "Without Unity").
- Measured again: `dotnet test core --logger "trx;LogFileName=<file>"` gives each test's seconds.
