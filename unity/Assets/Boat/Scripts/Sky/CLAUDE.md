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
- **The tone curve (#1113):** ours, the experiment's answer (none, neutral and aces, `-tonemap`, came out in R39; URP's own is off on the glow's volume, `GlowShown`): `ToneCurveFeature` with `Shaders/ToneCurve.shader` before the post-processing, holding the brightest channel under white from `Knee` with the hue kept and easing what is past white toward cream (`WhiteSpread`), the glow then starting at `GlowFrom`. The answer: `docs/research/experiments/1113-tone-curve/README.md`.
- **The sky's small table (experiment #1106, taken in X47, the one way since R44):** the sky fills a 192 by 108 table of the air's colour once a frame (`SkyTable`, `Shaders/SkyTable.shader`, the cost line `Sky.Table`) and `Atmosphere()` reads it (`AirSkyFromTable`) in place of marching the air for every pixel; the march per pixel and its switch, `-sky-march`, came out in R44 (a scene whose sky has no table shader, `Sky.skyTable`, fills none: its builder sets it, `Editor/SkyPart`). It was within 3 of 255 of the march, 5 to 8 per cent more frames at 1440p. The answer: `docs/research/experiments/1106-sky-table/README.md`.
- **The green flash (#1176, on by default since X48):** `GreenFlash` tints the sinking disc's upper edge a soft emerald (`GreenTinted`: the colour's own brightness kept, held under `bright`, so it reads as light, not a drawn line) as it nears the sea's line; as the last sliver goes its top turns green, and a soft lens of green light (a Gaussian and a wider halo, the sky under it tinted, not painted over) holds over the line for `GreenFlash.HoldSeconds` (1 s) of play (`GreenFlash.SinkingPerSecond`), the green at most `GreenFlash.Bright` (0.12 of the disc's core, times `FlashBright`), both the experiment's numbers, fixed since R44 (their switches, `-green-flash-hold` and `-green-flash-bright`, came out); all scaled by the clear air's share (`GreenFlash.Clear`: dry, no veils, no fog), never a roll (D2): the warning is the clear dry evening itself. `-no-green-flash` turns it off. `SkyCommon.hlsl` `GreenFlashed`. Pictures: `tools/views/sky/x48-green-flash-views.txt`. The experiment's answer: `docs/research/experiments/1176-green-flash/README.md`.
- **The clear sky deepened upward (experiment #1519, off by default):** `-sky-deep [s]` (`SkyDeep`, plain, in the core, `core/Tests.Sky/SkyDeepTests.cs`; `Sky.DeepStrength`, `_SkyDeep`). Why ours read as one flat mid blue: the air's sum is fair (the top about half as bright as the line, the same hue as the reference) but it is drawn straight, linear then sRGB, which shows a 2 to 1 fall as 0.95 to 0.70, and nothing gives it the contrast a camera or an eye set for the bright line does (the exposure and the shoulders under white touch only the line itself). On, each colour of the air darker than the mean horizon's (`_SkyDeep.z`, the drawn horizon's brightness) is taken down by a power of its share of it (`Darkening`) and its channels spread by a power of their share of the brightest (`Richening`) as it falls (`SkyCommon.hlsl` `SkyDeepened`, in `Atmosphere()` before `UnderWhite`, so the sky, its probe and so the scene's light from it, and the air in front of the clouds all take it); the line's pale band is kept, the sun's disc is not touched, and it fades out as the sun sets (`SunShare`). `Sky.Air` deepens its samples of the upper sky the same way for the clouds' light from the sky (`_AmbientTop`). Off it is bit for bit as before. Views `tools/views/sky/e1519-sky-deep-views.txt`.
- **The cirrus combed by the wind aloft (experiment #1491, off by default):** `-cirrus-combed` (`CirrusCombed`, `_CirrusCombed`) draws the cirrus as separate wisps (`SkyCommon.hlsl` `CombedCirrus`, round four after the curator's "wood grain, a fan toward the sun" on round three): the layer is cut in cells (`WispCellAlong`, `WispCellAcross`) laid along the steering wind (`_CloudWindDir`), each holding up to three wisps by its seeded hash; a slow noise gathers them in loose groups with plain sky between (`WispGroupSize`, more and denser groups as the cover thickens ahead of a front, `WispFair` to `WispFront`), and turns each group's heading off the wind (`WispTurn`, `WispTurnSize`, each wisp a little more, `WispSpread`), so looking along the wind they do not all point at one spot. A wisp is a few times longer than wide, of very different sizes (`WispLength`, `WispWidth`), bent like a comma (`WispHook`), with a dense ragged head and a tail that widens and frays into threads; its threads run inside it only (`WispThreads`, in three sizes scaled to the wisp's width, each broken along its length), and give way to their average where finer than a pixel or two. Only the wisp most inside at a pixel draws threads; overlaps add a faint veil. The wisps fade out toward the horizon. The light shafts' pass asks for the cover without the threads (`CirrusCover(d, false)`). Cost on the PC at 1920x1080: under 0.05 ms on a fair day, 0.11 to 0.13 ms under a front's full cover, up to 0.19 ms toward a low sun. Thick parts are shaded greyer away from the sun (`CirrusLit`), threads brighter, and the sun's colour and forward glow light them as before. A view's held `cirrus=` is shown as held with it (a held sky's cirrus is otherwise a fixed 0.45). Views `tools/views/sky/e1491-cirrus-views.txt`.
- **The clouds drift** the steering way at a steady fresh breeze, so neither a change of the wind's strength nor a turn
  of it where you are shifts the whole sky; the drift is wrapped at the clouds' map (120 km), so every noise's size
  must divide 120 km (the weather's slow noise is 24 km). Higher up a cloud stands downwind of its base, up to 2.5 km
  at the top of the sky.
- **Whole texels:** the regional weather's textures and the clouds' shadows' picture move with the camera a whole
  texel at a time, so nothing swims; the shadows' picture is traced every other frame.
- **The eye adjusting (`Sky`):** as the horizon dims below its noon brightness everything is brightened, by the square
  root only, so dusk is still dusk; by night the sky keeps its own faint glow, more under a moon.
- **The fog's banks are planned on a worker (B504):** a bank's plan for a place and time never seen costs tens of ms
  (60 of them, 2.1 s in the core, on a leap to the far run's storm), so the sky's fog, its wall's watch and samples and
  the dock's bell (`FogAt`) ask `Fog.Ahead.Ready` first (`Sky.FogKnown`) and keep what they had (the bell: no fog) until
  the worker has planned them; the scripted clock and the Editor still ask at once. `core/Tests.Sky/FogLeapTests.cs`.
  Left: `WeatherAhead.At` (the keeper's watch for rogues at a far crew mate) still plans on the main thread.
- **The weather map is baked on a worker (B488):** every half second `StartRegion` hands `WeatherMapBake` (plain, in the
  core) a copy of the sky's `WeatherCells.Systems` and runs the 128 by 128 bake, the sea's storm bytes and each ceiling
  cell's tops, storms and rain on `Task.Run`; the frame's thread only copies the result into the textures, begins the
  blend and works the ceilings out from those cells (and the blended-from map's). The result lands on the first frame the
  worker has done, never waited for (the old map shown until then): on the PC a worker takes 180 to 340 ms for a bake
  the frame's thread does in about 70 ms of its own time, and waiting at the old bake's 32nd frame cost frames of up to
  109 ms. With the frames fixed (`GameClock.FramesFixed`: a held clock or one stepped a frame at a time, the pictures and
  the films) it lands on the 32nd frame as the old bake did, waiting for the worker if late, so a picture or a film sees the
  same map at the same frame. A held sky (`force`), the first bake, the Editor's out of play and the scripted clock's are
  still baked on the frame's thread a few rows a frame (`ForcedAt` reads Unity's Perlin noise; the scripted run's hash).
  `core/Tests.Sky/WeatherMapBakeTests.cs` holds it to the old bake byte for byte. Left: the blend's per-frame mix and
  its two uploads with mips (`ShowWeatherMaps`).
- **The sky's probe** renders a face a frame: all six at once was an 85 ms hitch every 2 s.
- **A star is never smaller than a pixel or two** (`Sky.shader`): smaller, it flickers as the view turns.
- **A cell's life (`WeatherCells`):** it builds over the first 40%, is at a storm's peak from 45% to 75% and is gone by
  the end. The start's tower is the one cell born outside unstable air, in the clearer air ahead of the warm front
  where no deck hides it, so a new crew has something to read.
- **A storm is a moving disc (W30):** its rain, cloud base and towers keep to one disc round `Site.at` (`Storms.Radius`
  by size, `Storms.Rain` its sharp edge), its signs along its track (`from` to `to`); a site holds two storms (`Site.other`),
  so whatever reads a site's storms reads both (`Add`, `StormAt`, `Strongest`, the deck's spread). A great storm's deck ends `DeckBeyond` past its disc and its rain at the disc's edge; only a thin anvil (the high veil) reaches farther (`Spreads`, `StormSpreadTests`); the rain seen in the air reads the map within `RainRagged` of where it falls (`SkyCommon.hlsl` `RainWithin`). Near home a storm begins far enough out that its rain never enters the home waters (`HomeClear`). Proved by
  `core/Tests.Sky/StormDiscTests.cs` (the sizes, a place's share of time under rain against the old 4 minutes in 45).
- **A cold front's line of storms (experiment #1293, off by default):** `-storm-line` strings storm discs along each cold
  front's leading edge (`StormLine`: `LeastApart` to `MostApart` apart from the seed, a few left out, sized by the low's
  depth and smaller toward the front's newer end, riding the front), the front's low band thinned in the gaps (its one
  owner then, `WeatherCells.At` leaves it); `-storm-line-only` also drops the storms on their own schedule (`Storms.Gather`,
  `Raising`, the afternoon storms). `Storms.Add` and `StormAt` read the line's discs too (`WeatherCells.Systems.line`,
  null when off, so the default is bit for bit as before); `Lightning` flashes them. Views: `line=<km>@<bearing>`
  (`linegap=1`, `linebare=1`). The answer: `docs/research/experiments/1293-storm-line/README.md`.
- **Kept off a reload:** `Sky`'s byte and pixel arrays are `NonSerialized`, since a reload of the scripts would bring
  them back empty; they are made again.
- **Doc:** `../../../../docs/weather-and-storms.md`, `../../../../docs/sky-and-light.md`.
