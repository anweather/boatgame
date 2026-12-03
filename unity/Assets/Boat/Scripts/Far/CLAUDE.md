# The far view (`Boat.Far`)

The far field (R19): the world's shape and bend (`IWorldShape`), the far islands' shapes (`FarShapes`), how far is seen
(`Reach`), and the air written each frame (`IAirMaker`). It is not the near islands (the land) or the sky's clouds.

- **Faces:** `FarFaces`: the islands' seed and which islands are shown near (filled by the game, `Play/SeaFacesFilled.cs`), the
  water over the eye (handed in by the sea).
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Air`.
- **Shaders:** `Shaders/FarIsland.shader` (an island seen from afar), `Shaders/FarCap.shader` and `Shaders/FarRain.shader`
  (the forest island's cap and rain, laid by the sky's `ForestBeacon`). **Tests:** `core/Tests.Far/` (`HorizonDipTests`), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Far.Tests` (R26): `ForestFarTests`, `IslandFarTests`, `ReachTests`, `WorldShapeTests`.
- **Prove a change:** `picked.mjs --run`, the lint (the world's bend written once), the golden views and the horizon set's
  guards; the far films (`tools/views/far/`) for anything that moves.
- **Gotchas:** the horizon's dip and the world's drop are `Air.hlsl`'s alone, never copied into a shader (the lint); a far
  island's pixels over the horizon are `Reach.PixelsOver`'s; the far view may not name the sky or the sea, only its faces.
- **Doc:** `../../../../docs/sky-and-light.md`.
