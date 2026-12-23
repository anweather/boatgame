# #1126: stars to steer by

**The question:** does the seed's star scatter already give a crew a few bright, recognisable stars rising and setting
all round the horizon, so that one seen low through a gap in the cloud tells which way the boat faces? Or does the
sky need seeded figures placed for it?

**Verdict: take it (placed figures), with the low sky's look still to be checked in Unity.** The scatter fails at
every seed and at every place.

- Its 17 brightest scattered stars are all within 25% of each other in brightness.
- Only 6 to 8 of the brightest 20 can be told apart at all: the pole star and its pointers, and 3 to 5 amber stars.
- Of those, only 2 to 4 rise or set while it is dark at home.

Six placed figures are not enough. About sixteen come close: every quarter has a low star for 69 to 100% of the night
at home, but the widest gap on the horizon is still 54 to 64 degrees, against the issue's 45.

## What was built

`core/Experiments/E1126/` (run: `dotnet run -c Release --project core/Experiments/E1126 -- <folder>`). It reads only
the core:

- the stars from `NightStars.All(seed)`: the scatter, the pole star and its three pointers;
- the turn of the sky from `NightStars.ToWorld` at home (15 degrees), the ice wall (60) and the sand coast (0);
- the dark hours from `Sky.SunDirection` and the sky's own night factor: the stars at half strength or more, which
  at home is 18.48 h to 5.53 h, 11 hours.

Each star's colour is read back from its place in its cell, which gives the same tint `Sky.shader` draws. No new
hash was written.

**Recognisable,** fixed before the run, for the 20 brightest:

- **stands out:** 1.5 times brighter than anything else within 10 degrees;
- **told apart** (a stricter test: can you say *which* star it is): amber (tint 0.8 or more toward the warm end), or
  a pair (a neighbour within 2 degrees with 0.3 of its light), or the pole star's figure.

**Passes** if every quarter of the horizon has a recognisable star 3 to 20 degrees up for more than half the dark
hours, and no stretch of the horizon wider than 45 degrees has a recognisable star rising or setting in the dark.
The pole star counts as a mark at north while it is low. The 3 degrees is there because `Sky.shader` dims a star
near the line (by `saturate(d.y * 6 + 0.1)`, 0.41 at 3 degrees).

**Placed figures**, to see what fixing it would take:

- 6, 12 or 16 bright stars (as bright as the brightest scattered star);
- half of what is left (after the southern ones) rise in the east while it is dark, and half set in the west, their
  times spread evenly over the night;
- one in six skims the south (declination -55);
- declinations spread over plus and minus 40 degrees;
- each figure's time (plus or minus a quarter hour) and declination (plus or minus 5 degrees) comes from
  `Seeded.Stars`;
- one in three is amber.

## What was measured (`measure.txt`)

**The scatter's brightest 20**, at three seeds:

- The pole star is the brightest (shine 5.91), then the scattered stars from 4.08 to 5.07 and the pointers (4.73,
  4.39).
- Most of them (17 to 19) do stand out in their own patch of sky, since the bright sheet has one star in a cell
  about 8 degrees across. But they are all nearly the same brightness, so a lone one cannot be named by its
  light.
- None has a close pair: no neighbour within 2 degrees has even a third of its light. The nearest of a tenth of its
  light or more is 0.6 to 9.8 degrees off.
- 4 to 6 are amber.
- The sky turns the same every night (W21), so a star that rises at noon is never seen rising. Of the 20, 13 to 16
  rise or set in the dark at home (each only one of the two), and of the ones that can be told apart, 2 to 4.

**Home (15 degrees),** the share of the dark hours with a star 3 to 20 degrees up, by quarter, and the widest gap:

