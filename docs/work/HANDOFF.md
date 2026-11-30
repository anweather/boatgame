# Handoff

Where the work stands, 2026-11-24 (cut to today by T77; what it held before is in git's history, in the tasks' issues
and in the ADRs). The work branch is `u1-sailing-test`, pushed. A release is the curator's with the user: set the version in
`WindowsBuild.cs` and the notes in `tools/make/release.mjs`, build, run the slow set on that build, then
`node tools/make/release.mjs alpha` from a clean, pushed tree.

**Alpha 0.0.12 is released** (2026-11-25, `v0.0.12-alpha` on e5520d7d; `main` is there too).

**Alpha 0.0.13 is prepared, not published** (2026-11-26, the PC's first clone; fixes only, the user's word): the version
and the notes in `tools/make/release.mjs` (what the fixes since 0.0.12 change for a player, grouped, and what is known and
not fixed). Built (`unity/Builds/Windows`, left as built); the slow set on that build (`unity/Builds/release-0.0.13`):
the guards 20 passed, 6 failed: the horizon's black 2, flat 21 and haze 3 (the raised views at sunset and midnight and
the other worlds', not on the known list; block and near pass with the list exact), `anchor` (its own verdict FAIL with 0 kN
on a moved boat's line) and `sane` (10 boat frames: the ship at her pier going 158 to 284 m/s at clock 68 of the anchor
tool's run; both as in the nightly of 2026-11-26 at f52cad1, after B332's pass), `arrive` 64.3 ms against 16.6 with the
Editor open (the city 64.3 and the gorge 46.3, their own frames; home, wreck and forest 10.7 to 13.2); passed: body 0 m,
walk 0.950, jump 3.48 m, far 1.999 times, near 0, hands 0.039 m, arms, tied 0.16 m, berth 3.63 m, fly, hut, dry 0 (6
pixels at most), gust, ship, castle, bell, dock, switches, errors 0. The full scripted run 2ee2a23c8af0 (0 errors; the
kept `tools/check/tour.txt` still holds b5a26893676d, the curator's to move), the quick one 0fc74be42f3b as kept. The
frame rate, three rounds with the Editor shut: every view held to its line (looking-down 351 against 350, the nearest).
The golden views: none approved (`docs/golden/` holds none); against 0.0.12's take 17 held, 7 moved, each by a fix since
(the raft's mast, the islands' plants, the brighter horizon glow); a fresh sheet and a faults list for the user in
`unity/Builds/pictures/golden-0.0.13/`. Two players agree (plain 0.50 m, with hands 0.44 m), three agree (0.59 m). The
Editor's tests all passed, the tools' 220 of 220, lint no errors, `dotnet test core` 714 of 714; its long set did not
end in 135 minutes (stopped), with three failures by then: `MadeIslandsBackgroundTests.AnOutlineAtOnceThenTheMadeIsland`
(224.7 ms against 100, a timing), `QuickRunTests.BeforeTheWindInTheSwellTheRaftKeepsSwellMjssWay(3)` (1.21 against
1.01 within 0.15) and `QuickRunTests.InADeadCalmTheRaftCoastsToAStopWithinAboutAMinute` (0.315 against 0.306); all three fail the same alone on a quiet machine (220.4 ms, 1.21, 0.315).
Not run: the release, a tag, a push to `main`: the curator's with the user.

**Alpha 0.0.13 is published** (the user, `docs/work/RULINGS.md`). **The PC's batch 5 after it** (2026-11-26, fixes only):
the ship at her pier no longer thrown about by the Debug page's storm (B345: a resting boat is set where the sea puts her
when she is first laid, far from the view, or the sea under her jumped; the `anchor` and `sane` guards pass three rounds),
the core's long set finishes and passes (T101: 112 of 112 in 116 minutes on the PC, its two longest tests sailing their
runs side by side, three kept numbers set to what is true), and the plain core set takes 4 min 53 s (T100: six island
maker classes long; the tools' tests skip what needs a build on a machine with none). Its regression test passed (the
quick run 0fc74be42f3b as kept, two players, body and hands, the golden views against 0.0.13's take 0 of 24 moved). Not
reached: T99 (the first run's shader stall and the first quit's crash after an update), T94's leftovers, F30, B121. The
long set's 116 minutes is past the nightly's 60 minute deadline for its core step (`make/nightly.mjs`).

**The PC's batch 6** (2026-11-27, tools, tests and one fix): the core's tests are a project a module and a change runs
the projects it touches (T104, T105, merged from the cloud: the plain set 282 s to about 100 s on the PC, the same 680
tests by name; no stop set, the stops are the user's); the nightly's after-batch run can finish the core's long set (T107:
the boats' project four fixtures at a time, its long set 91 to 47.5 min, the whole set at most 55.6 min against a 90 minute
deadline), the PC's full scripted run kept again at 2ee2a23c8af0, the anchor guard naming what failed; the body guard
measured in the game's seconds and the two-player pennant check past the joiner's first second (T102 on the PC: the
Mac's ten runs and the oars eased in the ship run not done); a new build's first run sets a stale pipeline library aside
and starts itself again, so its first quit never saves the old one (T99's first half; its shaders warmed behind the
loading screen not done). Its regression test passed (lint, the Editor's tests, the tools' 256, the core's plain set
twice, the quick run 0fc74be42f3b as kept, two players, body and hands, the golden views against batch 5's take 0 of 24
moved). Not reached: F30, B121, T94's leftovers.

## Read first

1. `CLAUDE.md` (the rules) and `unity/CLAUDE.md` (the map of the Unity project; the detail in `unity/docs/`).
2. `docs/README.md`, the map of the docs.
3. `docs/work/how-we-work.md`: who does what, the machines, how a task is taken, built, proved and merged, the checks
   in layers, the backlog as GitHub's issues.
4. `node tools/work/backlog.mjs next` and `node tools/work/backlog.mjs tree` (the open tasks by theme, epic and feature).
5. `.claude/skills/next-task/SKILL.md` (the curator's loop) and `.claude/skills/batch-merge/SKILL.md` (a batch).
6. `docs/work/RULINGS.md`, then the last closed tasks' issues (their reports are their comments), and
   `docs/work/ROADMAP.md` for the milestones.

## The game today

A co-op game of boats, the sea and finding your way, in Unity 6 (URP). You begin shipwrecked on a small island, build a
raft by hand and sail about six minutes to a village's smoke; from there a canoe is built from the forest island's timber,
and a three-masted ship (D21) can be tried from the Debug page. The world comes from a seed and one game clock, so every
machine computes the same sea, weather and islands. Few actions (move, look, jump, two hands), no words on the screen
outside the menu and the debug page.

What a player has in 0.0.11, besides what came before: the ship as an early look (her planked wood, three levels, her
wheel; no sea inside her; no gangway yet, so one swims to her; her rope ladders do not reach her masts), cleaner nights,
and the island maker's generated islands behind the Debug page's switch, off by default (each wears its biome's colours,
far ones pale toward the sky, a cheap stand-in far off that gains detail as you come closer).

Since B349 (with B343's wheel on the oars), one player at the ship's rowing station rows her with all 24 oars, seen
moving together out of her ports (4.3 knots in a calm, 2.3 straight into a fresh wind); a second player there adds
nothing and is free for her other jobs.

Since T116 the Windows build starts under Direct3D 11, Direct3D 12 its fallback (the user, on T115's measure: about
6% more frames and steadier); the Editor runs under 11 too. Moored at her pier with nobody at her oars, the ship's oars
lie drawn in, in a rack along each side of her lower deck.

## Decisions that shape the work

All ADRs are in `docs/design/adr/` (index `docs/design/DECISIONS.md`). The ones a builder meets most:

- D2 and D23: nothing random in play but rare chance moments, seen while undecided.
- D7: move, look, jump and two hands; what a hand holds decides what it does.
- D20: the sea, the horizon and reflections are drawn from the world, on a globe (2,000 km for a new game), never from the
  screen; one writer for each shader global.
- D22: every system is a module that moves alone; `tools/work/modules-known.txt` holds the old reaches (128), and lint
  fails a new one.
- D24 and D27: combat is physical, by the hands and the hull; creatures and boats.
- D25 to D37 (from the world-design session): goals made of deeds, islands from recipes and biomes, seascapes,
  anchorages, trails to views, islands that are alive.

## Where the work stands

- **The backlog is GitHub's issues** since T72 (2026-11-24): 512 tasks, 356 done; every finished task's write-up, log and
  pictures' commit are on its closed issue. `docs/work/how-we-work.md` says how a task is taken and closed.
- **The docs are sorted** (T77): `docs/design/`, `docs/work/`, `docs/play/`, mapped by `docs/README.md`; a guard in the
  tools' tests fails a doc path or link that is not there (`tools/work/doc-paths.mjs`), as one does for the tools'
  paths (`tools/work/tool-paths.mjs`, T76).
- **The core's tests are picked by module** (T97, 2026-11-26): `node tools/check/picked.mjs --run` runs only the test
  classes a change can move (a task's own proof); the whole set stays the batch's, the nightly's and a release's. Docs
  and tools landings went from 13.5 minutes of core tests on a cloud machine to seconds, the island maker to 8 minutes;
  the sky, sea, land, boats and the islands' plan still pick nearly all, held together by old reaches
  (`docs/work/test-costs.md`).
- **Every commit carries its cost** (T103, 2026-11-27): `node tools/work/lint-install.mjs` puts the cost's hook beside the
  lint's (re-run it once in each clone: the PC's old hook still writes the trailers, without the checks' and merging's
  minutes); `tools/telemetry/task-costs.mjs` reads them per task and week, and `docs/work/dev-speed-baseline.md` is the
  "before" of how fast tasks land.
- **In hand** (`backlog.mjs next` lists them with who): chance and combat in the core (B289 to B296), each with its core
  half on a `task/...` branch and its Unity half waiting for a Unity builder.
- **The boat in water and weather is in play** (B309, 2026-11-24: B274, B284 to B288 and B307 merged): buoyancy at the
  centre of pressure, the roll damped by the water, the keel's lift, breaking crests coming aboard where the foam breaks
  (the game's sea answers them by Burst), the hull's windage, the sea anchor bent on by the hand that works the stone.
  Open from it (its report on issue 237): the ship capsizes when her sea anchor is streamed from beam-on in a great
  storm; the looking-down view 8.4% under its frame-rate line; the outrigger canoe goes over at wind 2.5 held at a
  heading. The ship's lower deck water is dark (B311); the generated city's ground is raised in one copy (T79).
- **Waiting to merge, on branches:** `task/F11-the-sky-from-the-sky` (the night sea no brighter than its sky: night mended,
  three views fail that passed; the user's to judge on the pictures); the world-design session's
  `origin/claude/boat-game-gameplay-loop-kdgtlr` (the loop and navigation prototypes, the economy's tasks K22 to K26 and
  G06, whose issues are already in the backlog; its own backlog files and `issues.mjs` changes are dropped in its merge,
  since the backlog left the repository).
- **The next on the PC**, by the order of the issues: the weather read where it is needed (R04), the module scenes
  (R06), the slowest frame's bar at 16.6 ms (T75), a view taken alone the same as in the set (T65), the far haze
  and the sky as one sum (F25), the afternoon storm's haze (F30), one fog law for near things (F08), far whitecaps only
  where a wave is (F09), the far sea's waves from high up (F23), the ship's water seen in her lower deck (B305).
- **The spell chemistry's rules, a piece** (D41, 2026-11-29, `task/X21-the-chemistry-rules-a-piece`, waiting for the
  city's merge): the 5e game's chemistry core read only in `packages/com.anweather.chemistry-core` (its README), its
  rules in `unity/Assets/StreamingAssets/Chemistry` with every chance counted and the patches' materials as kinds of
  their own (a fire crossing ground at the patches' metres a second), the meteor spell taken, tested in the core
  (`core/Tests.Chemistry`); a meteor's strike past the cells (into the sea, from a boat, onto a boat from the land or
  another boat) as plain data in the module `strike` (`Scripts/Strike/`: a splash, steam and a ring wave in the sea,
  heat, a blow and a smaller ring on a boat struck, the cells handed to the core's cast; a 120 m reach, the user's
  answers of 2026-11-29; the reach and the burst's heat to move onto the 5e meteor spell at a later tag). Not yet in Unity or in play; the valley
  island, how the rules meet the patches, and the strike's Unity side (the wave bank taking the ring, the patches the
  heat, a hand aiming it) come after.
- **The Mac is paused** by the user (moved to another project); no Mac batch until the user says.

## Baselines not yet set

- No golden picture is approved yet (T57, the user's): `check/golden.mjs compare` compares nothing.
- The PC's frame-rate lines want three quiet rounds; the Mac's sea views are about a tenth under theirs (F29).
- `tools/check/guards/horizon-known.txt` lists what is knowingly wrong at the horizon; the nightly and the 0.0.11 build
  fail the same six guards (four horizon rules, the sea seen down the ship's hatch, arriving 50.6 ms against 50).
- The slowest frame's limit is 16.6 ms (the user, T75): the `arrive` guard holds it and now also sails in to the generated city
  and gorge island; after T75 the city's hand-over is 28 to 33 ms (its near ground mesh in one frame) and the gorge's 18 to 19
  (the far view looking again), both over it, each named in T75's report.

## Machines

- **The PC**: `C:\Users\Andrew\Development\boatgame` (the builder in Unity), `boatgame-2` (a second clone, light work and
  core builds), the nightly's own clone `C:\Users\Andrew\Nightly\boatgame` (03:00, and after each batch).
- **The Mac**: its own clone and Editor; paused.
- **Cloud sessions**: build what the core covers without Unity, push `claude/...` branches, never merge; a Unity
  machine merges them in a batch. A session with no `gh` writes its report in its branch's last commit
  (`docs/work/how-we-work.md`, "The backlog is GitHub's issues").

## How to work here

- **The curator (Fable) does not build.** It keeps the issues, their order and write-ups, turns what builders find into
  tasks, checks each finished task against its write-up, and tells the user in plain words. One full brief to a builder,
  then nothing until the result; look at git and the issues instead of asking.
- **A builder (Opus)** takes a task (`node tools/work/backlog.mjs take pc`), builds it on its own branch, proves its
  "Done when", runs the check layers it touches, merges, sets it done and puts its report on the issue
  (`backlog.mjs report <id> <file>`).
- Everything in Unity goes through the `unity` command line against the open Editor: `node tools/make/compile.mjs`,
  `node tools/check/tests.mjs --quiet`, `node tools/check/tour.mjs quick` (its last line, the run's hash, is
  c42270d57a05 on the PC today), `node tools/make/build.mjs`, `node tools/make/net.mjs <folder> 30`,
  `node tools/work/lint.mjs`, `node --test "tools/**/*.test.mjs"`.
- One branch a task from `u1-sailing-test`, fast-forward merge, push. A builder using the project folder means the
  curator commits from a spare worktree (`git worktree add <folder> origin/u1-sailing-test --detach`).
- The player's own save folder is never read, listed, moved or deleted by a tool (T73); a proof that needs it is the
  user's to allow.

## Gotchas that cost time

- The Editor grows over a long day: restart it (`node tools/make/reopen.mjs restart`) when free memory is low; with two
  Editors on the PC restart only your own, by its pid.
- Changing branches or rebasing under an open Editor when files under `unity/` differ leaves it stuck on a dialog:
  close it first; a stale scene backup makes it hang on "Recovering Scene Backups" (`make/reopen.mjs` sets it aside).
- In PowerShell an empty `""` argument is dropped: run such commands from Bash.
- Shell heredocs mangle C# and backslashes: write files with the Write tool or a script file.
- A serialized field's new default does nothing until the scene is rebuilt (`node tools/make/compile.mjs build`).
- The PC and the Mac each repeat the scripted run exactly, but not each other's; its storm scenes prove less than the
  calm ones.
- The build-stamp test in `tools/lib/tour.test.mjs` fails about two runs in five on Windows (T70): run it again before
  believing it.
- A stopped builder cannot be continued by message: start a fresh one with what the last one found.
- `Sky.mat` and `ProjectSettings.asset` show Editor drift: never commit it.
