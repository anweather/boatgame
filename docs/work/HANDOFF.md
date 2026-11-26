# Handoff

Where the work stands, 2026-11-24 (cut to today by T77; what it held before is in git's history, in the tasks' issues
and in the ADRs). The work branch is `u1-sailing-test`, pushed. **Alpha 0.0.11 is released** (2026-11-24,
`v0.0.11-alpha` on 9c67f93a; `main` is there too). A release is the curator's with the user: set the version in
`WindowsBuild.cs` and the notes in `tools/make/release.mjs`, build, run the slow set on that build, then
`node tools/make/release.mjs alpha` from a clean, pushed tree.

**Alpha 0.0.12 is prepared, not published** (2026-11-24, the PC's first clone, on f976967b): the version and the notes in
`tools/make/release.mjs` (the ship's pier and gangway, the ladders to the crow's nest, her lower deck's water, boats in the
sea by the new physics, smoother arrivals, Unity's analytics off; the known faults). Built (`unity/Builds/Windows`, left as
built); the slow set on that build (`unity/Builds/release-0.0.12`): the guards 15 passed, 6 failed: the horizon's black 2,
flat 22, haze 8 and block 2 (`nest-sunset` known; block's `hz-0000-storm` and `hz-2000-storm` pass now), `dry` 0.007 of a
view (the cabin's views, 422 to 740 pixels), `arrive` 53.8 ms against 16.6 (one frame each at the wreck, the forest and
the city, `Hull.FixedUpdate` the dearest part, the Editor's import workers running beside it; run again with the Editor
shut 28.8 ms, the wreck island, the city 22.6, the gorge 17.2); passed: body 0 m, walk 0.950, jump 3.51 m, far 1.999
times, near 0, hands 0.055 m, tied 0.17 m, berth 3.54 m, hut, gust, castle, bell, dock, switches, errors 0. The full
scripted run 4440a6f458a8 (0 errors; the kept `tools/check/tour.txt` still holds b5a26893676d from before B309, the
curator's to move). The golden views 24 of 24 within their limits against 0.0.11's take and B309's (none approved by the
user). Two players agree (plain 0.53 m, with hands 0.47 m), three players agree (0.55 m). Not run: the release, a tag, a
push to `main`: the curator's with the user.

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
- **In hand** (`backlog.mjs next` lists them with who): chance and combat in the core (B289 to B296), each with its core
  half on a `task/...` branch and its Unity half waiting for a Unity builder.
- **The boat in water and weather is in play** (B309, 2026-11-24: B274, B284 to B288 and B307 merged): buoyancy at the
  centre of pressure, the roll damped by the water, the keel's lift, breaking crests coming aboard where the foam breaks
  (the game's sea answers them by Burst), the hull's windage, the sea anchor bent on by the hand that works the stone.
  Open from it (its report on issue 237): the ship capsizes when her sea anchor is streamed from beam-on in a great
  storm; the looking-down view 8.4% under its frame-rate line; the outrigger canoe goes over at wind 2.5 held at a
  heading. The ship's lower deck water is dark (B311); the generated city's ground is raised in one copy (T79).
- **The patches** (D38; X11 to X18, the effects engine on the boat): the rules in the core on `task/X11-patches-in-the-core`
  (wet, heat and fire with no rolls), boats and buildings cut into them on `task/X12-cut-into-patches`; nothing in play yet.
- **The closed economy is in the core** (K22, on `task/K22-the-closed-economy`): settlements with people by jobs,
  stocks and chests, prices by stock against a week's need, trade ships on the lanes, asks paid from the giver's chest,
  every coin counted (`Scripts/Goals/CLAUDE.md`). Not in the game yet; the old `Stall` and the plain `Journal.Claim`
  still make coins and are to be retired when the game uses it.
- **Things for the crew to spend on** (K27, on `task/K27-things-to-spend-on`, on K22): provisions eaten by the day,
  repairs at ports, hired hands' wages, a ladder of six village works at home and a second ship, each paid into a
  settlement's chest; timber used at a fifth of K22's rate and weavers keeping a week of flax. In a hundred days the
  crew holds 24% of the coins, not 51%, and asks paid short fall from 4,309 to 1,855 (K27 alone; merged with K17's pace and
  the one clock, 2026-11-26: 62% not 92%, and 14,819 short against 16,236 for the same world's crew that does not
  spend). Not in the game yet.
- **The economy holds steady** (K28, on `task/K28-the-economy-holds-steady`, on the integration branch): a chest keeps a
  reserve and buys only with what it can spare, and an ask is offered within its giver's means with the rest in goods;
  with upkeep of the works and the boats and a rich chest's orders (the owner's two open questions, built as
  recommended) and a ledger of who paid whom. The crew holds 18 to 19% of the coins at 100 and 300 days, not 62% and
  90%; no chest goes poor; asks paid short 0.4% of what was offered. Not in the game yet.
- **A crew played by the core** (K09, on `task/K09-a-crew-played-by-the-core`, from K28's branch): `PlayedCrew` sails,
  meets the weather's storms, lands, fishes and waits in real minutes (a passage hurried four times), takes and strings
  asks, carries cargo, pays its way and saves for the canoe, standing and the ship, then the works.
  `PlayedCrewTests.ThePacingTable` (long) prints 40 and 150 hours, seeds 1 to 3, beside a crew that only does asks and
  one that only trades; `WhatWouldBringThePaceToTheOwnersReference` (long) the levers. The canoe at 2.1 to 4.2 hours,
  the ship ordered at 6.6 and 21 hours on seeds 2 and 1 and never on seed 3 (its city 88 km of canoe legs away).
  A measuring tool; nothing in the game uses it.
- **The pace meets the reference** (K29, on `task/K29-the-pace-meets-the-reference`, from K09's branch): carries and
  ferries pay where they are delivered; each board offers three more asks within a raft's reach (a new kind, gather on
  its own shore); standing counts double in the canoe and a delivery to the city counts; the crew's day-by-day costs
  come at a quarter of the rate; the nearest great city lies within 24 km of home (seeds 3 to 8 and 10 of 1 to 10 move
  one city). On seeds 1 to 5 the canoe at 1.8 to 3.1 h, the ship ordered at 3.9 to 10.0 h, a paid job every 25 to 38
  minutes in the raft's and canoe's eras, the crew 21 to 22% of the coins at 150 h with every other economy target
  held (`PlayedCrewTests.ThePaceAgainstTheReference`).
- **The ship in a great storm over many starts, in the core** (B338 with B327, branch
  `task/B338-the-ship-in-a-great-storm`, its Unity half waiting): a storm's gusts top out at 1.4 times its wind; laid at 24
  places and moments, lying beam-on with nobody pumping she is lost in 21 of 24 (5.9 to 12 minutes, the middle start 9.4),
  and she lives all 24 pumped by two, held head to sea or on her sea anchor; tuned by a great storm's crests (reach,
  inflow, surge, how square they must meet her), her ballast, her water's free surface and a larger sea anchor. Three kept
  answers fail on the stiffer ship (one rower into the wind, her running speed, 100 m3 in still water): the owner's to rule.
- **The cities' streets join up** (C35, on `task/C35-the-cities-streets-join-up`, from the integration branch of
  2026-11-28): every studied city's streets are one network (`CityNetwork`), cross lanes cut through where the walk round
  was long (the middle walk between two doors 1.18 to 1.35 times the straight line, from 1.19 to 1.63), every street and
  lane named, the hulks' berths no longer called hammocks, the inn never taken from a poor house, and the `towns` tool
  says whose plan a town lays; `docs/design/studies/cities-C30/streets.md`.
- **The stiffer ship rows and runs, in the core** (B339, branch `task/B339-the-stiffer-ship-rows-and-runs`, on B338): her
  lower deck's water felt at 0.8 of its run (the flood test passes; left beam-on unpumped in a great storm she is lost in
  19 of 24, the middle start 10.1 minutes) and her sails cut to 0.96 of her yards (her three speeds within a twentieth);
  one player still cannot row her into a fresh wind (-0.3 knots): the sea turns her, not the oars; the owner's to rule.
