# The look (`Boat.Look`)

Shapes and textures from numbers (R20): palms, grass, plants, the forest's trees, the reef, birds' and fish's shapes and
kinds (`BirdKind`, `FishKind`), the planks' strips (`PlankStrips`), the paints (`Paint`). It is not where things stand (the
islands' plan) or what they do (life, the land): only how they are drawn. The players' body is the player's (`Play/`).

- **Faces:** none; the land, life and the boats call its builders.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Sky`.
- **Shaders:** `Shaders/`: `Palm.shader`, `PalmStand.shader` and `.hlsl`, `PalmSway.hlsl`, `Sway.hlsl` (includes the sea's `SeaGust.hlsl`),
  `StandIn.hlsl`, `ForestTree.shader`, `Grass.shader`, `GrassWind.hlsl`, `GroundLayers.hlsl` (the land's `Land.shader` includes
  both), `Bird.shader`, `Fish.shader`. **Tests:** `core/Tests.Look/` (3 files), and its Unity tests in `Tests/`, its own
  test assembly `Boat.Look.Tests` (R26): the palms, the grass, the ground's layers and palette, the sway, the forest's shape (8).
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the golden views (the palm, the forest, the hill).
- **Gotchas:** the sway's globals (`_Sway*`, `_Grass*`) are written by the land and read here: they are listed reaches
  (`tools/work/modules-known.txt`); a tree or palm far off is drawn banded by `StandIn.hlsl` (in `ForestTree` and `PalmStand`), so a change to its near look shows there too.
- **Doc:** `../../../../docs/islands-and-land.md`.
