# The far view (`Boat.Far`)

The far field (R19): the world's shape and bend (`IWorldShape`), the far islands' shapes (`FarShapes`), how far is seen
(`Reach`), and the air written each frame (`IAirMaker`). It is not the near islands (the land) or the sky's clouds.

- **Faces:** `FarFaces`: the islands' seed and which islands are shown near (filled by the game, `Play/SeaFacesFilled.cs`), the
  water over the eye (handed in by the sea). The ice wall and the drifting ice, with what they need of the sea, are the
  ice's own module above the sea since R38 (`../Ice/`). `IslandsSeen` (R40): the islands as the far view, the sky and the sea
  read them, each an `IslandSeen` (its centre, size, kind, tall land, grown home, extent as `IslandBounds`, height and shape,
  trees and palms), filled by the game with its islands' plan (`Play/PlanFacesFilled.cs`); the far view, the sky and the sea
  name nothing of the islands' plan (`core/Tests.Integration.Free` builds them on the world and the air alone).
- **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`SeaFacesFilled.Fill()`, `LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the islands (and `IslandsSeen`) throw, naming the filler (far shapes made for the wrong
  seed would be wrong, not empty); the water over the eye is null while no eye is under water, its real empty answer,
  set and cleared by the sea's `Underwater` and cleared by the reset.
- **May reference:** `Boat.World`, `Boat.Air`.
- **Shaders:** `Shaders/FarIsland.shader` (an island seen from afar), `Shaders/FarCap.shader` and `Shaders/FarRain.shader`
  (the forest island's cap and rain, laid by the sky's `ForestBeacon`). **Tests:** `core/Tests.Far/` (`HorizonDipTests`, `GrownHomeReachTests`), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Far.Tests` (R26): `ForestFarTests`, `IslandFarTests`, `ReachTests`, `WorldShapeTests`.
- **Prove a change:** `picked.mjs --run`, the lint (the world's bend written once), the golden views and the horizon set's
  guards; the far films (`tools/views/far/`) for anything that moves.
- **Gotchas:** the horizon's dip and the world's drop are `Air.hlsl`'s alone, never copied into a shader (the lint); a far
  island's pixels over the horizon are `Reach.PixelsOver`'s; the far view may not name the sky or the sea, only its faces.
- **Doc:** `../../../../docs/sky-and-light.md`.
