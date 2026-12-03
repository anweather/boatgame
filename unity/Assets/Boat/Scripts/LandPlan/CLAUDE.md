# The islands' plan

## As a module (R25)

- **Is:** `Boat.LandPlan` (R18), below.
- **Faces:** `IIslandSource` (`IslandSource`: the island maker's islands handed in), `HomeLane`. **May reference:** `Boat.World` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none (the ground's layers are drawn by the look's `GroundLayers.hlsl`). **Tests:** `core/Tests.Landplan/` (7 files; `MadeIslandsOutlineSeenTests` and `MadeLookTests` in `core/Tests.Integration.Islands/`, T141, with `ForestIslandTests`, `InlandPlantTests` and `StrewnTests`, which name the sky, the sea, the far view, the look, the land or the player), its Unity tests in `Tests/`, its own test assembly `Boat.LandPlan.Tests` (R26): `BeachPlantTests`, `ForestIslandTests`, `ForestTreeTests`, `IslandTests`, `MadeIslandsBackgroundTests`, `PathEverySeedTests`, `StrewnTests`; the Editor's `InlandPlantTests` (it names the player's footing) uses `SeededIslands` (a seed's islands, `Tests/SeededIslands.cs`, T141), so this one test assembly is referenced by the Editor's own (`autoReferenced`). **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; the quick scripted run's hash when an island moves. The rest of this file is its detail and its gotchas.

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
- `HomeLane`: the calmer lane from home to the nearest great city (K17). The city is found by an `INearestCity` (the
  world's face, `World/LaneFaces.cs`, R35) handed to `HomeLane.FoundBy` as the game and the Editor load
  (`MadeIslands/HomeLaneFilled.cs`, which hands `NearestCity`); with none handed there is no lane. Nothing here names the
  island maker: a core test project that weighs storms hands it in (`core/Tests.Sky/HomeLaneTests.cs`' `HomeLaneHanded`). `MadeIslands/Tests/HomeLaneFoundTests.cs` holds that seed 1 has it.
