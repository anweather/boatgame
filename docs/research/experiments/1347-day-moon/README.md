# #1347: is our moon seen when the real one is?

**The question:** is our moon seen by day and in the dusk, a pale half moon in the afternoon and a thin crescent low in the
west after sunset with earthshine on its dark part, or does its dim day light leave it only a night thing?

**Verdict: the day moon, don't change it; the crescent at dusk, take a small fix.** By the issue's own test:

- **"The day moon is plain but pale": yes, already.** The half moon at 15:00 stands 99 steps of 255 over the sky.
- **"The crescent shows its ash-grey rest": not at dusk.** At 18:15 its dark part is 1 step over the sky, which nobody
  sees. An hour later in the dark it is 14, faint but there.

## What was measured (`numbers.md`)

The moon is over the line in 50% of the month's daylight. Our month is 8 days, so the thin evening crescent comes on
**one evening in eight**, always 34 degrees from the sun and 9% lit. It sets at about 20:30.

| moment | lit part, today | dark part, today | lit part, trial | dark part, trial |
|---|---|---|---|---|
| half moon, 15:00 | 99 | 3 | same | same |
| crescent, 18:00, sunset | 42 | 1 | 48 | 2 |
| crescent, 18:15, sun 4 down | 34 | 1 | 59 | 7 |
| crescent, 18:30, sun 7 down | 135 | 9 | 159 | 38 |
| crescent, 19:00, sun 15 down | 176 | 14 | 161 | 37 |
| crescent, 20:00, moon 7 up | 180 | 13 | 122 | 23 |

The trial does three things:

- the moon's light starts rising at sunset instead of with the stars;
- the earth's light grows as the crescent thins, and only from dusk on;
- the air reddens and dims the moon low down. Today it stays white right to the line.

![Today wide, today close, the trial close: half moon at 15:00, crescent at 18:15 and at 19:15](moon.jpg)

These are the game's own sky shader, drawn without Unity, in clear air. The close views are 12 degrees tall. In the
wide ones, a player's own view, the crescent is small, and at 18:15 it is easily missed even in the trial.

## What it would cost

Small: one line in `Sky.NightSky` for the light's rise, and four in `Body` (`Sky.shader`), written out in
`core/Experiments/SkyTrial/moon-trial.hlsl`. It touches only the moon's own pixels. The sea's and land's moonlight is
another number and stays as it is.

## What a builder with Unity must still do

1. Build it behind a switch and take the three views in the build. The glow is not in these pictures and may spread a
   crescent this bright.
2. Set them beside photographs of an evening crescent with earthshine. That was not done here.
3. Look at the moon's reflection at dusk, and at the moon through thin cloud. Neither was looked at.

## Running it

`dotnet run -c Release --project core/Experiments/E1347 -- <folder> [folder for scenes]`, a few seconds.
Pictures: see "Drawing the pictures" in `../1289-veil-halo/README.md`.
