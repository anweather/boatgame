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
  you can trust (version 3, a backup, saved on quitting, anchor, crew's places, the tie); B14 settings; B15 the
  menu by pad; B08 a mark inside the ring for each kind of handle; B17 frame rate, sixteen views, 251 to 485 fps
  at 2560x1440; B20 housekeeping (polar probe rerun: `docs/playtests/2026-11-16-probe-again.md`); B03 tying up
  at the dock (painter, posts, the dock solid below its boards).
- **The tour runs in a build by itself** (`tools/tour.sh`, `Play/TourRunner`): game time fixed per frame from a
  fixed clock: about 3 minutes in all, `tools/tour.sh quick` about 1.5; it builds first only if code changed.
  The old Editor tour is `tools/tour-editor.sh`. `tools/tour.txt` and `tools/tour-quick.txt` are new baselines.
- **Telemetry** (from the 5e game): `tools/telemetry/` (commit-cost.mjs in a prepare-commit-msg hook, installed
  by `sh tools/telemetry/install.sh`; `feature-costs.mjs` reports). A session with no transcript on this machine
  (this one, driven from claude.ai) gets no trailers rather than zeros.

- **B35 the first breeze:** from being wrecked until the raft comes within 60 m of the dock's head, a steady wind
  of 1.6 blows from the wreck island straight to the dock, whatever the weather; then the weather's own over 90 s.
  Shared, saved, none after a jump ahead. The crossing takes about six minutes whenever it is made
  (`tools/tour.sh quick from 1200`, `from 1900`); `tools/net.sh <folder> 170 local breeze` for two.

Not done: B06 (surf as real waves), B07 (the storm's look), B05 (sound), B11, B09, B10, and the new B36.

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
  there), from the Punchy chemistry: later, not now (BACKLOG, "Later, unsorted").
- **A faster build-measure-learn loop**: no ten-minute tours (done); cost telemetry on commits (done).
- **Use the Mac as a second worker** when it is up (below).
- **Fable curates, Opus builds** (2026-11-16): this session keeps the backlog right (the tasks, their order and
  specs, the user's questions) and starts an Opus builder for one task at a time, then checks its log entry and
  diff. This session does not build. `docs/backlog/README.md`, "Who does what".

## Next steps, in order

1. **B35** the first breeze: written and half proved on `task/B35-the-first-crossings-wind` (the crossing in
   5 min 53 s); an Opus builder finishes it from `docs/backlog/B35-the-first-crossings-wind.md`. Check its log
   entry and diff when it is done.
2. **B36** the rudder seen: `docs/backlog/B36-the-rudder-seen.md`, the next task for a builder.
   Then **ask the user to play 0.0.5 for twenty minutes** before the costly B06, B07 and B05: nobody has played it,
   and those three need their eyes and ears anyway.
3. **B06** surf that is waves (spec in `docs/backlog/`, now with the user's 2026-11-16 words), then B07, B05,
   B11, B09, B10.
4. The Mac (session SpellValleyMac) answered on 2026-11-16: Unity 6000.3.27f1 and Claude Code are there, the
   Punchy repo too (`~/Documents/Development/Punchy`); this repo is not cloned and the cost hook is not set up.
   It waits for the user's go. When the user says go, give it one task on its own branch (first idea: a written study of `Punchy-chemistry`'s material effects); merges stay here.

## How to work here

- The Editor open on `unity/`; everything through the `unity` CLI (`unity/CLAUDE.md`). After code changes
  `sh tools/compile.sh` (it now waits until the Editor answers after a reload).
- Checks before merging: the tests (`tools/tests.cs` via `unity command eval`, "all passed"), `sh tools/tour.sh`
  (commit `tools/tour.txt`), `sh tools/build.sh`, `sh tools/net.sh <folder> 30`. More `net.sh` modes: `pull`,
  `warp`, `build`, `edge`, `save`, `tie`.
- One branch a task from `u1-sailing-test`, fast-forward merge, push; the row in `docs/BACKLOG.md` and an entry in
  `docs/backlog/LOG.md`. Commit messages from a file (`git commit -F`) with a blank line before the trailers.
- Gotchas that cost time: shell heredocs mangle C# and long ones break (write an edit script with the Write tool
  and run it); a stretch of Probe's own must clear the last one (`Probe.Underway`); a test's `TestTake` clears
  leftover test hands; the Editor and a build share `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat`
  (`save.json` there is the user's: copy it before a save test and put it back) and the build's settings live in
  `HKCU\Software\DefaultCompany\Boat` (export before, import after); a Unity build keeps the exe's old date (the
  tour uses a stamp file); write LF (`File.WriteAllText` with "\n", not `WriteAllLines`).

## Loose ends

- The user's open questions from the night's work are at the end of each log entry (the raft's 12 m2 sail and
  downwind-only raft, the canoe's crew kneeling, a carried log held out of reach, a second mooring line, the
  stand-in's feet hidden by its wrap, the marks at 1280x720). Q8 (sliding) now matters more: with crew weight the
  storm throws an empty-handed player off more often.
- Found and logged, not fixed: B33 (the raft stalls before a light wind once a sea has built), B34 (hanging on
  in the storm the view goes inside the raft's logs), the anchor's post looked at from aboard picks the halyard.
- The closing summary at the end of `docs/backlog/LOG.md` is not written yet (the run was stopped by the user).
