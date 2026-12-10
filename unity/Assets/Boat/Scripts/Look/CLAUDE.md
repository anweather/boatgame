# The look (`Boat.Look`)

Shapes and textures from numbers (R20): palms, grass, plants, the forest's trees, the reef, birds' and fish's shapes and
kinds (`BirdKind`, `FishKind`), the palm's own paintings (`PalmPaint`; the planks' strips and the other paints, `PlankStrips` and
`Paint`, are the material library's since M01, `Scripts/Materials/`). It is not where things stand (the
islands' plan) or what they do (life, the land): only how they are drawn. The players' body is the player's (`Play/`).

- **Faces:** none; the land, life and the boats call its builders.
- **May reference:** `Boat.World`, `Boat.Materials`, `Boat.LandPlan`, `Boat.Sky`.
- **Shaders:** `Shaders/`: `Palm.shader`, `PalmStand.shader` and `.hlsl`, `PalmSway.hlsl`, `Sway.hlsl` (includes the sea's `SeaGust.hlsl`),
  `StandIn.hlsl`, `ForestTree.shader`, `Grass.shader`, `GrassWind.hlsl`, `GroundLayers.hlsl` (the land's `Land.shader` includes
  both), `Bird.shader`, `Fish.shader`. **Tests:** `core/Tests.Look/` (5 files), and its Unity tests in `Tests/`, its own
  test assembly `Boat.Look.Tests` (R26): the palms, the grass, the ground's layers and palette, the sway, the forest's shape (8).
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the golden views (the palm, the forest, the hill).
- **Gotchas:** the sway's globals (`_Sway*`, `_Grass*`) are written by the land and read here: they are listed reaches
  (`tools/work/modules-known.txt`); a tree or palm far off is drawn banded by `StandIn.hlsl` (in `ForestTree` and `PalmStand`), so a change to its near look shows there too.
- **Units and layouts:** `BirdKind`'s `span`, `range`, `wheel` and `apart` are metres, `speed` m/s, `low` and `high`
  metres over the sea, `leave` and `home` hours of the day (the earliest leaves, the latest home), `dive` seconds between
  a bird's dives (0: never). `Bird.shader`'s instanced `_BirdWings`: x the beat's phase (radians), y its depth (1
  flapping, a little gliding), z how far the wings are folded (1 sitting); `Fish.shader`'s `_FishSwim`: x the beat's
  phase, y its size. `Paint.Planks` (the material library's, `Scripts/Materials/`, M01; the palm's own in `PalmPaint`) runs its planks along u, edge to edge across v (a hull's u runs along it and v round
  its girth, so the planks run bow to stern); `Paint.Bark` is laid out for Unity's cylinder, u round it, v along it.
- **Drawn both sides:** `ReefShape` gives a table coral's plate one face a triangle; `Reef.shader` (`Cull Off`) draws both.
- **A bird's bounds** (`BirdShape`) are a 1.4 m box, wider than the mesh at rest: the wings flap well outside it, and a
  bird must not be culled mid-beat.
- **The plant kit (F60, not drawn by the game yet):** `PlantRecipe` (a flora kind's crown, trunk, branching, leaf, habit,
  height range, zone and band; `PlantShape`, one variation of it), `PlantKit` (the 35 recipes and `Make(kind, variation)`:
  young, old, flowering, wind-combed), `FloraZones.At(plan, xz)` (the flora zone of a place, from the island's plan alone)
  and `FloraSection` (a walk from beyond the reef to the summit, a point a metre, and the plants standing on it by
  `Seeded`). Colours are the material library's `FloraPalette`. Pictured by `dotnet run --project core/Islands -c Release
  -- flora <folder>` (`core/Islands/FloraTool.cs`, `FloraPainter.cs`, `FloraCanvas.cs`); tests `core/Tests.Look/PlantKitTests.cs`
  and `FloraSectionTests.cs`. The PC draws them in `PlantStand` once the user approves the palette
  (`docs/design/studies/island-flora/kit/`).
- **Doc:** `../../../../docs/islands-and-land.md`.