- **The wheel steers the oars, in the core** (B343, branch `task/B343-the-wheel-steers-the-oars`, on the integration of
  2026-11-29): rowed under 1.56 knots, the wheel holds then backs the oars on the side the bow turns toward, fading as the
  rudder grips; a rower's strength goes into the oars he works. Two rowers make 1.9 knots straight into a fresh wind
  (-0.2 before), one rower turns her by the wheel within 38 m; one rower still falls off into the wind (-0.4 knots,
  `ShipOarsTests` fails as before): the owner's to rule.
- **The cities as the user answered** (C37, on `integrate/core-waiting-2026-11-29`, core only): name signs on main and
  side streets only (1,878 corner signs in the nine studied cities to 622, the lanes named in speech); a long quay of
  quay landings and workshop rows among the houses (at their own door 3% to 28% before, 0% to 5% after; workplaces 23 to
  45 a city before, 33 to 71 after); the cross lanes 35 m apart, so every middle walk falls (the bone city 1.404 to
  1.323); nobody walks over three game hours; the giant's floating pontoon its yard on its floating quay; and what each
  yard offers (`YardOffers`: order in the seven shipbuilding cities, the white grid mends and refits, the hulks mend, buy
  old boats and sell salvaged parts); `docs/design/studies/cities-C37/README.md`.
- **Waiting to merge, on branches:** `task/F11-the-sky-from-the-sky` (the night sea no brighter than its sky: night mended,
  three views fail that passed; the user's to judge on the pictures); the world-design session's
  `origin/claude/boat-game-gameplay-loop-kdgtlr` (the loop and navigation prototypes, the economy's tasks K22 to K26 and
  G06, whose issues are already in the backlog; its own backlog files and `issues.mjs` changes are dropped in its merge,
  since the backlog left the repository).
- **The next on the PC**, by the order of the issues: the weather read where it is needed (R04), the module scenes
  (R06), the slowest frame's bar at 16.6 ms (T75), a view taken alone the same as in the set (T65), the far haze
  and the sky as one sum (F25), the afternoon storm's haze (F30), one fog law for near things (F08), far whitecaps only
  where a wave is (F09), the far sea's waves from high up (F23), the ship's water seen in her lower deck (B305).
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
