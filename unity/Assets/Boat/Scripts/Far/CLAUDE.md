# The far view (`Boat.Far`)

The far field (R19): the world's shape and bend (`IWorldShape`), the far islands' shapes (`FarShapes`), how far is seen
(`Reach`), and the air written each frame (`IAirMaker`). It is not the near islands (the land) or the sky's clouds.

- **Faces:** `FarFaces`: the sea's wave height (`SeaHeight`, for the ice wall's mirror), the sea's surface the near drifting ice rides (`Surface`, W05), the water a ring wave adds that the brash rides (`AddedWater`, W27), the islands' seed and which islands are shown near (filled by the game, `Play/SeaFacesFilled.cs`), the
  water over the eye (handed in by the sea).
- **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`SeaFacesFilled.Fill()`, `LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the islands throw, naming the filler (far shapes made for the wrong
  seed would be wrong, not empty); the water over the eye is null while no eye is under water, its real empty answer,
  set and cleared by the sea's `Underwater` and cleared by the reset.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Air`.
- **Shaders:** `Shaders/FarIsland.shader` (an island seen from afar), `Shaders/FarCap.shader` and `Shaders/FarRain.shader`
  (the forest island's cap and rain, laid by the sky's `ForestBeacon`), `Shaders/IceWall.shader`, `Shaders/IceReflect.shader` (its mirror in calm water), `Shaders/IceSurge.shader` (foam and spray at its foot) and `Shaders/IceMist.shader` over `Shaders/IceWall.hlsl` and `Shaders/IceFace.hlsl` (the ice wall in the north and its mist, W03, and `Shaders/IceDrift.shader`, the drifting ice before it and the calving's crack in the face, W05: `IceDrift`, `IceCalving` and `IceDriftDrawn`; `Shaders/IceBrash.shader`, the packed brash at the wall's foot, W06: `IceBrash` and `IceBrashDrawn`; IceDrift and IceWall keep DepthNormals passes so the brash's depth test sees them; `IceWall`'s plain sums, `IceWallDrawn`, laid by the sea's part; the weather's clock its mist runs on is `FarFaces.WeatherClock`; the bites a meteor or a calving takes out of the wall and the drifting ice it shatters, filled back in from the north, W07: `IceBreaks`, drawn by `IceWallDrawn.Bites` and `IceDriftDrawn`, saved as the save's `ice`). **Tests:** `core/Tests.Far/` (`HorizonDipTests`, `IceWallTests`, `IceDriftTests`, `IceBreaksTests`, `GrownHomeReachTests`), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Far.Tests` (R26): `ForestFarTests`, `IslandFarTests`, `ReachTests`, `WorldShapeTests`.
- **Prove a change:** `picked.mjs --run`, the lint (the world's bend written once), the golden views and the horizon set's
  guards; the far films (`tools/views/far/`) for anything that moves.
- **Gotchas:** the horizon's dip and the world's drop are `Air.hlsl`'s alone, never copied into a shader (the lint); a far
  island's pixels over the horizon are `Reach.PixelsOver`'s; the far view may not name the sky or the sea, only its faces.
- **Doc:** `../../../../docs/sky-and-light.md`.
