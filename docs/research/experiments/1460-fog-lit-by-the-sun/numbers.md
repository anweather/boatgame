# #1460: a fog lit from the sun's side, the numbers

## Today: the fog's own colour at the horizon, toward the sun against away from it

The sky just over the line mixed to the fog's grey as `SkyOver.hlsl` mixes it, in a clear sky; and the sun's own disc against the grey round it.

| fog's look | depth | sun 10 degrees up | 30 | 60 | the disc over the grey, 10 | 30 | 60 |
|---|---|---|---|---|---|---|---|
| the haze before it, 0.2 | 0.02 | 1.98x | 1.13x | 1.02x | +1017% | +1562% | +1993% |
| 0.3 | 0.08 | 1.05x | 1.01x | 1.00x | +732% | +1394% | +1866% |
| 0.4 | 0.19 | 1.00x | 1.00x | 1.00x | +387% | +1116% | +1641% |
| 0.5 | 0.38 | 1.00x | 1.00x | 1.00x | +135% | +774% | +1329% |
| the thickest, 1 | 3.00 | 1.00x | 1.00x | 1.00x | +0% | +4% | +64% |

## The issue's rule at the thickest

The mixed phase (0.85 of g 0.7, 0.15 of g -0.3) with its strength taken as `SunThroughFog`, `exp(-3 / sin(sun's height))`.

| sun | the sun's light left | toward against away |
|---|---|---|
| 10 | 0.0000000 | 1.000x |
| 30 | 0.0024788 | 1.008x |
| 60 | 0.0313011 | 1.027x |

## A real fog: droplets that scatter forward (g 0.85), a dark sea under it, light followed through every scattering

Brightness at 2 degrees up on each bearing off the sun, over the mean; 80000 paths a bearing and side. Depth 3 is the game's own depth of fog over the eye; 7.5 is a fog you see 40 m in, 100 m deep. "Pointed within": how far off the sun, in degrees, a player could point and still be looking at fog no more than 5% (10%) dimmer than its brightest.

| depth | sun | 0 | 30 | 60 | 90 | 120 | 150 | 180 | toward against away | pointed within, 5% | 10% | best fit g, strength (rms off) | strength with g 0.7 (rms off) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 3.0 | 10 | 1.70 | 1.53 | 1.15 | 0.88 | 0.70 | 0.61 | 0.57 | 3.01x | 18 | 26 | 0.20, 1.36 (0.08) | 0.18 (0.25) |
| 3.0 | 30 | 2.00 | 1.66 | 1.14 | 0.80 | 0.62 | 0.53 | 0.50 | 4.01x | 16 | 24 | 0.25, 1.53 (0.05) | 0.48 (0.20) |
| 3.0 | 60 | 1.55 | 1.42 | 1.16 | 0.91 | 0.75 | 0.67 | 0.64 | 2.45x | 23 | 34 | 0.25, 1.79 (0.01) | 1.02 (0.08) |
| 7.5 | 10 | 1.10 | 1.13 | 1.03 | 0.96 | 0.91 | 0.94 | 0.96 | 1.15x | 36 | 57 | 0.15, 0.42 (0.02) | 0.03 (0.06) |
| 7.5 | 30 | 1.17 | 1.13 | 1.07 | 1.00 | 0.91 | 0.87 | 0.88 | 1.33x | 32 | 49 | 0.20, 0.42 (0.03) | 0.09 (0.07) |
| 7.5 | 60 | 1.14 | 1.14 | 1.07 | 0.99 | 0.92 | 0.88 | 0.88 | 1.29x | 40 | 61 | 0.15, 1.04 (0.02) | 0.31 (0.04) |

The same at 25 degrees up, where a player looks up into it:

| depth | sun | toward against away |
|---|---|---|
| 3.0 | 10 | 5.47x |
| 3.0 | 30 | 8.73x |
| 3.0 | 60 | 3.63x |
| 7.5 | 10 | 1.46x |
| 7.5 | 30 | 1.51x |
| 7.5 | 60 | 1.56x |

## Where the sun stands while a fog lies at home

Seeds 1 to 3, 40 days each, 54 fogs, the share of the time in them:

| sun's height, degrees | share of the fogs' time |
|---|---|
| under the line | 7% |
| 0 to 5 | 3% |
| 5 to 20 | 15% |
| 20 to 45 | 28% |
| over 45 | 47% |

