# The sky (`Boat.Sky`)

The sky and the weather (R19): the weather's plans and here-and-now, the storms, the calms, the pace, the fog and its wall,
lightning, the sky's drawing, the clouds, the day and the night, the far swell's sums (`Swells`). It is not the sea's
surface or the air's sums (it writes the air's inputs, `Boat.Air` sums them).

- **Faces:** `SkyFaces`: the sea's level, filled by the game (`Play/SeaFacesFilled.cs`). **Handed (R27):** what uses the sky
  holds its face, `ISky` (the seed, the hour and its shift, the latitude, whether it drives the sea, the weather here and at a
  place, the storms, the first breeze, the gusts, `ShiftHour`), in a field set at start, `theSky = SkyInScene.Handed`, never
  `Sky.Instance`: `SkyInScene` is the one place that names it (internal to the module; the lint's `handed` rule). `InScene`
  is the drawn `Sky`, null with none, for what sets it (the hour by hand, `driveSea`, `force`, `held`) or needs more.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Air`, `Boat.Far`; URP and the render pipelines' core.
- **Shaders:** `Shaders/`: `Sky.shader`, `SkyCommon.hlsl`, `SkyOver.hlsl`, `StarField.hlsl` (the sea includes it), `CloudPass.shader`
  (the clouds' own render pass, `CloudFeature`), `FogWall.shader`, `Bolt.shader`, `SkyAmbient.compute`. **Tests:**
  `core/Tests.Sky/` (15 files: the weather here and now, the storms' sight and swell, the winds, the clouds' noise), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Sky.Tests` (R26): `ForestCapTests`, `BreezeTests`, `CalmTests`, `FogTests`, `GreatStormTests`, `HomeWindTests`, `NightSkyTests`, `StormTests`, `WeatherKindTests`, `WeatherMapBlendTests`, `WeatherTests`, `WorldWrapTests`, `StormPassTests`, `FogLookTests`, `PaceTests` (`WeatherTables` and `StormPasses` from the tests' kit, `Boat.TestKit`); the long ones by `picked.mjs --long`.
- **Scene part:** `Editor/SkyPart.cs` (the sun, the sky, lightning, the skybox, the fog) and `Editor/CloudsPart.cs`, in the Editor's
  `Boat.Parts` by `Editor/Boat.Parts.asmref`.
- **Prove a change:** `picked.mjs --run` (`--long` for the weather's sums), the lint, `node tools/make/compile.mjs build`, the
  quick scripted run (its hash), the golden views and the horizon set's guards; `tools/views/sky.mjs` for the sky alone.
- **Gotchas:** tell the time by `GameClock`; the weather is the seed's, never a roll (D2); the sky may not name the sea, only
  `SkyFaces`; `Sky.shader` and `CloudPass.shader` are reimported by path in `tools/views/sky.mjs`.
- **Doc:** `../../../../docs/weather-and-storms.md`, `../../../../docs/sky-and-light.md`.
