# B42. The scripted play-through gives the same numbers every run

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

Run the scripted play-through (`tools/tour.sh`) twice on the same build and
get the same lines. Every "proved" in this project rests on it, and today
one run proves little: leaving the village under sail went 124 m in three
runs and about 9 m (41 s aground) in two; the storm with empty hands
capsized the raft in two runs of five.

## Now

- The world has a seed (1 everywhere) and the game uses no random numbers:
  a search of `unity/Assets/Boat/Scripts` finds no `Random` at all. The
  play-through already fixes the time step (one physics step a frame) and
  starts the world's clock from a fixed moment (`Play/TourRunner`).
- So the differences come from somewhere else. Places where **real time**
  or **thread timing** reaches the game, read from the code and not yet
  proved to be the cause:
  1. `Sky.Apply` (`Sea/Sky.cs`) refreshes the wind and weather where the
     player is every 0.5 s of **real** time
     (`Time.realtimeSinceStartup >= nextRegion`, and the same for
     `nextAir`). The play-through runs about five times faster than real
     time, so the wind the sails feel is refreshed at different game
     moments each run.
  2. `Islands` builds the ground near the view on other threads. When an
     island's ground and its colliders appear, measured in game time,
     depends on how fast those threads finish.
  3. `Castaway.Run` and `PauseMenu` wait on the island's ground by
     `Time.unscaledDeltaTime`.
  4. `Probe` ends a stretch nobody has asked about for 15 s of real time.
  5. Anything else that reads `realtimeSinceStartup`, `unscaledTime` or
     `unscaledDeltaTime` outside the menu, the frame meter and the voices.

## Build

1. **Measure first.** Run `tools/tour.sh` five times on one build and keep
   the five files. Say which lines differ and by how much. This is the
   number to beat.
2. **Find the cause of each difference** before changing anything: turn
   one suspect off at a time (a flag, not committed) and run again.
3. **Put it right at the cause.** Game behaviour goes by game time (or the
   shared clock), never real time. Where threads build something the
   physics touches, the play-through waits until it is there before a
   stretch begins (a played game may keep building as it goes).
4. A line at the end of the play-through's file that sums up the run in
   one number (a hash of the lines), so two runs are compared at a glance.
5. `tools/tour.sh repeat <n>`: runs it n times and prints, for each line,
   whether every run agreed, and the spread where they did not.

## Done when

- `tools/tour.sh repeat 5` on one build: every line the same in all five
  runs, but for "slowest frame" (real time, allowed to differ) and the
  closing line of wall time.
- The same for `tools/tour.sh quick repeat 5`.
- If a line still differs after an honest try: which one, by how much,
  what was ruled out, and `repeat` reports its spread; the task is then
  Done for the lines that agree and a new task is named in the log for
  the rest.
- Two players (`tools/net.sh <folder> 30`) still agree: nothing here may
  make one machine's world differ from the other's.
- The frame rate is not worse: `tools/bench.sh` on three views (fair sea,
  island, the storm) within 3% of before.
- The always-checks of `docs/backlog/README.md`, with `node tools/lint.mjs`
  ending "no errors" (no comments below the top of a file).

## Not in this task

- Making the raft sail better out of the village (Q3) or stay upright in
  the storm (Q8). If a stretch turns out to be on a knife's edge (a small
  change tips it either way), say so; do not tune the game to hide it.
- Swimming at the raft with the view inside something (B41).

## Notes

- A played game must not change in feel: refreshing the weather twice a
  second of game time is the same thing at normal speed.
- The time-step is fixed only in the play-through. In a played game the
  frame rate varies and so will the physics, a little; that is expected
  and not this task's.
