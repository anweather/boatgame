# A city of lashed hulks, water first (`Boat.HulkCity`, #1794)

A town of old ships planned for the water it lies in, from a recipe (`Resources/HulkRecipes/<kind>.json`); how to make one: `docs/work/make-a-city.md`, "A city that floats".
In the game with `-land-first` (off): `docs/work/ships-in-the-world.md`. It is not the land cities' planner (`../FreshCity/`, whose reading of an island it asks), nor today's city of hulks (`CityPatterns.Hulks`), nor
the hulk landing (`../IslandMaker/City/Villages/HulkLanding`), a quarter laid by hand, whose ships, brows, rafts and swell it uses.

| Step | File | Gives |
|---|---|---|
| the recipe | `HulkRecipe`, `HulkRecipeRead` | every value with its default, what it is (`Held`) and its bounds; a mistake told with its line |
| 1 the water | `HulkWater` | depth, how much of the open sea's swell gets round the island to a place and from where; the best place |
| 2 the pack | `HulkPack` | the flagship and her ring, rows on the bend of the swell's crests (`HulkFan`), streets, lanes, the walk round the outside |
| 3 the ships | `HulkBerths` | which hull lies where, its door, mast and people |
| 4 the lee | `HulkLeeSide` | the quay, a ship's berth, the basin with its mouth and bridge, the fires on a float, boats, places |
| 5 over the decks | `HulkHighWay` | two gangways, planks from deck to deck; down also by the ladder in any ship of the row |
| 6 what stands between | `HulkWorks` | rafts, brows, planks, lashings, lamps, sails, water, goods, at a moment of the swell |
| the ship over the street | `HulkThrough` | a dead hull sawn open at stern and bow, the main street and its stalls inside her; how she stands on the swell |
| berths for everybody | `HulkYards` | a hulk grown over with grass, a deck for play, gardens in old boats, tubs of green along the rows; which and where the recipe's `yards` say |
| the way ashore | `HulkShoreWalk` | a walk on casks to the nearest beach, if one is near enough |
| who is out | `HulkFolk` | people by the hour |
| what it promises | `HulkPromises`, `HulkNetRounds` | ships clear and with water under them, every door walked to by more than one way, nothing torn at sixteen moments of the swell |
| into the game's world | `HulkCitiesFirst` | the ships' kind behind the land cities' door (`ILandFirst`), the other kinds handed on |
| told as a city | `HulkTold` | the `CityPlan` every reader asks: ways as streets, ships as plots; `ShipsAt` in it is all that is kept of the ships |
| her bodies | `HulkBodies`, `HulkDock` | from `ShipsAt` again: each ship, deck's section, plank and boat a `ShipBody` with a place and a turn of its own; the breaking yard |
| steps out of a nook | `../IslandMaker/City/HulkSteps` (`ShipsMade.stepped`) | hatch covers on casks where a deck between houses would hold whoever drops in from a roof (brief 619) |

`HulkCity` runs them all. `node tools/cities/make-city.mjs hulks` makes its sheet.

- **Its frame:** the pack is laid as `HulkLanding` is: the flagship at `FlagAt`, z up is the lee, the swell comes from low z. `HulkWater.Place` sets that frame on the sea (`World`, `Way`, `Turn`). A row's place is told by `HulkFan` (metres along it, and z).
- **Its faces:** `LandFirst.By` (filled by `InPlay/HulksFirstInPlay`). Drawn, stood on and lit by `../City/Scene/ShipsLaid` and `ShipsDrawn`, walked by `../City/Game/ShipCityInPlay`.
- **A body is moved by its `at` and `turn` alone:** its shapes, solid, lanes and lamps are in its own frame, level with the water under its middle. Keep it so: the swell will pose them.
- **May reference:** `Boat.World`, `Boat.FreshCity`, `Boat.Kit`, `Boat.IslandMaker`. No scene, no Unity component, any thread. **Shaders:** none.
- **Make a ship by `HulkLandingKit.Make(b, plan)`:** her gangway gaps and shut ports are read from that plan, and without one from the hand-laid quarter's.
- **A ship's name carries who lives in her** (`HulkHousehold`); a second of a name is `name#1`.
- **Prove a change:** `core/Tests.Hulkcity`, `core/Tests.Integration.Islands` (`ShipCity`: in the world, walked, lived in), then the sheet. **See it:** `node tools/ashore-bench/bench.mjs draw 1 hulks <folder> --recipe <file> --houses --plants --eyes f1,f2`; `BENCH_SWELL=0.25` is a moment of the swell.
- **Doc:** `docs/research/looks/city-of-hulks/README.md`.
