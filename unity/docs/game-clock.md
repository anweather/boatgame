# The game clock

`GameClock` (`Scripts/Sea/GameClock.cs`) is the one clock the whole game tells
the time by. The decision and its "As built", with the list of what may read
real time and why: D17, `docs/design/adr/0017-one-game-clock.md`.

## What it tells

- `Now`: for the waves.
- `World`: for the day, the weather, the clouds and the living things. The
  test's F5 hurries it on.
- A new world's day begins at 7:00 (`PaceSettings.NewWorldHour`, B106); a save
  keeps the start hour it was made with (`Pace`).
- `Time`, `Step`, `PhysicsStep`, `Frame`: this machine's game time.
- `Next` and `Reached`: work done every so often on whole steps of game time.
- `FrameTookSeconds`: a frame's real length, for a measure.
- Its source: real, the host's, or scripted (`GameClock.Source`).
- **Its speed, its `Ahead` and its source have one owner, the clock (R13, D22's one writer):** nobody sets them. A
  module asks with a name and a rank (`GameClock.Rank`: the network's word over the menu's over a measurer's) and
  gives it up: `AskSpeed`/`GiveUpSpeed`, `AskAhead`/`GiveUpAhead`, `AskSource`/`GiveUpSource`. The highest rank's
  ask stands (of one rank the latest); none stands: the speed is 1, `Ahead` the clock's own, the source the one
  `UseReal`, `UseHost` or `UseScript` chose. A crew member's machine asks the host's speed and `Ahead` as the
  network; F5 and the Debug page's time row ask as the menu (`Faster`, `SpeedNormal`); the bench, the views and the
  tools' scripts as measurers. A one-off move of the world's time is `MoveAhead`, `MoveAheadTo` or `MoveWorldTo`
  (a save loaded, a test's hours on). An `Ahead` given up leaves the world's time where it stood, never back.
  The Debug page's time row says who holds the speed (`SpeedHolder`). `ClockAsksTests`.
- Passing time while resting (L16, `PassingTime`) will hurry `World` alone, as F5 does, up to its fastest pace
  (30 unless set), stopping on the very moment of dawn or dusk; built in the core, its Unity half not yet
  (`Assets/Boat/Scripts/Play/CLAUDE.md`).
- The multiplier makes the whole game faster, physics too (Shift F5). F4 puts
  both the hurried world and the multiplier back.
- The weather runs on its own time made from `World` (`Pace.Weather`,
  `weather-and-storms.md`).

## The rule

- Game code tells the time by `GameClock` only, and only it sets
  `Time.timeScale` and `Time.captureDeltaTime`.
- `node tools/work/lint.mjs` (rule `clock`) fails a new direct read. The
  exceptions are its `clockFree` list: the Editor's own code, the clock
  itself, the menu (`PauseMenu`, `Settings`), the frame meter and the cost
  lines, the voices (`NetVoice`), the playtest notes' file names (`HelmHud`,
  `DateTime.Now`), a test's own timeout (`Probe`'s `asked`), a test's own wall
  time and report (`TourRunner`'s `began`, `NetSession`'s report a second
  apart).
- A tool that wants one moment asks a source (`GameClock.AskSource`) and gives it up.
- Work done every so often, so it falls on the same physics step at any
  multiplier:

  ```cs
  if (GameClock.Reached(next)) { next = GameClock.Next(1f); ... }
  ```

## The multiplier's limits (B42)

- The way made is the same to a metre at 1 to 16 times; the time taken is not
  the same to a second (the first crossing 5 min 50 s or 5 min 54 s): what
  runs once a frame (the player's movement) steps differently.
- Springs stepped each frame step at most 0.05 s (`StepAtMost`), so above 4
  times they fall behind game time. At 8 times, before that limit, the storm
  threw the view to infinity.
