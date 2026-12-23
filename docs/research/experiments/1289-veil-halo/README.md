# #1289: does the high veil's ring read as a halo?

**The question:** does the ring our high veil draws round the sun and moon read as a halo, the front's warning the
weather line names, and would a red inner edge and a darker sky inside it make it one?

**Verdict: take it, with one part the issue did not ask for.**

- **Round the sun, under a veil that covers the sky, today's ring already reads as a halo.** The red edge and darker
  inside make it truer and clearer, most of all against the sky inside it.
- **Round the moon it cannot be seen** (1 to 3 steps of 255). The trial can.
- **In the seed's own weather the ring is hardly ever there.** In 317 looks where the weather line said "a halo round
  the sun", the whole ring was drawn in **none**, and half of it or more in 16%. This is what needs fixing first.

## Why the ring is missing

The shader reads the veil where each line of sight meets it, 9 km up. With the sun 30 degrees up that is about 7 to
67 km away round the ring, and a front's veil is a band about 10 km wide. So a crew under the veil looks out past its
edge: 67% of the ring is missing for want of veil, and 8% is under grey veil. Lighting the ring by the veil overhead
as well gives half a ring or more in 72% of those looks, and a whole one in 18%.

Two more things keep it from being a warning:

- **The line is said under a deck of low cloud in 52% of those looks**, when the sun is hidden (`WeatherHere.Summary`
  asks about the halo before the deck).
- **Looking level, a crew only meets the ring with the sun under about 52 degrees** (60% of those looks).

Near home there is almost no veil at all: none of 360 looks 1.5 km off home named a halo.

## What was measured (`numbers.md`)

The ring's brightest against the sky just inside (19 degrees) and outside (28), in steps of 255, veil at 0.7:

| light | today, inside / outside | trial, inside / outside |
|---|---|---|
| sun 60 up | 15 / 32 | 29 / 28 |
| sun 30 up | 11 / 29 | 25 / 26 |
| sun 10 up | 3 / 16 | 7 / 14 |
| full moon 30 up | 1 / 2 | 9 / 7 |

People who measure real halos count one where the sky at 22 degrees is brighter than at 18.5, a ratio over 1
([Dandini et al. 2019](https://amt.copernicus.org/articles/12/1295/2019/amt-12-1295-2019.pdf)). Today's ring is at 1.16
with the sun at 30 and the veil at 0.7, the trial at 1.31, on our own angles.

**A check on the sums:** `ring.py` measures the same thing in the shader's own pictures. Contrasts agree within about 3 steps
inside and 8 outside. The sums are up to 9 steps brighter overall by day, cause not
found, so trust the contrasts and not the plain brightness.

![Today's ring (left) and the trial (right): sun at 60, 30 and 10 degrees, full moon at 30, veil held at 0.8](before-and-after.jpg)

![A real moment of seed 2's weather, the line naming a halo: today, the trial, the trial lit by the veil overhead](real-weather.jpg)

Both are the game's own sky shader, drawn without Unity.

## What it would cost

Small. All of it is in `Veils` (`SkyCommon.hlsl`); `core/Experiments/SkyTrial/halo-trial.hlsl` is the whole function,
ready to lay over it.

- One more read of the weather map a sky pixel, and a few operations where there is veil. The frame's cost was not measured.
- The ring's light is five times stronger by moonlight, a chosen number and not a physical one.
- Swapping two lines in `WeatherHere.Summary`, and its test, so the halo is not named under a deck.

## What a builder with Unity must still do

1. Put it behind a switch and take the issue's four views in the build, with glow and the cloud pass on.
2. Look at a real front from the raft and the ship as the veil comes over, for a ring that pops or hangs in clear blue
   where no veil is drawn. Lighting it from overhead allows that.
3. Set the pictures beside photographs, and show them cold to a player: do they point at the ring? Neither was done here.
4. Measure the frame.

## Running it

`dotnet run -c Release --project core/Experiments/E1289 -- <folder> [folder for scenes]`, about 12 s.

### Drawing the pictures

The scenes are drawn by the sky bench of #1547, still on its own branch `chore/1547-sky-without-unity` (used at
`16b37fccc`). It needs dxc (Microsoft's release v1.8.2407 was used), spirv-cross, Mesa's lavapipe and the Vulkan headers.

1. Check that branch out in a folder of its own. `draw.mjs` changes its shaders while it runs and puts them back.
2. `node core/Experiments/SkyTrial/draw.mjs <that checkout> <folder of scenes> <folder for pictures>`, about 7 s a picture.

For that branch: its `Inputs/Program.cs` leaves `adapt` out of the sunlight in `_SkyDeep`'s third number, where
`Sky.Apply` has it. It matters only near dusk. The scenes here carry the right number.
