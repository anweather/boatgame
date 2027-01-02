# Handoff

**No release from develop before #1830 and #1838 are closed** (2 January 2027): the pits that held a player in six great cities are gone with round 38, but 21 m of shore in world 1's cliff city (594.6, 150.3) has no way out of the water that the check can find. On a volcano island in world 3 (536150048) a shaft 28 m deep holds a player (#1838).

The Mac's lane, where it stands and what waits (24 December 2026): [HANDOFF-mac.md](HANDOFF-mac.md).

## Now (2026-12-16)

- **Who builds:** the PC and the Mac each run an Opus builder in Unity (started by the curator); cloud builders do work
  that needs no Editor and never merge. GitHub Actions' checks are off since 2026-12-13 (the user): the local checks before each merge
  are the gate.
- **In the game since 2026-12-10:** the bigger grown home island is the island a new game starts on (C174; the only one
  since #1023) with the rebuilt starting village (C149), its hill path made by the path kit (C172) and the grass laid
  over a root mat (F63); the cool blue shade (C149); the beach grass (F65), cheaper grass at Detail low (F64), lichen on the
  rocks (F62); the forest island's cliffs and their waterfall (C184 to C187); whirlpools drawn and heard (B162), a storm's
  own light (B159), a great storm's rain curtains (B408); the boats rebuilt from kit parts, sails in panels, the ship's oak
  inside (C175 to C182) and a boat workbench for them (C179, **Boat > Boat Workbench**); the ship's hatch battened by hand
  and kept in the save (B415, B417), the moored ship no longer thrown over when she wakes (B416); a freak wave in a great
  storm as a chance moment (B292), a bite on a fishing line (B293), a boat hook and a spare oar (B294); fire that harms a
  boat (X16) and burns the village's huts, shared and saved (X18, X30); the ice wall in the north, drifting ice, its
  calving and a meteor's bite (W03, W05 to W07, W27); the world's warmth and the sun by place, night sweeping round the
  world (W09, W21, D57), breezes, fog, afternoon storms and the great winds by heat away from home (W23, W25, W26).
- **Everything new is the game (D66, the user, 2026-12-23):** a player's build has every new part with nothing typed. `-not <part>` leaves one out,
  `-nothing-new` gives the game of before. The Editor, the tests and the benches still have the game of before unless `-all-new` is typed, and a tool
  that starts the build says which game it wants (`playing`, `tools/lib/machine.mjs`).
- **The new sky and sea, since 2026-12-23 (D65):** taller, softer clouds, gold and rimmed in a low sun and a sea of them from
  above, an afterglow, a silver moonlit night, fog with light in it, deeper shade and evening light on the land, light through
  leaves, a bluer sea with torn foam and a light of its own at night are on for everybody; `-not all-looks` gives the old ones.
  A weak graphics card draws the clouds light by itself (`CloudsChoice`, `CloudsWatched`). The combed high clouds were drawn
  anew and are on with the rest (#1491, #1518).
- **The look, since 2026-12-15:** our own hue-keeping tone curve the only one (R39 took out `-tonemap`'s others), the
  glow the only post-processing (B420); the baked fire the game's fire in its cream, orange and red (X37, X38, X41), the
  night round a fire darker with shadow-casting fire lights (X42; `-no-fire-shadows`), the field fire as a front (X43,
  X44), the torch by day (X45); the ground and grass taking the screen's shade (X46; `-no-ground-shade`); the sky drawn
  from its small table (X47; the one way since R44); the far whitecaps only where crests are drawn, from a
  low eye (F09, B422); small clouds at dusk lit by the twilit sky (B428); a green flash at sunset
  (experiment #1176), on since X48, its numbers fixed in R44 (`-no-green-flash` turns it off).
- **The checks, since 2026-12-12:** the golden views are a rails check (T159): a view past its limits is MOVED, a note;
  only one OFF THE RAILS fails; a builder re-takes a view its own change moved as its task meant, and the user sees one
  sheet a release. A view is the same taken alone or in its set, its foam, rain and sea too (B407, B410 to B412; the
  `foam`, `rain`, `viewsea` and `alone` guards). The nightly runs the quick scripted run twice and fails if they differ
  (B400); a run the game did not finish ends "cut short" and fails. The two-player check judges a jump once both copies
  have landed and waits out the joiner's held shared clock (T161, B423). The horizon guard reads only sea and sky (T158),
  and the block rule judges only the sky a looking-down picture holds (B427).
- **The research:** T162's video research and its experiments, each answered outside Unity first, on the board
  (`tools/work/experiments-board.mjs`); a "take it" becomes a task (X46, X47, X48 so far).
- **In hand** (`backlog.mjs list doing`): the green flash on by default (X48, the PC), the picture's flicker in motion
  (B405, the PC), the ship's bow harpoon gun (B297, the Mac), IL2CPP on a test build (T157, the Mac), a view taken alone
  as in its set (T65, the Mac), the guides checked against the code (T164), paper kits for the experiments only players
  can answer (P40), the curator's routines as tested commands (T163). Next in order: `backlog.mjs next`.

## Now (2026-12-10)

- **Who builds:** the PC is building again (one Opus builder at a time, started by the curator), the Mac holds its own
  lane, and cloud builders do work that needs no Editor and never merge. The curator's session keeps the backlog and
  builds nothing.
- **What the user is steering** (rulings of 2026-12-08 to 2026-12-10): the great cities are paused; settlements are
  made from the ground up on hand-shaped **test grounds**, built into their ground (earthwork, cleared ground,
  households' things, gates where a path meets a wall), look and feel first; the starting village is rebuilt that
  way; the island's plants have their own colours and kinds; the home island grows; a fjord town.
- **In the game since 2026-12-09:** the test grounds' villages and the fishing quarter (an Editor scene only), the
  furniture kit and lived-in cottages, gateways and steps where a path meets a wall, the near shadows (the sun's
  shadow map at 4096, four cascades inside 50 m, game-wide), the island's plants (F60: a hue a plant, shore and
  garden kinds), the old shrine (B154), knocked down and helped up (B296), the waterfall (B151), great storms and
  rogue waves (B135, B163).
- **Merged on 2026-12-10, none of it changing what a player sees yet:** the grown home island in the core behind a
  switch that is off (its shape, C151; home's place named apart from the island's middle, C153; its true size told to
  everything that asks, C154; what stands on the kept ground anchored, C155; the village's hill path and shrine
  found again on it, the shrine where it stands today, and the ridge's second top a summit of its own, C170); a
  fjord island with the fjord test ground kept exact inside it, 50 km north of home, shaped over three rounds (C168,
  `FjordIsland`, `SiteGround`; raised by nothing yet); the
  test-ground villages' distance levels (the kit in 40 m cells, furniture only within 22 m); home's market run and
  the far villages' barter in the core (K23, K24; in play they are K41 and K42); the islands' fingerprints for seeds
  2 to 20 retaken and their long test in every batch's regression (T155).
- **In the core, not drawn yet:** the starting village's 24 people, their day and their own voice (#1556,
  `TalkTowns.Home`; the day's sheet: `docs/design/studies/home-people/`); #1566 draws them, #1567 lets them talk.
- **Built in the core, raised by nothing yet:** a second village on a small palm isle 7.4 km from home, the first other
  village a crew will reach (#1571, D61, `NearIsle`, `NearVillage`); it comes before the fjord village.
- **Also in the core and drawn by nothing yet** (`stack/1222-play-b`, 2026-12-23): home's asks as wooden tokens (#1554,
  `Scripts/Asks/`), with the crew's coins in purses, chest and strongbox, home's stall and what the chart newly shows told as
  deeds (#1561, #1562, #228, `CrewHoards`, `HomeStall`, `ChartDeeds`); five places to find on the home island, their switch off (#1555, `HomePlaces`); a cave by the falls (#211,
  `HomeCave`); the valley isle's five places (#1557, `ValleyIslePlaces`); the trade ships' ways and timetable (#1558,
  `SeaWays`); sixteen star groups (#1598, `StarCompass`); fish that school as one body (#1603, `Schooling`); a boat's real
  wake (#1605, `WakeWaves`); a fjord village laid by rules (#1595, `VillageMaker`). Hill lakes on the made islands (#1593) wait
  for those islands to be turned on. **At work in play as soon as it is merged:** firewood in the steady wind's lee (#1607), sharks that hunt
  (#1617), fish gathered on the foam line (#1619), the valley's fire by the slope and the hour (#1621).
  No Unity has compiled any of it: what the builder with Unity does is one list, in the last commit's message of
  `stack/1222-play`.
- **Built and waiting:** the starting village rebuilt (`feature/C149-home-village`; the user judges it once, on the
  grown island; an independent review on its task's issue found doorways a walker cannot pass and eleven more: all
  nine homes are now walked into and out of by a measure, thatch is in stepped courses, and findings 6 and 9 to 12
  are open; the user's word of 2026-12-10 puts the grass first (F63: thatch under the blades, not pale ground between
  them) and then the light inside a home seen from outside, ahead of more roofs); the fjord town's plan (`feature/C152-cloud-fjord-city`); the plants' second round
  (`feature/F60-flora-round2`, waiting on the user's word on its pairs); the weather side of a tall island (F61, the
  Mac's, shown first on the grown home island); the hands guard measured every frame (B397, the Mac's: the hand
  leaves the sheet for a fifth of a second as the sail swings across, and the paddle at a stroke's end; being mended
  in the body's motion).
- **Next on the grown home island:** raised in the game behind a flag (C156, the Mac's: first compile `develop`, as
  the cloud's changes to files only Unity compiles have been read but not compiled; C170 changed one such line, the
  shrine's offset in the village's script, now read from the hill path).
- **Two plans the work now follows:** the grown home island goes into the game in ten steps
  (`docs/design/studies/home-island-grown/README.md`, the feature "The home island grown", C151, C153 to C161 and C170);
  the three ways of making a village become one (`docs/design/studies/settlements-in-the-world/README.md`, D56
  **accepted** by the user on 2026-12-10, the feature "Settlements in the world, made one way", C152 and C162 to
  C169, now ready in their order): one hand-made village on several islands at first; made islands turned on with
  the first village in the world, not before; the first village in the world is the fjord village.
- **Found by a review of 2026-12-08 to 2026-12-10's merges, each a task:** the first trip's gust was raised to a
  hurricane to make the mast break, when the cause is the mast's load counting a quarter of the sail's drive since
  boats were made twice as fast (B398; the user shelved the gust on 2026-12-10, so it waits for their word); the
  islands' kept fingerprints for seeds 2 to 20 were stale (T155, done); the PC's golden set holds pictures taken on the Mac
  and predates the plants and the shadows (T156); the ship's dry guard cannot see moving sea (B399); the Mac's quick
  run flipped with no rule changed (B400: it repeats today, the flip was the gust's change written up as none); the hands guard varies between runs (B397).
- **Found on 2026-12-10, each a task:** on the PC the village views drew 7 to 8 million triangles since the near
  shadows (B401, merged: measured one switch at a time, it was the palms, every one within 280 m drawn into all four
  near shadow cascades, not the new plants; now only palms within 80 m of the eye cast a shadow, 5.5 to 5.9 million,
  every bench view within its line on the PC; the Mac's row of the table is left); the island maker's long set
  fails one case on `develop`, two streets of seed 6's chalk city no longer level (B402; the long sets are in no
  builder's quick checks); the PC's golden set had five views moved by the plants and the foam, which the user
  approved on 2026-12-10 (T156: `dawn` is still the Mac's picture, and the Mac's hut-inside pair is not yet shown).
- **The user's answers of 2026-12-10** (in the rulings): D56 accepted, the fjord village first, made islands on with
  it (C162 in the cloud, C163 to C167 and C169 ready in their order); the mast's load mended and the gust back to its
  old strength (B398, ready, the Mac's after B397); the test grounds' tasks closed (C144 to C148, C150); the grass
  wants what is under it (F63, the PC's next look round), then the light inside a home seen from outside.
- **Rules restated after that review:** a merge into `develop` is `git merge --no-ff` from `develop`, never a feature
  branch pushed as `develop`, and never a commit made past the hooks; a kept number is re-recorded in a commit of its
  own that says what moved and why, never inside a task's commit; a rule of play (a wind's strength, a mast's) is
  not changed to make a check pass.
- **The PC runs short of memory** when its Editor has grown (about 10 GB after several picture runs): restart the
  Editor before a long run and run the slow checks one at a time.

## Now (2026-12-03)

- **Git flow** (D54, the user's ruling of 2026-12-03, T137): `develop` is the one development line; `main` holds releases
  only, each a merge from `develop` (or a hotfix) tagged `vX.Y.Z-alpha`. A task is built on `feature/<id>-<name>`, for
  a fault someone found `bugfix/<id>-<name>`, or for a chore (issue labelled `kind:chore`, T142) `chore/<id>-<name>`, cut from `develop` and merged back after its checks; `hotfix/<name>` is cut
  from `main`, merged to `main` (tagged, a patch bump) and back to `develop`; `release/<version>` is optional. The tools
  read the base from one place, `tools/lib/branches.mjs`; the lint fails a retired line named outside the history
  (`docs/work/RULINGS.md` and the studies). The curator merges into `develop`; only the user releases to `main`.
- **`develop` began at a86ab0cc**: the integration line of 2026-11-29 to 2026-12-01 (the cities, the oars, the far field,
  the chemistry's strike; its batches are under "History" below) with the old U1 line's rulings and docs merged in.
- **Released:** alpha 0.0.13 (`v0.0.13-alpha`, 2026-11-27, on 18522808; `main` is there). The next is `v0.0.14-alpha`,
  from `develop`, when the user says. A release is the curator's with the user: set the version in `WindowsBuild.cs` and
  the notes in `tools/make/release.mjs`, build, run the slow set on that build, then `node tools/make/release.mjs alpha`
  from a clean, pushed tree, merge into `main` and tag it.
- **The old branches** (`task/*`, `claude/*`, `scratch/*`, `pictures/*` and the two retired development lines) stay until
  the user says; a task waiting on one is merged into `develop` in a batch.
- **Planted faults** (T139): `node tools/check/faults.mjs` plants the eight one-line faults of `tools/check/faults.txt`
  one at a time and names the core tests that catch each; it fails when one is caught by none (a ratchet), and the
  after-batch run's `core` step runs it. A new fault worth guarding is a line there, with the test that catches it.
- **The hull's water contract** (R29): `HullWater` asks only `IWaterSurface` and `IBreakingWater` (`Scripts/Faces/WaterFaces.cs`),
  which the sea answers; `Boat.BoatPlan` no longer references `Boat.Sea`. Its tuning is one validated `HullWaterParameters`,
  and `HullsAhead` owns the step's asking of every hull's sea (reset as each play session begins).
- **The islands' world** (R30): `IslandWorld` owns the islands' source, focus, counts, generation options (rocks and
  plants hidden), the inland plants' stands and the kept home, wreck and forest islands (at most 16 seeds, `Forget()`);
  `IslandPlan`'s statics read `IslandWorld.Current`, and a test may hold worlds side by side
  (`unity/Assets/Boat/Scripts/LandPlan/CLAUDE.md`).
- **The material library, plain half** (M01, round 1 of `docs/design/studies/materials/`; merged into develop):
  `Boat.Materials` (`Scripts/Materials/`) holds every kit look's numbers as swatches, wood, stone and cloth as families with
  kinds, wood's forms and variants as layers, `KitPalette` and `Paint`; the lint's `material` rule warns on a substance
  defined elsewhere, its known list `tools/work/materials-known.txt` only falling. A leaf: referenced only by the 8 assemblies
  that name a library type (of 24 at first), and the lint's `reference` rule fails any assembly reference nothing in its
  module uses (129 old ones listed in `tools/work/references-known.txt`, only shrinking).
- **The material library, Unity half** (M02, round 2): `MaterialLibrary` makes the kit's materials (its scene part
  `MaterialLibraryPart` lays them from each look's swatch, the themed and wet ones made once in play) and fills its face,
  `MaterialFaces` (`IMaterials`: `For(look, theme, wet)`, `Made`), which `BuildingKit.For` and `Of` ask; the scene parts take
  the looks from the library ("materials"). `Kit.shader` and `KitPatches.hlsl` moved into `Scripts/Materials/Shaders/`.
- **The material library, exact copies folded** (M03, round 3): the palm's leaf, the city's doors, the anchor's stone, the
  sail, people's skin and bone (`Substance.Skin`, `Bone`) and the stand-ins' means (`StandInLooks`) read the library; the
  city's look and scene reference it.
- **The material library, the cities on it** (M04, round 4): every city look is the library's kit look in its kind
  (chalk's flint, chalk, sarsen, oak, ash, wool; salt's date palm a palm) or under its city's own layer (a ratio landing
  exactly on its `Natures` entry), the shared ones under the cities' layer (`CityLooks`); the island maker references
  `Boat.Materials`. `KitDrawn` and `CityHouses` take the kit's paints and their materials from the face (`Averaging`,
  `Coloured`), so `KitPaints` is gone. People's dark is `Substance.Hair`, the city's darker skin `SubstanceKind.DarkSkin`.
  Round 5 (trees, thatch, ground, states, glows) is next.
- **What to take next:** `node tools/work/backlog.mjs next`; from 2026-12-03 the Mac holds the Unity lane alone (the PC is the user's); "pc" tasks are core work for the cloud, Unity checks and merges for the Mac.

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
- D22: every system is a module that moves alone; `tools/work/modules-known.txt` holds the old reaches (15, each a shader
  global), and lint fails a new one.
- D24 and D27: combat is physical, by the hands and the hull; creatures and boats.
- D25 to D37 (from the world-design session): goals made of deeds, islands from recipes and biomes, seascapes,
  anchorages, trails to views, islands that are alive.

## How to work here

- **The curator (Fable) does not build.** It keeps the issues, their order and write-ups, turns what builders find into
  tasks, checks each finished task against its write-up, and tells the user in plain words. One full brief to a builder,
  then nothing until the result; look at git and the issues instead of asking.
- **A builder (Opus)** takes a task (`node tools/work/backlog.mjs take pc`), builds it on its own branch, proves its
  "Done when", runs the check layers it touches, merges into `develop`, sets it done and puts its report on the issue
  (`backlog.mjs report <id> <file>`).
- Everything in Unity goes through the `unity` command line against the open Editor: `node tools/make/compile.mjs`,
  `node tools/check/tests.mjs --quiet`, `node tools/check/tour.mjs quick` (its last line, the run's hash, is
  9df7c0d47665 on the PC today), `node tools/make/build.mjs`, `node tools/make/net.mjs <folder> 60`,
  `node tools/work/lint.mjs`, `node --test "tools/**/*.test.mjs"`.
- One branch a task from `develop` (`feature/<id>-<name>`, `bugfix/<id>-<name>` for a fault someone found, or `chore/<id>-<name>` for a chore; `backlog.mjs
  take` prints it), merged back into `develop` after its checks, pushed. Nobody but the user's release touches `main`. A
  builder using the project folder means the curator commits from a spare worktree
  (`git worktree add <folder> origin/develop --detach`).
- The player's own save folder is never read, listed, moved or deleted by a tool (T73); a proof that needs it is the
  user's to allow.

## Machines

- **The PC**: `C:\Users\Andrew\Development\boatgame` (the builder in Unity), `boatgame-2` (a second clone, light work and
  core builds), the nightly's own clone `C:\Users\Andrew\Nightly\boatgame` (03:00, and after each batch).
- **The Mac**: its own clone and Editor, a Unity lane beside the PC's.
- **Cloud sessions**: build what the core covers without Unity, push `feature/...`, `bugfix/...` or `chore/...` branches, never merge; a Unity
  machine merges them in a batch. A session with no `gh` writes its report in its branch's last commit
  (`docs/work/how-we-work.md`, "The backlog is GitHub's issues").

## Baselines not yet set

- The golden views are approved on both machines (the PC's `docs/golden/`, the Mac's `docs/golden/mac/`, 24 each);
  `check/golden.mjs compare` fails only a view off the rails or not taken (T159).
- The PC's frame-rate lines want three quiet rounds; the Mac's sea views are about a tenth under theirs (F29).
- `tools/check/guards/horizon-known.txt` lists what is knowingly wrong at the horizon; the nightly and the 0.0.11 build
  fail the same six guards (four horizon rules, the sea seen down the ship's hatch, arriving 50.6 ms against 50).
- The slowest frame's limit is 16.6 ms (the user, T75): the `arrive` guard holds it and now also sails in to the generated city
  and gorge island; after T75 the city's hand-over is 28 to 33 ms (its near ground mesh in one frame) and the gorge's 18 to 19
  (the far view looking again), both over it, each named in T75's report.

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

## History

What the handoff said before the git flow, oldest state first; the batches name the integration line, which is
now `develop`.

### 2026-11-24 to 2026-11-27
Where the work stood, 2026-11-24 (cut by T77; what it held before is in git's history, in the tasks' issues and in the
ADRs).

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

### Where the work stood, 2026-11-24 to 2026-12-01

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
- **Island surveys** (T130, 2026-11-30): `node tools/measure/land/survey.mjs <folder>` films a 20 s drift at 45 degrees
  down over home, the forest island, the nearest city and the first ten crossings (on the island maker's islands), counts
  the pops and the frames an island is not drawn as itself, and lays out a contact sheet (`tools/CLAUDE.md`).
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
- **The cities as the user answered** (C37, on the integration line (now `develop`), core only): name signs on main and
  side streets only (1,878 corner signs in the nine studied cities to 622, the lanes named in speech); a long quay of
  quay landings and workshop rows among the houses (at their own door 3% to 28% before, 0% to 5% after; workplaces 23 to
  45 a city before, 33 to 71 after); the cross lanes 35 m apart, so every middle walk falls (the bone city 1.404 to
  1.323); nobody walks over three game hours; the giant's floating pontoon its yard on its floating quay; and what each
  yard offers (`YardOffers`: order in the seven shipbuilding cities, the white grid mends and refits, the hulks mend, buy
  old boats and sell salvaged parts); `docs/design/studies/cities-C37/README.md`.
- **A great city stands in the sailing world** (C68, on the integration line (now `develop`), the study C65's way A): with
  generated islands on, the city is laid when its island is raised and let go when it is dropped (`City/CLAUDE.md`, "In
  the sailing world"); off, nothing is laid and the scripted run is as kept. On seed 1 the nearest is Rik, a bone city
  since C67 (merged here), 21 km north-north-west; a hurried passage no longer stops at dawn and dusk. Since C72 a hurried passage stops only for a real danger (a storm's signs, land or a boat close, the boat touching, tipping, taking water or breaking) and runs eight times as fast on open sea, easing to four as land or a boat nears; an ordinary weather's signs, a change of wind and dawn and dusk are told by a log line and a sound and pass (`Play/CLAUDE.md`). Measured in a build with generated islands on, the raft reached Rik in 93 real minutes (C70's model 91) and the ship in 52 (41): her physics holds her hurry to 5 to 6 times on the PC; `measure/play/passage.mjs`. Not yet: mooring and saving at its quay (C65.4), the lay's long frames held (C65.6),
  two players there (C65.7).
- **The batch of 2026-11-29/30 on the integration line (now `develop`)** (K39, T118, C73, B350, B351): far walkers rise in
  time for work, the big works share their crews evenly, the yards have their shipwrights' homes and the inn's company
  stays to about 23:00 (K39; the inn's own people work only as late as leaves them five hours' sleep); the assembly map
  (T118, `docs/design/studies/T118/`); a deep bone house's back lit by its hearth's embers by day, the inn's fire banked
  and its lamp low with nobody in, red-brown the bone city's one dye in its guide (C73, `City/CLAUDE.md`); two players
  agree while hurried (B350: the reports at every half second of the shared clock while hurried); water aboard stops a
  hurry at a fiftieth of what the hull holds (B351: the ship 9.1 m3, the raft and canoe 0.02 m3). Build
  `unity/Builds/Boat-sail-to-city-2026-11-30.zip`.
- **The batch of 2026-11-30b on the integration line (now `develop`)** (C74, C75, C77, B352; C76 blocked): a street a
  cliff took a house from keeps no form over a third (C74, merged over K39 and C67: on the bone cities the last sweep
  takes no house, so nothing changes); a boat is made fast at a great city's quay (its bollards and kerb gaps are
  posts numbered from 10,000) and a save made there loads there (save version 24: the islands' seed and the city;
  `measure/city/stay.mjs`; C75); a joiner takes the host's generated islands and seed, and two players at Mawas see
  each other's door pushes (C77, `net.mjs citytwo`; the pennant check still fails while the city is laid, its cause
  the lay's long frames, C76); a fog bank's grey wall fades at its sides and top (B352). Not yet: the city's lay
  without long frames (C76, blocked with its costs measured). Build `unity/Builds/Boat-sail-to-city-2026-11-30b.zip`.
- **The batch of 2026-11-30c on the integration line (now `develop`)** (C78, C79, C81, T121; C76 done by them): a great
  city is laid with no long frame of its own: its sums on a worker once its island is made (C78), its meshes, colliders
  and objects made a few a frame within 4 ms, nearest the eye first, its far shape first (C79; Mawas's longest lay frame
  2.5 s to a 7.2 ms job, Rik's 2.4 s to 4.6 ms; the frames over 33 ms left while sailing in are the game's own at four
  times); a load at the city 30.4 s to 27.9 s, 22.4 of it the island made after the load puts the world on the city's
  seed (covering it is the user's question); the quay's bollards at both its edges where a painter reaches, and the
  stay's walk reaches the market (C81); no measurer's start option falls back to the player's folder and the `own-saves`
  guard holds every tool that starts a build to `startGame`/`runGame` (T121). Build
  `unity/Builds/Boat-sail-to-city-2026-11-30c.zip`.
- **The batch of 2026-11-30d on the integration line (now `develop`)** (the merge of the old U1 line, C82, C80; B353
  done by the merge): the playable branch merged in (B349's rowing station commanding all the ship's oars and T116's
  oars shipped at her pier; `ShipOarsTests` pass, the long ones too, so B353 is done); a save at a city loads behind a
  dark screen with the city's name and a quiet sea, lifted when the city stands, the saved city's island made ahead
  from the game's start (the wait 27.9 s to 7.8 s when loaded after it is made, 24.0 s loading 10 s after the start: its
  island's settling takes 18.4 to 18.9 s in the build), stepping ashore after the sail-in 10 of 10, and no landing
  bollard more than 2 m over the sea (C82); a joiner's door push reaches the host while the host is away, kept by the
  city and taken when its doors are made, and the two-player check no longer fails on the joiner's first report (C80,
  `net.mjs cityaway`). The full scripted run kept again (869d710e46a4: the playable branch's rowing out of the village).
  Build `unity/Builds/Boat-sail-to-city-2026-11-30d.zip`.
- **The batch of 2026-11-30e on the integration line (now `develop`)** (B354, T123, T124): oars always make way into any
  wind short of a gale (floors raft 1.5, canoe 2.5, ship 2 knots; the canoe's paddles crewed, nobody drawn at them yet;
  B354, the cloud's, merged and its scene built); the island maker reads only the way segments near a point (the city's
  island and plan made in 14.6 s in the build, 18.4 to 18.9 before; Mono is still about 5 times .NET's 2.8 s on plain float
  maths, and IL2CPP is not installed on the PC) and its worker makes only the islands of the seed in view (no seed 1 islands
  after a load at a city; T123); made islands and their cities kept on disk under the island maker's fingerprint and read
  back in 0.1 s (a load at Mawas 10 s after the start: the dark screen 20.1 s made, 8.2 s read from the island cache; T124).
  The full scripted run kept again (7161de9d401d: rowing out of the village 61 m, 55 before, the oars' floor).
  Build `unity/Builds/Boat-sail-to-city-2026-11-30e.zip`.
- **The batch of 2026-11-30g on the integration line (now `develop`)** (B359, F35, B360, B361, S03, C86, from the user's
  play of -30f): the ship is sailed from her wheel (A and D steer, W and S order furled, half or full sail; her crew set,
  trim and row her and hold her course when let go; D51; to sail out one thing is touched, eight before); aboard her the
  player stands (eyes 1.6 m, 1.0 before), so her rails are at the waist and her smaller wheel under the eye; her plain
  deck, masts and yards no longer come back over her kit (the deck over her hatch, a yard through her), her sheets run
  from her rail, a jump on her deck is a hop (3 of 10 dived through her before, 0 after); the near ground's speckle
  mended (the land's face normal lost its precision 100 km out: 1.59% of a lane's pixels to 0.01%; the hands' flicker
  likely the same precision, not mended: a floating origin is the user's question); the surf sheltered by a city's land
  (100 m in -64 dB, -25 before; the quay as a beach); a sign's letters 3 cm off its board. C83's raft stop at 20 degrees
  confirmed built (`Hurry.TipsAt`); its crew lines not begun. Build `unity/Builds/Boat-sail-to-city-2026-11-30g.zip`.
- **The batch of 2026-11-30h on the integration line (now `develop`)** (T128, T129, K40, C84, W16, W17's half, B362, B363,
  C83; C85 not pushed, skipped): long tests that passed on the same inputs are skipped (T128); the sea sampled at a hull's
  corners at about half the cost, the same bits (T129); the bone cities' inns have their regulars and lodgers (K40); the
  city's streets meet as one surface, pictured from 30 m up in a build (C84, `stand.mjs --above`); the wind belts in the
  weather (W16) and in play: the Editor's kept answers, the crossing measured again, the forest island moved to 160
  degrees from the dock, a reach both ways in the belts' wind (W17; its clouds, sea-breeze cloud and chart not begun);
  every boat about twice as fast, her hull in the water as before and only what drives her stronger (B362: the raft to
  Rik 34 hurried minutes, 58 before; the ship 21, 40); the ship's hands seen by her masts, walking to her halyards and
  sheets as her sails are worked (B363); a crew mate's short line on screen with each thing a hurry tells (C83). The
  quick and full scripted runs kept again (dcfba8136081, 2c220fae7d11), each move bisected between the belts and the speed.
  Left failing for the user: WhirlpoolTests (a raft twice as fast gets clear 43 m from a whirlpool's middle), WhichSeaTests'
  canoe on her sea anchor in a gale's sea, PlayedCrewTests' seed 3 economy after the forest island moved. Build
  `unity/Builds/Boat-sail-to-city-2026-11-30h.zip`.
- **The batch of 2026-11-30i on the integration line (now `develop`)** (P02, P03, F37, T130 from the Mac; C85 from the
  cloud, its first Unity build): a city house's walls stop the third-person view (P02); flying, one's own body never cut by
  the view (P03); the clouds keep their shape when flying (F37); island survey films (T130); the city's streets level
  across on the hills, the ground shaped to them (C85: Mawas from 30 m up before and after, `stand.mjs --above-at`, no
  hill through a street; grey street sides stand over slopes; Rik's oil seller on a cut face still fails its long test,
  for C89). B363's film of the ship's hands at her lines (`wheel-sail.mjs --hands-camera`); its 60 s legs run her onto an
  island at 15.7 knots. C83's crew lines heard alike by two players but for one (a sixth wind line on the joiner);
  the raft's hurried passage to Rik runs aground off home, the ship's arrives in 11.1 real minutes. The quick and full
  scripted runs held (dcfba8136081, 2c220fae7d11). The horizon set fails the same views at the base (black 2, flat 29,
  haze 5). Build `unity/Builds/Boat-sail-to-city-2026-11-30i.zip`.
- **The batch of 2026-11-30j on the integration line (now `develop`)** (C89 and C88 from the cloud, F39 from the Mac;
  B365, C83's leftover, B366, C92 on the PC; C90's measure only): plots set down on the street beds, no seller on a cut
  face (C89: the island maker's long set 138 passed, 0 failed, so C85, C88 and C89 done); Woval's ribs end at the
  terrace's edge (C88: pictured from 30 m up in a build, the ribs stop square over the drop, no stair drawn yet: C91);
  made rocks and banks take their look (F39); the hurried passage's helm keeps off the land (B365, `City/PassageHelm`:
  the raft reached Rik in 32.6 real minutes, 189 world minutes, 21 stops, where it lay aground off home before);
  `wheel-sail.mjs` lays the ship in open water for her legs (as meant at 16 knots); a hurried crew looks at the wind on
  the shared clock's whole minutes (C83: host and joiner told the same); the ship's oars shipped when nobody rows (B366);
  a level street counted under the sea by its own surface (C92: Mawas 0 m, 1,886 by the ground cut under it). The
  island tool's level line prints the terrace stairs' places, the streets under the sea's line both ways, and the gate
  hooks and doubled-back ends (C90: Mawas 1 hook; 47 ends over five bone cities). The quick and full scripted runs held
  (dcfba8136081, 2c220fae7d11; one full run read the washed-up sound's peak a decibel louder, a second held). Golden
  views against batch -30i's take: 24 held. Build `unity/Builds/Boat-sail-to-city-2026-11-30j.zip`.
- **The batch of 2026-11-30k on the integration line (now `develop`)** (B369, B367, C90, B368 on the PC; F40 and F41
  from the Mac): one place sails each boat, her helm (B369, D52): the ship's wheel and the canoe's and raft's tiller order
  furled, half or full sail with forward and back; the sheets, halyards and a crewed boat's oars are no player's place; the
  held mark at a helm shows four arrows (it showed two, the likeliest reason the user never got the sails up); the canoe's
  crew paddle and steer by her helm and bail; the navigator's place by the ship's chart table, the chart's track ending in
  an arrowhead. Films `unity/Builds/pictures/B369/` (ship and canoe as meant; the raft cannot come in upwind from her tiller
  alone: a question). Whirlpools pull to match the faster boats (B367: a raft escapes from 60 and 160 m, 70 and 180 before
  B362) and four long tests restated by the rulings. No street end doubles back by a gate (C90: 47 ends to 9, gate turns 1
  to 0; Mawas's major road still folds back outside its gate: open). The ship's hands drawn as the city's people (B368).
  C94 (8/6/3 m streets) tried and left out: Rik loses its spine slip (a question). Checks: the Editor's tests, the core's
  plain set and the Boats, Ship, Island maker, Sea and Landplan long sets passed; the scripted runs held (dcfba8136081,
  2c220fae7d11); body and hands guards passed, the horizon set as batch -30i's; golden views 24 held against -30j's take;
  two players agree with the guest at the wheel and the host at the navigator's place. Build
  `unity/Builds/Boat-sail-to-city-2026-11-30k.zip`.
- **The PC's batch of 2026-11-30l (on the integration line (now `develop`)):** C98: the V outside Mawas's gate was two
  streets (Nene and Rahok) meeting at a corner the wall's run to the shore cut across; the corner is now cut inside the
  wall and the gates laid again (corners left outside 1 to 0; the other four bone cities' plans unchanged). P04: at a
  helm in third person the camera stands 1.2 m over the eyes and 4.5 m back (3 m on the ship's deck) and starts where it
  belongs; the head and hat over a tenth of the view in 0 frames. B371 in progress: every boat driven from her sail
  place (analog sail, the helm no longer rows) and her oar place (the stroke; her crew row it on the ship and the canoe,
  the player on the raft); the ship passes every leg in play, the canoe rows in against the wind but her tack by the
  oar place stalls with her sails full, the raft rowed alone into a fresh wind does not get home. B370 closed, F38 left.
  Checks: the Editor's tests, the core's plain set and the long classes the batch reads passed (one island maker test
  failed on the corner's name signs and was mended in its own commit); the scripted runs held (dcfba8136081,
  2c220fae7d11); two players agree, the ship's test with the guest at her wheel and the host at her oar place agrees on
  her place, heading and oars but fails the general check at the moment she is laid. Build
  `unity/Builds/Boat-sail-to-city-2026-11-30l.zip`.
- **The PC's batch of 2026-12-01 (on the integration line (now `develop`)):** merged C95 (a city's island grown round the
  city), C97 (main roads meet at named places) and the Mac's spells X21 to X25 (meteor, charm board, rogue wave,
  lightning, iceberg); one conflict in the city's plan (C98's corner cut kept before C97's plots off the wall and gate
  yards) and one in `net.mjs`'s modes line. The X branches' two fixes were already in (Meteor/Charm in `ISharedWorld`,
  the Chemistry, Strike and Meteor rows). Checks on the batch: lint, the Editor's tests, the tools' 313, `dotnet test
  core` 22 projects, the whole long set (70 classes) passed; the quick run held (dcfba8136081); two players agree; body
  and hands passed; the horizon set as the base (black 2, flat 29, haze 5); golden views none approved; the sea views'
  frame rate, one round with the Editor shut, every view 18 to 67% over its line. Then B372: a ship that fills and
  sinks no longer blows up (the water's weight on her floor rises no higher than her gunwale), and a quarter of the sea
  over a decked boat's rail goes below (`Bilge.DeckedShare`): on X23's wall she heels to 89 degrees, takes 27 to 95 m3
  and stays afloat (4 of 4), still lost left beam-on in a great storm in 16 of 24. B373: the ship's broken hull patches
  leak by themselves in play (3.92 L/s a patch under the sea, none over it until heeled under), the berg's capped
  stand-in gone for her. C94 blocked on `task/C94-narrow-streets`: at 8/6/3 m Rik keeps its slip (served last) and
  Perinen lays 292 homes, but 11 of the island maker's long tests fail; the user's to choose. B371 blocked on one
  thing: the sail stays the helm's (the oar place's hint says when it is still set), the raft comes home rowed with the
  wind across her way (4 m off) and wears rather than tacks, the two-player checks leave out each boat's own leap (the
  ship laid at her pier at 13.7 s); the canoe still stalls 38 to 47 degrees off the wind from her helm in 5 of 7 runs
  and is paddled round (her outrigger's float the likely cause; the user's question). Two players with a berg: the berg
  agrees; the ship's pennant differs once after she is laid. Build `unity/Builds/Boat-sail-to-city-2026-12-01a.zip`.
- **The PC's batch of 2026-12-01d (on the integration line (now `develop`)):** merged the Mac's X26 (a meteor that lands
  on a ship tears holes and chars the wood round them) with B375 (a broken hull patch drawn as a torn hole, the user's
  look 4); C99 (Mawas's west row stays outside the wall as a suburb with its play green: greens 5 to 6, homes outside 7
  to 30, no other bone city changed; a street front left wholly open gets a house again inside or loses its open plots
  outside); T132 (the looking-down view back over its line: since B366 the ship's shipped oars' rack was worked out every
  frame, 0.83 ms; now once: 316 to 387 fps against 350); C96's first kind, the farmstead of the city's own pieces (a loft
  rib house, a kelp hut store, a yard wall, a garden of beach rye and sea kale, four layouts either hand), laid at the
  hinterland's farmsteads in Mawas's scene (7 of 7, kept off the ways drawn; the hinterland's plan 4.6 s on the worker);
  C96 waits on the user's word on the fishing hamlet. Build `unity/Builds/Boat-sail-to-city-2026-12-01d.zip`.
- **The PC's batch of 2026-12-01e (on the integration line (now `develop`)):** merged the Mac's F53 (a great city's
  windows lit at night by who is in, near and on its skyline from the sea); C96's land round the farmsteads (the
  hinterland laid when a city's island is settled and kept in the island cache, the city's lay 4.9 s of it to 0.45 s;
  D30's fields on its farmland, each plot its crop; gardens as holdings of beds; rye pasture on the whalefall; woods
  grown and no tree in the open uses) and its second kind, the fishing hamlet of the city's own pieces (three to five
  kelp huts, the fish landing, racks, a drying line, a harpoon rack, a baleen chest and the village's dugout hauled up,
  four layouts either hand), laid at Mawas's three hamlet places. C96 waits on the user's word on the village. F54 not
  taken (its report says part done). Build `unity/Builds/Boat-sail-to-city-2026-12-01e.zip`.
- **The PC's batch of 2026-12-01f (on the integration line (now `develop`)):** merged the Mac's F54 (far whitecaps flash
  bright, then fade to lace) and F55 (a city's lamp posts lit, glows, a softer side light, one in three sleeping houses);
  the horizon set fails on the same views as 12-01e, none new; two players at Mawas agree on every door. C96: the fields
  are whole plots in straight rows walled with the bone city's field wall (Rik 22.9 km), gardens whole holdings, the open
  land's edge smoothed; the village of the city's own pieces (four layouts either hand) laid at Rik's and Mawas's villages;
  the hinterland's roads drawn. C96 waits on the user's word on the gardens' beds. Build
  `unity/Builds/Boat-sail-to-city-2026-12-01f.zip`.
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
- **The valley isle as a chemistry world** (I26a, 2026-12-06, `feature/I26a-valley-chemistry-world`, built in the cloud
  without Unity): the module `valleychem` (`Scripts/ValleyChem/`, `Boat.ValleyChem`): the isle's 1728 x 1728 cells made
  as the chemistry core's ground by the user's ruling on each look, 729 chunks asleep as made; the chunks within 4 of a
  player woken (81 at most), kept to 6, none lingering past it and none of the 5e weather; proved by
  `core/Tests.Valleychem`. Not drawn or played yet (I26b).
- **The valley isle's burning and wet cells drawn** (I26b, 2026-12-05, `feature/I26b-burning-and-wet-cells-drawn`, the
  Mac): `ValleyChemShown` makes the isle's chemistry when a player nears it and steps it six times a second with the
  players' places; the changed chunks go into one texture of the whole isle that the ground and its grass read (burning
  aglow, scorched charred, wet darker and glossy, grass gone where burnt), flames and smoke at the burning cells near the
  eye and one light at the fire's middle; the Debug page lights, wets and douses there; views take `cells=` and the
  bench has `valley-meadow` and `valley-fire` (`Scripts/ValleyChem/CLAUDE.md`). One player only, no frame budget yet
  (I26c).
- **The Mac holds the Unity lane** from 2026-12-03 (the PC is the user's for a mod project).
