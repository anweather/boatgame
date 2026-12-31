# A fresh city, land first (`Boat.FreshCity`, #1792)

A great city planned on worn land in the user's order (D68), each step a plain class whose result can be drawn alone. What makes a kind
itself is its recipe (`Resources/CityRecipes/<kind>.json`); how to make one: `docs/work/make-a-city.md`. The game asks for it only with `-land-first` (#1794; `LandFirstCities`, `InPlay/HulksFirstInPlay`; the island maker's side is `IslandMaker/LandFirst/`, and `docs/work/land-first-in-the-world.md` says what is true today). It is above the island maker and uses its parts; it does not use `CityLayouts`, `CityPatterns` or
anything that lays today's plan.

| Step | File | Gives |
|---|---|---|
| 1 the land | `FreshIsland`, `FreshLand` | an island's hills, then years of water over them (`LandPlan/Erosion`); `TideFlats`: mud and creeks for a city in the tide |
| 2 the land read | `LandRead` | slope, streams and what they flood, ridges, lee, ships' water, the best harbour |
| 2b life, only with `-life-first` (#1807) | `LivingLand`, `GrownPatches`, `LivingHerds`, `LivingTold` | what grew and lived before the city: water, soil, sun, salt and grazing, six kinds of growth, great old trees, the herds' places and tracks; told as `GrownLand` for the planting. `LivingAsked` is what the planner asks of it (no living land: answers that change nothing), `LivingChanged` what people made of it. A town's recipe may name what grows where its way out goes (`town.seeks`), and a way laid only with the switch (`afterLife`); a ground may want its fields elsewhere (`LandLife.FieldsHigh`: the bird cliff's, over the brow). Fields are whole plots then (`Districts.FieldsRound`, `FieldPatch.Squared`), each its own crop (`IslandMaker/LivedCrops`) |
| 2b by kind of ground | `LandLife` (the green downs, and the default), `LifeOnLava`, `LifeInMud`, `LifeOnSalt`, `LifeAmongBones`, `LifeOfBirds`, `LifeOnAHide`, `LifeUnderCaps` | a ground's table: what grows where, its great old things and their reasons, its beasts, what its works stand by, what is kept clear, what people plant; the caps and the whales come from here with the switch or without. One object serves every island: what a table works out for one goes in `LivingLand.own`. Its plants: `LandPlan/PlantRulesLivingKinds`; its colours: `IslandMaker/IslandGroundCoversLiving`, read through `LivedTones`. `LivingAnswers`: which places lie where they do because of it, set beside the city without |
| 3 districts | `Districts` | the few places the rest hangs on, then rough shapes, each with its reason in one line |
| 4 main ways | `MainWays` | the easiest ways between them, bridges |
| 5 the ground levelled | `Levelled`, `FreshTerraces` | courts, terraces for rows of houses, a level strip beside each way as far as it is worth it, the walls |
| 6 side streets | `SideStreets` | loose ends led on, lanes between rows, one piece, a reason at every corner and end |
| 6b where ways meet | `MeetingHeights`, `StairLandings`, `Aslant` | two ways that lie over each other at one height, the greater keeping its own (a town is handed its city's ways and ground, `TownSite.AsLeft`); a landing where a street comes to a climbing way; in a face of rock no lane that lies half inside the way it joins. Walk it: `E1794 walk <world>` |
| 7 plots | `FreshPlots` | the works on the best front, greens, homes round the squares and along the streets at their height, no more in a district than `FreshTerraces.Homes`; then `FreshBanks`: walls too low to matter taken out, steps without a wall spread into banks |
| 8 life | `FreshLife` | the whole told as a `CityPlan` for the paving, squares, houses and people; lamps, wells, goods; `Give` lays it on an `IslandShape` |
| the recipe | `CityRecipe`, `RecipeRead`, `RecipeText`, `CityRecipes` | every value with its default, what it is (`Held`) and its bounds; a mistake told with its line |
| only where a recipe asks | `Stairways`, `BoardedGround`, `LedgeStairs`, `HungInTheFace` | ways of stairs and rows on the uphill side; boards over mud in place of levelled earth; stairs from ledge to ledge in a face, and how much of a city hangs there |
| on ground that may not be cut | `GirthRows`, `LashedGround` | the walk along the back and the rope streets down both flanks; the ground given back as it lies, houses on posts (`City/Look/GirthRopes` draws the ropes; with `-life-first` `City/Look/SleeperShown` the ropes, the landing's work and what hangs between the houses; the head's folds are ground, `IslandMaker/SleepingFolds`, laid out from one seat: judge them from the ship and from there) |
| among great caps | `GreatCaps`, `StemRows`, `StemsAbove`, `AboveWalked`, `MarketStood` | the caps the land grew before anybody came, the greatest of them the queen; a ring lane round each; the second level (`IslandMaker/City/CityAbove`: decks, bridges, stairs, rooms); the proof that a player's body reaches all of it from the landing and can walk off nowhere, over the very boxes the game makes solid (`CityAboveSolids`); a market's stalls |
| its towns | `CityTowns`, `TownSite`, `TownReasons` | towns laid after the city on its island, each by its reason, and joined into its plan and ground; their recipes in `Resources/TownRecipes/` |
| what it promises | `CityPromises`, `CityWalked` | homes, doors reached, steepness, corners, things in walls; how full and how much seen from the sea |

`FreshCity` runs them all; `LandField` is a square of numbers over the land, `FreshLines` sums on lines.

- **May reference:** `Boat.World`, `Boat.CityKindFaces`, `Boat.LandPlan`, `Boat.IslandMaker`. No scene, no Unity component, any thread.
- **See it:** `dotnet run --project core/Experiments/E1792 -c Release -- map <folder> <seed>`, then
  `python3 core/Experiments/E1792/map.py <folder> <picture>`.
- **At eye height:** `node tools/ashore-bench/bench.mjs draw 18 fresh <folder> --city lived --houses --plants --eyes f1,f2,f3`; its page: `tools/fresh-city-page/`.
- **Tests:** `core/Tests.Freshcity/`, one promise a step on three islands.
- **Gotchas:** an `EarthRun`'s stone stands to the right of its line's direction, so a line walked the other way builds the wall inside out. Pads are laid after the walls: give `Pad` what is taken.
- **A new value of a kind** goes in `CityRecipe` with its `Held` words, never a constant in a step. A change to a step is held against the city before by `node tools/cities/alike.mjs <commit>`.
- **Fast under Unity's Mono, the plan the same to the bit:** a sum of vectors asked for every cell of every street is what costs, not the fields. Ask `FreshWay.Within(p, reach)`, never `Nearest(...) < reach`; `SquareForm.Holds` for "in the square"; `IslandShape.Height(p)` when nobody wants how far inland it is. A box may turn a question away only when it is farther than `LineBox.Slack`. `Levelled` digs its ground when `Again` is called, which `SideStreets` does last. `MeasuredInPartsTests` holds the short ways to the plain sums.
- **`Levelled`'s fine ground ends 300 m from the city.** Outside it `before[p]` gives the edge's height: ask `Hill(p)`, and a square out there lies as the land does (its `CityArea.top` unset: `SquareEdges` leaves it alone). A way over a brow that a cart's slope would dig more than 8 m deep climbs by steps (`MainWays.Gentlest`).
- **On boards** the planner's ground (`FreshLand.worn`) is the deck, one level over all the mud; the mud itself is `bed`, and only `bed` is drawn.
- **What it found:** `docs/research/looks/city-recipes/README.md`, `docs/research/looks/fresh-city/README.md`.
