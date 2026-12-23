# The city's own scene (`Boat.CityScene`)

The great city's scene (T114, C38): its ground, houses, lamps, people, its start and its weighed sums, laid from its plan;
and the test grounds drawn (C143: `TestGroundDrawn`, `TestGroundGrass`, `TestGroundScattered`, `TestGroundTrees`, `TestGroundSky`).
Sealed: only `Scripts/City/` and the Editor may name it (the lint).

- **Faces:** it reads the city's (`../Faces/`).
- **May reference:** `Boat.World`, `Boat.IslandMaker`, `Boat.CityLook`, `Boat.CityFaces`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`, `Boat.KitDrawn`), `Boat.Materials` (M03: people's skin and bone, `Swatches`; M04: people's hair and darker skin, the kit's paints and the city's walls and roofs through `MaterialFaces`).
- **Shaders:** none of its own (the city's, the test ground's too, are in `../Game/Shaders/`, R21). **Tests:** the island maker's
  project (`core/Tests.Islandmaker/`), the look's Unity tests (`../Look/Tests/`: `CityBlocksTests`, `CityPavingTests`). **Scene part:** the city's,
  `../Editor/CityPart.cs` and `CitiesPart.cs`, and the test ground's, `../Editor/TestGroundPart.cs`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref`.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the city's walk and pictures
  (`tools/measure/city/city.mjs <folder> --walk`).
- **Doc:** `../CLAUDE.md`.
