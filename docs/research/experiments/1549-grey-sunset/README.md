# #1549: why our sunset sky goes slate grey

**The question:** with the sun a few degrees up or just set, our sky away from the sun goes slate grey (in the game's
pictures on 2026-12-22, the sun 2 to 3 degrees up, the upper sky about `#353a44`, saturation 0.22) where a real one
keeps a deep blue (film and game references about 0.4 to 0.6). Where in our chain does the blue go?

**Verdict: take it (needs Unity to tell by eye).** The blue goes at one step: **the sun's warm tint on the sky.** The
sky's colour is multiplied by the sun light's colour, `(1, 0.95, 0.86)` in the scene, so blue is cut to 0.71 of red.
At noon the deepening (`SkyDeep`) more than wins it back. With the sun low the air's own light is already only half
as saturated, and the tint takes it the rest of the way to grey: away from the sun, 45 degrees up, from 0.31 to 0.19
at the sun 3 degrees up (39% of the saturation), 0.20 to 0.09 at 1 degree (55%), 0.18 to 0.10 at 0. The smallest
change that keeps the blue: **take the tint off the sky, its brightness kept, as the sun goes from 12 to 3 degrees
up, except toward the sun.** Away from the sun 45 degrees up that gives 0.43 at 3 degrees (today 0.28), 0.28 at 1
degree (today 0.13), and leaves noon exactly as it is (0 of 255 in every look).

## What was built

`core/Experiments/E1549/` (run: `dotnet run -c Release --project core/Experiments/E1549 -- <folder>`; it writes
`numbers.txt`, `steps.png` and `trials.png`, the ones beside this file). It reads only the core and changes nothing.

The chain, each step as the game does it, in fair dry air with no cloud, an eye 2 m up, the scene's sun (colour
`(1, 0.95, 0.86)`, intensity 1.25, `SkyPart`):

1. **air once:** the light scattered once by the gas and the haze, `Atmosphere`'s march split apart (`AirSplit`, a copy
   of `Atmosphere.cs` that keeps the parts; it matches `Atmosphere.Sky` to 3 parts in 10 million).
2. **air:** all the air's light, with the many-times-scattered table, as the sky table holds it (its march, 24 steps;
   #1106 found the table within 2.3 of 255 of it), at noon's gain (`exposure` 14 times 1.25).
3. **brightened:** the view brightened at dusk, `Sky.Air`'s `adapt`, twice (in `_SkyExposure` and in `_SunColor`).
   `Sky.cs` is not in the core's build, so its sum is copied into `Chain.LightFor`.
4. **sun tint:** times the sun light's colour (`_SunColor`, `sunBase.linear`).
5. **deepened:** `SkyDeep.Deepened` (the core's own), against the mean horizon as `Sky.cs` sets `_SkyDeep.z`, faded by
   `SkyDeep.SunShare`.
6. **held:** `UnderWhite`, **ported** from `SkyCommon.hlsl` (no plain code has it).
7. **warmed:** the low sun's warmth toward the sun (`LowSunWarmth` by `nu` to the 4th), **ported** from `Atmosphere()`.
8. **fogged:** a fog bank's greying (`_FogLook.z`), **ported** from `SkyOver.hlsl`. In fair dry air its depth is 0, so
   it changes nothing; it is there to show that.
9. **toned:** the tone curve, **ported** from `ToneCurve.shader` with `ToneCurve.cs`'s numbers (`ToneCurve.cs` is not
   in the core's build), then the screen's sRGB.

The sun at noon (home, 75 degrees up) and at 30, 8, 3, 1, 0, -3 and -6 degrees; looking 5, 20, 45 and 80 degrees up,
toward, across from (90 degrees round) and away from the sun. The saturation is the screen's, (most - least) / most
of the 0 to 255 values, as the issue measured it.

Left out, because no plain code or port of them would be fair: the cirrus and the mid-level veils (`Veils`, from the
weather map), the clouds and the clouds' rays. In fair weather with cirrus about, `Veils` lays a pale streak over the
upper sky, which may be why the issue's picture (0.22) is greyer than this chain's (0.28).

## What was measured

![Each step for every sun, look and height](steps.png)

`steps.png`: a panel a sun; a row a look; the nine steps left to right. The full table is in `numbers.txt`.

**Away from the sun, 45 degrees up** (the screen's colour and saturation after each step; adapt is the dusk's
brightening):

| sun | adapt | air | brightened | sun tint | deepened | held, warmed, fogged, toned |
|---|---|---|---|---|---|---|
| noon | 1.00 | `#557ec0` 0.56 | 0.56 | `#5578a4` **0.48** | `#2b476f` 0.61 | 0.61 |
| +30 | 1.00 | 0.55 | 0.55 | **0.47** | 0.63 | 0.63 |
| +8 | 1.00 | 0.44 | 0.44 | **0.35** | 0.49 | 0.49 |
| +3 | 1.25 | `#49556b` 0.32 | 0.31 | `#5b6471` **0.19** | `#313844` 0.28 | 0.28 |
| +1 | 1.70 | 0.22 | 0.20 | **0.09** | 0.13 | 0.13 |
| 0 | 2.19 | 0.20 | 0.18 | **0.10** | 0.12 | 0.12 |
| -3 | 6.33 | 0.38 | 0.27 | **0.23** | 0.24 | 0.24 |
| -6 | 8.00 | (black) | 0.50 | **0.44** | 0.44 | 0.44 |

The chain at 3 degrees gives `#313844`, close to the issue's `#353a44` in the game.

Step by step:

- **The air's sums** lose about half the saturation between noon and the sun 1 degree up (0.56 to 0.22 on the screen;
  0.83 to 0.39 in the linear light). Away from the sun, 45 up, the light scattered once by the gas is 84% of it, and the
  sunlight reaching that air has come a long way through the low air and is reddened: that part's own saturation falls
  from 0.77 to 0.21. The many-times-scattered light (16 to 20%) stays bluer (0.82 to 0.94). The haze's (Mie) own share
  away from the sun is under 1%. This is the physics, and a real sky does it too; it is not where the blue is lost
  beyond the real one's.
