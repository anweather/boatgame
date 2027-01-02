# The city's look (`Boat.CityLook`)

The great city's look (T111): the paving, the blocks, the fronts,
the furniture, the field walls, the hamlets and villages, the approach. Sealed: only `Scripts/City/` may name it (the lint).
It is not the city's plan (`../../IslandMaker/City/`), its scene (`../Scene/`) or the building kit it draws with (`../../Kit/`).

- **Faces:** none; the city's scene and its parts call it.
- **Its files:** `CityBlocks` lays the buildings (`KitOnGround` sets a recipe on the ground, `CityBlockSkin` the plain shapes, `CityMarketPlace` the market,
  `CityFronted` what counts as a fronted street). `CityFronts` runs the pieces laid between and before them, each a class over the one shared `CityPieces`
  (what is taken, the doorways, the tally): `CityOpenGround`, `CityWallLaid` (in `CityFronts.cs`), `CityPlants`, `CityStreetSides`. The order they run in is the look:
  each finds what the ones before it took. `CityWaysClear` says where furniture may stand and what lies on a way.
- **Paved streets** (#1769, `-paved-streets`, off): a city whose kit names a `paving` (chalk's) has its streets laid by `PavedStreets` (its pieces and who runs through where they meet; `PavedStreetsPacked` the kerbs and
  the one map of stones; `PavedStreetsMesh` the tiles, and `Replaces`, which takes `CityPaving`'s plain skins away). `StreetUpkeep` says how old and how kept a place is, from the plan; `StreetWeeds` which weeds are near an eye.
  Drawn by `../Scene/CityPaved` and `../Game/StreetWeedsShown`. The report and its pictures: `docs/research/looks/paved-streets/`; the bench: `tools/ashore-bench`, `--city paved`.
- **Squares lived in** (#1790, `-squares-lived-in`, off): `../../IslandMaker/Squares/` is the rule (`CitySquareSites` reads a site from the plan, `SquareLaying`, `SquareRows` and `SquareGrounds` lay it; no city's name in it, a village can hand it a
  `SquareSite` too), each city's pieces are `KitCity.squares` (`../../IslandMaker/City/ChalkSquares*`, `<City>Squares` over `SquareStuff` and `SquareForms`); `SquaresLaid` makes the meshes, the boxes and the water (`SquareWater`), and must be laid before the
  fronts and the furniture, which give way to it. A piece's lamps (`SquarePiece.lamps`) become lamp posts for `CityLamps`; its lit panes are `KitRecipe.Window`, as `Glow` shows only in a city with a `KitGlow`. Drawn by `../Scene/CitySquaresDrawn`; the people told by `../Game/SquaresTold` and `SquareCalls`. Tests `SquaresLaidTests`, its walker `SquareFeet`. Bench: `tools/ashore-bench`, `--city lived`;
  `ashorelaid.dll squares <seed> <key> <file>` says each square, its feet and its people in 20 s. The report: `docs/research/looks/squares-lived-in/`.
  A square laid by `SquaresLaid` lets go of its site's `level`: the squares live as long as their city, and through it they kept all of `CitySums`, 950 MB in chalk's city.
- **Squares of the city's own stuff** (#1790, brief 504): with the city's houses' switch (`KitBuildings.FlagOf`) `SquaresLaid` dresses each piece (`SquareKit.dress`, chalk's `ChalkSquares.Dressed`, else the city's own `dress`) and gives its widest looks their
  picture (`GrainWidest`, up to 20 a mesh, each a draw while the square is whole). What is sold goes in by `SquarePiece.Goods(board, lay)`; the test finds every good on its board by it. Lamps, panes and flames burn by `PostFlame` (one set of numbers, the game's and the
  bench's) and `../Game/Shaders/PaneLight.hlsl`; a player's build has each city's own night (`-town-nights`), so judge an evening with it on. A cone of flame shows both faces, so it is twice as bright as its number. The basin's water is kind 3 of `FallsWater.shader`.
- **Walls and cuts** (#1783, every city, no switch): `EarthworksLaid` stands one unbroken wall or cut face on each of the plan's earth runs (`../../IslandMaker/EarthRuns`), its ends turned into the hill.
  `StreetSteps` lays steps down a street where it is steeper than 1 in 4, and the same steps as plain solids (`Underfoot`), so the feet step on them; in a face of rock the small stairs are `HewnStairs`, cut out of the rock and trodden pale, and only the great ones wear the city's own steps. Both run in `CitySums`; they have tiles of 16 m of their own, whole to
  40 m, their courses only painted to 150 m, a plain ribbon past it (`CityHouses`).
- **Where two paved ways meet** (`PavedStreets.Meets`): the lesser is brought to the greater's height along its line and at its mouth; `Meetings` lists what is still apart, for the tests. A weed stands on the paving as it is drawn (`Drawn`).
- **Seven cities' houses (`-city-houses-whole`, on for everybody in the sixth play build, `-not city-houses-whole` leaves it out; #1785):** `KitCity.waiting` names the kinds a kit has but a city does not lay without its switch (`KitBuildings.FlagOf`:
  chalk has its own). With it `CityBlocks` lays them by three rules bone and chalk do not have: `KitDoorstep` (the floor clear of the ground, a house under its own raised
  street lifted to it on a causeway, steps down from a door), `CityAfloat` (hulls at their waterline, jetties at their bank, the hulks' walkways) and what stands in an open
  building drawn (`SeenInto`). A kit with `braced` has its loose parts held (`../../IslandMaker/City/KitBraces`). Count what stands wrong:
  `core/Islands houses-counted <city> 10 worst`; one kit's recipes: `houses-counted kinds <city>`. `CityHousesWholeTests`; `docs/research/looks/seven-cities-houses/`.
  Its stuff and its shut doors are put on last, by `DressPieces` (`../../IslandMaker/City/CityDress`, `SevenCitiesDress`: every kit look to its painted one, by street and age). Under the switch a stilt poor plot is
  a raft hut only within `TideLine` of the sea, a market moves off a raised street, and `CityAfloat` bends the hulks' walkways and moors empty hulls (`MooredShare`). `SevenCitiesDressTests`.
- **On its hill (707, `-city-on-its-hill`, off):** a kit with a `hill` (`HillLooks`; the cliff city's is `RookeryHill`) has its stair, ledges, yards and quay walled and lived in by `HillTies`, called last in `CityFronts.Lay`. Every piece goes through `HillTies.Stand`,
  which joins it to a tile that has a house, or lays nothing: that and few looks keep the draws down. Ask `city-draws` and `NoPlaceHolds ask 1/cliff` after a change. `docs/research/looks/cliff-city-on-its-hill/`.
- **Up close (#1785, brief 502):** a floor rises toward a street beside it (`../../IslandMaker/CityBeside`, `CityPlot.beside`, `lifted`), a chalk house's long walls are furnished where a street sees them (`CityPlot.seen`, `ChalkCitySides`), field and
  yard walls follow the ground (`ChalkCityFronts`, `KitCity.following`). A `GrownSkin` that shares a look with a painted wall carries no uvs, or the whole look loses its picture. `CityUpCloseTests`; `docs/research/looks/cities-joined/`.
- **May reference:** `Boat.World`, `Boat.Frame`, `Boat.Materials`, `Boat.LandPlan`, `Boat.IslandMaker`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`) and its drawer (`Boat.KitDrawn`, C164: `KitDrawn` and `KitLevels` were here, now `../../Kit/Drawn/`; the kit's paints and each look's material are the drawer's, through `MaterialFaces`).
- **Shaders:** none of its own; the kit's `Kit.shader` is the material library's (`../../Materials/Shaders/`), the city's own shaders are the game
  side's (`../Game/Shaders/`, R21). **Tests:** in the island maker's project (`core/Tests.Islandmaker/`:
  `KitMeshTests`, `CityBuildingsTests`, `KindPictureTests`, and `CityBlocksTests` and `CityPavingTests`, its Unity tests until #1548); none in Unity.
- **Prove a change:** `picked.mjs --run` (it runs the island maker's project), the lint, the city's workbench
  pictures (`tools/measure/city/kit.mjs`, the `city-kind` skill).
- **Gotchas:** a kind is drawn from its kit recipe and checked against its city's guide, one kind at a time.
- **Doc:** `../CLAUDE.md`, "Its assemblies"; `../../../../../docs/building-kit.md`.

## Worn ground (`-paved-streets`, #1790)

- `CityFloors` alone says what a street or place is floored with; a kit names its `floors`. `Worn` lays nothing: the ground itself is drawn worn (`CityTrodden`, `TroddenGiven.City`).
- Ask `CityUnderfoot.At` where feet stand, never the ground alone: boards, decks and flags add themselves to it as they are laid, so lay them before what stands on them.
- `StreetSides` puts things along a street into `CityFurniture`'s tiles and plants into `StreetWeeds`. A kit's things come from its `SquareStuff` (`StreetBeside`).
- The flag changes the island's ground and its plan, not only the look: every player needs it alike.
- `BENCH_CITY_FAULTS=1` with the bench counts the faults; `WornCityTests` holds them. `docs/research/looks/cities-ground/README.md` has the counts.
