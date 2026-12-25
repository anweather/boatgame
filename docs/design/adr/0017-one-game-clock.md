# D17. One game clock (2026-11-16)

**Status:** Accepted (asked for by the user, 2026-11-16; built in B42; the F5 and Shift F5 keys agreed by the user as debug controls for now)

Parent: D3 (the sea runs on a shared clock).

- **Decision:** the game tells the time by one clock, `GameClock`
  (`Scripts/World/GameClock.cs`). Nothing in the game's behaviour reads Unity's
  `Time`, real time, `DateTime.Now` or a stopwatch directly, and nothing but
  the clock sets `Time.timeScale` or `Time.captureDeltaTime`.
  - **What it gives:** `Now`, the shared time the sea, the weather and the
    day run on (D3); `World`, that and as far ahead as the world's time has
    been hurried (`Speed`, `Ahead`: F5); `Time`, `Step`, `PhysicsStep` and
    `Frame`, this machine's game seconds, for how long since and how far to
    move; `Next(every)` and `Reached(at)`, for work done now and then on whole
    steps of game time; the **multiplier**, the whole game run faster, physics
    too (`SetMultiplier`, Shift F5); `Hold`, the game stopped while the menu
    is open alone.
  - **Its source is one of three:** real (the default: this machine's game
    time), the host's (`UseHost`: `Net/NetWorld` sets it on a second player's
    machine to the host's clock, which it shares as a moment, the network's
    time at that moment and the multiplier, so the second player's clock runs
    as fast as the host's), and scripted (`UseScript`: a fixed step a frame,
    one physics step times the multiplier, from a fixed start).
  - **How a test drives it:** a scripted run (`Play/TourRunner`, `-tour`)
    makes the clock scripted before the first frame (`ScriptedFromTheFirstFrame`),
    so every frame of the run, the loading too, is the same step and every
    physics step falls in the same frame; the multiplier is `-tour-times <x>`.
    The world's clock starts at 30 s (`-tour-from`). While the clock is
    scripted, an island's ground and its collider are made in the frame they
    are asked for (`Islands`), not on other threads, so the ground is there at
    the same step every run; a played game keeps building them on other
    threads as it goes. `Probe.Hurry` and `PolarProbe` set the multiplier in
    the Editor and put it back.
  - **What may read real time** (the only exceptions, listed in
    `tools/work/lint.mjs`, `clockFree`, and in `unity/docs/game-clock.md`): the clock
    itself, the menu (`PauseMenu`, `Settings`), the frame meter and the cost
    lines, the voices, the playtest notes' file names, a test's own timeout
    (`Probe` ends a test scene nobody has asked about in 15 s) and a test's own
    wall time and report (`TourRunner`, `NetSession`). The slowest frame and
    a note's frames a second are measured by `GameClock.FrameTookSeconds`.
  - **Kept so by a check:** `node tools/work/lint.mjs`, rule `clock`: a direct
    read in game code outside the exceptions is a warning where it is old
    and an error where it is new or changed.
- **Why:** every "proved" in this project rests on the scripted run, and
  it did not give the same lines twice (B42: 2 of 14 lines the same in five
  runs on one build). Two things let real time into it: the run fixed its
  step only once loaded, so the frames and the physics steps fell
  differently each run; and the weather where the player is was refreshed
  every half second of real time (`Sky`). (The islands' ground made on other
  threads was the third suspect; it made no difference in three runs, and is
  made at once in a scripted run all the same, so that it cannot.) And a test
  should be able to run the whole game faster and get the same answer.
- **As built (B42):** five full scripted runs on one build give one hash, and
  five quick ones. Faster is the same to a metre of the way made, at any
  multiplier to 16, but not to a second of the time taken: the first crossing
  arrives in 5 min 50 s at 1 and 4 times and 5 min 54 s at 2, 8 and 16. Work
  done a frame at a time that the physics feels (most likely the player's own
  place and weight on deck, `Sailor.Update`: inferred, not proved) parts the runs at the seventh decimal
  place within the first 8 physics steps, and the crossing's end, which
  touches ground, makes that 4 s. Made right on the way: the sail feels the
  gust of its own physics step (`Sea.Gust`), and work done now and then runs
  on whole steps of game time (`GameClock.Next`, `Reached`). Per-frame
  springs keep a 0.05 s step at any multiplier (`StepAtMost`), so above 4
  times they fall behind game time rather than blow up.
- **As built (B43, the world's pace):** the day and the weather read the clock through four numbers
  (`Pace`, GLOSSARY: pace): the day's length, the hour the world begins at, the weather's pace and the
  weather's start. The day's hour is the world's clock over the day's length plus the start hour; the
  weather's time is the world's clock times the pace plus the start. With the defaults (48 minutes, 10 h,
  1, 0) both are the same numbers as before to the last bit, so the scripted run gives the same hash. The
  settings are a small JSON file beside the save (`pace.json`), not a ScriptableObject: a played build can
  be tried at another pace without the Editor or a rebuild, and the file is read at the start (never in a
  scripted run, so a file left there cannot change a proof). **The sea's memory of the wind stays on the
  game clock:** the sea asks the weather about the world's clock up to 520 s back and the sky turns each
  moment into the weather's time, so at twice the pace the fronts come twice as often but each band of
  waves takes as many game seconds to build and to die as before.
- **As built (B106):** a new world begins at 7:00, not 10:00 (`PaceSettings.NewWorldHour`), so the first
  trip lands in daylight; a save keeps the start hour it was made with.
- **Reopen if:** a played game needs real time for its behaviour (a clock
  on the wall of the world that follows the player's own day), or physics
  has to run at a different step from the frame in a scripted run.