- **The dusk's brightening** scales all three channels alike: 0.01 to 0.02 lost, the rounding of a brighter colour.
- **The sun's tint** is the step that greys it: -0.08 at noon and +30, -0.09 at +8, **-0.12 at +3, -0.11 at +1, -0.08
  at 0**. The same in every look away and across, at every height (across 45 at +3: 0.34 to 0.23; away 80: 0.37 to
  0.26).
- **The deepening** wins back about all of it at noon (to 0.61) and at +8, but only 0.09 at +3 and 0.04 at +1. It works
  on what is darker than the horizon, and with the sun low the upper sky is near the horizon's brightness, so it does
  little. It fades out from 3 degrees up to 6 down.
- **Held, warmed, fogged and toned** change nothing away from or across from the sun: the upper sky at dusk is far
  under the shoulder (0.8) and the curve's knee (0.75), the warmth is only toward the sun, and in fair air there is no
  fog. Toward the sun, near the line, the warmth and the shoulder make the glow orange (0.28 to 0.65 at +3), as meant.

## The changes tried

![Today's chain against each change, by sun](trials.png)

`trials.png`: a row a chain, a column a sun; the swatches are away 80, away 45, away 20, across 45 and toward 20, the
number under them the saturation away 45 up. Each changes one thing from today's (`Trials.cs`):

| chain | +8 | +3 | +1 | 0 | -3 | -6 | noon's largest change (of 255) |
|---|---|---|---|---|---|---|---|
| today | 0.49 | 0.28 | 0.13 | 0.12 | 0.24 | 0.44 | - |
| untinted low: the tint off by `Sky.SunLow` (fully at 0, none above 5.7 degrees) | 0.49 | 0.35 | 0.24 | 0.23 | 0.29 | 0.49 | 0 |
| untinted <12: off fully by 3 degrees up, none above 12 | 0.54 | 0.43 | 0.28 | 0.23 | 0.29 | 0.49 | 0 |
| **<12 not toward: the same, but kept toward the sun** | 0.54 | **0.43** | **0.28** | 0.23 | 0.29 | 0.49 | **0** |
| untinted: the tint off at every sun height | 0.60 | 0.43 | 0.28 | 0.23 | 0.29 | 0.49 | 26 |
| deep held: `SkyDeep` not faded with the sun | 0.49 | 0.28 | 0.14 | 0.13 | 0.30 | 0.75 | 0 |
| <12 not toward and deep held | 0.54 | 0.43 | 0.29 | 0.26 | 0.36 | 0.80 | 0 |
| richer low: `SkyDeep` twice as strong at a low sun | 0.49 | 0.33 | 0.16 | 0.15 | 0.26 | 0.44 | 0 |
| ozone twice as thick | 0.50 | 0.32 | 0.31 | 0.33 | 0.41 | 0.71 | 3.5 |
| no haze in the air | 0.48 | 0.27 | 0.12 | 0.13 | 0.25 | 0.44 | 100 |

**The one to take: "<12 not toward".** The sky's share of the sun light's colour is eased toward a white of the same
brightness (`Lum(_SunColor)` in all three channels) by `(1 - smoothstep(sin 3°, sin 12°, sun.y)) * (1 - saturate(dot(view, sun))²)`:

- **Its numbers, the sun 3 degrees up:** away 45 0.28 to **0.43** (`#313844` to `#2c374d`), away 80 0.40 to **0.53**,
  across 45 0.33 to **0.49**, and toward the sun 20 up kept (0.23 to 0.22, `#8d766c` to `#8d776e`). The sun 1 degree up:
  away 45 0.13 to 0.28, away 80 0.21 to 0.38, across 45 0.17 to 0.34. The sun on the line: 0.12 to 0.23. The sun 8 up:
  0.49 to 0.54. Its brightness is about the same, because the light's brightness is kept.
- **Noon and the sun 30 degrees up are untouched:** the share is 0 above 12 degrees, so every look at noon is the same to
  0.00 of 255.
- Without "not toward" the glow toward a low sun loses its warmth (toward 20 at +3, 0.23 to 0.10); with it, it doesn't.
- Using the low sun's own share (`Sky.SunLow`, none above 5.7 degrees) is a smaller change, but it is only half on at
  3 degrees (0.35).

Not worth it:
- **More deepening** (held on as the sun sets, or richer at a low sun) does little above the line, and after sunset it
  takes the sky near black (away 45 at -6: `#1e1424` to `#08030c`).
- **More ozone** does make the dusk more saturated, but purple, not blue (at 0: `#5d4465`), and it moves noon.
- **No haze** doesn't help (the haze is under 1% of the light away from the sun) and changes noon by 100 of 255.

## For #1113 (the tone curve) and #1177 (the Earth's shadow)

- **#1113:** the tone curve is not where the dusk's blue goes. Below its knee (0.75) it changes nothing, and the sky away
  from a low sun is far under it (0.00 change in every look away and across at every sun). It should stay as it is.
  Whatever curve is tried later should be judged on the sky away from a low sun too, with the tint fixed first, since a
  curve that greys mid tones (URP's Neutral took 12% off the sky's saturation) would grey this sky further.
- **#1177:** the band's mauve, where photographs show blue-grey, comes from two steps. The first is the air's sums
  themselves: at -3 the air's own light is already red over green (`#16101a`), because three-colour ozone takes green
  most and leaves red and blue. The second is the sun's tint, which warms it further. The change above takes the second
  away: at -3, away 45 goes from `#8f6c89` to `#886d9a`, bluer, saturation 0.24 to 0.29.
  The band and the pink over it stay. More ozone makes it more purple, not bluer, so "bluer" would need a fourth colour
  in the sums or a hand-made shift, not thicker ozone.

## What a builder with Unity must still do

1. Put the change behind a switch, off (say `-sky-untinted-low`). In `SkyCommon.hlsl`'s `Atmosphere()`, multiply the
   table's colour by `lerp(_SunColor, dot(_SunColor, Lum).xxx, share)` in place of `_SunColor`, with the share above.
   For `_SkyDeep.z` (`Sky.cs`) take the horizon's brightness the same way (here with the share across, `dot` 0). The far
   haze's ring is drawn with `Atmosphere()` (`SkyOver.hlsl`), so it follows by itself.
2. Picture the sun 8, 3, 1 and 0 degrees up and 3 down, looking away and across, switch off and on, in fair dry air
   with and without cirrus. Measure the upper sky's saturation (aim 0.4 to 0.6 at 2 to 3 degrees), and set them beside
   photographs of a clear sunset sky over the sea.
3. Prove noon unchanged: the noon views' difference, which should be 0 everywhere (under 1 of 255). Check the far haze
   seam (`tools/views/far/sky_haze.py`, 6 of 255), and that `hz-1812-east` still shows the band with pink over it.
4. Look at what takes the sky's light: the reflection probe, and with it the sea and the land, goes a little bluer at a
   low sun. The clouds' light from the sky (`Sky.Air`, `_AmbientTop`) still takes the tinted sun: decide with the
   pictures whether to untint it too (B428 wants the clouds lit by the sky as drawn).
5. Then, the user's choice whether to turn it on.
