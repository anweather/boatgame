# A city's paper map

A great city's layout is drawn on a paper map before the game lays it (the ruling "Bone's layout on a paper map",
C131 to C134; the glossary's **paper map**).

## The export (C131)

`node tools/city/plan-export.mjs [seed] [city] [folder]` (bone, seed 13, into `world/cities/bone/plan/` by default; about
20 s with the island tool's build) runs the island tool's `planexport` (`core/Islands/PlanExport.cs`) and writes:

| File | What it holds |
|---|---|
| `island.json` | the island's grid (`x0`, `z0` the north-west cell's middle, `cell` metres, `width`, `height`; x east, z north, row 0 the north edge), the heights' scale (`lowest` + value x `step` metres), sea level 0, the quay (the layout's quay square where the folder holds a `layout.json`, `quayFrom` saying which, the city's own as `planQuay`; B380), its seaward end, the anchorage, the landings, the market and the wind |
| `heights.png` | the island's ground before the city is laid (`IslandMaker.Fitted`), 16-bit grey, a cell a pixel: the ground a new layout is drawn and checked on |
| `heights-today.png` | the same cells as the game lays them with today's city (its streets cut in, its banks, terraces and raised shore): the ground today's plan is judged on |
| `ground.png` | the same cells coloured by the biome's ground looks (beach, low, mid, high, cliff), the sea by its depth |
| `plan.json` | the city as the core lays it today: every street (name, kind, rank, half width, grade, steps, its points with heights), the areas (the market, places, joints), quarters, plots, the great building, the shipyard, stairs, the wall's runs, gates and towers, the waterfront |
| `rules.json` | the rules a layout is checked by, the core's own numbers: each kind's width and steepest grade (main 0.08, street 0.12, lane 0.2: `CityLayouts.GradeOf`), `walkable` (the steepest ground a walker climbs, `HillPath.Walkable`: a street end facing ground steeper than it ends at a cliff), `streetSteepest` (the lane's grade, the steepest a street keeps without steps), `cliff` (`CityPlans.CliffSlope`), `cut` and `fill` (the deepest cut and highest fill a street is laid in, `WayFinder`), the stair (riser, tread, its pitch, width, most steps a flight: `TerraceStairFit`), the squares' sizes, the terrace and the plot |

`PlanExportTests` (core, the island maker's tests) holds the committed heights to the core's at 100 sampled cells and the
rules file's numbers to the core's; `plan-export.test.mjs` the command's arguments and that the files parse.

## The planner (C132)

`tools/city/planner.html` is the paper map: one HTML file, no build, no script from elsewhere. Opened from a local web
server at the repository's root (`tools/city/planner.html`) it loads bone's export by itself (`?export=<folder>` for
another, `?layout=today` to start from today's plan, `?layout=empty`); opened as a file, as a claude.ai artifact or on a
website it asks for the export's files by a file chooser or a drop (a folder can be dropped too).

- **The map:** the ground image shaded by the heights' relief, contours every 2 m (darker every 10 m) and the coast, and
  the slope for a main street, a street or a lane by the rules: walkable for that kind (to its grade), needs a stair (to
  the stair's pitch, 55%), too steep for a stair (to the walkable slope, 60%), a cliff to a walker (beyond). The ground is
  the island before the city (a new layout's) or as laid today (today's plan's).
- **The layout:** streets as lines by kind (main, street, lane), squares, districts as painted areas, edges (wall,
  shore, terrace, ridge, water), landmarks (the great building among them) and gates. Tools: Select (tap, drag the
  handles, double-tap a street to add a point, Delete), a tool for each thing; points snap to streets; undo and redo.
  A street's stretches are listed with their grade and check, each can be marked a stair, and each end can be given its
  reason.
- **The checks, live:** each stretch steeper than its kind not marked a stair, steeper than a stair, cut deeper or raised
  higher than the rules let a street, or running into the sea; each street end that meets no street, square, gate,
  landmark or the quay and faces a cliff (ground steeper than the walkable slope within 15 m ahead) or the sea, without a
  reason; each gate on no main street; and the five as a checklist (paths in order with a main street from the quay to
  the great building (the quay is the layout's quay square where it has one, else the export's: the paper layout decides
  bone's quay, B380), edges, two or more named districts, two or more squares where three arms of street meet, the great
  building and another landmark).
- **Today's plan** (the button) is the starting proposal: its streets by rank, the market and places as squares, the
  quarters as districts (round their plots), the wall as an edge, its gates, the great building and the shipyard as
  landmarks.
- **Saving:** Save layout writes `layout.json` (the browser's file saving where it has it, else a download); Open layout
  reads one back. The page keeps a draft in the browser's storage and offers it next time.

The layout's format (`"format": "boatgame-city-layout"`, version 1), metres in the export's frame (x east, z north),
numbers to 0.1 m: `streets` (`id`, `name`, `kind` main, street or lane, `points`, `stairs` the stretches laid as stairs
by their index, `ends` the reasons at its start and end), `squares` (`kind`, `at`, `radius`), `districts` (`use`,
`colour`, `points`), `edges` (`kind`, `points`), `landmarks` (`kind`, `at`), `gates` (`at`), and `notes`.

`planner.test.mjs` runs the page's own logic (`planner-core.mjs` takes it out of the page): a layout edited, saved and
loaded back is equal; stairs keep their stretches; the checks. `node tools/city/planner-pictures.mjs <folder>
[today|layout|both]` takes the pictures headless (Playwright's Chromium, the page served from a local port) with the
checks' counts (`counts.json`).
