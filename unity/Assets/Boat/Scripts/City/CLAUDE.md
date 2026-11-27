# City: a great city in play

The nine cities are planned in the core (`../IslandMaker/CLAUDE.md`: `CityLayouts.Lay` makes `IslandSites.city`, a
`CityPlan`; C35 to C37). This folder draws one in play. The `city` module uses `world landplan save sky far sea look land
islandmaker boats`; `menu` uses it (the Debug page's row); the player's code never names it (the curator's ruling): the city stands the player through `LandCrew`, the face the player fills for the land, and its walker (`CityWalk`) is in the `measure` module (`tools/work/modules.txt`).

## Its own scene first (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first")

- **The scene:** `Scenes/Modules/City.unity` (`ModuleScenes`' "City", laid by `Boat > Build Sailing Test` beside the
  sailing test and in the build's scene list): the game's own sky, sea, under the sea, clouds, islands, building kit
  (`Land/Editor/KitPart`, split from the village's part), boats, boat physics, camera, player, helm, sound, robot figure
  and net, and the city's part (`Editor/CityPart`, `Wanted` false, so never in the sailing test). No village, no start
  and no sand; the own rafts' part brings the ship.
- **Into it:** a build or the Editor started with `-city` goes there once the first scene loads (`CityStart`); the Debug
  page's "The city of bone, in its own scene" goes there alone and "Back to the world" comes back (a new start).
- **`CityScene`:** on waking it has the island maker hand the islands' plan only the city's island (`MadeIslands.Only`,
  `IslandPlan.SourceAlone`: no home, wreck or forest island either) on its seed: the city of bone on seed 13 (`Seed`,
  `Theme`; the core's `CityPlanTests` use it), Mawas. The island maker makes only what lies near the view, so the raft
  and the player are put `OffshoreOff` (150 m) past the island's reach first; once its plan is made the raft is laid
  alongside the quay's end and the player stood at the quay's middle facing the city (through `LandCrew`), so
  the island is raised round them; then the city's ground is laid `StreetsAFrame` (12) streets a frame, and the player
  stood on the quay again.
- **The ground (`CityPaving`, plain; `CityGround` draws it):** every street a ribbon a few centimetres over the
  island's own ground, as wide as its way, sampled every 2 m, paved (the kit's stone) for main streets and streets,
  trodden earth for lanes; left out where its ground is under `DryAbove` (0.6 m) over the sea, where the waves run up
  (`wet` counts those metres); squares a grid over their area; the quay a plank deck from 4 m inland of its landing out
  to its end (`CityPaving.QuayLine`) at the plan's freeboard (1.5 m over the sea), 8 m wide, solid (a box collider), on
  piles to the bed. The streets have no collider of their own: the island's ground is under them.
- **The streets kept bare (`../IslandMaker/CityBare`):** the island maker gives a city island's plan a mask of its
  streets (1 m cells, each street's width and 1.5 m beside, `IslandPlan.bare`, in the island's frame) when it makes it,
  so the grass (`Look/GrassPlan.Clear`), the rocks (`IslandRocks`, a rock's middle and 2.5 m round) and the beach and
  inland plants keep off them from the first raising.

## Seen (Mac, Editor; `tools/measure/city/city.mjs <folder> [--walk]`)

- Mawas (bone, seed 13): 224 streets, 13.6 km, no squares in its plan, 328 plots; laid over 21 frames; 1.1 km of street
  left out under 0.6 m (its main street, Pel Street, 48 m by the water near the island's middle, lies on ground 0.1 to
  0.3 m over the sea: the core's plan, a question for the curator).
- The pictures: from the sea 1 km and 300 m off the quay's end, from the quay, down the main street and the highest
  back lane, from 250 m above (`unity/Builds/pictures/C38/`).
- The walk (`CityWalk`, a measurer): from the quay along the core's route (`CityNetwork.Route`) to the place farthest from the
  market and on to the place farthest from that (`CityNetwork.Farthest`; 1,652 m apart by the streets, the core's
  `CityPlanTests.TheRouteBetweenTheCitysTwoFarthestPlacesIsItsWalk`).

- The boats at the quay (`city.mjs --boats`, `CityScene.LayAtQuay`; the scene holds the own rafts' part for the ship):
  the raft, the canoe and the ship each laid alongside the quay's end and stepped ashore from (walked and jumped for the
  quay's deck) 5 of 5; the ship reaches 2.2 m under the sea in water 3.6 m deep at its shallowest along her.
- The slowest frames, named (not yet held; `CityScene.Watch`, a build started with `-city -city-walk` walks the route by
  itself, `CityWalk.RouteOf`; Mac build at 2560x1440): arriving 821 ms at 0.6 s, the raft moved 100 km to the island
  (`Boat.LateUpdate` 418 ms, the sky's cells 201 ms); after arriving 946 ms at 309 s with our own parts at 27 ms (the
  hulls' step), the rest outside our code; on this Mac most frames are over 16.6 ms at 2560x1440 (its graphics card; the
  bar is the PC's, C40).

## Not yet

- Buildings (C39), arriving under 16.6 ms and two players
  (C40); the city in the world (after the user has walked the scene).
