# #1178: a slower dusk and dawn

**The question:** would a slower dusk and dawn (the same 20-minute day, its hours spent unevenly) make twilight a moment
a crew notices and uses, with the sea's line and the steering stars both out for a few minutes?

**Verdict: needs Unity to tell (it is a play), but not with the setting as written.** P14 says to go on to the play only
if the slower dusk gives at least a minute with the pole star and the sea's line both plain, and its pictures keep
changing. The third of the speed from 2 degrees up to 12 down gives **47 seconds**, against 16 today. It misses the
minute at every threshold tried (21 to 58 s). A **quarter of the speed from sunset to 9 degrees down** gives **62
seconds** for about the same cost to the day. That is the setting to play. No setting here gives "a few minutes".

## Why the third misses

Our dusk is over sooner than a real one. By these sums the pole star is plain from 3.5 degrees down, and the sea's
line stops being plain at about 8, not 12. So a third of the slowed stretch is spent on a sky already at night.

## What was measured (`numbers.md`)

At home, in seconds of play:

| | today | a third, 2 up to 12 down | a quarter, 0 to 9 down |
|---|---|---|---|
| sunset to 6 degrees down | 21 | 62 | 83 |
| sunset to 12 degrees down | 41 | 124 | 133 |
| pole star and line both plain | 16 | 47 | 62 |
| the raft sails in that (1.7 m/s) | 26 m | 79 m | 105 m |
| the ship sails in that (4.8 m/s) | 74 m | 223 m | 298 m |
| sun over the line, a day | 600 | 525 | 502 |
| the sun's speed the rest of the time | 1 | 1.21 | 1.20 |

- **The pictures keep changing.** On the third the western sky changes by 2 to 22 steps of 255 every 5 s for the first
  90 s, then settles into night.
- **By the ice wall it goes too far.** At latitude 60 dusk is already twice as long. The third would leave 437 s of day
  out of 600, the quarter 397. The slowing should ease off with latitude.
- **Sunset comes at 17:15 by an even clock** (17:01 on the quarter), up to an hour off. If only the sun were moved, as
  the issue suggests, lamps, people and birds would keep the old hours and be wrong by most of an hour at dusk.

![The western sky every 20 s from sunset: today's clock above, the third below](strip.jpg)

The strip is the game's own sky shader, drawn without Unity. No sea is drawn: the part under the line is cropped.

## What it would cost

Small to try, medium to keep.

- `UnevenClockTrial` is a pure function of the hour and the latitude, with its inverse, so nothing is sent or saved.
- Put it in the hour itself (`PaceSettings.HourAt` and `DaysAt`), so the sun, moon, stars, lamps, birds and people agree.
- `TalkSettings.HourAt` works the hour out for itself and must follow.
- Anything that turns an hour into a time needs the inverse: the fog's dawn, the afternoon storms, the weather ahead,
  and the stop at dawn and dusk when passing time.
- `GreenFlash.SinkingPerSecond` assumes an even hour. Uncorrected, its spot would last a third or a quarter of its second.

## What a builder with Unity must still do

1. Build the quarter setting behind a switch, eased with latitude.
2. Check the seconds with the real sea. The line here is an estimate laid to five golden views, moonless and clear.
3. Run P14's two-build play. Whether a crew notices or uses the dusk is not answered here.

A cheaper thing to try beside it: at 6 degrees down our sky already shows its full field of stars (#1177 saw it too).
Bringing the faint ones out later would make dusk read as longer without touching the clock.

## Running it

`dotnet run -c Release --project core/Experiments/E1178 -- <folder> [folder for scenes]`, about 10 s.
Pictures: see "Drawing the pictures" in `../1289-veil-halo/README.md`.
