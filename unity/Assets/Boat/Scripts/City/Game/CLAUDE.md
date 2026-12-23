# The city's game side (`Boat.City`)

The great cities as the game has them (R21): the cities in the sailing world (`CitiesInWorld`: laid when their island is
raised, the sail-in jump), the city's boats (`CityBoats`), its doors and rooms shown (`CityIndoors`, `CityIndoorsShown`), its
lit windows (`CityWindowsShown`), its people's face (`CityPeopleFace`), the talk's towns (`TalkTowns`), where the views stand
in its scene (`CityViews`), the one file where the city's faces are filled (`CityFacesFilled`), and the starting village laid and drawn on the home island (C149:
`HomeVillageLaid`, `HomeVillageDrawn`, `HomeVillageLetGo`; #1556: `TalkTowns.Home`, `TalkTownsHome.cs`, the village as the talk's town with its 24 people). Not its look (`../Look/`),
its faces (`../Faces/`), its own scene (`../Scene/`) or its measurers (`../../Measure/`: `CityWalk`, `CityVisit`, `CityChecks`, `PassageHelm`, in `Boat.Measure`).

- **May reference:** `Boat.World`, `Materials`, `LandPlan`, `Paths`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Look`, `Land`, `IslandMaker`, `Boats`,
  `Talk`, `Goals`, `BoatPlan`, `CityKindFaces`, `CityKinds`, `CityLook`, `CityFaces`, `CityScene`, `MadeIslands`, `Kit`, `KitDrawn`; no package (its `.asmdef`, held to
  `tools/work/modules.txt` by the lint). It names nothing of the game's assembly (0 upward crossings).
- **Shaders:** `Shaders/`: `DoorwayDark`, `CityWindows`, `FarLights`, `PersonFade` (the city's scene draws with them too,
  found by name), and the test grounds' `TestGround`, `TestGroundWater` (`TestGroundSurface.hlsl`). **Tests:** the city's core tests are the island maker's (`core/Tests.Islandmaker/`); `CityBlocksTests` in
  the look's `../Look/Tests/` (`Boat.CityLook.Tests`, R26); its own, `Tests/` (`Boat.City.Tests`): `CityBoatsTests` (B423). **Scene parts:** `../Editor/`: `CitiesPart`,
  `CityPart`, `TestGroundPart`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref` (the workbench's, `WorkbenchPart`, is the kit's, `../../Kit/Editor/`) (`CityPart` stands the player by the land's
  crew face, `ILandCrew`).
- **Prove a change:** the lint, `node tools/make/compile.mjs build`, `node tools/measure/city/visit.mjs <folder> --sail-in
  bone:13`, `node tools/measure/city/city.mjs`.
- **Doc:** `../CLAUDE.md`.
