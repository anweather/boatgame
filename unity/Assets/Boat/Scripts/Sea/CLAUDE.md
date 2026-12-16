# The sea (`Boat.Sea`)

The water (R19): the waves' sums, the sea's mesh and drawing, surf, foam, the wake, spray, the wet sand, under the water,
whirlpools, the wind seen as lines. It is not the boats on it (they read its surface through the hull's water contract, `IWaterSurface` and `IBreakingWater`
in `Boat.World`, which the sea answers, R29) or the sea's
sound (`Scripts/Sound/`, laid by `SeaSoundPart`).

- **Faces:** `SeaFaces`: the hulls, the crew who swim, the islands' seed and surf beds, filled by the game
  (`Play/SeaFacesFilled.cs`); `SeaHeightSources` for what adds to the water; it answers the hull's `IWaterSurface` and `IBreakingWater` (`Sea`,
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
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Air`, `Boat.Far`, `Boat.Sky`; Burst, Collections, Mathematics.
- **Shaders:** `Shaders/`: `Sea.shader` with `SeaNear.hlsl` (the only sea code that reads the screen) and `SeaFar.hlsl` (with, F23, the far sea's waves as a pattern from height, `FarWaves`, its plan `FarWaves.cs` in the core, `FarWavesTests`), `SeaWaves.hlsl`
  (the land's `WetSand` and the Editor's `SurfCheck.compute` include it), `SeaRingWaves.hlsl`, `SeaWhirlpools.hlsl` (the whirlpools' dip and spiral foam, B162), `SeaGust.hlsl` (the look's sway
  includes it), `FoamStreaks.hlsl`, `Underwater.hlsl` (the land and the reef include it), `SeaKeptOut.hlsl` (the hull the sea and the wind lines are kept out of), `Spray`, `Wake`, `Underwater`, `WindLine`,
  and the computes `SeaFoam`, `SmallWaves`, `WetSand`. **Tests:** `core/Tests.Sea/` (14 files), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Sea.Tests` (R26): `StormSwellTests`, `SwellBendTests`, `CalmWaterTests`, `WetSandBindingTests`, `SeaCliffsTests`, `SeaKeptOutTests`,
  `SprayCloudsStillTests`.
- **Water in the air:** `Spray` (specks, rain), `SprayClouds` (clouds off breaking crests, plumes at the cliffs `SeaCliffs` finds, B160).
- **Experiments' switches (T162), off by default:** `-still-foam` (`StillFoam`, #1131: foam where the sea meets a still
  thing), `-sea-glitter-along` (`SeaGlitter`, #1173: the sun's glitter rougher along the wind).
- **Scene part:** `Editor/SeaPart.cs` (the sea and what works on it) and `Editor/UnderSeaPart.cs`, in `Boat.Parts` by
  `Editor/Boat.Parts.asmref`; the parts load the computes by path (`Assets/Boat/Scripts/Sea/Shaders/...`).
- **Prove a change:** `picked.mjs --run`, the lint (the screen read stays in `SeaNear.hlsl`), `compile.mjs build`, the quick
  scripted run (the hash: the boats ride these sums), the golden views and the horizon set's guards.
- **Owners (R32):** the wave bank (`WaveBank`) is a seed's data, made once and only read; the waves now are each
  `SeaWaves`' own, read through read-only views; `Lags` and `Memory` read-only (`../../../../docs/sea-and-waves.md`).
- **Gotchas:** the waves' sums are the same in C# and `SeaWaves.hlsl`; change both; a material keeps the numbers it was first
  given, so the part sets them; the sea may not name the land or the boats, only its faces.
- **Doc:** `../../../../docs/sea-and-waves.md`.
