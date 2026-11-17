# Handoff

Dated 2026-11-16 (rewritten whole; the history is in git and in `docs/backlog/LOG.md`). Branch
`u1-sailing-test`, pushed, clean. Version 0.0.5 is built and **not released**; 0.0.4 is the last release.

## Read first

1. `CLAUDE.md` (the rules) and `unity/CLAUDE.md` (where things are; driving the Editor; the checks).
2. `docs/backlog/LOG.md`: what each task did, proved and found, and the user's open questions.
3. `docs/BACKLOG.md` (every task and its state) and `docs/backlog/README.md` (how to work a task).
4. `docs/ROADMAP.md` (the milestones and the questions that are the user's).

## The project

A co-op game of boats, the sea and finding your way, in Unity 6 (URP): no chance (D2), no combat (D5), few
actions (D7), no words on the screen. You begin wrecked on a cay, build a raft by hand, and sail six minutes to a
village's smoke. The world comes from a seed and a shared clock, so every machine computes the same sea.

## What is built

The sea, weather, sky, islands, life, boats, the player and two-player play as before (see `unity/CLAUDE.md`),
and from the overnight run of 2026-11-15/16 (each in the log with its numbers):
- B01, B22: the first crossing is about six minutes (650 m, laid dead downwind of the dock; a quicker, slippery
  raft with a 12 m2 sail that can only run within some 20 degrees of downwind).
- B02 two build the raft together; B19 one's own body never in the view; B27 crew weighed where they stand and
  stepping aside on deck; B04 a raft with nobody aboard spills its wind, so a swimmer gets back aboard; B16 saves
  you can trust (version 3, 4 from B43 with the pace, a backup, saved on quitting, anchor, crew's places, the tie); B14 settings; B15 the
  menu by pad; B08 a mark inside the ring for each kind of handle; B17 frame rate, sixteen views, 251 to 485 fps
  at 2560x1440; B20 housekeeping (polar probe rerun: `docs/playtests/2026-11-16-probe-again.md`); B03 tying up
  at the dock (painter, posts, the dock solid below its boards).
- **The tour runs in a build by itself** (`tools/tour.mjs`, `Play/TourRunner`): game time fixed per frame from a
  fixed clock: about 3 minutes in all on the PC (11 on the Mac), `tools/tour.mjs quick` about 1.5; it builds first only if code changed.
  The old Editor tour is `tools/tour-editor.mjs`. `tools/tour.txt` and `tools/tour-quick.txt` are new baselines.
- **Telemetry** (from the 5e game): `tools/telemetry/` (commit-cost.mjs in a prepare-commit-msg hook, installed
  by `node tools/telemetry/install.mjs`; `feature-costs.mjs` reports). A session with no transcript on this machine
  (this one, driven from claude.ai) gets no trailers rather than zeros.

- **B35 the first breeze:** from being wrecked until the raft comes within 60 m of the dock's head, a steady wind
  of 1.6 blows from the wreck island straight to the dock, whatever the weather; then the weather's own over 90 s.
  Shared, saved, none after a jump ahead. The crossing takes about six minutes whenever it is made
  (`tools/tour.mjs quick from 1200`, `from 1900`); `tools/net.mjs <folder> 170 local breeze` for two.

- **B42 one game clock** (`GameClock`, D17): the whole game tells the time by it, and only it sets Unity's time
  scale. **The scripted run gives the same lines every time on one build** (five runs, one hash; its last line is
  the hash). `tools/tour.mjs [quick] repeat <n>` says line by line whether runs agreed. Shift F5 runs the whole
  game 2, 4 or 8 times as fast (F5 still hurries only the day and the weather), shared with a second player;
  `tools/tour.mjs quick times <x>` for a scripted run. Faster is the same to a metre of the way made, not to a
  second of the arrival (see the log). `node tools/lint.mjs` fails a new direct read of Unity's time.

- **B43 the world's pace:** four numbers (`Pace`): the day's length (48 minutes), the hour the world begins at
  (10), the weather's pace (1) and the weather's start (0 s into the seed's weather). Set in `pace.json` beside
  the save, on the command line (`-day-minutes`, `-start-hour`, `-weather-pace`, `-weather-start`, `-storm-in`),
  or by the host on the debug panel (F2) in play; the host's is everyone's and a save keeps it. The waves keep the
  game clock's time at any weather pace. `node tools/weather.mjs` asks the weather ahead at a place;
  `node tools/pace.mjs day|storm|save|net` checks it in play. Storms kept to lanes across the steering way then (none
  reached the home waters for seed 1) until B48.

- **B39 the first landing:** the starting wind now holds until you have landed (the raft tied to a dock post, or
  one of the crew ashore on the home island or the dock). The first time the raft comes within 120 m of the dock
  with it blowing, a squall comes down the wind from astern: 8 s of warning (a dark band on the water, the wind
  rising, the mast creaking), then 4 s of gale that breaks a mast with its sail up (lowered in time, it holds);
  then the starting wind at half, and you row in. The raft starts with no spare spar; a new mast stands by the
  village dock's landward end. Shared, saved (save version 5), skipped by the skip points. `tools/landing.mjs`,
  `tools/net.mjs <folder> 120 local gust`.

- **B48 storms reach the islands:** each time a weather slot's low is born again its track lies anywhere across
  the slot, so every place lies under a storm now and then: for seed 1, 9 to 10 storms over the home waters in 30
  days of game time (about one in three days), the first over the village at 2 d 4 h 50 min; none in the first 40
  minutes of a world's weather (the quiet start). The numbers are `Pace.TrackSpread`, `StormShare`, `QuietStart`.
  `node tools/weather.mjs storms` counts storms at places; `node tools/pace.mjs village` brings the village's
  storms in play; "a storm in 10 minutes" now works at the village. F8 still forces its storm.

Not done: B06 (surf as real waves)
, B07 (the storm's look), B05 (sound), B11, B09, B10, and the new B36.

## Decisions from the user to keep

All of the earlier ones still hold (first person only; no words on screen; begins wrecked, sail to smoke; parts
are real things; the storm is the Perfect Storm and holding on saves you; voice is core; the robot is a stand-in;
the first crossing about six minutes; smoke means a village; flax first; the village empty for now; cheap checks
over pictures; commit and push at each working step; releases only when asked). New on 2026-11-16:
- **The first crossing's wind is fixed**: a steady breeze from the wreck island straight to the village from
  building the raft until arriving, then the weather's own (B35). No weather may stop the first crossing.
- **The tiller must be plain**: show the rudder blade under the stern turning with it (B36). Today the keys turn
  the boat the way pressed and the bar swings the other way, as a real tiller does.
- **The surf: waves that crest and crash coming in, not only foam** (B06).
- **Effects on a boat's cells** (damp, wet, burning wood, spreading over a big boat; not on the sea, or coarser
  there), **from the 5e game's engine, where it began; nothing from Punchy**: later. The Mac was asked for a
  written study of it first (S01).
- **No comments in code** but one at the top of a file; `node tools/lint.mjs` warns about old ones and fails new
  ones, on every commit too (CLAUDE.md).
- **A new game must begin by reaching the village**: the steady wind blowing everywhere until then is fine; how
  else to force it is the user's to decide (D01).
- **A faster build-measure-learn loop**: no ten-minute tours (done); cost telemetry on commits (done).
- **Use the Mac as a second worker** when it is up (below).
- **Fable curates, Opus builds** (2026-11-16): this session keeps the backlog right (the tasks, their order and
  specs, the user's questions) and starts an Opus builder for one task at a time, then checks its log entry and
  diff. This session does not build. `docs/backlog/README.md`, "Who does what".

## Next steps, in order

1. `node tools/backlog.mjs next` says what can be started (the backlog is `docs/backlog/tasks.json`; the skill
   `next-task` is the loop). The steady first wind (B35) and the visible rudder (B36) are done.
2. **Agree the project's words with the user** (L01): a short list of plain names, the confusing coined ones
   replaced; then rewrite the glossary and the docs in them (L02). The user finds the docs' language very hard to
   follow: say everything to them in everyday words, a task by what it does and not its number alone.
3. **Ask the user to play for twenty minutes** (P01) before the costly surf, storm and sound tasks.
3. **B06** surf that is waves (spec in `docs/backlog/`, now with the user's 2026-11-16 words), then B07, B05,
   B11, B09, B10.
4. The Mac (session SpellValleyMac) has Unity 6000.3.27f1 and Claude Code. On 2026-11-16 it was sent the go-ahead
   to clone this repo and write `docs/studies/5e-effects-engine.md` on the branch `study/5e-effects-engine`
   (delivery was not confirmed). Merges stay here; it needs `node tools/lint-install.mjs` and the cost hook once.

## How to work here

- The Editor open on `unity/`; everything through the `unity` CLI (`unity/CLAUDE.md`). After code changes
  `node tools/compile.mjs` (it now waits until the Editor answers after a reload).
- Checks before merging: the tests (`node tools/tests.mjs`, "all passed"), `node tools/tour.mjs`
  (commit `tools/tour.txt`), `node tools/build.mjs`, `node tools/net.mjs <folder> 30`. More `net.mjs` modes: `pull`,
  `warp`, `build`, `edge`, `save`, `tie`.
- One branch a task from `u1-sailing-test`, fast-forward merge, push; the row in `docs/BACKLOG.md` and an entry in
  `docs/backlog/LOG.md`. Commit messages from a file (`git commit -F`) with a blank line before the trailers.
- Gotchas that cost time: shell heredocs mangle C# and long ones break (write an edit script with the Write tool
  and run it); a stretch of Probe's own must clear the last one (`Probe.Underway`); a test's `TestTake` clears
  leftover test hands; the Editor and a build share `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat` (the Mac: `~/Library/Application Support/DefaultCompany/Boat`)
  (`save.json` there is the user's: copy it before a save test and put it back) and the build's settings live in
  `HKCU\Software\DefaultCompany\Boat` (the Mac: the `defaults` domain of the bundle identifier; `tools/lib/machine.mjs` `setAside` and `putBack` do both, and `net.mjs` uses them); a Unity build keeps the exe's old date (the
  tour uses a stamp file); write LF (`File.WriteAllText` with "\n", not `WriteAllLines`).

## Loose ends

- The user's open questions from the night's work are at the end of each log entry (the raft's 12 m2 sail and
  downwind-only raft, the canoe's crew kneeling, a carried log held out of reach, a second mooring line, the
  stand-in's feet hidden by its wrap, the marks at 1280x720). Q8 (sliding) now matters more: with crew weight the
  storm throws an empty-handed player off more often.
- Found and logged, not fixed: B33 (the raft stalls before a light wind once a sea has built), B34 (hanging on
  in the storm the view goes inside the raft's logs), the anchor's post looked at from aboard picks the halyard.
- The closing summary at the end of `docs/backlog/LOG.md` is not written yet (the run was stopped by the user).
