# B43. Timing you can tune: how long a day is, and when storms come

**Size:** M · **Milestone:** M1 · **Needs:** B42 (the one game clock)

## Goal

The user, 2026-11-16: "a way to tune the timing of storms and day/night."
A few numbers in one place set the pace of the world, so it can be tried
at different paces without touching code, and a test can ask for a storm
or for nightfall at a known moment.

## Now

- A day is 48 minutes, fixed in `Sea/Sky.cs` (`dayByClock`, `startHour`
  10).
- Storms come from the weather: lows and highs drifting at a fixed speed
  across a fixed grid (`Sea/WeatherCells.cs`: `SystemSpeed`, `GridAlong`,
  `LowLife`, `StartLow`, ...), all from the seed. For seed 1, where the
  game begins, the wind rises to wind level 3.9 at about minute 32 and the
  first hour has no real storm.
- The only ways to change the pace today: the F5 key hurries the day and
  the weather together; the 9 and 0 keys move the hour; F8 forces a storm
  by hand, outside the weather.

## Build

1. **One file of pace settings** (a ScriptableObject built by the scene
   builder, or a small JSON beside the save; say which and why), read at
   the start and shared by the host with a second player:
   - the length of a day, in minutes;
   - the hour the world begins at;
   - the weather's pace: how fast the weather runs against the game clock
     (1 as now; 2 brings every front and storm twice as soon and makes it
     pass twice as fast);
   - the weather's start: how far into the seed's weather the world
     begins (so a world can begin an hour before a storm, or in one).
2. The day and the weather read those through the one clock (B42): the
   weather's time is the clock's time times the pace plus the start.
   **Nothing random** (D2): the same settings and seed give the same
   weather.
3. **Asking the weather:** a function and a tool, `tools/weather.sh`, that
   prints for a place the next hours of weather in plain words and
   numbers: when the wind passes each wind level, when each storm arrives
   and leaves, when night falls. It reads the settings.
4. **For tests:** a way to begin the world at "ten minutes before the next
   storm reaches here", through the weather's start, in place of forcing a
   storm by hand where a test wants the real thing.
5. The four numbers on the debug panel (F2), changeable in play by the
   host.

## Done when

- With the day set to 10 minutes, the sun's height by script goes through
  a whole day in 600 s of game time (within 2 s), and the village's fire
  is lit and put out at the hours it was.
- With the weather's pace at 2, the wind at the first crossing's middle
  reaches wind level 3.9 at half the game time it did (within 20 s), and
  `tools/weather.sh` prints the same.
- With the weather's start set by "ten minutes before the next storm
  here", a storm (`storm` over 0.5 overhead) arrives at 600 s of game time
  within 30 s.
- The default settings change nothing: `tools/tour.sh repeat 2` gives the
  lines it gave before this task.
- Two players: the joiner's hour and wind are the host's with a day of 10
  minutes and a pace of 2 (`tools/net.sh`, a new mode or the report line).
- A save keeps the settings it was made with.
- The always-checks of `docs/backlog/README.md`.

## Not in this task

- Choosing the numbers the game ships with: the user's, by playing.
- Changing what a storm is, how strong, or how it looks (B07).
- The starting wind (B35): it still holds whatever the weather does.

## Notes

- Hurrying the weather also hurries the sea's memory of the wind (D12)
  unless the sea's memory keeps to the game clock. Say which was chosen:
  the waves should not build twice as fast in a played game just because
  the fronts come twice as often.
