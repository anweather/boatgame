# What a landing's checks cost (T97, 2026-11-26)

Measured on a cloud machine (4 cores, Linux, .NET 8.0.428, the Debug build `dotnet test core` makes), the tip of
`u1-sailing-test` at `05f0d4e7`. A Unity machine's times are its own (`docs/work/how-we-work.md`); the Mac's whole set
was about 4 minutes in T39's day, and has grown since. Every core test runs one after another, on one core.

## Before: every landing ran the whole core set

| Check | Takes |
|---|---|
| `node tools/work/lint.mjs` | 1.2 s |
| `node --test "tools/**/*.test.mjs"` (228 tests; 4 fail on Linux, there being no game build for it: they fail the same on the tip) | 1.9 s |
| `work/layers.mjs`, `work/modules.mjs`, `work/doc-paths.mjs`, `work/tool-paths.mjs`, each | under 1 s |
| `dotnet build core`: from clean / nothing changed / one game file changed | 9.0 s / 1.6 s / 4.5 s |
| `dotnet test core`, the whole plain set: 710 tests in 127 classes (10 more classes are long ones only) | **13 min 24 s** |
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
`u1-sailing-test`'s first-parent line since 2026-11-19, each picked by `tools/check/picked.mjs` and costed by the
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

Ten of the last thirty commits on `u1-sailing-test` (`node tools/check/picked-replay.mjs <folder> <commits>`): each
commit's changes to the code the core compiles taken back out, its tests and project files kept, the whole set run on
that, and the classes that failed held against those the picked set names for the commit.

REPLAY

## How to keep it

- `node tools/check/picked.mjs --check` (and the tools' tests) fails a test class in no module; `--write` proposes the
  row of a new one from the code.
- A task's own proof is its picked set; a batch before it merges, the nightly and a release run the whole set
  (`docs/work/how-we-work.md`, "Without Unity").
- Measured again: `dotnet test core --logger "trx;LogFileName=<file>"` gives each test's seconds.
