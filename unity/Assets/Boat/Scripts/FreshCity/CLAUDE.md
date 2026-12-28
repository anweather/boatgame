# A fresh city, land first (`Boat.FreshCity`, #1792)

An experiment: a great city planned on worn land in the user's order, each step a plain class whose result can be drawn alone.
Nothing in the game asks for it. It is above the island maker and uses its parts; it does not use `CityLayouts`, `CityPatterns` or
anything that lays today's plan.

| Step | File | Gives |
|---|---|---|
| 1 the land | `FreshIsland`, `FreshLand` | a chalk island's hills, then 25,000 years of water over them (`LandPlan/Erosion`) |
| 2 the land read | `LandRead` | slope, streams and what they flood, ridges, lee, ships' water, the best harbour |
| 3 districts | `Districts` | the few places the rest hangs on, then rough shapes, each with its reason in one line |
| 4 main ways | `MainWays` | the easiest ways between them, bridges |

- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.IslandMaker`. No scene, no Unity component, any thread.
- **See it:** `dotnet run --project core/Experiments/E1792 -c Release -- map <folder> <seed>`, then
  `python3 core/Experiments/E1792/map.py <folder> <picture>`.
- **Tests:** `core/Tests.Freshcity/`.
