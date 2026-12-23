# #1497: what the long tests really run, against what the picker says they read

**Answer: don't keep a coverage map as Rare did. Fix the picker's three blind spots instead.** The name-following
misses real reaches: every weather long test runs the island maker, the editor's numbers do too, the valley's chemistry
runs its package, and no long class at all runs for a change to Unity's stand-ins. The pass record has the same blind
spots, so the nightly's long step goes on skipping those classes after a change that moves them. The over-picks are
few commits with many minutes: 3,247 minutes in the month, 3,108 of them from 17 commits to broad modules (the
world, play, the land's tow and the night sky) that picked the boats' and the ship's long classes, which never run
those files. A nightly map would cut those minutes but costs a long-set run a night (5 hours on 4 cores here) and
answers nothing the three fixes below don't.

## The question

Rare picks a change's tests from a map of what each test *ran* the night before. Ours picks a round's long classes from
what each class *names* (`tools/check/picked.mjs --long`, `pickLong` in `tools/lib/testprojects.mjs`) and keeps a pass
record by a hash of the same files (`tools/lib/longpass.mjs`'s `inputsOf`). How many game files does each long class run
that the names don't give it (misses), and how many does it get that it never runs (over-picks), and what did the
over-picks cost over the last month's commits to `develop`?

## What was built

All in `core/Experiments/E1497/`, outside the solution; no test, picker or game file changed.

- `run.mjs` runs each long class alone (`dotnet test <project> --no-build -- "NUnit.Where=cat == Long && class == X"`,
  as the picker's own line does), with the island cache (`.cache/islands`) emptied first so an island is made, not read,
  and the runtime's method-load events on (EventPipe, `DOTNET_EnableEventPipe`, the JIT and loader keywords). Each
  class's result is kept in `runs/<Class>.json` as it comes: its tests, seconds and the repository's files whose methods
  ran, with how many methods.
- `Program.cs` (`e1497`) reads the `.nettrace` files and names each method's source file through its assembly's PDB.
- `--start` runs each project with a filter that matches no test (`runs-start/`): what loading NUnit and finding the
  tests runs (the test-case sources of every fixture, the start-up fillers they touch). A file counts as the class's
  when the class ran more of its methods than the start did.
- `compare.mjs` holds each class's files against `pickLong` (a file alone changed, `--as`, as `picked.mjs --as <file>
  --long` does), against the pass record's `inputsOf` and against `long.mjs`'s names, and replays the month's commits
  (`develop`'s first-parent line, 2026-11-22 to 2026-12-22) through the picker. It writes `table.md` (the whole table)
  and `compared.json`.

**Coverage or method loads.** `dotnet-coverage` (the issue's coverage collector) was tried first: EditorNumbersTests took
343 s under it and 106 s with the method-load events, and the three classes measured both ways named the same files
(BirdTests 33, PassageTests 102, EditorNumbersTests 87; `runs-coverage/`). Under the collector the long set would have
taken more than a day here; the method loads took 5 hours.

Measured on this cloud machine (4 cores, Linux, .NET 8.0.428, no Unity), not the PC. Seconds are with the events on and
the island cache cold, so the island maker's classes are slower than a round's.

## What it found

All 96 long classes ran and passed (and the three subclasses below, run by hand), 5.0 hours on 4 cores summed. The
picker gives the 93 classes that run a test 26,818 class-and-game-file pairs; 5,713 of them run. 37 classes run a file
whose change alone would not pick them beyond the stand-ins for Unity; 17 of those reach it for real (below), the rest
only through a start-up filler.

### 1. Misses: a file a class runs whose change alone does not pick it

The whole list is `table.md`, "Misses". Grouped by cause:

- **The weather's long tests and the home lane (11 sky classes and EditorNumbersTests, 36 to 42 files each).**
  `core/Tests.Sky/HomeLaneTests.cs` holds a `[SetUpFixture]` (`HomeLaneHanded`) that runs
  `HomeLaneFilled.Fill()` before any sky test: the nearest great city is found by the island maker (`CityIslands`,
  `IslandShape`, `IslandRecipe`, `WorldSites`, the city kits, `NearestCity`...). Its header says what hangs on it:
  without it `StormTests` counts 303 storms where the game makes 255. No sky class names that file or the island maker,
  so `picked.mjs --as unity/Assets/Boat/Scripts/IslandMaker/CityIslands.cs --long` picks 49 classes and none of the
  weather's. EditorNumbersTests reaches the same files the same way (the storms it asks about).
- **The stand-ins for Unity (`core/UnityMath/`, every class).** A change there picks all 35 projects but "long tests:
  none reads a changed file": not one long class runs.
- **The valley's chemistry (ValleyChemistryTests, 73 files of `packages/com.anweather.chemistry-core/`).** A change
  there picks Tests.Chemistry and Tests.Valleychem, and no long class.
- **The island cache's test (IslandsKeptTests, about 100 game files).** It walks every type of the island maker's
  assembly by reflection (`typeof(IslandsKept).Assembly.GetTypes()`), so it runs the boats' plans, the goals, the
  raising steps; names can't see a reach by reflection.
- **Smaller:** core files the picker reads only by module (`core/Islands/BaysTool.cs`, `PlanExport.cs`, `Png.cs`...)
  for IslandShoreTests, IslandsKeptTests and PlanExportTests; a test file's helper called from another class
  (`BarterTests.cs` by PlayedCrewTests, `WeatherKindTests.cs` by ten sky classes, `GreatStormSeas.cs`); the start-up
  fillers (`PlanFacesFilled`, `HomeLaneFilled`, `SeaDangers`) that run in every class that touches the islands' faces.

The fillers (`Play/PlanFacesFilled.cs` in 14 classes, `MadeIslands/HomeLaneFilled.cs` in 8) run because the core's
stand-in for Unity's start-up call (`core/UnityMath/RuntimeInitialize.cs`) runs every filler when a class first touches
a face. A change to a filler changes what those classes are handed, so they are misses too, but small ones: a filler is
a few lines that hand over an object.

### 2. Classes picked by a name that runs nothing

`GrownExtentTests` and `GrownHomeTests`: the file's long tests are in a subclass (`GrownExtentEverySeedTests`,
`GrownHomeEverySeedTests`, `[Category("Long")]` on the subclass), but the survey knows the file by its first class only.
The picker's line `class == GrownExtentTests` runs no test, and with `--run` the pass record takes "ran clean" as a pass.
`GrownHillPathTests` has the same shape: its base class's long test runs, its subclass `GrownHillPathEverySeedTests`
never does in a round. Run by hand (`run.mjs Sub=Picked`), the three subclasses hold 29 long tests (3, 7 and 19), 175 s here, all passing,
which no round has run. (Three island maker files name four plain classes with no long test beside the long one,
`StreetBedsTests` and the terraces': harmless, the long one is named too.)

### 3. The pass record has the same blind spots

`inputsOf` leaves out the same files for the same classes (`table.md`, "Pass record misses": the weather's 36 to 40,
the chemistry package's 73, IslandsKeptTests' 104). It matters more there: the after-batch run's and the nightly's long
step is `picked.mjs --all --long --run`, which skips a class whose hash passed. After a change to the island maker the
weather's classes keep their hash and are skipped every night until someone runs `--fresh`.

### 4. Over-picks

Of the 26,818 class-and-game-file pairs the picker gives, 21,692 are files the class never runs (81%): the module
map gives a class every file of every module it reaches. Most cost nothing, because most commits change no file of
those modules.

The month replayed (`table.md`, "The month"):

- 1,363 commits on `develop`'s first-parent line; 293 ran everything (see below), 897 of the rest changed a file
  the core still has.
- Long class runs the picker asked for: 12,854; the map of what ran would have asked for 13,026.
- **Over-picked: 3,247 minutes** (the classes' times here), 3.0 minutes a commit on average.
- **Missed: 967 class runs in 110 commits** that the map would have asked for and the picker did not, nearly all the
  weather's 12 classes for a change to the island maker or a city kit (`City/BoneKit.cs` alone 45 commits).

The over-picks are not spread: 40 of the 897 commits that did not run everything over-picked anything, and 17
commits made almost all the minutes. Each changed a file in a module every boat and ship test reaches by the module
map (`World/KeptDoors.cs`, `World/ChanceBook.cs`, `Play/Hurry.cs`, `Play/Cost.cs`, `Land/Tow.cs`, `Sky/NightStars.cs`,
`LandPlan/CliffFrame.cs`, `Boats/MastLightning.cs`, `Boats/Ramming.cs`), and each picked the boats' and the ship's 20-odd
long classes, about 2 to 4 hours of them, none of which runs that file.

Left out: the commits whose files made the picker run everything (299, most for `core/GameModules.props`, which this
replay, with no "before" to compare rows against, reads as everything; a real round compares the rows). They are not
counted as over-picks or misses.

## The verdict: don't keep the map; fix the picker

- **Misses are not none:** they are the picker's own stated blind spot ("a file a test reads by a folder and not by its
  name, and a reach the names miss"), here found: a `[SetUpFixture]` in another file, reflection, a package outside
  `modules.txt`, the stand-ins. Each is a reason to fix the names, not a reason for the map: four fixes cover them.
- **Over-picks are many minutes but few commits:** 3,247 minutes in the month (the classes' times here), 17
  commits for 3,108 of them. A map would have saved those, but the boats' long set would still run for a change to the
  boats, and the long set's cost is the boats' and ship's own sailing.

**What keeping the map would cost:** the long set run once a night with the events on, 5 hours on 4 cores
(`runs/`, summed: 18,054 s), and the island cache cold for it; its reader and comparer take seconds; the map itself is
about 1 MB of JSON a night. It would go stale the moment a class changes, as Rare's did between nights, and would need
the picker to read it as well as the names (a class picked by either).

## What the real tasks would be

1. **The home lane's reach:** the sky's and the editor's long classes read the island maker (the `[SetUpFixture]` in
   `HomeLaneTests.cs` names `HomeLaneFilled`; let the survey follow a `[SetUpFixture]` of the same project into every
   class it runs before), or list it in `tools/work/modules.txt` as the sky's tests' use of the island maker.
2. **The subclasses:** the survey's classes of a test file take every `[Category("Long")]` class, a subclass too, so
   `GrownExtentEverySeedTests`, `GrownHomeEverySeedTests` and `GrownHillPathEverySeedTests` run in a round; and a picked
   class that runs no test is a failure, not a pass.
3. **The stand-ins and the chemistry package:** a change to `core/UnityMath/` runs the whole long set (it runs in every
   class); `packages/com.anweather.chemistry-core/` is read by ValleyChemistryTests.
4. **The pass record:** hash the same widened inputs, so the nightly re-runs what a change moved.
5. **Over-picks, if they are worth it:** the world, play and land modules that every boat and ship test reaches by the
   map; narrowing those uses in `modules.txt` (by file, not module, for the boats' and ship's long classes) would cut the
   17 commits' hours. A small question for the curator; the map is not needed for it.
