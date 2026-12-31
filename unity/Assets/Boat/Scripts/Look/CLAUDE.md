# The look (`Boat.Look`)

**Far trees with fine crowns (#1745, `-true-size`, off):** `ForestShapes.FineCrown` (`TrueCrowns.cs`): 10 to 16 small lumps with gaps for the plain level's three or four great heaps, for no more
triangles; `Snag`, a bare trunk, one tall tree in eighteen near and far (`TrueSize.Dead`, by the tree's top; `ForestStand.SlotOf`).

Shapes and textures from numbers (R20): palms, grass, plants, the forest's trees, the reef, birds' and fish's shapes and
kinds (`BirdKind`, `FishKind`), the palm's own paintings (`PalmPaint`; the planks' strips and the other paints, `PlankStrips` and
`Paint`, are the material library's since M01, `Scripts/Materials/`). It is not where things stand (the
islands' plan) or what they do (life, the land): only how they are drawn. The players' body is the player's (`Play/`).

- **Faces:** none; the land, life and the boats call its builders.
- **May reference:** `Boat.World`, `Boat.Frame`, `Boat.Leaves`, `Boat.Materials`, `Boat.LandPlan`, `Boat.Sky`.
- **Shaders:** `Shaders/`: `Palm.shader`, `PalmStand.shader` and `.hlsl`, `PalmSway.hlsl`, `Sway.hlsl` (includes the sea's `SeaGust.hlsl`),
  `StandIn.hlsl`, `ForestTree.shader`, `Grass.shader`, `GrassWind.hlsl`, `GroundLayers.hlsl` (the land's `Land.shader` includes
  both), `Bird.shader`, `Fish.shader`. **Tests:** `core/Tests.Look/` (21 files; the palms, the grass, the ground's layers and palette, the sway, the forest's
  shape, 8 of them, the Editor's too until #1548); none in Unity.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the golden views (the palm, the forest, the hill).
- **The grass by its map (brief 605, on; `-no-grass-map` as before):** `GrassMap` draws what grows where on the patch once from above (`Grass.shader`'s second pass, `GrassGround.hlsl`, the sums in `GrassGrows.hlsl`) each time the patch is made
  again; `GrassMapped.hlsl` reads it, and every second layer is drawn, each looking through two depths. What changes where grass grows goes in `GrassGrows.hlsl`; a texture handed to the shells later goes through `GrassShells.Shaded`, which lays the
  map again. Wind, treading, burning and light stay out of the map. Counts and what was tried: `docs/research/speed/grass/`.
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
- **The animals ashore (#246):** `AshoreShapes.Put(body, pose, eye)` writes one animal (`AshorePose`) into `AshoreBody`, the one mesh
  they all share: 200 to 660 triangles within 22 m (a firefly 8), about two thirds past it. Colours in linear light, alpha how much it shines (`Ashore.shader`, `_Shines`).
  Birds and small animals are drawn 1.2 to 2 times life size, as the sea birds are 1.7. A stride is one turn of the feet over
  `StrideOf` metres: hand it metres walked, or the feet slide.
- **The animals people keep (#99):** `AshoreShapesYard`: dog, cat, pig and sheep from one builder whose two ends go down and up by themselves (`AshorePose.fore`, `hind`,
  0 standing, 1 down; `rest` is the goat's and the birds'); hen, cock, duck and flamingo as rows of the birds' builder; the snail.
- **The plant kit (F60):** `PlantRecipe` (a flora kind's crown, trunk, branching, leaf, habit,
  height range, zone and band; `PlantShape`, one variation of it), `PlantKit` (the 35 recipes and `Make(kind, variation)`:
  young, old, flowering, wind-combed), `FloraZones.At(plan, xz)` (the flora zone of a place, from the island's plan alone)
  and `FloraSection` (a walk from beyond the reef to the summit, a point a metre, and the plants standing on it by
  `Seeded`). Colours are the material library's `FloraPalette`. Pictured by `dotnet run --project core/Islands -c Release
  -- flora <folder>` (`core/Islands/FloraTool.cs`, `FloraPainter.cs`, `FloraCanvas.cs`); tests `core/Tests.Look/PlantKitTests.cs`
  and `FloraSectionTests.cs`. Drawn in the game from the kit's recipes and palette: `ShoreShapes` (the beach and strand),
  `GardenShapes` (the village's gardens) and `ZoneShapes` (the lowland, stream banks and hilltop), each a whole level near
  and a plain one far, laid by the land's `FloraStand` (`../../../../docs/islands-and-land.md`, "The island flora's new kinds").
- **The baked fire (X37, the study `docs/design/studies/fire-rendering.md`, steps 2 and 3):** `FireRecipe` (the torch, the
  bonfire, the meadow's wall, the ship's fire: grid, loop, bed, burn, cooling, lift, swirl and stir), `FireFlow` (stable
  fluids on a square grid, row 0 the bottom: semi-Lagrangian advection sharpened by a MacCormack step for heat, fuel and soot,
  a Jacobi pressure projection with an open top and open sides calmed near the edge or, for the meadow's wall, wrapped;
  fuel fed at the bed by `Seeded` noise and a pulse with a whole number of beats a loop, burnt to heat and soot, the heat
  lifting and cooling, vorticity confinement and a seeded climbing stir), `FireFrames` (warmed, then each frame's heat
  0..1 of `HeatTop`, soot 0..1 and drift kept, faded to 0 at the frame's top and sides; the last `BlendFrames` of a longer
  run blended into the first, so frame 63 runs into frame 0 like any other step) and `FireSheet` (the 8x8 sheet: frame
  i at column i % 8, row i / 8 from the top, each frame upright; the fire sheet R heat, G soot, B 0; the motion sheet R
  and G the drift to the next frame, 0.5 still, `MotionRange` 0.25 of a frame at 0 or 1). Baked by
  `node tools/make/fire-bake.mjs [names] [--preview]` (`core/FireBake`, about five minutes for all four with the film)
  into `Assets/Resources/Fire/Fire <name>.png` and `Fire <name> motion.png` (the torch and the bonfire 4096 px, 512 a
  frame, for drawing near on two to four big cards; the meadow and the ship 2048 px, 256 a frame; linear, clamped, the
  motion at high quality and taken into the game at half its size, #1726, `docs/design/studies/fires-packing/`; their `.meta` rewritten each bake, guid from the name); `--preview` writes
  `unity/Builds/pictures/X37/preview-<name>.png` (the sheet and four frames coloured by `Fire/FireHeat`'s ramp as the
  flipbook's shader does, clipped onto black) and, with ffmpeg on the path, a GIF and an MP4 of the loop. X41 made the
  bodies bolder: a heat `Contrast` (an S-curve about the middle) so a body reads near-solid with crisp edges, hotter
  and faster flows, six steps a frame where a fast flow would otherwise leave ripples, and a cooling floor on the
  torch so its tails die; `docs/backlog/pictures/X41/` has the old against the new and how each was measured. A loop's seconds are the recipe's `LoopSeconds` (torch 2, bonfire 4,
  meadow 3, ship 4), so a sheet plays at 64 / `LoopSeconds` frames a second. Tests `core/Tests.Look/FireBakeTests.cs`.
- **Doc:** `../../../../docs/islands-and-land.md`.
- **An ordinary island's plants** (#202): `IslandPlantShapes` (a file a group of kinds) from `PlantBrush`'s strokes, each at
  three levels; colours in the material library's `IslandPlantPalette` and, for
  the strange kinds, the beaches and the banks, `StrangePalette`. `PlantBrush.Gloss` makes what is drawn after it glint (glass, ice, crystal). `ReachOf` is the box a plant is culled by:
  `core/Tests.Look/IslandPlantShapesTests` holds every shape inside it. `ForestTree.shader`'s `_LitAlike` (0 but for these) lights
  a leaf's two sides alike; `Grass.shader`'s `_GrassLook.z` lets grass keep a patch's own colour.
- **How a plant lets light through (#1122):** `LeafGrowth`: a new kind gets its line there (`lets`, `wax`; the default is a tree's leaf). Its crown is measured from the vertices the wind moves by themselves (`sway.y`
  over 0), so a shape's wood must keep `sway.y` 0. Tree-sized crowns (`LeafStands`, by the size as it stands, for home's shapes are a metre wide and scaled) let some sun by their own lumps and have gaps in their
  shadow (`LeafGap`), so the sun lies in spots under them and the spots sway with the tree. `core/Tests.Land/LeafGrowthTests`.
- **Leaves with a drawn edge** (#1709, `-cut-leaves`, on in `-all-new`; low detail keeps the plants as they were): `Leaves/CutLeaves.cs` (the switch, the pictures' names, eight to a sheet, which stand alone, a corner's two
  packed numbers), `Leaves/CutPieces.cs` (the faces: `Spray`, `Strip`, `Hanging`, `Patch`), the sheets `Kit/SprayPaint*.cs`, the shader `Shaders/CutLeaf.shader`, its materials `Kit/Drawn/CutLeavesDrawn.cs`. A plant:
  `b.cut.Spray(...)` then `b.Lay(picture, tint, looseness)`; stems and trunks are stroked as ever, `Done` puts the leaves' faces last (`Shape.CutFrom`) and `Land/CutLeavesStood` draws the two parts with their two
  materials. All of one shape's leaves come from **one** sheet. Home's are in `IslandPlantShapesCrowns.cs` (`Head`, `FarCrown`, ferns) and `IslandPlantShapesGarden.cs` (bushes, canes, the flora's kinds).
- **The palms cut from the sheet** (#1709): `PalmCut` (trunk, nuts, feathers; `Shape.grew` says which way a frond grew), drawn by `PalmStand.Shapes.OfCut` with the trees' material and `CutLeaf.shader` under `CUT_PALM`; the lilies, orchids, creepers and the beach's own in
  `IslandPlantShapesPetals`; the fourth sheet, `Kit/SprayPaintPalms.cs`, stands alone from its first picture.
- **The other islands' plants with a drawn edge** (#1709, `-cut-leaves`): `IslandPlantShapes.Leafed(kind, shape, level, sheet)` (`IslandPlantShapesLeafed*.cs`, made with `LeafBrush`'s cards, pads, clumps and barked trunks), all of one
  look; `Make` stays the plain plant every rule, animal and save reads. The pictures are named in `Leaves/IslandLeaves.cs` (a sheet a kind of island), painted by `Kit/IslandSprayPaint.cs`, held two at a time by
  `Kit/Drawn/IslandLeavesDrawn.cs`. A new plant: its picture in `Needs`, its shape in `LeafedOf`; a low one that stands for several, its share in `StandsFor`. Tests `IslandPlantShapesLeafedTests`, `IslandSprayPaintTests`, `IslandLeavesTests`.
  `docs/design/studies/leaves-elsewhere/README.md`.
- **The forest island's near trees with a drawn edge** (474, `-cut-leaves`): `ForestLeafed.Of(kind)`, each the size of the `ForestShapes` tree it stands for, off the `LeafSheet.Forest` sheet (`Kit/IslandSprayForest.cs`); the spruce is `LeafBrush.Ridged` boughs. Drawn by
  `Land/ForestStand` within `ForestWholeTo` once the sheet is painted; the far shapes, the rules and low detail read `ForestShapes`. Tests `ForestLeafedTests`; `docs/research/looks/the-forest-has-leaves/README.md`.
- **Another sheet of leaves:** eight more names at the end of `LeafSpray`, its number in `CutLeaves.AloneFrom` (the first of its pictures that stands alone), its painter as a `partial` of `SprayPaint` in a file of its own, named in
  `Whole`'s switch, and a look in `CityLooks.CutSheets` in the same order (the kit's). A twig is one `TwigLook`. `CutLeavesDrawn.Paints` paints every sheet as the game starts: a sheet only some islands use should be left out there and
  asked for (`Painted`) before its island is raised. `SprayPaintTests` holds each picture's share of leaf; `core/Tests.Land/CutPlantsTests` a plant's size and triangles.
