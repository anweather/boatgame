# The sea (`Boat.Sea`)

The water (R19): the waves' sums, the sea's mesh and drawing, surf, foam, the wake, spray, the wet sand, under the water,
whirlpools, the wind seen as lines. It is not the boats on it (they read its surface through the hull's water contract, `IWaterSurface` and `IBreakingWater`
in `Boat.World`, which the sea answers, R29) or the sea's
sound (`Scripts/Sound/`, laid by `SeaSoundPart`).

- **Faces:** `SeaFaces`: the hulls, the crew who swim, the islands' seed and surf beds, filled by the game
  (`Play/SeaFacesFilled.cs`); the islands' plan through the far view's `IslandsSeen` (R40); `SeaHeightSources` for what adds to the water; `SeaDangers` (R46), the one list of dangers at a place that come
  and go (a cast iceberg, a rogue wave: where, how far, until when), put by what made them (the meteor) and read by
  anything (the hurry, `Play/HurryDangers`), empty at each session's start; it answers the hull's `IWaterSurface` and `IBreakingWater` (`Sea`,
  `SeaAhead`, `SeaInScene`, `OpenSea`), its breaking crests' numbers at a gale from the hull's `BreakingWater`. **Handed (R27):**
  what uses the sea holds its face, `ISea` (`ISeaLevel`: there, the level, the height at a place; `ISeaWind`: the weather,
  the wind and its gusts; the surface a hull floats on and its breaking crests), in a field set at start, `theSea =
  SeaInScene.Handed`, never `Sea.Instance`: `SeaInScene` is the one place that names it (internal to the module; the lint's
  `handed` rule fails it anywhere else). `InScene` is the drawn `Sea` behind it, null with none, for what needs its waves,
  its origin or sets its weather. A test hands a made sea in its place (`Boats/Tests/MadeSeaTests`); a hull handed a sea that
  is not the scene's asks it directly, not through the jobs (`Hull`).
- **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`SeaFacesFilled.Fill()`, `LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the hulls and the crew answer empty (no hull stirs the water, no one
  swims, none is mine, nothing drawn from behind), a real sea, the sea's views and its own tests; the islands throw,
  naming the filler, since a sea that silently lost them would bend its swell on the wrong seed and break no surf.
  `SeaInScene.Handed` is never missing (made with its type, no state of its own): with no sea in the scene it answers
  calm water at level 0, and what only a drawn sea answers (`SampleMany`, the breaking crests, `CrestVelocity`) throws, naming it.
- **May reference:** `Boat.World`, `Boat.Air`, `Boat.Far`, `Boat.Sky`; Burst, Collections, Mathematics.
- **Shaders:** `Shaders/`: `Sea.shader` with `SeaNear.hlsl` (the only sea code that reads the screen) and `SeaFar.hlsl` (with, F23, the far sea's waves as a pattern from height, `FarWaves`, its plan `FarWaves.cs` in the core, `FarWavesTests`), `SeaWaves.hlsl`
  (the land's `WetSand` and the Editor's `SurfCheck.compute` include it), `SeaRingWaves.hlsl`, `SeaWhirlpools.hlsl` (the whirlpools' dip and spiral foam, B162), `SeaGust.hlsl` (the look's sway
  includes it), `SeaLee.hlsl` (the wind shadow, #1183, `SeaWindShadow.cs`: `WindShadow.At`'s sums, changed together), `FoamStreaks.hlsl`, `Underwater.hlsl` (the land and the reef include it), `SeaKeptOut.hlsl` (the hull the sea and the wind lines are kept out of), `Spray`, `Wake`, `Underwater`, `WindLine`,
  and the computes `SeaFoam`, `SmallWaves`, `WetSand`. **Tests:** `core/Tests.Sea/` (`SeaCurrentsTests`, `SeaRulesTests`, `WavesFeltTests` and `SeaDangersTests` among them; `SeaCliffsTests`, `StormSwellTests` and `SwellBendTests` the Editor's until #1548), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Sea.Tests` (R26): `CalmWaterTests`, `WetSandBindingTests`, `SeaKeptOutTests`,
  `SeaRingsDrawnTests`, `SprayCloudsStillTests`.
