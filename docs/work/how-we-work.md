# Working the backlog unattended

For an agent (or a person) taking tasks from the backlog (GitHub's issues, one a task; `node tools/work/backlog.mjs next`) with nobody
to ask. Read this, then `CLAUDE.md`, `unity/CLAUDE.md` and
`docs/work/HANDOFF.md`, then the task's write-up (its issue's body: `node tools/work/backlog.mjs show <id>`) and the topic files in
`unity/docs/` it touches.

**The loop first (the user, 2026-12-22):** the build, measure, learn loop is to be as fast as it can be, and as much of
the checking as possible moves into plain simulation code that runs with no Unity (the plain C# under `core/`, proved by
`dotnet test`), not into checks that need the Editor or a build. A new check is written against the plain core first;
one that needs Unity says why in its tool's first line (`docs/work/prototype-mode.md`).

## Who does what (the user, 2026-11-16)

- **The curator** (the user's own session, on Fable) keeps the backlog: which
  tasks are in it and in what order, each task's spec and its "Done when",
  the questions that are the user's, and the roadmap. It starts a builder
  for one task at a time, and when the builder is done it reads the
  builder's report on the issue and the diff, checks the numbers against the spec, and says to the
  user what was proved and what waits on them. **It does not build.**
- **The builder** (an agent on Opus, started by the curator for one task)
  builds that task as this file says, proves it, merges it or marks it
  `Blocked`, and writes its report on the task's issue. **It does not change a write-up's goal,
  the order, or any task but its own**; what it finds goes in the
  report under "Found on the way" and the curator makes the tasks.
- **The user** judges what needs eyes, ears and hands, and answers the
  questions.

## The branches: git flow (the user, 2026-12-03; D54)

- **`develop`** is the one development line: every task's work comes back to it. The tools read it from one place,
  `tools/lib/branches.mjs` (`developTip`, `origin/develop`), so no tool names a branch of its own.
- **`main`** holds releases only. A release merges `develop` (or a `release/<version>` branch cut from it for the
  release's last fixes) into `main` and tags it `vX.Y.Z-alpha` (`v0.0.14-alpha` next; a minor or a patch bump). Only
  the user releases: nobody else pushes to `main` or tags.
- **A task's branch** is cut from the tip of `develop` and named by its kind: `bugfix/<id>-<name>` when the task is a
  fault someone found (its name ends "(found by ...)": the PC, the Mac, a check, a task, the user's playtest);
  `chore/<id>-<name>` when its issue is labelled `kind:chore` (T142: work that adds no capability to the game or its
  tools: docs, measurements and baselines, tool upkeep, renames, dependency and workflow upkeep; the curator sets the
  label when filing, `backlog.mjs add --chore`); else `feature/<id>-<name>`; the name is the first six words of the task's name. `node tools/work/backlog.mjs take` and
  `show` print it (`branchFor`). It comes back to `develop` by a merge after its checks pass.
- **A prototype line** (`look/<issue>-<name>`, #1542) is a branch for an experiment's look rounds: below, "Prototype mode".
- **A hotfix** (`hotfix/<name>`) is cut from `main` for a fault in a released build, merged into `main` (tagged, a patch
  bump) and back into `develop`. The user's word starts one.
- **Who merges:** the curator decides what lands in `develop`; the builder (one task) or the batch's merger (several,
  the batch-merge skill) merges it at the curator's brief once its checks pass. Never a force-push to `develop` or
  `main`.
- The lint fails a retired development line named anywhere but the history (`docs/work/RULINGS.md` and
  `docs/design/studies/`): name `develop`.

## Prototype mode (#1542, the user, 2026-12-22: "fast iteration on a look is fine, as long as the tidy-up at the end is never lost")

The whole of it, for a stranger too: `docs/work/prototype-mode.md`. In short:

- **An experiment's look rounds** go on a prototype line, `look/<issue>-<name>` (`backlog.mjs take` and `show` print it for
  an experiment), cut from `develop`; each round a commit `#<issue> round <n>: <what changed>`, iterated unmerged with a
  compile, pictures and a sheet.
- **Two lints:** on a `look/` branch `node tools/work/lint.mjs` runs in prototype mode by itself (its first line says so):
  the structure rules (`tools/work/rules/structure.mjs`: a switch's value read by a copy of the reader; a class named by an
  experiment's switch not plain or with no test in its module's `core/Tests.<Module>`; a shader include over 800 lines or
  grown over 10% on the branch; a shader line over 200 characters; one look's names inside another look's branch) are
  counted warnings, and it lists the branch's changed files as a plain half with tests, a plain half with no test, or
  Unity-only, for the tidy-up. Every other rule stays an error: the module walls (assemblies, references, layers, modules,
  far), the command line read in one file with every switch registered and off by default, GameClock, no comments.
  Everywhere else the full lint holds the structure rules: an error unless `tools/work/structure-known.txt` lists it (today's
  offenders, the curator's, only shrinking). `tools/work/merge.mjs` always runs the full lint (`--full`).
- **What a prototype owes:** a look judged right merges to `develop` with its switch off by default and its line in
  `tools/work/prototypes.txt` (its switch, its experiment's issue, its tidy-up's issue, the day it began); the lint fails a
  switch with an experiment's issue and no line (unless `tools/work/prototypes-known.txt` lists it as no prototype), and an
  owed switch on by default, gone from `World/CommandLine.cs` or with another issue. Only the tidy-up's task takes the line
  out, and only then may the switch go on by default. The release prints the lines (`node tools/work/prototypes.mjs list`);
  `node tools/work/prototypes.mjs daily` is the daily report's line.
- **Round times:** `node tools/work/rounds.mjs [branch]` prints each round's minutes, the median, and flags a round over 30
  minutes or a median doubled against the first five; with the step log (`unity/Builds/steps.log`, written by the compile,
  the build, the picture tools, the slow checks and the merge's gates) each round's build, measure and learn. Baseline,
  2026-12-22 on `look/sky-rounds`: rounds landed 6 to 15 minutes apart (median 11.6, two rounds over 30).

## GitHub's checks (T140, the user, 2026-12-03: "make them unavoidable")

`.github/workflows/checks.yml` runs on GitHub's own Ubuntu machine, .NET 8 and Node 22, no Unity, on every push to
`develop` and every pull request into it, the change read since the pull request's base or the push's last tip (a
branch's first push: where it left `develop`):

1. the lint (`work/lint.mjs --full --base <base>`, the full lint whatever the branch, #1542: the code's rules, the module map's reaches and the sealed and cut assemblies);
2. the test projects (`check/test-projects.mjs --check`);
3. the tools' tests (`node --test "tools/**/*.test.mjs"`; those that need a build skip, `noBuildHere`, `tools/CLAUDE.md`);
4. the core's picked set (`check/picked.mjs <base> --run`: `dotnet build core` when it picks none).

A step that fails stops the run. Once a day (04:30 UTC) and by hand (Actions, "checks", "Run workflow") it runs the
whole plain core set on `develop` (`check/picked.mjs --all --run`) in place of the picked set. The long set, Unity's
checks, the guards and the pictures stay on the PC's nightly and the after-batch run. NuGet's packages are cached by
the core's project files.

**Its result and time (2026-12-03):** on the T140 branch (the workflow and a tools test, from `develop`'s tip) green in 3
min 40 s: the lint 6 s, the test projects 2 s, the tools' tests 9 s, the picked set (no core project picked, so
`dotnet build core` and the tools' tests) 2 min 43 s, the rest setting up. A branch with one comment added to
`World/Seeded.cs` failed at the lint in 20 s, naming the line. The whole plain set (24 projects, 1,377 tests, every one
passed) took 6 min 17 s with its build on a 4-core cloud machine; on GitHub's it is expected about the same.

**A failing check blocks a merge into develop: branch protection is the user's to set.** On GitHub: Settings,
Branches (or Rules, Rulesets), add a rule for `develop`: require a pull request before merging; require status checks
to pass, with the check `checks` (it appears in the list once it has run on a pull request) and "require branches to be
up to date"; block force pushes and deletions. Leave "do not allow bypassing" off if the curator's batch merges are
pushed straight to `develop` (a direct push then still runs the checks, after the fact); turn it on to make every
change go through a pull request. The same for `main` with the release's own steps.

## Two builders, two machines (the user, 2026-11-17)

The PC and the Mac each have a builder working through the backlog at the
same time, each with its own Unity Editor, both merging into
`develop`. A task's `machine:` label (its lane) says which machine
builds it (none: either).

- **Take a task** with `node tools/work/backlog.mjs take pc` (or `mac`): it labels
  the first task your machine can start `status:doing` and `by:<you>` on
  its issue, and prints the issue; the other builder sees it at once, with
  nothing to commit. Two takes at once cannot both get it: `take` re-reads the issue before writing, adds its
  `by:` label, reads it back, and when another taker's label is there too the one labelled first keeps it and the
  other takes its label off and goes on to the next task. Read the write-up with `node tools/work/backlog.mjs show <id>`.
- **Your machine's numbers are your own.** The scripted run repeats
  exactly on each machine but the two machines differ from each other.
  Judge your change against a run made on your machine, from the tip you
  branched from, at the start of your task; keep that run. The kept files
  are `tools/check/tour.txt` and `tools/check/tour-quick.txt` (the PC's) and
  `tools/check/tour.mac.txt` and `tools/check/tour-quick.mac.txt` (the Mac's): write
  only your own machine's. `tools/check/tour.mjs` (and `tools/check/tour-editor.mjs`)
  picks the machine's file by itself (`tools/lib/machine.mjs`).
- **Before you merge:** `git fetch`, rebase your task branch onto the tip
  of `develop`, and if the other builder's work came in under you,
  compile and run the tests again (and the quick scripted run if game
  code came in). Then merge it into `develop` and push. If the push is refused, the
  other builder got there first: fetch, rebase, check, push again.
- **Conflicts in the made files:** the backlog is no longer a file, so two
  builders' tasks never conflict in git. The scene
  (`unity/Assets/Boat/Scenes/SailingTest.unity`) is made by the builder
  script: resolve it by rebuilding it (`node tools/make/compile.mjs build`).
- **When your task is done or blocked, take the next.** Stop when
  `take` says nothing can be started, or when the same kind of failure
  has blocked two tasks in a row.
- **A second builder on the PC (T07):** the PC has a second clone,
  `C:\Users\Andrew\Development\boatgame-2`, with its own Editor (open it
  from that folder by its full path: `unity open "<the clone>\unity"`; the
  `unity` command and the tools find the Editor by the folder they are run
  in), its own `Library` and its own build. Its builder takes with
  `node tools/work/backlog.mjs take pc2`: the first startable `pc` task not in
  hand, marked `by pc2`; the first clone's builder takes with `take pc`.
  Work only in your own clone: never run git, `unity` or a tool in the
  other's folder, and stop only your own Editor (by the pid `unity status`
  shows for your project, never by name). The two clones are one machine:
  they share the PC's kept files (`tools/check/tour.txt`, `tools/check/tour-quick.txt`),
  and the scripted run's hash is the same from both on one commit. Copy the
  robot figure (`unity/Assets/Starter Assets`, not in git) into a new clone
  before its first import, or the scripted run's body lines differ. The
  clones also share the graphics card, the save folder and the settings, so
  every tool that measures frame times or takes pictures, or sets the save
  folder aside, takes the **graphics lock** first (`tools/CLAUDE.md`): the
  second waits, saying for whom, and goes on when the first is done.
  Compiling, the tests and an import are not locked: a measurement made
  while the other clone compiles or imports can be slower; run it again if
  it breaks the 7% rule.
- **Never run git commands that move files under an open Editor**
  (`stash`, `checkout` of another branch, `rebase`) while it is in Play
  mode or mid-import: wait for `unity status` to say ready, and rebuild
  the scene after if the scene file changed.

## Without Unity (T08)

The weather, the storms, the sea's waves, the pace and the islands' plan
build and test with .NET alone (`core/`, the glossary's **core**): a
machine with .NET 8 or later and git but no Unity can work on them.

- `dotnet test core` builds the game's own files from `unity/Assets/`
  (linked, not copied) with stand-ins for Unity's maths (`core/UnityMath/`),
  and runs the Editor's pure tests (storms, weather, islands) and checks the
  Editor's own answers (`core/Tests/editor-numbers.txt`).
- **Before a push that touches `unity/`, run `node tools/check/unity-compile.mjs`**, with `--shaders` when a `.shader`,
  `.hlsl` or `.compute` changed: it compiles the game as Unity does with no Unity on the machine, and must end "all N
  assemblies compile" (and "all N shaders compile"). What it cannot know is in `tools/CLAUDE.md`; the Editor still
  compiles before a merge.
- **The long ones (T17):** a test or class marked `[Category("Long")]` (and the slow questions in
  `EditorNumbersTests`' `LongQuestions`) is skipped by the plain `dotnet test core`
  (`core/Tests/default.runsettings`; about 4 minutes on the Mac since T39 as one project, 2.5 on 4 cores as a project a
  module side by side since T104), and run alone by
  `dotnet test core --settings core/Tests/long.runsettings` (about 28 minutes on the Mac). Mark a new core test
  long when it takes over about 5 s, or when its class's shared tables do; never weaken one to make
  it fast. The Editor's runner (`tools/check/tests.cs`) ignores the category and runs every test.
- **Which long tests a round runs (T122, the user, 2026-11-29: "Isn't an hour long test suite a smell?"):** a round (a
  task's proof, a batch before it merges) runs `node tools/check/picked.mjs <base> --long --run`: of the picked projects,
  only the long test classes that read a changed file (`tools/lib/longreads.mjs`). A class reads, of the files its test
  project compiles, its own file and those its types reach, a file at a time (not every file of their modules, #1659), and
  what no name shows: a `[SetUpFixture]` run before every test of the project with what it hands over (the sky's tests are
  handed the nearest great city, so a change to the island maker or a city's kit runs the weather's long tests), a face
  filled as the game loads (`PlanFacesFilled`), a type found by reflection, a type's other partial files, every stand-in
  for Unity (`core/UnityMath/`: a change there runs every long class), a vendored package its project builds, and the data
  files it names. A class is long by its own name: a subclass marked `[Category("Long")]`, a long test case. A change to
  how the tests are built (a `.csproj`, `.props`, `.targets`, `.runsettings`) runs every long test of the picked projects,
  and a picked line that says everything runs the whole long set; an experiment's code (`core/Experiments/`), which no
  project compiles, runs none (the few files a test project does compile, the wind study's, run as its helpers). **A picked class that runs no test fails the round** and is never recorded as a pass. A long
  test that reaches a file some other way is missed by a round, and by the pass record too, which goes by the same files:
  only `picked.mjs --all --long --fresh` runs it. A failure in the whole long set after the merge (the after-batch run, the
  nightly, `make/nightly.mjs`) is bisected over the batch.
- **The slow checks by one command (#625):** `node tools/check/slow.mjs` in place of `picked.mjs <base> --long --run`: it runs the
  long classes that can come out otherwise since they last passed on this machine, by the files each one ran, side by side on
  all cores, and ends with one page of what is red. **Once a week `node tools/check/slow.mjs --week`,** which also runs all that has
  not passed for seven days whatever changed: a reach the listing missed is found there. A test's list of cases (`TestCaseSource`,
  `ValueSource`) only names them: what it works out is paid by every run of that project, whichever test was asked for
  (two such lists cost every run of the island maker's tests over a minute).
- **A city-plan change retakes the seeds it moves (B381, 2026-12-05):** `IslandSeedsTests` pins every seed's islands,
  and a chalk plan change moved seeds 4 and 9 over four merges (C107, C112, C114, C129) with nobody retaking them. A task
  that changes a city's plan runs the long seeds test (`IslandSeedsTests`) and, where a seed moved by its intent, retakes
  that seed's value in its own commit, naming itself; a seed moved by no intent is a fault to report.
- **A long class that passed on the same inputs is not run again (T128, the user, 2026-11-29: "Why not work on test
  optimizations more?"):** `picked.mjs --long` (a round, and `--all --long`, the after-batch run's long step) keeps a
  **pass record** in `.cache/long-passed.json` (`tools/lib/longpass.mjs`, never committed): for each long class a hash of
  what it reads (the same files a round picks it by, above, its project, the build's `.props`, `.targets` and
  `.runsettings`, and the .NET version) and its last pass. A class whose hash passed is skipped
  and named with when it passed (`long: N of M classes skipped ...`); with `--run` each class's result is read from the
  run's trx files (`.cache/long-runs/`) and recorded, a failed one taken out. `--fresh` reads no record (`--all --long
  --fresh` runs everything; `make/nightly.mjs --after-batch --fresh`). The nightly's clone keeps `.cache` through its
  clean, so the record and the island cache last from night to night there.
- **The cities are laid once a run (T122):** every city test lays its city by `CityPlanTests.Settle(seed, which)`, kept
  for the run by seed and island (so `(1, "3")` and `(1, "bone")`, both Rik, are laid once) and shared by every class; a
  test that changes the city it is given (undoes its earthworks, strips its quays) lays its own with `CityPlanTests.Lay`.
  A shared city is checked against its digest each time it is handed out, so a test that changed one fails the next.
- **Bone only (the user, 2026-11-29: "Bone only, others off"):** the city tests check only the cities whose kind is in
  the game, `CityPlanTests.ThemesInPlay` (the bone city: Rik, seed 1, Mawas, seed 13, and the other bone samples; and,
  since C107, the chalk city, which is going in: Tonos, seed 6, and the chalk samples). The other seven kinds' cities
  are left out of every run, round and nightly: a test of them alone is skipped with its reason, a list of them is cut
  to its cities in play. A kind is put back by adding its id to that one list.
- **The picked set (T97, T105):** `node tools/check/picked.mjs [base]` prints which of the core's test projects (a
  project a module, T104, `docs/work/test-projects.md`) the change since base (the tip of `develop` by default)
  runs, and why, and `--run` runs them side by side (`dotnet test` on a solution filter of them, the long ones kept out as
  the plain run keeps them; `--long` their long ones alone). It is read from the projects themselves, not a table: a game
  file runs every project that compiles its module (the project's `BoatModule` rows), a test file the project its row in
  `core/Tests.props` names (the rest when none does), a helper the projects that compile it, a project file that project,
  `core/Tests.props` changed only in its rows the projects those rows name; docs, tools and game files the core does not
  compile run none; a file in no module, `core/UnityMath`'s or a core file outside every project's list, or a project
  file changed beyond its links runs the whole set. `tools/work/test-modules.txt` holds only the path rows for what lies
  outside the game's code, and the **stops** (`stop <module> <project>...`, the curator's, none set): for a change in
  that module those projects run only their **smoke** tests (`[Category("Smoke")]`, one or two quick tests a project, 31
  in all, about 15 s with every project's start), `--smoke` adds the smoke of every project not picked, and `--stops
  <run>/*.trx` proposes stops with the seconds each cuts. `--check` (in the tools' tests) proves the map agrees with the
  projects: every file a project compiles selects that project. **The picked set is enough for a task's own proof** (step
  1 of the batch's regression test, below), and for a cloud or core branch's report. **The whole set runs** for a batch
  before it merges, after it is pushed (the after-batch run's `core` step: the plain set, then the long set, T105), for a
  release, and whenever the picked line says everything. **After a rebase** (the tip moved under a batch whose checks
  passed), `picked.mjs --again <the old tip>` names only the projects that both the batch and the commits that came in
  pick; none, and the core's tests need not run again. No tool retries a merge by itself: the merger runs it. What a landing cost before and after: `docs/work/test-costs.md` (T97), `docs/work/test-projects.md` (T105).
- Tests print with `TestContext.Out?.WriteLine`; `node tools/work/lint.mjs` fails `TestContext.WriteLine(`
  in a test file (it throws in the Editor's runner).
- `node tools/measure/weather/weather.mjs ... --core` prints the weather's tables (`storms`,
  `home`, `waves`, `script`, the weather ahead) from the .NET build.
- `node tools/check/sailing.mjs` (T16) sails the core's raft on the core's sea: the first crossing as the
  scripted run sails it, a calm's coasting (B87), the swell's feel and way (H02, B112), each set beside
  the Unity run's (`tools/CLAUDE.md`).
- **It is still checked in the Editor before a merge.** A change to that
  code is compiled and tested in the Editor and, if it changes the numbers,
  the kept answers are written again from the Editor (`node
  tools/measure/weather/weather.mjs kept`) and committed; `weather.mjs ... --both` says
  where the two differ. Anything that needs the engine (the sea as it is in
  play, the hulls, the sky's look, the scripted run) needs a Unity machine.

### Merging branches built without Unity, in a batch (the user, 2026-11-18)

Cloud and core builders push `feature/<id>-...`, `bugfix/<id>-...` or `chore/<id>-...` branches (older ones `claude/...` or `task/...`) and never merge. A Unity
machine merges them **as a batch**: put every waiting branch onto the tip together (rebase or merge each
in, resolving conflicts), then run the checks **once** on the whole: compile, EditMode tests, `dotnet
test core` and the long ones the batch reads (`node tools/check/picked.mjs <base> --long --run`, T122; the whole long set
only when that line says everything), lint, the quick scripted run (and the full run and two players when any of them touches
play). If all pass, push the lot. If something fails, **bisect**: drop half the branches, check again,
and so on until the one at fault is found; merge the rest and hand that one back to the curator. A batch
waits for no new branch once its checks have started. A failure the merger can fix in a line or two (a
test that fails only in the Editor's runner, a csproj listing) is fixed in its own commit, not bisected.
**Lay the scene before the checks:** a branch made without Unity that adds a scene part, or gives one a new field, cannot
bring the scene that holds it. `node tools/make/compile.mjs build`, then commit the scenes with the materials and `.meta`
files it made, so that what is checked is what is pushed (2026-12-23: the talk and the broken cliffs would have done nothing).
Core tests print with `TestContext.Out?.WriteLine`, never `TestContext.WriteLine` (it throws in the
Editor's runner, `tools/check/tests.cs`, but passes in `dotnet test`; `node tools/work/lint.mjs` fails it).

### Unity tasks in a batch too (the user, 2026-11-20: "merge multiple things then bisect if we regress")

A Unity builder given several tasks builds each on its own branch with its own proof (its **Done when**, the
tests of the classes it touches, its pictures and its frame rate), but runs the heavy layers **once for the
batch**, not once per task: stack the finished tasks one commit (or merge) each onto the tip, then run the
full EditMode suite, `dotnet test core` and the long ones it reads (`check/picked.mjs <base> --long --run`, T122), the quick and full scripted runs and two players on
the whole. All pass: push the lot and set each done. A regression: **bisect** over the stacked tasks
(`git bisect` with the check that failed, or drop half and check again) until the task at fault is found;
push the tasks before it, fix that one or hand it back, and go on. Each task keeps its own commit and its
own report on its issue, so a later bisect lands on one task. A rebase over another machine's merge before the
batch's checks costs nothing extra; one after them needs only compile and the quick run unless game code
came in.

## Rules from the audit (the user, 2026-11-22)

The audit (`docs/design/studies/audit-2026-11-22/report.md`) found that nothing looked at the built game's picture, and
that faults were closed without having been seen. From now:

1. **Seen wrong first.** A playtest fault is shown, in a build, before its fix is done: the picture, the film or
   the failing number goes in the log. A fault that cannot be shown is `Blocked` with what was tried, never `Done`.
2. **A look measure fails on the old code first.** A task that changes how something looks gives the number before
   and after, from a measure that failed before.
3. **Looks are judged from the build.** Pictures for a "Done when" come from the built game
   (`node tools/views/views.mjs`, T52), not the Editor's Play mode.
4. **Each task names its layer** (near, middle, far, sky; `tools/work/layers.txt`, D20). `node tools/work/layers.mjs` says
   which layers a branch touches and their checks. A task whose spec names one layer and whose changes touch
   another stops and says so.
5. **The sea and the horizon are drawn from the world, never from the screen** (D20). Only the near-water part of
   the sea may read the screen. One writer for each shader global.
6. **No new look of the sea or the sky** is built until the far field has its one owner (F06 done).
7. **"Not proved" is the curator's to close:** each such line becomes a task or is struck by the user at the end
   of the batch.
8. **The scripted run's kept answers and the frame rate's lines move only by the curator's commit**, never in the
   task that moved them: the builder says what moved and why.
9. **A release:** build, then the guards, the golden views and the horizon set on that build, the golden views' sheet for the user (`check/golden.mjs release-sheet <the last release's tag>`, T159), then the tag.

## The backlog is GitHub's issues (T72, the user, 2026-11-23 and 2026-11-24)

Every task is an issue of `anweather/boatgame`, open or closed, found by its id in its title (`<name> [<id>]`). Nothing of
the backlog is a file in the repository any more (the files went in T72; git's history keeps them, and each finished
task's issue names the commit that last held its write-up, its log and its pictures).

- **What an issue holds.** Its body: a hidden head the tools read (`<!-- task {"id", "order", "needs", "waits", "spec"} -->`),
  the task's name, its size, who, machine, milestone and needs as links, and the write-up (the spec: Goal, Build, Done when,
  Not in this task). Its labels: `type:task`, `status:` ready, doing, done, blocked, decide or later (done is closed),
  `size:`, `who:` builder, curator, user or mac, `machine:` the lane, `by:` who took it, `theme:`, `asked-by-the-user`,
  `waits-on-the-user`. Its milestone: M1 to M5, "How we work" or "Later". What it needs: the head's ids (the tools'
  truth) and GitHub's blocked-by links. Its comments: the builders' reports, and from before T72 its log entries.
- **The tools.** `node tools/work/backlog.mjs`: `next`, `list`, `show <id>` (the write-up), `tree`, `check` read the issues
  (and keep a copy in `.cache/backlog.json`, never committed; `--offline` reads only the copy, `fetch` makes it again);
  `take <taker>`, `set <id> <status>`, `report <id> <file>`, `add` and `need` write them. Change a task through the tools
  or on GitHub, but keep the head as the tools write it.
- **The tree.** A theme, an epic and a feature are each an issue (`type:theme`, `type:epic`, `type:feature`), each under its
  parent as a sub-issue, and every open task under a feature; `node tools/work/issues.mjs check` fails an open task under
  none. `node tools/work/backlog.mjs tree` prints it with the issues' numbers.
- **The board** is the GitHub Project "Boat Game" (https://github.com/users/anweather/projects/4): every open task and idea a
  card, in columns by status (Ideas, Later, Waiting on the user, Blocked, Ready, In progress, Done), with its theme and epic
  as fields. `set` and `take` move a task's card; `node tools/work/issues.mjs board` puts every card right.
  Its Priority field and the label `priority:p1|p2|p3` (the user, 2026-12-19: p1 what a player sees or feels, p2 new play,
  p3 tools, tidy code and test speed) order the queue: `next` lists and `take` takes p1, p2, p3, then none, each kept in order.
- **Ideas come in as issues** labelled `idea` and `needs-grooming`: from GitHub (the Idea form, or any new issue given the
  `idea` label) or `node tools/work/issues.mjs idea "<a line>"`. `node tools/work/issues.mjs ideas` lists what waits. Grooming is
  the curator's: an idea becomes one or more tasks under a feature (`backlog.mjs add`, then
  `node tools/work/issues.mjs groomed <issue> <task ids>` closes it with links), or it is closed with the reason, or it stays
  an idea. An idea is never built from.
- **A new task (the curator):** write its write-up in a file (Goal, Build, Done when of at most six lines, Not in this task),
  then `node tools/work/backlog.mjs add <id> "<name>" --size S --who builder --group M1 --feature <the feature's issue>
  [--lane pc] [--needs A,B] [--after <id>] [--status ready|later|decide] [--waits "<what>"] [--chore] --spec <the file>`. It refuses an id
  already in a title. Two adds of one id at once both make an issue, and the later issue is renamed to the next free id
  (said on stderr). The issue is made labelled `type:draft-task`, so no one counts it as a task, and becomes `type:task`
  only once under its feature; an add that fails between says which issue it left, and the same add again finishes it.
  `--chore` labels it `kind:chore`, so its branch is `chore/` (T142). Its place in the order is after `--after`'s task, or last.
- **Rulings** that belong to no task (the curator's and the user's) go in `docs/work/RULINGS.md`, a line each with its date.
- **A session with no `gh`** (a cloud session that can push a branch but not reach GitHub's issues): its report is
  the body of its branch's last commit, under a line `Report:`; the machine that merges the branch puts it on the issue
  (`backlog.mjs report`) and sets the status. A cloud session that designs the world writes its new tasks' write-ups as
  files under `docs/work/new-tasks/<id>.md` on its branch, with a first line giving the `add` command's flags; the curator
  runs `add` for each and deletes the file in the merge.
- **A cloud session reads the backlog by REST (T106):** GitHub's GraphQL is refused there (HTTP 403), so `show`, `next`,
  `list`, `tree`, `check` and `fetch` read the issues by REST once GraphQL has refused, and the repository's name comes
  from `git remote` (`gh repo view` only when the remote is not GitHub's). On the PC and the Mac GraphQL works and is used
  as before. A write GitHub refuses (`take`, `set`, `report`, `need`, `add`) changes nothing and says what to put in the
  `Report:` instead (exit 3).
- **Without a network** a builder reads the copy (`--offline`) and writes nothing to the backlog until it has one again:
  its report waits in a file under `unity/Builds/docs/design/reports/`, and `report` and `set` are run once it can.

## What a task costs (T103, the user, 2026-11-26)

Every commit carries what the agent work behind it cost, as trailers, and a report reads them back.

- **Install it once a clone:** `node tools/work/lint-install.mjs [a name for this machine]` puts the lint's
  `pre-commit` hook and the cost's `prepare-commit-msg` hook in place (`tools/telemetry/install.mjs`; the name defaults
  to `boat-pc` on Windows, `mac` on a Mac and `cloud` in a cloud session). A cloud session runs it before its first commit.
- **What a commit gets** (`tools/telemetry/commit-cost.mjs`, from the transcripts Claude Code keeps under
  `~/.claude/projects`, every session whose folder is in this clone, its subagents' with it, since the clone's last
  commit): `Host:` the machine, `Host-Time` the minutes, `Host-Tokens`, `Host-Context`, `Host-Tools` (calls, failed),
  `Host-Checks` (the minutes the checks' commands ran, by kind: `dotnet test`, the tools' tests, lint, compile, the
  scripted run, two players, guards and the rest) and `Host-Merging` (the minutes of `git merge`, `rebase`,
  `cherry-pick` and `stack.mjs`). Where none can be had it writes `Host-Cost: not had (why)`: no Claude Code session
  made the commit (a person's), or the session keeps no transcript here. It never stops a commit, and an amend or a
  rebase keeps the trailers the message has.
- **Reading it:** `node tools/telemetry/task-costs.mjs [--since <date>] [--price <$ a million input tokens>]`: per week and per
  task, the median minutes, cost (in input-token equivalents, and dollars with `--price`), cost a code line, the share
  of minutes spent merging and on checks. `node tools/telemetry/dev-speed.mjs [--since <date>]`: per week from git alone, tasks
  finished and the median commits, code lines and hours a task. The "before" is `docs/work/dev-speed-baseline.md`, with
  how to take the "after". `tools/telemetry/feature-costs.mjs` is the older report by merge, with outliers and clusters.

## Before you start

- **The Unity Editor must be open on `unity/`** (6000.3.27f1). Everything is
  driven through the `unity` CLI against the open Editor; there is no
  headless path. If `unity status` does not answer, stop and say so in
  a report on your task's issue: nothing else can be done.
- **One agent at a time in a clone.** Each clone has one Editor and one build folder; the PC has two clones (above).
- `git status` is clean and you are on `develop`, up to date.
- Run the baseline once and keep its output: the tests (`node tools/check/tests.mjs`), the scripted run (`tools/check/tour.mjs`),
  `tools/make/build.mjs`, `tools/make/net.mjs <folder> 60`. If the baseline itself
  fails, fix that first or stop: do not build on a broken base.

## Sizes, from what tasks have taken (the curator, 2026-11-21)

Measured over the batches of 2026-11-21 (seven PC batches, about 35 tasks; the Mac's alongside):

- **S**: about 20 to 30 minutes of a builder's time, with its share of the batch's checks. Five make a batch of
  about two hours. One look or one rule changed, one tool fixed, one bug found and mended. Most playtest fixes
  were S.
- **M**: about 60 to 120 minutes. A new system with its plan in the core and its drawing in Unity (the soft sand,
  the hands in the sand, the building kit, a forest of new kinds), or a change that touches the network and the
  save. One or two in a batch, with S tasks round them.
- **L**: more than a batch. Split it into S and M tasks before it is `ready`; an L row is a marker for later.

A builder that finds a task bigger than its size says so in the log, and the curator resizes or splits it.

A `ready` row whose spec is days old was found on an older tip: reproduce it first, and if it no longer happens
close it with the proof (the picture or the number) rather than building a fix.

## The order

Take the `Ready` rows in the order `docs/work/ROADMAP.md` gives ("the first
batch": M1, then M2). A task that needs another (the tracker's "Needs") waits
until that one is `Done`; if that one is `Blocked`, skip both. Skip `Decide`, `Blocked` and `Later` rows: do not answer the user's
questions for them. A spec "written to the recommended answer" is for after
the user has said yes.

## One task

1. `node tools/work/backlog.mjs take pc` (or `set <id> doing`): the issue is labelled doing, by you. Read its write-up
   (`node tools/work/backlog.mjs show <id>`).
2. Branch from the tip of `develop` by the name `take` printed: `feature/B07-the-storm-looks-it`, or
   `bugfix/F30-an-afternoon-storm-s-haze-over` for a fault someone found, or `chore/T138-...` for a chore (above, "The branches").
3. Build what the write-up's **Build** says, inside its **Not in this task**. A new behaviour is seen on the page first
   (`node tools/make/new-rule.mjs <Name> --in <Module>`), anything else without Unity where it can be (`node tools/see.mjs`
   lists what shows what), and Unity is opened for what those cannot show.
4. Prove every line of **Done when**, with the commands it names. Keep the
   outputs.
5. Run the check layers your change touches ("The checks, in layers", below), and say which in
   the log. Commit your machine's new kept file of the scripted run if you ran it (`tools/check/tour.txt` on the
   PC, `tools/check/tour.mac.txt` on the Mac).
6. Update the docs the change touches: the topic file in `unity/docs/` (where
   things are, how to check them; `unity/CLAUDE.md` is only the map), `docs/design/GLOSSARY.md` for a new word, the ADR's "As
   built" if a decision's state changed, `docs/work/HANDOFF.md`'s "What is built".
7. Commit on the task's branch, in the repository's style (a sentence saying
   what the game now does), with the trailers the session gives.
8. **If every check passed:** merge into `develop` (`git merge --no-ff`, so the task is one merge on its line),
   push, `node tools/work/backlog.mjs set <id> done`.
   **If not, after an honest try:** push the branch as it is, mark the row
   `Blocked`, and do not merge. Go on to the next task from a clean
   `develop`.
9. Put your report on the task's issue (below), with what one sees on the page, its picture, and what Unity was opened for: `node tools/work/backlog.mjs report <id> <file>`.

## The batch's regression test (the user, 2026-11-22: "Swiss cheese. Large changes in batches. Regression test the batch. Bisect to find regressions.")

This is the rule now; where the table under "The checks, in layers" below says otherwise, this wins. A batch's
checks had grown to over an hour (the long core set, every guard, two players, three rounds of frame rate), and
the slow ones caught nothing a batch needed to know before it merged. The layers still all exist; what changes is
**when** each runs.

**1. Each task, while it is built:** its own "Done when", the tests of what it touches, lint. Nothing slow. The core's
tests of what it touches are its picked set (`node tools/check/picked.mjs --run`, below under "Without Unity"),
and the long tests that name it (T180): `node tools/check/long.mjs --run` on the committed tip, then `long.mjs --check`
before saying it passed; a plain run's count leaves the long ones out, and its last line names those it skipped.

**2. The batch, before it merges: the regression test, about 15 minutes.** Stack the tasks, then once on the lot:

| Always | Takes |
|---|---|
| lint, compile, the Editor's tests (`check/tests.mjs`), the tools' tests | about 3 min |
| the slow mode of health, `node tools/work/health.mjs --slow` (#1789; it runs the full lint itself): what only the compiler and the history know, the ten findings that matter most first; it fails when a kind it holds has grown, and says at the top of `health.mjs` which module has stood under 5 for a month | about 2 min |
| `dotnet test core` (not its long set; the whole set, not the picked) | about 2.5 min |
| the quick scripted run (`check/tour.mjs quick`) | under 2 min |
| the islands' kept fingerprints, the long seeds test (`dotnet test core/Tests.Landplan --filter "FullyQualifiedName~IslandSeedsTests"`: seeds 1 to 20; T149, the waterfall and the shrine moved seeds 2 to 20 and only seed 1, in the plain set, was retaken, so it sat failing unseen; too slow for the plain set, every batch runs it whatever it touches) | about 2 min on 4 cores |

| By the layers the batch touches (`node tools/work/layers.mjs <base>` names them) | Takes |
|---|---|
| far or sky: the horizon set and its rules (`views/views.mjs tools/views/far/horizon-views.txt`, `check/guards.mjs horizon-black horizon-flat horizon-haze horizon-near horizon-block`), and one round of the sea views' frame rate | about 8 min |
| middle: the golden views (`check/golden.mjs take`, `compare`) | about 2 min |
| near: the `body` and `hands` guards | about 4 min |
| the network, saves, startup, the scene's builder, a new MonoBehaviour or asset: build and two players | 5 to 10 min |
| any change the core compiles: the long tests that read it (`node tools/check/picked.mjs <base> --long --run`, T122: a long class runs when it reads a changed file; the whole long set only after the merge) | minutes |

Frame rate is one round against the kept lines; three rounds (`measure/bench.mjs --rounds 3`) only for a view that lands
within 7% under its line. A check that fails at random is not run again and again: say so in the log, name its
task, go on.

**3. All pass: push.** A regression: **bisect** over the stacked tasks with the check that failed (`node
tools/work/stack.mjs bisect <base> [--unity] -- <the check>`), push the tasks before the one at fault, fix that one if it
is a line or two, else push its branch and mark it blocked.

**4. After the merge, off the builder's clock: the slow set.** The core's whole plain set and long set (T105), every guard, the full
scripted run, two and three players, the playthrough's films, three rounds of frame rate and every picture run in
the nightly's own clone (`node tools/make/nightly.mjs`, T42; after each batch as well as at 03:00 once T64 is in). It
names the range of commits since its last pass. A failure there is a regression in a merged batch: the curator
starts a bisect over that range the same hour, and the task at fault is fixed or backed out before new work is
stacked on it.

**5. A release** runs the slow set on the release build before the tag (rule 9 of the audit's rules).

**Batches may be large.** A big change goes in as several tasks in one batch; the regression test is run on the
batch, never once a task.

**An independent review** (a reader that did not build it) follows a batch that changes the structure of the sea
or the sky, and the first task of a new kind of thing; it reads beside the next batch and blocks nothing.

## A change to the city's look (T111, the user, 2026-11-27: "build and test independently")

A change only to the city's look or its scene (`unity/Assets/Boat/Scripts/City/`, the kit's recipes in
`Scripts/IslandMaker/City/`, the workbench scene, `core/Tests.Islandmaker/KitMeshTests.cs`, `CityBuildingsTests.cs`, `KindPictureTests.cs`,
the core's kind picture, `tools/measure/city/`, `docs/design/cities/`, the `city-kind` skill) runs the island maker's test project (`node tools/check/picked.mjs` picks it
alone: `dotnet test core/Tests.Islandmaker/Tests.Islandmaker.csproj`), the lint and the kind's pictures
(`tools/measure/city/kit.mjs` on the city's workbench), and not the scripted runs, the two-player runs, the guards or the
golden views. The look is an assembly of its own (`Boat.CityLook`) that only `Scripts/City/` may name (the lint's
`assembly` rule, `tools/work/rules/assemblies.mjs`). A builder who must touch a file outside it for a look says so first.
The way it is done, kind by kind: the `city-kind` skill.

## A round of the code split (R07, T118's map; R17 the first)

A round cuts one or two layers of the game into assemblies of their own, bottom up, by `docs/design/studies/T118/README.md`
("The rounds, in order"). It is a Unity task with the round's base proof: compile, build, the Editor's tests, the quick
scripted run's hash the same, `node tools/check/test-projects.mjs --write` then `--check` and `dotnet build core -c Release`
when files moved, the lint, and the compile time (the Editor's `Tundra build success` line) for a one-line change in the
round's assembly and in the player, before and after. A file moves with its `.meta` by `git mv`, its paths in
`core/World/World.csproj`, `tools/work/layers.txt` and the docs in the same commit. The assembly's row is in
`tools/work/modules.txt` (the `assembly` rows); once its folder holds the `.asmdef` the lint holds it to the row
(`tools/work/rules/assemblies.mjs`: its references, `Boat.Analyzers`, its files in its folder; an upward crossing the compiler refuses), and the
game's analyzers check it (`tools/CLAUDE.md`, "The analyzers").

## The checks, in layers (the user, 2026-11-17)

No single check catches everything, and running every check on every task
cost half of each task's time. The checks are layers, like slices of Swiss
cheese: each has holes, and a fault has to get through every layer the
change passes to reach the user. Run the layers that cover what your
change touches; the table says which. Say in the log which layers you ran
("Layers:"), and why any you skipped did not apply.

| Layer | Takes | Catches | Run it when |
|---|---|---|---|
| Lint (`node tools/work/lint.mjs`) | seconds | comments in code, reads of Unity's time, `TestContext.WriteLine` in a test, Unity touched in a component's field initializer; a module made worse (#1789, `node tools/work/health.mjs`) | always (the commit hook runs its fast mode, `--staged`, under ten seconds; `merge.mjs` all of it) |
| Compile and EditMode tests (`make/compile.mjs`, `check/tests.mjs --quiet`) | compile 1 to 2 min; the tests under a minute on the PC (`--all` about 13) | broken code, broken rules of the world | any C# or shader change: while working `check/tests.mjs --only` the classes touched; before a merge (or once for a batch) `check/tests.mjs`, the classes only Unity can run (T21) |
| The core tests (`dotnet test core`; a task's own: `check/picked.mjs --run`) | 2.5 min on 4 cores, a test project a module side by side (T104; 6.9 as one project); the long ones (`--settings core/Tests/long.runsettings`) about 28 min on the Mac | the weather's and the sea's numbers, and the game's plain code without Unity | any change to code the core compiles: while working the picked projects (`picked.mjs --run`: a change in the ring of seven modules runs 14 of 18, about 2.5 min; one in goals, ship, sound, net or world's own tests seconds); before a merge, or once for a batch, the whole set; the long ones when the change touches what they test (storms, fog, calms, the weather's kinds, the path), and always in a batch merge and after it is pushed |
| Tool tests (`node --test "tools/**/*.test.mjs"`) | seconds | the tools | any change under `tools/` |
| Sailing's quick run without Unity (`node tools/check/sailing.mjs`, T16) | about 1.5 min on 4 cores, no Unity | sailing that got worse before an Editor is opened: the first crossing's time, speed and gust, a calm's coasting, the swell's roll and pitch by heading and the raft's way in it, each beside the Unity run's | any change to the boats, the hulls, the sea's waves or the starting wind; on a cloud builder it stands where the quick scripted run cannot; within 15% of the Unity run's times and speeds is the mark, but for two scenes named by T20 (measured again on 2026-11-21): the calm's coasting (Unity's is the glass skip point's own sea, a 1.56 m swell whose to and fro floors its tail, the core's the scripted run's 1.29 m swell: 10 to 40 s over by 29 to 55%, the first 10 s and the last 20 within 15%) and the way before the wind (B362 made every boat about twice as fast, the same code in both, and Unity's kept numbers were from before it, so the table read the core 102 to 133% over until B376 measured Unity again on the PC on 2026-12-03: Unity's raft makes 1.65 to 1.82 m/s down the wind and ends 1 to 13 degrees off it, the core's 1.92 to 2.07 and 2 to 19 degrees: over by 5 to 22%, the cause in Unity not found; T20's 0.89 to 0.97 against 1.05 to 1.13 were over by 15 to 27%). The table marks those lines "named (T20)". Not a stand-in for the Unity run: no land, dock or players' feet |
| The quick scripted run (`check/tour.mjs quick`) | under 2 min | play that got worse | any change to play: boats, the player, the sea, the weather, the land, startup. Judge it line by line, not by the hash (T04). The nightly runs it twice on one build and fails if the two differ in any line but the slowest frame (`tour.mjs quick repeat 2`, B400) |
| The full scripted run (`check/tour.mjs`) | about 3 min | the scenes the quick run leaves out (storms, swimming, washed up, the woven sail) | the change touches one of those scenes, or the quick run moved; and as every task's starting baseline, which catches what the task before it let through |
| Build and two players (`make/build.mjs`, `make/net.mjs <folder> 60`) | 5 to 10 min | a build that will not start, two machines that disagree, saves | the change touches playing together, saves, settings, startup, the scene's builder, or adds a MonoBehaviour or an asset; and when no merge on your machine has run it in the last three merged tasks (the log's "Layers:" lines say) |
| The guards (`check/guards.mjs`, T44) | about 25 min | a playtest problem come back; a proof a task once made that no longer holds | once a batch, and every night (T42); while working, the guards of what the task touches (`check/guards.mjs walk jump`) |
| The golden views (`check/golden.mjs take`, then `compare`, T43) | about 5 min | a look that changed: the horizon, the fog, the light, a palm | once a batch, and every night; a view that moved goes in the log with its compare picture, a note; only one off the rails (black, blank, far past its limits, or most of the take moved at once) fails (T159) |
| Frame rate (`measure/bench.mjs`) | 1 to 2 min a view | a slower frame | the change touches drawing or work done every frame: the views it touches, once; three times only if the first is within 7% of the line (the median of three may not be more than 7% below the tip's, nor any view more than 7% under its kept line, `tools/measure/bench-lines.txt`, T55) |
| The spec's own "Done when" | varies | whether the task does what was asked | always |
| Eyes and ears (pictures, recordings) | the user | how it looks and sounds | when the spec asks; never a reason to skip the numbers |

**A playtest problem is done only with its guard (the user, 2026-11-22, T44).** Each problem the user finds in a
playtest becomes a guard in `tools/check/guards/` (`tools/CLAUDE.md`, "Guards"): a number with a limit that fails while the
problem is there. The guard is written first (it may come in its own commit, failing), and the task that fixes the
problem is `done` only when its guard passes and is in the set. The nightly run (T42) runs every guard against the
tip; a guard that breaks becomes a task the next morning.

**What runs where (T21):** `check/tests.mjs` runs by default only the Editor's test classes the core does not build
(`core/Tests/Tests.csproj` names those, so a file moved into the core leaves the Editor's run by itself; `core/Tests.props` says which test project runs each), and no
`[Category("Long")]` test; `dotnet test core` runs the rest, and its long set (`--settings
core/Tests/long.runsettings`) runs the long ones, once before a merge (not again after a rebase that brought
nothing they cover). The city tests lay only the cities of the kinds in the game (the user, 2026-11-29: "Bone only, others off", T122): `CityPlanTests.ThemesInPlay` (`core/Tests.Islandmaker/CityPlanTests.cs`) is the one list, bone and chalk today (C107); a test of another kind's city is skipped and says so, and a kind goes back in by its id added to that list. `check/tests.mjs --all` runs every class and long test in the Editor, as before T21: for a change to
the Editor's own maths (`core/UnityMath/` against Unity's), or when in doubt. `check/tests.mjs --only A,B` runs the
classes named. A batch's regression is found with `node tools/work/stack.mjs bisect <base> [--unity] -- <the check>`.

After rebasing over another builder's merge: compile and the tests again,
and the quick scripted run if game code came in; of the core's tests only those `picked.mjs --again <the old tip>` names.

## The nightly run (T42, the user, 2026-11-22)

At 03:00 the PC builds the tip in its own clone (`C:\Users\Andrew\Nightly\boatgame`) and runs the guards, a filmed
playthrough of the problem areas, the golden views, the quick scripted run twice, every class of the Editor's tests, two
players, the frame rate, the core's plain and long sets, the planted faults and the logs' errors, when the tip
has changed outside `docs/` since the last night (`tools/CLAUDE.md`, "The nightly run"). It never touches a builder's
clone; it waits up to an hour for the graphics lock and for the PC to be given back (`desktop-lock.txt` empty or gone) and otherwise skips the night, saying so in
`C:\Users\Andrew\Nightly\summary.md`. It lets the lock go once its frame rate step has ended, before its hours of core tests (#1669), so pictures
can be taken from then. Builders: leave nothing holding the lock overnight.

**Where it looks (T178):** the work line, `develop`, named once in `tools/lib/branches.mjs`. The scheduler's
`C:\Users\Andrew\Nightly\nightly.cmd` (written by `node tools/make/nightly-install.mjs install`) moves the clone to
`origin/develop` before it starts the clone's own `tools/make/nightly.mjs`, so a clone left on an old line comes back to
it; a nightly on a retired line, or on a line that has not moved for three days, fails with a plain line in the summary
(`FAILED: ...`) instead of skipping quietly. From 12-06 to 12-17 it skipped every night on the retired line; after a change to the line or to `nightly.cmd`'s making, run `nightly-install.mjs install` again.

**Its answers (#1551):** each check passed, failed or did not run, with why; a red one runs once more, alone, at the end.
Passed then, it failed at random: a line in `C:\Users\Andrew\Nightly\flakes.txt`, and three in 14 days open a dated issue in
the ideas inbox. Red twice, it is counted that night and listed as known after, until it passes. "Did not run" is no
verdict on the game: two nights running, it is a task for the nightly (`tools/CLAUDE.md`, "The nightly run").

**What to do with a failure (the curator, each morning):** read the summary's last line. For each failure in the
night's `index.html` (what failed is first): a guard that broke since last night names its task, so reopen that task
or make a new one with the guard's number and film; a check listed as known already needs nothing if it has its issue; a golden view that moved is the builder's to judge (the user, 2026-12-12): moved by what its task meant to change,
it re-takes it (`check/golden.mjs approve <view>`, the before and after named in the commit); gone off the rails or
moved by no change that explains it, it is a task; the user sees the views once a release (`tools/CLAUDE.md`, "The golden views"); two players not agreeing, a frame rate down over 7% (measured twice
that night) or an error of ours in a log is a task. Send the user the failing stops' films.

## The report (in place of the log, T72)

A comment on the task's issue, one a task (a batch's builder writes one on each task's issue, and may name the batch),
written to a file under `unity/Builds/docs/design/reports/` (ignored) and put there by `node tools/work/backlog.mjs report <id> <file>`:

```
## B07 The storm looks like a storm (2026-11-16, Done)
- Did: three sentences.
- Proved: each "Done when" line and the number or file that shows it.
- Layers: the check layers run, and why any skipped did not apply.
- Not proved: what only a person can judge, and where the pictures are.
- Found on the way: anything broken or surprising outside the task (do not fix
  it in this task unless it blocks; the curator makes the tasks).
- For the user: questions, in one line each.
```

"The log" elsewhere in this file means this report. Before T72 the reports were `docs/backlog/LOG.md`; each is now a
comment on its task's issue.

**Pictures for the user** are made under `unity/Builds/pictures/<task>/` (ignored: never committed), small jpgs or one
contact sheet from `tools/views/sheet.py`, and sent to the user; the report names them. A picture a later task must
compare against is put on the issue (dragged into a comment) or, if it is a kept reference, in `docs/golden/` by the
curator.

## What you may not do

- **Publish a release** (`tools/make/release.sh`), or push to `main`.
- **Decide a question that is the user's** (the roadmap's Q1 to Q8, or
  anything a spec marks "the user's"). Build the recommended answer only
  where the spec says to, behind one number or flag, and say so in the log.
- **Break the project's rules** (`CLAUDE.md`): no chance (D2: nothing random
  in play; particles and such take a fixed seed), no combat (D5), no new
  button for a new job (D7: move, look, jump and two hands), no words on the
  screen outside the menu and the debug panel, the glossary's words, LF line
  endings, scenes built by the builder and never by hand.
- **Add a package, an asset pack or a dependency** without the spec saying so.
- **Delete or rewrite what you did not need to.** Other tasks build on it.
- **Claim what was not checked.** "Not proved" is an honest section; use it.

## Things that cost time before (do this instead)

- **Shell heredocs mangle C#** (`\n` in strings, apostrophes): write an edit
  script or a file with the Write tool, then run it.
- **One MonoBehaviour a file, named as the file.** A second one works in the
  Editor and is lost from a build, and then the build's scene will not load
  ("level0 is corrupted").
- **A serialized field's new default** does nothing until the scene is
  rebuilt (`Boat > Build Sailing Test`; `make/compile.mjs build` in the handoff).
- **`unity command eval`**: decimals need an `f` (`1.5f`); read answers with
  `--result-only`; a failed eval prints `}`. Check it before trusting a
  silent `>/dev/null`.
- **A shader that will not compile draws magenta** and says nothing in the
  console: ask `ShaderUtil.GetShaderMessages` (the handoff has the line).
- **A build starts wrecked on the starting island; the Editor and the tools start
  aboard off the village.** `-aboard` makes a build do the same;
  `Castaway.Instance.Begin()` makes the Editor begin wrecked.
- **Netcode's rigidbody holds a body kinematic until spawned.** Anything
  measured from a boat's body at startup must allow for it (`Boat.SetUpBody`).
- **A gamepad left plugged in drifts** and moves the player in the Editor.
  Tests that need stillness use `Sailor.TestLook` (it zeroes other input).
- **Stills can't show a flicker or a hitch**: `tools/views/film.mjs`.
- **The scripted run is the cheap check.** About three minutes (`quick`: under two), numbers only, run by a build. Run it before
  looking at any picture.
