# Code health audit, 2026-11-22

Branch `u1-sailing-test` at f7c12f92 (1,052 commits, 2026-11-13 to 11-22). Read, run and measure only; nothing in the
repo was changed. Scripts and raw outputs behind every number are in `C:\Users\Andrew\Audit\2026-11-22\work\code-health\`
(`shape.txt`, `tests.txt`, `dead.txt`, `dupes.txt`, `tools.txt`, `dotnet-test.txt`, `node-test.txt`, `lint.txt`).
Anything I could not show is marked "guess". Unity, the build, the bench and every Editor-driving tool were not run, so
the 103 Editor-only tests, the guards and the scripted run were read, not run.

## Grades

| # | Area | Grade | The one-line reason |
|---|---|---|---|
| 1 | Size and shape | **B-** | Small and well divided for its age, but only a third of the game code is in the tested "plan" side; the biggest, most-changed files are the untested Unity side |
| 2 | Duplication and dead code | **B** | Very little copy-paste (1.7%) and almost nothing dead; but the wave sums exist four times with no automatic check holding them equal, and 1,939 old comment lines remain |
| 3 | Tests | **C+** | The plain-code tests are real and many (506, 4.5 min). The layer above them is weak: 62 of 90 tools are run by nothing, the golden views compare against nothing, several guards fail by chance or cannot fail |
| 4 | Determinism | **B-** | No dice anywhere; but the main "has play got worse" check only repeats on one build, and its kept numbers were rewritten in 102 commits |
| 5 | Two players | **C+** | A sound, simple design; but the two-player check passes whatever the two machines disagree by, and no unit test touches the net code |
| 6 | Performance | **C+** | Fast today and well instrumented; but the 7% rule let frame rate fall by about half over the week without one alarm |
| | **Overall** | **B-** | |

**Is it healthy for a nine-day project at this speed?** The code itself, yes: better than most projects ten times its
age. It is small (47,000 lines of game code), divided sensibly, has almost no dead or copied code, follows its own rules
(no dice, one clock, every frame method timed), and has 506 fast tests that do test things. What is not healthy is the
checking layer built on top in the last two days. Much of it reports "pass" or "agree" or "held" without being able to
say anything else, so the project believes it is better guarded than it is. The risk is not bad code; it is false
comfort.

## What hurts first if nothing changes

1. **Checks that cannot fail hide the first real break.** Three of the nightly's five headline lines are empty today:
   "two players agree" (the compare returns pass whenever both copies wrote a report, `tools/lib/reports.mjs:105-128`),
   "golden views" (no approved picture exists in any commit, so all 24 "wait" and count as passed,
   `tools/golden.mjs:38`), and "frame rate held" (compared with last night only; aboard in fair weather went from 443 to
   236 fps over the week with every step "within 7%"). The first serious two-player or looks regression will go through
   green.
2. **Guards that fail by chance teach everyone to ignore red.** `body` failed 5 runs of 10 at one commit, `tied` 2 of
   10; the nightly has shown the same 7 failures two nights running. A list that is always red stops being read, and
   the builders' rule "a guard that failed on the tip too is not this batch's fault" lets a real break ride in.
3. **The four big Unity-side files are where the next hard bug lands.** `LooseThings.cs` (1,693 lines, 287 `if`s),
   `Boat.cs` (1,658), `Sailor.cs` (871) and `NetSession.cs` (594, with a 215-line `Update`) are among the most-changed
   files in the project (58, 53 and 47 commits for the last three), hold rules and numbers, and no test reaches into
   them. Each new carried thing or boat part adds branches there. This is where the "plan in plain code" rule is
   losing.
4. **Kept numbers that are rewritten each task cannot show a slow slide.** The scripted run's kept file changed in 102
   commits (43 different final hashes), the Editor's kept answers in 25. Each rewrite is judged by eye against the one
   before. Anything that drifts a little per task (speed of a crossing, tilt, frame rate) is invisible. Frame rate
   already did this.
5. **The two machines' seas.** Players far apart ride a sea worked out from one machine's wind; the decision to fix it
   (ADR 0019) is taken but not built. It will be seen the first time two players sail apart in different weather.

Cheapest fixes, in order of value (for the owner; not done): make `reports.compare` fail past a stated distance; approve
the 24 golden pictures or stop reporting them; keep one frame-rate table from a fixed old build and compare against
that, not last night; run each flaky guard three times and take the median; move `LooseThings`' "where does this thing
go" rules into a plain class with tests.

---

# 1. Size and shape: B-

## Line counts (measured, `shape.txt`)

| Area | Files | Lines |
|---|---|---|
| Game scripts `unity/Assets/Boat/Scripts` | 238 | 47,388 |
| - Sea (waves, weather, sky, islands) | 69 | 16,148 |
| - Land | 42 | 8,183 |
| - Play (player, hands, menu, measurers) | 33 | 6,713 |
| - Net | 27 | 5,179 |
| - Boats | 28 | 4,306 |
| - Look | 18 | 2,792 |
| - Life | 6 | 1,692 |
| - Sound | 7 | 1,390 |
| - Save | 8 | 747 |
| Shaders (`.shader`, `.hlsl`, `.compute`) | 43 | 6,393 |
| Editor code, without tests | 8 | 1,805 |
| Editor tests | 75 | 11,075 |
| Core's own code (`core/World`, `SeaLook`, `Sailing`, `UnityMath`) | 20 | 2,296 |
| Core's own tests | 35 | 4,465 |
| Tools (`.mjs`, not their tests) | 126 | 15,161 |
| Tools' tests | 22 | 1,387 |

Tests are 15,540 lines against 47,388 of game code (1 to 3). Tools are a third the size of the game.

Commits a day: 1, 31, 59, 69, 169, 164, 126, 138, 217, 78 (so far today).

## How much follows the "plain plan, thin Unity part" rule

| | Files | Lines | Share |
|---|---|---|---|
| Compiled into the core and so testable without Unity (`core/World/World.csproj`) | 103 | 15,306 | **32%** |
| Unity components (MonoBehaviours and the like) | 90 | 25,991 | **55%** |
| Other Unity-side code (helpers that use the engine) | 45 | 6,091 | 13% |

By folder, the share of lines in the core: Save 99%, Look 57%, Sea 52%, Boats 43%, Life 42%, Land 17%, Play 8%,
Sound 6%, **Net 0%**. The rule is kept well where the game is numbers (sea, weather, hull, save) and poorly where it
is things and hands (Land, Play, Net).

5,637 of the 47,388 script lines (12%) are test players and measurers that ship inside the game: 21 `Net*Test.cs`
files (3,331 lines), `Probe`, `PolarProbe`, `TourRunner`, `BenchViews`, `FrameMeter`, `SoundMeter`, `VoiceMeter`.
`NetSession.cs` reads 62 `-net-test-...` switches. This is a deliberate choice (the game tests itself in a build) and
it works, but it means the play code and the test code change together in the same files.

## The 20 biggest files

| Lines | File | Kind |
|---|---|---|
| 1,693 | `Scripts/Land/LooseThings.cs` | component |
| 1,658 | `Scripts/Boats/Boat.cs` | component |
| 1,142 | `Scripts/Sky/Shaders/SkyCommon.hlsl` | shader |
| 1,092 | `Scripts/Sky/Sky.cs` | component |
| 951 | `tools/lib/reports.mjs` | tool |
| 925 | `Scripts/Land/Castaway.cs` | component |
| 899 | `Scripts/Sea/Shaders/Sea.shader` | shader |
| 871 | `Scripts/Play/Sailor.cs` | component |
| 842 | `Scripts/Sea/IslandPlan.cs` | plan (core) |
| 841 | `Scripts/Land/Islands.cs` | component |
| 816 | `Scripts/Play/Probe.cs` | measurer |
| 785 | `tools/pace.mjs` | tool |
| 774 | `Scripts/Play/PauseMenu.cs` | component |
| 749 | `Scripts/Land/Village.cs` | component |
| 697 | `Editor/WeatherTables.cs` | core |
| 677 | `Scripts/Sea/Sea.cs` | component |
| 660 | `Scripts/Sky/Storms.cs` | plan (core) |
| 640 | `tools/sealook/bench.js` | tool |
| 637 | `Scripts/Sea/HillPath.cs` | plan (core) |
| 622 | `Scripts/Sky/WeatherCells.cs` | plan (core) |

The biggest classes are the same list (a file is a class here): `LooseThings` 1,676, `Boat` 1,643, `Sky` 1,082,
`Castaway` 894, `Sailor` 843, `Islands` 822, `Probe` 803, `PauseMenu` 757, `Village` 735. Nothing is over 1,700 lines;
for 47,000 lines that is a good shape. Some lines are very wide (`LooseThings.cs` has one of 1,061 characters and 58
over 140), so line counts understate it a little.

## The 20 most-changed files (commits touching, `git log --name-only`)

Docs lead: `docs/BACKLOG.md` 520, `tasks.json` 493, `LOG.md` 297, `HANDOFF.md` 264, `tools/CLAUDE.md` 104,
`GLOSSARY.md` 100, `unity/CLAUDE.md` 96. Then:

| Commits | File |
|---|---|
| 102 | `tools/tour-quick.txt` (the scripted run's kept numbers) |
| 78 | `tools/tour.txt` (the same, whole run) |
| 77 | `Scenes/SailingTest.unity` (generated) |
| 70 | `Scripts/Sky/Sky.cs` |
| 64 | `core/World/World.csproj` |
| 59 | `Editor/SailingTestBuilder.cs` |
| 58 | `Scripts/Boats/Boat.cs` |
| 53 | `Scripts/Play/Sailor.cs` |
| 49 | `core/Tests/Tests.csproj` |
| 47 | `Scripts/Net/NetSession.cs` |
| 45 | `Scripts/Sea/Shaders/Sea.shader`, `Scripts/Play/HelmHud.cs` |
| 40 | `tools/tour-quick.mac.txt` |
| 39 | `Scripts/Land/Castaway.cs` |
| 34 | `tools/lib/reports.mjs` |
| 32 | `Scripts/Sky/Shaders/SkyCommon.hlsl` |
| 31 | `Scripts/Land/Islands.cs` |
| 30 | `Scripts/Sea/Sea.cs` |
| 28 | `Scripts/Play/PauseMenu.cs`, `tools/tour.mac.txt` |
| 27 | `Scripts/Land/Village.cs`, `tools/net.mjs` |
| 26 | `Scripts/Net/NetSailor.cs` |

Every code file in this list but `World.csproj` is Unity-side. The most-changed code is the least-tested code. The
kept-number files at the top are the subject of area 4.

## Methods of 150 lines or more (11 found)

| Lines | Where |
|---|---|
| 251 | `Editor/SailingTestBuilder.cs:17` `Build` |
| 215 | `Scripts/Net/NetSession.cs:279` `Update` |
| 204 | `Scripts/Play/TourRunner.cs:140` `Run` |
| 186 | `Scripts/Life/Birds.cs:136` `Fly` |
| 178 | `Scripts/Sea/Spray.cs:203` `Update` |
| 165 | `Scripts/Sea/IslandPlan.cs:401` `Shape` |
| 160 | `Scripts/Net/NetSailor.cs:316` `LateUpdate` |
| 153 | `Scripts/Boats/Boat.cs:1261` `BuildHandles` |
| 153 | `Scripts/Net/NetOwnRaftTest.cs:23` `Update` |
| 152 | `Scripts/Play/Sailor.cs:718` `PlaceEyesAndBody` |
| 150 | `Scripts/Land/Islands.cs:575` `Raise` |

`NetSession.Update` is the one to worry about: most of its 215 lines are the scripted test players' steps
(`NetSession.cs:296` `if (testAt == 0f) { testAt = GameClock.Time; Sailor.Mine.TestLeap(false); }`,
`:358` `else if (saveStep == 2 && GameClock.Time - testAt > 16f)`) inside the class that runs real sessions.

## The 15 biggest Unity-side files holding rules and numbers that belong in a plan

"Numbers" is a count of number literals in the file, "ifs" of `if (`; both rough.

| # | File | Lines | Numbers | ifs | An example of a rule that is in the component |
|---|---|---|---|---|---|
| 1 | `Land/LooseThings.cs` | 1,693 | 105 | 287 | Where a carried thing may be put: `:1182` "within reach + 2.2 m and 35 degrees of the eye, it hangs on the rack"; `:1214` a torch stands sunk in the ground |
| 2 | `Boats/Boat.cs` | 1,658 | 359 | 164 | Whether two boats may be lashed: `:558` "too far apart ... or more than 0.6 of a length off"; every grip's place on the hull `:1409` |
| 3 | `Sky/Sky.cs` | 1,092 | 158 | 83 | How dark the weather makes the air: `:511` the mix of overcast 0.6, rain 0.9, stratus 0.8; `:915` |
| 4 | `Land/Castaway.cs` | 925 | 133 | 86 | What counts as looking at a thing: `:124` "within reach + 2.5 m and inside the look angle" |
| 5 | `Play/Sailor.cs` | 871 | 177 | 73 | When running stops: `:448` `if (move.magnitude < 0.2f) runOn = false`; 37 tuning fields set in the component |
| 6 | `Land/Village.cs` | 749 | 403 | 32 | The whole village's layout as numbers in mesh-building code (`:488` a dock post's foot) |
| 7 | `Play/PauseMenu.cs` | 774 | 86 | 138 | The menu's page logic (138 branches) inside drawing code |
| 8 | `Land/Islands.cs` | 841 | 35 | 72 | When and how ground is raised and at what detail (`:575` `Raise`, 150 lines) |
| 9 | `Net/NetSession.cs` | 594 | 55 | 104 | Session rules mixed with test steps (above) |
| 10 | `Sea/IslandRocks.cs` | 541 | 208 | 56 | Where rocks may stand: `:149` "not under 1.6 m, not on an atoll"; `:297` cliff test of 4.5 m and 1.6 m. Also the one `System.Random` in the game (`:427`) |
| 11 | `Sound/DeedSound.cs` | 486 | 287 | 55 | Every sound's recipe as numbers; `:414` an oar's dip sounds at 0.12 of the stroke |
| 12 | `Look/RobotBody.cs` | 507 | 140 | 43 | The body's pose rules (`:379` stride) |
| 13 | `Net/NetSailor.cs` | 477 | 89 | 71 | What a player's state is packed into: `:281` `if (s.Anchoring < -0.3f) h |= 0x100000` |
| 14 | `Play/HelmHud.cs` | 461 | 199 | 71 | The aim ring's rules and sizes |
| 15 | `Sea/Spray.cs` | 404 | 231 | 31 | Where spray is thrown: `:244` "crest over half the sea's height, less when tearing" |

Also sizeable and all Unity-side: `Land/SandPatch.cs` 521, `Life/Birds.cs` 459 (its `Colony` plan is in the core, but
`Fly` is 186 lines in the component), `Sky/Lightning.cs` 429, `Play/SailorFeet.cs` 386, `Play/SailorHands.cs` 341.

`Boat.cs` deserves a fair word: its physics is properly split out. It builds a `BoatStep` (`Boat.cs:342`) and the
tested plain classes do the sums; what is left in it is grips, lashing, masts and looks, which grew with B256's three
masts.

## In the "plan" side but not really tested

- Core files no core test names at all (`tests.txt`, last table): `Boats/BoatStep.cs` (162 lines; it is exercised
  through `CoreBoat` in the raft tests, so covered in effect), `Far/SphereWorld.cs`, `Far/FlatWorld.cs`,
  `Boats/CrewStub.cs`. Thinly named (1 to 3 times): `Land/ThatchShape.cs`, `Land/TubShape.cs`, `Boats/Anchor.cs` (123
  lines), `Boats/LashPlan.cs`, `Save/Grisu.cs` (223 lines, the number printer; reached through the save tests).
- **Core classes whose tests only Unity can run:** `Land/SandcastleBook.cs` (265 lines) and `Land/FootprintBook.cs`
  are compiled into the core, but their tests (`SandcastleTests`, 10; `FootprintTests`, 8) are not in
  `core/Tests/Tests.csproj`, so `dotnet test core` does not prove them.
- `core/World/CoreBoat.cs` (175 lines) is the core's own wiring of a boat. The raft tests prove `CoreBoat` plus the
  shared sums, not `Boat.cs`'s wiring; the two are held together only by `QuickRunTests` (long, within 15% of a Unity
  run measured on 11-19) and the scripted run.
- All 103 core-compiled files have `using UnityEngine` at the top; that is the stand-in from `core/UnityMath`, and the
  core builds, so the rule "no engine in a plan" holds (measured: `dotnet build` succeeded).

---

# 2. Duplication and dead code: B

## Copy-paste (measured, `dupes.txt`: lines sitting in a 6-line block that appears more than once)

| Set | Code lines | Duplicated |
|---|---|---|
| Game code | 43,859 | 743 (1.7%) |
| Shaders | 5,379 | 198 (3.7%) |
| Tools | 13,898 | 727 (5.2%) |
| Tests | 14,254 | 346 (2.4%) |

All low. The pairs that share most: `Sky/Calm.cs` + `Sky/Fog.cs` (17 blocks: two weather kinds built the same way),
`NetHurryTest` + `NetSwitchesTest` and `NetHandsTest` + `NetRestTest` (test players), `ForestStand` + `PlantStand`,
`Spray` + `Underwater`, `DockBell` + `WorldSwitch`; `Palm.shader` + `Sail.shader` (25 blocks, both started from
Unity's standard lit shader); in tools `looking-down.mjs` + `rest.mjs`, `poured-castle.mjs` + `sand-hands.mjs`,
`carry.mjs` + `mast.mjs`.

## The same formula in more than one language

- **The wave sums exist four times:** `Sea/SeaWaves.cs` `Sample` (`:472`; the core and the tests use this),
  `Sea/SeaSampler.cs` (`:43-54`; the fast job the boats actually float on in play), `Scripts/Sea/Shaders/SeaWaves.hlsl` with
  `Sea.shader` (what is drawn), and `tools/sealook/spectrum.js` (the browser bench).
  - No unit test names `SeaSampler` (grep: only 7 game files and one tool). So the tested sea and the sea boats float
    on in play are different code, held equal only by the scripted run and by Play-mode tools (`tools/surf.cs`,
    `float.cs`, `sea.cs`) that nothing runs again (area 3).
  - The JavaScript copy has a test against the core (`spectrum.test.mjs`), but it was **skipped** in my run: 6 tests
    "SKIP core/SeaLook not built" (`node-test.txt`). It passes silently unless someone has built that project first.
  - The drawn sea against the floated sea (rule D3, "what you see is what you float on") has no automatic check at
    all. That is the twin most worth a guard.
- **The haze** was unified (B167): one small formula, `Air.Seen` in `Air/Air.cs:70` and `AirSeen` in
  `Scripts/Air/Shaders/Air.hlsl:20`, both fed one value. Included by 15 shaders. No test holds the two equal, but it is three
  lines; low risk. (The `far` guard reads the C# side only, area 3b.)
- Kept-on-purpose copies: `core/Tests.World/SeededTests.cs` (345 lines), `WeatherHereTests.cs` (436) and
  `CloudNoiseTests.cs` (175) keep the old code word for word and compare the new against it bit for bit. Good proof on
  the day of the change; after that it is 950 lines of old code kept for ever.

## Dead code (measured, `dead.txt`)

Very little, which is unusual for this speed:

- **No unused shader.** All 30 shaders and compute shaders are loaded by name or by a material; all 14 include files
  are included. Of 247 shader values set from C#, none is unread by a shader.
- **No class is unused.** The few named in no other file are nested helpers or Editor menu entries.
- **No `Obsolete`, no "legacy", no TODO or FIXME** anywhere in game, Editor, shader or core code.
- **Unused shader properties:** `Palm.shader` declares 40 properties of which 33 are never set from code, and
  `Sail.shader` 23 of 30 (`_Parallax`, `_OcclusionMap`, `_SpecGlossMap` ...): leftovers of the standard lit shader
  they were copied from. `Sea.shader`: `_Deep`, `_ThroughBright`, `_Foam`, `_FoamFold`, `_Streaks` are never set from
  code (they keep whatever the material holds). `Land.shader`: `_Reef`. Harmless clutter.
- **Command-line switches nothing passes** (no tool, no doc): `-bench-settle`, `-no-ambient`, `-no-probe`
  (`Play/FrameMeter.cs`), `-on-the-edge` (`Net/NetRestTest.cs`). Passed by no tool but documented for hand use:
  `-gust-spares-lowered`, `-no-grass`, `-no-rocks`, `-start-hour`, `-weather-start`, `-tour-lower-sail`,
  `-settings-window`.
- **Old-version branches:** the save is at version 17 (`Save/SaveGame.cs:8`) after nine days, with branches for old
  versions (`:97-123`). They are tested ("every save version loads", `SaveGameTests`), so not dead, but it is a lot of
  history to carry for a prototype with a handful of saves in the world.
- **On/off switches nothing sets:** a spot check of a dozen (`Sky.driveSea`, `Sky.dayByClock`, `Helm.autoTrim` ...)
  found each one used by the menu, a test player or a tool. I did not finish a full scan; no dead one found.
- **Tools nobody calls:** 62 of 90 (area 3).

## Old comments

`node tools/lint.mjs`: **no errors**; **1,939 comment lines in 89 files** still to be taken out (task C02). The most:
`Sea.shader` 154, `SkyCommon.hlsl` 120, `Boat.cs` 118, `Sky.cs` 90, `IslandPlan.cs` 86, `WeatherCells.cs` 77,
`Sailor.cs` 74. 0 clock warnings, 0 initializer warnings.

---

# 3. Tests: C+

## What I ran

| Run | Result | Time |
|---|---|---|
| `dotnet test core` (the plain set) | **505 passed, 1 failed**, 0 skipped, of 506 | 4 min 32 s |
| `node --test "tools/**/*.test.mjs"` | 129 passed, 0 failed, **6 skipped**, of 135 | 1.3 s |
| `node tools/lint.mjs` | no errors, 1,939 old-comment warnings | 0.4 s |

- **The one failure is a stopwatch test:** `ForestTreeTests.CheapOnTheWorkerThread`
  (`Editor/Tests/ForestTreeTests.cs:246`) wants the forest's trees placed in under 400 ms and took 430 ms while other
  audit work shared the PC. It is a test that fails when the machine is busy; the log shows it failing the same way
  before (`docs/backlog/LOG.md:5080`, 418 ms; `:5091`; `:5135`). Seven test files time themselves with a stopwatch.
- The 6 skips are the JavaScript sea against the core's (area 2).
- Not run by me: the long set (44 tests, 19 to 28 min) and the 103 Editor-only tests (need Unity).

## What the tests cover (counted from the source, `tests.txt`)

| Where it runs | Classes | Test methods | Marked long |
|---|---|---|---|
| Both `dotnet test` and the Editor | 51 | 345 | 29 |
| Core only | 34 | 147 | 15 |
| Editor only (Unity needed) | 24 | 103 | 0 |

No test is ignored or skipped by attribute. By subject, roughly: weather, storms, fog, calm, breeze, the world's shape
(about 110 tests); the islands, paths, plants, forest, palms, grass (about 120); the sea, hull, raft, sail, tiller,
mast, whirlpool, berth (about 90); the player's plans: footing, rest, hurry, intent, hands, flight, third person, view
(about 60); land things: sand, castles, footprints, flax, loom, torch, haul, canoe, hut, kit (about 85); save (12);
birds and fish (15); sound (12).

## What has no tests

- **Net: none.** 5,179 lines, 0% in the core, and no test names `NetSession`, `NetSailor`, `NetWorld` or `NetBoat`.
- **Drawing and shaders: none**, beyond a few that check a shader is wired up or a look's numbers (`WetSandBindingTests`, `FogLookTests`, `PlantShapeTests`).
  6,393 shader lines are checked only by eye and by the golden views (which today compare against nothing).
- **The player and hands as they run:** `Sailor`, `SailorHands`, `SailorFeet`, `RobotBody`, `HelmHud` are named by no
  test (their plans are).
- **Carrying and placing:** `LooseThings` is named in 2 test files; its 287 branches are checked only by Play-mode
  tools.
- **Sound making** (`DeedSound`, 486 lines of recipes), **spray, wake, foam, birds' flight, the reef**: none.
- **The save in play** has 6 Editor tests and 3 big core ones: fair.

## Tests that assert little

- Three tests only print a table and cannot fail: `PrintTheTable` in `BeachPlantTests.cs:220`, `InlandPlantTests`,
  `PalmGroveTests`.
- **Kept answers compared with themselves over time:** `core/Tests/editor-numbers.txt` (357 lines) is written by the
  Editor (`node tools/weather.mjs kept`) and `EditorNumbersTests` checks the .NET build gives the same. That proves
  the two builds agree, not that either is right; the file has been rewritten in 25 commits, each time by the change
  under test.
- Wide tolerances where Unity meets the core: `QuickRunTests` 15% (and long, so not in the plain run);
  `crossing-sea.mjs` 20% of wave height. Inside the core, tolerances are tight (most `Within` are 1e-4 or 1e-5).
- Otherwise the tests are honest: 12 more with no direct `Assert` call use a helper that asserts.

## The proof tools: run again or written once (`tools.txt`)

Of **90** tools in `tools/*.mjs`:

- **18 are the machinery** (lint, compile, tests, build, tour, bench, net, guards, golden, nightly, playthrough, stack,
  reopen, backlog, release, sailing and their installers).
- **10 are run again by something:** `bell`, `gust`, `hands`, `hut`, `landing`, `poured-castle` (wrapped by guards),
  `film`, `tour-spread` (called by other tools), `tour-editor`, `weather` (named in the backlog's check layers).
- **62 are run by nothing**: no guard, not the nightly, not the batch-merge skill, not another tool, not the
  backlog's check list. Together 8,491 lines. 42 of them appear in the log under at most two tasks (their own and
  perhaps one more); 20 were used by hand in three or more tasks (`pace` 19, `sky` 17, `film-weather` 16, `crossing`
  11, `glass` 8, `jump` 8, `looking-down` 7, `polar` 7, `storm` 7).
  - Examples written once: `fast.mjs` and `rudder.mjs` (one commit each on 11-16, never named in the log), `mast.mjs`,
    `wading.mjs`, `shrine.mjs`, `fog.mjs`, `sail.mjs` (one commit each, 11-17 or 11-18), `aground.mjs`,
    `canoe-roll.mjs`, `whitecaps.mjs`, `mould-shelf.mjs`, `sand-hands.mjs`, `swell-lee.mjs`, `storm-swell.mjs`.
  - `tools/CLAUDE.md` is open about this ("each becomes a guard the day a playtest finds its thing broken"). The cost
    is that each task's proof was true on its day only. A later task can break flax pulling, the loom, wading or the
    shrine and nothing will say so until a person plays it. Some of these have surely already stopped working as
    tools (guess: none was run to find out).

---

# 3b. Tests, continued: the guards and the golden views (C-)

**Proposed grade: C-** (the guards C+, the golden views D: built, sound enough as a tool, but comparing against nothing).

Read: `tools/guards.mjs`, all of `tools/guards/`, `tools/lib/guard.mjs`, `tools/golden.mjs`, `tools/golden.py`,
`tools/golden-views.txt`, `tools/nightly.mjs`, `tools/lib/nightly.mjs`, `C:\Users\Andrew\Nightly\summary.md`, both
nights' `guards.log`, `golden.log`, `compare.json`, `night.json`; `docs/backlog/LOG.md` lines 7900 to 8740; git history
of the guard files. Ran: `node --test tools/lib/guard.test.mjs tools/golden.test.mjs tools/lib/nightly.test.mjs`
(14 pass, 0 fail, 0.09 s). No Unity tool was run.

## The short of it (guards and golden)

1. **The whole safety net is ten hours old.** The first guard commit is 4f1648d5 (2026-11-22 01:57), the golden views
   781d9105 (02:10); the tip is 11:27 the same day. Everything below is about a system with two nights and three
   batches behind it.
2. **The golden views have never compared anything.** `docs/golden/` is in no commit on any branch
   (`git log --all -- docs/golden` gives 0 commits) and not in the nightly's clone. With no approved picture a view
   "WAITS", which counts as a pass (`tools/golden.mjs:38`, exit 0). Both nights' `golden.log` end
   "golden views: 0 as approved, 24 not yet approved, 0 moved". The look of the game is unguarded today.
3. **The first night's summary line is false.** `summary.md` line 1: "2026-11-22 at 9b77242 ... golden views as
   approved". That night's own `golden.log` says 0 approved, 24 waiting. The summary code at 9b77242 had no
   "waiting" case (`git show 9b77242:tools/lib/nightly.mjs` line 78: moved, else 'as approved'); 88cd23e6 added it, and
   the second line reads "24 waiting for the user to approve". The wrong line is still in the file.
4. **The nightly has never run the guards as they are now.** Both nights (9b77242, 9a41618) ran 13 guards with the
   old `moored`, the old `jump` and the old `horizon`. The tip has 15 (`dock`, `switches`, `bell` new; `moored` gone;
   `jump` and `horizon` rewritten); 57 commits lie between the last night and the tip.
5. **Two guards fail by chance about one run in three at the tip** (`body`, `tied`), by the builders' own numbers,
   and both tasks are marked done. Three guards "pass" by reading the code's own setting rather than what a player
   gets (`far`, `walk`, and in part `jump`). One (`horizon`) passes while the user's complaint is still open.

## Each guard

"Limit from": **spec** = the task's spec or the user's words; **first number** = set from what was first measured;
**picked** = no source found in the spec or log (I looked in the task files named; "picked" is my reading, a guess as
to motive).

| Guard | What the number is | Limit, from | Can pass with the problem there? | Can fail by chance? |
|---|---|---|---|---|
| `body` | deepest any of ~20 body points (bone start and midpoint, each given a radius) got into the raft's logs, cross beams, mast or yard over 5 s at each of 8 holds (`body.mjs:13-31`) | 0.03 m, picked | Yes: only the raft (not the canoe or the ship, LOG 8268); only logs, beams, mast, yard (not sail, tiller, oars); hands and the far half of each limb are not sampled; 5 s a hold | **Yes, shown**: at the tip 0.057, 0.029, 0.049, 0.025; at the head 0.041, pass, 0.065, 0.010, pass, 0.021 (LOG 8724-8728): 5 fails in 10. The builder calls it a real pose problem near the limit, not noise; either way B241 is "done" with its guard red half the time |
| `walk` | `Sailor.Going`, the pace multiplier the footing code hands out, 10th percentile of samples on two climbs, over the flat path's (`walk.mjs:51-53`) | 0.95, spec (the user's 5%) | Yes: it reads the game's own multiplier, not metres covered; the slowest tenth is thrown away; "did not reach the top" does not fail it (`walk.mjs:79` checks only grass). A player snagged on bushes all the way passes | Low. But it reads exactly 0.950 against "at least 0.95" (LOG 8187, 8206): it sits on the limit with no margin |
| `jump` | shallowest water a jump went overboard into, of three jumps: shallows 0.3-0.9 m, deep over 2.5 m, dock head | 1.5 m, spec | Yes: since T49 nothing between 0.9 and 2.5 m is tried, so the 1.5 m line itself is untested: a dive into 1.2 m passes. The printed number (3.5 m) is just the dock's depth | Was flaky: 1.46 fail, 1.56, 1.55, 1.48 fail (LOG 8452, 8721). Made steady by moving the test away from the limit (391eb09d, d00170b6); 3 runs since, all pass |
| `far` | the distance at which the air *formula* (`AirInPlay.Written.Seen`) leaves half a far shape, clear and grey, over 20 km and 7 km kept as constants in the guard (`far.mjs:6,17`) | 1.8 times, spec ("about twice") | Yes: it asks the formula, not a picture. Fog drawn by a shader that does not follow the formula is unseen. It read 0.999 before and 1.999 after (40.0 and 14.1 km): it checks a setting was doubled | No |
| `horizon` | see below | 1.0 of 255, first number of the *old* measure | **Yes, and does**: reads 0.06 on an unchanged shader while B239 (the user's muddy horizon) is still "blocked", not reproduced | Low now |
| `hands` | `hands.mjs`: a wrist's worst distance from its grip, 7 holds | 0.08 m, picked | Partly (raft and canoe paddles only) | Seen 0.039, 0.042, 0.038: steady |
| `tied` | how far the raft lies, at one moment a minute after loading, from where it was saved (`tied.mjs`) | 1.5 m, picked | Partly: must also be "tied to post" | **Yes, shown**: 0.59, 0.81, 1.08, 1.13, 0.96, **1.78**, 1.08, 0.96, **1.89**, 1.35 (LOG 7929, 8188, 8729-8731, both nights): 2 fails in 10. The raft swings on a 3.04 m line; the limit is inside the swing |
| `hut`, `gust`, `bell` | count of the wrapped tool's own "NOT" lines | none allowed | As good as each tool's checks; `gust` has 2 checks, `hut` 5. No least number of checks is asked (`guard.mjs:131-134`): a tool printing nothing and exiting 0 passes | Not seen |
| `castle` | the same, `poured-castle.mjs` (14 checks) | none | - | Failed both nights and one batch on an unrelated start-up error in the console (fixed by T49 and B250) |
| `dock` | half-seconds any raft "flickered" on any of three copies | none | - | Not seen (few runs) |
| `switches` | checks not met, two players | none | - | 4 runs, all pass |
| `arrive` | the single slowest frame arriving at three islands, 1080p | 50 ms, picked just over the first number | Yes: one slow frame of 49 ms (a visible hitch) passes; run at 1080p on an RTX 4080 Super when the target is a 4070 at 1440p | **Likely**: 47.9 ms first (LOG 7929), then 15.5 and 13.5: a threefold spread run to run against a limit 2 ms above the first reading |
| `errors` | our exceptions in the build's log over two idle 60 s starts, plus the Editor console during the guards before it | none | Yes: the build is only started and left for a minute, nothing is played; a failed console read counts as zero errors (`editor.mjs:157`, `guards.mjs:54` both swallow the failure) | No; it failed honestly (106, 56, 56, 50, 11, 3, then 0 three times) |

### Pass and fail across every run found

| Guard | T44 first run | Night 1 (9b77242) | Night 2 (9a41618) | PC batch (10/14) | PC batch, 3 runs at head |
|---|---|---|---|---|---|
| body | - | F 0.266 | F 0.257 | F 0.246 | P, **F 0.041, F 0.065** (and 2 of 4 at the tip) |
| walk | F | F 0.06 | F 0.06 | P 0.950 | P |
| jump | F -0.18 | F -0.20 | F -0.17 | **F 1.46**, P 1.56, P 1.55 | **F 1.48**, then P x3 after the anchor fix |
| far | F 1.00 | F 0.999 | F 0.999 | P 2.0 | P |
| horizon | F 2.0 | F 4.23 | F 4.48 | P 0.093 | P |
| hands | P 0.039 | P 0.042 | P 0.038 | P | P |
| tied | P 0.59 | P 1.08 | P 1.13 | P | P 0.96, P 1.35, **F 1.89** |
| hut, gust | P | P | P | P | P |
| castle | F (console) | F (console) | F (console) | F (console) | P x3 |
| arrive | P 47.9 | P 15.5 | P 13.5 | P | P |
| errors | F 106 | F 56 | F 56 | F 11 | P x3 |

The early reds on `walk`, `far`, `jump`, `body` were meant (guards written before their fixes) and turned green when
the fixes landed, which is real evidence those four respond to the code. The old `horizon` reds (2.0, 4.23, 4.48) were
noise, see next.

## The horizon guard

- **What it was (4f1648d5):** three pictures 45 frames apart with the sea running; "the near thing" was wherever the
  pictures differed by more than 60. The foam moved between pictures (the two "without" pictures differed by 11 of
  255 on their own, LOG 8215-8218) and most of the figure sat inside the ring being measured. Its 2.0, 4.23 and 4.48
  were its own noise. The draft shader fix read 3.80 against the tip's 3.84: it could not tell fixed from broken.
- **What it is now (e856a760, 04:37):** game time stopped (`Time.timeScale = 0`) and the clock held; pictures without,
  with, without again; the thing's true outline from a second camera on magenta. The number: in the strip 7% of the
  picture's height either side of mid-height, over pixels 2 to 30 px from the outline, the mean of
  min(|with - without|, |with - without again|) less |without - without again|, after a 3x3 median, less the same mean
  far from the thing (`horizon.py:20-50`). Limit 1.0.
- **Is it sound?** As a measure of "does drawing a near thing change the still horizon beside it", yes, and much
  better than before. As a guard for the user's complaint, no:
  - It reads 0.06 on the shader the user complained about. B239 is blocked as "not reproduced". The guard is green
    and the problem is open.
  - The limit 1.0 was set from the old guard's noise and kept. The new measure has never been shown to fail on a
    real fault (no tamper run in the log), so nobody knows what number a real smear gives.
  - It is a mean over about 9,500 pixels. A halo 3 px wide and 100 px long, 30 levels off, adds about 0.95: passes.
    The 3x3 median wipes out any line one pixel high, and the first 2 px next to the outline are left out; the Mac's
    own finding was that the fall-back shows as "a line a pixel or two high" at edges (LOG 8226-8228): exactly what is
    filtered away. "Worst" and "pixels over 8" are printed but not judged.
  - Time is stopped, so anything that shows only in motion (a rocking deck, a frame-late texture) cannot appear. Only
    one figure at 4 m and one palm, two hours of the day, Editor Game view.

## The golden views

- **What compare does:** each taken JPEG beside `docs/golden/<view>.jpg`, shrunk to 320 wide and blurred, colour
  difference (delta E) per pixel, by region: sky, a horizon strip, below, and a "near" box for 3 of the 24 views. A
  region "moves" over a mean of 3.5 or a 95th percentile of 14, times the view's `loose` (2.5 for the raft's deck,
  1.6 for whitecaps and the storm edge).
- **What it compares against today:** nothing. See point 2 above. Every batch log says so too ("none of the 24 has
  an approved picture yet, so none can move", LOG 8456, 8732). The Mac could not run compare at all until T48 (numpy).
  The sheet to approve sits in `docs/backlog/pictures/T43/golden-views-to-approve.jpg`.
- **Can "golden views as approved" be true?** No. Not on either night, not in any batch.
- **Once approved, what slips through** (from the maths; not run):
  - Anything covering under 5% of a region that does not drag the mean past 3.5: a hut, a palm or a boat gone or
    added at middle distance. The builders' own tamper shows it: a palm moved 4 m tripped only the 2 palm close-ups,
    not `beach-sand` at the same spot nor the dock and village views (tools/CLAUDE.md, "The golden views").
  - A whole-picture tint or brightness shift under 3.5 delta E (about 1.5 times the smallest step an eye can see side
    by side).
  - Thin things: a seam at the horizon, banding, aliasing, shimmer: gone at 320 px with a blur.
  - `raft-deck-sail` at loose 2.5 allows a mean of 8.75 and a 95th percentile of 35: close to blind.
  - Anything that moves: the views are stills with the clock held.
  - Two takes of one tip already reach a 95th percentile of 18.4 on whitecaps (limit 22.4): little headroom there, so
    that view may fail by chance (guess; one pair measured).
  - Pictures are taken in the PC Editor's Game view; whether a Mac take would pass against PC pictures is untested
    (guess: not).

## What I would do first

1. Approve (or reject) the 24 pictures: until then the look has no check, and strike the false first line of
   `summary.md`.
2. `tied`: judge the worst over the minute against the line's length; `body`: fix the seated-oars pose or reopen
   B241; `arrive`: a limit from several runs, on the target resolution.
3. `jump`: add a jump into about 1.2 m and one into about 1.8 m so the 1.5 m line is tested.
4. `far`, `walk`: measure the picture and the metres walked, not the game's own setting; make "did not reach the
   top" a failure.
5. `horizon`: prove it can fail (a deliberate smear), then set the limit from that; judge the worst pixels, not only
   the mean; reproduce the user's case before calling it guarded.
6. Have `wrapped` guards fail when the tool reports fewer checks than expected, and `errors` fail when the console
   could not be read.

---

# 4. Determinism (rule D2 "no chance", D17 "one game clock"): B-

**Proposed grade: B-**

In one sentence: the *design* rule (nothing decided by luck; the world comes from the seed and the clock) is kept
very well, better than most finished games; but the *played* game is not repeatable from run to run or machine to
machine once physics and the player are involved, and the project's main "has play got worse" check quietly depends
on that repeatability and does not have it across builds.

Two different things are often mixed up under "deterministic", so they are graded apart below:

| Question | Answer | Evidence |
|---|---|---|
| Is anything in the game decided by a dice roll? | No. I found none. | greps below |
| Is the world (islands, weather, storms, waves, stars, birds' plan) the same for everyone from the seed and clock? | Yes, by construction, and tested | `Seeded.cs`, `core/Tests.World/SeededTests.cs`, `EditorNumbersTests.cs` |
| Does the same build, scripted, give the same numbers twice on one machine? | Yes (measured by the project, not by me) | ADR 0017 "As built (B42)"; LOG.md:574, 1296, 4055 |
| Does the same *code* give the same numbers after the scene is rebuilt, or after an unrelated change? | **No** | LOG.md:871 ("the same code with the scene built twice gave quick 1743bacbbbed and then edaf7afdcd83"); LOG.md:695; open task T04 (status "later") |
| Do the PC and the Mac give the same numbers? | **No**, and the storm scenes differ a lot | `tools/tour.txt` vs `tools/tour.mac.txt`, table below; task T03 |
| Does a normally played game (not scripted) repeat? | **No**, and nothing tests it | frame-length steps feed physics; islands built on background threads |

## What is clean (the good news)

- **No random numbers in the game.** `UnityEngine.Random`: zero uses in `unity/Assets/Boat` and `core`.
  `System.Random`: one use, `Scripts/Sea/IslandRocks.cs:427` (`new System.Random(seed)`), seeded from the world, used
  only to shape a rock's mesh. It is repeatable on one runtime, but `System.Random`'s sequence is not promised to be
  the same between Unity's Mono and other .NET versions, so it breaks the project's own rule "a number from the seed
  comes from `Seeded`" (unity/CLAUDE.md). Small: rocks have colliders (`Islands.cs:336`, `rockCollider`), so in
  principle a rock's exact shape is game state. Both players run the same Unity runtime, so in practice equal (guess).
- **`Guid`**: only a throwaway network profile name (`Net/NetSession.cs:186`) and test temp folders. Not game state.
- **`DateTime.Now`**: a playtest note's file name (`Play/HelmHud.cs:40`) and a save's "when" label
  (`Play/PauseMenu.cs:566`). Labels only.
- **`Stopwatch`**: the cost meter (`Play/Cost.cs:14-15,43`) and tests. Not game state.
- **Unity's `Time.*`**: confined to the files the rule allows. I counted direct reads by file: `GameClock.cs` 16,
  `FrameMeter.cs` 15, `PauseMenu.cs` 8, `Probe.cs` 5, `NetSession.cs` 3, `TourRunner.cs` 2, `Cost.cs` 2,
  `NetVoice.cs` 2, and one in the Editor builder. All are on the lint's exemption list (`tools/lint.mjs:34-46`).
  I ran `node tools/lint.mjs`: "0 clock warning(s) in 0 file(s)", "no errors". This rule is genuinely enforced.
- **One seeded hash.** 188 calls to `Seeded.*` across the scripts; `core/Tests.World/SeededTests.cs` holds each old private
  hash equal to its replacement bit for bit. Three private hashes remain outside it:
  `Land/FootprintBook.cs:114`, `Far/ForestFar.cs:154`, `Sound/WorldSound.cs:198` (looks and sound only).
- **Particles are seeded.** `Land/Torch.cs:47-48` and `Land/Loom.cs:118-119` turn off the automatic random seed and
  set one from the world's seed. These are the only two particle systems.
- **The sea a boat floats on is worked out on the CPU, not read back from the graphics card.**
  `Sea/SeaSampler.cs:13,144` is a parallel job where each sample is independent and it is waited for at once
  (`.Schedule(n, 32).Complete()`), so thread order cannot change the answer.
- **Background-thread caches are per thread** (`[ThreadStatic]` in `Sky/Calm.cs:184-188`, `Sky/Fog.cs:111-112,204,
  316-319`, `Sky/LandAndSeaBreeze.cs:112`): they are caches of seed-fixed answers, so which thread fills them does
  not change the answer. Their keys use `System.HashCode.Combine` (`Calm.cs:181`, `Fog.cs:201,313`), which is
  randomised per process, but the dictionaries are only looked up, never walked in order (I grepped for a `foreach`
  over them: none). Safe.

## What varies, from most to least important

### 1. The scripted run only repeats on one build; any rebuild moves it (high: it weakens the main check)

- The project's own log: the same code with the scene built twice gave two different hashes (LOG.md:871), and
  "one unused field on `Sky` moved the tip's hash" (LOG.md:695). The task to fix it, T04, is still "later" with no
  spec (`docs/backlog/tasks.json:53`).
- Consequence, measured: the PC's kept quick file `tools/tour-quick.txt` has been rewritten in **102 commits** in
  nine days and holds **43 different hashes** across its 101 readable versions; `tools/tour.txt` 78 commits;
  the Mac's two files 50 and 40. So the kept numbers are not a fixed yardstick: nearly every task that touches the
  scene replaces them, and whether "play got worse" is then a builder's reading of which lines moved by how much.
  A slow drift across many tasks (the raft a little slower each time) would not be caught by this, because each task
  is only compared with the one before.
- Why it moves (**guess**, not proved by me or by the project): the physics engine's results depend on the order
  objects are created in the scene, and PhysX's "enhanced determinism" is off
  (`unity/ProjectSettings/DynamicsManager.asset:33`, `m_EnableEnhancedDeterminism: 0`); also 20-odd places find
  boats and hulls with `FindObjectsByType(..., FindObjectsSortMode.None)`, whose order Unity does not promise
  (e.g. `Play/Sailor.cs:554`, `Land/WashUp.cs:53`, `Boats/OwnRafts.cs:96,212`, `Land/LooseThings.cs:1284`). Where
  such a loop picks "the nearest" it is safe; where it keeps "the last one found"
  (`Net/NetSession.cs:303,501`, `Play/TourRunner.cs:155`) the choice depends on that order if two rafts qualify.

### 2. The two machines' numbers differ, in the storm scenes by a lot (medium)

I compared the kept full runs field by field (my script `work/code-health/tourdiff.mjs`, ignoring the slowest
frame). Caveat: the two files were taken at different commits (PC at 7d05891, Mac at 29175582; 59 code files
differ between them), and no commit in history was measured on both machines, so this is machine plus a few
tasks' changes, not machine alone. Task T03 itself says the Mac "differs from the PC's in the storm, overboard and
dock scenes".

- 19 scene lines: **3 identical, 16 differ**.
- Calm scenes agree closely: first crossing 6 min 07 s vs 6 min 08 s; away from the village under sail 144 m vs
  145 m; by oar identical but for sound.
- Open sea before the wind, the raft's own sail: 112 m (1.87 m/s) on the PC vs 123 m (2.05 m/s) on the Mac, about
  **10% apart**. The woven sail's gain over the plain one: **+13% on the PC, +8% on the Mac** (HANDOFF.md:532
  earlier recorded +3% vs +14% the other way round). A balance number that swings this much by machine cannot be
  tuned from one machine's run.
- Storm scenes: "the storm, holding on" tipped to 28 degrees on the PC, 45 on the Mac; "overboard in the storm"
  back aboard in 13 s vs 8 s, raft speed 0.97 vs 3.74 m/s. tools/CLAUDE.md is honest about this ("its storm scenes
  are chaotic and prove less than the calm ones").
- One discrete outcome differs: after the first trip the raft ties to **post 1 on the PC, post 0 on the Mac**.
- Why: the wave sums use sines and cosines, which are not bit-equal between an Intel/AMD PC and an Apple chip, and
  the physics then amplifies the last bits. The documented Editor-vs-.NET difference is the same kind of thing:
  Unity's Mono adds floats at double precision, .NET at single; the tests allow 2 cm and 3 cm/s
  (`core/Tests/EditorNumbersTests.cs:1,61`; largest measured 4.6 mm, 1.2 cm in a great storm). That tolerance is
  honest and small. The weather tables are compared exactly.

### 3. The player and many small things step once per drawn frame, and physics feels them (medium, admitted)

- Physics runs at a fixed 80 steps a second (`unity/ProjectSettings/TimeManager.asset:7-11`, 1/80 s). Only 5 files
  use the fixed step (`Boats/Boat.cs`, `Boats/Hull.cs`, `Land/Flotsam.cs`, `Land/Tow.cs`, `Play/Probe.cs`); 64 files
  have a per-frame `Update`. There are 51 uses of the frame-length step `GameClock.Step` and 13 of `StepAtMost`.
- The player moves per frame (`Play/Sailor.cs:369, 815`, `dt = GameClock.StepAtMost(0.05f)`) and stands on the raft
  as a weight, so the raft's motion depends on the frame rate. ADR 0017 says so itself: runs part "at the seventh
  decimal place within the first 8 physics steps", and the first crossing takes 5 min 50 s or 5 min 54 s depending
  on the speed multiplier; it calls the cause "inferred, not proved".
- Other per-frame sums that are game state, not just looks: how long a line has been pulled
  (`Play/Sailor.cs:512`), the hands (`Play/SailorHands.cs`, 6 uses), loose things (`Land/LooseThings.cs`, 3),
  the autopilot peg (`Play/Autopilot.cs`), washing up's timers (`Land/WashUp.cs:148,163`).
- In the scripted run every frame is one physics step, which hides all of this; a real player at 45 or 144 frames a
  second gets slightly different play. For a co-op sailing game with no combat this is ordinary and mostly
  harmless, but it means "the scripted run passed" says less about real play than it seems to.

### 4. Real time reaches the game's speed when hurrying (low, deliberate)

`Play/Hurrying.cs:55` passes the real length of a frame (`GameClock.FrameTookSeconds`) into the rule that eases the
"hurry" speed down when the machine cannot keep up (`Play/Hurry.cs:10,53,60`). So how fast the world runs while
hurrying depends on the host's machine. It is a sensible safety valve, but it is real time changing game state,
which ADR 0017's list of exceptions does not name.

### 5. Things built on background threads arrive when they arrive (low to medium)

- In normal play an island's ground and its collision shape are made on other threads and added when ready
  (`Land/Islands.cs:305, 322-333, 718`); only the scripted run makes them at once (`atOnce`). So the frame at which
  an island becomes solid differs by machine speed. Usually it is built long before anyone arrives; after loading a
  save or joining beside an island it may not be (**guess**: not tested by anything I found).
- Washing up depends on it: `Land/WashUp.cs:156-167` tries each candidate shore and waits up to 30 s for ground to
  appear under it; if it has not, it moves to the next shore. Which beach you wake on can therefore depend on how
  fast the machine built the island. Unlikely, but it is a game outcome decided by loading speed, which D2 forbids
  in spirit.
- Far island shapes are also made on threads (`Far/FarShapes.cs:165`): looks only.

### 6. The graphics card feeding game rules (low)

- Soft sand lives on the graphics card. Whether a heap is tall enough to stamp a castle on is read back from it,
  late and at most every 0.2 s (`Land/SandPatch.cs:160-176`, used by `Land/Sandcastles.cs:217`). Two machines, or
  two graphics cards, can disagree by a hair about a heap's height, and the answer lags the sand by a few frames.
  Sandcastles are not saved, so the harm is small.
- The cloud shadow over the view (`Sky/Sky.cs:849-864`) and the sky's ambient light (`Sky/SkyAmbient.cs:33-50`) are
  read back asynchronously: looks only.
- `Sea/WetSand.cs:104-114` has a blocking read of one pixel (`SinceAt`); I found no caller in the game scripts
  (dead or tool-only).

### 7. A hash built on a sine (low, guess)

`Sea/Seeded.cs:115`: `Sine(n) = |sin(n * 12.9898) * 43758.547| % 1`. Multiplying a sine by 43758 turns a last-bit
difference in the machine's sine into a visibly different number. It places things in `Land/DockDeck.cs` (5 uses),
`Land/BuildingKit.cs`, `Land/Village.cs`, `Land/HutPlan.cs:30` and `Land/Castaway.cs`. If a PC and a Mac ever
compute a different sine for the same input, the two players see planks, huts or the castaway's things in slightly
different places. **Guess**: I did not show an actual difference, and Unity's maths may give the same bits on both;
but it is the one seeded function that is not integer arithmetic, and no test compares the two machines.

### 8. Dictionary order (low)

About 100 dictionaries and sets; most loops over them draw or tidy up. Two feed results:
`Land/Islands.cs:213-240` (`HeightAt`, `PlanAt`, `GroundPartAt` return the first island whose square contains the
point, in dictionary order) and `Life/Birds.cs:205,280,327` (flocks reacting to each other). A dictionary's order
follows the order things were added and removed, which here follows where the player has been, so two players who
came by different routes could in theory get a different answer where two islands' squares overlap. I did not find
overlapping islands; rated low.

## What I could not check

- Whether two runs of one build really give one hash: I was not allowed to run the game. The claim rests on the
  project's log (several independent entries, so I believe it).
- PC vs Mac on the *same* commit: no such pair exists in git.
- Whether real play at different frame rates differs enough to matter: nothing in the repo measures it except the
  multiplier test in ADR 0017 (4 s in a 6 min crossing).

## Why B- and not higher or lower

- Not lower: zero dice; the clock rule is enforced by a lint that I ran and that passes with zero old warnings;
  particles seeded; the gameplay sea is CPU-side; the Mono/.NET float gap is measured and bounded by a test; the
  project documents its own limits candidly (ADR 0017, tools/CLAUDE.md, T03, T04).
- Not higher: the main regression check has no stable yardstick (43 hashes in 101 versions, T04 unbuilt); the two
  machines disagree by about 10% on calm-sea sailing speed and far more in storms, with no same-commit comparison
  to say how much is machine; real play steps per frame and is never compared with the scripted run; a few game
  outcomes (which post, which beach, a castle's heap) can turn on machine timing.

## What would hurt first

Balance tuning. The woven sail's advantage reads +13% on one machine and +8% on the other, and the kept numbers are
replaced almost every task. As more boats, sails and weather are tuned against each other, nobody will be able to
say from the scripted run whether a 5 to 10% change is the task, the rebuild, or the machine. The cheap fix is the
one already on the backlog (T04: make the run stable across a scene rebuild) plus one same-commit PC/Mac run to
learn the true machine gap.

---

# 5. Two players: C+

**Grade: C+** (the design is sound and simple; the checking is much weaker than it reads, and the one known
hole, players far apart, is decided on paper but neither measured nor built).

## How it works, in plain words

One player hosts. The host's machine runs every boat and every loose thing; each player's own machine runs that
player's body. The sea, the weather, the islands, the birds and fish are never sent: each machine works them out
from the world's seed and a shared clock. Netcode for GameObjects, 30 updates a second
(`unity/Assets/Boat/Scenes/SailingTest.unity:3564`), up to 4 players (`Net/NetSession.cs:61`), by address or
through Unity Relay with a join code.

The net code is 5,179 lines in 27 files, of which 17 files (about 3,000 lines) are scripted test players
(`Net*Test.cs`) that ship in the game and are switched on by command-line flags (`NetSession.cs:21-54`).
The real sharing is four files: `NetWorld` (360), `NetBoat` (146), `NetSailor` (476), `NetSession` (593).

## What is sent

All of it is "send when it changed by more than a little", checked every frame, sent at the 30-a-second tick.

| What | Where | Who writes it |
|---|---|---|
| The clock: the host's time, the network time it was read at, how fast it runs; re-sent when it has drifted 0.02 s | `NetWorld.cs:10-18, 309-311` | host |
| Time hurried ahead, the hour moved, the pace's settings (all weather knobs) | `NetWorld.cs:23-25, 312-316` | host |
| Wind set by hand: strength, direction, gusts, swell, a forced storm | `NetWorld.cs:26-30, 319-325` | host |
| The first raft's parts, the first breeze, the gust, the village mast, the loom, the canoe yard | `NetWorld.cs:28-40, 278-308` | host |
| Every loose thing (state, who holds it, place to 3 cm, turn to 1.5 degrees, flame), flax pulled, sand heaps | `NetWorld.cs:42-44, 223-249, 175-182` | host |
| Each boat's place and turn (Unity's NetworkTransform, to 1 mm, interpolated) | `Editor/SailingTestBuilder.cs:205`, scene `:892-900` | host |
| Each boat's sails (up to three masts), rudder, oars, bilge water, broken mast, cloth, peg, anchor, mooring | `NetBoat.cs:12-21, 51-74` | host |
| Each player: which boat, where on its deck (or in the world), look, what the hands hold and do, pose, sand hands, a shove | `NetSailor.cs:15-33, 246-296` | that player |
| Requests from a joiner to the host: take, drop, lay, hang, fit, pull flax, haul, tow, scoop, stamp, strike the bell, work a switch, a debug deed, trim a sail, moor, peg, a raft of one's own | `NetWorld.cs:58-206`, `NetBoat.cs:118-145`, `NetSailor.cs:125-132` | joiner asks, host does |
| One-off events: a footprint, the bell's and a switch's sound | `NetSailor.cs:141`, `NetWorld.cs:64, 77` | sent once, not kept |

## Who has the last word

- **Boats, sails, rudder, anchor, mooring, the peg:** the host. A joiner's copy "feels no water"
  (`NetBoat.cs:31`). The one exception: a sheet or halyard in a joiner's own hands is the joiner's, sent to the
  host and clamped there (`NetBoat.cs:87-95, 139-145`), per mast.
- **Loose things, flax, sand heaps, torches, the loom, the canoe:** the host (`LooseThings.cs:25` "Keeper").
- **Time, weather, pace, the gong, shrine and calm stone:** the host. A joiner's switch or debug deed is passed
  to the host and done there (`WorldSwitch.cs:59-61`, `WorldDeeds.cs:12-15`); a joiner's own debug rows for
  wind, hour, speed and pace are overwritten from the host every frame (`NetWorld.cs:338-358`), so they do
  nothing rather than diverge.
- **Each player's body:** that player's own machine.
- **The save:** the host only. The menu hides Save from a joiner (`PauseMenu.cs:135, 409`); the host's save
  holds where each crew member stood (`PauseMenu.cs:629-638`).

## Where the machines can disagree

1. **The waves, when players are apart. Known, undecided in code.** Each machine builds one set of waves for
   its whole sea from the wind where *its own camera* is (`Sea.cs:148-150`; the task file says so in words,
   `docs/backlog/B145-two-players-far-apart.md`). The host floats every boat on the host's sea. So a joiner
   20 km off in a storm sees a storm sea, while their raft is moved by the host's calm sea (or the other way
   round). The decision to fix this (D19, "each player the wave master of their own sea") is accepted, but the
   task that measures the problem (B145) and the two that build the fix (B228, B229) are all still "ready",
   not started (`docs/backlog/tasks.json`). Since the 0.0.10 playtest gave each player a raft of their own to
   sail apart on, this is the first thing a real session will hit.
2. **The waves, when players are together.** Same seed and clock, so nearly the same sea, but not checked to a
   limit. Last night's run: the raft's height over each machine's own water differed by up to 0.19 m and its
   place by up to 0.48 m (`C:\Users\Andrew\Nightly\2026-11-22\net-plain.log`). That is two copies on one
   machine with no network delay.
3. **The clock over a real network.** A joiner's clock is the host's plus the network library's estimate of
   server time (`NetWorld.cs:15, 210`). On one machine that estimate is near perfect. Over the internet it
   wobbles with the connection, and waves move several metres a second, so the sea a joiner sees may slide
   against the boat the host placed. Size unknown: **guess**, never measured (every `net.mjs` run is two
   copies on one machine; `online` goes through Relay but still from one machine).
4. **PC and Mac arithmetic.** The docs record that the two machines' scripted runs differ
   (`tools/CLAUDE.md`, T03) and that float sums differ in the last bits. A PC host and a Mac joiner would
   compute slightly different seas. Probably millimetres (**guess**); no check has ever paired the two.
5. **Sand dug by hand.** A joiner's digging is replayed on each other machine from the hand positions sent
   (`NetSailor.cs:301-314`), not sent as sand. Each machine runs its own copy of the digging at its own frame
   rate. The `sandhands` check prints each machine's sand total but compares nothing.
6. **A late joiner.** Kept state (clock, weather, boats, loose things, heaps) arrives on joining. One-off
   events do not: footprints laid before joining (`NetSailor.cs:141-145`) and hand-dug sand (5) are missing
   on the late machine. Cosmetic.
7. **Different game versions.** Joining is approved on head-count alone (`NetSession.cs:144-149`); there is no
   check that both players run the same build. Since everything unsent depends on both running identical
   sums, a version mismatch would silently give two different worlds. (Netcode's own check covers its
   settings, not the game's version: **guess** as to how much it would catch.)
8. **The host leaves.** A joiner falls back to its own clock and pace (`NetWorld.cs:213-221`) and has no save.
   The session's progress lives only on the host.
9. **A joiner is trusted.** Requests carry places and ids the host does not check (e.g. `DropRpc`,
   `NetWorld.cs:94`). Fine among friends; noted only.
10. **Stale decision record.** D3 still says "never two machines" (`docs/adr/0003...md:3`), but the 0.0.10
    playtest was three machines online (`docs/playtests/2026-11-22-alpha-0.0.10.md`).

## What `net.mjs` checks, and what it does not

`net.mjs` runs two (or three) copies of the build on one machine; each writes a line a second; the tool sets
the lines side by side by the shared clock.

- **It almost never fails.** The everyday comparison returns "ok" whenever both copies wrote a report at all
  (`tools/lib/reports.mjs:105-128`: `ok: true` with no limit on the distance). The exit code is set only from
  that (`tools/net.mjs:95-97, 103`). The pennant comparison has a real limit (10 degrees,
  `reports.mjs:81`) but its result is printed and thrown away (`net.mjs:98`). Every mode's own findings
  ("NOT the same", "NOT within one") are printed lines only (`net.mjs:106-108`).
- **So "two players agree" in the nightly summary means "both copies started and wrote a file".** The nightly
  reads only the exit code (`tools/lib/nightly.mjs:65, 99`). Last night's 0.48 m and 0.19 m were reported as
  "agree"; so would 48 m.
- Two modes are judged properly, because a guard reads their printed lines: `switches` (any "NOT" line fails;
  the joiner's hour within 0.1 h, `reports.mjs:948`) and `dock` (a raft "flickers" if it turns back 4 or more
  times in half a second with a step over 5 cm, `reports.mjs:758, 774`).
- **The dock guard never saw the fault it guards.** The task's own log says the flicker from the three-machine
  playtest "was never seen here", before or after the fix, on three copies on one Mac
  (`docs/backlog/LOG.md:8047-8052`). It passes with the problem absent and would likely pass with it present.
- Of about 30 modes, the nightly runs two (`plain`, `hands`; `nightly.mjs:144`) plus the two guards. The rest
  (build, save, torch, own, moored, ship, haul...) were run for their own task and nothing runs them again.
- Not covered by anything: two real machines, network delay or loss, PC with Mac, players far apart (B145),
  a late joiner, the host leaving, mismatched versions.

## Tests

No unit test touches the net code: nothing in `core/Tests` or `Editor/Tests` names `NetWorld`, `NetBoat`,
`NetSailor`, `NetSession` or `HostClock`. `tools/lib/reports.test.mjs` (36 tests) tests the tool's reading of
log lines, not the game. The only proof is the two-copies run above.

## Why C+

For: one clear owner for everything, the sea costs no bandwidth, joiners' debug switches cannot split the
world, per-mast sails and switches were added cleanly, and a real three-machine session worked. Against: the
main check cannot fail on disagreement, the nightly's "agree" is therefore empty, the far-apart sea is a known
wrong result with nothing measured, no version check guards the "same sums on every machine" assumption, and
17 test players live inside the shipped game with no automated test of the four files that matter.

---

# 6. Performance: C+

**In one line:** the game is fast today on the PC (150 to 390 frames a second at 1440p, target 60) and the
measuring kit is well made, but the rule that guards the frame rate cannot see a slow slide, and it has not: the
same views draw 35 to 50% fewer frames than a week ago, one third of that in a single overnight step nobody
noticed or explained.

## What the bench measures (read from the code)

- `tools/bench.mjs` starts the built game with `-bench <file>`; the game itself runs the views
  (`unity/Assets/Boat/Scripts/Play/FrameMeter.cs:271`, `Bench()`), writes a CSV and quits.
- Vsync off and no frame cap (`FrameMeter.cs:273-274`), a 2560x1440 window (not full screen, `bench.mjs:23`).
- Each view: 6 s to settle, then 10 s measured (`FrameMeter.cs:277`; batches pass `-bench-seconds 20`). The
  camera is put at a fixed place, the clock starts from a fixed moment, the weather is set by the view and not by
  the seed (`BenchViews.cs`), so the same picture is drawn every run. That part is sound.
- "fps" is 1000 / the **mean** frame time over those seconds (`FrameMeter.cs:104, 301`), from Unity's unscaled
  frame time. Also written per view: main-thread ms, render-thread ms, graphics-card ms (Unity's
  FrameTimingManager), the 99th-percentile frame, the worst frame, and every frame over 25 ms with its time.
- Beside the table: what each of our Update/LateUpdate/FixedUpdate/OnGUI methods cost (`<name>.costs.txt`, from
  `Cost.cs`) and the weather each view drew.
- 27 views in the plain run (the doc says "nineteen"; `batch-tip-1.csv` has 27 rows), plus 3 "arriving at an
  island" views run only by name and by the `arrive` guard.
- The rule (`docs/backlog/README.md:220`): the batch's build against a build of the tip before the batch, run in
  turn; once if within 7%, the median of three otherwise. The nightly (`tools/lib/nightly.mjs:27`) compares one
  10 s round against **last night's** at the same 7%.

## What it covers and what it does not

| Thing | Covered? | Evidence |
|---|---|---|
| Still views, sea, islands, night, storm, fog, under water | yes, 27 | any kept CSV |
| Graphics card time apart from main thread time | recorded, **not judged** | columns `gpu_ms`, `main_ms`; the rule reads `fps` only (`nightly.mjs:23`) |
| Stutters (worst frame, p99, frames over 25 ms) | recorded, **not judged**, except the `arrive` guard (worst frame at most 50 ms, `tools/guards/arrive.mjs:18`) | see "a stutter every 4.6 s" below |
| A moving view | only the three arrivals (not in the plain run or the nightly's bench step; the guard runs them at 1080p) | `FrameMeter.cs:285` skips them unless named |
| A player walking, working the hands, the menu open | no | no such view in `BenchViews.cs` |
| Two or three players | no. `net.mjs` checks agreement, not frame time | - |
| Memory, garbage made per frame | **nothing anywhere**: no GC, Profiler or memory call in any script (grep for `GC.`, `ProfilerRecorder`, `GetTotalAllocated` under `Scripts/`: 0 hits) | - |
| Loading: start-up, loading a save | no | - |
| The target machine (RTX 4070) | never measured. Every kept CSV's first line is "RTX 4080 SUPER, Ryzen 7 7700X" | all 29 CSVs in `unity/Builds/` and both nights |
| The Mac | measured by hand now and then: 26 to 47 fps at 2560x1440 on an M2 Pro (`docs/backlog/LOG.md:6820, 6844, 2085`): under 60 | not in any rule |

## Can the 7% rule see a slow slide? No, and here is the slide

The rule compares a batch with the tip just before it. Many batches each "within 7%" add up, and nothing compares
today with last week. The log's own lesson (B210, `LOG.md:6860`) made it worse on purpose: "never against an
earlier day's logged numbers". The nightly only looks one night back.

Frames a second at 2560x1440 on the same PC, from the kept CSVs (`unity/Builds/`, `C:\Users\Andrew\Nightly\`) and
`docs/backlog/LOG.md`:

| When | Source | aboard-fair | fair-sea | island | sunset |
|---|---|---|---|---|---|
| 11-15 | `opt5.csv` | 443 | - | 333 | - |
| 11-20 | `bench-tip-1.csv`; LOG:5356 | 367 | 335 to 342 | 291 | 264 |
| 11-21 morning (after B197's fix) | LOG:6116 | 341 | 320 | 266 | 269 |
| 11-21 midday | LOG:6709 | - | 298 | 256 | - |
| 11-21 20:06 | `batch-tip-1.csv` | 299 | 291 | 242 | 253 |
| 11-21 22:51 | LOG:7812 (head) | 289 | 286 | 234 | 248 |
| 11-22 03:20 | first nightly, at 9a41618 | 226 | 187 | 155 | 151 |
| 11-22 07:44 | LOG:8460 (head) | - | 180 | 151 | - |
| 11-22 11:07 | `b-head-1.csv` | 236 | 191 | 158 | 155 |

- 11-15 to 11-21 evening: aboard-fair down 35%, island down 30%, through batches that each passed the rule. Some
  of that is honest new content (plants, forest, huts: LOG:7496 says so), but no one decided to spend it; one
  drop (B182, 20%) was caught only because it was big and was won back (B197).
- **11-21 22:51 to 11-22 03:20: a step of about 35% (fair-sea 286 to 187, sunset 248 to 151) that no check saw.**
  The graphics card's time on the open sea went from 2.0 ms to 4.6 to 4.9 ms a frame; the main thread barely moved
  (2.56 to 2.68 ms); the one view with no horizon in it, `looking-down`, did not drop (375 to 394). Both views drew
  the same weather (the two `weather.txt` files agree).
  - Between those two builds git shows **no drawing code changed**: only a sandcastle number, the version bump and
    a test helper (`git diff d1c0190f 9a41618b -- unity/Assets unity/ProjectSettings`). So the cause is not shown.
    Guess: something on the PC (a driver or display setting, another program on the card) or something outside
    `Assets/Boat` and `ProjectSettings` that differs between builds. It needs one bench of the 0.0.10 build
    (`unity/Builds/Boat-0.0.10-alpha-windows.zip`) beside today's to tell which.
  - Why nobody saw it: the batch rule benches tip and head in turn, and both had it (`b-tip-1` 196, `b-head-1`
    191: "within 3.3%", LOG:8733); the nightly's first night had no night before it and wrote "frame rate held"
    (`summary.md`); the second night compared 186 with 187.
  - The log on 11-22 records 185 and 196 for fair-sea without remark, hours after recording 290.
- Total, 11-15 to today: aboard-fair 443 to 236 (down 47%), island 333 to 158 (down 52%). Still 2.6 times the
  60 target on this card.

Also weakening the rule: the nightly's round is 10 s a view and ran with a builder's Editor open beside it
(`C:\Users\Andrew\Nightly\2026-11-22-0320\bench.log` line 1), which the tool's own note prices at about 8%, more
than the 7% it judges by. The PC's own run-to-run noise is logged as 4 to 7% (B210), so the limit sits on the noise.

## A stutter every 4.6 seconds aboard, recorded and unjudged

`aboard-fair`, the view a player sees most, has frames of 25 to 32 ms (against a usual 3 to 4 ms) at 0.4 s, 4.6 s,
9.2 s, 14.1 s and 17.7 s in `batch-tip-1.csv`, again at 0.4, 4.6, 9.2, 17.3 in `batch-head-1.csv`, and at 0.6, 5.3,
9.8 in both of today's (`b-tip-1.csv`, `b-head-1.csv`) and both nights' CSVs. It is regular, about every 4.6 s, in
every run. At 300 fps nobody sees a 30 ms frame; at 60 fps on a slower card it is a dropped frame or two every few
seconds. Nothing judges that column. Cause not shown (guess: something aboard done on a timer, or garbage
collection; incremental collection is on, `ProjectSettings.asset:852`).

## Main-thread costs: every one of ours has its line

- I scanned every `Update`, `LateUpdate`, `FixedUpdate` and `OnGUI` under `Scripts/` (script:
  `work/code-health/costscan2.mjs`, output `costscan.txt`): **88 of 88 open with `Cost.Of`**. The rule is kept.
- Not under any `Cost.Of` line (so absent from the costs file, though inside the main-thread total):
  - the cloud render passes (`Sky/CloudFeature.cs:43, 134, 262`);
  - per-camera callbacks: `Boats/SailSeeThrough.cs:23`, `Play/ThirdPersonView.cs:15`, `Sky/Sky.cs:259, 265`;
  - collision callbacks: `Boats/Boat.cs:651-652`, `Land/Loose.cs:49-51`;
  - coroutines (Sky, Probe, Islands, TourRunner and others) and readback callbacks (`Land/SandPatch.cs:168`,
    `Sky/Sky.cs:852`, `Sky/SkyAmbient.cs:33`);
  - sound callbacks on the audio thread (`Sound/UnderEar.cs:28`, `Sound/SoundMeter.cs:147`, `Net/VoiceMeter.cs:28`);
  - everything Unity does itself: physics, animation, the networking package, culling, URP.
- What ours costs (nightly `bench.costs.txt`, `aboard-fair`): 2.33 ms a frame of a 3.09 ms main thread. Dearest:
  `Birds.Update` 0.81 ms (a third of all our main-thread work, in every sea view), `Hull.FixedUpdate` 0.46,
  `Sky.Update` 0.21, `Spray.Update` 0.19, `Boat.FixedUpdate` 0.13, `WindLines.Update` 0.11.
- No system has a budget. The on-screen meter colours main over 8 ms, card over 13 ms, worst over 20 ms
  (`FrameMeter.cs:64`), but nothing fails on those, and no component has a number it must stay under.
- Off the main thread: only the sea's height sampling is a Burst job (`Sea/SeaSampler.cs`, the one `BurstCompile`
  in the project); island ground, far shapes and washing up use worker threads (`Land/Islands.cs`,
  `Far/FarShapes.cs`, `Land/WashUp.cs`). Birds, the hull's sums, spray and the sky run on the main thread.

## Per-frame garbage and lookups (the worst found; none is large)

The frame methods are mostly careful (caches, once-a-second lookups). What the scan found inside them:

1. `Net/NetSailor.cs:427, 429` two new arrays every frame for every other player drawn.
2. `Look/RobotBody.cs:382` a new array every frame while crouched.
3. `Land/Footprints.cs:75` a new list whenever a trail ends (rare).
4. `Sea/Spray.cs:212` and 5. `Sound/SeaSound.cs:129` search the whole scene for hulls and boats once a second
   each (a new array each time).
6. `Sound/SeaSound.cs:108` searches the scene every frame until a listener exists (start-up only).
7. `Sea/SeaFoam.cs:115` and 8. `Net/NetDockTest.cs:91` a component lookup every frame (no garbage, small cost).
9. `Land/VillageMast.cs:225` looks up all its renderers when it hides or shows (on change only).
10. `Camera.main` read in 29 frame methods (for example `Life/Birds.cs:89`, `Sky/Sky.cs:334`,
    `Sea/Spray.cs:207`, `Sea/Wake.cs:121`): cheap in Unity 6, but 20-odd lookups a frame that one shared
    reference would replace.
11. `Net/NetSession.cs:467-471` builds a log string once a second in a test mode.
12. `Play/HelmHud.cs` and `Play/PauseMenu.cs` OnGUI: the old immediate-mode screen, which makes garbage every
    frame it draws by its nature (18 built strings found in frame methods, mostly here and in test drivers).
13. `Net/NetSession.cs:303, 350, 482` scene searches each frame, in test modes only.
14. `Sea/WetSand.cs:111` `ReadPixels` of one texel: a blocking read from the graphics card each call. If called
    every frame it stalls the card's pipeline (who calls it, and how often, not traced: guess it is the footprints
    or the wet-sand warning).
15. `Sea/Spray.cs:229-231`, `Sea/WindLines.cs:125-127`, `Life/Fish.cs:106` arrays made on first use or growth only.

The scan reads only the bodies of the frame methods themselves; what they call was not followed, and since
nothing measures garbage (above), the real per-frame figure is unknown.

## Why C+

- For: a repeatable bench that splits main thread from card; every frame method costed (88 of 88); costs kept
  beside every run; an arrival guard for the worst loading hitch; big headroom on the PC; one real regression
  found and won back (B197).
- Against: the rule is blind to a slow slide and to a step that lands outside a batch, and both have happened
  (down about half in a week, a 35% step unexplained and unremarked); stutters are recorded but not judged, and a
  regular one sits in the main view; no memory or garbage measure at all; nothing moving or with other players;
  the target card never measured; the Mac at 26 to 47 fps with no rule.

## What would fix most of it cheaply (not done; for the owner)

- Keep one fixed line in git (a CSV of a named release, such as 0.0.10) and have the nightly compare with it as
  well as with last night, per view, on `gpu_ms` and `main_ms` as well as fps.
- Fail on a frame over 25 ms in the still views (the column is already there).
- Bench 0.0.10's kept build beside today's once to settle whether the 35% step is code or the PC.
