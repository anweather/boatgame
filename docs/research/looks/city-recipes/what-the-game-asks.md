# What the game asks today's planner for (#1794): the next brief

Read from the code on 28 December. Nothing here was changed.

## Who calls it

| Caller | Asks | For land first |
|---|---|---|
| `IslandMaker.Tread` (from `Settle`) | `CityLayouts.Lay(shape, sites, site, order)`, once an island with a city | the one door. Land first needs the island *before* its paths and sites are laid, for it wears the ground and picks its own place; here both are done already |
| `TownPlans` | the same, twice when a town does not fit | the towns round the five cities; see [the-rest.md](the-rest.md) |

The order (`CityOrder`) brings the theme, the name, the weather's way, a key and how many houses. A recipe has all but the key and the weather. `WorldSites.OrderOf` makes the order; it would pick the recipe by the theme's id.

## What is read of the plan, and is not given yet

`FreshCity.Plan` is the same `CityPlan`. Some forty files outside the planner read it. These parts are empty in ours:

| Part | Who reads it | What is missing in play |
|---|---|---|
| `slip`, `shipyard` | `ShipAtCities`, `CityBoats`, `SlipInPlay`, `CitySums`, `CityScene`, `TalkTowns` | **the ship cannot be ordered**; no slip, no yard. First to do: the city nearest home must have one |
| `signs` | `CityHouses`, `TalkTowns` | no street or shop signs |
| `waterfront` | `CityGround`, `PavedStreets`, `CityFurniture`, `CitySums` | no built quay wall along the shore, only the landing |
| `open` | `CityOpenGround`, `CityPaving`, `TalkTowns` | no kitchen gardens and yards between plots |
| `stairs` | `CityStairs` | none needed so far: our stairs are streets, drawn by `StreetSteps` |
| `reach`, `places` | `CityScene`, `NewHomeInPlay` | the shore's line for the drawing; the count of squares |

The city's wall is laid by today's `CityWalls.Lay` on our plan. 505 saw it in no picture.

## The island round the city

- **Hinterland** (`Hinterland.Lay`): farms, villages and field walls are laid after the city from the plan. Not tried on ours.
- **The ground.** Ours is handed to the shape as two functions (`IslandShape.given`, `givenWet`). Whether the island cache (`IslandsKept`) can write and read them back was not tried. Its key must also hold the recipe, or a changed recipe gives the old city.
- **The mud flats** make the sea shallow up to 210 m out. The sea's own map of its floor, the beaches, the chart and the far shape are asked elsewhere; not tried.
- **Which island.** Ours are made to suit (`FreshIsland`: size, height, landform). The world's five city islands are rolled. Either the recipe has its say when they are made, or the planner must take what it gets; on 14 cone islands one took no city.
- **Seconds.** A city with its land takes 1.5 to 4 s here; today's took 12 on the same island (505).

## Saves

A city already in a save would lie elsewhere. That is for the user to say.
