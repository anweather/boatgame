# The city's look (`Boat.CityLook`)

The great city's look (T111): the paving, the blocks, the fronts,
the furniture, the field walls, the hamlets and villages, the approach. Sealed: only `Scripts/City/` may name it (the lint).
It is not the city's plan (`../../IslandMaker/City/`), its scene (`../Scene/`) or the building kit it draws with (`../../Kit/`).

- **Faces:** none; the city's scene and its parts call it.
- **Its files:** `CityBlocks` lays the buildings (`KitOnGround` sets a recipe on the ground, `CityBlockSkin` the plain shapes, `CityMarketPlace` the market,
  `CityFronted` what counts as a fronted street). `CityFronts` runs the pieces laid between and before them, each a class over the one shared `CityPieces`
  (what is taken, the doorways, the tally): `CityOpenGround`, `CityWallLaid` (in `CityFronts.cs`), `CityPlants`, `CityStreetSides`. The order they run in is the look:
  each finds what the ones before it took. `CityWaysClear` says where furniture may stand and what lies on a way.
- **Seven cities' houses (`-city-houses-whole`, off; #1785):** `KitCity.waiting` names the kinds a kit has but a city does not lay without its switch (`KitBuildings.FlagOf`:
  chalk has its own). With it `CityBlocks` lays them by three rules bone and chalk do not have: `KitDoorstep` (the floor clear of the ground, a house under its own raised
  street lifted to it on a causeway, steps down from a door), `CityAfloat` (hulls at their waterline, jetties at their bank, the hulks' walkways) and what stands in an open
  building drawn (`SeenInto`). A kit with `braced` has its loose parts held (`../../IslandMaker/City/KitBraces`). Count what stands wrong:
  `core/Islands houses-counted <city> 10 worst`; one kit's recipes: `houses-counted kinds <city>`. `CityHousesWholeTests`; `docs/research/looks/seven-cities-houses/`.
  Its stuff and its shut doors are put on last, by `DressPieces` (`../../IslandMaker/City/CityDress`, `SevenCitiesDress`: every kit look to its painted one, by street and age). Under the switch a stilt poor plot is
  a raft hut only within `TideLine` of the sea, a market moves off a raised street, and `CityAfloat` bends the hulks' walkways and moors empty hulls (`MooredShare`). `SevenCitiesDressTests`.
- **May reference:** `Boat.World`, `Boat.IslandMaker`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`) and its drawer (`Boat.KitDrawn`, C164: `KitDrawn` and `KitLevels` were here, now `../../Kit/Drawn/`; the kit's paints and each look's material are the drawer's, through `MaterialFaces`).
- **Shaders:** none of its own; the kit's `Kit.shader` is the material library's (`../../Materials/Shaders/`), the city's own shaders are the game
  side's (`../Game/Shaders/`, R21). **Tests:** in the island maker's project (`core/Tests.Islandmaker/`:
  `KitMeshTests`, `CityBuildingsTests`, `KindPictureTests`, and `CityBlocksTests` and `CityPavingTests`, its Unity tests until #1548); none in Unity.
- **Prove a change:** `picked.mjs --run` (it runs the island maker's project), the lint, the city's workbench
  pictures (`tools/measure/city/kit.mjs`, the `city-kind` skill).
- **Gotchas:** a kind is drawn from its kit recipe and checked against its city's guide, one kind at a time.
- **Doc:** `../CLAUDE.md`, "Its assemblies"; `../../../../../docs/building-kit.md`.
