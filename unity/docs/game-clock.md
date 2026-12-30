# The game clock

`GameClock` (`Scripts/World/GameClock.cs`) is the one clock the whole game tells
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
- Its source: real, the host's, or scripted (`GameClock.SourceKind`).
- **Its speed, its `Ahead` and its source have one owner, the clock (R13, D22's one writer):** nobody sets them. A
  module asks with a name and a rank (`GameClock.Rank`: the network's word over the menu's over a measurer's) and
  gives it up: `AskSpeed`/`GiveUpSpeed`, `AskAhead`/`GiveUpAhead`, `AskSource`/`GiveUpSource`. The highest rank's
  ask stands (of one rank the latest); none stands: the speed is 1, `Ahead` the clock's own, the source the one
  `UseReal`, `UseHost` or `UseScript` chose. A crew member's machine asks the host's speed and `Ahead` as the
  network; F5 and the Debug page's time row ask as the menu (`Faster`, `SpeedNormal`); the bench, the views and the
  tools' scripts as measurers. A one-off move of the world's time is `MoveAhead`, `MoveAheadTo` or `MoveWorldTo`
  (a save loaded, a test's hours on). An `Ahead` given up leaves the world's time where it stood, never back.
  The Debug page's time row says who holds the speed (`SpeedHolder`). `ClockAsksTests`.
- Passing time while resting (L16, `PassingTime`) hurries `World` alone, as F5 does, up to its fastest pace
  (30 unless set), stopping on the very moment of dawn or dusk: the host's `Hurrying` moves the world's time ahead
  (`GameClock.MoveAhead`), which every crew machine follows (`Assets/Boat/Scripts/Play/CLAUDE.md`).
- **The night waits** (`Sky/NightWaits.cs`, with `-first-evening` or `-last-boat`): in the deep of the night the sky's hour, not `World`, goes at a third of its pace while a crew is at the evening's doings. The host's
  `Sky.NightWaits` carries it beside the first day's wait and every machine follows. It is **never laid into `HourShift`**: the weather's plans are kept by that, and moving it takes away a fog bank between two frames and
  makes every plan again (some 14 s of computing round one village). It is given back in the deep hours of later nights, half as quick again while anybody is up and three times while all lie down, and a save holds it (`SaveGame.nightWaits`).
  So there are two shifts: `HourShift` for what asks the weather's plans, `NightShift` for what asks where the sun is (the stop at dawn, the gull's day, the dinosaurs' hours). A village's day is made again at about five in the morning
  when the night has moved it. Whatever waits for a moment of `World` at dawn is told how long was held, less than nought when it is given back (`EveningWaits`, `LastBoat.Waits`).
- The multiplier makes the whole game faster, physics too (Shift F5). F4 puts
  both the hurried world and the multiplier back.
- The weather runs on its own time made from `World` (`Pace.Weather`,
  `weather-and-storms.md`).

## When it goes back (`WentBack`, `Scripts/World/GameDay.cs`)

Opening an earlier save in the same sitting moves `World` back while the scene stays, and so does following a host whose world is
earlier. Whatever then remembers "not before such a second" waits for a second that is minutes or hours off: a villager says
nothing, a lamp's winks are not seen, thunder is silent.

- **The one rule:** a part that remembers a moment of `World` is an `IRemembersTime`, says `WentBack.Tells(this)` once as it is made (it is held
  weakly: nothing to take back), and in `ClockWentBack(was, now)` forgets the moment or moves it back by as much.
- **When it is told:** at once, from `MoveWorldTo` and `AskAhead`, before the load puts back anything of the save; whatever else moved the time, as the
  next frame begins (`Run`). Only for more than a second back. One that throws is logged and keeps nobody else from being told.
- It comes on the main thread. A part a worker is stepping just then only notes it (`AshoreLife`, `Dinosaurs`) and lets go at its next step.
- `node tools/work/lint.mjs` (rule `clock back`) fails a new field that keeps a moment and is not told; one that needs none has its reason in
  `tools/work/clock-back.txt`. It reads a file at a time: a moment handed on under another name to another file is not seen.

## The slow sun (`SlowSun`, `-slow-sun`, on since D66)

- `World` always runs evenly. What may linger is the **sky's hour**: within 7.5 degrees of the horizon, over and under, the sun
  goes at a third of its pace, eased in and out over 25 s, and noon and night go 1.27 times as quick, so a day is 20 minutes
  and noon, midnight, sunrise and sunset keep their moments. A sunset takes 155 s of play in place of 52.
- `Scripts/Climate/SlowSun.cs` has the only sums: `SkyDays` and `ClockDays`, one the other's inverse, on the local day.
  With a pace in hand ask it (`PaceSettings.HourAt`, `DaysAt`, `Sun`); without one, `SlowSun.Now`, which the pace sets.
- **Never work an hour out from the world's seconds by hand**, nor an hour into seconds: `Sun.ClockHoursBetween` for a span,
  `Sun.ClockDays` for a moment, `ShiftBy` to move the hour. `Warmth.LocalHour` turns home's hour into a place's.
- **The short nights** (`-short-nights`, off, for the user to choose; `SunPace.NightPace`, 1.6 with no number): the same function sends the deep night
  through 1.6 times as fast as the deep day. Six minutes of twenty are dark in place of 7.6, dusk and dawn keep their seconds, noon and midnight their
  moments; the sun rises at 5.03 by the even clock and sets at 18.97 (`Sun.Sunrise`, `Sunset`), so **sunrise is not the clock's six o'clock**: ask `ClockHour(6)`.
- The setting is the pace's (`SunPace.Slow`): the host's is everyone's, a save keeps it, the debug panel changes it.
- The zone is laid by home's latitude. By the ice wall, where the sun sinks at a slant, it is 3.9 degrees either way.
- `core/Tests.Climate/SlowSunTests.cs`, `core/Tests.Climate/ShortNightsTests.cs`, `core/Tests/SlowSunAgreesTests.cs`.

## The rule

- Game code tells the time by `GameClock` only, and only it sets
  `Time.timeScale` and `Time.captureDeltaTime`.
- `node tools/work/lint.mjs` (rule `clock`) fails a new direct read. The
  exceptions are its `clockFree` list: the Editor's own code (and each
  module's `Editor` and `Tests` folders), the clock itself, the menu's
  `Settings`, the cost lines (`Cost`) and the island tool's own timings
  (`core/Islands/`). Everything else that wants real time reads it through
  the clock: `RealSeconds`, `RealFrameTime`, `FrameTookSeconds`, `WallNow`,
  `Ticks`, `WorkerSeconds`, `WaitReal`.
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
- The physics' catch-up cap (Maximum Allowed Timestep, 0.1 s, T85) caps a frame's real length, not its game time:
  at 8 times a 60th of a second carries 0.13 s of the game and the world runs 8.00 times (C72, measured in a build,
  `measure/play/passage.mjs --rate`; `GameClock.CatchUpAtMost` reads it). What eases a hurry on a slow machine is
  B195's own rule (`Hurry.FrameCarries`, 0.25 s a frame): 7.5 times at 30 frames a second.
- `GameClock.RealSeconds` is real time since the start, for a measurer's own waits and films.

## The effects' clock (X49, experiment #1164)

Shaders never read Unity's `_Time`: a float of seconds since the scene loaded, which steps visibly after hours of a
session (the fire's finest noise from about half an hour, the flipbook skipping drawings after a day). They read
`_EffectTime`, the game's clock (`GameClock.Now`, so two players' fires flicker together) wrapped every
`EffectClock.Loop` (600 s, a multiple of the small waves' 120 s) in double before it becomes a float, set once a frame
before anything is drawn by `World/EffectClockShown.cs`, with the loop as `_EffectLoop`. In a shader
(`World/Shaders/EffectClock.hlsl`) every rate is made whole over the loop so the wrap is seamless: a sine's by
`EffectTurns`, the flipbook's by `EffectFrames` (whole 64-frame loops), and a noise that moves along time by
`EffectDrift` and tiled along time by `EffectCells` (each noise's hash takes its cells through `EffectTile`). A rate
moves by at most about 1% (`EffectClockTests`). The lint refuses `_Time` in our shaders (`tools/work/rules/unitytime.mjs`);
`dotnet run -c Release --project core/Experiments/E1164 -- --check` measures every term at 24 h and 72 h on the wrapped
clock. A clock hurried while resting hurries the flames too.

## Chance moments (D23, B289)

The few things left to chance are settled on the world's time (`World`, which a save keeps and a load puts back),
never on a frame or a roll out of sight. `ChanceBook` (`Scripts/Chances/ChanceBook.cs`, the core) holds at most one
waiting moment (`ChanceMoment`: its kind, its place, when its sign began) and none is begun within `Gap` (10
minutes) of the last one's start: about six an hour when a sign is on all the while. A moment is undecided for
`Seen` (5 s) at the least; then on each whole `Tick` (5 s) of the world's time it is drawn from the seed, the
kind, the place and the tick (`Seeded.Chance`) against its kind's odds for its sign now (`ChanceRule`: lightning
1 in 6 a minute of glow at the tallest mast, more the stronger; a frayed line 1 in 4 a minute at three quarters
of its strength, none under half; a freak wave 1 in 2 in a great storm, one draw 15 s before its peak (B490); a bite 1 in 3 a twitch, one draw
after 6 s). The sign gone, it passes. Every machine settles it the same at the same tick from the moment's start
alone (`Took`); the save keeps it (`SaveGame.chance`, version 19) and a load draws none of its ticks again
(`Load`). `ChanceTests` in the core. In play the four kinds begin them: lightning on the mast (`MastLightning`,
B290), a chafed line (`LineChafe`, B291), a freak wave (`FreakWaves`, B292) and a bite (`FishingLine`, B293), through
the game's one book (`ChancesInPlay`).

In a session only the host begins moments; a crew member's book follows (`Join` with the host's `ChanceShared` on
joining, `Heard` with it each time it changes, `Leave` when the session ends). Following, `Begin` refuses, so the kinds
can call it on every machine. A moment is taken only if it began after the last one taken (`Newer`: its start plus
`Gap` past the book's quiet), so the host's state heard again, late or twice never draws a settled moment again. Each
machine draws the moment itself from its own sign; the keeper sends its book (`NetWorld.ChanceRpc`: the moment's kind,
place and start and the quiet) whenever it changes and every `ChancesInPlay.ResendEvery` (5 s), so one who joins late
hears it.
