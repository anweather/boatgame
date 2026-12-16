# The sky (`Boat.Sky`)

The sky and the weather (R19): the weather's plans and here-and-now, the storms, the calms, the pace, the fog and its wall,
lightning, the sky's drawing, the clouds, the day and the night, the far swell's sums (`Swells`). It is not the sea's
surface or the air's sums (it writes the air's inputs, `Boat.Air` sums them).

- **Faces:** `SkyFaces`: the sea's level, filled by the game (`Play/SeaFacesFilled.cs`). **Handed (R27):** what uses the sky
  holds its face, `ISky` (the seed, the hour where the eye is and its shift, home's hour and the hour at a place (W21), the latitude where the eye is, whether it drives the sea, the weather here and at a
  place, the storms, the first breeze, the gusts, `ShiftHour`), in a field set at start, `theSky = SkyInScene.Handed`, never
  `Sky.Instance`: `SkyInScene` is the one place that names it (internal to the module; the lint's `handed` rule). `InScene`
  is the drawn `Sky`, null with none, for what sets it (the hour by hand, `driveSea`, `force`, `held`) or needs more.
- **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`SeaFacesFilled.Fill()`, `LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the sea's level throws, naming the filler: a fog wall and lightning at
  level 0 over a sea elsewhere would be wrong, not empty. `SkyInScene.Handed` is never missing: with no sky in the scene
  it answers the sky's defaults, and what only a drawn sky answers (the weather here and at a place, the first breeze,
  the hour at a time, the storm at a place) throws, naming it.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Air`, `Boat.Far`; URP and the render pipelines' core.
- **Shaders:** `Shaders/`: `Sky.shader`, `SkyCommon.hlsl`, `SkyOver.hlsl`, `StarField.hlsl` (the sea includes it), `CloudPass.shader`
  (the clouds' own render pass, `CloudFeature`), `FogWall.shader`, `Bolt.shader`, `SkyAmbient.compute`, `SkyTable.shader`, `ToneCurve.shader`, `StormGrade.shader`
  (a storm's grade, `StormGradeFeature`). **Tests:**
  `core/Tests.Sky/` (who owns the weather's buffer, the weather here and now, the storms' sight and swell, the afternoon storms, the winds, the clouds' noise), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Sky.Tests` (R26): `ForestCapTests`, `BreezeTests`, `CalmTests`, `FogTests`, `GreatStormTests`, `HomeWindTests`, `NightSkyTests`, `SunByPlaceTests`, `StormTests`, `WeatherKindTests`, `WeatherMapBlendTests`, `WeatherTests`, `WorldWrapTests`, `StormPassTests`, `StormSpreadTests`, `FogLookTests`, `PaceTests`, `FireAtEyeTests`, `GlowAloneTests`, `ToneCurveTests` (`WeatherTables` and `StormPasses` from the tests' kit, `Boat.TestKit`); the long ones by `picked.mjs --long`.
- **Scene part:** `Editor/SkyPart.cs` (the sun, the sky, lightning, the skybox, the fog) and `Editor/CloudsPart.cs`, in the Editor's
  `Boat.Parts` by `Editor/Boat.Parts.asmref`.
- **Prove a change:** `picked.mjs --run` (`--long` for the weather's sums), the lint, `node tools/make/compile.mjs build`, the
  quick scripted run (its hash), the golden views and the horizon set's guards; `tools/views/sky.mjs` for the sky alone.
- **Owners (R32):** an evaluation of the weather owns the `WeatherCells.Systems` it is handed until it is done reading
  it; hand it the pace you hold; its room is fixed and what does not fit is counted (`../../../../docs/weather-and-storms.md`).
- **Gotchas:** tell the time by `GameClock`; the weather is the seed's, never a roll (D2); the sky may not name the sea, only
  `SkyFaces`; `Sky.shader` and `CloudPass.shader` are reimported by path in `tools/views/sky.mjs`.
- **The glow (X36):** `GlowShown` puts Unity's bloom (`GlowLook`'s numbers) on the game's camera in every scene and turns its post-processing on; `-no-glow` leaves both off. Only what is past white glows (fire's core, the sun, lightning); `../Land/CLAUDE.md` "How fire looks". The glow is the only post-processing (B420): no URP pipeline asset carries a volume profile of its own (the template's sample profile, still on `PC_RPAsset` and `Mobile_RPAsset` until B420, tonemapped with Neutral, vignetted and blurred every frame once X36 turned post-processing on: a clipped 255 showed as 208), and the project's default profile grades nothing; `Tests/GlowAloneTests` holds both. With the glow on a frame is within a level of `-no-glow` outside the glow's halo (whites top out at 254).
- **The tone curve's experiment (#1113):** `ToneCurve` picks how the frame ends by `-tonemap none|neutral|aces|ours` (`ToneCurve.Choose` in the Editor; `boat-fire-look.mjs --tonemap`): ours (the default since the experiment), none as before (each channel cut at white); neutral and aces are URP's own on the glow's volume (`GlowShown.Curve`); ours is `ToneCurveFeature` with `Shaders/ToneCurve.shader` before the post-processing, holding the brightest channel under white from `Knee` with the hue kept and easing what is past white toward cream (`WhiteSpread`), the glow then starting at `GlowFrom`. The answer: `docs/research/experiments/1113-tone-curve/README.md`.
- **The sky's small table (experiment #1106, the default since X47):** the sky fills a 192 by 108 table of the air's colour once a frame (`SkyTable`, `Shaders/SkyTable.shader`, the cost line `Sky.Table`) and `Atmosphere()` reads it (`AirSkyOrTable`) in place of marching the air for every pixel; `-sky-march` (`SkyTable.MarchFlag`) marches it as before, for comparison. Within 3 of 255 of the march, 5 to 8 per cent more frames at 1440p. The answer: `docs/research/experiments/1106-sky-table/README.md`.
- **The green flash's experiment (#1176, off by default):** `-green-flash` (`GreenFlash`) draws a thin green rim on the sinking disc's top edge and, as the last sliver goes, its top green and a small green spot held over the line for `-green-flash-hold <s>` of play (1 by default; the angle the sun sinks in that time, `GreenFlash.SinkingPerSecond`), as bright as `-green-flash-bright` (0.12 of the disc's core), all scaled by the clear air's share (`GreenFlash.Clear`: dry, no veils, no fog); `SkyCommon.hlsl` `GreenFlashed`. The answer: `docs/research/experiments/1176-green-flash/README.md`.
- **Doc:** `../../../../docs/weather-and-storms.md`, `../../../../docs/sky-and-light.md`.
