# A city's paper map

A great city's layout is drawn on a paper map before the game lays it (the ruling "Bone's layout on a paper map",
C131 to C134; the glossary's **paper map**).

## The export (C131)

`node tools/city/plan-export.mjs [seed] [city] [folder]` (bone, seed 13, into `world/cities/bone/plan/` by default; about
20 s with the island tool's build) runs the island tool's `planexport` (`core/Islands/PlanExport.cs`) and writes:

| File | What it holds |
|---|---|
| `island.json` | the island's grid (`x0`, `z0` the north-west cell's middle, `cell` metres, `width`, `height`; x east, z north, row 0 the north edge), the heights' scale (`lowest` + value x `step` metres), sea level 0, the quay, its seaward end, the anchorage, the landings, the market and the wind |
| `heights.png` | the island's ground before the city is laid (`IslandMaker.Fitted`), 16-bit grey, a cell a pixel: the ground a new layout is drawn and checked on |
| `heights-today.png` | the same cells as the game lays them with today's city (its streets cut in, its banks, terraces and raised shore): the ground today's plan is judged on |
| `ground.png` | the same cells coloured by the biome's ground looks (beach, low, mid, high, cliff), the sea by its depth |
| `plan.json` | the city as the core lays it today: every street (name, kind, rank, half width, grade, steps, its points with heights), the areas (the market, places, joints), quarters, plots, the great building, the shipyard, stairs, the wall's runs, gates and towers, the waterfront |
| `rules.json` | the rules a layout is checked by, the core's own numbers: each kind's width and steepest grade (main 0.08, street 0.12, lane 0.2: `CityLayouts.GradeOf`), `walkable` (the steepest ground a walker climbs, `HillPath.Walkable`: a street end facing ground steeper than it ends at a cliff), `streetSteepest` (the lane's grade, the steepest a street keeps without steps), `cliff` (`CityPlans.CliffSlope`), `cut` and `fill` (the deepest cut and highest fill a street is laid in, `WayFinder`), the stair (riser, tread, its pitch, width, most steps a flight: `TerraceStairFit`), the squares' sizes, the terrace and the plot |

`PlanExportTests` (core, the island maker's tests) holds the committed heights to the core's at 100 sampled cells and the
rules file's numbers to the core's; `plan-export.test.mjs` the command's arguments and that the files parse.
