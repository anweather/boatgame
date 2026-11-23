# B42. One game clock, so a test run can be repeated and sped up

**Size:** L · **Milestone:** M1 · **Needs:** nothing

## Goal

The user, 2026-11-16: "we need a virtual clock that we can inject a clock
source; need multipliers so we can test faster."

1. **One clock** that everything in the game tells the time by. Nothing in
   the game's behaviour reads real time or Unity's own time directly.
2. **Its source can be swapped**: the machine's time in a played game, the
   host's time for a second player, a scripted source in a test.
3. **A multiplier**: the whole game run faster than real time for a test
   (all of it, physics too), and the result is the same as at normal speed.
4. **Run the scripted play-through twice and get the same lines.** Today
   leaving the village under sail goes 124 m in three runs and about 9 m
   (41 s aground) in two; the storm with empty hands flips the raft over in
   two runs of five. Every "proved" in this project rests on that script.

## Now

- The world has a seed (1 everywhere) and the game uses no random numbers:
  a search of `unity/Assets/Boat/Scripts` finds no `Random` at all.
- **There are already several clocks, and they are not one thing:**
  - `Sea/SeaClock.cs`: `Now` (the shared clock; its `Source` can be
    swapped, and `Net/NetWorld` swaps in the host's time for a second
    player), and `World` = `Now` + `Ahead` (the day, the weather and the
    living things; `Speed` hurries it on with the F5 key, but the waves
    stay on `Now`).
  - Unity's own time: `Time.time`, `Time.deltaTime`, `Time.fixedDeltaTime`,
    `Time.timeScale` and the like are read in about 126 places in 15 files
    (`Boat`, `Castaway`, `Birds`, `Fish`, `Reef`, `Sailor`, `Sky`, `Spray`,
    `Wake`, `SeaSound`, `HelmHud`, `NetSailor`, ...).
  - The scripted play-through (`Play/TourRunner`) fixes the time step
    (`Time.captureDeltaTime`) and sets `SeaClock.Source` itself;
    `Probe.Hurry` uses `Time.timeScale` in the Editor.
- **Real time leaks into behaviour** (read from the code; not yet proved to
  be what makes runs differ):
  1. `Sky.Apply` refreshes the wind and weather where the player is every
     0.5 s of **real** time (`Time.realtimeSinceStartup >= nextRegion`,
     and `nextAir`). At five times speed that is a different game moment
     every run.
  2. `Islands` builds the ground near the view on other threads: when the
     ground and its colliders appear, in game time, depends on how fast
     those threads finish.
  3. `Castaway.Run` and `PauseMenu` wait on the island's ground by
     `Time.unscaledDeltaTime`.
  4. `Probe` ends a test scene nobody has asked about for 15 s of real time.

## Build

1. **Measure first.** Run the scripted run (`tools/tour.sh`) five times on one
   build, keep the five files, and say which lines differ and by how much.
2. **Find the cause of each difference** before changing anything: turn
   one suspect off at a time (a flag, not committed) and run again.
3. **The clock.** One place (grow `SeaClock` or replace it; name it in the
   glossary) that gives: the time now, the time step for this frame and
   for this physics step, and the multiplier. It has a source that can be
   set: real (the default), the host's (a second player), and scripted
   (a fixed step a frame from a fixed start, for tests). Unity's
   `Time.timeScale` and `Time.captureDeltaTime` are set from it, in one
   place, and nowhere else.
4. **Everything in the game's behaviour reads that clock.** Replace the
   direct reads of Unity's time and of real time, file by file. Left alone,
   and listed in `unity/CLAUDE.md` as the only exceptions: the menu, the
   frame meter and cost lines, the voices, the playtest notes' file names,
   and a test's own timeout.
5. **Work done on other threads** that the physics touches (an island's
   ground): a test waits until it is there before a test scene begins. A
   played game keeps building as it goes.
6. **The multiplier, by hand**: the existing F5 key (which today hurries
   only the day and the weather) either becomes "the whole game faster" or
   keeps its meaning with a second key for the whole game; say which and
   why in the log. Shared with a second player by the host, as `Ahead` is.
7. `tools/tour.sh repeat <n>`: runs it n times and prints, for each line,
   whether every run agreed and the spread where they did not. A closing
   line in the scripted run's file that sums the run up in one number (a hash).
8. **A check that keeps it so** (`tools/lint.mjs`, a second rule,
   `clock`): a direct read of `Time.*`, `realtimeSinceStartup`,
   `unscaledTime`, `DateTime.Now` or `Stopwatch` in game code outside the
   listed exceptions is a warning where it is old and an error where it is
   new, as the comment rule is.

## Done when

- `tools/tour.sh repeat 5` on one build: every line the same in all five
  runs, but for "slowest frame" (real time) and the closing line of wall
  time. The same for `tools/tour.sh quick repeat 5`.
- **Faster is the same:** the first crossing by script at 1, 4 and 8 times
  speed arrives at the same game time within 1 s and has gone as far in the
  intended direction ("the way meant") within 1 m. Say how fast it can go
  before it is not (the limit, as a number).
- If a line still differs after an honest try: which one, by how much,
  what was ruled out, and `repeat` reports its spread; a new task is named
  in the log for it.
- `node tools/lint.mjs` shows no `clock` warnings in game code outside the
  listed exceptions, and an added `Time.time` in a game file is an error.
- Two players still agree (`tools/net.sh <folder> 30`, and `60 local
  warp`): a second player's clock is the host's, hurried on with it.
- The frame rate is not worse: `tools/bench.sh` on three views (fair sea,
  island, the storm) within 3% of before.
- A played game feels the same: the first crossing by script at normal
  speed takes what it took (5 min 54 s, within 10 s).
- The always-checks of `docs/backlog/README.md`, with `node tools/lint.mjs`
  ending "no errors" (no comments below the top of a file).
- A decision record (`docs/adr/`, in the index) for the one clock: what
  reads it, what may not, how a test drives it. D3 (the sea runs on a
  shared clock) is its parent.

## Accepted by the curator (2026-11-16)

The builder marked this blocked on one line: at other speeds the first
crossing goes the same way (620 to 621 m) but not in the same time (5 min
50 s at 1 and 4 times, 5 min 54 s at 2, 8 and 16 times; the line asked for
1 s). Everything else is proved, and the curator ran the quick scripted
run again and got the builder's own number (d161ba823bb5). The task's
point, a run that repeats, is met, so the work is merged and the task is
done. The 4 s is its own task (B46). The decision record D17 stays
Proposed until the user has answered the two questions in the log.

## Not in this task

- How long a day is and when storms come: B43, which needs this.
- Making the raft sail better out of the village (Q3) or stay upright in
  the storm (Q8). If a test scene is on a knife's edge (a small difference
  tips it either way), say so; do not tune the game to hide it.
- Swimming at the raft with the view inside something (B41).

## Notes

- In a played game the frame rate varies, so the physics will differ a
  little from one play to the next. That is expected. The scripted source
  is what makes a test repeat.
- It is a wide change. Do it in steps that each compile and pass the
  tests, one commit a step, and run the quick play-through between them.
