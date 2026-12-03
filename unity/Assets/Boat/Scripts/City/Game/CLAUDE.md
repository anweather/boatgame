# The city's game side (`Boat.City`)

The great cities as the game has them (R21): the cities in the sailing world (`CitiesInWorld`: laid when their island is
raised, the sail-in jump), the city's boats (`CityBoats`), its doors and rooms shown (`CityIndoors`, `CityIndoorsShown`), its
lit windows (`CityWindowsShown`), its people's face (`CityPeopleFace`), the talk's towns (`TalkTowns`), where the views stand
in its scene (`CityViews`), and the one file where the city's faces are filled (`CityFacesFilled`). Not its look (`../Look/`),
its faces (`../Faces/`), its own scene (`../Scene/`) or its measurers (`../City*.cs`, `../PassageHelm.cs`, the game's
assembly until the measurers are cut).

- **May reference:** `Boat.World`, `LandPlan`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Look`, `Land`, `IslandMaker`, `Boats`,
  `Talk`, `Goals`, `BoatPlan`, `CityLook`, `CityFaces`, `CityScene`, `MadeIslands`; no package (its `.asmdef`, held to
  `tools/work/modules.txt` by the lint). It names nothing of the game's assembly (0 upward crossings).
- **Shaders:** `Shaders/`: `DoorwayDark`, `CityWindows`, `FarLights`, `PersonFade` (the city's scene draws with them too,
  found by name). **Tests:** the city's core tests are the island maker's (`core/Tests.Islandmaker/`); `CityBlocksTests` in
  `Editor/Tests/` (allowed to name the look by the lint's `Sealed` row). **Scene parts:** `../Editor/`: `CitiesPart`,
  `CityPart`, `WorkbenchPart`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref` (`CityPart` stands the player by the land's
  crew face, `ILandCrew`).
- **Prove a change:** the lint, `node tools/make/compile.mjs build`, `node tools/measure/city/visit.mjs <folder> --sail-in
  bone:13`, `node tools/measure/city/city.mjs`.
- **Doc:** `../CLAUDE.md`.