- **Under the water (#1505):** the water's colour (`Underwater.water`, a deep blue) loses its red, green and blue by depth at their own rates (`Underwater.Deepened`, `FallsByColour` times `lightFalls`), so it goes bluer and darker the deeper, still lit at 20 m; the sun's light bent down by the water glows toward it (`Underwater.hlsl` `UnderSunSeen`, `_UnderGlow`); the surface from below is the sky through its window and the water's own light outside it, rippled by the small waves' slopes (`Sea.shader`, `UnderRippled`, `UnderWindowFrom` to `UnderWindowFull`). Views `tools/views/sky/e1493-underwater-views.txt`. **Teal and lit (experiment #1493, off by default):** `-under-teal [s]` (`UnderTeal`, plain, in the core; `_UnderTeal`) draws the water toward a brighter blue-green that keeps its green deeper (`UnderTeal.Water`, `GreenFallsSlower`), the glow toward the sun wider and brighter and the water brighter looking up (`Underwater.hlsl` `TealGlowWide`, `TealGlowWideBright`, `TealUpBright`), and the specks adrift more and drawn as short streaks (`UnderTeal.Specks`, `SpeckAlpha`, `StreakLength`, `Underwater.Streaked`).
- **Clear water and a slow line (#1493, on since D65):** `-under-clear` (`UnderwaterClear` and `UnderSurge`, plain, in the core, `core/Tests.Sea/UnderwaterClearTests.cs`, `UnderSurgeTests.cs`): the surface from below, the glow and shafts, the water's colours, the light's net and the line across the view, in `Shaders/UnderClear.hlsl` (the land, the cliffs and the reef include it), `UnderSurface.hlsl` and `UnderLine.hlsl`; `../../../../docs/sea-and-waves.md`, "Under water, clear". It takes the place of `-under-teal` when both are given.
- **From over a deck** (`SeaFromHigh`, plain, in the core; `SeaFromHigh.hlsl`, compiled in by `SEA_FROM_HIGH` from 9 m up with `-sea-blue`): broken crests, a second train, gusts lying dark; `docs/sea-and-waves.md` "The far sea keeps its waves".
- **The sea blue (on since D65):** `-sea-blue [s]` (`SeaBlue`, plain, in the core, `core/Tests.Sea/SeaBlueTests.cs`; `_SeaBlue`): the water's own colour strong and falling with the light that reaches it, the sky mirrored by whether a small slope faces it, turquoise through a steep crest's thin top, a low sun's glitter gold and a high one's silver; all in `SeaBlue.hlsl`, called by `Sea.shader`'s fragment inside its `blue > 0.0` branches. Water shoaler than `BlueShoal` to `BlueOpen` keeps a fifth of the old body colour (`BlueShoalKept`; all of it was nearly black under a dark sky). Under a low sun only what lies toward the sun is warmed (`BlueSunward`); elsewhere the water mirrors the sky as it is. Under a shut sky by day (`BlueShutUnder`: the weather's gloom or a dimmed sun, and grey light from overhead) the water's own colour is slate and falls straight with the light (`BlueSlate`), and the sky lies on it untinted (`core/Tests.Sea/SeaUnderAShutSkyTests.cs`). Sheets and numbers: `docs/research/looks/look-sea-blue/`.
- **The beach (on since D66):** `-beach [0 to 1]` (`BeachLook`, plain, in the core; `_BeachLook`, set by `Sea`, read by the land too): the shallows seen into, stirred sand in a wind, the wash's lace, all in `Shaders/SeaShallows.hlsl` (`../../../../docs/sea-and-waves.md`, "The shallows and the wash's lace"); the sand is the land's `BeachSand.hlsl`.
- **The foam torn from the waves (on since D65):** `-foam-torn [s]` (`FoamTorn`, plain, in the core; `_FoamTorn`): the foam's square laid by `SeaFoam.compute`'s `StepTorn` and drawn by `Shaders/FoamTorn.hlsl`: a ragged white crest, streaks dragged down its back, old rags, a turquoise stain, small caps far off (`../../../../docs/sea-and-waves.md`). `FoamTorn.BreaksUnder` and `Breakers` go together: a crest that boards a hull must be white.
- **Each look a compiled variant (#1647):** `Shaders/SeaLooks.hlsl` makes the number of a look its variant leaves out a constant 0 (`_SeaBlue`, `_FoamTorn`, `_SeaGlow`, `_MoonSilver`), so the compiler drops it; `SeaLooks.Drawn` (plain, in the core) picks the one keyword and `Sea.LooksDrawn` sets it as the game starts: none, one look alone (`SEA_BLUE`, `SEA_TORN`, `SEA_GLOW`, `SEA_SILVER`) or any mix (`SEA_ALL`). A build has only none and `SEA_ALL` unless made with `--single-looks` (`Sky/CLAUDE.md`, "A build has the shaders for"). The beach's shallows (`_BeachLook`) and the steady dusk (`_DuskSteady`) are numbers in `SEA_ALL` alone (`SeaLooks.For`), so with nothing switched on no pixel asks about them. A new look: its number there, never a plain uniform.
- **The sea's own light (#1651, on since D65):** `-sea-glow [0 to 1]` (`SeaGlow`, plain, in the core, `core/Tests.Sea/SeaGlowTests.cs`; `_SeaGlow`, set by `Sea`): at night, torn water shines blue and is dark a second later (`Shaders/SeaGlow.hlsl`, called once near the end of `Sea.shader`'s Frag). What is torn: the foam square's freshness (and with `-foam-torn` what breaks now), the surf's front and the wash's edge, and the wake's second channel (`_WakeBurst` g, `Wake.shader` Step: hulls, oars, swimmers and splashes alike, spread a little, kept only with the switch on). Down by the moon (`_Night.y`), none by day. `SeaGlow.Thickness` (0 to 1) is how thick the plankton are there: nothing sets it yet (experiment #1652's `Thickness`); over half, the water is stained red-brown by day.
- **The waterline (#1506):** while the eye is within `WaterlinePlan.Within` of the surface `Waterline` puts a sheet just past the near plane (`Shaders/Waterline.shader`) that cuts the view where the water stands on it (its height and slope from three samples round the eye, a small wobble), the far side drawn as the water or as the sky's probe, a thin bright edge between; crossing the surface either way throws a splash of drops (`SplashDrops`), and drops run down the view for `DropsFor` after coming up. Dry aboard a boat (`Underwater.DryAboard`) the eye is never in the water, though a swell outside her planks stands over it (`WaterlinePlan.Depth`, #1578). Sums in `WaterlinePlan` (`core/Tests.Sea/WaterlinePlanTests.cs`).
- **The wake's waves (#1605, not yet drawn):** `WakeWaves` steps the wake as real deep water, on a square of 512 texels over 128 m: height and swing to frequencies and back, each turned by the square root of g times its wavenumber, a step any length; waves live 20 s and fade in the last 16 m before the edge. A kernel of 13 by 13 texels was tried and cannot carry the waves that follow a boat (`docs/research/experiments/1605-real-wake-sums/README.md`, which has the shader's recipe for #1606). `Wake.shader` still steps the old way until then. `core/Tests.Sea/WakeWavesTests.cs`.
- **A great body in the sea (#1502):** `SeaBodies` (a face: `Show`, `None`) hands the shader what swims near the top; `Shaders/SeaWhale.hlsl` heaps the water over it and before its nose, washes white along it and lays smooth water behind it. Nobody shown, `_SeaWhales` is 0 and nothing is worked out. What it does to a hull comes through `SeaHeightSources` (life's `WhaleWave`).
- **Water in the air:** `Spray` (specks, rain; torn with `-foam-torn`, `SprayTorn`), `SprayClouds` (clouds off breaking crests, plumes at the cliffs `SeaCliffs` finds, B160).
- **The plain parts in the core (R47):** what the sea's MonoBehaviours work out is plain C# that `core/World/World.csproj` compiles and `core/Tests.Sea/` proves (`SeaMemoryTests`, `SeaPublishedTests`, `SprayThrownTests`, `SeaHeightSourcesTests`); the MonoBehaviour does only its Unity work and calls it: `SeaMemory` (the waves' memory of the wind, `Sea.Mix`; the pasts asked through `SeaMemory.IPasts`, which `Sea` answers off the jobs), `SeaTextures` (the lace's and the detail's pixels and the detail's kept slope), `SeaDrift` (the detail's layers drifting, the streaks, the murk), `SeaPublished` (the waves, the seam, a bend's numbers, the undrawn height and the roughness as the shader takes them), `SeaRings.Grid` (the mesh's grid, its triangles near first) and `SeaGridsAhead` (a new height's grid made on a worker); `SprayFlecks` (`Spray`'s crests, torn spray and rain), `SprayCloudsThrown` (`SprayClouds`' crest clouds, cliffs and plumes), both through `ISprayedSea` (the drawn sea, which `Sea` answers) and `ISprayDrawn` (the particle systems), from `SprayScatter` (`SprayThrown.cs`, the fixed scatter and the still views' seed); `WindLinesFlight` (`WindLines`' launch, flight, trail and fade); `SeaHeightSources` itself, its rings' drawing alone in `SeaHeightSourcesDrawn.cs`. The core share is held by the lint (`tools/work/core-share.mjs`).
- **Scene part:** `Editor/SeaPart.cs` (the sea and what works on it) and `Editor/UnderSeaPart.cs`, in `Boat.Parts` by
  `Editor/Boat.Parts.asmref`; the parts load the computes by path (`Assets/Boat/Scripts/Sea/Shaders/...`).
- **Prove a change:** `picked.mjs --run`, the lint (the screen read stays in `SeaNear.hlsl`), `compile.mjs build`, the quick
  scripted run (the hash: the boats ride these sums), the golden views and the horizon set's guards.
- **Owners (R32):** the wave bank (`WaveBank`) is a seed's data, made once and only read; the waves now are each
  `SeaWaves`' own, read through read-only views; `Lags` and `Memory` read-only (`../../../../docs/sea-and-waves.md`).
- **Gotchas:** the waves' sums are the same in C# and `SeaWaves.hlsl`; change both; a material keeps the numbers it was first
  given, so the part sets them; the sea may not name the land or the boats, only its faces.
- **A wave's numbers (`SeaWaves.Wave`):** its way (a unit vector in x and z), its wavenumber `k` (2 pi over the
  wavelength), its height `a` (half from crest to trough), its sharpness `Q` and its angular speed. The significant
  height is 4 sqrt(sum a^2 / 2); `SignificantHeight`, the sea as drawn, is about the mean of the highest third of the
  waves, and `FloatedHeight`, the waves boats float on, a little under it. The heights by wind strength are a
  fetch-limited sea up to a gale (frightening, not absurd) and the open ocean's in a storm past it.
- **The edge of the drawn list:** a wave at the edge of the list is drawn and floated on at less than its height, down
  to nothing for the first one left out, so the list can change without a step in the sea.
- **The height at a place (`SeaWaves.Sample`):** the waves move points sideways too, so it finds the resting point
  whose moved place lands on (x, z) by a few fixed-point steps; they converge while no wave loops over.
- **The remembered sea (`SeaMemory.Mix`):** worked out at whole ticks of the shared clock and blended between, so it is the
  same on every machine; `Update` and `FixedUpdate` read the clock a little apart, so a time just past a tick keeps
  it. It goes by the world's time, as the weather does: hurried on, the sea follows the hurried weather. Set by
  hand, it changes at once out of Play mode and the first time, else eases over a few seconds.
- **Rougher under a storm (`Sea.Rough`, `SeaRough` in `SeaWaves.hlsl`):** every wave of the bank stands so many times
  as high at a place as over the view, from half to twice (as far as steepness lets the same waves be scaled), in the
  shader and on the CPU alike, so a boat over there floats on the water drawn there; a storm counts as 2.6 strengths
  more wind, as the shader's foam does. A storm's own long waves come only when the view, and the bank, are under it.
- **Nothing swims:** the ripples' layers are carried along by their drift each frame, never laid out afresh from the
  wind, so a turning wind does not swing the pattern round the world's middle; each moves at its own pace, so they
  never move as one sheet. The squares round the view (the foam's, the wake's) and the sea's mesh (a little ahead of
  the camera) move by whole texels or steps, so nothing in them blurs or swims. The mesh's bounds are widened so the
  waves' lift and push never get it culled at the view's edge.
- **The small waves (`SmallWaves`):** no square's side is a whole multiple of another's, so their repeats never line
  up; every wave's speed is a whole multiple of one turn in `Loop` seconds, so the clock loops without a jump; a
  square holds waves from four of its texels long up to where the next bigger square takes over, with equal slope in
  every octave of wavelength (a slope variance of 1 over them all); the mesh's place in each square's repeat is
  worked out in double precision. `SmallWaves.compute` gets four real fields from one transform, two to a complex
  number. The share of the slope variance left in each smaller copy of a texture (`_SeaDetailKept`) is what the
  sea's shader lights as roughness instead.
- **The wake's height is held** within a hand's breadth or two (`Wake.shader`): a thin deep body would else throw up a
  wall.
- **The sea's shader draws after everything solid** (it reads the camera's opaque and depth textures), yet writes
  depth and draws before other see-through things. It needs Forward+'s reflection-probe keywords
  (`_CLUSTER_LIGHT_LOOP`, the probe blending and box projection) or it reads a stale default sky in place of the sky's
  probe and never shows the sunset. What it reads: `../../../../docs/sea-and-waves.md`, "How the sea is drawn".
- **Doc:** `../../../../docs/sea-and-waves.md`.
