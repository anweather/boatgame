# #1470: the village's smoke rising by its heat against the air's

**The question:** would the village fire's smoke rising by its heat against the air's (flattening under a lid at a calm
clear dawn, tall on a fair afternoon, beaten low before a front) make the smoke a weather sign a crew reads from the
anchorage?

**Verdict: pending the sheet.**

## What was built

- **The rule:** `unity/Assets/Boat/Scripts/Land/SmokeByHeat.cs`, plain C# compiled by the core (`land`, beside
  `VillageLights`), tested in `unity/Assets/Boat/Scripts/Land/Tests/SmokeByHeatTests.cs` (`core/Tests.Land`).
  - **The air** (`SmokeByHeat.From`) is read from the hour, the sky's `WeatherCells.Local` (its `Seen`) and the wind:
    - a dawn share: the hours from 21 h to 7 h, fading by 10 h, times a clear sky, times a calm (wind under 1.5 m/s,
      gone by 5 m/s);
    - a sun share: 13 h to 15.5 h full, from 9 h and to 18.5 h, less under cloud;
    - a front's nearness: the grey veil (`mid`), the high veil at half, the rain sheet, a storm and a storm's spread deck.
      The game has no weather glass yet (#1285 isn't built), so the sky's signs of a front stand in for a falling glass.
  - The air's layers: a lid (45 m at dawn, 900 m on a fair afternoon, 250 m otherwise, 12 m under a front), its jump in
    heat (15 K at dawn or under a front, 1 K otherwise), the heat's lapse below the lid (warming upward at dawn and under a
    front, falling upward on a fair afternoon), the sun's thermals lifting the air under the lid, how fast a puff's heat
    mixes away (more in wind and under a front) and its weight (heavier, damp, under a front).
  - **The puff** (`SmokeByHeat.Puff`) leaves the fire at 3 m/s and 40 K over the air, cools toward the air at its height,
    rises by `9.81 / 290` times its heat over the air's, less its weight and its drag, over the smoke's 30 s. It gives
    nine rising speeds over its life, its top, where it ends, and how much it spreads (by the time it stands still at the
    lid).
- **The drawing:** `Village.Carry` (`Land/VillageFires.cs`). With the switch on, the village fire's and the smokehouse's
  smoke take the puff's speeds as their rise over life (`velocityOverLifetime.y`, an `AnimationCurve` of the nine speeds)
  and grow wider by its spread (`sizeOverLifetime.sizeMultiplier`). The puff is worked out again only when the air
  changes (`SmokeByHeat.Same`, to a twentieth of each share and a metre a second of wind). The burning buildings' smoke,
  the valley's and the ship's keep theirs.
- **The switch:** `-smoke-by-heat`, off by default. Off, the smoke is as before: the same rise (`SmokeRise`,
  `SmokeRising`) and nothing more each frame than one bool read.

## Measured outside Unity (`dotnet test core/Tests.Land --filter SmokeByHeatTests`)

| air | lid | the puff's top | where it ends (30 s) | spread |
|---|---|---|---|---|
| dawn 6.5 h, clear, calm (0.5 m/s) | 45 m | 49 m | 47 m | 1.64 |
| fair 15 h, clear, 3 m/s | 900 m | 112 m | 112 m, still rising | 1.00 |
| 15 h under a front's veil, 8 m/s | 12 m | 14 m | 3 m, sunk back | 1.16 |
| dawn under a front's veil, 6 m/s | 12 m | 13 m | 0 m | 1.14 |
| dawn, grey sky, calm | 250 m | 64 m | 64 m | 1.00 |
| dawn, clear, 7 m/s | 250 m | 38 m | 38 m (its heat mixed away by the wind) | 1.00 |

Today's smoke rises about 33 m in its 30 s (`SmokeRise` 3 m/s along `SmokeRising`), in all weather.

## How to see it

The views are `tools/views/near/e1470-smoke-by-heat-views.txt`: the village from the anchorage, 220 m and 120 m off the
dock's head, at a calm clear dawn (6.8 h), a fair 15 h and 15 h under a front's grey veil.

    node tools/views/views.mjs tools/views/near/e1470-smoke-by-heat-views.txt <folder>/off
    node tools/views/views.mjs tools/views/near/e1470-smoke-by-heat-views.txt <folder>/on --game -smoke-by-heat

The smoke's puffs live 30 s and are prewarmed with the rise at the start; a view should stand long enough (about 30 s)
for the puffs made under the view's weather to fill the plume.

## Open

- The rise is a curve over a puff's life, sampled at nine points and drawn by the particle system, so a sinking puff
  under a front may dip a little below the fire's height before its life ends.
- A front is read from the sky over the eye (`ISky.WeatherHere`), not ahead in time; a front still below the horizon
  doesn't yet lower the smoke.
