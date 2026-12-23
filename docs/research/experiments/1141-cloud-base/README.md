# #1141: the clouds' base lower in damp air

**The question:** should the heaped clouds' base sit at about 600 m in damp trade-wind air and higher in dry, where now
every cloud's base is at 1500 m? Would a lower base make the tropical sea read nearer and closer to photographs of trade
cumulus?

**Verdict: take the lower base, as one number for everywhere. Don't tie it to the damp.**

- **The base's height, by the issue's own measure:** a base 10 km off stands 8.4 degrees up from the raft's deck today. A
  real one (500 to 700 m) stands 2.7 to 3.9. At 600 m ours would stand at 3.3.
- **Nearer:** to an eye used to real trade cumulus, our cloud 10 km off sits as high as one 4 km off. In the drawn pair the
  600 m sky is lower, fuller toward the horizon and more like a trade-wind sky.
- **From the damp: no.** Our air is damp most of the time (half the time over 0.78), so such a base would sit at 600 m for
  most of play. It says nothing useful either: a storm comes within 15 minutes after a low base 15% of the time, after a
  high one 13%.

No photograph was laid beside the pictures here; the real heights are the published ones in
`docs/design/research_notes/Realistic sky and weather/maritime_weather.md`. That comparison is the builder's first step.

## What was built

`core/Experiments/E1141/` (run: `dotnet run -c Release --project core/Experiments/E1141 --
docs/research/experiments/1141-cloud-base`, about two minutes). It only reads the core.

- **`CloudTrial.cs`:** the fair-weather part of the sky shader's cloud sum (`SkyCommon.hlsl`, `Density`) in C#, from the
  game's own noise tables, with the base a number to try. Storms, rain sheets, island clouds, the thin middle layer and the
  finest detail are left out.
- **`View.cs`:** those clouds marched with the shader's own steps and stride. The light uses plain colours in place of the
  game's air, so judge the shapes and heights here, not the colours.
- **`Damp.cs`:** a base from 600 m (damp 0.75 and up) to 1200 m (0.3 and under) over the seed's own weather: 16 places,
  2 seeds, 10 hours each.

## What was measured

**How high a base stands** (`angles.md`), degrees above the level:

| base | raft's deck, 5 km off | 10 km | 20 km | ship's wheel, 10 km | hilltop (165 m), 10 km |
|---|---|---|---|---|---|
| ours, 1500 m | 16.6 | 8.4 | 4.0 | 8.4 | 7.5 |
| real, 700 m | 7.9 | 3.9 | 1.7 | 3.8 | 2.9 |
| 600 m | 6.8 | 3.3 | 1.4 | 3.3 | 2.3 |
| real, 500 m | 5.6 | 2.7 | 1.1 | 2.7 | 1.8 |

**The heaps' size suits the lower base** (`heaps.md`): in fair air half are under 0.4 km wide and nine tenths under 1.1 km.
One overhead would look 37 degrees wide in place of 15, so they need no resizing.

**The sky and the march** (`views.md`), fair weather from the deck:

| base | cloud, 0 to 5 degrees up | 5 to 15 | 15 to 30 | steps of the march a pixel |
|---|---|---|---|---|
| 1500 m | 17% | 15% | 5% | 68 |
| 600 m | 38% | 32% | 2% | 90 |

That is a third more steps in a fair sky, and a quarter more under a damp one (13 to 16). No pixel ran out of steps.

**The base from the damp** (`damp.md`): two places 3 km apart differ by under 178 m nine times in ten, but by up to 600 m
at worst, which would tilt a heap's flat bottom.

**`sheet-fair.png`** and **`sheet-damp.png`:** 1500 m on the left, 600 m on the right, from the deck and the hilltop, at 10
and 17 h.

![fair weather](sheet-fair.png)

## What it would cost, and what a builder with Unity must do

S in work; about a third more cloud steps in fair weather, so the frame must be measured.

1. **Change it in the scenes too.** `Sky.DefaultCloudBase` alone does nothing: `cloudBase: 1500` is saved in
   `SailingTest.unity` and in the module scenes `BoatWorkbench`, `City`, `Island` and `SeaSky`.
2. Take the pair in the game, fair and damp, from the deck and the hilltop at 10 and 17 h, beside photographs of trade
   cumulus over open sea.
3. Look at what hangs from the same number: the storms' base, deck and rain curtain come down with it (a storm's flat
   base is 500 to 800 m in the tropics, so that should help), and so do the islands' own clouds, which may now touch the
   highest ground.
4. Measure the frame in a fair sky at 1440p; if the third more steps is too dear, 1000 m stands a base 10 km off at
   5.6 degrees.
5. Keep the golden views again, in their own commit: every one with sky in it moves.
