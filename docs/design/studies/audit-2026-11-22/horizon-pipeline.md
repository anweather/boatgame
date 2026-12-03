# How the horizon is drawn today, and why it keeps breaking

Audit of `u1-sailing-test` at `f7c12f92`, read only. Nothing was run: every finding is from reading
the code, the settings files and the git history. Paths are under `unity/Assets/Boat/` unless they
start elsewhere. "guess" marks anything I could not show from a file.

## The short version

1. **There are two horizons.** The sea is a flat square of water reaching 6 km each way
   (`Scripts/Sea/Sea.cs:627,653`; its vertices are never bent, `Scripts/Sea/Shaders/Sea.shader:524-539`). The sky,
   the far islands, the far rain and the sea's own haze sums all use a round world, 600 km in a new
   game (`Scripts/Far/WorldShapes.cs:4`, `Scripts/Air/Shaders/Air.hlsl:10-18,36-53`). From the raft the round
   world's horizon is about 1.5 km off; the flat sea goes on to 6 km and so stands a few pixels
   *above* the line where the sky thinks the sea ends.
2. **The gap is papered over by a copy.** Every sea pixel above the round horizon throws its own
   colour away and paints itself with a pixel copied from the picture of the solid things and the sky,
   taken just under the horizon on the same bearing (`Sea.shader:408-437`). The sky draws a thin
   special band there for the sea to copy (`Scripts/Sky/Shaders/Sky.shader:142-146,169,188-196`), and below that
   band it draws nothing real, only a flat dark fill, because "the sea will cover it"
   (`Sky.shader:168`, `Scripts/Sky/CloudFeature.cs:78-87`).
3. **So the sea depends on the sky, the sky depends on the sea, and both depend on nothing standing
   in the way.** A near thing in front of the copied pixel, a wave that rises over the line, a small
   window, a high viewpoint, or the sea not being drawn at a pixel each give a different wrong picture.
   Six fixes in three days (B127, B139, B178, B192, B199, B185) each moved the fault rather than
   removing it; the chain is in section 2.6.
4. **There is no single haze colour for a direction.** At least seven pieces of code each decide
   "what colour is the far distance", by different rules (section 2.2).

---

## 1. How a horizon pixel gets its colour today

### 1.1 The order things run in (the game's camera, the "PC" quality level used on Windows and Mac)

```mermaid
flowchart TD
  subgraph Scripts each frame
    A["Sea.Update (order -100)\nmoves the flat sea mesh under the camera,\nwrites the wave globals, _SeaLevel"]
    B["Sky.Update\nweather at the camera -> sun, haze colour,\ncloud maps, _HorizonColor; makes Air (AirHere);\ndraws the fog wall mesh"]
    C["FarShapes (order 100), ForestBeacon\nqueue the far islands, far rain, far cap"]
    D["Underwater.LateUpdate\nhead under water: swaps the camera's clear,\nasks Air for the water's haze"]
    E["AirInPlay.LateUpdate (order 1000)\nthe only writer of RenderSettings.fogColor,\nfogDensity, _Air, _FogLook, _StormMurk, _WorldShape"]
    A --> B --> C --> D --> E
  end
  subgraph Drawing
    P1["1 Depth+normals prepass (forced by ambient occlusion)\n-> _CameraDepthTexture: only shaders that have that pass"]
    P2["2 Solid things, queue 2000-2450:\nland, far islands (bent, cut at the round horizon), trees,\nboats/players/huts/palms/sails; hull mask writes stencil 8"]
    P3["3 Cloud pass (before the skybox): traces clouds at half size,\nsets _CloudsFromPass=1, _SeaHidesBelow, _CloudsTex"]
    P4["4 Skybox (Sky.shader): sky, sun, stars, clouds from step 3;\nthe thin haze band under the horizon; flat dark fill below it"]
    P5["5 Copy of the picture so far -> _CameraOpaqueTexture\n(solid things + sky, nothing see-through)"]
    P6["6 The sea, queue 2900, writes depth, not where stencil = 8.\nReads 1 and 5: through-water, reflections, and the horizon copy"]
    P7["7 Fog wall 2950, far cap 2980, far rain 2990,\nspray/rain/smoke/flame/wind lines 3000, lightning bolt 3010\n(all tested against the sea's depth)"]
    P8["8 No post-processing, no tonemapping (camera never turns it on)"]
    P1 --> P2 --> P3 --> P4 --> P5 --> P6 --> P7 --> P8
  end
  E --> P1
```

Evidence for the order: the cloud feature's event `CloudFeature.cs:39-40`; URP 17.3's own order in
`unity/Library/PackageCache/com.unity.render-pipelines.universal@ee0b6bbace10/Runtime/UniversalRendererRenderGraph.cs:1101,1235,1262,1269,1283,1303`;
the prepass because ambient occlusion asks for normals (`unity/Assets/Settings/PC_Renderer.asset:85-93`,
`Source: 1`, `AfterOpaque: 0`; URP `UniversalRendererRenderGraph.cs:1602-1609,618-620`); queues from each
shader's `Tags` line. No post-processing: the scene's camera has no `m_RenderPostProcessing` entry
(`Scenes/SailingTest.unity:3123-3159`) and no script turns it on (searched `Scripts`, `Editor`).
Whether the default volume profile's tonemapping ever runs was not checked at run time: guess that it
does not.

### 1.2 Everything that can write within a few degrees of the horizon

