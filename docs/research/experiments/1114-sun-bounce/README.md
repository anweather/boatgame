# #1114: sunlight thrown back off the ground and the sea

**The question:** would sunlight thrown back off the ground and the sea, added to the light in shade, make the shade
under eaves, a hull's underside and a sail's lee read right, where now shade is lit by the sky alone?

**Verdict: dropped. The bounce barely shows, because our village stands on grass and the sea gives back almost nothing.**

1. **Under a hut's eaves from the ground outside its door:** at noon the picture is 2% brighter (5 m out) and 0.2% (7 m out). At 16 h and under a grey sky there is no change.
2. **Inside the hut** (lit by the indoor light): 2 to 4% at noon, nothing at 16 h. **Under the raft's sail at sea:** 0.3%, as the sea's 0.06 albedo predicts.
3. **Only white sand** (0.4) would give a bounce worth seeing, and no hut or boat stands on it. Ghost of Tsushima's "dramatic difference" was on bright ground.

The sheets:
- `sheet-eaves.jpg`: the eaves from outside (views `views-eaves.txt`);
- `sheet-inside.jpg`: the first take (views `views.txt`), inside the hut and under the sail.

Mac, 2026-12-22. The code is not in the game. It stays on the branch `experiment/1114-sun-bounce` (a3976d56f), pushed: `SunBounce` in the core with 7 tests, and the lobe added in `SkyAmbient` behind `-sun-bounce`. Take it up again if a white-sand beach gets buildings or beached boats.

## What was built

It is behind `-sun-bounce`, off by default. Off, nothing new runs and the ambient is the same numbers as before (the
band scales are now read from `SunBounce.BandScale`, the same nine values).

- `unity/Assets/Boat/Scripts/Sky/SunBounce.cs`, plain C# in the core (`core/World/World.csproj`):
  - **The albedo under the eye**, by the ground's height there: below the sea's level (or no island) the sea, 0.06;
    up to 0.5 m wet sand, 0.2; up to 2.5 m dry coral sand, 0.4; above that grass, 0.15. The height is the island
    plan's (`Islands.HeightAt`, handed to `SunBounce.GroundHeight` by `Islands` when the switch is on). This is a
    stand-in for the ground's own kind, which no module the sky can reach says.
  - **The thrown light:** the sun's light after the cloud shadow (`RenderSettings.sun`'s colour and intensity, as
    `Sky` sets them) times the sine of the sun's true height times the albedo; nothing with the sun down, so nothing
    at night, when the light follows the moon.
  - **The lobe:** the sun's true direction (`Sky.SunDirection` at the sky's hour and latitude) mirrored in
    the ground, so it points up from below, projected as a directional light into L2 spherical harmonics in Unity's
    order and scale, the same as `SkyAmbient`'s sky lobe (a face turned to it gets the thrown light times 1.06).
- `unity/Assets/Boat/Scripts/Sky/SkyAmbient.cs`: each time the sky's harmonics are read back (about every 2 s), the
  lobe is added before the fire's dimming. The wall plane of Ghost of Tsushima is left out.

## Measured outside Unity

`unity/Assets/Boat/Scripts/Sky/Tests/SunBounceTests.cs`, 7 tests (`dotnet test core/Tests.Sky --filter SunBounce`):
zero with the sun down, at night and with no sun light (a storm); lights from below; a face turned to the mirror gets
1.0625 of the thrown light; proportional to the albedo; the albedo picked by height.

For a noon sun (height 0.97) of luminance 2.9, a face turned straight down gets (luminance):

| under the eye | a face turned down | a face turned up |
|---------------|-------------------:|-----------------:|
| sea           | 0.17               |                  |
| grass         | 0.43               |                  |
| wet sand      | 0.57               |                  |
| dry sand      | 1.15               | 0.06             |

That is 0.41 of the sun's light on level ground over dry sand, 0.06 over the sea. At 16:00 (sun height 0.5) a face
turned down over dry sand gets 0.27.

## How to see it

`docs/research/experiments/1114-sun-bounce/views.txt`: a hut on the home beach at noon and at 16:00 (inside its door, up under
its roof, and the huts close from the path), the raft's sail from beneath at sea at noon (should hardly change), and
the hut's door under full overcast (should not change). No place kind beaches a boat on sand, so that view is left out.

    node tools/views/views.mjs docs/research/experiments/1114-sun-bounce/views.txt <folder>/off
    node tools/views/views.mjs docs/research/experiments/1114-sun-bounce/views.txt <folder>/on --game -sun-bounce
