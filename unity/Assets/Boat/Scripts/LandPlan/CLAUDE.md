# The islands' plan

`Boat.LandPlan` (R18): where the islands, their paths, rocks, trees and plants are, as plain sums of the seed, with no
Unity object and nothing of the game above it; what the sea, the sky, the far field, the shapes and the land may know of
the land. It references only `Boat.World` (and `Boat.Analyzers`); the core compiles it as the `landplan` module.

- `IslandPlan`, `IslandSource` (the island maker's islands handed in, `IIslandSource`), `HillPath`, `IslandRocks`,
  `ForestTrees`, `BeachPlants`, `InlandPlants`: the islands and what grows and lies on them
  (`../../../../docs/islands-and-land.md`).
- `GroundLayers`, `PalmPlan`, `LandLook`: the ground's layers, a palm, and where the ground is sand, grass or bare, as
  numbers the land's and the plants' drawing read.
- `WeatherSteering`: the way the world's weather drifts (`WeatherCells.Steering` calls it), so an island's weather side
  is the sky's.
- `HomeLane`: the calmer lane from home to the nearest great city (K17). The city is found by an `INearestCity` that
  registers itself with `HomeLane.FoundBy` as the game and the Editor load (`MadeIslands/NearestCity.cs`); with none
  registered there is no lane. `Editor/Tests/HomeLaneFoundTests.cs` holds that seed 1 has it.
