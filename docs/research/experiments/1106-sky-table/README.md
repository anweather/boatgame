# #1106: the sky from a small table

**The question:** would drawing the sky from a small table of its colour (Hillaire's sky-view table: by bearing from
the sun and height above the line, 192 by 108, its rows bunched toward the horizon) look the same as our per-pixel
march of the air (`AirSky` in `SkyCommon.hlsl`, 24 steps, two table reads a step), and cost much less?

**Verdict: take it.** Outside Unity the 192 by 108 table matches the march to within 2.3 of 255 near the line at all
five lights, under the issue's bar of 3. It does about 89 times fewer marches a frame at 1440p. The GPU time is
still to be measured in Unity, but nothing in the look stands in the way.

## What was built

`core/Experiments/E1106/` (run: `dotnet run -c Release --project core/Experiments/E1106 -- <folder>`). It reads only
the core. It fills the table from `Atmosphere.Sky`, the CPU copy of `AirSky`, at the same 24 steps and from an eye 2 m
up. The table's place for a view is Hillaire's: across, the square root of the turn from the sun's bearing (fine near
the sun); down, the square root of the angle from the line, above and below it (fine at the horizon). It is read with
one bilinear lookup. Both pictures are put through the game's gain, `exposure` 14 times the sun's 1.25 times the
light's adapting (`Sky.Air`'s sum) squared, then clamped and turned to sRGB.

The game's tonemap is left out. The low-sun warmth, the sun's disc and the sinking sun all come after `Atmosphere()`,
and the table would change none of them, so they were left out too.

Lights: noon (the sun 75 degrees up at home), golden hour (6 degrees), sunset (0.5), deep dusk (-6) and night (a
full moon 40 degrees up, its light `MoonTint` times `moonBright`).

## What was measured

The largest difference, in 0 to 255 per channel, over the sky above the line (a 360 by 186 grid, plus a 720 by 80
grid of the band from 0 to 5 degrees):

| light | 192x108 bunched: whole sky / 0-5 deg band / within 5 deg of the sun / 99th percentile | 192x108 even rows | 96x54 bunched | 384x216 bunched |
|---|---|---|---|---|
| noon | 4.9 / **0.3** / 1.2 / 1.1 | 62.5 | 11.3 | 1.9 |
| golden hour | 1.1 / **1.1** / 0.1 / 0.4 | 70.1 | 2.6 | 0.5 |
| sunset | 0.9 / **0.6** / 0.2 / 0.4 | 57.0 | 2.0 | 0.4 |
| deep dusk | 2.3 / **2.3** / 0.0 / 0.4 | 46.4 | 2.8 | 2.1 |
| night (moon) | 0.2 / **0.2** / 0.1 / 0.1 | 14.6 | 0.5 | 0.1 |

- **The bunching is what makes it work.** A table of the same size with even rows is 46 to 70 off at the horizon.
  The bunched one is 0.2 to 2.3 off.
- **One flaw:** at noon the worst 4.9 is a thin ring within about 2 degrees of straight up. There the first row of
  the table, about 3 degrees from the top, stands in for the whole cap, and the high sun's glow changes across it.
  It shows as a red row at the top of the noon difference picture. 384 by 216 halves it (1.9). Reading the top row
  as a single value would also fix it.
- **The deep-dusk 2.3** sits exactly on the line, where the sky meets the sea's dip, which the sea covers.
- **The pictures** (march above, table in the middle, difference times 20 below, red over 3; each panel is the
  whole sky from -3 to 90 degrees with the band from 0 to 10 degrees stretched under it):
  `sky-noon.png`, `sky-golden-hour.png`, `sky-sunset.png`, `sky-deep-dusk.png`, `sky-night-moon.png`. At this scale
  the march and the table cannot be told apart. The dusk difference shows only the 1-of-255 steps of rounding.

**Cost**, counted, because there is no GPU here (`measure.txt`). At 2560 by 1440 with half the screen sky, the march
does 1,843,200 marches of 24 steps a frame (88.5 million table reads). The table does 20,736 marches to fill it plus
one read a pixel: 2.8 million reads, 31 times fewer, and 89 times fewer steps of the air's sums. The table's cost
does not grow with the screen.

## The real task (for a Unity builder)

1. A pass that fills a 192 by 108 half-float texture once a frame from `AirSky`'s loop, from the eye's height. It
   could also run only when the sun or the moon has moved, or the eye risen, past a small step, as
   `Sky.Air` already does every half second.
2. In `Sky.shader`'s `Atmosphere()`, read the table with the same bunched place where it now calls `AirSky`, and
   keep `through` (the light let through for the sun's disc) from the transmittance table as today.
3. Make the top row (or a cap of 2 degrees) one value, or use 384 by 216, for the noon ring at the zenith.
4. Prove it: `tools/views/sky.mjs` at the five lights, the march against the table, under 3 of 255 in the horizon
   band. Check that the far haze ring (`SkyOver.hlsl`'s Line pass) and its seam with the sea still agree to 6 of
   255 if the ring is read from the table too. Measure the GPU time of the skybox pass both ways at 1440p with the
   frame debugger or the bench.