| # | What | Shader, queue, depth | Reads | Owner (who sets its numbers) |
|---|---|---|---|---|
| 1 | Far islands | `Scripts/Far/Shaders/FarIsland.shader:9` Geometry, writes depth; bent down by the round world and pulled in to 7 km (`Air.hlsl:36-44`); cut where the round sea hides them (`FarIsland.shader:19-28`) | `_Air`, `_WorldShape`, `unity_FogColor`, `_SeaLevel`, cloud shadow picture | `Scripts/Far/FarShapes.cs:119-120`; distances `Scripts/Far/Reach.cs:7-10` |
| 2 | Land, trees, grass, reef near and middle | `Land`, `ForestTree`, `Grass`, `Reef`: hazed by `Aired` (`Air.hlsl:26-34`) | same air globals | `Islands.cs` and friends |
| 3 | Boats, players, huts, palms, sails | URP Lit, `Palm.shader:101-107`, `Sail.shader:79`: URP's own fog | `RenderSettings.fogColor`, `fogDensity` | `AirInPlay.cs:32-33` |
| 4 | Hull mask | `Shaders/HullMask.shader:10-27`: no colour, marks stencil 8 | depth so far | boats (`Scripts/Boats/HullShape.cs:107`) |
| 5 | Clouds, storm towers, rain shafts, sun rays | `Scripts/Sky/Shaders/CloudPass.shader` Trace + Resolve, off-screen at half size; storm towers are cloud density (`SkyCommon.hlsl:519`) | weather maps `_CloudRegion`, `_CloudRegion2`, `_CloudFoot`; `_SunDirection`, `_SunColor`, `_HorizonColor`, `_FlashColor`; `_SeaHidesBelow` (skips below it, `CloudPass.shader:66`); far clouds melt into the air between 12 and 58 km (`SkyCommon.hlsl:859-860`) | `Sky.cs:449-537` (SetF/SetV), `CloudFeature.cs:183-198` |
| 6 | Sky | `Scripts/Sky/Shaders/Sky.shader:23-25` Background, no depth write | all of 5, plus `unity_FogColor`, `_FogLook`, `_StormMurk`, `_SeaLevel`, `_WorldShape`, `_CloudsFromPass`, `_SeaHidesBelow` | `Sky.cs`, `AirInPlay.cs`, `CloudFeature.cs` |
| 6a | The haze band the sea copies | `Sky.shader:142-146`: 0.0005 to 0.008 rad under the round horizon; drawn as the sky 0.004 rad *over* it, with near rain and the traced clouds, no sun disc or stars (`Sky.shader:169,181-196`) | as 6 | nobody: constants in the shader (`Sky.shader:135`) |
| 6b | The fill under it | `Sky.shader:168`: flat `unity_FogColor * 0.55` | `_SeaHidesBelow` | `CloudFeature.SeaHidesBelow` (`CloudFeature.cs:78-87`) |
| 7 | The sea (one mesh; there is no separate far strip, the "far strip" is the part of this mesh above the round horizon) | `Scripts/Sea/Shaders/Sea.shader:39-53` queue 2900, ZWrite On, no blend, skipped where stencil = 8 | `_CameraOpaqueTexture`, `_CameraDepthTexture`; the sky's reflection probe; weather maps; `unity_FogColor`, `_Air`, `_WorldShape`, `_FogLook`; flashes; wave globals | `Sea.cs:398-460`; `Sky.cs` (weather, squall, breeze); `Lightning.cs:169-176` |
| 7a | Sea haze by distance | `Sea.shader:892` `Aired(color, p)` | `_Air`, `unity_FogColor` | `AirInPlay` |
| 7b | Sea horizon copy | `Sea.shader:408-437` `IntoHorizonHaze` | picture copy and depth at two points on the pixel's bearing | constants `Sea.shader:121` |
| 7c | Far whitecaps | `Sea.shader:862-863` | wind, old ripple texture, distance | `Sea.cs` |
| 8 | Fog wall | `Scripts/Sky/Shaders/FogWall.shader:6-9` queue 2950, blended | `_FogWallColor`, `_FogWallHazed`, air | `Scripts/Sky/SkyFog.cs:59-61,93-193` |
| 9 | Far cap (forest island's cloud) | `Scripts/Far/Shaders/FarCap.shader:9-16` queue 2980, blended, bent | air, main light | `Scripts/Sky/ForestBeacon.cs:120-122` |
| 10 | Far rain (forest island's) | `Scripts/Far/Shaders/FarRain.shader:9-17` queue 2990, blended, bent; its own grey (`FarRain.shader:75`) | `unity_FogColor`, sky light, air | `ForestBeacon.cs:96-98` |
| 11 | Spray, rain streaks, smoke, flame, wind lines | queue 3000, blended; `Spray.shader:77-80`, `Smoke.shader:31,46`, `Flame.shader:35-37` | air; smoke and flame also `_FogLook` | `Spray.cs`, `Village.cs`, `WindLines.cs` |
| 12 | Lightning bolt | `Scripts/Sky/Shaders/Bolt.shader:6-13` queue 3010, added | none | `Lightning.cs` |
| 13 | Under water | `Scripts/Sea/Shaders/Underwater.shader:8-11` ball drawn first; camera clear switched to a flat colour (`Underwater.cs:131,184`) | `_UnderColor`, `_UnderSun` | `Scripts/Sea/Underwater.cs:119-140` |
| 14 | Post-processing | none | | |

How distance is measured differs by reader: straight-line distance to the true (unbent) place for far
islands, cap and rain (`FarIsland.shader:73`, `FarCap.shader:80`); straight-line to the drawn place for
land and sea (`Air.hlsl:31-34`); view depth for the sea's under-water branch (`Sea.shader:538,560`); the
distance to where the line of sight meets a *round* sea for the horizon copy (`Sea.shader:414`,
`Air.hlsl:46-53`); flat distance from the camera for the mesh-edge fade (`Sea.shader:415`); height
angle only for the sky's fog and murk (`Sky.shader:216,221`).

### 1.3 Shared values with more than one writer or more than one reader

| Value | Writers | Readers |
|---|---|---|
| `RenderSettings.fogColor` = `unity_FogColor` | `AirInPlay.cs:33` (from `Sky.cs:540-545`, `SkyFog.cs:58-64`); the builder's first value `Editor/SailingTestBuilder.cs:52` | `Air.hlsl:28` (so land, grass, reef, trees, bird, fish, far island, cap, spray, smoke, fog wall, sea); `Sea.shader:420,427`; `Sky.shader:168,209,217,222`; `FarRain.shader:75`; URP Lit fog |
| `RenderSettings.fogDensity` | `AirInPlay.cs:25,32`; builder `SailingTestBuilder.cs:51` | URP Lit things only |
| `_Air` | `AirInPlay.cs:26,34` | `Air.hlsl:20-24,42` and every shader that includes it |
| `_WorldShape` | `AirInPlay.cs:37` | `Air.hlsl:10-18`; through it `Sea.shader:412`, `Sky.shader:144,150`, `FarIsland.shader:24`, `SkyCommon.hlsl:58` |
| `_FogLook` | `AirInPlay.cs:35` | `Sea.shader:793`, `Sky.shader:214-217`, `Smoke.shader:31`, `Flame.shader:35` |
| `_StormMurk` | `AirInPlay.cs:36` (global) and `:38` (the sky material) | `Sky.shader:209,219-222`, `SkyCommon.hlsl:435,845-846`, `Sea.shader:196` |
| `_SeaLevel` | `Sea.cs:410` | `SeaWaves.hlsl:11`, `Sea.shader:411`, `Sky.shader:133,140`, `FarIsland.shader:17,23` |
| `_CloudsFromPass`, `_CloudStepScale` | `Sky.cs:326-327`, `Sky.cs:354-355`, `CloudFeature.cs:194,233`, `CloudFeature.cs:269-270` (four places, two classes, some per frame and some per camera) | `Sky.shader:145,168,170,197`, `SkyCommon.hlsl:794` |
| `_SeaHidesBelow` | `CloudFeature.cs:195` and `:271` | `Sky.shader:168`, `CloudPass.shader:66` |
| `_CloudRegion`, `_CloudRegion2`, `_CloudRegionRect`, `_CloudBase` | `Sky.cs` (SetT/SetV/SetF, `Sky.cs:599-632`) | `SkyCommon.hlsl:93-115`, and a second reader written again in `Sea.shader:183-191` |
| `_HorizonColor` | `Sky.cs:535` | `SkyCommon.hlsl:446,894` |
| `_FlashColor` | `Lightning.cs:86,169`; `Sky.cs:310,317` (hidden while the reflection probe draws) | `SkyCommon.hlsl:33-37` |
| `_SeaFlash` | `Lightning.cs:87,171` | `Spray.shader:24,65`; read back on the CPU by `Sky.cs:542-544` into the haze colour |
| `_CloudShadowHere` | `Sky.cs:419`, `Sky.cs:865` | `CloudShadow.hlsl:10-21` |
| `_SeaGust`, `_SeaGusts` | `Sea.cs:419-420` | `Sea.shader:203-208`, `SeaGust.hlsl:6-12` (grass, trees) |
| the sun light's colour and brightness | `Sky.cs:549-555`, `SkyFog.cs:66`, `Sky.cs:415-418` and `:426-428` (Editor) | every lit shader |
| camera far plane 8000 m | `SailingTestBuilder.cs:239` | `CloudFeature.cs:85`; `Sea.shader:433`; by accident the sea's "is this sky" test (2.3, item 12) |
| camera clear flags | `Underwater.cs:131,184` | the skybox is or is not drawn |
| URP render scale | `Scripts/Play/Settings.cs:133-134` (changes the settings asset while the game runs) | size of the picture copy, the depth picture and the cloud pass |
| `QualitySettings.realtimeReflectionProbes` | `Sky.cs:383,1044` | the sea's reflected sky |

---

## 2. Why it keeps breaking

### 2.1 The coupling (who leans on whose output)

- **The sea leans on the sky's picture.** `IntoHorizonHaze` reads the copied picture at the horizon on
  the pixel's bearing, and the depth picture to ask "is that open sky?" (`Sea.shader:419-427`). The
  copied picture holds every solid thing drawn before the sea: your own body in third person, another
  player, a palm, the mast, the sail, a hut.
- **The sky leans on the sea.** Below `_SeaHidesBelow` the sky draws a flat fill, trusting the sea to
  cover it (`Sky.shader:168`). The line is worked out from the wave height and a fixed 2,400 m
  (`CloudFeature.cs:84-86`). The cloud pass skips the same region (`CloudPass.shader:66`).
- **The sky draws a band that exists only for the sea to copy** (`Sky.shader:142-146`). Its height
  (0.0075 rad, about 7 pixels at 1080p and a 60 degree view) and the sea's sample point (0.004 rad
  under the line, `Sea.shader:121,419`) are two constants in two files that must stay matched.
- **Two horizons.** Sea geometry flat to 6 km; everything else round. From 2 m up in a 600 km world
  the round horizon is 1,549 m off and dips 0.0026 rad; the flat mesh's far edge dips 0.0003 rad. The
  band between is sea geometry painted as sky.
- **The sea writes depth even where it is painted as sky** (`Sea.shader:45`). Everything see-through
  drawn after it (far rain, far cap, fog wall, spray; table rows 8 to 11) is cut by the outline of
  that invisible flat water, while far rain and cap are themselves bent down by the round world
  (`FarRain.shader:60`, `FarCap.shader:64`). At 6 km the round world has dropped 30 m; the flat sea
  has not.
- **The far sea's colour is a mirror of a second, different sky.** At a glancing look the sea is
  nearly all reflection (`Sea.shader:717,725,760`), read from a 128-pixel reflection probe that holds
  the sky alone, redrawn every 2 seconds one face a frame (`Sky.cs:331-337,1050-1054`) with the
  cheaper cloud march (`Sky.shader:203-208`, step scale 0.35 `Sky.cs:327`). The sky above the line is
  the cloud pass's. Two renderings of one sky meet at the horizon; when the light changes fast
  (sunset, lightning) they disagree. Guess as to how visible this is; the structure is as cited.
- **One place's weather colours the whole distance.** The haze colour, its greying, its dimming and
  the sun's strength are all taken from the weather *at the camera* (`Sky.cs:495,510-512,539-545`).
- **The depth picture comes from a prepass that leaves things out.** Because ambient occlusion is on,
  the depth picture is made by a depth-and-normals prepass (URP `UniversalRendererRenderGraph.cs:618-620`).
  Grass, reef, birds and fish have no such pass (`Grass.shader`, `Reef.shader`, `Bird.shader`,
  `Fish.shader`: no `DepthNormals` or `DepthOnly`), so they are in the colour copy but not in the depth
  picture. To the sea's tests they are "open sky": grass on a dune in front of the horizon can be
  copied into the far sea as if it were haze. Shown from the files; not seen in a picture.

### 2.2 The same thing written more than once

| What | Sites | Do they still agree? |
|---|---|---|
| The horizon's dip `sqrt(2 * height / R)` and eye height | `Sea.shader:411-412` (height at least 0.5 m); `Sky.shader:140,144` (0.5 m); `FarIsland.shader:23` (0.05 m); C# `SphereWorld.cs:14`, `CloudFeature.cs:86` | No: far islands use a 0.05 m floor, sea and sky 0.5 m. With the eye under half a metre the island's cut line and the sea's horizon differ. |
| "Is this depth sample open sky?" | `Sea.shader:388-394`, `:421-426`, `:453-458` | Yes, three copies of the same `#if UNITY_REVERSED_Z` block |
| "Where on the screen is this direction?" (a point 50,000 m away, with a flip test) | `Sea.shader:381-386`, `:400-404`, `:448-452`, and the flip at `:313-314`, `:371-375` | Yes; one feathers the screen edge (`:386`), the horizon one does not (`:404`) |
| How much of a shape the air leaves | `Air.hlsl:20-24`; C# `Air.cs:110-114` | Yes (tested, `AirTests`) |
| A third fog law for boats, players, palms, sails (URP's) | `Air.cs:116` matches it to the air at 1,500 m only | No beyond that: in clear air at 4 km the air leaves 94%, URP's fog 84% (worked from `Air.cs:46,106,116`). A boat and the ground beside it haze differently. |
| Fog-bank fade `exp(-(k d)^2)` written out by hand | `Sea.shader:793-794`, `Smoke.shader:31`, `Flame.shader:35`; C# `SkyFog.cs:75` | Yes, but apart from `AirSeen` |
| Fog and murk on the sky | `Sky.shader:214-223`, by height angle | A different law from the air's distance law; they meet only by tuning |
| Far clouds fading | `SkyCommon.hlsl:859-860` (12 to 58 km); far rain `SkyCommon.hlsl:767-768,893` (12 to 50 km) | Fixed distances, not the air's reach (18 to 60 km, `Air.cs:46,68`) |
| **The colour of the far distance** | (a) `unity_FogColor`: the mean of 8 bearings at 2 degrees up, then greyed toward a fixed (0.45, 0.48, 0.52), dimmed, and lit by lightning (`Sky.cs:578-592,540-544`); (b) the sky's own pixel per direction (`SkyCommon.hlsl:203-217`, `Sky.shader:181-183`); (c) `_HorizonColor` and `DeckGrey` (`SkyCommon.hlsl:444-448`); (d) the copy from the screen (`Sea.shader:427`); (e) far rain's own grey (`FarRain.shader:75`); (f) the fog wall's grey times 0.72 (`SkyFog.cs:59`); (g) the sky's hidden fill, (a) times 0.55 (`Sky.shader:168`) | No, by design: (a) has no direction. At sunset the sky is gold one way and violet the other while every far island and every fallback takes one mean colour. That is why the sea copies the screen, and why its fallback looks wrong. |
| Sun dimming by the weather maps | `Sea.shader:189`; C# `Sky.cs:418,635-636` | Yes |
| Reading the weather map | `SkyCommon.hlsl:93-115`; again `Sea.shader:183-191` | Same textures, separate code |
| Mesh spacing | `SeaWaves.hlsl:345-349`; C# `Sea.cs:248-252` | Yes |
| Cloud-deck constants 0.3 and 0.12 | `SkyCommon.hlsl:343-344`; C# `SkyFigures.cs:57` | Yes |
| Noise for cap and rain | `FarCap.shader:43-56`, `FarRain.shader` (own copies) | n/a |
| The docs | `unity/docs/sea-and-waves.md:515` still names `_FarAir`; the code's global is `_Air` (`AirInPlay.cs:8`) | Stale. `unity/docs/sky-and-light.md:357-372` matches the code. |

### 2.3 Special cases and fallbacks near the horizon, and the picture each gives when its assumption fails

| # | Where | The rule | Assumes | When it fails you see |
|---|---|---|---|---|
| 1 | `Sea.shader:414-415`, `Air.hlsl:49-52` | A sea pixel whose line of sight does not meet the round sea is replaced 100% by the horizon copy | Only far water is above the horizon line | Any wave crest that rises over the line, even 20 m away, loses all its texture and becomes a flat patch in the shape of the wave |
| 2 | `Sea.shader:415` | Past 4 km (flat distance) the sea fades wholly into the copy by 5.8 km | The mesh edge is beyond the horizon | From a height (hill, mast in an old 6,371 km save, flying) a wide even band of one colour between 4 km and the true horizon |
| 3 | `Sea.shader:420` | Horizon point off the screen: use the flat haze colour, no fade | The horizon is on screen | Looking down from a height, the far sea changes colour as the horizon leaves the top of the screen |
| 4 | `Sea.shader:427` | Something solid at the horizon point: use the flat haze colour | Nothing stands in front of the horizon | Grey, direction-less smear on every far-sea pixel on that bearing (B239) |
| 5 | `Sea.shader:429-435` | If the point just over the line is solid, between 1.5 km and the far plane: copy that colour instead | Only land is out there | A boat past 1.5 km is "land" and is smeared down; a far island's bottom row is stretched over the band |
| 6 | `Sky.shader:168` | Below `_SeaHidesBelow`: flat fill, haze times 0.55 | The sea is drawn on every such pixel | Dark flat patch with the exact outline of the missing water |
| 7 | `CloudFeature.cs:81-83` | No sea, or camera less than 0.5 m over the water: draw the whole sky (`-2`) | | A pop in the band under the horizon as a swimmer's eye crosses 0.5 m |
| 8 | `CloudFeature.cs:84-86` | The line is set by 4 x wave height + 1 m, at 2,400 m | No water lower than that near by, mesh always there | As 6 |
| 9 | `Sky.shader:145` | The haze band exists only when the cloud pass ran for this camera | Game camera | Scene view and probes never show these faults; the Game view and builds do |
| 10 | `Sky.shader:169-170` | Directions under level are drawn as the sky 0.004 or 0.0005 rad over it | A thin band | From high up the "sky just over the horizon", clouds and all, is drawn *below* the horizon |
| 11 | `Air.hlsl:12,17,42` | Until `_WorldShape` and `_Air` are written: the earth's radius, 7,000 m | AirInPlay has run | First frame, or AirInPlay off (`AirInPlay.cs:16,23-27`): horizon in a different place, no haze |
| 12 | `Sea.shader:390,423,455` | "Open sky" means raw depth under 0.000001 | Only sky is that far | With near 0.05 and far 8,000 that is anything past 6,897 m. Far islands are drawn at exactly 7,000 m (`Reach.cs:7`, `Air.hlsl:42-43`), so they count as sky. Mostly harmless today, by luck of three unrelated constants |
| 13 | `Sea.shader:313-314,371-375` | Whether the screen is upside down is guessed from the pixel's own place | | Differs Editor vs build and D3D vs Metal; holds today except on the screen's exact middle row |
| 14 | `Sea.shader:48-53`, `HullMask.shader` | No sea where a hull's lid marked the pixel | Hull is behind every marked pixel | Where it is not: the sky's flat fill shows (dark). B198 (`dd85988f`) was one such case |
| 15 | `Sea.shader:893` | At the shore the sea shows the copied picture instead | Sand is behind | fine today |
| 16 | `Sky.cs:541` | Under gloom the haze colour goes to a fixed grey | | Every far thing and every fallback greys together |
| 17 | `Sky.cs:542-544` | Lightning in murk is added to the haze colour | | Far islands, sea fallbacks and the sky's fill all flash |
| 18 | `Sky.shader:209,214-223` | Sky goes to the flat haze colour low down in fog and murk | | An even band of one colour along the horizon in rain |
| 19 | `SkyCommon.hlsl:455-460` | Under a cloud deck, low sky goes to one grey | | The "uniform grey band" (B185 cut it to 0.12 in dry weather, `Sky.shader:138,211`) |
| 20 | `SkyCommon.hlsl:60,790,859-860` | No cloud past 60 km; far cloud 92% melted | | A cloudless strip over the horizon (the doc admits it for the earth's radius, `unity/docs/sky-and-light.md:342-343`) |
| 21 | `Settings.cs:133` | Detail 0 draws at 75% size | | Thins the haze band in pixels (2.4) |
| 22 | `Sea.shader:121` | 4,000 and 5,800 m typed in, not taken from `Reach.SeaReach` (6,000) | | Change the reach and the edge shows |

Magic distances in play at once: 2,400 m (`CloudFeature.cs:85`), 4,000 and 5,800 m (`Sea.shader:121`),
6,000 / 6,500 / 7,000 m (`Reach.cs:7`), 8,000 m far plane (`SailingTestBuilder.cs:239`), 1,500 m
(`Sea.shader:121`, `Air.cs:46`), 12 to 58 km and 60 km (`SkyCommon.hlsl:60,859`), 18 and 60 km
(`Air.cs:46`), 50,000 m (`Sea.shader:381,400,448`), 0.0005 / 0.004 / 0.008 rad (`Sky.shader:135`),
0.004 / 0.0003 rad (`Sea.shader:121`).

### 2.4 The four traces asked for

**(a) A far sea pixel black or untextured, in the shape of a wave.** Three ways, all live at the tip:

1. *A crest over the line is painted as sky* (2.3 item 1). `SeaMetBy` returns -1 for any line of sight
   at or above the round horizon (`Air.hlsl:49-52`), and then `share` is 1 (`Sea.shader:415`), so the
   pixel's foam, glitter and colour are dropped and replaced by the copy (`Sea.shader:436`). On a raft
   the eye is 1 to 2 m over the water, so in any sea taller than that crests cross the line all the
   time. What the patch looks like depends on the copy: pale haze by day; the flat haze colour if the
   mast, sail or your own body stands at the horizon on that bearing (item 4), or the horizon is off
   screen (item 3); dark at dusk, at night and in a storm. This matches the user's words in
   `docs/backlog/B192-black-gaps-in-the-near-waves.md` ("like a wave is there but not really there").
   Shown from the code; not seen in a picture.
2. *The sea is not drawn and the sky's fill shows* (items 6, 8, 14). Before B192 the fill was black
   (`176dbb5a`, 16 Nov: "is left black"); since `6bffb8fd` it is haze times 0.55, a dark grey-blue. B192
   changed the fill's colour; its own message says the gap's cause was not found ("a fold, a seam, a
   frame the sea lags"). The hull mask is one real cause (B198, `dd85988f`). Others: guess.
3. *The copy lands on the fill.* The band the sea copies from is about 7 pixels tall at 1080p and 60
   degrees. At a 100 degree view (`Settings.cs:56`), 75% detail (`Settings.cs:133`) and a 720p window
   it is under 2 pixels, and a smoothed sample half way down it mixes in the dark fill below. This is
   what B178 was (`1909355e`: the sample "inside the black the sky leaves"); the fix widened the band,
   it did not remove the dependence. Worked from the constants; not measured. Open task B121 ("dark
   dashes on the glass near the horizon") may be the same family: guess.

**(b) A uniform grey band below the clouds.** Five separate makers, any of which gives it:
the sea above the round horizon and past 4 km, all painted from one row of the picture (items 1, 2);
the sky's haze band, which before `ef15bff3` (B199) carried no clouds; the grey under a cloud deck
(item 19); fog and murk by height angle (item 18); and the far clouds ending or melting (item 20).
B127 (`b9c36db7`), B185 (`a313d60e`) and B199 (`ef15bff3`) each fixed one of the five.

**(c) Why the horizon differs behind a near thing.** The sea asks the depth picture whether the
horizon point on its bearing is open (`Sea.shader:421-426`). If a near thing is there, it takes
`unity_FogColor` (`:427`), which is one mean colour for all bearings, greyed and dimmed by the weather
at the camera (2.2). Every far-sea pixel on that bearing gets it, so the thing casts a grey column
down the far sea as wide as itself. Two more: the depth test is a single point but the colour is a
smoothed sample (`:421` against `:427`), so at the thing's outline the "sky" already holds some of
the thing's colour, a muddy fringe; and the test only knows about things in the depth picture (2.1,
last item). In third person (B244) your own body always stands in front of the horizon. The same
fallback hits the sharp sky reflection on calm water (`Sea.shader:394`, falls back to the probe) and
the stars in the water (`:455`).

**(d) Far foam beyond the waves you can see.** `Sea.shader:862-863`: past 350 m (full by 1,050 m) the
sea is whitened by a wind formula ("Monahan's whitecap cover"), up to 35%, in lumps taken from a
ripple texture, with no wave under it; the comment at `:858-861` says so on purpose, because the mesh
out there is too coarse to carry waves (spacing 0.5 m near, growing 7% a step from 48 m:
`Sea.cs:45-47,663-676`; about 22 m at 350 m, 67 m at 1 km). Also `Sea.shader:853-856`: outside the
foam square, foam is drawn wherever the surface "is folding" by a looser threshold. B193 (`5d31a038`)
fixed only the foam square nearer than 256 m.

### 2.5 What is not broken

One writer for the air (`AirInPlay.cs`, B166 `dcd65404`) and one distance law in our own shaders
(`Air.hlsl`, B167 `6b897253`) are real and hold. One list of distances (`Reach.cs`, B168 `2e6873a8`)
holds for islands. The trouble is that the *colour* and the *horizon line* were not brought under the
same roof.

### 2.6 The patch chain (each fix made the next fault)

| When | Commit | What it did | What it left |
|---|---|---|---|
| 16 Nov | `176dbb5a` | Sky left black where the sea will cover it (for speed) | A black region the sea must always cover |
| 19 Nov | `b9c36db7` B127 | Sea's far edge blended to the sky drawn over the horizon | Rain shafts copied into the water |
| 19 Nov | `6ca609d0` B139 | Sea copies from 0.004 rad *under* the line; sky draws a band there | The copy point sat inside the black region |
| 20 Nov | `6b897253` B167 | Blend by where the sight line meets the round sea | Everything above the line becomes 100% copy |
| 20 Nov | `e132312f`, `e5b932b2` B175, B181 | World radius a dial; 600 km for a new game | Round horizon now at 1.5 km against a 6 km flat sea |
| 20 Nov | `1909355e` B178 | Haze band drawn before the black test | Band height and copy point must match across two files |
| 21 Nov | `6bffb8fd` B192 | Black fill made dark grey-blue | Gaps still there, less stark |
| 21 Nov | `a313d60e`, `ef15bff3` B185, B199 | Less grey under a dry deck; clouds added to the band | Other band makers remain |
| 22 Nov | B239 (blocked) | Lead: fallback to flat grey behind near things | |

---

## 3. How the visuals are organised: near, middle, far, sky

| Layer | What | Code | Shaders |
|---|---|---|---|
| Near | deck, hands, arms, own body, the raft, held things, spray on deck, wake | `Scripts/Play/` (Sailor, Arms, ThirdPersonView), `Scripts/Look/RobotBody.cs`, `Scripts/Boats/`, `Scripts/Sea/Wake.cs`, `Spray.cs` | URP Lit, `Sail`, `HullMask`, `Spray`, `Wake` |
| Middle | islands' ground, palms, plants, grass, huts, fires, other boats and players, reef, birds, fish, surf | `Scripts/Land/Islands.cs` and plant files, `Scripts/Look/`, `Scripts/Land/`, `Scripts/Life/` | `Land`, `Palm`, `ForestTree`, `Grass`, `Reef`, `Bird`, `Fish`, `Smoke`, `Flame`, URP Lit |
| Far | far islands, forest cap and rain, fog wall, the far sea and its foam, lightning | `Scripts/Far/FarShapes.cs`, `ForestBeacon.cs`, `ForestFar.cs`, `IslandFar.cs`, `SkyFog.cs`, `Lightning.cs`, `Reach.cs` | `FarIsland`, `FarCap`, `FarRain`, `FogWall`, `Bolt`, the far part of `Sea` |
| Sky | air, sun, moon, stars, clouds, storm towers, rain shafts, rays | `Scripts/Sky/Sky.cs`, `SkyFog.cs`, `SkyFigures.cs`, `Atmosphere.cs`, `CloudFeature.cs`, `SkyAmbient.cs`, `NightStars.cs` | `Sky`, `SkyCommon.hlsl`, `CloudPass`, `StarField.hlsl` |
| The air between | haze by distance | `Scripts/Air/Air.cs`, `AirInPlay.cs` | `Air.hlsl` |

The sea is one shader (`Sea.shader`, 898 lines) and one mesh spanning near, middle and far, so near
concerns (seeing the hull through the water, wake, the wash on the sand) and far ones (horizon haze,
far whitecaps, stars in the water) share one fragment function (`Sea.shader:542-894`).

### Places where one layer reaches into another: 25

**The far view reading the near view's depth or colour (7)**
1. Horizon haze copy: `Sea.shader:419-427`
2. Far land in the water: `Sea.shader:429-435`
3. Sharp sky on calm water: `Sea.shader:377-396`
4. Stars in the water: `Sea.shader:439-461`
5. Things reflected in the water, found on the screen: `Sea.shader:310-349` (by design, but the far sea runs it too, `:749-756`)
6. Seeing through the water: `Sea.shader:672-688` (by design, same shader)
7. The shore's final mix with the copied picture: `Sea.shader:893`

**The sky depending on the sea (3)**
8. The flat fill under `_SeaHidesBelow`: `Sky.shader:168`, `CloudFeature.cs:78-87`
9. The haze band drawn for the sea to copy: `Sky.shader:142-146,169`
10. The cloud trace skipped under the line: `CloudPass.shader:66`

**A near or middle thing changing the far view or a shared value (7)**
11. The player's head under water swaps the camera's clear and the whole air: `Underwater.cs:131`, `AirInPlay.cs:18-19`
12. Lightning read back into the haze colour for everything: `Sky.cs:542-544`
13. The village's fires as globals in the sea shader: `Sea.shader:84-86,779-795`
14. The weather at the camera's own spot sets the far haze colour, gloom and sun: `Sky.cs:495-545`
15. A boat's hull mask stops the sea, far sea included, at its pixels: `HullMask.shader:20-27`, `Sea.shader:48-53`
16. The sea's depth above the round horizon cuts far rain, cap, fog wall and spray: `Sea.shader:45` against `FarRain.shader:9-16`, `FarCap.shader:9-16`, `FogWall.shader:6-8`
17. Third person moves the camera only while it draws (`ThirdPersonView.cs:41,59`), so the sea mesh and the weather (placed from the eyes, `Sea.cs:363`, `Sky.cs:459-461`) and the sky's fill line (placed from the drawn camera, `CloudFeature.cs:178`) use two positions

**A shared value with several writers, or one setting that moves several things (8)**
18. `_CloudsFromPass` and `_CloudStepScale`: four sites (1.3)
19. `_FlashColor`: Lightning and Sky
20. `_StormMurk`: a global and a material copy
21. `_CloudShadowHere`: two sites in Sky
22. The sun light: three sites (1.3)
23. Render scale, set by the Detail setting on the shared settings asset
24. `QualitySettings.realtimeReflectionProbes`, forced on by the sky (`Sky.cs:380-385`)
25. Ambient occlusion in the renderer decides what is in the depth picture the sea reads (2.1)

---

## 4. Graphics levels, platforms, Editor and build

**Quality levels.** Two exist, "Mobile" and "PC" (`unity/ProjectSettings/QualitySettings.asset:10,64`).
Mobile is excluded on desktop (`:13-14`), so Windows and Mac both run "PC": `PC_RPAsset` with
`PC_Renderer`.

| Setting | PC (Windows, Mac) | Mobile (not used on desktop) | Evidence |
|---|---|---|---|
| Lighting path | Forward+ | Forward | `PC_Renderer.asset:68`, `Mobile_Renderer.asset:67` |
| Ambient occlusion (forces the depth prepass) | on | none | `PC_Renderer.asset:85-93`; `Mobile_Renderer.asset:43-44` |
| Render scale | 1 | 0.8 | `PC_RPAsset.asset:29`, `Mobile_RPAsset.asset:29` |
| Picture copy, depth picture | on, full size | on, full size | both assets `:22-24`; forced by `SailingTestBuilder.cs:340-348` |
| HDR, MSAA | on, off | on, off | both assets `:26-28` |
| Depth priming, depth copy | off, after solids (unused: the prepass feeds it) | off, after solids | `PC_Renderer.asset:69-70` |
| Shadow cascades | 2 | 1 | `:58` |

**The game's own "Detail" setting** (0, 1, 2; `Scripts/Play/Settings.cs:118-135`,
`PauseMenu.cs:89`): 0 draws at 75% size; 2 traces every cloud pixel every frame instead of one in
four (`CloudFeature.cs:53`). Horizon parts that change with it: the pixel height of the sky's haze
band and so the safety of the sea's copy (2.4 a3); the cloud picture's size (half the screen,
`CloudFeature.cs:138`) and how fast it settles (`:209-211`). The "View" setting (60 to 100 degrees,
`Settings.cs:56`) and the widening with speed (`Sailor.cs:828`) thin the band the same way.

**Windows against Mac.** No graphics API is pinned for desktop
(`unity/ProjectSettings/ProjectSettings.asset:539-545` lists only iOS and Android), so Windows takes
Unity's default Direct3D and the Mac takes Metal. In the horizon code the only platform branches are
the three `UNITY_REVERSED_Z` blocks (`Sea.shader:389-393,422-426,454-458`; both platforms take the same
side) and the guessed screen flip (`Sea.shader:313-314,371-375`), which exists because the flip differs
by platform and by whether the picture is drawn to a texture first. `tools/CLAUDE.md:290` records the
same up-side-down difference for films. I found no other Mac-only path; a Mac-only horizon fault
would most likely come from screen size (Retina sizes change the band's pixel height) or the flip.
Guess.

**Editor against a build.**
- Scene view and reflection probes get no cloud pass, so no haze band and no fill (`CloudFeature.cs:46-56,267-272`, `Sky.shader:145,168`): the horizon faults cannot be seen there.
- Out of Play mode the Game view traces clouds 32 times a frame with no history (`CloudFeature.cs:28,52,151`), follows each camera as it draws (`Sea.cs:274,367-376`) and swaps the sun for the draw (`Sky.cs:404-429`): a cleaner picture than play.
- Screen size and full screen apply only in a build (`Settings.cs:109-116`); the Editor's Game view is whatever size the window is, so the band's pixel height differs.
- Render scale is put back when Play mode ends (`Settings.cs:121-131`).
- A build starts wrecked on the island, the Editor aboard off the village (`unity/CLAUDE.md`, "Top gotchas"): different eye heights, so different horizon geometry is being looked at.
- Shader variants: the sea needs the Forward+ and probe keywords (`Sea.shader:59-64`, comment at `:60-61`); the PC asset keeps them (`PC_RPAsset.asset:107,136-138`). Fog modes are all kept (`unity/ProjectSettings/GraphicsSettings.asset:47,56-58`). No stripping fault found.

---

## 5. What a single-owner design could look like with this code

**Closest existing owner:** `Air` + `AirInPlay` + `Air.hlsl`. They already own *how much* haze, for
every shader of ours, with one writer and tests. What they do not own is *what colour, in which
direction*, and *where the horizon is*. The sky already works out the right colour per direction: the
haze-band branch of `Sky.shader:169-196,209-223` is exactly "the far field's colour on this bearing".
It is just trapped inside the skybox's pixel shader, so the sea has to read it back off the screen.

**What would move into the owner**
1. *The horizon haze as data, not as screen pixels.* Once a frame (in the cloud feature, which already
   runs before the skybox) draw that haze-band colour into a tiny ring picture, one row by bearing. One
   function in `Air.hlsl`, say `FarHaze(direction)`, reads it. The sea's `IntoHorizonHaze`, far islands,
   far rain, far cap, fog wall and the sky's own under-horizon fill all call it. `unity_FogColor`
   becomes the ring's mean, used only by URP's Lit things.
2. *One horizon.* One `HorizonDip()` and one eye-height floor in `Air.hlsl`, used by sea, sky and far
   island (three copies today). Then either bend the sea's vertices with `EarthBent`-style drop, or cut
   the sea at the round horizon, so geometry and haze sums agree and the "100% copy above the line"
   rule (`Sea.shader:415`) can go: a crest is hazed by its own distance like everything else.
3. *The sky under the horizon.* Fill with `FarHaze(direction)` instead of `0.55 * fog`
   (`Sky.shader:168`): a gap in the sea then shows the right colour and cannot be seen.
4. *Distances.* `SeaEdgeHazedFrom/To`, the far plane, the "open sky" depth and the 2,400 m of
   `SeaHidesBelow` derived from `Reach`, not typed in.
5. *The far sea out of the near sea's shader* (or at least its far branch into one include), so far
   whitecaps, horizon haze and the screen reads sit apart from hull-through-water code.

**Invariants that can be checked in code alone (no Editor, no pictures)**
- A lint rule: `_CameraOpaqueTexture` and `_CameraDepthTexture` may appear only in the near-water part
  of the sea; `unity_FogColor` only in `Air.hlsl`. (Today: `Sea.shader` has 16 lines that read the screen's
  colour or depth and 2 that read `unity_FogColor`; `Sky.shader` 4 of the latter; `FarRain.shader` 1.)
- A lint rule: each shader global has one writing class (scan `Shader.SetGlobal*`; today
  `_CloudsFromPass`, `_CloudStepScale`, `_FlashColor` fail).
- A lint rule: `sqrt(2 * ... * WorldBend())` appears once.
- A core test: `FarHaze` on the CPU (`Atmosphere.Sky` already exists in C#, `Sky.cs:581`) equals the
  sky's colour just over the horizon for N bearings and hours; and `AirSeen` C# equals HLSL (exists).
- A core test on `Reach`: far plane > `DrawnAt` > `SeaReach`; the open-sky depth is beyond `DrawnAt`
  or far islands are deliberately excluded.
- A table test: parse every shader's queue, ZWrite and passes; assert the draw order in 1.1, that only
  the sea writes depth among see-through things, and that every solid shader has the depth pass the
  renderer's depth picture needs (today grass, reef, bird, fish fail).
- The one picture check worth keeping (B239's): a pole in front of the horizon, with and without; the
  horizon pixels beside it must be equal.