| seed | the scatter, stands out | the scatter, told apart only | + 6 figures | + 12 figures | + 16 figures |
|---|---|---|---|---|---|
| 1 | N 100, E 56, S 40, W 22; gap 94 | N 100, E 0, S 40, W 0; gap 203 | N 100, E 24, S 100, W 25; gap 74 | N 100, E 60, S 100, W 50; gap 69 | N 100, E 81, S 100, W 69; gap 55 |
| 2 | N 100, E 45, S 95, W 27; gap 63 | N 100, E 19, S 57, W 0; gap 183 | N 100, E 42, S 100, W 24; gap 64 | N 100, E 69, S 100, W 58; gap 64 | N 100, E 87, S 100, W 79; gap 64 |
| 3 | N 100, E 42, S 53, W 13; gap 82 | N 100, E 23, S 14, W 0; gap 193 | N 100, E 45, S 100, W 24; gap 68 | N 100, E 69, S 100, W 60; gap 61 | N 100, E 82, S 100, W 82; gap 54 |

- **North** is the pole star, 15 degrees up at home, all night (H03 did that).
- **South:** one figure skimming the south covers it all night.
- **East and west** are the hard part. A star is 3 to 20 degrees up for only about 1.2 hours after it rises or
  before it sets, and the ones that rise at night set by day. So covering one quarter for most of an 11-hour night
  takes about five figures rising in turn, and the other quarter takes five more.
- **The ice wall and the sand coast fail even with 16 figures** (gaps 65 to 95 and 55 to 70 degrees). At the wall
  most stars never set or never rise. At the coast the pole star is on the line, so the north quarter falls to 0 to
  80%.

**Pictures:**

- `stars-horizon-seed1.png`: where the brightest 20 rise (above the line) and set (below) by bearing, at the three
  places. Bright marks fall in the dark and dim ones in daylight. Green marks are stars that can be told apart. At
  home the green ones that fall in the dark are few and bunched.
- `stars-low-sky-seed1.png`: the four quarters at midnight from 0 to 30 degrees up, drawn from the stars' places and
  shine with the shader's dimming near the line. Stars that can be told apart are circled: the pole star and its
  pointers in the north, one amber star in the south, nothing in the east or the west.
- `stars-low-sky-seed1-6-figures.png`: the same with six figures. At midnight the south's figure shows; the eastern
  and western ones have come and gone.

The cloud the issue asks for in these pictures (broken cloud from `tools/views/sky.mjs`) needs Unity and was not
drawn.

## Built since (#1598)

`StarCompass.Groups(seed)`, sixteen star groups laid by the hour (`core/Tests.Sky/StarCompassTests.cs`). Their sheets,
`star-compass-seed1.png` to `seed3.png`, are drawn by `dotnet run -c Release --project core/Experiments/E1126 -- <folder> compass`:
where each rises and sets round home's horizon, and the four quarters at midnight.

## The real task

1. **A star compass in the seed:** a plan in plain C# beside `NightStars` (`NightStars.Figures(seed)`) of about 14 to
   16 figures, each one told apart by its shape (a tight cluster of five or six, a bright pair, a line of three) or
   its colour (red or amber). They are placed by hour, not at random, so that one rises in the east and another sets
   in the west about every two hours of the dark, with one or two skimming the south and the pole star in the north.
   Each figure's time and declination are nudged by `Seeded`, so seeds differ. `StarField.hlsl` draws them as it
   draws the pointers. The world turns the same every night (W21), so the figures' houses never shift, and the
   compass can be fitted to the night exactly.
2. **The far latitudes need their own:** at the ice wall the pole is 60 degrees up and most stars never set, and at
   the sand coast the pole star sits on the line. Either more figures, or the issue's bar is kept for home's waters
   only. That is a design call for the user (D15).
3. **In Unity:** check that a figure 3 to 10 degrees up shows through haze and under the moon. The shader's dimming
   near the line (0.41 at 3 degrees) and the haze may hide exactly the stars that matter. Then the issue's play test:
   after a night of steering by them, a player shown one low quarter says which way it faces.
