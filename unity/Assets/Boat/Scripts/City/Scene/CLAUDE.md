# The city's own scene (`Boat.CityScene`)

The great city's scene (T114, C38): its ground, houses, lamps, people, its start and its weighed sums, laid from its plan;
and the test grounds drawn (C143: `TestGroundDrawn`, `TestGroundGrass`, `TestGroundScattered`, `TestGroundTrees`, `TestGroundSky`).
Sealed: only `Scripts/City/` and the Editor may name it (the lint).

- **Faces:** it reads the city's (`../Faces/`).
- **May reference:** `Boat.World`, `Boat.IslandMaker`, `Boat.CityLook`, `Boat.CityFaces`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`, `Boat.KitDrawn`), `Boat.Materials` (M03: people's skin and bone, `Swatches`; M04: people's hair and darker skin, the kit's paints and the city's walls and roofs through `MaterialFaces`).
- **Shaders:** none of its own (the city's, the test ground's too, are in `../Game/Shaders/`, R21). **Tests:** the island maker's
  project (`core/Tests.Islandmaker/`), the look's `CityBlocksTests` and `CityPavingTests` there too (#1548). **Scene part:** the city's,
  `../Editor/CityPart.cs` and `CitiesPart.cs`, and the test ground's, `../Editor/TestGroundPart.cs`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref`.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the city's walk and pictures
  (`tools/measure/city/city.mjs <folder> --walk`).
- **Doc:** `../CLAUDE.md`.

## The town in the caps in play (-cap-town)

- **The way it goes:** `../Game/CapTownInWorld` hands the isle (`MadeIslands/CapTownIsle`, `IslandPlan.CapsIsle`: one more fixed island,
  at -3500, -3500) to the islands' plan before the scene loads and reads the town from `CapTown/town.bin` beside the game
  (`CapTownKept`, about a second; with no file it is made there and then, most of a minute); when the isle is raised,
  `CapTownLaid` lays it, a few milliseconds a frame. Everything is in the test ground's own metres from `CapTownIsle.Corner`.
- **`town.bin` is not in git and goes stale:** after any change to the town's plan, kits, people or lamps run
  `node tools/make/cap-town.mjs file` (15 s), or the build shows the old town. A changed layout of the file: raise `CapTownKept.Format`.
- **Draws:** `CapTownLot` merges a cell's looks by sheen (matt, shell, wet) and by indoor shade, coloured from one palette; a
  look with a picture of its own (`Plait`) stays apart, and what glows (`_KitGlow`). 2,600 draws became about 320.
- **Solids:** the drawn triangles but moss and the small growth under a great cap (`KitMesh.Skin.soft`: a recipe with a canopy, `GrownShown.Whole`), up to 14.5 m.
- **Ground:** `CapTownGround` in tiles of 32 m, half a metre fine near; below 0.4 m it dives under the isle's own ground, which draws the shore.
- **Feet:** `TownWalk.Here` says where one walks as in a town; `Play/TownStride` holds the rules, `Play/SailorTown` Unity's character
  controller. The stair up a great cap's stem and its well in the landing: `IslandMaker/City/CapStemStair`.
- **Light:** `CapTownHours` by the hour; `-cap-town-start` opens the game on the quay on a fair evening held (`StartPlace`).
- **Prove a change:** `CapTownPlayedTests`, `TownStrideTests`; `node tools/measure/city/cap-town-try.mjs <try file> <folder>` walks a script in
  the build (go, keys, jump, wander, shot, fps) and says where the player stuck; `node tools/make/cap-town.mjs play <folder>` makes the folder to double-click.
