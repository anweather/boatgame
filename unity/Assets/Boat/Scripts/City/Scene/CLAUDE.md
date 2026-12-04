# The city's own scene (`Boat.CityScene`)

The great city's scene (T114, C38): its ground, houses, lamps, people, its start and its weighed sums, laid from its plan.
Sealed: only `Scripts/City/` and the Editor may name it (the lint).

- **Faces:** it reads the city's (`../Faces/`).
- **May reference:** `Boat.World`, `Boat.IslandMaker`, `Boat.CityLook`, `Boat.CityFaces`, `Boat.Materials` (M03: people's skin and bone, `Swatches`; M04: people's hair and darker skin, the kit's paints and the city's walls and roofs through `MaterialFaces`).
- **Shaders:** none of its own (the city's are in `Assets/Boat/Shaders/` until the city is cut, R21). **Tests:** the island maker's
  project (`core/Tests.Islandmaker/`), the city's Editor tests (`../Editor/CityBlocksTests.cs`). **Scene part:** the city's,
  `../Editor/CityPart.cs` and `CitiesPart.cs`, still the game's Editor code.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the city's walk and pictures
  (`tools/measure/city/city.mjs <folder> --walk`).
- **Doc:** `../CLAUDE.md`.
