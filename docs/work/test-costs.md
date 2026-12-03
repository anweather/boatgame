# What a landing's checks cost (T97, 2026-11-26)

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
