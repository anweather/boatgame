# The tools and the checks

**The branches are named in one place (T137, D54):** `lib/branches.mjs` holds the development line (`develop`,
`developTip` `origin/develop`, the default base of `check/picked.mjs`, `work/layers.mjs`, `work/lint.mjs`, the
telemetry and the nightly), `main`, the work branches' prefixes and `branchFor` (a task's `feature/<id>-<name>`, or
`bugfix/<id>-<name>` when its name ends "(found by ...)", or `chore/<id>-<name>` when its issue is labelled `kind:chore`, T142;
`work/backlog.mjs take` and `show` print it, `add --chore` sets the label; for an experiment they also print its prototype line `look/<issue>-<name>`, `lookBranch`, #1542); the lint's
`branch` rule (`work/rules/branchnames.mjs`) fails a retired development line named anywhere but
`docs/work/RULINGS.md` and `docs/design/studies/`.

Every tool is in a folder of `tools/` by what it is for (`tools/README.md`, T76): `work/` the backlog and the
repository's own rules, `make/` building, releasing and the nightly, `check/` the checks a batch runs, `views/` the
pictures and the lists of views, `measure/` the measurers by area, `lib/` what they share. Each says what it does in its
first line, and most with `--help`; a few know none and simply run (`work/cities.mjs`, `doc-paths.mjs`, `tool-paths.mjs`,
`play-names.mjs`, `experiments-board.mjs`, `loop/bot.mjs`, `telemetry/feature-costs.mjs`, a guard's own file): read the first line. Run them from the repo's root (`node tools/<folder>/<name>.mjs`); from `unity/`,
`node ../tools/<folder>/<name>.mjs`. Below, a tool is named by its path inside `tools/`. A tool's path named anywhere
live that is not there fails the tools' tests (`work/tool-paths.mjs`), and so does a doc's path or a Markdown link to a doc
that is not there (`work/doc-paths.mjs`, T77), and so does a game type or member the C# of `measure/` names that the game no longer declares (`work/play-names.mjs`, T149: `hands.mjs` named `Boat.GripLine` after it moved to `BoatGear`; all of `measure/` since T150; a member read through a property is checked only when a property of that name is declared of the type it is named for, as `Boat Boat`, not `BoatHelm Helm`; a string of Python and a whole-line comment are not read). A field, property or method named in quotes for reflection (`typeof(Boat).GetField("x")`) must be declared as that very kind: `pitch` became a property on 2026-12-23 and the `arms` and `fly` guards fell over in the middle. It checks names, not types: `crossing.mjs` passed the canoe `LaunchNow` hands back (`ILandBoat` since the code split) as a `Boat` uncaught, so each measure that boards or steers it casts it, `(Boat)CanoeYard.Instance.LaunchNow()` (T150). The city compendium (`docs/design/cities/`) must hold a folder for every city theme in the code, each
with every file and a `voice.json` that parses and holds every key, its `days` block too, and a `days.md` (`work/cities.mjs`, C34, K31).

## Every tool

The everyday ones, in the order a task uses them. Which to run for a change
is the backlog's "checks, in layers" (`docs/work/how-we-work.md`); the times are
from there.

| Tool | What it proves | Takes |
|---|---|---|
| `work/lint.mjs` | no comment on a new or changed line, no direct read of Unity's time or the real clock (`game-clock.md`; `DateTime` and `DateTimeOffset` too, and inside a `$"..."` string's holes: `rules/csharp.mjs` `scanned` keeps a hole's code and blanks only the text around it, which the comment and print rules read too), no `TestContext.WriteLine(` in a test, nothing that touches Unity in a MonoBehaviour's or ScriptableObject's field initializer (T33: it leaves the component's other fields empty), one writing class for each shader global (T56, D20: `work/rules/globals.mjs`; `_CloudsFromPass`, `_CloudStepScale` and `_FlashColor`, two writers each, warn until their task), the far field's rules (F02, F05, F06, D20: `work/rules/far.mjs`: `unity_FogColor` read only in `Air.hlsl`, the world's drop written once, no screen read in far or sky shaders, the sea's own listed by function; T62: the screen reads in a shader both near and far, which run on far pixels too, at most `MostFarPixelReads`, 0 since F07: the sea's screen reads are only in its near water's include, `SeaNear.hlsl`, and a screen read anywhere else in the sea's files fails), no new reach across the module map, nor a known one used more times than its line holds (R01, R20, D22: `work/rules/modules.mjs`; the old ones in `work/modules-known.txt` with their uses, the curator's, their count printed; one used fewer times is a note), the base and the faces holding only their listed files under a limit of lines, nothing in the base that only one or two modules use and nothing kept in a face but what is handed in (#1788: `work/rules/bases.mjs`, the list `work/bases.txt`, the curator's), `Sea.Instance` and `Sky.Instance` named only in their roots, `Sea/SeaInScene.cs` and `Sky/SkyInScene.cs` (R27: `work/rules/handed.mjs`, any line), a great city's id checked only in the catalog (`Scripts/CityKinds/CityKinds.cs`) and its own kit (C102: `work/rules/cityids.mjs`, an error since C103), and a city's kit reached by its type (a type of a kit's own files or a look in its name) outside the catalog, its kit and the kits' folder no more than `work/cityids-known.txt` lists a file (C103; the curator's, only shrinking; `--cityids-known` writes it); no retired development line named outside the history (T137, D54: `work/rules/branchnames.mjs`, any line), no assembly reference whose types nothing in the referencing assembly names (M01: `work/rules/references.mjs`; the old ones in `work/references-known.txt`, the curator's, only shrinking; `--references-known` writes it), the command line read only by `World/CommandLine.cs`, whose table lists every switch the game's code reads with its owner, default and experiment's issue (R43: `work/rules/switches.mjs`, any line; a switch read and not listed, or listed and read by nothing, fails), no module's share in the plain-C# core below its kept number (R47: `work/core-share.mjs`, `work/core-share.txt`), a shader's own shadow pass biased by `_LightDirection` that does not also cast for a point light (`_CASTING_PUNCTUAL_LIGHT_SHADOW`, `_LightPosition`; X42: `work/rules/shadowcasters.mjs`); the structure rules (#1542, `work/rules/structure.mjs`, its settings as data in `work/structure.txt`: a switch's value read by a copy of the reader, a class named by an experiment's switch not plain or with no test in its module's `core/Tests.<Module>`, a shader include over 800 lines or grown over 10% since the base, a shader line over 200 characters, one look's names inside another look's branch), an error unless `work/structure-known.txt` lists it (today's, the curator's, only shrinking; `--structure-known` writes it), and what each prototype owes (`work/prototypes.txt`: a switch with an experiment's issue has a line or is listed in `work/prototypes-known.txt`; an owed one stays in the table with its issue, off by default). **On a `look/` branch it runs in prototype mode by itself** (its first line says so; `--prototype`, `--full` force a mode; `GITHUB_HEAD_REF` on a pull request): the structure rules are counted warnings, all else stays an error, and the branch's changed files are listed as a plain half with tests, a plain half with no test or Unity-only (`docs/work/prototype-mode.md`); ends "no errors" | seconds |
| `work/cities.mjs` | the city compendium (`docs/design/cities/`, C34) holds a folder for every city theme in `CityThemes.cs` (named by its kit id), every file of `_template/` in each, and a `voice.json` that parses with every key (its `murmur` block's numbers too, K32); its test `work/cities.test.mjs` runs with the tools' tests | a second |
| `work/voices.mjs [--check]` | writes the talk's voices (`unity/Assets/Boat/Scripts/Talk/CityVoices.cs`, and `PeopleLines.cs`, what each of home's and the first landfall's people says, #1567; D50, and each city's murmur, K32) from the compendium's `voice.json` files; `--check` fails when the file is not what the compendium writes | a second |
| `work/layers.mjs [base]` | which layers (near, middle, far, sky, shared; `tools/work/layers.txt`, T56, D20) the branch's changes touch since base, and the checks each needs; a file under `unity/Assets/Boat/` in no row fails it; `--all` every script and shader with its layer, `--tasks 10` the last ten task commits | seconds |
| `work/core-share.mjs [--write]` | each module's share of the game's C# (outside tests and Editor folders, by `work/modules.txt`'s module of each file) that the plain-C# core compiles (`core/World/World.csproj`), against `work/core-share.txt`, the kept shares, which may only rise (R47): the lint fails a module whose share falls below its number; `--write` keeps a rise | seconds |
| `see.mjs [<what>]` | **the one door to seeing or hearing the game with no Unity**: with no word every way there is, a line each; with one (`rule`, `town`, `sky`, `sea`, `waves`, `island`, `building`, `pictures`, `sound`, `boat`, `world`, or a place's or rule's own name) the right tool opened, and what it cannot show; `--dry` only says which | as the tool |
| `make/new-rule.mjs <Name> --in <Module> ["what one should see"]` | a new behaviour laid out: the rule, its test, the thin component, their rows, and its page opened (`rule-page/serve.mjs <Name>` opens it again): the file saved is on the page with everything where it was, Keep writes a slider's number into the file; `--no-page`, `--shown-in <Module>` for the component | 5 s to the page; 0.2 s a save |
| `crossing/crossing.mjs [file ...] [--add] [--whole]` | the plain files that run in the browser (`crossing/crosses.txt`), each turned by `walk-code/Turner` and asked what .NET is asked, the answers the same to the bit (within a ten-thousandth where a sine is in it); all are turned at once (`walk-code/Turner/Still.cs`), so what they share is read one time; with files, those, and the line that stops one; `--add` puts one on the list; `--whole` tries every plain file and writes the lists afresh. A new plain file goes on `crosses.txt`, or on `crossing/cannot.txt` with its reason; `not-yet.txt` is what was there before and only shrinks | a file 8 s, a minute more when the core must be built; the list 3 min and 3 GB (1,370 files); `--whole` 3 to 4 min |
| `crossing/still.mjs` | asked by the lint: does a listed file that this change touches, or that asks for something it touches, still run in the browser; if not, its name and the line that stops it | 5 s; 45 s when something is refused that was not before |
| `work/browser-first.mjs [--write]` | how much of each module builds without Unity and how much runs in the browser, and the twenty components that decide the most, by how much and how often they change; `work/browser-first.txt` holds each module's share, which may not fall (the lint) | seconds |
| `work/health.mjs [--check] [--write <name>] [--accept <why>] [--replay <day>]` | the health of the modules (#1789, `work/rules/health.mjs`): each one's score from 1 to 10 and what costs it most. The lint holds it at every commit against `work/health-known.txt` (reaches into other modules' single objects and changing statics by pair, a module newly used, the base's lines, the score, how a new module begins); `work/merge.mjs` keeps it after a merge with a line in `work/health-scores.txt`. A branch never writes the two files. `--accept` is the curator's; `--replay 2026-12-16` plays the merges since again (45 s) |
| `work/health.mjs --slow [<kind> ...] [--alone] [--json <file>]` | the slow mode of health (#1789, `work/health-slow.mjs`, `check/unity-compile/Health.cs`), a minute or two with no Unity Editor and no graphics card (the first time it fetches what `check/unity-compile.mjs` does): what only the compiler and git's history know, the ten findings that matter most first (files that change together though nothing joins them, circles of types, classes with several jobs, copied code, methods hard to follow by how often they change, what is made or looked up every frame, what is thrown away at least once a second (`litter`), shader numbers read across modules, dead switches, tests that assert nothing), beside the full lint and `inside.mjs --check`. A kind named lists all of it. It fails when `jobs`, `garbage`, `litter`, `lookups` or `silent` is over `work/health-slow.txt`. `litter` (`check/unity-compile/Litter.cs`) walks from every Update, LateUpdate, FixedUpdate and render pass through all they call and lists each new list, array, string, closure, boxed value, `foreach` over an interface and LINQ call, how often times how much; what is made once, on a timer or by a worker is weighed down or left out by its guard's look: a rule of thumb, so a finding is to be looked at, and `core/Islands litter` counts the real bytes |
| `measure/play/stops.mjs [folder] [--before <Boat.exe>] [--after <Boat.exe>] [--over 25] [-- <switches>]` | every picture over 25 ms while a scripted player walks the Valley Island's meadow and the castle town in the seed's own weather, with what the game was doing in it (`FRAME SLOW`), and how many and the longest a place; `dotnet run --project core/Islands -c Release -- stops` and `core/Experiments/NoStops` time the plain rules without Unity | about 12 min a build |
| `measure/litter.mjs [folder] [--before <Boat.exe>] [--after <Boat.exe>] [-- <switches>]` | the litter a second, the sweeps a minute and the longest frame at home by day, in the great city nearest home, in the castle town and on the open sea, one line, two builds side by side (`Measure/LitterTold.cs`, `land/tries/litter.isle.txt`; a build from before 2026-12-30 needs that file and `PlaySaid.cs` put in). Takes the graphics lock | some minutes a build |
| `measure/held.mjs [folder] [--before <Boat.exe>] [--after <Boat.exe>] [-- <switches>]` | what a development build holds at home, the near village, the castle town, the vastest worn island and home again: C# in use and set aside, Unity in all, the driver, pictures, meshes, shaders, sounds and what is held twice, two builds side by side (`land/tries/held.isle.txt`; the largest of each kind by name in the folder's `try.isle.memory.txt`). Takes the graphics lock | up to 20 min a build |
| `core/Islands island-sums <key,home,valley,castle> [rounds] [-all-new]`, `island-sums later <key,home>` | what making an island costs by step, in the plain sums `StartsQuicklyTests` counts in; `later`: what fine rock near the eye waits for once one has arrived (#1827, `docs/research/speed/islands-made-faster/`) |
| `core/Islands litter [home] [city] [castle] [sea]` | the same four places' plain code alone, without Unity: the bytes it really throws away in a minute, a row a part, the old ways beside the new; under 100 KB/s each | half a minute to 4 min |
| `work/rules/deciding-replay.mjs [commits]` | what the lint's `deciding` rule (new numbers, sums and choices in a component) would have said of the last commits: run it after changing `work/rules/deciding.mjs`, and before `Fails` there is made true | 10 s |
| `work/inside.mjs [module or folder ...] [--fast] [--all] [--free <file>] [--json]` | the inside of the modules (#1699, `work/rules/inside.mjs`): a line a module of its files over 400 lines, methods over 60 lines or four levels deep, statics that can change, names said nowhere else and what nobody uses; a module or a folder named (`sea`, `Net/Runs/`) lists which, the worst first (how often its file changed in the last 600 commits times its lines). What nobody uses is found by Unity's own compiler (`check/unity-compile/Unused.cs`): it walks from what Unity, a scene, an attribute, a test or a tool names, and says a member it never reaches, a parameter never read, a default no caller gives, a value set and never read, and (not counted) what the tests alone use; `--fast` leaves that out. The numbers are kept in `tools/work/inside-known.txt` and may only fall: the lint fails a module over its line and warns of a new one in a changed file; `--check` holds the compiler's number too, `--write` lowers the file and never raises it. An `unused` is a finding to look at, not proof: reflection by a made-up name is not seen |
| `work/modules.mjs [base]` | the module map (R01, D22; `tools/work/modules.txt`): module by module what each uses and what uses it, the cycles, the twenty worst reaches by count and by cost (commits touching both ends, from git), the module pairs by cost, the functions most tasks edit, the values with several writers, and what the method does not see; with a base, the modules (and layers) the branch touches; `--reaches <from> [to]` every reach out of a module, `--known` the list `work/modules-known.txt` holds (the curator's); `--assemblies <plan>` a plan of assemblies over the map (T118, `work/rules/assembly-plan.mjs`): each one's files, references, upward crossings, files to move, packages and what recompiles with it, `--crossings <assembly>` or `moves` and `--into <assembly>` the lines behind them (`docs/design/studies/T118/`). The write-up of 2026-11-22: `docs/design/studies/modules-2026-11-22.md` | seconds |
| `work/rounds.mjs [branch] [--base <c>] [--most 30] [--log <file>]`, `--checks` | a prototype line's rounds (#1542, commits `#<issue> round <n>`): each round's minutes since the one before, the median, a round over 30 minutes or a median doubled against the first five flagged; with the step log (`unity/Builds/steps.log`, `lib/steps.mjs`: a line a run of `make/compile.mjs`, `make/build.mjs`, `views/views.mjs`, `views/sky.mjs`, `views/shots.mjs`, `check/golden.mjs`, `check/tests.mjs`, `check/tour.mjs`, `check/guards.mjs` and each of `work/merge.mjs`'s gates; `BOAT_STEPS_LOG` names another file, `off` none) each round split into build, measure and learn and the time by tool; `--checks` the merge's checks, how many need Unity, seconds each (`docs/work/prototype-mode.md`) | a second |
| `work/prototypes.mjs list\|daily` | what the prototypes owe (#1542, `work/prototypes.txt`): `list` the lines as "prototypes in this release, off by default" (`make/release.mjs` prints them), `daily` the daily report's two lines: the prototypes owed and the oldest's age, and the merge's checks that need Unity and those that do not, with seconds from the step log | a second |
| `make/compile.mjs [build]` | the Editor takes in changed files and compiles: C# errors, then "compiled"; `build` also rebuilds the scene | 1 to 2 min with the tests |
| `make/quick-shaders.mjs on\|off` | every shader by Unity's newer compiler, for a build one only tries on a Mac (`unity/docs/shader-compilers.md`): never committed, never timed | the build 6 to 8 min, not 45 to 60 |
| `make/compile-offline.mjs [--tests \| --build] [--only Boat.Land] [--library <a clone's unity folder>] [--gently]` | this clone's or worktree's C# compiled with no Editor, by the calls Unity left in a Library on this machine (its own compiler, options and references): the errors as Unity gives them; `--build` as the built game compiles it. No shaders, scenes or imports: a branch is compiled by it before it takes an Editor | 11 s, 1 s after a small change |
| `check/tests.mjs [--quiet] [--all] [--only A,B]` | the EditMode tests (`tools/check/tests.cs`) only Unity can run (below, T21): a line a test, then "all passed"; exits 1 on a failure | under a minute on the PC; `--all` about 13 min |
| `dotnet test core` | the weather's and the sea's numbers without Unity (below), a test project a module side by side (T104, `docs/work/test-projects.md`); the long ones with `--settings core/Tests/long.runsettings` | 2.5 min on 4 cores (T104; 6.9 as one project); the long ones about 28 min on the Mac |
| `dotnet format core/Boat.Core.sln --verify-no-changes --severity error` | the C# format gate (T152; the user, 2026-12-06, "Check at error level"): whitespace and errors only; the analyzers' warnings (IDE0005, IDE1006, CA2255) stay warnings | about a minute |
| `check/test-projects.mjs --check\|--write\|--table` | the core's test projects (T104): `core/GameModules.props` fresh (`--write` makes it again), a test file a project (`core/Tests.props`), each project compiling the modules its files use, one the module map does not allow with its `Why`; an integration project (`core/Tests.Integration.<Area>`, T141) any module, each of its test files' rows with its `Why`; `--table` each project's modules beyond the map with the reasons | seconds |
| `check/picked.mjs [base] [--run] [--long] [--all] [--smoke] [--again <old>] [--as <paths>]` | the core's picked set (T97, T105): the test projects (a project a module, T104) the change since base runs, read from the projects' own module rows, why, and the `dotnet test` line (a solution filter of them in `core/obj/`); `--run` runs it side by side (and the tools' tests when tools or docs changed); a file in no module runs the whole set; a stop (`work/test-modules.txt`, the curator's, none set) sends a project to its smoke tests (`[Category("Smoke")]`, a few quick ones a project); `--smoke` the smoke of every project not picked; `--again <old tip>` after a rebase only the projects both the change and the commits that came in pick; `--as` as if those paths changed; `--long` the long tests that read a changed file (T122, #1659, `lib/longreads.mjs`; `docs/work/how-we-work.md`, "Which long tests a round runs"), a picked class that runs no test failing the round, `--all` everything (with `--long` the whole long set); with `--long` a class whose inputs' hash already passed on this machine is skipped and named, `--run` records each class's result, `--fresh` reads no record (T128, the **pass record**, `.cache/long-passed.json`, `lib/longpass.mjs`). Enough for a task's own proof; a batch, the after-batch run, the nightly and a release run the whole set (`docs/work/how-we-work.md`, "Without Unity"). `--check` every file a project compiles selects that project, and the projects' own check; `--stops <run>/*.trx` the stops one could set with the seconds each cuts; `check/picked-replay.mjs <folder> <commits>` takes each commit's code back out, runs the whole set and says whether the picked projects hold every class that failed | seconds to print; the run as its projects (`docs/work/test-projects.md`) |
| `check/long.mjs [base] [--words a,b] [--as <paths>] [--run\|--check]` | the long tests that name a change (T180, `lib/longnamed.mjs`): the `[Category("Long")]` classes whose file changed or whose text names a changed C# file's name (`Fog.cs`: `FogTests`) or a word given; `--run` runs them a project at a time and says how many ran, recording a pass for the commit (`.cache/long-named.json`, a clean tree only); `--check` exits 1 when one has not passed on this commit. A plain `dotnet test` of a core project ends with a line naming the long tests it left out by class (`core/LongSkipped.cs`), and `picked.mjs --run` with those that name the change | seconds to print; the run as its tests |
| `check/slow.mjs [base] [--plan] [--week] [--all] [--only <classes>] [--first-red] [--fresh]` | the slow checks by one command (#625): every long test class whose answer can be another since it last passed here, run side by side, a process a part, on all cores, what was red or has found faults first; ends with one page of what is red (`.cache/slow/page.md`, written anew after each part, so it can be read while it runs). It goes by what each class **ran** when it last passed (`lib/longran.mjs`; `core/WhatRan.cs` listens to the runtime), not by what it could reach; of the classes that never passed on this machine, those that read a file changed since base. `--week` also what has not passed for a week: run it once a week at least, it is the net under the picking. `--plan` says what would run and how long; `--keep-times` writes the times to `check/slow-times.txt`, which cuts the classes into parts. What it could hide: `docs/work/reviews/slow-checks/README.md` | minutes to an hour by the change |
| `check/unity-compile.mjs [--shaders [name,...]] [--sets <n>] [--older-only [--entry <name>] [--words <A+B>]]` | the game's Unity code compiled on a machine with no Unity (`check/unity-compile/`): every assembly for the Editor, a Windows and a Mac player by Unity's own compiler and assemblies, the packages of `packages-lock.json` and the game's analyzers; the `.meta` files (missing, copied); errors as `path:line`, "only" after an error naming the machines that have it; ends "all N assemblies compile". `--shaders`: then every pass of every `.shader` and `.compute`, for D3D11 and through SPIR-V for Metal, in each keyword set the pipeline's asset, a material or the C# can turn on (a pass with more than `--sets`, 64, in few that hold every pair); the ten slowest are listed with their seconds and one over 77 s is an error. On Windows each is compiled again by the older compiler Unity itself uses (`d3dcompiler_47.dll`, part of Windows), with Windows' words and with the Mac's (it stands before Metal too, but for a shader with `#pragma use_dxc metal`, whose Mac words it is not asked), the only one that shows how long Unity will take and what it refuses (X8000, X3524), given up after 10 minutes. Sixteen at once take some six times as long as one alone, so of each pass that broke the limit the slowest form is timed again by itself at the end, and that is what counts. `--older-only` asks that one alone, on Linux too, under Wine (`apt-get install -y wine64 gcc-mingw-w64-x86-64-win32 unzip`), where minutes are usual and only a refusal is an error; `--entry Trace --words SKY_ALL+SKY_FLASH` one form at a time. So before a push that changes the sky: `node tools/check/unity-compile.mjs --shaders CloudPass --older-only --entry Trace --words SKY_ALL`, the same for `Line`, and `Sky.shader`'s `Frag`. On Linux it fetches once what it reads of Unity's Editor (some 300 MB, blocks named by version in `check/unity-compile/unity-blocks.txt`; a new version is read whole once and prints its line) into `.cache/unity-compile`, never committed or passed on; on Windows and a Mac it uses the installed Editor (`UNITY_EDITOR` names another). It does not know what only running Unity can: scenes, prefabs, serialized fields, imports, Netcode's and Burst's own steps, and, but on Windows, how long Unity's older compiler takes and what it alone refuses (an `[unroll]` with no end, a texture read by its slope in a loop of unknown length, more than 16 samplers) | first run 1.5 min, with shaders 3 min on 4 cores; after a change inside a method 2 s, the worst (a public name of `Boat.World`) 30 s |
| `check/first-met.mjs [--scene <file>] [--on Windows\|Mac] [--all]` | the shaders' forms a scene can ask for that no recording kept with the build holds, without Unity, listed ones their shader has no more, and a recording made without a word the game has on all the time (exit 1 for these two): `../unity/docs/first-met.md` | seconds |
| `check/faults.mjs [--only <text,...>] [--all] [--at <clone>] [--minutes <n>] [--out <file.md>]` | the planted faults (T97, T139): plants each one-line fault of `check/faults.txt` alone (`<file> \| <text> \| <text planted in its place>`, the text there exactly once), runs the test projects a change to its file picks (`check/picked.mjs`'s pick; `--all` the whole plain set) and names the tests that fail on it and passed before it was planted; a ratchet: it exits 1 when a fault is caught by no test, cannot be planted or does not build, so a listed fault never becomes uncaught (a new one is a line in the list, with the test that catches it). Every file is put back, interrupted too; `--at` plants in another clone (a worktree of `origin/develop`: what its own tests caught). **Run with the nightly:** its `core` step, each night and after a batch, runs it after the core's plain set (its `faults.md` in the report folder; a failure is the check `planted faults`, bisected as the others) | about 10 min for the eight |
| `make/chemistry.mjs sync <the 5e clone> <tag>`, `check` | the spell chemistry's piece (D41, `../packages/com.anweather.chemistry-core/README.md`): `sync` takes the 5e game's chemistry core at a tag, read only, and makes the game's rules (`unity/Assets/StreamingAssets/Chemistry`) again from its rules with the game's own; `check` (the lint runs it) fails on any change to the piece no sync made, and on rules that are not the tag's with only the game's own | seconds |
| `make/valley-isle.mjs sync <the 5e clone> <tag> [--made <folder>]`, `check` | the valley isle's file (I20, `../unity/docs/islands-and-land.md`): `sync` makes it with the 5e game's own tool at the tag (or takes a folder it made, `--made`) and copies it into `unity/Assets/StreamingAssets/ValleyIsle` only when its bytes and SHA-256 are the tag's manifest's, else refuses and copies nothing; `check` (the lint runs it) fails a copy that is not as synced | about 20 s; `check` a second |
| `make/by-hand.py <pictures> <maps> <out>` | the sheets of the three hand-shaped islands the story could end on (#1625, `../docs/design/studies/new-home/by-hand/README.md`): the views `core/Experiments/E1625/pictures.mjs` draws through `sea-bench --land`, and `e1625 above`'s maps lettered |
| `make/coming-home.py <pictures> <out.jpg>` | the Evening Door's sheet of coming home (#1625, `../docs/design/studies/evening-door/README.md`), from `pictures.mjs --only coming` |
| `make/door-in-rock.py <pictures> <out>` | the Evening Door before and in broken rock (#1660, `../docs/design/studies/evening-door/rock/README.md`), from `pictures.mjs --only coming --rock <folder>` |
| `make/fall-sheets.py <before> <now> <out>` | the Evening Door's fall before and now (#1707, `../docs/design/studies/evening-door/fall/README.md`), from `pictures.mjs --only coming:fallbeach,...` |
| `make/fire-bake.mjs [torch\|bonfire\|meadow\|ship ...] [--preview] [--no-sheets]` | the baked fire (X37, X41, `../unity/Assets/Boat/Scripts/Look/CLAUDE.md`): builds `core/FireBake` and bakes each fire recipe's seeded flow into its 8x8 flipbook and motion sheets in `unity/Assets/Resources/Fire/` (`Fire <name>.png`, `Fire <name> motion.png`, each `.meta` rewritten, 4096 for the torch's and the bonfire's 512 px frames); `--preview` pictures each by the game's fire ramp (`Fire/FireHeat`) as the flipbook's shader colours it, clipped onto black, in `unity/Builds/pictures/X37/` and films it (GIF, MP4) when ffmpeg is on the path; `docs/backlog/pictures/X41/measure.py <film folder> <loop s> [cards]` measures a film's colour and change | about 5 minutes |
| `sound/sound.mjs render [folder]`, `numbers <wav>`, `compare [list] [--refs <dir>] [--out <dir>]` | the game's sounds with no Unity (T179): `render` builds `core/SoundRender` and writes every sound the code holds as a WAV at named settings (the game's own recipes and levels, `Sound/SeaRecipes`, `DeedRecipes`, `WorldRecipes`, `AskedRecipes`, `Sky/ThunderSound`) into `unity/Builds/sound/T179/ours/` with `ours.tsv`; `numbers` a WAV's loudness, brightness, bands, start and fade, swing, rhythm, how it repeats itself and how its halves differ (`sound/picture.py`, Python with numpy, scipy, matplotlib and soundfile: `SOUND_PYTHON`, or a venv `sound-venv` beside the clone; its test skips without it); `compare` a sheet a sound (ours above, the real recordings below on the same scales), `numbers.json` and `listen.html` from `docs/research/sound/first-look.json` and the recordings in `../sound-refs/wav/` (never in the repository) | about 1 min to render; a few seconds a sheet |
| `node --test "tools/**/*.test.mjs"` | the tools' own tests; no Unity | seconds |
| `check/sailing.mjs [trip] [calm] [swell] [way]` | sailing without Unity: the first crossing, a calm's coasting, the swell's feel and way, beside the Unity run's (below, "Without Unity"); `cross` the forest island's crossings, each home leg setting off when its out leg ends, the sea blended between 10 s knots as play blends it (B155, about 25 min on the Mac); `course` the ship with the wheel held at its balance, her heading's drift under each set of sails and lying in a swell, and her turn hard over (B269, B270, about 10 min on 16 cores); `oars` the ship rowed (B273, about 2 min); `weather` the ship in heavy weather (B277, about 8 min); `limit` the ship's speed limit (B278, about 2 min); `lean` the ship's lean and her ports (B280, about 3 min), `weather today` the ship as before B280; `seas` every boat let go heeled 15 degrees in still water and lying three minutes in each sea, `seas old` with the water as before B284 (B284, about 2 min); `reach` every boat 40 to 180 degrees off a fresh wind, its speed, slide and way to windward (B285, about 4 min); `cone` the village canoe and the ship streaming a sea anchor or letting the stone go in deep water in a strong sea, a gale and a great storm (B287, about 3 min); `table` which boat lives in which sea (B288, about 6 min); `hull` the ship's speeds, turn and rowing into the wind with the wind on her hull always, and left in a great storm for 12 minutes four ways (B307, about 25 min); `speeds` every boat 40 to 180 degrees off a fresh wind and each oared boat rowed straight into a calm and a fresh wind (B362, about 2 min on 16 cores); `plans` the ship at her plan's three courses held and from her wheel, and her turn hard over (B362, about 15 min); `wheel` the ship rowed straight into a fresh wind held by the helm, a second player at the wheel, the oars alone or nobody, and turned from a standstill by the oars and the wheel (B343, B349); one leg alone: `dotnet core/Sailing/bin/Release/net8.0/sailing.dll leg <seed> <out\|home> <sailed\|paddled\|raft> [<world s>]` | about 1.5 min on 4 cores |
| `dotnet run --project core/Islands -c Release -- valley-places\|census\|horizon\|chart\|dials\|gorge\|views\|spectacle\|ground\|loop\|nature\|legend\|sheet\|world\|atlas\|cities\|regions\|city\|citytable\|streets\|workplaces\|towns\|themes\|buildings\|closeup\|lineup\|biome\|mouth\|asks\|pace\|faults\|talk\|people\|winds\|currents [seed] [out.png] [count] [world]`, `-- lanes <folder> [seed]` | the island maker and the goals without Unity (D26, D25): `lanes` the sea lanes' ways drawn, each one's length, turns and ships, and how often a raft meets one (#1558), `census` how many islands the world holds and could, `sheet` islands drawn from above into a PNG (one of each biome, or with `world` the squares nearest home), `world` the whole map a dot an island with the great sites, the five cities and their sea lanes, `cities` the five city islands, `legend shadow\|dinosaurs\|unicorn <folder> [seed]` the three creatures of legend's sheets and `legend table\|isles <from> <to>` where each seed has them (K43 to K45), `regions <seed>` the five cities' themes and names and every settlement's city, distance share and traits (C30), `city <seed> <1..5 or a theme>` one city's plan (its buildings by type, zones, roads by rank, what gave to fit the houses, the works absent, furniture, signs, cost) drawn from above in characters, `citytable [seed:which ...]` the cities' table of houses wanted and laid, works, road by rank and plots by zone (C32; seed 1's five and one of each other theme by default), `streets [seed:which ...]` the same cities' streets as one network: pieces not joined and the homes on them, the middle walk between two doors over the straight line, the walks within 1.5, unnamed streets a home fronts, houses and poor houses laid of wanted, the joins and cross lanes laid, and the plan's cost (C35), `workplaces [seed:which ...]` the same cities' street-corner signs, workplaces, quay landings, workshops, the share who work at their own door, the hours walked a person a day and the middle walk (C37), `towns <seed> <1..5 or a theme>` a town of each trait level (near, middle, edge) after one city laid as a plan with its buildings and their recipes, and its picture (C32), `themes <from> <to>` each seed's five cities and themes, `mouth` a cave mouth's cut and collar on a 2 m grid, `closeup` great sites with their streets, ramps, terraces and fields close up, `lineup` islands of every size at one scale, `biome <id>` ten islands of one biome, `dials` the horizon under lower islands, haze and sparser seas at 2,000, 1,000 and 600 km; `gorge` three gorges from above and in section, with the lines of sight from the bridge (D35); `views [seed] [out.png]` nine islands' sights, lookouts and lines of sight from above, and `views <seed> counts <n>` the rules' numbers over n islands (D36); `spectacle [seed] [folder]` mock-ups of views from their lookouts (`Spectacle.cs`: rays marched over the ground, the forest's canopy, the sea and the sky at the sight's hour, the sight sketched in), which the chart also draws for every gorge and about one island in sixteen (ringed white); `nature [seed] [folder]` every biome's plants, stone and animals for the field guide (`tools/nature/out/nature.json`, not in git; serve `tools/nature/` with it beside the page; D37); `loop [seed] [folder]` the world for the loop prototype (`tools/loop/out/loop.json`, not in git: every island with its goods, sites, views, anchorage and coast; P6, about 50 s); `ground [seed] exact|tiles|error [passes]` a city island's ground read on the ground mesh's grid exactly or from `MadeGround`'s tiles, and how far the tiles are from exact between the grid's points (time the first two with `time`); `chart [seed] [start\|crossing\|ten\|whole\|all] [folder] [made\|squares]` the crew's chart after a scripted voyage as PNGs, with each stage's span, redraws, saved size and cost (H10, `../unity/Assets/Boat/Scripts/Chart/CLAUDE.md`, about 2 min); `horizon` how many islands a crew sees from the deck, the crow's nest and a hilltop, today's squares against the seascapes, on 2,000 and 600 km worlds (D33); `atlas [seed] [folder] [squares]` the whole world (the seascapes, or today's squares) for the HTML chart in `tools/atlas/` (D32; into `tools/atlas/out/`, not in git; serve the folder and open `index.html`, about 50 s), `asks` home's board for some days, `pace` ten of home's asks of different kinds and one past the canoe's reach with their deadlines in minutes of play and their pay (K17), `faults` why recipes fail the landing check; `winds [seed] [folder] [--speeds <file>]` and `currents [seed] [folder]` the W14, W15 and W16 passages (`core/World/PassageStudy.cs`, `WindBelts`, `SeaCurrents`, the currents in play since W18): the passages to the four nearest cities by raft and ship in the wind before W16 (no belts, breezes 3 km out) and in the wind in play (the belts), or with the proposed currents, tables and charts (`docs/design/studies/W14/`, `W15/`, `W16/`; give the folder, or it writes over the study's charts; about 8 and 6 minutes); `buildings <city|all> [folder]` (C31; a kit's id, a biome or a city theme's id) each great city's building types and furniture drawn from their kit recipes into `buildings-<city>.svg`, with their tables and a whole city's cost; `talk <seed> [folder]` (D50) ten people met in the seed's chalk city and its giant's city (the givers of the board's asks, K32), what each says at greeting, where they live, asked the way to the market, offering their ask, paid, of the weather, the way to the nearest settlement and what they heard, side by side, why they ask and the greeting's murmur, and a scene of two players met by one, opened and closed by a wave, the words read by one and the murmur heard by both (into `<folder>/walk-seed<seed>.md`, `docs/design/studies/talk-D50/` by default); `water <folder> [trial\|springs]` (#1593) the twenty islands of experiments #1119 and #1316 settled, a line each (its hill lakes, watercourses, spring, the flood's cost) and drawn from above into `water.png`, lakes blue, lips red, the spring cyan (about 40 s); `people <seed> [folder] [theme]` (K31) the seed's chalk city's (or the theme's) people and their days on its calmest day, with its stock after four days alone: one household's day hour by hour with reasons, the people in each zone at dawn, noon, dusk and midnight, the market's crowd dry and in rain, three asks from people's needs, the fishers at a storm's first sign, the walking at a stroll and who works at their door, and the costs (into `<folder>/day-seed<seed>.md`, `docs/design/studies/people-K31/` by default) | about 30 s each |
| `core/Islands big-islands list [seed]\|cost <key\|class\|vastest> [seed] [held]` | the islands over 600 m by where they lie; one island made as the game makes it, seconds and megabytes a step, then once raised and with the eye at its landing (#1727), `held` what holds them. The file asks nothing of .NET 8 alone, so a small `netstandard2.1` exe over the core's sources runs it under Mono, which is what Unity's numbers follow | 10 to 60 s an island |
| `node tools/loop/bot.mjs [--hours 60] [--crews 8]` | the loop prototype's pacing (P6, E1; `docs/design/PROTOTYPES.md`): crews played by the computer on `tools/loop/rules.js` over the island maker's world, coins an hour by ask kind, hours of play to the canoe and the ship, where the time goes; `tools/loop/index.html` plays the same rules by hand (serve the folder with `out/loop.json`) | seconds |
| `python tools/measure/boats/ship-plan.py [out.png]` | the ship's plan drawn from `ShipPlan`'s numbers: side, top, midships and each level (B260; into `unity/Builds/pictures/B260/ship-plan.png` by default) | seconds |
| `python tools/measure/boats/ship-plan.py parts [out.png]` | the ship drawn from her parts (`ShipParts`, `sailing.dll parts`): from starboard, the starboard bow and the starboard quarter, in the kit's colours (B268; into `unity/Builds/pictures/B268/ship-parts.png` by default) | seconds |
| `measure/sea/crossing-sea.mjs [--leg 2700]` | the crossing's wind and waves in play and in the core side by side (T28; below) | about 2 min |
| `sky-bench/bench.mjs draw\|compare\|names` | the sky's pictures without Unity (#1547): `Sky.shader`, `SkyTable.shader`, `CloudPass.shader` and `ToneCurve.shader` as they stand, compiled by dxc to SPIR-V and drawn on Mesa's software Vulkan driver, the inputs from the core's plain code (`sky-bench/Inputs/`) or from a running game's dump (`sky-bench/dumper/dump.mjs`); `compare` sets a picture beside a golden view by `check/golden.py`'s sums; setting up a machine and what it can and cannot judge: `sky-bench/README.md`, the answer `../docs/research/sky-bench/README.md` | about 20 s a picture |
| `dark-bench/hollow.mjs <hollow.town> <folder>`, `dark-bench/cost.mjs` | dark places without Unity (`-dark-places`, `-hollow`): the city in the cave from its kept file at 24 eyes, by the game's rock, kit, still water and beam, with each eye's triangles and draws; what a pixel costs with the dark in it, and whether out of doors the shaders are unchanged to the byte: `dark-bench/README.md` | 1 minute; 10 s |
| `deep-bench/bench.mjs <the-deep.town> <folder> [--eyes 3,9] [--hour 12] [--fine 2]` | the city under the sea by the game's own shaders without Unity, at its ten eyes, a second or two each (`deep-bench/README.md`); `deep-bench/beside.py` lays them beside the page's |
| `hill-bench/draw.mjs <folder> [--only great-sea8-200.noon] [--part 0/3]` | the sleeping hills (`-sleeping-hill`) from the sea, the cove, the hole and the back without Unity: the sea bench's picture with `core/Experiments/SleepingHill`'s ground in it, its shading a stand-in | 1 to 2.5 min a picture |
| `start-weight` | what a start, the near village, the castle town or one island makes and keeps in plain memory, by whom, without Unity, and three hours past twelve islands (`voyage`): `start-weight/README.md`; the tests that hold it `core/Tests.Integration.Starts/StartHeldTests`, `VoyageHeldTests` (long) | half a minute; `voyage` 6 to 8 |
| `ashore-bench/bench.mjs draw\|sheet` | an ordinary island pictured from a player's eyes without Unity (#202): raised by the raising steps' made halves, drawn by `Land`, `Grass` and `ForestTree.shader` as they stand on Mesa's software Vulkan driver, `--plants` with `-island-plants` on; `build/laid/ashorelaid.dll counts <seed>:<key> ...` its plants' triangles today and planted, `home <seed>` home's; how to run it, and what stands in: `ashore-bench/README.md` | about 10 s for five eyes; a minute more the first time at an hour |
| `kit-bench/bench.mjs draw\|beside` | one kind of building pictured without Unity: its recipe from the core, drawn by `Kit.shader` as it stands on Mesa's software Vulkan driver under the workbench's sun and sky: four sides, a corner at a person's height, a sheet of its variations; `beside` sets a picture beside a kept one; how to run it: `kit-bench/README.md`, what it can and cannot judge: `../docs/research/kit-bench/README.md` | about 2 s a picture; 37 s the first time |
| `walk-code/serve.mjs [place]`, `walk-code/make.mjs` | the walking page here on the game's own C# files, with a drawer that turns their numbers and keeps them in the file; `make` writes the rules the online page carries (`walk-page/page/rules.js`), after any change to a file they come from: `../docs/work/one-set-of-rules.md` | 5 s to open; 0.1 to 0.25 s a turn |
| `walk-code/serve.mjs yard`, `walk-page/trials.mjs <folder>`, `walk-page/trials-film.mjs` | one's own body tried: a made yard to walk by hand with the drawer; eleven trials by keys, by the game's numbers of today and by the felt ones (`-one-body`), as numbers, curves and strips of pictures | 5 s; a strip 5 to 20 s |
| `cities/make-city.mjs <recipe or kind> [--seed n] [--seeds 6] [--no-pictures] [--today]` | a great city from its recipe (#1794): laid land first, asked what it promises (`FreshCity/CityPromises`), twelve pictures and the plan with its reasons on one sheet; a recipe's mistakes with their lines: `../docs/work/make-a-city.md` | a minute; 10 s without pictures |
| `cities/alike.mjs <commit> [seeds]` | whether the planner still gives the chalk city that commit gave, to the bit | 2 min |
| `kit-bench/scenes.mjs <views.json> <folder>` | a place's whole set of pictures by the bench's `scene`, three at a time, from its study's `views.json` (`--only`, `--size`, `--fine 1` for a draft, `--thin` the town as it is laid light); every place's list is named in `kit-bench/README.md` | about 20 s a picture as a draft, 45 s whole on 4 cores |
| `core/Islands make-way grounds\|walks <many> [place]\|one <place> <seed> <who>\|cost\|film <walk.json> <folder>` | people who make way (#149): the ground they step aside on, seeded walks judged, one person followed, a frame's cost, and a walk for a film (`docs/design/studies/149-make-way/`) | walks 100: 20 s; grounds 90 s |
| `core/Islands village-weather spells <seed> <days>\|through <seed>\|shower <seed> [hour] [told]\|cost <seed>` | a village in all weathers: its showers and fogs day by day, who would stand in whom, one shower person by person, what is drawn and what a frame takes | 5 to 60 s |
| `python3 tools/sound/home-village.py` | the home village's three loops (loom, birds at five, crickets) made from numbers into `Resources/TownSound/` | 10 s |
| `people-draws/pc.mjs <folder> [--before <game>]` | five places with many people timed in a build, before and after (#607), with their draws by kind and a picture | 12 min |
| `people-draws/shader.mjs <folder>` | the crowd's own shader asked where every corner comes to, held against the tests' C#, after `islands people-handed <folder>`; needs the sky bench's dxc | 10 s |
| `kit-bench/town-maps.mjs <facts> <out> "<title>"` | how a town works: its key map, its flow at dawn, noon and dusk, and every home's walks, from the facts `cap-town` (core/Islands) writes | 5 s |
| `make/cap-town.mjs file \| play <folder> [-- <more flags>]` | the town in the caps (`-cap-town`) made ready to walk in: `file` bakes the town by the core into `CapTown/town.bin` beside the build (needed after any change to the town's shapes; not in git), `play` also copies the build to a folder with a file to double-click, a page of what to press and settings of its own | 15 s |
| `measure/city/cap-town-try.mjs <try file> <folder> [--path <csv>] [--size WxH] [--hour h] [-- <flags>]` | a scripted player in the built game's town in the caps, a line a deed (at, go, run, ways, look, gaze, keys, jump, turn, wander, hour, wait, shot, fps, say; `Measure/CapTownTried`): where it stuck, what popped, the frame rate and its pictures; `--path` ways as `CapWalk` writes them. Takes the graphics lock | as the walk |
| `sea-bench/bench.mjs draw\|compare` | the open sea pictured without Unity: `Sea.shader`, `SmallWaves.compute` and `SeaFoam.compute` as they stand on Mesa's software Vulkan driver, the waves and the numbers from the core's plain code, over the sky bench's sky; `--look noon\|low\|overcast\|gale`; `compare` sets the sea part beside a golden view; how to run it: `sea-bench/README.md`, what it can and cannot judge: `../docs/research/sea-bench/README.md` | about 45 s a picture with its foam, 30 without, 14 with the sky kept |
| `kit-bench/giant-maps.mjs <facts> <out> "<title>"` | how the giant landing works as a town: its key map, its flow at dawn, noon and dusk, every home's walks, from the facts `giant-town` (core/Islands) writes | 5 s |
| `measure/land/world-prints.mjs <folder> [--seeds 1,2,3,13] [--build <f>] [--beside <f>] [--as-played] [--trace]` | do two builds, and a build and the core, make the same worlds to the last bit (#1791): each build says its worlds' prints (`-world-prints`, `City/Game/WorldPrint.cs`), and of one that differs its first part is named, with `--trace` its first number | 5 min a build |
| `measure/land/grass-both.mjs <folder> [--build <Boat.exe>] [-- <flags>]` | the grass by its map and with `-no-grass-map` in one build: frames and the card's ms at four places side by side (brief 605). Takes the graphics lock | five minutes |
| `measure/land/home-try.mjs <try file> <folder> [--size WxH] [--hour h] [--build <Boat.exe>] [--all] [-- <flags>]` | a scripted player at home and over the islands in the built game (`Measure/HomeTried`): places by the village's plan, who is abed and where, somebody's face, arms, a bed, the oars, a bolt, flying, films and every frame's eyes. Takes the graphics lock | as the walk |
| `make/town.mjs file <place>\|play <place> <folder>` | any town of the list ready to be walked in the build (`-town <place>`): its kept file, or a folder to double-click; what a town costs and what cannot be walked, without Unity: the core's `town-keep all <folder>` | 5 to 60 s a town |
| `make/hollow.mjs see <folder>\|file\|play <folder>` | the city in the cave (`-hollow`) in the build: ten eyes with a picture and the frame's time each, its kept file, or a folder to double-click: `../unity/docs/hollow.md` | the file 6 to 11 min once; `see` about 4 min |
| `make/deep.mjs file\|play <folder>\|eyes <folder> [-- <more flags>]` | the city under the sea ready in the build (`-the-deep`): its two files, a folder to double-click, or the ten eyes pictured with their frame times; `docs/design/studies/city-from-ground/quarters/deep/in-the-game.md` |
| `sealook/sealook.mjs stats\|compare\|bench` | the storm sea's look without Unity: its steepness, folding, crest length and sets in numbers, and a browser bench to tune it by eye (below, "The storm sea's look") | seconds; the bench stays up |
| `check/tour.mjs [quick]` | the scripted run: has play got worse (below); it builds first only when code changed since a build that said it succeeded (B38: the build's line is read only from after this build began, and a failed build leaves no stamp, so the next run builds again); `TOUR_ARGS`: `-tour-post <n>` ties the first trip at that dock post (B110), `-tour-row-hands` rows the first crossing from the rowing place once the mast breaks (B318), `-tour-swim` the swim under the raft alone, `-tour-wrap` a crossing of the world's seam alone (W02), `-tour-shots <folder>` pictures of the swim under the raft at 0.5, 0.6, 2, 5 and 10 s (T40) | about 3 min on the PC (`quick` under 2), 11 on the Mac; the full run 23 min on the Mac |
| `make/build.mjs [--single-looks] [--development] [--played]` | (`--played`: for the start files of a play build alone, half the shader forms or fewer: `../unity/docs/shader-compilers.md`; `--development`: a development build, which alone can record the shaders' forms and which no release takes) builds the player from the open Editor and stamps it (`build-stamp.json`, its `looks` line: none, all or mixed, or each by itself too). A player's build leaves out the shaders of one new look alone (`-cloud-fluff` alone): `--single-looks` keeps them, to time that look by itself; without, the shader of every mix draws it, the same picture at the mix's cost, and the game's log says so. It waits as long as the Editor's log says a shader is being compiled, and says which (`lib/building.mjs`) | 1 to 5 min, more after a change to the sky's shaders |
| `make/code-together.mjs put-in \| check [--build <folder>]`, `running <pid>` | the Mac's build given the library that keeps Mono's compiled code in one stretch of memory (#1791, D69: `../docs/design/adr/0069-the-macs-compiled-code-is-kept-together.md`); `build.mjs` does it itself and stops if it cannot, `island-files.mjs` and `driver-texts.mjs` sign the app again by it, and `release.mjs` on a Mac refuses a build without it; `running`: where the code of a game already running lies (`lib/compiled-code.mjs`, what the guard `code-together` reads) | a few seconds |
| `check/private.mjs [<folder>]` | looks through a finished build's every file for private things: this machine's folders and names, git's names and addresses, a user folder's path, a mail address, in plain and wide text; others' own paths in their own files are told apart; `release.mjs` refuses a build that has one. A render pass of ours gives `file: nameof(its class)`, or the compiler writes the clone's path into the code file | 5 s |
| `lib/release-files.mjs` | what of the build's folder goes out to a player (`release.mjs`'s setup, packages and zip): not the islands a start keeps beside the game (`IslandCache` there; the shipped ones lie in `StreamingAssets`), no towns laid to be tried, no start files written by hand, no marks of the tools. Its folder on the PC had gathered 215 MB of them |
| `make/licences.mjs [<folder>]` | writes `licences.txt` beside the built game: whose work is in it, each with its author, licence and text (`make/licences/parts.json`, the credits beside the fonts and sounds); `build.mjs` does it itself. A package, version, font, sound or DLL that no row names is said, is red in `make/licences.test.mjs`, and `release.mjs` refuses it | a second |
| `make/terms.mjs` | no tool to run: `build.mjs` puts `docs/play/terms.txt`, the lines the players agree to, beside the built game by it, and `release.mjs` refuses a build without them or with older ones | |
| `make/island-files.mjs [--build <folder>] [--cache <folder>] [--paintings \| --cities [chalk:1,...]]` | after `build.mjs`, before `release.mjs`, on the PC and on the Mac each for its own build (#1708): starts the build with `-paint-files` and puts the kit's finished paintings into its `StreamingAssets/Paintings` (`--paintings`: these alone; `release.mjs` refuses a build without them, for each is then painted as its wall is first seen, a tenth of a second to a whole one a painting); then starts the build in a new game with `-keep-first-islands 2` (brief 572: the two islands nearest home made as well), puts what it worked out of home (`IslandCache/rock`) and of the islands near it (`IslandCache/<the code's print>`) into the build's `StreamingAssets/IslandCache`, and starts it again with an empty folder until a start works nothing out of home; after five it fails and takes the files out | two to three starts, 3 to 4 min `--cities`, run last and by hand (it starts the game once a city): each great city made land first of `chosen.txt`, or those named, started with the cities' switches until it stands and its far-off shapes have come (#1794); its island goes beside the others and its shapes into `StreamingAssets/CityShapes`, both named by the build's code, so they are made again with every build. For the 15 of worlds 1, 12 and 26 some 67 MB of islands and, without the three of ships, 81 MB of shapes; about 34 MB packed |
| `make/build.mjs`, then `make/net.mjs <folder> 60` | the build starts: two players and a rudder at 35 degrees (`../unity/Assets/Boat/Scripts/Net/CLAUDE.md`) | 5 to 10 min together |
| `measure/shader-forms.mjs [<shader,...>] [--words] [--include Air.hlsl] [--unity <folder>] [--mac]` | how many forms of each shader a player's build compiles, counted with no Unity from the keyword lines, the pipeline's settings, the scenes' fog, the saved materials and `Editor/FormsBuilt.cs` and `FormsNeverMet.cs` (whose rules it repeats, `lib/forms-never-met.mjs`: change both; `--played` as a play build), and how many of them a line changed in an include compiles again; `--words` says what each keyword costs. Before a new `multi_compile` line: what it doubles | 1 s |
| `measure/bench.mjs` | frame rate on a build (below), and what held each view back (`measure/watched.mjs`); beside it `<out>.counts.txt`, each view's mean draws, batches, SetPass calls, triangles and vertices and its most mesh memory (F46); `-bench-city 12,8,4 [-bench-city-hours 12,18.6] -made-islands` views of the great city nearest home from the sea at those distances, `-bench-shots <folder>` a picture of each view, `-no-skyline` without its skyline; `-bench-isles` (I24) the valley isle and the forest island each from 1 km off its landing, on its beach and 400 m inland | 1 to 2 min a view, about 10 for all |
| `check/guards.mjs` | each playtest problem and each kept proof as a pass or a fail with a number (below, T44) | about 25 min |
| `views/views.mjs <views file> <folder> [--editor] [--game <arg>]` | the built game's own pictures of a list of views (below, T52); saved 1280x720, or another size with `--game -views-saved --game 1920x1080` (I24) | about 3 s a view |
| `check/golden.mjs take`, then `compare` | the look against the approved pictures, taken by the build (below, T43, T52): a view past its limits MOVED (a note), one gone black or blank, far past its limits or moved with most of the take OFF THE RAILS (the only failure, T159) | about 2 min |
| `check/playthrough.mjs <folder>` | films of the problem areas, from one's own eyes and from beside (below, T42) | about 6 min |
| `make/nightly.mjs` | all of it, unattended at 03:00 in its own clone, a report a night (below, T42); `--dry-run` settles a made-up night and prints its summary line, on any machine (#1551) | about 3 h, and up to 1.5 h of second runs |

The rest, each in its area's file:

- `views/film.mjs`, `views/film-weather.mjs`, `check/tour-spread.mjs`, `check/tour-editor.mjs`: below.
- `city/plan-export.mjs` (C131): a great city's island, ground, today's plan and rules for its paper map; `city/planner.html` (C132) the paper map, `city/planner-pictures.mjs` its pictures headless: `city/README.md`.
- **No gizmos in films or pictures (T24):** `editor.play()` (`lib/editor.mjs`) turns the Game view's gizmos off
  (the speakers' icons) every time a tool begins Play mode, and leaves them off; `editor.gizmos(on)` sets them.
- `measure/weather/weather.mjs`, `measure/weather/pace.mjs`, `measure/weather/storm.mjs`, `tools/measure/weather/weather.cs`:
  `weather-and-storms.md`.
- `measure/weather/storm-hitch.mjs <folder> [--lead 600] [--after 420] [--rounds 1] [--deed]` (B71): pace.mjs village's storm
  in a build (`-storm-village <file> [lead] [after]`, `Play/StormArrival`): the raft tied at the dock, the village's first
  storm brought on, every frame timed; the slowest from the first sign to the end (under 33 ms) and each over 16.6 ms
  with our dearest part in it; first, the slowest frame in the 15 s after the weather is set (the tool's own set, as
  the Debug page's "a storm in 10 minutes" does it), with its dearest parts, apart from the frame that holds the tool's own
  search for the storm (T94); `--deed` presses the Debug page's "a storm in 10 minutes" at the dock instead (`-storm-deed`)
  and prints the frame it was pressed in and the slowest in the 15 s after it. Takes the graphics lock.
- `views/sky.mjs`, `views/editview.mjs`, `measure/weather/fog.mjs`: `sky-and-light.md`.
- `measure/sea/surf.mjs`, `measure/sea/lagoon.mjs`, `views/water.mjs`, `measure/sea/calm.mjs`, `measure/sea/swell.mjs`, `measure/sea/swell-lee.mjs`, `measure/sea/storm-swell.mjs`, `measure/sea/calm.cs`, `tools/measure/sea/sea.cs`, `measure/sea/float.cs`, `measure/sea/foam.cs`, `measure/sea/small.cs`,
  `measure/sea/surf.cs`: `sea-and-waves.md`.
- `measure/boats/polar.mjs`, `measure/boats/fast.mjs`, `measure/boats/rudder.mjs`, `measure/boats/sail.mjs` (and `measure/boats/sail.cs`), `measure/boats/dock.mjs`, `measure/boats/aground.mjs`: `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/land/landing.mjs`, `measure/land/washup.mjs`, `measure/sea/glass.mjs`, `measure/land/skip.mjs` (the skip points in a high sea, B37): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/land/flax.mjs`, `measure/land/loom.mjs`, `measure/land/mast.mjs`, `measure/land/carry.mjs`, `measure/land/torch.mjs`, `measure/land/haul.mjs`, `measure/land/coconuts.mjs`, `measure/land/gust.mjs`: `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/land/shrine.mjs`, `views/near/shrine-views.txt`: `../unity/docs/islands-and-land.md`.
- `measure/land/beach.mjs` (wet sand and footprints): `../unity/docs/islands-and-land.md`.
- `measure/land/mould-shelf.mjs [--pictures <folder>]` (B231: the shelf of moulds, a mould taken, used and put back, saved and loaded) and `make/net.mjs <folder> 60 local shelf`: `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/land/castle-wash.mjs` (L19: a castle on the wash's edge, the gap under it through ten waves), `measure/land/sandcastle.mjs` (scooping, stamping, knocking down, the sea): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/play/first-minutes.mjs <build> [<another>] [--places home,castle,valley,fall]` (brief 696): the first five minutes after one can move, a line a minute (the game's `MINUTE` lines, `Play/MinutesTold`), and the longest
  stops; a build from before it needs `docs/research/speed/the-first-three-minutes/minutes-for-the-build-before.patch`.
- `measure/play/two-starts.mjs <build> <other build> [--seconds 150] [--from-save <folder>]` (brief 655; from a save, until one is where one was: 661): each build started twice, with nothing of its own kept and then with what the first start kept; seconds from the click until one can move, home stands, the people live and the village's shade is known, and all the work done. `click-to-beach/` times the same start's long sums with no Unity: `dotnet run --project tools/click-to-beach -c Release -- <empty folder>`, twice.
- `measure/play/first-visits.mjs <folder> [--only dock,home,trip,city,flown,ice,no-ice] [--fresh 2] [--kept 1] [--after ice]` (#1771, the Mac): one player's walk to the dock, trip out and arrival at a great city (`--city bone:1` Rik), or one story played after another with the driver's kept shaders put aside and with them, every stop over 100 ms said: `../unity/docs/first-visits.md`.
- `measure/play/forms-tour.mjs [--only castle-town,cave] [--no-build] [--folder "<start files>"] | join`: the PC's recording of the shaders' forms, one command and no hand: it makes a development build if none is there, starts the game as each start file does, goes to every place that has forms of its own and prints how many each added (`lib/forms-tour.mjs`; where each shader is drawn, or why not: `lib/forms-where.mjs`; `unity/docs/first-met.md`, "The PC, by names").
- `measure/play/forms.mjs record [--fresh] [--pass plain|new] [--only home,walk] [--scenes] [--played] | join | stops [--rounds n] [--fresh] | start [--rounds n] [--fresh] | put-back`: the shaders' forms recorded in a development build, and the stops and the start with and without `-warm-ahead`: `../unity/docs/first-met.md`.
- `measure/play/people.mjs <folder> [--player 0|1 | --robot] [--only helm,rowing]` (#149, an Editor opened with `make/reopen.mjs open --with -people`): the people in the robot's place, a picture a scene from where a friend's eyes would be, and one's own eyes on one's hands and body; two players as the two sailors: `make/net.mjs <folder> 160 local hands --game -people` (`--game` gives a switch to every copy): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/land/hands-ashore.mjs [--film <folder>]` (B217: each loose thing carried, every holding wrist against the drawn thing) and `make/net.mjs <folder> 100 local ashore`: `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/play/hurried-deeds.mjs [--times 4] [--as-before]` (B225: seated and hurried, the oars' dip sounds to each stroke drawn and the bucket's dips a second): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/land/sand-hands.mjs [--film <folder>]` (down at the sand, B216: dig, carry and pour handfuls, push a channel, pat, a double handful, the sand's total read back after each) and `make/net.mjs <folder> 90 local sandhands` (the same seen by a second player): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/sea/foam-grid.mjs <folder> [--seas storm,gale,fresh] [--looks deck,above,down40,down150] [--eval "<C#>"]` (F34: the foam's look in a great storm, a gale and a fresh sea, from the deck, from 30 m up and straight down, each held for --settle seconds; --eval switches a layer off first): `../unity/docs/sea-and-waves.md`.
- `measure/sea/whirlpool.mjs <folder> [--off 120] [--drift 20] [--wind 2.5] [--speed 2]` (B162: the raft laid off the whirlpool nearest the dock before its strongest, drifting with its sail furled, then sailed away; its distance from the middle each second and a film): `../unity/docs/sea-and-waves.md`.
- `measure/sea/whitecaps.mjs [--levels 1,2,3] [--pictures <folder>]` (the share of the sea in whitecaps by wind level, B218, B221): `../unity/docs/sea-and-waves.md`.
- `measure/land/poured-castle.mjs [--film <folder>] [--handfuls 40]` (B224: a heap poured by hand, a castle stamped on it, knocked down, a walk over the patch, the sand's total after each): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/land/survey.mjs <folder> [--only <views>] [--seconds 20] [--arrive [20]] [--count-only] [--keep-frames]` (T130): the build, on the island maker's islands, films a 20 s drift at 45 degrees down across and in toward each of `IslandSurvey`'s stops (home, the forest island, the city nearest home, then ten crossings, each to the nearest island not yet reached; `measure/land/survey-views.txt`), a made island framed to the farthest land of its drawn shape (T131); `--arrive` films first its arrival (T131: `arrive=<s>` beside `drift=1`): every island let go (`Islands.DropAll`) and the eye coming in along the drift's 45-degree line from 3 km out, its pops on the way in counted apart, with when the island was raised, built and shown, the islands near all built and its far shape last drawn (`state.csv`'s `arriving` and `ready`), each an MP4 with its worst pops before and after and a contact sheet; `measure/land/survey.py` counts the pops (a patch of a 64 x 36 grid whose colour jumps by over 14 delta E and holds 6 frames either side) and, from `SurveyLook`'s `state.csv`, the frames the island is not raised, not built, without its layers or own look, or not whole; `survey.txt` a line an island.
- `measure/land/tree-standins.mjs <folder> [--only home|forest] [--at 300,150,80] [--film]` (F49): home and the forest island from 300, 150 and 80 m before (`TreeLevels.Off`, the islands raised again) and after, a contact sheet, each level's triangles and home's draws with its palms drawn and hidden; `--film` drifts the eye in from 320 to 60 m over each, before and after, the pops counted by `measure/land/survey.py`; the clock and the weather held throughout; `--sharp` drifts a narrowed eye across the forest's 240 m line and the palms' 140 m line at the view's full size and says each frame's jump (`measure/land/tree-standins-jumps.py`): `../unity/docs/islands-and-land.md`.
- `measure/land/village-standins.mjs <folder> [--at 50,200,600,2000] [--film] [--sharp] [--lines 300,600]` (F50): the home village from 50, 200, 600 m and 2 km out to sea, at the game's view and narrowed, before (`VillageLevels.Off` turned on in play: its parts drawn one by one, the thatch to 600 m) and after, with the clock and the weather held, a contact sheet, the village's renderers drawn and the frame's draws at each distance, each level's triangles and draws (`weighed.txt`); `--film` an approach from 2.2 km to 40 m counted by `measure/land/survey.py`; `--sharp` a narrowed drift down on the huts from inland across the 300 m and 600 m lines (`--lines` picks), measured by `measure/land/tree-standins-jumps.py`.
- `measure/land/small-standins.mjs <folder> [--only rocks,walk,body,city] [--at bone:13]` (F51): with the clock and the weather held, before (`SmallLevels.Off`) and after: home's rocks either side of their line and a sharp 3 degree drift across it down on a knot of small rocks, a walk through the village counting the loose things in view past their line and how many were drawn, another player's body at 100, 300 and 700 m and a drift across 150 m, and in the city's scene sharp drifts across the people's 45 m and 150 m lines and down the main street past the furniture's lines; each drift's largest jump by `measure/land/tree-standins-jumps.py`, made into an MP4 and its frames deleted, and a contact sheet (`small-standins-sheet.py`).
- `measure/land/sand.mjs [--film <folder>]` (soft sand, B209: a scoop's mound and moat, prints, leaving and coming back, the sea over it): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/sound/sound.mjs`, `measure/sound/aboard-sounds.mjs`: `../unity/Assets/Boat/Scripts/Sound/CLAUDE.md`.
- `measure/play/third-person.mjs [--film <folder>]` (B244: third person set by the menu and kept, the aim the eyes', the camera pulled in at a hut's wall, in a hut and at the sail, never under the sea, one's own head drawn; a film a scene): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/play/house-view.mjs [--film <folder>]` (P02: third person at a city house: the drawn camera in a wall or a roof, the feet in a house, a film): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/play/jump.mjs`, `measure/play/looking-down.mjs` (and `measure/play/own-view.cs`), `measure/play/wading.mjs`, `measure/play/footing.mjs`, `measure/play/rest.mjs`, `measure/play/view-clear.mjs`, `measure/play/hurry.mjs`, `measure/play/seated.mjs`, `measure/play/hurry-film.mjs`, `measure/play/hop.mjs` (B240: jumping off the raft: a dive only into deep water, a hop elsewhere, the edge holds), `measure/play/debug-menu.mjs` (B249: the menu's Debug page worked with a gamepad made by the Input System), `measure/play/save-guards.mjs` (B445 to B447: a save continued on launch, a new game, the city's scene and a Save during a load, each leaving the save as it should), `measure/play/join-keys.mjs` (B448, B449: a join code and an address typed in the menu leave the helm's keys and the voice's mute alone), `measure/play/arms.mjs` (B319: each side's hand buttons move only that side's arm): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/city/kit.mjs <folder> <city> [--types a,b | --no-types] [--furniture [a,b]] [--variations 4] [--seed 13] [--mirrored] [--blueprints] [--candidates [--street-of 0,3,2,4]] [--mixed [a,b,c]] [--no-close]` (C45, C44, T111): a city's kit drawn one kind at a time on the city's workbench (`Scenes/Modules/CityWorkbench.unity`, in the Editor without Play mode: the building kit, a lit pad, a 1.8 m figure, a camera), a type's four variations as a street takes them from the seed (`--mirrored` each mirrored beside it) pictured from the quarter, its street side and 100 m off and each close and from its corner, a piece alone; `--blueprints` a common type's four blueprints and their mirrors and a street of twenty along it and across it; `--candidates` the candidate blueprints, each alone from 20 m and from the front, with `--street-of` a street of twenty from those chosen; `--mixed` a mixed street of twenty as the plan mixes them (rib houses by blueprint and hand, kelp huts about one in four, a workshop and the named single buildings given, the oil seller, fishmonger and baleen maker by default) from across at eye height, along it and from its corner, how the user judges a street before the city's scene; seconds a kind (a type's four variations and five pictures 2.3 s, 7 s the whole run with the scene's opening; 46 s in the city's scene before T111): `../unity/Assets/Boat/Scripts/City/CLAUDE.md`, the `city-kind` skill.
- `measure/city/ground.mjs <folder> [--only a,b] [--hours noon,golden] [--film] [--film-only] [--film-hour golden|noon]` (C143): the city's test ground (`Scenes/Modules/CityTestGround.unity`, in the Editor without Play mode) pictured from `measure/city/ground-views.txt` at noon and golden hour, the ground under each eye read against the core's, a contact sheet (`measure/city/ground-sheet.py`); `--film` its walk filmed at a walker's pace. Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/levels.mjs <out.txt> [--biomes a,b] [--home]` (lod-r1): each test ground's village drawn in the open Editor and counted by part (houses, thatch, furniture inside, yard things, plants, stones, the ground) at 3, 15, 60, 250 and 1,000 m, as before its distance levels and with them (`Measure/LevelCount`, the levels each `LODGroup` keeps at that distance and the view's frustum); `--home` the starting village in Play mode by its renderers' names (rough: its kit is merged under the building kit). Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/stand.mjs <log file> [--size 2560x1440] [--hitches] [--doors] [--above <folder>] [--at <theme>:<seed>]` (C44): the build started with `-city -city-stand` (build first), standing on the main street and 300 m off the quay 20 s each: each place's middle, 99th percentile and worst frame and our own parts' cost; `--doors` (C64) with `-city-doors-film`: the frames walking a lane, opening doors by hand and going into rooms; since C68 the city's meshes weighed as it is laid and again with its doors and rooms (`CITY WEIGHED`, `-city-weigh`), `--at` another city (`-city-at`); `--above <folder>` (C84) pictures the city from 30 m over its middle, its market and a major road's gate, looking in from the quay's side and straight down (`-city-above`, `CityWalk.Above`), at noon in fair weather held (C109: `CityWalk.HoldFair`; before, a fresh world's weather, half overcast at Tonos), and `--above-at <name>@<dx>,<dz>;...` more places, metres from the market as `islands.dll level` prints them (C85, `-city-above-at`). Takes the graphics lock.
- `measure/city/stands.mjs <build> [<other build>] [--cities chalk:1,giant:1]` (#1818): seconds from a city's island raised until it is seen whole and until all stands, a first and a second start each, with pictures at 0, 5, 10, 20 and 45 s. With no Unity: `tools/city-stands` (`docs/research/speed/city-stands-sooner/`).
- `measure/city/visit.mjs <folder> [--size 2560x1440] [--at <theme>:<seed>]` (C68): a great city in the sailing world: the build started with `-made-islands -aboard -city-visit <folder>` carried off the nearest great city to home (`--at`: another seed's, e.g. `bone:13` for Mawas), the city laid when its island is raised (how long after, its long frames, `CITY HITCH` naming the lay's own parts `CityScene.Lay ...`), weighed, pictured from the sea 1 km and 300 m off and from the quay, walked from the quay by its route, carried 5 km off its reach and let go (its objects left, Unity's memory given back), three times (the pictures and the walk the second); about 25 minutes with the walk. `--sail-in <theme>:<seed> [--ship]` (C71): the testing jump instead (`-sail-in`, `-sail-in-measure`): the raft (or with `--ship` the ship, boarded first, `-sail-in-ship`) put five minutes' sail off the city's quay with its fair wind, sailed in by the tool's helm (the way made over the water held at the quay's end, its leeway allowed for), its minutes, metres and the slowest frame on the way (`CITY VISIT SAIL IN`), pictures `sail-in-start.png` and `sail-in-arrived.png`; `--hurry` (C79) the player sits once jumped, so the game hurries as it does in play (`-sail-in-hurry`; the most it reached is said). Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/stay.mjs <folder> [--ship] [--film] [--sail-in <theme>:<seed>]` (C75): a stay at a great city saved and loaded there: the build sailed in by `visit.mjs --sail-in`'s way (Mawas, `bone:13`, by default), the boat made fast to a quay post by the painter, the player ashore and walked to the market, saved and quit (`-sail-in-save`), started again in the same save folder of its own (`unity/Builds/saves/stay-raft` or `stay-ship`) and loaded (`-sail-in-loaded`): the metres between the boat and the player and where they were saved, and the tie, as loaded and 10 s after; `--film` makes `stay.mp4` of both runs; `--load-after <s>` (C82) loads that many seconds of real time after the second run's start (`-sail-in-load-after`), where without it the load waits for the start to be ready (about two minutes: the islands are never all ready there), which the city's island made ahead from the start would flatter. `--no-cache` (T124) starts both runs with `-no-island-cache`, so the city's island is made, not read from the island cache. Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/play/passage.mjs <folder> [--ship] [--to <n>] [--rate | --film] [--frames <n>] [--size 1920x1080]` (C72): the hurried passage in a build (`-made-islands -aboard -passage <folder>`, `Measure/CityPassage`): the raft (or `--ship` the ship) jumped off the village's dock head and sailed by the tool's helm to the great city nearest home (`--to <n>` the nth nearest, B365), the player sitting and sitting again after each stop; a `PASSAGE` line a real minute, and at the end the real and world minutes, the world minutes at eight times, easing, four and under, the stops by cause and what was told; `--rate` the world's seconds a real second on open sea plain, hurried at its top and plain again (`--frames` holds the game to that many frames a second); `--film` two minutes hurried through an ordinary weather's first signs, the world moved to 400 s before them (`passage-film.mp4` with its sound). Takes the graphics lock: `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/city/people-film.mjs <folder> [--hour 10] [--name n] [--rate 2] [--most n]` (C57): the city's own scene played, its people made, the player walking from the quay to the market, the lane with the most houses and its nearest green, filmed at the game's pace into an MP4 with a still, the people drawn and in view each tenth of the way. Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/evening-film.mjs <folder> [--at main-street|inn|green] [--from 17] [--to 20] [--step 2] [--city <theme>:<seed>]` (C61): the city's own scene played, the player stood at one place, the sky's hour moved a step of game minutes at a time from one hour to another and a picture taken at each, made into an MP4 with a still each whole hour; each hour the people drawn, those sitting and standing with a cup within 25 m of the inn's door and the inn's lights lit; `--city` another city than Mawas (`CityScene`'s `-city-at`, `BOAT_CITY_AT`). Takes the graphics lock: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/doors.mjs <folder> [--hour 16.5] [--checks] [--rooms] [--night 21.5] [--standing] [--inn] [--lane] [--film] [--name doors] [--rate 4] [--glow r,s,m]` (C64, C66, C69, C73): the city's own
  scene played and its doors and furnished rooms made (`CityIndoorsShown`); `--checks` grass through floors and doorways crossed (`Measure/CityChecks`); `--rooms` (with each room's furniture's mean brightness; `--night` one more a kind at that hour, its hearth or lamp burning) four rooms of each furnished kind; `--standing` (C69) the low rib house nearest the market of each standing, poor, middling and well-off, from its door (`standing/`; any rib house form when the city has none of the low form, a kelp hut when no rib house is of that standing); `--inn` (C69) the inn at 19:00, 20:00, 21:00 and 02:00, its door, its keepers at work, its guests in and out of doors, whether anyone is in, its hearth and lamp, and pictures from its door at 20:00 and 02:00 (C73, `inn/`); `--rooms` also says each room's back third's mean brightness (C73); `--glow <reach>,<share>,<most>` sets the hearth's glow by day for the pictures (`0,0,0` as before C73); `--lane` an open doorway from 60 m to 4 m before it
  nearest the market pictured from just outside their door, opened for the picture (`rooms/<kind>-<n>.png`, each one's
  layout and pieces said); `--film` the lane with the most houses walked, three houses' doors opened by hand and gone
  into, a locked door tried and a shop (`Net/Runs/CityDoorsFilm.Film`), filmed into an MP4. Takes the graphics lock:
  `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/city/city.mjs <folder> [--hour 10] [--walk] [--boats] [--edges] [--no-pictures] [--only a,b] [--at <theme>:<seed>] [--wall-at x,z] [--grey]` (C38; `--at` C71, another city in the scene, `bone:1` Rik; `--wall-at` C87, the views `wall-at-out` (25 m outside the wall's line nearest that plan place, at eye height), `wall-at-above` (40 m out, 30 m up) and `wall-at-far` (90 m out and 40 m along, 30 m up), the same place before and after): the city's own scene played, the city of bone laid, pictured from the sea (3 km, 1 km, 300 m), the quay, a main street, a back lane, three street signs from 10 m, the shipyard and above, its buildings and signs counted against the plan and the buildings on a street measured (C39), and walked by the core's route from the quay between its two farthest places; `--edges` walks both edges of every raised stretch and door quay (C43), `--grey` holds an overcast sky, the views `houses-60m` to `houses-600m` the house nearest the middle from that far, up and seaward (F66), `--only` takes the views named: `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/boats/raft-made.mjs <folder> [--only night,step-3,...]` (#1656: the raft made a home, two people aboard, in an Editor opened with `-raft-made -people`: each
  step from one place, then by noon, low sun and night from the helm, the bow, the water and afar, and in a gale).
- `measure/boats/wheel-oars.mjs [--seconds 60]` (B343: the ship at rest in open water, one rower rowing with the wheel hard over and then centred; her turn, her speed and the wheel's share every 5 s, and how far she went before she turned 90 degrees, in her lengths): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/workbench.mjs <vessel|all> [turntable|orbit|aboard|storm|sail|row|sweep|cloth|quarter]` (C179): the boat workbench's clips, numbers and faults (`sail` on a reach and `row` from alongside, `quarter` under sail from her quarter near the deck, `sweep` the close fault sweep into `sweep.txt`, `cloth` every sail swept through its trim and heel for cloth through the rigging into `cloth.txt`, C181): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`, "The boat workbench".
- `measure/boats/wheel-sail.mjs [--film <folder>] [--leg 60]` (B359: the ship sailed from her pier by her wheel alone: forward twice, a reach, a tack, a run, the wheel let go, furled and a calm rowed; the things touched and a film from behind the player), `measure/boats/ship-sized.mjs <folder> [--eyes 1.0]` (B360: the eyes at her wheel and rail, a picture of each), `measure/boats/ship-jumps.mjs` (B361: a jump at ten places on her decks and one at her rail, whether it left her) and `tools/views/near/ship-faults-views.txt` (B361's faults pictured): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/city/still-flicker.mjs <folder> [--at bone:13] [--suspects as-is,no-ssao,ssao-fixed,no-grass]` (F35: close to a great city's street, grass and lane dirt and the hands held out, each picture's speckle, with each suspect switched off; the frames under a held clock come out the same in the Editor, so read the speckle) and `measure/city/sign-distance.mjs <folder> [--at bone:13]` (C86: a street sign from 2 to 40 m): `../unity/Assets/Boat/Scripts/City/CLAUDE.md`.
- `measure/sound/falls.mjs [--seconds 8] [--hour 11]` (B151: the forest island's waterfall and stream heard at 10, 50, 300 and 800 m from its pool and beside the stream, and the way the fall is heard from)
- `measure/sound/city-surf.mjs [--at bone:13] [--before] [--record <folder>]` (S03: the surf's loudness at a great city's quay, 100 m in, its market and its wall, and the starting beach): `../unity/Assets/Boat/Scripts/Sound/CLAUDE.md`.
- `measure/boats/harpoon.mjs [--tow 20] [--film <folder>]` (B297: the ship 400 m off the village, the player at her harpoon gun firing at the log raft 35 m off her bow, the harpoon's hold, the raft towed on the line, the cut and the gun loaded again): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/rowing-place.mjs [--times 10] [--old] [--film <folder>]` (B318: both oars taken from the rowing place with one look and one trigger, rowed and let go; `--old` an oar at a time beside it): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/play/chart.mjs <folder> [--steps 90] [--no-whole]` (H11): the chart taken from the ship's lectern, held across the crossing to the forest island (its redraws inked), and the whole chart, filmed: `../unity/Assets/Boat/Scripts/Chart/CLAUDE.md`.
- `measure/boats/hull-holes.mjs <folder> [--only iceberg,bolt,meteor,storm]` (B375): the ship holed by the real strikes (an iceberg at 8 knots, a bolt, a meteor mid-deck and one near her rail, with what each tore, charred and lit, her leak and that she stays afloat), stills from her deck, alongside at 5 m and from 30 m, and a stormy sea's crest over a hole above her waterline filmed; `measure/bench.mjs 2560 1440 <out.csv> -bench-views ship-side,ship-holed` the frame beside her with 9 hull patches broken and without: `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- **A film at another size (T145):** `measure/meteor/rogue.mjs`, `lightning.mjs`, `iceberg.mjs` and `measure/boats/hull-holes.mjs` take `--size WxH` (default 1280x720) for their own cameras' frames; `measure/boats/helm-sail.mjs` films the Game view as it is set (1920x1080 for a demo), and takes `--film-rate n` (pictures a second of play, 1 by default, 15 at most) and `--keep-frames` (the JPEGs kept beside its MP4). The views' films (`views/views.mjs`, the survey) save 1280x720 whatever the window. The demo film of 2026-12-03 was cut from these with ffmpeg (`unity/Builds/demo/`, its shot list beside it, not in git).
- `measure/boats/ship-patches.mjs <folder> [--only wet,fire,night,sail,buckets,many]` (X15): the ship's patches seen, the deck wet, fires by day and night, a sail, buckets, the costs with 500 burning; `measure/bench.mjs 2560 1440 <out.csv> -bench-views ship-wheel,ship-fire` the frame with and without: `../unity/Assets/Boat/Scripts/Patches/CLAUDE.md`.
- `measure/boats/boat-fire-look.mjs <folder> [--film <seconds>] [--burn <world seconds>]` (X31): the ship laid in open water, fires lit at her deck's middle and fore and aft and run two minutes of the world, pictured from 20 m abeam by day and at night (`boat-day.jpg`, `boat-night.jpg`); `--film` films her at dusk from an eye swinging round her quarter (`boat-fire.mp4`). With `tools/views/near/x31-fire-views.txt` (a torch at 2 m, the village's fire at 10 m, the valley isle's meadow fire from 30 m, 150 m and above) it makes fire's before and after: `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`, "How fire looks".
- `measure/land/game-post.mjs [--pictures <folder>]` (G2, G3): each post struck, held, let go and struck again alone; a round needs two players (`make/net.mjs <folder> 120 local games`): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/play/resting.mjs [--pictures <folder>] [--film <folder>] [--only places,night,storm]` (L16): every log seat, the bench and the 18 beds taken by look and hand, alone in a bed from 20:00 to dawn, a storm's signs in the night (W20's switch: homeShare 1, laneShare 1, stormDays 1.5; the village's next storm brought to 1,100 s after bedtime by `WeatherAhead.StormIn`), and a film by the fire from dusk to dawn: `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/play/frame-work.mjs` (T86): in the Editor's Play mode, the work a frame spares: aboard at sea the sails reshaped and skipped a frame, under the forest island's trees the tree and plant places drawn against those sent to the graphics card, walking a beach how often the footprints' mesh was built.
- `measure/play/stall.mjs [--ms 40] [--times 5] [--cap <s>]` (T85): aboard at sea in the Editor's Play mode, the main thread held 40 ms in one frame (`FramePhases.StallMs`), then the next frame's length and its physics steps against the most the catch-up cap (Maximum Allowed Timestep, 0.1 s) allows, and the boat's speed before and after; exits 1 over the cap. `--cap 0.333` runs it as before T85.
- `measure/play/allocs.mjs [--frames 300]` (B332): standing aboard the raft in the Editor's Play mode, Unity's "GC Allocated In Frame" a frame (the Editor's own work in it) and the bytes the player's own `Update` and `LateUpdate` take a frame (each called 200 times at once, the heap's growth): 164 before B332, 82 after.
- `measure/boats/sea-anchor.mjs [--minutes 10] [--floating] [--no-cone] [--wind w] [--film <folder>]` (B314: the ship laid beam-on in the storm skip point's sea, a hand paying the sea anchor out to its 36 m; the line out, the cone over or under the sea, its pull and the hand each quarter second for 10 s, then her head off the sea, her tilt, the pull and the water in her; `--no-cone` the same with the cone stowed; B326: `--core-sea` lays her on the core's great storm's sea, wind 5.5, no gusts and a 1.29 m swell, in place of the skip point's hurricane sea, 5.4 with gusts 1 and a 6 m swell; `--gusts`, `--swell h,length`; `--closely s` the quarter-second lines, now with her roll rate, the wind on her hull, the sea under her and the breaking at her gunwale, for that many seconds; `--upright` laid afloat but upright, as the core lays her, `--hold-heading` her turn about the vertical frozen, as the core's table holds her beam-on) and `measure/boats/canoe-roll.mjs [--astern n]` (B202, B316: the canoe emptied at each heading, the water she took; `--astern` n windows held stern to the sea): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/peg.mjs [--minutes 5] [--film <folder>]` (B253: the autopilot peg holds a heading while the player walks the deck, and lets go for the tiller, for a second taking and near land): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/lash.mjs [--seconds 60] [--strength <N m>] [--closely]` (B340: two log rafts lashed in play with two beams, a minute under full sail in a fresh wind and a minute in a gale: the lashed raft's metres from its lashed place, the largest spin, the beams' strain and load; `--strength` sets the beams', `--closely` reads them every frame for 30 frames after the lash) and `make/net.mjs <folder> 230 local lash` (a guest lashes them, saved and loaded): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/play/fly-look-back.mjs [--first] [--film <folder>]` (P03: flying ahead, the look turned back, up, down, sideways, backward and low over the sea; one's own body not drawn with the camera in it): `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`.
- `measure/boats/lash-ground.mjs [beach reef laid] [--seconds 45]` (B341: the raft alone and a lashed pair run onto the home beach and reef with the lashed hull leading, and laid along the beach with it on dry sand: how deep each hull goes into the ground, aground, struck, holed): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/lash-load.mjs` (B429: three saves made, none with the own raft, it apart and it lashed by two beams, each loaded over the pair lashed by two beams: the raft free, laid and within 0.5 m of its saved place, the own raft loose or lashed by two as the save had it): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/holed-load.mjs` (B430, B431: the ship holed as on the reef, saved, mended by hand and loaded: her hole and her water as saved): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/moored-stir.mjs [--runs 3] [--seconds 30]` (B416: every moored boat woken from rest and nothing else, how far she moves and heels in 30 s, under 0.2 m and 5 degrees, the canoe beyond her own list): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `measure/boats/bell.mjs [--film <folder>]` (B255: the dock's bell struck by hand brings a raft to the berth, flat while one lies there) and `measure/land/landing.mjs moored` (the berth's rafts saved and loaded): `../unity/Assets/Boat/Scripts/Boats/CLAUDE.md`.
- `make/net.mjs` and its modes (`--three`: a second joiner, three players, B246): `../unity/Assets/Boat/Scripts/Net/CLAUDE.md`.
- `measure/meteor/cast-aboard.mjs <folder> [--boats raft,ship] [--kinds meteor,wave,lightning,iceberg] [--size 1920x1080]` (T153: the build started afresh for each boat and charm, `-aboard -cast-aboard <boat> <kind> <out.csv>`, `Measure/CastAboard`: the player aboard the raft or the ship at her pier casts the charm by the hands at the sea 60 m off, twice; each frame from the take to 3 s after each cast with its phases, our dearest costs, collections and bytes made, the look's pitch and the aim's distance; `<boat>-<kind>.csv` and `.txt`). Takes the graphics lock: `../unity/Assets/Boat/Scripts/Meteor/CLAUDE.md`.
- `measure/meteor/ice-bite.mjs [--film <folder>] [--only wall|berg]` (W07: a meteor cast from the canoe at the ice wall's face, the bite, the face's solid moved back, its chunks, saved and loaded, filled back in with the clock run on; a meteor on the nearest berg, shattered; films from the canoe and aside): `../unity/docs/sky-and-light.md`.
- `measure/meteor/ice-look.mjs <folder> [--only calving|bite|ring]` (W27: the calving's crack, fall, cloud and blocks and a meteor's bite pictured the same way each look round at 2560x1440; `ring` films the ring waves with the canoe riding them): `../unity/docs/sky-and-light.md`.
- `measure/meteor/charm.mjs [--pictures <folder>] [--size WxH] [--hour <h>] [--only kinds]` (X28: a charm in the hand: taken, it stays in the palm; the other hand's gather to full casts once, let go half way cancels; a tap drops it, three holds throw it farther each; each of the four charms gathers and casts; every hold and release stepped by the game's clock in an onBeforeRender hook, the clock stopped for each picture; `--pictures` the gather at its start, half way and full, the cancel, the drop and the throw, and a contact sheet): `../unity/docs/charms.md`.
- `measure/meteor/meteor.mjs [--pictures <folder>] [--pair <folder>] [--size WxH] [--hour <h>]` (D41: a meteor cast onto the raft, into the sea ahead of her, from the eyes and onto the home island, the raft riding its ring; X22: the charm shelves, a charm taken off the home shelf, aimed and cast, a second copy, laid, picked up, lost to the sea and another taken; X27: the raft's rise and the charm's second close recorded each frame in the game, so a slow picture cannot move them; `--pair` the aim ring and its landing from the player's eyes at `--size`, `--hour` held in fair weather): `../unity/Assets/Boat/Scripts/Meteor/CLAUDE.md`.
- `measure/land/home-doors.mjs [--only <names>]` (C149: the player stood by the starting village's fire and walked along the plan's ways into every home by its door and out again; where each stuck, the feet over its floor): `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`.
- `measure/land/switches.mjs [--film <folder>]` (B254: the gong, the storm shrine and the calm stone worked by hand, and the Debug page's time and storm rows): `../unity/docs/islands-and-land.md`.
- `measure/land/hut.mjs [--hour h] [--film <folder>]` (walking into a hut, B234): `../unity/docs/islands-and-land.md`.
- `measure/land/kit.mjs` and `measure/land/kit-shots.mjs <folder> [boats|wreck|village|huts]` (the building kit checked in play, and a picture of each built thing): `../unity/docs/building-kit.md`.
- `views/shots.mjs <folder>`: screenshots aboard each boat and from the overview
  camera; leaves Play mode stopped.
- `python tools/views/sheet.py <folder>`: a contact sheet of a folder of
  screenshots (`sheet.png`).
- `make/reopen.mjs close|open|restart`: this clone's Editor quit by its pid and opened again without the hang on
  "Recovering Scene Backups" (a stale scene backup set aside, T26; `../unity/docs/editor-driving.md`).
  `work/stack.mjs --unity` sets the backup aside the same way.
- `work/backlog.mjs`: the backlog, kept as GitHub's issues (T72): `next`, `take`, `show`, `set`, `report`, `add`, `need`,
  `tree`, `check`, `fetch` (`docs/work/how-we-work.md`, "The backlog is GitHub's issues"); `lib/tasks.mjs` reads and writes a
  task's issue and keeps the copy in `.cache/backlog.json` (not in git); where GraphQL is refused (a cloud session) it reads by REST, and a refused write says what to put in the report instead (T106, `work/backlog-rest.test.mjs`, a stand-in gh by `BACKLOG_GH`, the copy by `BACKLOG_CACHE`). Two agents at it at once (`work/backlog-races.test.mjs`, a stand-in gh that keeps its issues and lets a test act as the other agent between two calls): `add` reads the task issues back after making one (by label, not GitHub's lagging search), and when another holds the same id the lower issue number keeps it and the later is renamed to the next free id of its letter, said on stderr; `api()` posts again after a 5xx only a write that is safe to repeat (`again`), and a create (`made`) is first looked for, so a 502 to a post GitHub did make makes no second issue. `add` makes the issue labelled `type:draft-task` (no task to any fetch), puts it under its feature, and only then labels it `type:task`; a failure between says which issue it left and the same add again picks it up. `next`, `take`, `add` and `need` refuse only on a problem of the task in hand (the one named or added, and its needs), print the others as a warning, and `take` and `next` leave a task with a problem out; `check` fails on every one. `take` re-reads the chosen issue alone and skips it if it is no longer `status:ready` or has a `by:` label, adds its own `by:` label (not a replace of the labels), reads the issue back, and when another taker's `by:` is there too, the label the issue's events show went on first keeps it: the later takes its own off and goes on to the next task, never printing one it does not hold. `work/issues.mjs`: the board, the ideas inbox and
  the tree's check.
- `work/lint-install.mjs`: once a clone, has git refuse a commit that breaks the
  rules, and puts what the agent work behind each commit cost on it (`telemetry/install.mjs`, T103).
- `telemetry/commit-cost.mjs` (the hook's), `telemetry/task-costs.mjs` (per task and week: minutes, cost, cost a code line,
  the share merging and on checks), `telemetry/dev-speed.mjs` (per week from git alone), `telemetry/feature-costs.mjs`
  (by merge, the older one); `telemetry/costs.test.mjs` proves them on a made-up history: `docs/work/how-we-work.md`,
  "What a task costs", and `docs/work/dev-speed-baseline.md`.
- `make/release.mjs [alpha] [--channel nightly] [--dry-run [--feed <folder>]]`: packs the Windows build and publishes a
  GitHub release, the zip and, since T87, the updates (below, "Updates in small steps"). Builders never run it but with
  `--dry-run`. `make/release.sh` runs it under the old name. **Before it packs** (`lib/release-guards.mjs`, every
  refusal listed at once with what to do, `lib/release-guards.test.mjs` on stand-in clones and build folders):
  - the build folder's `build-stamp.json` (written by `make/build.mjs` after a build that worked, removed as one begins:
    the commit, the version, whether the tree had uncommitted changes) names HEAD, a commit with HEAD's very files (a
    `--no-ff` merge of a checked `develop` into `main` ships the build the checks ran on), or one since which nothing changed
    that a build is made from (`madeFrom`: the pictures and notes of a release come out of its build), and the version released
    (the nightly's: `WindowsBuild.Version`); an old build, a failed one or one never stamped is refused: build again;
  - the build's `licences.txt` names every package and program in it (below, `make/licences.mjs`);
  - nothing uncommitted; HEAD on a branch and on origin's copy of it (fetched first);
  - for stable, the branch is `main` (D54: a `release/` or `hotfix/` branch is merged into `main` and the merge tagged),
    and the tag is not on origin already.
  `--dry-run` makes the same checks against origin as last fetched and says what it would tag and upload; it packs,
  tags, fetches and uploads nothing. `--dry-run --feed <folder>` is the stand-in's rehearsal (`make/updates.mjs`): no
  checks, packed into a local feed. The stamp is left out of the zip and the packages.
- `python3 tools/make/icon.py [use raft|door|tern]` (#1726): Boat's icon drawn in three ideas into `docs/design/studies/an-icon/`; `use` lays one
  where the game, the launcher and the setup take it from (`make/icon.test.mjs`).
- `make/updates.mjs prove [--scale 1]`: the updates measured on a stand-in game (below, T87); `make/updates.test.mjs`
  holds, lets go, goes back and changes channel (about 70 s on the PC; skipped off Windows); with no network it judges the
  launcher by its own clock, the `+N ms` of `updates.log` from `asking the feed` to `starting the game` within its 2 s and
  500 ms, and the wall clock only for a hang (20 s), so a loaded machine does not fail it.

## Updates in small steps (T87, D39)

A player's copy is installed by `Boat-stable-Setup.exe` (Velopack's; into `%LOCALAPPDATA%\Boat`, a Start menu and a
desktop shortcut) or unzipped from `Boat-stable-Portable.zip`, and started by the launcher beside the game,
`BoatLauncher.exe` (`tools/update/Launcher`, plain .NET 10, one self-contained file of 12 MB; Velopack 1.2.161):

- **At start** it reads `updates.txt` (beside `current\`, kept across updates; it writes it the first time, a line each:
  `channel: stable|nightly`, `stay on: no|<version>`, `go back: no|yes`), asks the channel's feed (the URL in `feed.txt`
  beside it, written by `release.mjs`) for at most 2 s, takes a newer version under 32 MB at once in small steps (the
  delta), restarts into it, and starts `Boat.exe` with `-update-line "<what it did>"`. A bigger one (a channel change, or
  a copy more than ten versions behind) or a late answer is downloaded while the game runs and taken at the next start.
  No answer, or no network: the game starts as it is. `updates.log` beside it says what each start did, each line
  stamped `+N ms` by the launcher's own clock (`asking the feed` when its wait for the feed begins).
- **Before an update** it keeps the version it is on in `kept\` (its full package), so **going back** needs no network:
  `go back: yes` (or `--back`) starts that version and writes `stay on: <it>`, so the bad one is not fetched again.
  **Held** (`stay on: <version>`, or `--stay`): no check at all. **Let go**: `stay on: no` (or `--let-go`).
- **Holding Shift while starting Boat** asks in a box: go back, stay on this version, or just play (held: take updates
  again). `--channel <c>`, `--feed <folder|url>`, `--check-seconds`, `--now-at-most <bytes>` are for tools; any other
  argument goes to the game.
- **Saves and settings** live in `%USERPROFILE%\AppData\LocalLow\anweather\Boat`, which none of this names or touches;
  Velopack replaces only `current\`.
- **Versions:** stable is `WindowsBuild.Version`; nightly is the next patch's `-nightly.<yyyymmdd>.<hhmm>` (UTC), after
  the release before it and before the next.
- **Packing:** `release.mjs` copies the build (never changes it; `DoNotShip` folders, `.tour-built` and `build-stamp.json` left out), puts the
  launcher and `feed.txt` in, and runs `vpk pack` (vpk 1.2.161, installed into `.cache` the first time, never machine-wide; the launcher
  and the stand-in are built into `.cache/update/` by `dotnet publish`, packages into `.cache/nuget`,
  `tools/update/NuGet.config`). For stable it fetches the newest published release's full package on the channel for
  the delta (5e's rule: never a draft), creates the release with the zip and the packages, then uploads
  `releases.stable.json`. For nightly it keeps one rolling release `nightly` on the feed repository, the last five versions
  in its feed. The feed repository is `feedRepo` in `lib/updates.mjs` (`BOAT_FEED_REPO`): players' copies read its
  releases without signing in, so it must be public.
- **The stand-in** (`lib/updates.mjs` `makeStandIn`): the 244 files of R24's build as a release ships them at their sizes
  and about their compressibility (`tools/update/game-shape.txt`; 202 files of 0.0.12's zip before R24), a tiny `Boat.exe`
  (`tools/update/StandIn`) that logs which version started and what the launcher said, and a code change between versions
  (`Boat.Player.dll` and `level0` new, a twentieth of `sharedassets0.assets`): since the code split (R17 to R24) a change
  replaces one of the game's assemblies, not the whole 1.7 MB `Assembly-CSharp.dll`.
- **Unity's half:** `UpdateLine.cs` (in the game's `Save/`, which `Launcher.csproj` links) reads `-update-line`, and
  `StartNotice` puts it with the save's refusal (B337, tested in `core/Tests.Save/`); the menu shows it (`Menu/PauseMenuStart.cs`).

## The storm sea's look (`tools/sealook/sealook.mjs`)

For trying how the storm sea looks before the Editor is opened. Two halves over the game's own sea code:

- **The numbers** (`core/SeaLook`, plain .NET): `StormSea` is `SeaWaves.WindSea` and `Set` with the look's
  knobs on them (at the defaults it is the game's sea to the bit, `SeaLookTests`); `Measure` reads the drawn
  surface at a moment and four buoys over half an hour.
  - `node tools/sealook/sealook.mjs stats [knobs]`: the height, steepness and Q; the share of the surface steeper than
    20 and 30 degrees and its 99th percentile; the share folding (the foam's Jacobian, 0.46); how far crests run
    across the waves' way, in wavelengths; the buoys' highest third, highest wave, steepest wave and how many
    high waves come in a row; and the sets as one on deck counts them (ripples under a tenth of the sea's height not counted as waves):
    waves a set over their mean height, the lulls' waves and seconds. `compare [knobs]`: the game against the knobs at wind 3 to 6.
  - Knobs: `--wind` (5.05 a great storm's sea), `--spread` (the ways' spread narrower above 1, times the game's own narrowing above wind level 4, B157), `--width` (the
    spectrum's peak, 0.09), `--hs`, `--length`, `--q` (times the crests' sharpness), `--q-max` (its cap, 4),
    `--swell`, `--swell-length`, `--swell-turn`, `--sets` (times the storm's sets, B158; 0 none, the sea as it was), `--seed`, and
    `--size`, `--step`, `--time`, `--minutes`.
  - On 2026-11-19, a great storm (seed 1): crests run 0.8 wavelengths (a real storm sea's run 2 to 3), 1.1% of
    the surface over 30 degrees, 2.2% folding, high waves 1.5 in a row (no sets). `--spread 3` runs them 1.4
    wavelengths; `--q 1.6` folds 12%. `--width` hardly moves the sets: the bank's bands are 1.55 times apart,
    too few near the peak to beat into groups.
  - On 2026-11-20 (B157), the game's own storm sea narrowed (`SeaWaves.WaysNarrowing`): a great storm's crests run
    2.4 wavelengths, folding 2.1%, 3.1% of the surface over 30 degrees (the slope's 99th percentile 37 degrees, 30
    before); wind 4 and below unchanged.
  - On 2026-11-20 (B158), the storm's waves gathered into sets (`SeaWaves` set bands): at wind 5.05 a buoy counts 5.4 waves a set
    (2.6 before), lulls of 5.9 waves, 49 s (2.8, 22 s), high waves 2.95 in a row over the highest third (1.46); crests run 2.7
    wavelengths (2.4), folding 1.7% (2.1%), 1.6% of the surface over 30 degrees (3.1%; slope 99th percentile 32.5 degrees, 37.3
    before), the steepest drawn wave's a k 0.080 (0.091), the buoys' steepest single wave H/L 0.214 (0.195). `--sets 0` gives the sea before.
- **The bench** (`tools/sealook/`, three.js): `node tools/sealook/sealook.mjs bench [knobs]` writes the bank
  (`data.js`) and serves the page on http://127.0.0.1:8137/ (`serve` serves it again without building).
  `spectrum.js` is the sea's sums again in JavaScript, so the knobs move it live; the panel says whether it
  matches the core's (`spectrum.test.mjs`). The water's light (light through thin crests, lightning, foam where
  the surface folds, spray off breaking crests, the grade) is the bench's own, not `Sea.shader`'s: a guide to
  port, not the game's picture. Views, presets, a flash button, "Copy" for the `stats` line of the knobs on
  screen, "Save picture". The URL takes `preset`, `view`, any knob by name, `lit` (a held flash), `time` and
  `bare` (no panel), for headless pictures. `node tools/sealook/sealook.mjs refs <images...>` puts reference pictures
  beside the sea (both `data.js` and `refs/` stay out of git).

## On the PC and the Mac (T02)

The tools run the same on both. `tools/lib/machine.mjs` is what differs:
the build's place and menu (**Boat > Build Windows** into `Builds/Windows` on
the PC, **Boat > Build Mac** into `Builds/Mac` on the Mac; not in git),
starting and stopping it, the save folder and the build's settings.

**A stale pipeline library is cleared before a build starts (T95).** On the PC `startGame` deletes Direct3D 12's
pipeline library (`dx12_pso_cache_lib.bin` in `%TEMP%/anweather/Boat`, a cache, not a save) when the build that made it
is not the one starting (its marker against `boot.config`'s `build-guid`) or it is past 16 MB: one grown over many builds
crashed the game as it quit (`clearStalePsoLibrary`; `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`).

**The player's own saves are never touched (T73).** Every game a tool starts (`startGame`, `runGame`) is given
`-new-game` (B445: it never continues a save by itself; `-continue` among its arguments asks it to) and
`-save-folder unity/Builds/saves/<tool>-<n>`, made afresh, and keeps its save, pace, notes and settings there
(`World/GameFolder`: with a folder given the settings are a text file in it, not the registry or `defaults`); a tool
may pass its own `-save-folder`, never inside the player's folder (`refuseUserSaves`). The Editor keeps its own in
`unity/Builds/editor-saves`, which the Editor tools that save and load empty before and after
(`clearEditorSaves`). Nothing copies, moves or deletes the player's folder any more; `work/own-saves.test.mjs` fails any
tool that names it but `machine.mjs`, which names it only to refuse it; since T121 it also fails any game code but
`World/GameFolder.cs` that names `persistentDataPath` (a measurer's start option with no folder given takes
`GameFolder.ForTool`: under the save folder a tool gave, else the Editor's own, else `tool-runs/` beside the build; before,
`CityPassage` and `CityVisit` fell back to the player's folder), and any tool that starts the build but through
`startGame` or `runGame` (which give it its own `-save-folder`). Unity's own bookkeeping in the build's
registry key (its window size, session count) is still written by every start. Unity's own analytics are off (T74: the Unity
services' connection, engine diagnostics and hardware statistics off in `ProjectSettings`, the analytics module out of
`Packages/manifest.json`). `node tools/work/players-folder.mjs take <file>` lists the player's folder (names, sizes and
times, never its contents; `playersFolderListing` in `machine.mjs`) and `compare <before> <after>` says what changed:
the proof that a run left it alone, run only with the user's leave (a builder was refused reading it, 2026-11-24).
`tools/lib/editor.mjs` drives the Editor, always this project's by
`--project-path`, so another open Editor is never sent a command.

## One tool driving the Editor (T37)

`make/compile.mjs` and `make/build.mjs` write their pid to `unity/Temp/boat-driver.json` (`lib/driver.mjs`). A run that finds
another's file whose node process still runs (a shell stopped under it, which does not stop the node it started)
ends it and what it started, by its pid (`taskkill /T` on the PC), then goes on; the file goes when its tool ends. A
build removes a stray `unity/Assets/Resources/PerformanceTestRunInfo.json` (an interrupted build's) before it starts
and when it ends. `lib/driver.test.mjs`.

## The graphics lock (T07)

The PC has two clones with an Editor each, sharing one graphics card, one save
folder and one settings key.

- `tools/lib/lock.mjs` is a machine-wide lock: the file
  `boatgame-graphics.lock` in the user's temp folder
  (`%USERPROFILE%\AppData\Local\Temp` on the PC), naming its holder's folder,
  tool, pid and start time.
- Taken before they begin by every tool that draws, films or measures frames (those that import `lib/lock.mjs`: the bench,
  the views and films, the guards, most of `measure/`), `measure/land/flax.mjs` and `measure/land/loom.mjs` too (T09: they save),
  `measure/sea/surf.mjs` for its `shots`, `measure/weather/pace.mjs` with pictures (`sizes`, `seas`, `horizon` with a folder)
  and its `net`, `save`, `calmsave` and `fogsave`, `make/net.mjs` and `check/tour.mjs` (its slowest frames are
  measured through the whole run, and its load would spoil a bench beside it).
- A tool that finds it held prints
  `graphics lock: waiting for <folder> (<tool>, pid <n>) since <time>` and
  waits, then `graphics lock: taken at <time>, after waiting ...`.
- Freed when the tool exits. A holder that died is taken over at once (its pid
  gone); one that stopped beating (every 30 s) after 20 minutes.
- **Waiters go in the order they asked (T69):** each waiter writes its place in `boatgame-graphics.lock.queue/`
  (named by when it asked, beaten as it waits) and takes a free lock only when no live waiter asked before it, so a
  tool that frees the lock and asks again (the slow set's next guard or step) goes behind the one that waited; a
  place whose pid has gone, or that has not been beaten for a minute, is dropped. A waiter held back so prints
  `graphics lock: waiting for <folder> (<tool>, pid <n>), which asked first`. `views/views.mjs`'s take frees the lock when
  its pictures are taken (before T69 a guard's take kept it held to the end of the guards).
- A tool started by the holder shares it (`BOAT_GRAPHICS_LOCK_TOKEN`);
  `BOAT_GRAPHICS_LOCK` names another file (the tests).
- **Windows refuses for a moment (T70):** a lock file just freed by another process can refuse its making
  (`EPERM`) or its delete (`EBUSY`) for a moment on Windows; a waiter asks again every 25 ms and a holder freeing it
  asks again every 10 ms, each for up to 5 s before the error is let through (`tryCreate`, `unlinkPatiently`). Before
  T70 the waiter threw and a refused delete left the lock behind its holder.
- A stuck lock: read the file, and delete it only if its pid is not running.
- Compiling, the tests and an import are not locked.

## The scripted run (`tools/check/tour.mjs`)

Has it got harder to play, or worse. It plays the same test scenes every time
and writes a line of numbers for each to the machine's own kept file, then
shows what changed.

- Kept files, chosen by `tools/lib/machine.mjs` (T03; the two machines' runs
  differ): `tools/check/tour.txt` (`tools/check/tour-quick.txt`) on the PC,
  `tools/check/tour.mac.txt` (`tools/check/tour-quick.mac.txt`) on the Mac. A file named
  on the command line is used as given. Commit your machine's file.
- The test scenes: walking the beach, one's own body in one's own view, the
  first crossing (the first trip, `../unity/Assets/Boat/Scripts/Land/CLAUDE.md`), leaving the starting island,
  leaving the village by oar and by sail, the open sea, tied at the dock, over
  the side and back aboard in fair weather and in the storm, the storm holding
  on and not, swimming at the raft, lost 300 m from it in the open sea and
  washed up (B11), the open sea before the wind under the raft's own sail and
  then the woven one (B10, scene 16, the whole run only).
- What `Measure/Probe` (the measurer) gives each: how far the raft got and
  whether in the intended direction, aground, tilt, how the sea carried it,
  aboard, the slowest frame, the view inside something solid or one's own
  body, the crossing's minutes (and for the first crossing the hour it set
  out and landed and the sun's height then, B106), and the sound (`../unity/Assets/Boat/Scripts/Sound/CLAUDE.md`).
- **Slow frames named (C174):** in a scripted run every frame of 100 ms or more puts a `SLOW <leg> frame <n>: <ms>
  [<dearest parts>] gc <collections>` line in the log (`Probe`, `Cost.DearestSince`), so a leg's slowest frame says
  what it was.
- **The start aboard (B134), line 0 of both runs:** before the run the game is
  started once more with `-aboard -tour-start`, as the Editor starts (aboard the
  raft off the village, the raft as the scene lays it, never set upright), and
  the raft is watched 30 s (`TourRunner.StartAboard`): how far it tipped, and by
  3 s, and whether you stayed aboard. Tipped to 15 degrees or thrown off, the
  line ends "NOT upright" and `check/tour.mjs` exits 1. Not with `from`.
- **The game runs it itself in a build** (`Measure/TourRunner`, `-tour <file>`):
  the game clock is scripted from the first frame (one physics step a frame,
  the shared clock from a fixed moment, the islands' ground made in the frame
  it is asked for), so it runs about five times faster than real time in a
  small window, needs no Editor between steps, and **every run on one build
  gives the same lines** (B42: the file's last line, a hash of every line but
  the slowest frames and the wall time, is the same).
- The build is made first only if something it is made from changed (B1393): the stamp
  (`.tour-built`) keeps a hash of `unity/Assets`, `unity/Packages`, `unity/ProjectSettings`
  and `packages/` as git sees them (the commit's trees, the uncommitted changes and new
  files, a deletion too; `lib/tour.mjs` `buildSource`), and a file git ignores still counts
  by its time; if that build fails, it stops: build by hand.
- `check/tour.mjs quick from 1200`: the world's clock begins there, the first
  crossing in later weather (B35); its lines go to `Builds/tour-from.txt`.
- `check/tour.mjs [quick] repeat <n>`: runs it n times and prints, line by line,
  whether they agreed and the spread where not (`tools/check/tour-spread.mjs`; the
  runs in `Builds/repeat/`); a line or the one number differing exits 2 (B400), and so does a run with no closing line,
  whatever the others say (two runs that crashed at the same place agree and still fail). The nightly runs `quick repeat 2`
  on its build, the check `tour twice`.
- **A run the game did not finish (B400):** one not done in 1500 s of the clock ends "cut short" before its one number
  and `check/tour.mjs` exits 1; so does a run the game left without its closing line (`(the tour took ...)`, or
  `errors in the log` for `-tour-swim` and `-tour-wrap`) or with an exit code not 0, a crash or a quit partway: it ends
  "the game stopped before the end of the run", its exit code and its last line (`lib/tour.mjs` `closed`, `runEnding`;
  the `from` and `times` runs too); and so does line 9 saying "the mast held" (the first trip's gust did not break it, B398).
- `check/tour.mjs quick times <x>`: the whole game x times as fast a frame
  (`Builds/tour-times.txt`).
- **A tool that starts the build says which game it wants (D66):** `startGame(playing(oldGame, [...]))` for the game of before (`-nothing-new`: whatever compares), `playing(normalGame, ...)` for everybody's (`-all-new`); `lib/machine.mjs` refuses a start without a word. `--game -all-new` or `BOAT_GAME_ARGS=-all-new` turns the word round for any of them.
- `BOAT_GAME_ARGS` adds its words to every copy of the build a tool starts (`lib/machine.mjs` `startGame`): `BOAT_GAME_ARGS=-home-village-made node tools/check/guards.mjs arrive` runs a build guard on the village as made, for a before and after.
- `TOUR_ARGS` passes more to the game. `TILT` lines in `Builds/tour.log` say
  when and how each new worst tilt came.
- Run it after a change to the raft, the sea, the islands or the player. It is
  the cheap check: run it before looking at any picture. Its storm scenes are
  chaotic and prove less than the calm ones.
- A clone without the robot figure (it is not in git,
  `../unity/Assets/Boat/Scripts/Play/CLAUDE.md`) leaves out of its lines how
  near one's own body came to the view. The Mac's clone has had it since B84
  (2026-11-18: its models and motions only, no scripts: the pack's editor
  scripts need Cinemachine and stop the Editor compiling).
- The old scripted run driven through the Editor: `node tools/check/tour-editor.mjs`
  (ten minutes).

## Frame rate

- **Another Editor beside it (T09):** `measure/bench.mjs` waits while any open Editor is in Play mode (it halved the
  numbers) and names each one left open (an idle Editor costs the sea views about 8%; `tools/lib/beside.mjs`).
  `swell-sea` is `fair-sea` over the swell the game draws (1.1 m, 177 m; the other views keep 0.6 m).
- **No `-picture-grows` in a bench:** with it the game begins at two thirds of each side with no samples and grows
  while it is played, so a run of one or two views times a smaller picture than it says (the log's `EDGES` line says
  which). Without it a bench draws the whole picture with four samples, the dearest there is. A run cut short from
  outside writes the views it had finished and no word of it: look that every view asked for is in the table.
- **Judged on a build, not in the Editor:** `node tools/make/build.mjs`, then
  `node tools/measure/bench.mjs [width height] [out.csv] [more arguments for the game]`
  (default 2560 1440): the table of 39 views (`FrameMeter`,
  `-bench <file>`). B17 added the starting island's beach, the village and the
  dock at night, under water over the reef, the storm and the surf; B09
  `flax`, 3.5 m from a stand of it, and `-no-flax` the same view without;
  B74 `glass` and `glass-night`, the water held glass (`CalmWater.held`)
  in no wind, by day and at night; B66 `fog-sea`, `fog-island` and
  `fog-night`: `fair-sea`, `island` and `torch-night` in a fog held at its thickest.
  251 to 485 fps at 2560x1440 on an RTX 4080 Super before T06; since T06, the
  median of three runs on the PC 266 (`island`) to 528 (`looking-down`); about
  ten minutes (6 s to settle and 10 s measured a view); a window opens. The target is 60 fps on an RTX 4070 at 1440p.
- **What held a view back, and what the PC did beside it:** `measure/bench.mjs` watches the PC while the game runs
  (`lib/watch.mjs`, `<out>.pc.csv`: the card's load, heat, clock, power and memory and the processor's load and its
  busiest thread once a second, on Windows the processor's clock and the other programs over 5% every five) and ends with a line a view,
  CARD, PROCESSOR or BOTH (within a tenth), told by the milliseconds and not by the load, for one full thread of 16
  reads as 6%; then the hottest, what held the card back, what else was busy, and a WARNING when the card's clock fell.
  `node tools/measure/watched.mjs <results.csv> ...` says it again of kept runs; `--unwatched` leaves it out. The
  processor's temperature is not there: Windows gives it only to a driver with administrator rights, and its clock tells
  the same. Before the first view the bench waits until
  the game's workers are quiet (`Measure/WorkersQuiet.cs`: the game under 45% of all threads for three seconds, 60 s at
  most) and writes how long into the table (`# waited`); lines and nights timed before that are named and not compared.
- **Each view draws the weather it names (T06):** `Scripts/Measure/BenchViews.cs`
  gives each view its weather beside its place and clock (the wind, the cloud,
  a storm overhead or one in sight at a distance and bearing, the swell), set
  directly and not from the seed's storms, the home waters or the pace, so a
  change to when storms come does not move its number. After the table the tool
  prints the weather each view drew (from the sky as drawn: the wind, the
  cloud, the veils, rain, a storm overhead, the nearest storm).
  `-bench-own-weather` draws the seed's weather instead, as before T06. With
  the home waters at 0 and 1 and storms every 1.5 and 3 days every view drew
  the same weather and its median of three stayed within 3.5% of the others.
- **In the seed's own weather, and under way (T94):** two views draw the sky from the seed's weather instead of a held
  one (`BenchView.ownSky`): `village-weather`, from the dock's head toward the village by day, the sea as `Fair`; and
  `under-way`, aboard the raft cast off with its sail full (`BenchView.underWay`, `BenchScene`), so the sky's
  own weather work (its bake, its fog, its storm swell) and a boat moving show in a line (B71 found an 8 ms bake no
  view saw). They come last in the run, so the raft under sail does not move the views before them.
- **An idle Editor beside a bench** should draw nothing out of Play mode. If
  every view falls to about 100 fps, look at the Editor's use of the graphics
  card (B58's view drew without end until it was fixed).
- **Arriving at an island (T36):** `-bench-views arrive-home,arrive-wreck,arrive-forest` (named only; not in the
  plain run): the view comes in at 60 m/s from 5.2 km to 1.4 km off the island, so the island is raised in the
  run; read the `worst_ms`, the `over_16.6_pct` (the share of frames over a sixtieth of a second, T75) and the hitches over 16.6 ms (each `when:ms`, then `[part:ms]`, the dearest `Cost` name in that frame when it took 1 ms or more, T75, marked `gc` when the collector ran in that frame and `w` when
  an island was being made or raised on a worker then, I13) (`../unity/docs/islands-and-land.md`). `-bench-arrive "<name>@<x>,<z>;..."` adds arrivals at any island by its centre, from 5.2 to 1.4 km off its
  reach (I07: the island maker's islands with `-made-islands`).
- **A long frame's parts (T83, T81):** each hitch names the frame before it by the player loop's phases
  (`Play/FramePhases.cs`, `{before:<ms>_steps:<n>_<phase>:<ms>...}`): `start`, `early`, `physics`, `pre`, `update`, `late`, then
  the end of the frame split where the drawing is: `draw` (the engine's late work up to rendering), `render` (the rendering
  on the main thread), `present` (handing the frame on), `after`, and `wait` (the next frame's start waiting for the last
  frame's presentation, `TimeUpdate`). Some frames later the engine's own timing of that frame follows as
  `@<when><frame:..,main:..,wait:..,render:..,gpu:..,submit:..,present:..,done:..>` (`FrameTiming`, matched by its length;
  `submit`, `present` and `done` are ms from the frame's start to the render thread's first submit, its present and the
  frame's end). A development build (`unity command eval "WindowsBuild.BuildDevelopment(); return 1;"`, into the same
  folder: build again with `make/build.mjs` before any kept number) also adds `|<marker>:<ms>,...|`, every profiler marker
  timed over 0.5 ms in the last eight frames whose name holds Present, WaitFor, Shader, PipelineState, Upload,
  CreateGPUProgram, AwakeFromLoad, GC.Collect, Readback, Flush, Fence or Residen (`FRAME PHASES watching` in the log).
- **A charm's cast (B378):** `-bench-views fair-sea,cast-meteor` (also `cast-wave`, `cast-bolt`, `cast-berg`; named
  only) casts that charm's spell from the view's eye 80 m ahead on the sea and times every frame 5 s before, through the
  cast and 30 s after (`Measure/BenchCast.cs`): `<out>.casts.txt` gives each stretch's frame and main-thread mean, p95
  and worst and our dearest costs, `<out>.cast-frames.csv` every frame. Run each cast in a game of its own (its first
  making counts). The table of 2026-12-06: `docs/design/reports/charm-casts-frame-rate-2026-12-06.md`.
- **Sailing toward a generated island (I15):** `-bench-sail "<name>@<x>,<z>;..."` flies the eye from 15 km to 0.5 km off
  its reach at 120 m/s (`-bench-sail-speed`), and each 250 m writes to `<out>.seen.txt` whether anything of it was drawn
  (its far shape or its raised ground) and how many pixels it stands over the horizon (`Reach.PixelsOver`), against
  its plan's peak; a sample where the peak would stand 1.5 pixels over and nothing but its outline, or nothing, is drawn a
  pixel high is `UNSEEN`, and each sail's last line (`#`) counts them. `-bench-sail-past` sails on past it instead, 0.5 km off its reach, from 15 km before
  its middle to as far beyond, looking at it (I14), and the `#` line gives the managed heap at the start and the end;
  `-bench-film <folder>` films each sail from the deck (`<folder>/<view>/`, `FrameMeter.Record`, 6 pictures a second or
  `-bench-film-rate`): a filmed run's frame times are not the bench's. Since I16 a sail waits at each end until the island
  maker's worker has nothing left to make near the eye (up to 60 s) before it weighs the heap, and the `#` lines say what the
  maker, the far view, the raising and the birds held then; `-bench-weigh` lets each go in turn after the last sail and
  weighs the heap after each (the end of the run: no view may follow it).
- e.g. `node tools/measure/bench.mjs 2560 1440 "" -bench-views fair-sea,island -bench-seconds 20`;
  run that from Bash, as PowerShell drops the `""`.
- A run is judged as the median of three no more than 7% below the tip's (the
  PC's own noise is 4 to 7%; `docs/work/how-we-work.md`). `--rounds 3` (T62) runs the game three times
  (`out-1.csv` to `out-3.csv`, logs `bench-1.log` ...) and holds each view's median of the three to its kept line:
  the way a batch measures (`node tools/measure/bench.mjs 2560 1440 unity/Builds/<batch>/bench.csv --rounds 3`).
- **The kept lines (T55):** `tools/measure/bench-lines.txt` (the Mac's `measure/bench-lines.mac.txt`) holds a line a view, the median
  of three runs of a tip's build at 2560x1440 with no Editor open (`node tools/measure/bench.mjs lines a.csv b.csv c.csv`
  prints it). Run at that size, `measure/bench.mjs` sets each view against its line and fails (exit 1) when one is more than
  7% under it; the nightly judges its round against the lines too, not against the night before, so a slow slide of
  5% a night fails on the second night (`lib/benchlines.mjs`, `benchlines.test.mjs`). The lines move only by the
  curator's commit; a builder says what moved and why.
  A view with a kept line and no row in the table fails (NOT measured; with `-bench-views` only those asked are
  expected), as does a game that did not end cleanly; the nightly names each view not measured and never calls a
  failed bench "held to its lines" (T59).
- **Memory a view (#1277, #1278):** `-bench-memory` writes `<out>.memory.txt` after each view (`Measure/BenchMemory`): Unity's memory counters (by kind only in a development build), the 25 largest textures, render targets, meshes, shaders and sounds, and the readable meshes by owner with how much a collider reads, then those on no renderer or collider found (an island's and a city's parts are made DontSave, which `FindObjectsByType` does not find) by name. Since X50 an island's and a great city's drawn meshes let go of their main-memory copy once their colliders are made (`Frame/MeshCopies`): at home 230 to 133 MB of readable meshes, at the city's quay 617 to 157 MB. The process's own numbers come from outside (`Get-Process`). On the PC about 10 of a build's 12 GB is the NVIDIA driver's shader cache mapped in (`docs/research/experiments/1277-build-memory/README.md`).
- **Garbage a frame (T84):** beside the table `<out>.garbage.txt` gives each view's bytes of garbage a frame and the
  collector's runs a minute: `bytes_a_frame_profiler` is the profiler's own count ("GC Allocated In Frame"), read only in a
  development build (`WindowsBuild.BuildDevelopment`, then `make/build.mjs` again before any kept number), -1 in a plain
  build; `heap_growth_a_frame` (the managed heap's growth over every frame with no collection) is a stand-in in any build
  (T92: before, it was the growth over only the frames in which the heap grew, which the heap does in blocks of about
  4 KB, so it read 4.5 to 6 KB a frame in every view whatever the garbage; now it reads within 15% of the profiler's count);
  `bytes_a_frame_thread` reads 0 in Unity's runtime. A busy machine does not change them. On 2026-11-25 (T84) at 1280x720:
  `aboard-fair` 29.5 KB a frame, `wreck-beach` 29.4 KB, `forest-under` 45.8 KB, the collector 326 to 396 times a minute.
  **Where it comes from (T84):** in a development build `-bench-profile <folder>` writes each view's profile with the
  allocation call stacks (`<folder>/<view>.raw`, `-bench-profile-frames`, 300) after its measured seconds, so the count
  above is not touched; `tools/measure/garbage-sites.cs`, run in the open Editor with `GARBAGE_RAW` and `GARBAGE_OUT`
  replaced by the `.raw` and a table's path (`sed` then `unity command eval --result-only --timeout 600 -- "$code"`),
  writes every `GC.Alloc` summed by the marker over it and its call stack, bytes a frame, largest first. A long view such as a
  sail-in is profiled where its garbage is with `-bench-profile-from <seconds>` (or `begin`), which starts the
  profile that far into the view, during the measured seconds (B532: the ice wall's garbage was mid-sail, not at the end).
- **What costs the main thread:** every Update, LateUpdate, FixedUpdate and
  OnGUI of ours opens with `using var cost = Cost.Of("Class.Method");`
  (`Scripts/World/Cost.cs`); the benchmark writes each view's costs beside its
  table (`<name>.costs.txt`). Give a new component's updates the same line. `node tools/measure/dearest.mjs <name>.costs.txt [20]`
  prints the dearest over all the views; bench with `-all-new`, or it is the game of before that is timed.
- **A flicker or a hitch:** `node tools/views/film.mjs <folder> [seconds, default 10]`
  films Play mode (small pictures thirty times a second and `frames.csv`,
  `FrameMeter.Record`) and prints where the picture jumped and came straight
  back. Stills can't show these.
- **A storm's look in motion:** `node tools/views/film-weather.mjs <out.mp4> [options]` (B125) holds a
  weather (`--wind` level, `--toward`, the sky's `--storm`, `--sheet` and `--size`, or a fair sky, `--fair` (B179), `--hour`, `--clock`),
  films from the raft (`--raft x,z`: the camera that follows it, the raft moved that far first, default
  700 m off the village; `--deck` from the player's own eyes standing on it, B192) or a still place (`--at x,y,z`, `--yaw`, `--pitch`), the view turning `--turn`
  degrees a second, `--seconds` (12) at `--fps` (30) frames a second of the game's own time however
  long each takes to draw, after `--settle` seconds of play (45 from the raft: a raft set down in a gale
  is knocked over and rights itself, B136); then makes the MP4 with ffmpeg (`--crf`, 26: 12 s at the
  Game view's 1280x720 is 3 to 6 MB) and keeps the frames beside it. `--measure` (B140) counts once a
  second the round spray specks within 90 m of the eye (and those over 0.3 m), the streaks, and the raft's wake
  foam within 40 m (its area, how far from the raft it reaches, and its area over that reach as its width) into
  `measure.txt` with the frames, and prints them and their means. `--flash <km>@<bearing>` (B144) holds a
  lightning flash at full strength that far off the eye the whole film (`Lightning.Held`). Takes the graphics lock and
  leaves Play mode stopped. E.g. rain ashore:
  `node tools/views/film-weather.mjs out/rain.mp4 --storm 0.8 --size 0.5 --at 0,6,300 --yaw 200 --turn 15`.
  **A storm met at sea (T25):** `--met <s>` holds no weather: after the settle the seed's own next storm is
  brought over the raft that many game seconds on (`WeatherAhead.StormIn`, by moving the weather's start, so
  it is the seed's storm, D2), and it comes as one meets it at sea, its signs first (`signMinutes`, 15, before
  it); `--every <n>` keeps one frame in n, a time-lapse (`--fps 30 --every 30`: a picture a game second, the
  film played at 30). E.g. from its first sign: `--met 960 --seconds 1140 --every 30` (the wind, the sky and the storm the seed's own).
  **The far sea from the deck (T25):** `--far` with `--raft`: the eye where one stands at the bow, 1.7 m
  over the raft, held level and never under 1.2 m over the water, looking `--yaw` degrees off the raft's
  heading (the sail is behind), `--pitch` up; `--turn` turns it.

## Guards (T44)

Each playtest problem, and each thing a task's own tool once proved that still matters, is a **guard**: a pass or a
fail with a number against its limit. `node tools/check/guards.mjs [name ...] [--out <folder>] [--no-film] [--list]`
runs them one after another (each is a small file in `tools/check/guards/`, its first line saying what it measures),
prints `PASS` or `FAIL`, the number and the limit, and the time the set took; a failing guard leaves a short film (or
pictures) of itself in `<folder>/<guard>/`; `guards.json` there holds the results; it exits 1 on any failure. The
Editor must be open; the build guards need `node tools/make/build.mjs` first. `lib/guard.mjs` is what they share (Play mode
begun afresh, a film from one's own eyes or from a camera beside, another tool run as a guard), `lib/guard.test.mjs`
their tests. `FrameMeter.Record` turns its pictures the right way up itself where the graphics API captures them upside down
(`SystemInfo.graphicsUVStartsAtTop`: Direct3D on the PC and Metal on the Mac; T47), so no tool turns a film, and
`frames.csv`'s near, far and sky patches are where they say.

| Guard | Task | The number (limit) |
|---|---|---|
| `body` | B241 | how deep one's own body (each bone as thick as its limb) goes into the raft's logs, beams, mast or yard, at every hold worked, kneeling and seated (0.03 m) |
| `walk` | B245 | the walking pace the footing gives straight up the grassy hillside and up the path, against the flat path's (at least 0.95; the slowest tenth of samples, steps and edges, left out); and no grass drawn on the path |
| `jump` | B240 | the shallowest water a jump off the raft went overboard into (at least 1.5 m): toward the shore into 0.3 to 0.9 m (the raft anchored where it is laid and laid again until that water is under the jump, T49), out to sea into water over 2.5 m (which must still dive) and off the dock's head |
| `far` | B242 | how far half of a far shape is left on a clear and a grey day (`AirInPlay.Written.Seen`), against 0.0.10's 20.0 and 7.0 km (at least 1.8 times) |
| `horizon-black`, `horizon-flat`, `horizon-haze`, `horizon-near`, `horizon-block` | T54, T58 | the horizon set (T53) taken by the build once for the five, judged by `check/guards/horizon_rules.py` (`horizon-rules.mjs`) on every picture at 640x360, a near thing's with its outline masked and its picture without the thing as a plain view, a view by its worst picture; day is the sun's sine over 0.2, night under -0.2, dusk and dawn between. **Never black**: the share of the sea from 0.2 to 3 degrees under the line darker than a tenth of the haze above it on its own bearing (at night a third of the night sea's median from 3 degrees down) (0.002: every clean picture reads 0 but the dawn's grey sea, a quarter of the review's smallest black wave, 0.008); land left out where the view has a `-nosea` picture (`nosea=1`, the midnight views): what does not change by over 3 of 255 when the sea is not drawn is land, and a far island's silhouette at night is right (RULINGS 2026-12-07, F23, `landNotCounted`; a black void painted over the sea still fails). **Never untextured**: the largest patch of sea 0.3 to 10 degrees under the line (the whole picture with no horizon, only sea-coloured pixels) whose 3x3 second differences are all under half a level, clipped white left out, in square degrees (8: three times the largest clean deck patch, 2.6; the review's flat band reads 71, its smear 45), a patch under 10 of 255 by its own limit (200: grey nights read up to 127, a black band 283); at night and looking into the sun (the sun in the picture within 15 degrees of the line) the far band is not judged, from 0.3 degrees to 2 or to where the sea is 7 km off where that is lower (2.9 degrees from 500 m on the 2,000 km world): past about 7 km no wave is a pixel along the view, and with no daylight on it or under the glare it is honestly smooth (RULINGS 2026-12-07, F23, `farBandExcused`; by day it is judged as before). **The sea meets the haze**, on each bearing where the haze and the sea differ by 10: how far under the line the sea begins where the haze is the brighter (the 80th percentile, 0.5 degree: clean 0.33 at most, the review's 0.9-degree gap 0.83), how thick a band under the line is paler or darker than both by 10 (the median, 0.9 degree: clean storm foam 0.83, the spec's 1 degree fails), and at dusk, dawn and night how much brighter the sea 0.5 to 1.5 degrees under the line is than the haze as far over it (the median, 4 of 255: the sea reflects the sky with a reflectance under 1 and foam is lit by that sky, so a correct picture reads 0 or less, with a level or two of 8-bit noise; grey nights read 1.9 to 2.5). **The same with a near thing**: the worst 3x3 mean of the difference with and without the thing from its outline out to 12 pixels within 3 degrees of the line (16: the clean sail, mast and palm read 8.9 at most, 0.6 at most in five takes once the clouds are held still between the two pictures, T61; a 3-pixel halo 68), and the median difference everywhere else (2: clean 0, the picture 40 darker 40). **No blank block**: how high a block of one flat colour stands on the line, over half a degree, the mean across the width, the sun's own glow clipped white left out within 12 degrees of the sun where it stands up to 6 degrees over the line (pictures.json's `sunAt`; T61: hz-0618-fog's glow read 0.21 before; a block 20 degrees from the sun still fails, `--tamper`'s J; a run is not a block where the sky over it runs on from it with no edge, no step of 4 of 255 from one row to the next for 1.5 degrees over its top in the median of nine columns (T71: five let a star or a small cloud over a night storm's smooth glow count as its edge: hz-0000-storm 0.207 and hz-2000-storm 0.213 before, 0.105 and 0.116 after; `guards/fixtures/horizon/t71-*`), the sky there to see and not clipped white (where the picture holds under 2 degrees of sky over the line, looking down, the sky that is there is judged, and a run up to the picture's top runs on: B427, `alt-500m-down30`'s haze over the line, smoothed by our tone curve's shoulder since X36, read 0.28 to 0.32 with the 1.5 degrees over it out of the picture, 0.15 after; 0.20 with no tone curve), never from under the sea: T66, the night's smooth glow down to the line, F24's night views 0.24 to 1.18 before and 0.16 at most after; a block painted on that glow, `--tamper`'s K, still fails; nor by day where the bright haze darkens softly up into a cloud's grey base, no two rows holding three quarters of the change and nothing there brighter, #1518: the haze under a far bank or storm, which is what the noon views' 0.22 to 0.32 of 2026-12-24 were, not the storm) (0.2 degree: clean 0.16 at most, hz-0618-fog; the blank blocks of near-figure moment 3, 0.29 to 0.38; hz-1000-fog and hz-1600-fog 0.35, their even fog band at the line, 0.25 to 0.27 since F25, accepted by the user, RULINGS 2026-12-02, `fogBandAccepted`). A guard's number is the views that fail and are not in `check/guards/horizon-known.txt` (the views failing today, each with what its picture shows; moved only by the curator's commit; a line marked `@pc` or `@mac` after its rule holds on that machine alone, #1425; one whose next word is `noisy` may pass or fail without red and is named noisy either way, for a view whose own takes straddle the limit, the curator 2026-12-20), the views in it that now pass, and the views asked and not taken, not all made (`views.txt`) or missing a picture: each named. Views marked `high` (3,000 m) listed and not counted (D20). Failing pictures and heat maps in the guard's folder; `node tools/check/guards/horizon-rules.mjs [--from <take>]` prints every view against each rule (five columns) and exits 1 when a guard would fail, `--tamper <take>` paints the review's fifteen faults on the take's own pictures and says which rules each fails; `horizon-rules.test.mjs` does the same on `guards/fixtures/horizon/` and holds the audit's 74 clean pictures' numbers |
| `foam` | B407 | the whitecaps golden view taken three times in one run, the first straight after the start (`views/near/b407-foam-same-views.txt`): the largest mean difference of grey between two (2) |
| `rain` | B410 | the storm at dawn (`hz-0530-storm`) taken three times running (`views/far/b410-rain-same-views.txt`): the largest share of the picture over 10 grey levels apart between two (0.05%) |
| `viewsea` | B411 | a view given a wind taken first and after a storm whose sky drives the sea (`views/near/b411-view-sea-views.txt`): their mean difference (2) |
| `black-sky` | #1779 | the head turned at 200 degrees a second past home's island, one way and the other, as played (`views/far/black-sky-views.txt`): the black dots in the sky (0) |
| `alone` | T65 | the night to the north and the storm's edge taken alone and in the golden set: the larger mean difference (1) |
| `hands` | B208 | `measure/play/hands.mjs`: a wrist's worst distance from its grip (0.08 m) |
| `arms` | B319 | `measure/play/arms.mjs`: empty-handed aboard the raft, a gamepad made by the Input System holds the left trigger, the left bumper, the right trigger, the right bumper, then each side's two together; the other arm's wrist (the mean of every frame over six seconds, in the frame of the player's chest: the curator, 2026-12-12, the raft rocks more off the bigger home island) moves under 0.02 m and the pressed side's over 0.2 m; its checks not met (none). Before B319 the right trigger moved the left wrist 0.69 m and the right bumper 0.98 m, and the left bumper moved nothing |
| `fly` | B317 | `measure/play/fly.mjs`: both sticks clicked together (a gamepad made by the Input System) turn flying on where you stand (0 m moved, on the dock and on the forest island's beach) and off; the village to the forest island over open sea (29 s of game time at up to 363 m/s, from about 100 s at 60), "Stop flying" lands you on the island and drops you into the sea; its checks not met (none). Each leg also prints the wind in the ears' loudness while flying |
| `tied` | B226, T51 | `measure/land/landing.mjs tied`: still tied to its post at every sample over the minute after the load (as often as the Editor answers, about every 0.4 s on the PC), and how far its bow's cleat came past the rope's length from the post (0.25 m, `RopeGive`; the raft swings on its rope, so where it lies at one moment, 0.96 to 1.89 m from where it was saved, is not judged). `measure/land/landing.mjs tied --cut` casts it off after the load: the guard fails |
| `anchor` | B328 | `measure/boats/anchor-moved.mjs`: every boat's sea anchor streamed to its whole line, then "A ship by the dock" (the ship 200 m off it), each of the Debug page's places and a load after the ship was moved 150 m; each moved boat cast off if tied; the largest pull on a moved boat's line in the 10 s after (0 kN; before B328 1,666 kN) and her cone no more than 1 m past its stretched line (before, 154 m) |
| `sane` | B332 | `measure/boats/anchor-moved.mjs`'s whole run watched every frame: every boat afloat a number, inside the world and no faster than 60 m/s (`BoatSane`); the boat frames that were not (0) |
| `berth` | B282 | `measure/land/landing.mjs ship`: the least water under the ship's keel all along her at her mooring, when laid, as a save loads her and a minute on (at least 0.5 m) |
| `ship` | B315 | the build started wrecked (as a player starts it, `-ship-check <folder>`, `Measure/ShipCheck`): first the ship stowed at the start drawn nowhere (none of her parts), then the Debug page's "A ship by the dock" taken from the fresh start and after each of the page's eight places; a case fails with her object off, none of her parts drawn, under 0.5% of a view from her pier (she fills 1.8%), over 30 m from her berth or the player not aboard; a picture from her pier and one from one's own eyes each case. Before B315 all nine failed: the start turned every boat but the raft, the canoe and the own rafts off, the ship with them (none) |
| `dry` | B301 | `measure/boats/ship-dry.mjs`: the sea seen inside the ship from stands in her lower deck, down her hatch and in her cabin, in three seas, level and heeled 15 degrees: the build's own picture against the same moment with the sea hidden (`nosea=1`, `tools/views/near/ship-dry-views.txt`, `tools/measure/boats/ship_dry.py`), a 3x3 block all differing by more than 10 of 255; the most of a view (0.01%: what is left is a few pixels of frame-to-frame shimmer at board edges; before B301 the lower deck read 11 to 18%). F31: the hatch and cabin views turned further down so the open sea outside her, past her rail heeled and through the cabin's door, is out of them (0.7% of a view before, the sea outside); `measure/boats/ship-dry.test.mjs`: a pool painted on her floor still fails |
| `hut`, `gust`, `castle` | B234, B103, B224 | `measure/land/hut.mjs`, `measure/land/gust.mjs`, `measure/land/poured-castle.mjs`: their checks not met (none); the castle counts only the errors logged after its own Play mode began (T49) |
| `dock` | B246, B255 | `make/net.mjs <folder> 75 local dock --three`: three copies of the build, the bell struck, a raft brought to the berth, taken, towed off, a second brought and taken; the half-seconds any raft flickered on any copy (none) |
| `switches` | T49 | `make/net.mjs <folder> 120 local switches` (120 s since C174: two copies raising the grown home island start the shared clock about 50 s in, and the joiner lets the peg go at 46 s of it): the joiner lashes the autopilot peg, strikes the gong, makes an offering at the storm shrine, touches the calm stone and lets the peg go; the host sees each and the joiner keeps the host's hour; its checks not met (none) |
| `bell` | B255 | `measure/boats/bell.mjs`: the bell brings a raft to an empty berth and sounds flat while one lies there; its checks not met (none) |
| `arrive` | T36, T81 | `measure/bench.mjs`'s arrivals at the three islands at 1920x1080, with the generated city and gorge island sailed in to (`-made-islands -bench-sail`, T75): the game's own slowest frame over the five (16.6 ms, a sixtieth of a second, T75; 50 ms before); a long frame that waited on the screen to take the last picture (its `wait` over half the frame: outside the game's code, T81) is counted and named apart, not held to it (the curator's ruling on T81, 2026-11-25), and only its own part (the frame less its wait) is the game's; when every long frame of a view is such a wait, the view's own slowest is the larger of that part and its 99th percentile frame, under 16.6 (`arrive.mjs`'s `stalls`, `ownSlowest`, `judged`); each view's slowest frame of all and its share of frames over 16.6 ms are still printed |
| `places` | #1708 | the build with everything new flown to twelve places far apart, three seconds each, letting each island go: every place reached, no crash and no exception of ours in its log (none); 3 minutes |
| `code-together` | #1791 | on a Mac with an Apple chip: the build started, and half a minute after one can move macOS's `vmmap` read: the regions of Mono's compiled code that lie outside the one stretch kept for them (none; none found at all is red too); 1 to 2 minutes |
| `forms-fresh` | #1771 | each machine's recording of the shaders' forms was made with the words the game has on all the time, read from its code (none it was made without); no build, no Editor, seconds |
| `errors` | | exceptions of ours in the build's log, started as a player starts it and aboard, and in the Editor's console over the guards before it (none) |

- **The rule (`docs/work/how-we-work.md`):** a playtest problem is done only with its guard in the set, failing
  before the fix and passing after. A guard written before its fix fails until the fix lands; its limit is the
  spec's (B245's 5%, B242's twice as far), or, where the spec gives none, set from the first failing number and
  looked at again once the fix lands (the old `horizon` guard's 1.0; T54's `horizon-near` replaced it).
- **Left out, and why:** the tools that make pictures for eyes only (`views/sky.mjs`, `measure/land/kit-shots.mjs`, `views/shots.mjs`,
  `views/water.mjs`, `measure/weather/fog.mjs shots`: the golden views stand for them); those the scripted run (`check/tour.mjs`), the core
  (`check/sailing.mjs`, `dotnet test core`) or the batch's two players already run every batch (`measure/sea/swell.mjs`, `measure/sea/glass.mjs`,
  `measure/sea/calm.mjs`, `measure/boats/polar.mjs`, `measure/land/landing.mjs save`, `measure/land/washup.mjs`, `measure/boats/aground.mjs`, `measure/boats/dock.mjs`, `measure/land/skip.mjs`); the slow or the
  tuning ones (`measure/boats/crossing.mjs`, `measure/sea/crossing-sea.mjs`, `measure/weather/pace.mjs`, `measure/weather/storm.mjs`, `measure/weather/weather.mjs`, `sealook/sealook.mjs`, `measure/sound/sound.mjs`,
  `measure/sound/aboard-sounds.mjs`, `measure/sea/whitecaps.mjs`); and the one-off proofs whose things nobody has seen break since (`measure/land/flax.mjs`,
  `measure/land/loom.mjs`, `measure/land/mast.mjs`, `measure/land/carry.mjs`, `measure/land/torch.mjs`, `measure/land/haul.mjs`, `measure/land/canoe.mjs`, the sand tools, `measure/land/mould-shelf.mjs`,
  `measure/land/hands-ashore.mjs`, `measure/play/rest.mjs`, `measure/play/footing.mjs`, `measure/play/wading.mjs`, `measure/play/view-clear.mjs`, `measure/play/looking-down.mjs`, the hurry tools,
  `measure/play/seated.mjs`, `measure/land/beach.mjs`, `measure/land/shrine.mjs`, `measure/boats/rudder.mjs`, `measure/boats/sail.mjs`, `measure/land/kit.mjs`): each becomes a guard the day a
  playtest finds its thing broken.
- The Editor's console is cleared before each guard, so `errors` counts only what the guards' own runs logged. Outside the guards too, a tool's `editor.gameErrors()` (`lib/editor.mjs`) counts only the errors logged since that tool began, read by each entry's time (B377: `measure/boats/helm-sail.mjs` failed right after the Editor's tests on errors they had left; `{ since: null }` reads them all). Each is named with the first line of our code in its stack (`[RobotBody:Reach ... RobotBody.cs:503]`, T61).

## The game's own pictures (T52)

The built game takes its own pictures: `node tools/views/views.mjs <views file> <folder> [--editor] [--only a,b]` starts the
build (aboard, as the Editor starts; a 1280x720 window) with `-views <file> <folder>` (`Measure/ViewTaker`, its list read by
`Measure/ViewList`, plain C# in the core, `ViewListTests`), which goes to each view, holds the shared clock (2400 s), the
hour and the weather, puts the camera there (or the player, flown), waits for the far shapes and the islands to be
made and at least 90 frames and 2 s, saves the game's own frame as `<view>.png`, and quits: for that frame the main
camera draws its whole stack (the sky, clouds, far view, sea) into a texture of its own (`ViewTaker.DrawOffScreen`,
T133), never the window, so **a picture run needs no live screen**: the PC's screen may be off, locked or disconnected
(T133: 24 of 24 as approved with the console locked and the display off; the old copy of the window came out grey
with the session disconnected and moved 20 of 24 with the screen off), and a firewall prompt over a new `Boat.exe`
changes nothing. **When the picture checks run** (the user, 2026-12-02): nightly, and before a merge that changes the
look, not every round. `views.txt` beside
them says where each was taken from and how long it took. `--editor` runs the same code in the open Editor's Play mode
(`ViewTaker.Run`), its Game view cut to 16:9 and scaled to 1280x720. Takes the graphics lock. A take from the build asks for
the menu's default detail (`-detail 1`) and runs in a save folder of its own (T73), so neither the menu nor a kept pace
changes the pictures (T59; the Editor's take still uses the Editor's detail), and for the seed's weather without the
story's rules (`-fair-minutes 0 -fog-days 1 -showers 0`), in which every approved picture was taken; `--story-weather` takes them as a player has it. A view counts as taken only with every
picture `pictures.json` lists for it, and not when `views.txt` says it was taken before all was made: the tool names
the others and exits 1.

- **A views file** is the golden views' (`tools/check/golden-views.txt`'s columns: `name hour place yaw pitch fov weather
  with near`). Places: `sea:<out>,<up>[,<side>]` (from the dock's head; `<up>` below 0 is under the sea), `dock`,
  `hill`, `hut`, `deck` (a spare raft laid 60 m off the dock, from its stern), `palm`, `home:<off>,<up>` (off the home
  island's middle along the village's way; on the grown home the middle of today's part, which its village's way is taken from, not its ridge, 234 m high; `ViewIsland` in `Measure/ViewList.cs`, #1591), `forest:<off>,<up>`, `forest-weather:<off>,<up>` and `forest-lee:<off>,<up>` (off the forest island's middle toward the side the weather comes from, or its lee, F61), `falls:<down>,<up>[,<aside>]` (from the middle of the forest island's waterfall pool, down its stream and aside, the eye `up` over the ground or sea; yaw `island` looks at the falls' lip, B151), `stream:<along>,<up>[,<aside>[,<back>]]` (beside the forest island's stream, `along` metres down it from its spring, the eye `aside` across it (4 m) and `back` upstream, `up` over the ground; yaw `island` looks at the water there, E1152), `fallsbow:<away>,<up>[,<side>]` (the eye where the pool's mist stands 41 degrees from the sun's opposite, for its rainbow), `shrine:<away>,<up>[,<aside>]` (before the forest island's old shrine's panels, `aside` along them, yaw `island` at them, B154), `shrineout:<away>,<up>` (from its ledge out over the crossing), `wreck:<off>,<up>`, `flora-<kind>:<away>,<up>[,<aside>[,<nth>]]` (beside the nth nearest plant of a flora kind to the dock, e.g. `flora-naupaka`, toward the dock turned `aside` degrees; yaw `island` looks at its middle, F60), `xyz:<x>,<y>,<z>`, `ground:<x>,<z>,<up>` (`<up>` over the home island's ground there, C149), `survey:<n>` (`IslandSurvey`'s n-th stop, at the start of its drift; yaw `survey` looks at it; with `drift=1` and `film=` the film drifts across the island and in toward it and writes `state.csv` and `stop.txt` beside its frames, T130; `arrive=<s>` first comes in from 3 km out, T131), `ship:<x>,<y>,<z>` (in the ship's own frame: she is laid at her mooring and held resting, B261; `tools/views/near/ship-views.txt`), `castaway:<x>,<y>,<z>,<lookx>,<lookz>` (starts the castaway beginning and sets the eye in the wreck's frame site; `tools/views/near/c176-wreck-views.txt`), `canoe:<x>,<y>,<z>` (the village canoe launched off her yard, in her own frame, yaw `island` at her middle, `bow` along her; `tools/views/near/c176-canoe-views.txt`), `raft:<x>,<y>,<z>` (in the spare raft's own frame, laid 60 m off the dock's head as `deck` lays it; yaw `island` looks at her middle, `bow` along her; `tools/views/near/c175-raft-views.txt` close up, `c175-raft-turn-views.txt` 36 eyes round her for a turntable clip, C175). In the city's own scene (`--game -city`, F36) the one place is `quay:<out>,<up>[,<side>]`: from the quay's end out along it, `<up>` over the sea, and `out` and `in` are along the quay (`tools/views/far/f36-city-film-views.txt`). The weather, a
  list of `key=value`: the sky's fields (`humidity`, `overcast`, `mid`, ...: `WeatherCells.Local`'s), `storm=<km>@<bearing>:<size>`,
  `line=<km>@<bearing>[:<strength>]` (a cold front's line of storm discs held that far off, coming from that bearing,
  experiment #1293; `linegap=1` slides it so the eye faces the middle of its nearest gap, `linebare=1` the front's band alone, as today),
  `flash=` or `bolt=<km>@<bearing>|off`, `fog=`, `wind=` (the sea's waves), `world=<km>|flat` (the world's radius in the
  drawing; a new game's when not given), `detail=0|1|2` (the menu's detail), `as=swimmer` (the player swimming at the place, held that far under the surface over it, so the underwater look comes on as in play: T60), `as=flown` (the player flown there, the
  view its own eyes, so all that follows the player follows; else the camera is set there with the player left
  aboard), `rock=<m>` (the camera rocks as on a raft in a swell that high: three pictures `<view>-1` to `-3`, 2 s of the
  clock apart; on `deck` the raft itself rides a swell that high and the view takes 0.6 of its tilt), `film=<s>` (F32: after
  its picture the view is filmed for that many seconds at 60 frames a second of the game's own time, each frame a 1280x720
  JPEG in `<view>-film/`, the clock and the sea moving a sixtieth of a second a frame however long each takes to draw,
  the camera following a rocking deck; `views.mjs` makes `<view>-film.mp4` of it with ffmpeg; `tools/views/far/f32-film-views.txt`), `turn=<deg/s>` (F36: a film turned at that rate from its yaw), `slide=<m/s>` (F36: moved sideways, to the right of its yaw), `png=1` (F36: the film's frames PNG, not JPEG, so a faint stripe is kept; `node tools/views/stripes.mjs <film folder>... [--band 0.3,3.5 | --far 1,8]` measures vertical stripes in the band under the horizon: their strongest period, strength in 255ths, how much stays in the film's mean and how far they move a frame, and `<film>-stripes.png`, the columns down the frames), `fly=<m/s>` (F37: a film flown level along the view's yaw at that speed, the camera or the flown player moved a sixtieth of it a frame; 360 is the flying top speed, `Flight.Top`; `tools/views/sky/f37-flying-views.txt`, and `node tools/views/cloud-steps.mjs <film folder>...` counts its frames where a cloud's brightness steps by over `--step` (24) of 255 against the last frame's best match within 4 pixels, and the sky's lines across against down), `dayruns=<k>` (W21: a film's world clock run k times as fast and the day by it, as play works it out: the view's hour is where the eye starts and the hour wherever the eye goes is home's and an hour a 10 km east; `tools/views/far/w21-sweep-film-views.txt`; a view's hour is always the hour seen where its eye is), `rise=<m>` (F23: a film risen that many metres over the film's first half and down again over its second, the flown player or camera moved each frame; `tools/views/far/f23-film-views.txt`), `waves=1` (F23: the sea's drawn waves beside the picture, `<view>-waves.txt`: each one's heading, length, height and tag, for `python3 tools/views/far/crests.py <take> <view>`, the picture's crests against them; `tools/views/far/f23-crest-views.txt`), `apart=1` (also
  `<view>-without.png`, the near thing hidden, and `<view>-outline.png`, the near thing alone on magenta),
  `layer=far` (only the sea and the sky: no boats, players, islands or near things), `layer=near` (only the boats
  within 40 m and one's own body, on flat grey), `layer=sea` (the sea alone on magenta, F05: `tools/views/far/sea-edge-views.txt`
  and `python tools/views/sea_edge.py <take>`, each column's first row of sea against the horizon's) or `layer=nosea`
  (everything but the sea, F04), and `loose=` (the golden limits' times). `with`: `figure`, `beside`
  (another player), `palm`, `sail`, `mast` (the deck's raft, its sail up or down), `torch` (a burning torch stood on the ground beside and ahead of the eye, B154), `poles` (F08: a pale pole of the kit's material and a block of the island's ground side by side at 10 m, 100 m, 1 km and 5 km on the sea, each box said in `views.txt` for `python tools/views/pole_haze.py <take>`; `tools/views/far/f08-pole-views.txt`), `poles-far` (F27: the same at 1, 3 and 6 km, for `python tools/views/pole_bend.py <take>`, each pole's top edge against its block's, within a pixel when both bend with the world; `tools/views/far/f27-bend-views.txt`), `-`.
- **Each picture's record:** `pictures.json` beside the pictures: its view, hour, field of view, pitch, the eye's height
  over the sea, the sun's height (its sine) and its place in the picture (`sunAt`, shares from the top left; null behind the camera), the world's radius, and the horizon's row (a share of the picture's height
  from the top) at its left edge, middle and right edge, worked out from the camera and `IWorldShape.HorizonDip`
  (`ViewTaker.HorizonRows`), so a rocking or tilted horizon is where the picture has it. A near thing taken apart is
  shot with the game's time held (`GameClock.Hold`) and the clouds' pass held still (`CloudFeature.Still`: it traces nothing and hands on the clouds it last made, T61), so the with, without and outline pictures are of one moment and one set of clouds.
- **Two takes side by side:** `node tools/views/views.mjs compare <folder a> <folder b> [out]` (the golden views' sums,
  `tools/check/golden.py`, by region, the horizon from `pictures.json`, the limits `lib/limits.mjs` times the view's
  `loose=`); `node tools/views/views.mjs sheet <folder> <out.jpg>` a contact sheet.
- **The horizon set (T53):** `tools/views/far/horizon-views.txt`, 119 views (the last two from the ship's crow's nest, B264; `hz-1812-east` away from the set sun, the Earth's shadow and the pink belt, #1177): 300 m off the dock at eye height at 8 hours by 5
  weathers; 6 heights (2, 15, 60, 250, 500 m, 3,000 m marked `high=1`) level, 30 degrees down and straight down (85
  degrees flown); over the home and forest islands from 60, 300 and 500 m; a swimmer under the sea at 0.5, 3, 10 and 30 m (the last held at 25 m, the deepest play dives); a
  player, a palm, a sail and a mast across the horizon at noon and sunset, rocking (`loose=3`: the raft and the
  figure are not the same from one take to the next); ten again at detail 0; from 60, 250 and 500 m at sunset and
  midnight, toward the sun and away (F26); and the other radii the menu gives (T62), 600 km, 6,371 km and flat, each
  from the deck, 60 m and 500 m at noon and sunset. About 7 minutes from the build. Its
  rules: the `horizon-*` guards (T54).
- **Near things before and after a far change:** `tools/views/near/near-views.txt` (the raft near only and whole, the village
  about 100 m off), taken before and after and set side by side with `views/views.mjs compare` (F05).
- Below the sea the underwater look comes on as in play for a swimmer (`as=swimmer`: `Underwater.UnderFor` reads the
  swimmer's own depth), not for a player flown there; a camera set there gets it from the sea over the eye, a path no
  player takes. `pictures.json`'s `under` is the depth the look was drawn for.

## The golden views (T43)

A fixed set of views, each with a picture the user approved, compared every night and in each batch.
`tools/check/golden-views.txt` names them (a place by the dock, the hill, a hut, the raft's deck, a palm, the forest and
wreck islands; an hour; a weather as `views/sky.mjs`'s, `wind=` for the sea, `loose=` for a view that moves by itself;
another player in front or beside; the near thing's box). `node tools/check/golden.mjs take [folder]` has the build take
them all (T52, above; `--editor`: the open Editor's Play mode, by the same code; seed 1, the shared clock held at
2400 s) as 640-wide JPEGs;
`compare [folder]` sets each beside the machine's own approved one (T148: the Mac's `docs/golden/mac/<view>.jpg`, the PC's `docs/golden/<view>.jpg`) by region (the sky, the horizon's band, the sea or
ground below, the near thing) as a perceptual difference (CIE76 delta E in Lab on a picture 320 wide,
`tools/check/golden.py`, Pillow alone with no numpy, so the Mac's python3 runs it, T48): a region moves past a mean of 3.5 or a 95th percentile of 14 (times the view's `loose`); each
view's approved, taken and heat map side by side in `<folder>/compare/`; **two levels (T159, the user, RULINGS 2026-12-12):** past
those limits a view is `MOVED`, a note in the log and the nightly's page, not a failure; it is `OFF THE RAILS`, the only
failure, when a region has gone black (its mean lightness under 0.3 of the approved, over 8) or blank (its lightness's
spread under a quarter of the approved, over 4), a region's mean is 12 times its limit, or over half of four or more views
compared moved at once (`rails` in `check/golden.mjs`; `golden.py` gives each region's lightness, approved and taken). Picked
from the tamper takes of 2026-11-22 (`check/fixtures/golden/`, `golden.test.mjs`): the fog bank moved 22 of 24 views, every
one off the rails; the palm moved 4 m moved its own views and the rocking deck's (a region's mean 37 at most, under `loose=3`),
none off the rails; a real change has moved a region's mean to 24 (the whitecaps), so size alone does not tell them apart.
`compare` exits 1 only on a view off the rails or not taken; the nightly and a batch fail only on them. **Once a release:**
`release-sheet <tag> [out.jpg]` sets every approved view (the PC's and the Mac's) as git held it at the tag beside it now,
one sheet for the user (`release.mjs` says to make it); a tag before 2026-12-02, when `docs/golden/` came in, holds none and
is refused (every release to v0.0.13-alpha); `take --game <arg>` passes an argument to the build (T115: `--game -force-d3d11` takes them under Direct3D 11, and `compare <that take> --golden <a Direct3D 12 take>` sets the two side by side); it exits 1 only on a view off the rails or not taken (a view in the views file with no picture taken is `NOT TAKEN` and fails, and `take` names it and exits 1, T59; a view with no
approved picture is `NOT APPROVED`: it compares nothing and fails nothing, and the nightly's line says how many, T55); `--golden
<folder>` compares two takes. `sheet [folder] <out.jpg>` lays a take out for the user. `approve <view|all>
[folder]` copies the taken one into `docs/golden/`: by the builder whose change moved it, when its task meant that change (the user, 2026-12-12, RULINGS): the
before and after named in the commit; a view gone off the rails (black, blank, no sky or sea, the horizon out of place,
a region far past its limits) or moved by nothing the task explains is a fault, not a re-take. The user sees the
golden views once a release, each at the last release's tag beside now, on one sheet, and approves the lot. Two takes of one tip agree (2026-11-22: every region within its limit, the worst the whitecaps'
sea, a 95th percentile of 18.4 under its `loose` 1.6); `take --tamper fog` (a fog bank over every view) moved 22 of the
24 (not the fog bank's own view, nor the beach sand looked down at), `--tamper palm` (the palm nearest the dock moved
4 m) only the two palm views. A batch runs `take` then `compare` once (the batch-merge skill): a view that moved is
named in the log with its compare picture, before and after.

## The nightly run (T42)

`node tools/make/nightly.mjs` runs on the PC at 03:00, started by Windows Task Scheduler (`node tools/make/nightly-install.mjs
install [--at 03:00] | show | remove | run`: a task "Boatgame nightly", while the user is logged on, through
`C:\Users\Andrew\Nightly\nightly.cmd`, which carries the PATH of the shell that installed it). It works in its own
clone, `C:\Users\Andrew\Nightly\boatgame` (never a builder's; the robot figure copied in; its `Library` kept from
night to night), and only when `origin/develop` has commits since the last night outside `docs/` (else a
line "no changes, skipped" in the summary; `--force` runs it anyway). `nightly.cmd` moves the clone to
`origin/develop` before it starts the clone's own script, and a night on a retired line or on one unmoved three days
fails with a `FAILED:` line, not a skip (T178, `lib/nightly.mjs`'s `lineFault`; after changing either, `install` again). It waits up to an hour for the graphics lock and the desktop lock (`C:\Users\Andrew\Development\desktop-lock.txt` not empty: the PC lent)
(a builder's work) or skips the night and says so; then resets the clone to the tip, opens its own Editor, builds,
and runs the guards, the playthrough (`tools/check/playthrough.mjs <folder>`: fifteen stops through the problem areas,
each filmed from one's own eyes and from beside), the golden views, the quick scripted run twice on its build (B400: any
line but the slowest frame differing fails the check `tour twice`), every class of the Editor's tests, two players (`make/net.mjs` plain and hands, the hands a second time with everything new, `--game -all-new`; three at the dock are the `dock` guard),
one round of the frame rate, the core's plain set, the planted faults and the core's long set (#1551), and counts the errors of ours in every log; each step has a deadline, and it closes its
Editor and every game it started. Then every red check runs once more (below). A report a night in `C:\Users\Andrew\Nightly\<date>\index.html`: what failed
first, the guards against last night's, each stop's films beside last night's, the golden views that moved, two
players, the frame rate against last night's, the errors, the commits since. A line a night in
`C:\Users\Andrew\Nightly\summary.md`. `lib/nightly.mjs` makes the page (`lib/nightly.test.mjs`).

**What a night's answers mean (#1551).** The stages are a list in `lib/nightstages.mjs`: each says its command, its
deadline, whether it needs the Editor open or closed, and whether it needs a build; `lib/nightrun.mjs` runs them, gives
each what it needs, and settles the reds. Both work the same for the night and the run after a batch.

- **The graphics lock is held only for the stages with Unity in them (#1669):** each stage says `unity: true` or `false`
  (false: the core's plain and long sets, the planted faults, the golden views' comparing), and the night runs all with
  Unity first, the frame rate last of them, then lets the lock go (its Editor closed before) for the hours of plain
  `dotnet`, so a builder can take pictures. A second run takes it again only for a stage with Unity in it, waiting in
  the queue for at most an hour in all; past that the stage did not run. The report's second line and
  `nightly.log` say from when to when it was held (`lock` in `night.json`). After a batch each tool takes the lock for itself, as before.
- **Three answers:** passed, failed, **did not run**. A stage cut short at its deadline (called that, with how far it got where its tool says so), left waiting for the lock, with no
  build or no Editor, or refused by its own tool (`refusal` in `lib/nightstages.mjs`) did not run, with why and, from the
  second night, how many nights running; it is never red and never passed. A guard the set did not reach is the same.
  A new way for a tool to refuse is a line in `refusals`, with its test.
- **The seconds of a two-player run** come from `lib/netlengths.mjs`, which `make/net.mjs` reads too, so the nightly cannot ask for a run its tool refuses.
- **A second run:** each red check runs once more, alone, after everything else (the red guards by name, in one call), into
  `<night>/again/`; no second run begins past 90 minutes of them. Passed: it failed at random, a line in
  `C:\Users\Andrew\Nightly\flakes.txt` (date, check, commit, both readings), not red, not a pass. Three lines for one check in 14 days
  open an issue labelled `idea` and `needs-grooming`, dated two weeks on; if GitHub refuses, it is tried again next night.
- **Known already:** a check red twice on `develop` is counted that night, then listed as known with the night it began
  until it passes (`C:\Users\Andrew\Nightly\checks.json`). It is counted again when something new in it fails: another
  test, golden view, frame-rate view, stop or error than those known.
- **Another branch's run** (`--after-batch --branch <b>`): what is red twice runs once on `develop`, built there, into
  `<night>/develop/`. Red there: known. Passed there: the branch's, and the summary counts it. A night on `develop` has no third run, as its second was on that tip.
- **To try it:** `node tools/make/nightly.mjs --dry-run [<made-up night.json>]` (`lib/fixtures/nightly/made-up.json`) runs the
  same settling and report on made-up results. `make/nightly.test.mjs` runs the whole script on stand-in tools.

- **After each batch (T64):** the curator, once a batch is pushed, starts `node tools/make/nightly.mjs --after-batch` (from any
  clone; it works in the nightly's own clone, at the tip of `develop`): the slow set (the Editor's tests, every class and its long tests, `check/tests.mjs --all`, T96, so a core class the Editor answers differently is seen; the core's plain set and its long set, T105, the long set by `check/picked.mjs --all --long --run`, so a class that passed in the clone on the same inputs is skipped and named, T128, `--fresh` runs it all; every
  guard, the full scripted run, the golden views, two players plain and with hands, three players, and three rounds of
  the frame rate only when no other clone's tool has held the graphics lock in the last ten minutes,
  `lock.mjs heldBesides`, read from `boatgame-graphics.lock.last`, which a tool writes as it frees the lock; no
  playthrough films). It takes the lock a step at a time (`check/guards.mjs --each`: a guard at a time), so a builder's tool
  waits for one step, not the set. For each check that fails it names the commits since that check last passed here
  (`C:\Users\Andrew\Nightly\passes.json`, by branch) and prints the bisect command (`node tools/work/stack.mjs bisect
  <base> [--unity] -- <the check>`) in its log, its page ("To bisect") and its line in `summary.md`. When it ends (and before it starts) it shuts its clone's Editor, checked by
  the machine's Unity processes whose `-projectPath` is the clone's (not by a log line), and says `after the run: no
  Unity process of the clone` (the `shut` step; one still open is named and shut by its pid). A step stopped at its
  deadline while its last lock line was a wait did not run (`waited for the graphics lock past its deadline`),
  and is not bisected (T69). A run already
  in the clone (another after a batch, or the 03:00 night's, which skips the same way: `clone.running`): a line "skipped" and nothing else; a tip already run: skipped unless `--force`. `--branch <b>` runs another
  branch's tip, `--only build,editor,core,guards,tour,golden,net,bench` and `--guards a,b` a part of it. Since #1551 the 03:00
  night runs the core's sets, the planted faults and every Editor class itself, so nothing waits on this run being started.
- **The planted faults (T139):** the `core` step (after a batch, and each night since #1551) also runs `node tools/check/faults.mjs` (the eight
  one-line faults of `check/faults.txt`, each to be caught by a core test; `faults.md` in its folder), last of the core's sets and with time for
  the plain set nine times over (once before, once a fault: `faultsMinutes`, 270 min; 40 cut it short), ending itself (`--minutes`) before it is
  killed, so no fault is left planted; a fault caught by
  none fails the check `planted faults`, which is bisected as any other (`lib/nightly.mjs`'s `checksOf`).
- **The curator, each morning:** read the summary's last line; a check that did not run two nights running is a task that day (the nightly's own fault or the machine's); for each failure open the report, make a task of it
  (a guard that broke names its task; a stop's film shows what happened) and send the user the failing stops' films.

## The curator's routines (T163)

What the curator typed by hand, as commands with their tests, so a merge cannot skip a check (a merge was once pushed
before a failed core test was seen).

- **The merge:** `node tools/work/merge.mjs <branch> "<message>" [--more <branch> "<message>" ...] [--set <id> <status> ...]
  [--trailer "Key: value" ...] [--dry-run]`, from the curator's clone with no uncommitted tracked file. It fetches,
  detaches at `origin/develop` and merges each branch in order with `git merge --no-ff` (`origin/<branch>` when the remote
  has it, else the local one), the message (`Merge <branch>: ` put before it unless it starts `Merge `) and the trailers.
  A conflict aborts that merge. Then the gates, in this order, stopping at the first that fails: `check/test-projects.mjs
  --write` leaves no tracked file changed; `work/lint.mjs` ends `no errors`; `node --test "tools/**/*.test.mjs"` shows
  `# fail 0`; `dotnet test core` has no `Failed!` project, failed test or build error. Only if all pass and `origin/develop`
  is still an ancestor of HEAD after a fresh fetch does it `git push origin HEAD:develop`, then `work/backlog.mjs set` each
  `--set`. A failure pushes nothing, prints `FAILED at <gate>; nothing pushed` with the failing lines, and exits 1; HEAD is
  left detached at the result to look at (`git switch develop` after). `--dry-run` runs every gate and pushes nothing.
  The trailers come from `--trailer` (repeated) or `BOAT_MERGE_TRAILERS` (one `Key: value` a line); with neither it
  refuses, as no identity is built in. It never force-pushes, never touches `main` and never passes `--no-verify`, so the
  clone's hooks run on each merge commit. Its tests (`work/merge.test.mjs`) build throwaway repos with a bare origin and
  give it stand-in gates: a failing gate, a conflict and `develop` moving during the gates each leave origin's `develop` where
  it was.
- **The experiments' board:** `node tools/work/experiments.mjs set <issue> --verdict "..." --result "..." --path <readme>`
  marks one experiment `answered` with its verdict, result and write-up on `docs/research/experiments/board.json`;
  `list [--where outside|unity|players] [--status queued|answered|...]` lists them, a line each. The board lives on the
  research branch (`chore/T162-video-research`), so `--board <file>` names it; the default is that path from the current
  folder (the research worktree). It writes the file back as it was kept: `JSON.stringify(rows, null, 1)`, no final newline,
  each row's keys in their order. `work/experiments-board.mjs` draws the board as a page.
- **Whether a builder moved:** `node tools/work/watch.mjs <clone>` prints its branch, the newest commit's age, its
  uncommitted files (the newest one's age), the newest file in `unity/Builds/pictures` (and in its ten newest folders, no
  deeper: it never walks `unity/Builds`) and whether `Unity.exe`, `Unity` or `Boat.exe` runs with its memory (`tasklist` on
  Windows, `ps` elsewhere). It exits 1, `STALLED`, when nothing moved for over an hour and neither Unity nor the game
  runs. It only reads.

## The tests

`unity command test run` stalls in this project (it never returns), so
`tools/check/tests.cs` runs the NUnit tests through `script eval`. It finds them
itself (T05): every class with a `[Test]` method in the Editor's test assembly
(`Boat.Tests`, `Editor/Tests/`, R24; the run fails when it is not loaded) and in each cut module's own test assembly (`Boat.<Module>.Tests` in its `Scripts/<Module>/Tests/`, R26),
by reflection, so a new test file needs nothing more; it calls each class's `[OneTimeSetUp]` and `[OneTimeTearDown]` once and `[SetUp]` and `[TearDown]` round every test (the tear-downs on a failure too), and runs every `[TestCase]`, `[TestCaseSource]` and `[Values]` case with its arguments (B460; `check/tests-runner.test.mjs` proves it outside Unity); it ends with a count a class and the number of classes.

**Each module's Unity tests in its folder (R26):** a cut module's Unity tests live in its `Tests/` (`Scripts/<Module>/Tests/`)
as an Editor-only test assembly of its own, `Boat.<Module>.Tests`
(`UNITY_INCLUDE_TESTS`, NUnit and Unity's test runner, its module and the modules its tests name, and `Boat.TestKit`), so a
change to one recompiles that assembly alone. `Boat.TestKit` (`Editor/TestKit/`, Editor only) holds what the tests share
with the Editor's tools: `WeatherTables`, `StormPasses` and NUnit's `NonParallelizable` stand-in. A core test row
(`core/Tests.props`) of a file there names it `$(Game)<Module>/Tests/<File>.cs`. The analyzers skip the test assemblies and
the kit (a test may time itself). The lint's `modulefolders` rule (`work/rules/modulefolders.mjs`) fails a cut module's
Unity test outside its `Tests/`, and a test in the shared `Editor/Tests/` that names only cut assemblies' types (it could
move); what stays there names the Editor's own code (the scene's parts, a material's import; since R23 the network's, the measurers'
and the meteor's are in their modules too), and is counted.

- **Only what needs Unity (T21):** `check/tests.mjs` runs by default only the classes `dotnet test core` does not build
  (the Editor test files `core/Tests/Tests.csproj` names, a class a file: `tools/lib/testset.mjs`), and leaves out
  every `[Category("Long")]` test (on its class or its method; the count line says how many). `--all` runs every
  class and every long test, but on macOS not the long tests of `FogTests`, `HomeWindTests` and `WorldWrapTests` (Andrew, 2026-12-07: they
  pass the Editor's 600 s on a loaded Mac; the PC runs them; `longLeftOutOn` in `tools/lib/testset.mjs`, the count line
  names them); `--only A,B` the classes named, long ones too. Each class is its own `script eval`, given
  10 quiet minutes: past them the class is called hung, with how to kill the Editor by its pid. The run warns when
  the Editor has been up over 3 hours (it slows over hours of driving): restart it first. Times on the PC (2026-11-20, a fresh Editor): before T21 one call ran all 66 classes and every long test in 12.2 min; now the default runs 23 of 67 classes in 0.6 min, `--all` all 67 in 12.6.
- **A batch** (`docs/work/how-we-work.md`, "Unity tasks in a batch too"): `node tools/work/stack.mjs list <base>` lists the
  stacked commits; `node tools/work/stack.mjs bisect <base> [--unity] -- <check>` runs the check at the head, and on a
  failure halves back to the first commit where it fails (`--unity` closes and opens this clone's Editor around each
  checkout and compiles). `tools/lib/stack.mjs`, `stack.test.mjs`.

## The analyzers (R17)

The game's own Roslyn analyzers, the lint's rules the compiler holds better (it knows each name's type, so a renamed
`using` or an alias does not hide a read): `tools/analyzers/` (plain .NET, netstandard2.0, Microsoft.CodeAnalysis 4.3, the
Roslyn of Unity 6.3), built by `dotnet build tools/analyzers -c Release`, which copies `Boat.Checks.dll` into
`unity/Assets/Boat/Analyzers/` (committed; the build is deterministic, the same bytes from the same source). Unity hands it to
every assembly that references `Boat.Analyzers` (that folder's `.asmdef`, not referenced by itself) or stands on one that
does, and the analyzers check only a `Boat.*` assembly (`Unity.Ours`), so every cut assembly lists it
(the lint's `assembly` rule fails one that does not); since R24 every file of ours is in one, the Editor's own code in
`Boat.Editor`, and `Assembly-CSharp` is empty. The DLL is not named
as the `.asmdef` (Unity warns, and Burst then reads the analyzer as the assembly and fails on its references). Each is an
error, so the Editor's compile fails on it:

| Rule | What it holds | The lint's rule it takes over |
|---|---|---|
| `BOAT001` | no read of Unity's `Time`, `DateTime.Now`, a `Stopwatch`, `WaitForSecondsRealtime` or `Environment.TickCount` but in `World/GameClock.cs` and `World/Cost.cs` (D17) | `clock` (still the lint's in the game's assembly) |
| `BOAT002` | no field of a MonoBehaviour or ScriptableObject set from a new engine object, a `Find`, a `Load`, `Instantiate`, `Camera.main`, `Application`, `Screen`, `QualitySettings` or `SystemInfo` (T33) | `initializer` |
| `BOAT003` | a MonoBehaviour or ScriptableObject is the one of its file and named as the file, and not nested ("level0 is corrupted") | none: `unity/CLAUDE.md`'s rule, held by nothing before |
| `BOAT004` | every `Update`, `LateUpdate`, `FixedUpdate` and `OnGUI` of a MonoBehaviour opens with `using var cost = Cost.Of(...)` | none: `unity/CLAUDE.md`'s rule |

The comment rule stays the lint's: the compiler does not know a new line from an old one.

## Without Unity (T08)

`dotnet test core` (from the repo's root, .NET 8 or later):

- builds `Sea/SeaWaves.cs`, `SeaOfWeatherAhead.cs` and `Sky/SeaWeather.cs` (R22), `WeatherCells.cs`, `Storms.cs`, `WeatherAhead.cs`,
  `PaceSettings.cs`, `IslandPlan.cs`, `HillPath.cs`, `IslandRocks.cs` (R21), `BeachPlants.cs`, `InlandPlants.cs`, `ForestTrees.cs`, `ForestCap.cs`, `ForestFar.cs`, `Look/ForestShapes.cs`, `Look/PlantShapes.cs` and `Look/FallenPalms.cs` (B212), `Look/SwayPlan.cs`, `Land/DockDeck.cs`, `Land/VillageLayout.cs`, `Play/RestingPlaces.cs` and `Play/PassingTime.cs` (L16), `Materials/KitPalette.cs` (B223, in the material library since M01) and `Land/ThatchShape.cs` (B222), `Land/LooseGrips.cs` (B217), `Play/SailorIntent.cs`, `Play/ScriptedIntent.cs`, `Measure/ViewList.cs` (T52), `BoatPlan/Grip.cs`, `BoatPlan/OwnRaftPlan.cs` (B182), `SkyFigures.cs`, `NightStars.cs`, `SurfPeriods.cs`, `WeatherMapBlend.cs`,
  `BoatPlan/BoatDesign.cs`, `HullPlan.cs`, `ShipPlan.cs` (B260), `Fin.cs` (B269), `Boats/ShipParts.cs` (B268), `ICrew.cs`, `CrewStub.cs`,
  `Land/FootprintBook.cs`, `Look/BirdKind.cs`, `Life/Colony.cs`, `Shoal.cs` (T12), `FishingLine.cs` (B293), `LineFish.cs`, `FishingGrounds.cs`, `FishSigns.cs`, `HandLine.cs`, `FishFight.cs`, `CaughtFish.cs` (G03),
  `BoatPlan/IBody.cs`, `Boats/Sail.cs`, `Oars.cs`, `Motor.cs`, `Anchor.cs`, `Berth.cs` (T13),
  `BoatPlan/HullWater.cs`, `Boats/Bilge.cs`, `Faces/WaterFaces.cs` (R29), `OpenSea.cs` (T14),
  `BoatPlan/BoatWeight.cs`, `Boats/BoatStep.cs` (T15), `Sky/WindGusts.cs`, `StartingWind.cs` (T16), `World/World.cs` (W02), `World/Seeded.cs` (the one seeded hash, B169), `Air/Air.cs` (the one air, B166), `Sky/WeatherHere.cs` and `Sky/CloudNoise.cs` (the weather a sailor feels and the clouds' noise tables, out of `Sky`, B172), `Save/SaveGame.cs`, `ISaveStore.cs`, `ISaveFormat.cs`, `FileSaveStore.cs`, `MemorySaveStore.cs`, `SaveJson.cs`, `Grisu.cs`, `Save/LooseSaved.cs`, `FlaxPull.cs` (the save, B173) and
  `Editor/TestKit/WeatherTables.cs` where they are, with `core/UnityMath/` in place of
  Unity's `Vector2`, `Vector3`, `Vector4`, `Quaternion`, `Matrix4x4`, `Mathf` and `Color`
  (Unity's own formulas);
- runs `StormTests`, `GreatStormTests`, `WeatherTests`, `IslandTests`, `BreezeTests`,
  `WeatherKindTests`, `CalmTests`, `FogTests`, `BirdTests`, `FishTests`,
  `BeachPlantTests`, `NightSkyTests`, `WeatherMapBlendTests`, `SeaAndHullTests`, `ForestIslandTests`, `ForestTreeTests`, `ForestCapTests`, `ForestFarTests`, `ForestShapeTests`, `FrondPlanTests`, `AirTests`, `RestingPlacesTests` and `PassingTimeTests` (L16), and the core's own `SeededTests` (each old private hash against its `Seeded` call, bit for bit), `IslandRocksTests` (seed 1's home, wreck and forest islands' rocks on their plans' ground, a kept table of their counts and bits, R21), `WeatherHereTests` and `CloudNoiseTests` (each against `Sky`'s code before B172, kept word for word, bit for bit; and the first breeze against `QuickRun`'s own wind), `WeatherHereNowTests` (the weather here and now, `Scripts/Sky/WeatherHereNow.cs`, R09, R04: six bench views' kept weather lines to the character, and `Sky.Feel`'s and `Gust`'s sums bit for bit), `BoatForceTests` and `HullWaterTests`, `SaveGameTests` (every save version loads to the same snapshot, the stores, the file byte for byte)
  (a plain body, `PlainBody`) and `RaftTests` (a raft that floats, sails and
  turns on the core's own rigid body, `core/World/CoreBody.cs`, run as the game
  runs it by `CoreBoat.cs`), `StormSeaRaftTests` (the raft on the biggest
  great storm's 10 m sea), and checks the Editor's
  kept answers (`core/Tests/editor-numbers.txt`): storms, the stormy seas, the
  home waters and the weather ahead identical; the sea's height and velocity
  at 100 places and times within 2 cm and 3 cm/s (the Editor's Mono works a sum
  of floats at double precision, the .NET build at single, so the sea's last
  bits differ, at most 4.6 mm and 1.7 cm/s, and 1.2 cm in the biggest great storm's 10 m sea (B141), while every table printed is
  identical).

The long ones (T17): tests marked `[Category("Long")]` (`FogTests`, `CalmTests`, and single tests
over about 5 s) and the slow questions in `EditorNumbersTests`' `LongQuestions` are left out by
`core/Tests/default.runsettings` (`Tests.csproj`'s `RunSettingsFilePath`), so the plain command takes
about 4 minutes on the Mac (T39: it was 7 min 20 s with 491 tests, one after another; the 13 that took 7 s or more
there, 234 s between them, are now long: the tiller's minute, the mast's three, the raft's two, the whirlpool's
drift, the first breeze, the canoe let go heeled, the great and ordinary storms' seas and two of `StormTests`); `dotnet test core --settings core/Tests/long.runsettings` runs only them. The Editor's
runner (`tools/check/tests.cs`) leaves the long ones out unless `--all` or `--only` (T21). On the PC (2026-11-20) the long set took 19 min (40 tests; `FogTests.AFogLastsItsMinutes` 4.2 min, `WorldWrapTests`' hand-over 2.0, the weather across the seam 1.8). Since T104 the plain and the long set run a test project a module side by side, a process each, one fixture at a time in each (`docs/work/test-projects.md`: more threads a project hang on the islands' one-seed cache) but the boats', four at a time (T107, `BoatFixturesAtOnce`: its long set 91 min one at a time, 47.5 min four at a time, every line the same; it was the whole of the long set's 92 min on the PC; the whole long set then 55.6 min with a build, a guard and two players beside it, and the after-batch run gives its `core` long step 90 min, `make/nightly.mjs`). Before T104, run side by side a fixture a core in one project (NUnit `Parallelizable`, the pace- and kind-changing fixtures alone) it was slower, not faster: over 31 min and not done, one core busy (the weather's caches are kept a thread each, `[ThreadStatic]`, so each worker makes them again); so it runs one at a time. Tried again on the Mac (T39, fixtures side by side, 8 workers): five tests failed
(timings and a plan kept by the seed) and it hung on one core for over 80 min.

**The long set's two longest tests sail side by side (T101, 2026-11-26):** the long set had not finished in 135 minutes
on the PC: `ShipPlanTests.SheSailsAtThePlansSpeedsBesideB247sShip` alone took 35 to 39 minutes (since B283, 7ac262ad:
each course's three starts of 1,500 s, `QuickRun.ShipAtThePlansSpeed`, one after another) and
`KeelLiftTests.TheShipSlidesFewDegreesAtSpeedTheRaftManyAndTheCanoeLessThanTheRaft` 14 (ten `QuickRun.SailsAt` one after
another). Each now sails its runs as tasks side by side, the same lines to the character: 13 min 17 s and 3 min 5 s.

**The boats' and the ship's other long tests too (T126, 2026-12-23):** a test that sails several independent runs (headings,
winds, seas, fights, fires, water aboard) sails them by `SideBySide.Runs` or `SideBySide.Each` (`core/Tests/SideBySide.cs`), a
thread a run, the answers back in the order asked. Each run makes its own boat and its own sea (`CoreBoat.Tick` moves the
sea's clock, so two boats never share an `OpenSea` across threads) and hands its line back for the test to print. In a class with several long tests
each long test is `[Parallelizable(ParallelScope.Self)]`, so it goes to one of the project's four threads. On a 4-core cloud machine the boats' long set
passed in 111 minutes (in two parts, 85 and 26, the machine restarted between); the ship's 53, nearly all of it
`ShipInAStormTests`' 96 storm runs, which already sailed side by side.

**The island maker's heaviest classes are long (T100, 2026-11-26):** on the PC the plain set had grown to 12 min 26 s
(714 tests): `GorgeTests` 172 s, `ViewsTests` 136, `WhirlpoolTests` 40, `SiteTests` 39, `WaysTests` 34 and
`ShipAccessTests` 28 between them 449 s. Each is now `[Category("Long")]` on its class: the plain set 4 min 53 s (680
tests, no class over 25 s), the long set 34 tests more, none lost (792 in all). They run where the long set runs: a
batch's merge of core branches, the nightly's and the after-batch run's `core` step, a release, and
`check/picked.mjs --long`.

**The long set in minutes for a round (T122, 2026-11-29):** the city tests lay each city once a run and share it
(`CityPlanTests.Settle`, kept by seed and island, its digest checked at each hand-out; `Lay` for a test that changes its
city), check the cities of the kinds in play only (`CityPlanTests.ThemesInPlay`, the user's "Bone only, others off", chalk put back by C107; a kind is put back there),
and a round runs only the long classes that read a changed file (`check/picked.mjs --long`; `docs/work/how-we-work.md`,
"Which long tests a round runs"). On a 4-core cloud machine the island maker's long set took 25.8 min (113 tests, 107
passed, 6 skipped as other kinds' cities; 1 h 7 min on the PC before), and a round for a change in the city's plan, 24
classes, 24 min with `--run`.
**The core is built optimized (T122, the user: "Speed up boat and ship long tests too"):** `core/Directory.Build.props`
sets `Optimize` for every core project, so `dotnet test` runs the JIT's optimized code, not Debug's: the same numbers to
the bit (the plain set and every kept table pass; the ship in a storm to the last digit of her place and turn), about 1.5
times as fast. On a 4-core cloud machine the plain set took 1 min 22 s (3 min 53 s before), the boats' long set 89 min
(`MastTests` 48 s, 77 before) and the ship's 73.7 min (over 72 unfinished before); the rest of the long set a project at
a time, before and after: the island maker 1,550 s and 289, the sea 1,033 and 617, the sky 1,105 and 450, the patches 312
and 196, the islands' plan 164 and 65, the Editor's 92 and 40, the goals 117 and 40, the measurers 34 and 10, life 18 and 9. The ship's storm runs are all four
ways' 96 starts in one pool (`QuickRun.ShipOverStartsEveryWay`, `ShipInAStormTests`), and they and `ShipFireTests` use
every core the machine has (eight at most before). What is left is the sailing itself: the ship's water step is 3.1 ms,
2.35 of it the sea asked at her 325 hull corners (64 waves, four passes to find the water over a point), so the boats'
and the ship's long sets are bounded by the machine's cores, and a round skips them unless the boats or what they read
changed (`check/picked.mjs --long`).


**The sea asked at many places at once (2026-12-23):** in the .NET build `SeaWaves.SampleMany` works out as many places
together as the processor's vectors hold (`core/World/SeaWavesSideBySide.cs`), the same bits (`SeaSampleManyTests`); Unity has
no such part. A bent swell, a storm's swell or a place in the seam's band is still taken a place at a time. In processor time
on a 4-core cloud machine: `KeelLiftTests` 682 s before, 259 after; `ShipSailsTests` 157 min before, 52 after, of which part is
the seven courses at 40 degrees it only printed and no longer sails (`node tools/check/sailing.mjs course` prints them).

**A long class that passed is not run again; tests read islands from the cache (T128, the user, 2026-11-29: "Why not work
on test optimizations more?"):** `check/picked.mjs --long` skips each long class whose inputs' hash passed on this machine
(the pass record, `docs/work/how-we-work.md`, "A long class that passed on the same inputs is not run again"), and the
after-batch run's long step is `picked.mjs --all --long --run`. The core's tests and tools that made an island each time
read it through the island cache (`IslandsKeptInTheCore.For(seed, i, j, grant)` for a square, `Of(recipe, grant)` for a
recipe alone, `Settled(seed, placed, grant, order)` for a placed island): 28 of T124's 31 direct callers; three still make
theirs, each about the making itself: `ViewsTests.TheSameIslandGetsTheSameViews` (the same island made twice lays the same
views), the `census` (it counts the maker's shapings and the islands given beaches by force) and the `city` tool (it times
the settling). The ship's turn, stop and way under oars (`ShipOarsTests.SheTurnsAndStopsByOarsAndMakesWayIntoTheWind`)
are rowed by her crew at her three rowing places (`QuickRun.ShipCrew`), not one rower (the user: "One person rowing should
never exist"): round in 179 s within 29 m, stopped in 25 s, 2.5 knots into a fresh wind and 2.0 at 40 degrees off it, 96%
of the blades in the water in a 1 m swell. On a 4-core cloud machine (2026-11-30) the boats' long set passed through
`picked.mjs --long --run` (38 tests, 19 classes recorded), and the same command again ran none of them.

**The tools' tests on a machine with no build (T100):** `tools/lib/machine.mjs`'s `here` throws on a machine the game is
not built for (a Linux cloud job), so the six tests that need it (the horizon rules' picture sums, the T73 save
folder's, the two ship-dry ones, the island survey's two pop counts, T140: each runs the machine's python or names its
player's folder) pass there as
`# SKIP skipped: no build for this machine` (`noBuildHere`); `node --import <a file setting process.platform to linux>
--test "tools/**/*.test.mjs"` shows it on the PC.

A test of cost (T88, `ForestTreeTests.CheapOnTheWorkerThread`) holds the work done, not the time: the placing
counts what it does (a `ForestTrees.Tally`: places tried, ground samples, squares visited, trees compared ...) and
the test holds the counts exactly, which no machine's load moves. The clock is kept only as a loose alarm: the
fastest of five against a fixed reference loop timed in the same test (the placing's measured share of it, by 2),
so a busy machine passes and a threefold slowdown fails.

What reaches into the engine stays apart in its own file of the same class:
`Sky.cs` beside `SkyFigures.cs`, `WeatherHere.cs` and `CloudNoise.cs`, `Pace.cs` beside `PaceSettings.cs`,
`SeaWavesForJobs.cs` (the jobs' and the surf's Unity maths),
`WeatherAheadInPlay.cs` (`StormIn`), `Surf.cs` beside `SurfPeriods.cs`,
`HullShape.cs` (the meshes) beside `HullPlan.cs` (the shell's numbers),
`Hull.cs` (the mesh, the settings, the Rigidbody) beside `HullWater.cs` (the
sums), `UnityBody.cs` beside `IBody.cs`, `Boat.cs` (the Rigidbody, the
transforms, the sea and islands found, the berth's hold at the dock, the look)
beside `BoatStep.cs` and `BoatWeight.cs`. A file
added to the core must not touch the engine; one that does breaks
`dotnet build core`.

- `node tools/measure/weather/weather.mjs <the table> --core` prints a table from the .NET
  build; `--both` asks both and says where they differ. The tables' code is
  `WeatherTables` for both.
- **Sailing's quick run without Unity (T16):** `node tools/check/sailing.mjs [trip] [calm] [swell] [way]`
  (all four with none named; `--raw` the core's lines only; `--unity <file>` another kept run) builds
  `core/Sailing` and runs `core/World/QuickRun.cs`: the game's own boat and sea code (`BoatStep`,
  `HullWater`, `SeaWaves`, the gusts `Sky/WindGusts.cs`, the starting wind and the first trip's gust
  `Sky/StartingWind.cs`) on the core's raft (`CoreBoat`, `CoreBody`) and open sea, seed 1, from the
  scripted run's clock. `trip`: the first crossing from the wreck's raft site to the village's dock head
  in the starting wind (1.6 toward the village, gusts 0.15) over the seed's far swell, the gust's warning
  at 120 m and the gust at 6 for 4 s (B396) (the mast breaks by its own load), steered as `Probe` steers (by the
  way it goes, the sheet trimmed by `Sail.BestSheet`), rowing once the mast is broken, arrived within
  10 m; its line as the scripted run's scene 9. `calm`: the raft under full sail, manned, set going at
  2 m/s in a dead calm, made good each 10 s for a minute (`measure/sea/glass.mjs`, B87). `swell`: the raft held at
  five headings to the swell, its turn locked, sail down, no wind, roll and pitch rms over 40 s
  (`measure/sea/swell.mjs`, H02). `way`: before a level 1 wind with the helm amidships, no swell and the swell
  astern, on the quarter and abeam, 40 s after 15 s (`measure/sea/swell.mjs`, B112). The scenes run side by side,
  then a table sets each number beside the Unity run's: the first crossing from the machine's kept
  quick run (`tools/check/tour-quick.txt`), the others from the Editor tools' last measured numbers
  (`tools/lib/sailing.mjs`, `unityKept`; written again when those tools are run again), each with how
  far apart and, for times and speeds, whether within 15%. On 2026-11-19: the first crossing 6 min 04 s
  in both, 1.75 m/s against 1.76, the gust 103.8 m from the dock's head against 103.2, the mast broken
  102.6 m against 101.3, rowed in 59 s against 60; before the wind 1.05 to 1.19 m/s against 1.01 to
  1.09; the swell's shape as Unity's (roll abeam over roll ahead, pitch ahead and astern over pitch
  abeam) but each rms 10 to 35% apart; the calm's first 10 s +18%, its tail +20 to 38% (Unity's numbers
  are from before H02's swell and B112's orbit: with H02's first swell, 1.1 m and 177 m, the core's
  tail is 0.43, 0.30, 0.22, 0.17 against 0.39, 0.28, 0.22, 0.16). What differs and why: no land, dock
  or ground (the Unity raft starts at the wreck's beach and is aground 2 s; its worst tip, 24 degrees
  against the core's 16, is not judged: `TILT` in `Builds/tour.log` says when it came), no players' feet (the core's crew is a weight at the tiller),
  the core's raft floats on the sea's physics surface (`SeaWaves.Sample`) with no surf or shoaling near
  the islands, the sea built at once from the wind (`SeaWaves.Build`) rather than remembered, and the
  swell held at the scripted run's start. `QuickRunTests` (long) hold it within 15% of the Unity run's.
  Measured again in Unity on 2026-11-21 (T20, `measure/sea/swell.mjs` and `measure/sea/glass.mjs` on the Mac; `unityKept`): the swell held
  within 20% of the core's at every heading but the roll on the quarter (+32%), astern (+24%) and the pitch abeam
  (+40%, the smallest number); the calm and the way before the wind apart for the reasons `docs/work/how-we-work.md`'s
  check layers name, and the table marks those lines "named (T20)". `QuickRunTests` still hold the core's first crossing
  and the calm's second 10 s (0.61) to the T16 agreement; since T101 (2026-11-26) the way before the wind is held to the
  core's own numbers after B322 moved the raft's mast forward (1.06, 1.16, 1.15, 1.21 m/s within 5%; before it 1.17,
  1.19, 1.18, 1.14, and the quarter's 1.18 already broke the old 15% of Unity's 1.01), and the calm's coasting may
  rise by the swell's to and fro (0.02 m/s) from one 10 s to the next (after B322 0.31 then 0.32).
  It does not replace the Unity scripted run: it comes before it.
- **The crossing's wind and sea (T28):** `check/sailing.mjs cross` (`QuickRun.Cross`) sails in `CrossingSea`
  (`core/World`): every `WindEvery` (10 s) at the boat's place the wind as play's sky feels it
  (`WeatherAhead.At`, then `WeatherHere.Felt`) and the waves the last minutes' wind there raised
  (`SeaWaves.Remembered` on `WeatherHere.Past`, which play's `Sea` uses too), on the crossing's own seed;
  the hour shift 0 and latitude 15, as the scene. `node tools/measure/sea/crossing-sea.mjs [--leg 2700]` (Play mode)
  lays the village canoe at five points along the crossing, the clock put on to each point's share of a
  leg, reads the sea's weather and the waves' height there, then asks the core at the same seed, hour and
  place (`sailing.dll sea <seed> <hour shift> <world> <x> <z> ...`): within 0.3 of a wind level and 20% of
  the waves' height. The Render Graph's errors (B203's) are counted aside. Play's numbers on 2026-11-21 are
  `core/Tests.Integration.Sailing/CrossingSeaTests.cs`'s.
- After changing the weather or the sea, `node tools/measure/weather/weather.mjs kept` (out of
  Play mode) writes the Editor's answers again; commit them with the change.
- A change there is still compiled and tested in the Editor before a merge
  (`docs/work/how-we-work.md`, "Without Unity").

`node tools/check/given-back.mjs [--all] [folder or file ...]`: every mesh, material, texture, buffer and event of the
far cities, the caves, the crossing and the air with the line that gives it back, or none.
