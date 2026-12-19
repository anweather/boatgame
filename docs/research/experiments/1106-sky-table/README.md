# #1106: the sky from a small table

**The question:** would drawing the sky from a small table of its colour (Hillaire's sky-view table: by bearing from
the sun and height above the line, 192 by 108, its rows bunched toward the horizon) look the same as our per-pixel
march of the air (`AirSky` in `SkyCommon.hlsl`, 24 steps, two table reads a step), and cost much less?

**Verdict: take it.** Outside Unity the 192 by 108 table matches the march to within 2.3 of 255 near the line at all
five lights, under the issue's bar of 3. In the game (the Unity half, below) it holds the same bar in nine views from
noon to night, and it adds 4 to 8 per cent to the frame rate at 1440p, about 0.3 ms a frame. The next step is the
real task: the table on by default, the march kept only to fill it.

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

## The Unity half (the PC builder, 2026-12-16)

**Built**, behind `-sky-table`, the default unchanged (branch `chore/T162-e1106-sky-table`):

- `Scripts/Sky/SkyTable.cs` and `Shaders/SkyTable.shader`: a 192 by 108 half-float table, filled once a frame in
  `Sky.Update` (the cost line `Sky.Table`) from the main camera's height. The fill runs `AirSkyAt`, the march's own
  loop, for the table's views (`SkyTableView`, Hillaire's place: across the square root of the turn from the sun's
  bearing, down bunched at the line). Its quad ignores the camera's matrices, and each texel's place comes from its
  pixel, so it fills the whole table on every graphics API.
- `SkyCommon.hlsl`: `AirSky` split into `AirSkyAt(r, ...)`, and `AirSkyOrTable`, which `Atmosphere()` now calls.
  With the table on, the colour is one bilinear read (`SkyTablePlace`) and `through`, the light let through for the
  sun's disc, still comes from the transmittance table. The sky, the clouds' pass and the far line's pass all call
  `Atmosphere()`, so all three read the table, and the seam at the line stays matched.
- `Sky.skyTable` holds the shader so a build keeps it (`Editor/SkyPart.cs`).
- Views: `tools/views/far/e1106-sky-views.txt`, nine views, clear sky, at 15.5 (toward the sun, straight up, away),
  17.3, 17.9, 18.4 and 23.

**The look** (`unity-march-table-difference.jpg`: the march left, the table in the middle, the difference times 10
right). The two can't be told apart. Per view, 1.5 to 12 per cent of pixels differ at all, by a level of 255 at
the 99th percentile. The 95th percentile of every row of the picture is at most 3 (golden hour, at the line) and
2 or less everywhere else. The few large single pixels sit on the clouds' edges and in the sun's glitter on the sea,
which move between any two runs, not on the sky. The noon ring at the zenith that the table outside Unity showed is
not visible in the game, so neither the top row as one value nor a larger table is needed.

**The cost** (`tools/measure/bench.mjs` at 2560 by 1440, two rounds each way, taken alternately, fps):

| view | march | table | gain |
|---|---|---|---|
| fair-sea | 257, 254 | 275, 277 | +8% |
| swell-sea | 267, 266 | 288, 288 | +8% |
| sunset | 206, 203 | 215, 216 | +5% |
| glass | 277, 276 | 299, 291 | +7% |

That is 0.2 to 0.3 ms a frame. Filling the table costs about the same at any screen size, and the march's cost grows
with the screen, so the gain is larger on a bigger screen and smaller on a smaller one.

**Not done here:** turning it on by default (done since, X47, below),
and filling only when the sun, the moon or the eye has moved past a small step, which would save the fill too.

## The default (X47, the PC builder, 2026-12-16)

The table is the default; `-sky-march` (`SkyTable.MarchFlag`) marches the air for every pixel as before, for comparison.

**The look**, at the lights and heights the issue named (`tools/views/far/x47-sky-table-views.txt`: dawn, dusk, two
storms, night, and 500 m and 3,000 m at noon, sunset, dawn and night, clouds held off but in the storms), the sky above
the horizon in the table's take against the march's, with a second march take as the noise between two runs: the 95th
percentile 0 to 2 of 255 (the march against itself 0 to 1), the 99th 0 to 4 (0 to 6). The largest single pixels are
stars and the storm's clouds, which differ between two marches as much. Every row of sky differs by under 0.3 of a
level on average, from 3,000 m too, where the sky below the level line down to the horizon's dip reads the level
row: no banding. **The sun:** a sunset run 1,200 times as fast for a second (`x47-sky-run-views.txt`), night to day,
the table's frames against the march's frame by frame: the sky away from the clouds is the same in every frame, so
the table, filled in the same `Sky.Update` that moves the sun, does not lag it. **The horizon set** (118 views, table
against march): 205 of 208 pictures within their limits; the three that moved are a near crest's foam at dawn and the
light's shafts under the sea, which differ between any two takes. The horizon rules read the same both ways.
**The golden views:** none moved against develop's own take, so none is re-taken.

**The cost**, `tools/measure/bench.mjs` at 2560 by 1440, three rounds each way, the median of each, fps:

| view | march | table | gain |
|---|---|---|---|
| aboard-fair | 226 | 224 | -0.8% |
| fair-sea | 268 | 290 | +8.2% |
| deck | 291 | 315 | +8.0% |
| storm-far | 248 | 263 | +6.2% |
| storm-near | 321 | 357 | +11.4% |
| swell-sea | 236 | 249 | +5.9% |
| sunset | 203 | 213 | +4.8% |
| island | 229 | 243 | +6.1% |
| island-ashore | 215 | 220 | +2.3% |
| hurricane | 217 | 223 | +2.9% |
| looking-down | 324 | 326 | +0.6% |
| sea-from-250 | 287 | 303 | +5.6% |
| sea-from-500 | 372 | 382 | +2.7% |
| wreck-beach | 205 | 217 | +5.5% |
| village-night | 211 | 212 | +0.3% |
| dock-night | 202 | 205 | +1.5% |
| reef-under | 332 | 332 | -0.2% |
| the-storm | 287 | 308 | +7.3% |
| surf | 244 | 256 | +4.6% |
| flax | 275 | 279 | +1.4% |
| glass | 283 | 307 | +8.3% |
| glass-night | 279 | 304 | +9.0% |
| torch-night | 209 | 209 | +0.0% |
| fog-sea | 280 | 302 | +7.8% |
| fog-island | 228 | 242 | +5.7% |
| fog-night | 229 | 228 | -0.6% |
| forest-under | 194 | 194 | -0.1% |
| cliff-storm | 212 | 218 | +3.0% |
| forest-sea | 246 | 260 | +5.9% |
| falls-pool | 173 | 173 | -0.1% |
| falls-sea | 238 | 251 | +5.3% |
| shrine | 215 | 215 | +0.0% |
| ridge-flank | 146 | 146 | +0.4% |
| ridge-top | 148 | 152 | +2.8% |
| castles | 206 | 216 | +5.2% |
| seam-sea | 313 | 339 | +8.4% |
| seam-off | 317 | 345 | +8.9% |
| village-weather | 188 | 196 | +4.1% |
| under-way | 284 | 304 | +7.0% |

median gain +4.8%, range -0.8% to +11.4%

The gain is where the sky fills the picture (the open sea, the storm, the fog, glass water); under the trees, ashore
at night and under the sea it is none, as the sky there is small or hidden.
