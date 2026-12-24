# #1672: an island seen from afar has its own shape

The build's own measurements, by `core/Experiments/E1274` (`own-cost`, `own-wanted`, `own-cities`, `approach`, `white`,
`sights`). All on a four-core cloud machine, in plain .NET, not in Unity. Its times are for comparing, not a budget.

## What it costs (`cost.md`, `cities.md`)

35 islands, five of each size, one thread. The middle one, and the worst tenth:

| | ms | triangles | moves at 12 km, pixels |
|---|---|---|---|
| the stand-in (today) | 35 / 64 | 8,434 / 18,874 | 0.8 / 6.0 |
| own shape, 48 points | 47 / 111 | | 0.5 / 1.0 |
| own shape, 64 points | 50 / 115 | 1,374 / 2,632 | 0.3 / 0.8 |
| own shape, 96 points | 45 / 120 | about 2.25 times the 64's | 0.3 / 0.5 |
| the coarse island, 160 points | 72 / 146 | 8,080 / 16,524 | |

- **96 was taken, not the 64 the issue asked for.** It costs the same, for most of the time is the recipe and the palms, and
  at 64 a bird mountain moved 2.3 pixels at 12 km.
- The dearest is a vast palm isle, about 0.7 s: its palms are placed one by one. The coarse island pays the same today.
- A great city's island is made without its city (0.1 to 0.2 s, not 2 to 6 s). It is 0.25 to 0.75 of a pixel off the settled
  one at 12 km on four of the five cities, 1.5 on Fan.

## How many (`wanted.md`)

Within 25 km at a start: 8 to 15 islands on seeds 1 to 5. By how high they stand: 9 to 21 wanted, 4 to 16 of them past
12 km. At 20 knots 6 to 16 new ones an hour. The most in one place is about 110, in an archipelago.

## The outline (`approach-forty.md`)

Forty islands of seed 1, 30 km to 5 km every 500 m, eight sides: the outline moves at most 1 pixel but by growing on 39, and
1.25 on one bird mountain. With the stand-in it moved 1.5 to 12. `approach-*.png`: the stand-in's way left, the own shape
right, from 20, 16, 14, 12.5, 11.5, 8 and 5 km, three times the size.

Picked out among four, no marks, 300 islands, medium and larger, same side: from 14 km 46% where the stand-in is 36%.

## White islands (`white-before.png`, `white.png`)

Salt pans, risen reef, whalefall and ice skerry (the bird mountain, fourth, is dark enough) from 10, 7, 5, 3.5 and 2.5 km.
The lowest 4 m are under the horizon from 7 km, so a dark waterline alone would not be seen: the dark climbs a few metres and
lies in patches on top. Salt scrub, weathered black coral, black wrack, bare rock. It is on the far shape only.

## Smoke and birds (`sights-*.png`)

From 25, 20, 15, 10, 6 and 3.5 km; noon, a low sun, night. Off, behind `-far-sights`. Where smoke stands and how tall is
#1671's rule alone (`LandSigns`, `MadeIslands.SmokeOf`): a village's to 260 m, a city's to 450, a burning cone's 900 m over
its top, moved to the nearest land when the island's middle is water. The birds are this task's own: #1671 left them out, for
the game's birds do not fly out far enough to lead a crew. These only turn over their mountain.

Who lives on an island is known only once its sites are laid (0.05 to 2 s, on the worker, and kept for when it is made whole).
That is done early only with `-far-sights` on.

## Memory

The long sail past the gorge island (`MadeIslandsMemoryTests`) holds 65 MB at its start where it held 47: about 45 own
shapes at some 0.3 to 0.4 MB. That test fails, and failed before this work too (57.3 MB at its end against 54.1 allowed;
now 76.6 against 73.1): whole islands are still held behind the ship.

Joined to `develop` (2026-12-23) that test passes: a whole island is let go past 6.5 km in place of 8, though needed only within 5.
