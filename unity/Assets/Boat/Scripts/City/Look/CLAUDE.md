# The city's look (`Boat.CityLook`)

The great city's look (T111): the paving, the blocks, the fronts,
the furniture, the field walls, the hamlets and villages, the approach. Sealed: only `Scripts/City/` may name it (the lint).
It is not the city's plan (`../../IslandMaker/City/`), its scene (`../Scene/`) or the building kit it draws with (`../../Kit/`).

- **Faces:** none; the city's scene and its parts call it.
- **May reference:** `Boat.World`, `Boat.IslandMaker`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`) and its drawer (`Boat.KitDrawn`, C164: `KitDrawn` and `KitLevels` were here, now `../../Kit/Drawn/`; the kit's paints and each look's material are the drawer's, through `MaterialFaces`).
- **Shaders:** none of its own; the kit's `Kit.shader` is the material library's (`../../Materials/Shaders/`), the city's own shaders are the game
  side's (`../Game/Shaders/`, R21). **Tests:** in the island maker's project (`core/Tests.Islandmaker/`:
  `KitMeshTests`, `CityBuildingsTests`, `KindPictureTests`); its Unity tests in `Tests/`, its own test assembly `Boat.CityLook.Tests` (R26): `CityBlocksTests`, `CityPavingTests`.
- **Prove a change:** `picked.mjs --run` (it runs the city's look's own set, `CityLook`), the lint, the city's workbench
  pictures (`tools/measure/city/kit.mjs`, the `city-kind` skill).
- **Gotchas:** a kind is drawn from its kit recipe and checked against its city's guide, one kind at a time.
- **Doc:** `../CLAUDE.md`, "Its assemblies"; `../../../../../docs/building-kit.md`.
