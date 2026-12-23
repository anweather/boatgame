31 long classes measured; 1514 first-parent commits on develop since 2026-11-22.

| class | project | s | tests passed/failed/skipped | game files run | game files the picker gives it | misses | over-picks | pass record misses |
|---|---|---|---|---|---|---|---|---|
| AfternoonStormsMeasureTests | Tests.Sky | 176 | 1/0/0 | 66 | 123 | 47 | 96 | 40 |
| BirdTests | Tests.Life | 5 | 2/0/0 | 26 | 187 | 7 | 163 | 1 |
| BoneVillageTests | Tests.Islandmaker | 24 | 2/0/0 | 91 | 288 | 21 | 201 | 14 |
| BreakingCrestsTests | Tests.Sea | 631 | 3/0/0 | 51 | 367 | 8 | 317 | 1 |
| CalmTests | Tests.Sky | 72 | 7/0/0 | 71 | 152 | 46 | 119 | 39 |
| CityCorridorsTests | Tests.Islandmaker | 37 | 6/0/0 | 92 | 288 | 21 | 200 | 14 |
| EditorNumbersTests | Tests.Editor | 106 | 5/0/0 | 78 | 152 | 45 | 113 | 38 |
| FogTests | Tests.Sky | 125 | 6/0/0 | 71 | 152 | 46 | 119 | 39 |
| GreatStormTests | Tests.Sky | 29 | 3/0/0 | 76 | 152 | 47 | 114 | 40 |
| GrownDressingTests | Tests.Integration.Islands | 21 | 27/0/0 | 39 | 289 | 9 | 252 | 2 |
| GrownHillPathTests | Tests.Landplan | 6 | 1/0/0 | 16 | 78 | 8 | 63 | 1 |
| HomeWindTests | Tests.Sky | 122 | 1/0/0 | 67 | 123 | 47 | 95 | 40 |
| IslandSeedsTests | Tests.Landplan | 129 | 1/0/0 | 97 | 285 | 8 | 188 | 0 |
| MadeIslandsBackgroundTests | Tests.Landplan | 21 | 1/0/0 | 90 | 285 | 7 | 195 | 0 |
| MadeIslandsMemoryTests | Tests.Landplan | 43 | 1/0/0 | 55 | 285 | 6 | 230 | 0 |
| MadeIslandsOutlineSeenTests | Tests.Integration.Islands | 43 | 1/0/0 | 105 | 297 | 12 | 196 | 3 |
| MadeLookTests | Tests.Integration.Islands | 59 | 1/0/0 | 100 | 383 | 11 | 285 | 2 |
| PassageTests | Tests.Measure | 19 | 1/0/0 | 91 | 547 | 7 | 456 | 0 |
| PatchFireTests | Tests.Integration.Patches | 155 | 3/0/0 | 42 | 340 | 7 | 299 | 0 |
| PatchWeatherTests | Tests.Integration.Patches | 47 | 2/0/0 | 41 | 340 | 7 | 300 | 0 |
| PathEverySeedTests | Tests.Landplan | 13 | 1/0/0 | 7 | 78 | 5 | 72 | 1 |
| PlayedCrewTests | Tests.Goals | 233 | 5/0/0 | 87 | 353 | 8 | 267 | 1 |
| QuickRunTests | Tests.Integration.Sailing | 857 | 9/0/0 | 57 | 367 | 8 | 310 | 1 |
| StormDiscTests | Tests.Sky | 5 | 1/0/0 | 65 | 79 | 53 | 59 | 40 |
| StormPassTests | Tests.Sky | 125 | 1/0/0 | 68 | 124 | 47 | 95 | 40 |
| StormTests | Tests.Sky | 30 | 3/0/0 | 67 | 123 | 47 | 95 | 40 |
| ValleyChemistryTests | Tests.Valleychem | 91 | 4/0/0 | 9 | 82 | 77 | 73 | 73 |
| WeatherKindTests | Tests.Sky | 28 | 1/0/0 | 67 | 164 | 45 | 135 | 38 |
| WeatherTests | Tests.Sky | 58 | 3/0/0 | 68 | 152 | 46 | 122 | 39 |
| WhirlpoolTests | Tests.Sea | 329 | 8/0/0 | 37 | 335 | 8 | 300 | 1 |
| WorldWrapTests | Tests.Sky | 73 | 3/0/0 | 67 | 150 | 46 | 121 | 39 |

## Picked by a name that runs no long test (2)

- GrownExtentTests (`core/Tests.Landplan/GrownExtentTests.cs`): the picker's filter `class == GrownExtentTests` runs no test; the file's long tests are in a subclass
- GrownHomeTests (`core/Tests.Landplan/GrownHomeTests.cs`): the picker's filter `class == GrownHomeTests` runs no test; the file's long tests are in a subclass

## Misses: a file the class runs whose change alone would not pick it (807)

- the stand-ins for Unity, `core/UnityMath/` (Color.cs, Mathf.cs, RuntimeInitialize.cs, Vector2.cs, Vector2Int.cs, Vector3.cs, Quaternion.cs, Matrix4x4.cs, Vector4.cs): 31 classes
- `core/Tests.Goals/BarterTests.cs` (used): PlayedCrewTests (3 methods)
- `core/Tests.Integration.Islands/GrownDressingTests.cs` (used): MadeIslandsOutlineSeenTests (1 methods), MadeLookTests (1 methods)
- `core/Tests.Integration.Sailing/SeaCurrentDriftTests.cs` (used): QuickRunTests (1 methods)
- `core/Tests.Islandmaker/CityIslandsTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/CityJoinsTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/CityPlacesTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/CitySquaresTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/SettlementMeshesKeptTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/SettlementPlansKeptTests.cs` (used): BoneVillageTests (2 methods), CityCorridorsTests (2 methods)
- `core/Tests.Islandmaker/StreetBedsTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/TerraceFlightsTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/TerraceStairFitTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Islandmaker/YardPlanTests.cs` (used): BoneVillageTests (1 methods), CityCorridorsTests (1 methods)
- `core/Tests.Sky/HomeLaneTests.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Breath.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/Cell.cs` (used): ValleyChemistryTests (47 methods)
- `packages/com.anweather.chemistry-core/Runtime/Chance.cs` (used): ValleyChemistryTests (15 methods)
- `packages/com.anweather.chemistry-core/Runtime/ChanceCounted.cs` (used): ValleyChemistryTests (12 methods)
- `packages/com.anweather.chemistry-core/Runtime/ChanceDeck.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Chunk.cs` (used): ValleyChemistryTests (11 methods)
- `packages/com.anweather.chemistry-core/Runtime/ChunkStreaming.cs` (used): ValleyChemistryTests (18 methods)
- `packages/com.anweather.chemistry-core/Runtime/Combos.cs` (used): ValleyChemistryTests (11 methods)
- `packages/com.anweather.chemistry-core/Runtime/Components.cs` (used): ValleyChemistryTests (12 methods)
- `packages/com.anweather.chemistry-core/Runtime/Defense.cs` (used): ValleyChemistryTests (8 methods)
- `packages/com.anweather.chemistry-core/Runtime/Downed.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/Hands.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/Hold.cs` (used): ValleyChemistryTests (4 methods)
- `packages/com.anweather.chemistry-core/Runtime/Items.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Land/Buildings.cs` (used): ValleyChemistryTests (5 methods)
- `packages/com.anweather.chemistry-core/Runtime/Land/Chunks.cs` (used): ValleyChemistryTests (4 methods)
- `packages/com.anweather.chemistry-core/Runtime/Land/StreamingParams.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Land/WorldHash.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/LookFamilies.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/LookScopes.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/MaterialGroups.cs` (used): ValleyChemistryTests (8 methods)
- `packages/com.anweather.chemistry-core/Runtime/OpenWorld.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/PlayerStats.cs` (used): ValleyChemistryTests (10 methods)
- `packages/com.anweather.chemistry-core/Runtime/RaiderSystem.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/RollingHash.cs` (used): ValleyChemistryTests (6 methods)
- `packages/com.anweather.chemistry-core/Runtime/RuleModes.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Buildings.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Lapse.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Lay.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Liquids.cs` (used): ValleyChemistryTests (8 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Mix.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Things.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/Rules.Triggers.cs` (used): ValleyChemistryTests (4 methods)
- `packages/com.anweather.chemistry-core/Runtime/RuleTables.cs` (used): ValleyChemistryTests (60 methods)
- `packages/com.anweather.chemistry-core/Runtime/Sky.cs` (used): ValleyChemistryTests (10 methods)
- `packages/com.anweather.chemistry-core/Runtime/SpellGroups.cs` (used): ValleyChemistryTests (6 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Acts.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Bodies.cs` (used): ValleyChemistryTests (4 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Boulders.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Buildings.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.CatchUp.cs` (used): ValleyChemistryTests (8 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.ChunkHash.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Chunks.cs` (used): ValleyChemistryTests (37 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Combos.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.cs` (used): ValleyChemistryTests (41 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Dragon.cs` (used): ValleyChemistryTests (5 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Fit.cs` (used): ValleyChemistryTests (7 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Flash.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Hands.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Land.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Lapse.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Lay.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Liquids.cs` (used): ValleyChemistryTests (5 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Machines.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Mix.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Pack.cs` (used): ValleyChemistryTests (37 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Place.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Play.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Raiders.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.React.cs` (used): ValleyChemistryTests (17 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Room.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Save.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Shatter.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Sim.cs` (used): ValleyChemistryTests (43 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Spells.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Spread.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.StillWater.cs` (used): ValleyChemistryTests (11 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Strike.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Things.cs` (used): ValleyChemistryTests (1 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Time.cs` (used): ValleyChemistryTests (6 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Triggers.cs` (used): ValleyChemistryTests (3 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Waves.cs` (used): ValleyChemistryTests (2 methods)
- `packages/com.anweather.chemistry-core/Runtime/World.Weather.cs` (used): ValleyChemistryTests (13 methods)
- `unity/Assets/Boat/Scripts/CityKinds/Faces/CityZone.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/CityKinds/Faces/IKit.cs` (used): AfternoonStormsMeasureTests (6 methods), CalmTests (6 methods), EditorNumbersTests (6 methods), FogTests (6 methods), GreatStormTests (6 methods), HomeWindTests (6 methods), StormDiscTests (6 methods), StormPassTests (6 methods), StormTests (6 methods), WeatherKindTests (6 methods), WeatherTests (6 methods), WorldWrapTests (6 methods)
- `unity/Assets/Boat/Scripts/Far/IslandsSeen.cs` (a start-up filler): BoneVillageTests (2 methods), CityCorridorsTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Biome.cs` (used): AfternoonStormsMeasureTests (3 methods), CalmTests (3 methods), EditorNumbersTests (3 methods), FogTests (3 methods), GreatStormTests (3 methods), HomeWindTests (3 methods), StormDiscTests (3 methods), StormPassTests (3 methods), StormTests (3 methods), WeatherKindTests (3 methods), WeatherTests (3 methods), WorldWrapTests (3 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/BiomeChoice.cs` (used): AfternoonStormsMeasureTests (4 methods), CalmTests (4 methods), EditorNumbersTests (4 methods), FogTests (4 methods), GreatStormTests (4 methods), HomeWindTests (4 methods), StormDiscTests (4 methods), StormPassTests (4 methods), StormTests (4 methods), WeatherKindTests (4 methods), WeatherTests (4 methods), WorldWrapTests (4 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Biomes.cs` (used): AfternoonStormsMeasureTests (4 methods), CalmTests (4 methods), EditorNumbersTests (4 methods), FogTests (4 methods), GreatStormTests (4 methods), HomeWindTests (4 methods), StormDiscTests (4 methods), StormPassTests (4 methods), StormTests (4 methods), WeatherKindTests (4 methods), WeatherTests (4 methods), WorldWrapTests (4 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneFace.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneHamlet.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BonePlay.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/CapKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/ChalkKit.cs` (used): AfternoonStormsMeasureTests (2 methods), CalmTests (2 methods), EditorNumbersTests (2 methods), FogTests (2 methods), GreatStormTests (2 methods), HomeWindTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods), WeatherKindTests (2 methods), WeatherTests (2 methods), WorldWrapTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/ConeKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/GiantKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/HulkKit.cs` (used): AfternoonStormsMeasureTests (2 methods), CalmTests (2 methods), EditorNumbersTests (2 methods), FogTests (2 methods), GreatStormTests (2 methods), HomeWindTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods), WeatherKindTests (2 methods), WeatherTests (2 methods), WorldWrapTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitBuildings.cs` (used): AfternoonStormsMeasureTests (11 methods), CalmTests (11 methods), EditorNumbersTests (11 methods), FogTests (11 methods), GreatStormTests (11 methods), HomeWindTests (11 methods), StormDiscTests (11 methods), StormPassTests (11 methods), StormTests (11 methods), WeatherKindTests (11 methods), WeatherTests (11 methods), WorldWrapTests (11 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitStair.cs` (used): AfternoonStormsMeasureTests (3 methods), CalmTests (3 methods), EditorNumbersTests (3 methods), FogTests (3 methods), GreatStormTests (3 methods), HomeWindTests (3 methods), StormDiscTests (3 methods), StormPassTests (3 methods), StormTests (3 methods), WeatherKindTests (3 methods), WeatherTests (3 methods), WorldWrapTests (3 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/RookeryKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/SaltKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/StiltKit.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityIslands.cs` (used): AfternoonStormsMeasureTests (21 methods), CalmTests (21 methods), EditorNumbersTests (21 methods), FogTests (21 methods), GreatStormTests (21 methods), HomeWindTests (21 methods), StormDiscTests (21 methods), StormPassTests (21 methods), StormTests (21 methods), WeatherKindTests (21 methods), WeatherTests (21 methods), WorldWrapTests (21 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityOpen.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs` (used): AfternoonStormsMeasureTests (16 methods), CalmTests (16 methods), EditorNumbersTests (16 methods), FogTests (16 methods), GreatStormTests (16 methods), HomeWindTests (16 methods), StormDiscTests (16 methods), StormPassTests (16 methods), StormTests (16 methods), WeatherKindTests (16 methods), WeatherTests (16 methods), WorldWrapTests (16 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Embankment.cs` (used): AfternoonStormsMeasureTests (2 methods), CalmTests (2 methods), EditorNumbersTests (2 methods), FogTests (2 methods), GreatStormTests (2 methods), HomeWindTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods), WeatherKindTests (2 methods), WeatherTests (2 methods), WorldWrapTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/HouseForms.cs` (used): AfternoonStormsMeasureTests (2 methods), CalmTests (2 methods), EditorNumbersTests (2 methods), FogTests (2 methods), GreatStormTests (2 methods), HomeWindTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods), WeatherKindTests (2 methods), WeatherTests (2 methods), WorldWrapTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandCheck.cs` (used): AfternoonStormsMeasureTests (9 methods), CalmTests (9 methods), EditorNumbersTests (9 methods), FogTests (9 methods), GreatStormTests (9 methods), HomeWindTests (9 methods), StormDiscTests (9 methods), StormPassTests (9 methods), StormTests (9 methods), WeatherKindTests (9 methods), WeatherTests (9 methods), WorldWrapTests (9 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandDraft.cs` (used): AfternoonStormsMeasureTests (6 methods), CalmTests (6 methods), EditorNumbersTests (6 methods), FogTests (6 methods), GreatStormTests (6 methods), HomeWindTests (6 methods), StormDiscTests (6 methods), StormPassTests (6 methods), StormTests (6 methods), WeatherKindTests (6 methods), WeatherTests (6 methods), WorldWrapTests (6 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandLayout.cs` (used): AfternoonStormsMeasureTests (10 methods), CalmTests (10 methods), EditorNumbersTests (10 methods), FogTests (10 methods), GreatStormTests (10 methods), HomeWindTests (10 methods), StormDiscTests (10 methods), StormPassTests (10 methods), StormTests (10 methods), WeatherKindTests (10 methods), WeatherTests (10 methods), WorldWrapTests (10 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandMaker.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandRecipe.cs` (used): AfternoonStormsMeasureTests (29 methods), CalmTests (29 methods), EditorNumbersTests (29 methods), FogTests (29 methods), GreatStormTests (29 methods), HomeWindTests (29 methods), StormDiscTests (29 methods), StormPassTests (29 methods), StormTests (29 methods), WeatherKindTests (29 methods), WeatherTests (29 methods), WorldWrapTests (29 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs` (used): AfternoonStormsMeasureTests (37 methods), CalmTests (37 methods), EditorNumbersTests (37 methods), FogTests (37 methods), GreatStormTests (37 methods), HomeWindTests (37 methods), StormDiscTests (37 methods), StormPassTests (37 methods), StormTests (37 methods), WeatherKindTests (37 methods), WeatherTests (37 methods), WorldWrapTests (37 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/SitePlanner.cs` (used): AfternoonStormsMeasureTests (27 methods), CalmTests (27 methods), EditorNumbersTests (27 methods), FogTests (27 methods), GreatStormTests (27 methods), HomeWindTests (27 methods), StormDiscTests (27 methods), StormPassTests (27 methods), StormTests (27 methods), WeatherKindTests (27 methods), WeatherTests (27 methods), WorldWrapTests (27 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Sites.cs` (used): AfternoonStormsMeasureTests (7 methods), CalmTests (7 methods), EditorNumbersTests (7 methods), FogTests (7 methods), GreatStormTests (7 methods), HomeWindTests (7 methods), StormDiscTests (7 methods), StormPassTests (7 methods), StormTests (7 methods), WeatherKindTests (7 methods), WeatherTests (7 methods), WorldWrapTests (7 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/StreetBeds.cs` (used): AfternoonStormsMeasureTests (2 methods), CalmTests (2 methods), EditorNumbersTests (2 methods), FogTests (2 methods), GreatStormTests (2 methods), HomeWindTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods), WeatherKindTests (2 methods), WeatherTests (2 methods), WorldWrapTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Views.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/WorldSites.cs` (used): AfternoonStormsMeasureTests (13 methods), CalmTests (13 methods), EditorNumbersTests (13 methods), FogTests (13 methods), GreatStormTests (13 methods), HomeWindTests (13 methods), StormDiscTests (13 methods), StormPassTests (13 methods), StormTests (13 methods), WeatherKindTests (13 methods), WeatherTests (13 methods), WorldWrapTests (13 methods)
- `unity/Assets/Boat/Scripts/Land/VillageHomes.cs` (a start-up filler): BoneVillageTests (1 methods), CityCorridorsTests (1 methods), EditorNumbersTests (1 methods), MadeIslandsOutlineSeenTests (1 methods), MadeLookTests (1 methods)
- `unity/Assets/Boat/Scripts/LandPlan/HillPath.cs` (used): StormDiscTests (23 methods)
- `unity/Assets/Boat/Scripts/LandPlan/HomeLane.cs` (used): StormDiscTests (4 methods)
- `unity/Assets/Boat/Scripts/LandPlan/IslandPlan.cs` (used): StormDiscTests (42 methods)
- `unity/Assets/Boat/Scripts/LandPlan/IslandWorld.cs` (used): StormDiscTests (11 methods)
- `unity/Assets/Boat/Scripts/LandPlan/OldShrine.cs` (used): StormDiscTests (3 methods)
- `unity/Assets/Boat/Scripts/LandPlan/WeatherSteering.cs` (used): StormDiscTests (1 methods)
- `unity/Assets/Boat/Scripts/MadeIslands/HomeLaneFilled.cs` (a start-up filler): AfternoonStormsMeasureTests (1 methods), BirdTests (1 methods), BreakingCrestsTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), GrownDressingTests (1 methods), GrownHillPathTests (1 methods), HomeWindTests (1 methods), PathEverySeedTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WhirlpoolTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/MadeIslands/NearestCity.cs` (used): AfternoonStormsMeasureTests (1 methods), CalmTests (1 methods), EditorNumbersTests (1 methods), FogTests (1 methods), GreatStormTests (1 methods), HomeWindTests (1 methods), StormDiscTests (1 methods), StormPassTests (1 methods), StormTests (1 methods), WeatherKindTests (1 methods), WeatherTests (1 methods), WorldWrapTests (1 methods)
- `unity/Assets/Boat/Scripts/Play/PlanFacesFilled.cs` (a start-up filler): AfternoonStormsMeasureTests (10 methods), BirdTests (1 methods), BoneVillageTests (1 methods), CalmTests (11 methods), CityCorridorsTests (1 methods), EditorNumbersTests (11 methods), FogTests (11 methods), GreatStormTests (11 methods), GrownDressingTests (1 methods), HomeWindTests (10 methods), MadeIslandsOutlineSeenTests (11 methods), MadeLookTests (1 methods), PatchFireTests (1 methods), PatchWeatherTests (1 methods), PlayedCrewTests (10 methods), StormDiscTests (3 methods), StormPassTests (10 methods), StormTests (10 methods), WeatherKindTests (10 methods), WeatherTests (10 methods), WhirlpoolTests (14 methods), WorldWrapTests (10 methods)
- `unity/Assets/Boat/Scripts/Sea/SeaDangers.cs` (a start-up filler): AfternoonStormsMeasureTests (2 methods), HomeWindTests (2 methods), MadeIslandsOutlineSeenTests (2 methods), StormDiscTests (2 methods), StormPassTests (2 methods), StormTests (2 methods)
- `unity/Assets/Boat/Scripts/Sky/SkyFaces.cs` (a start-up filler): BoneVillageTests (3 methods), CityCorridorsTests (3 methods), MadeIslandsOutlineSeenTests (3 methods)
- `unity/Assets/Boat/Scripts/Sky/Tests/GreatStormSeas.cs` (used): GreatStormTests (12 methods)
- `unity/Assets/Boat/Scripts/Sky/Tests/WeatherKindTests.cs` (used): AfternoonStormsMeasureTests (4 methods), CalmTests (4 methods), FogTests (4 methods), GreatStormTests (4 methods), HomeWindTests (4 methods), StormDiscTests (4 methods), StormPassTests (4 methods), StormTests (4 methods), WeatherTests (4 methods), WorldWrapTests (4 methods)

## Pass record misses: a file the class runs that its hash leaves out (587)

- `core/Tests.Goals/BarterTests.cs` (used): PlayedCrewTests
- `core/Tests.Integration.Islands/GrownDressingTests.cs` (used): MadeIslandsOutlineSeenTests, MadeLookTests
- `core/Tests.Integration.Sailing/SeaCurrentDriftTests.cs` (used): QuickRunTests
- `core/Tests.Islandmaker/CityIslandsTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/CityJoinsTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/CityPlacesTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/CitySquaresTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/SettlementMeshesKeptTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/SettlementPlansKeptTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/StreetBedsTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/TerraceFlightsTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/TerraceStairFitTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Islandmaker/YardPlanTests.cs` (used): BoneVillageTests, CityCorridorsTests
- `core/Tests.Sky/HomeLaneTests.cs` (used): AfternoonStormsMeasureTests, CalmTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `packages/com.anweather.chemistry-core/Runtime/Breath.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Cell.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Chance.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/ChanceCounted.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/ChanceDeck.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Chunk.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/ChunkStreaming.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Combos.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Components.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Defense.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Downed.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Hands.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Hold.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Items.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Land/Buildings.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Land/Chunks.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Land/StreamingParams.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Land/WorldHash.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/LookFamilies.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/LookScopes.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/MaterialGroups.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/OpenWorld.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/PlayerStats.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/RaiderSystem.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/RollingHash.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/RuleModes.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Buildings.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Lapse.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Lay.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Liquids.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Mix.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Things.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Rules.Triggers.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/RuleTables.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/Sky.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/SpellGroups.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Acts.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Bodies.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Boulders.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Buildings.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.CatchUp.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.ChunkHash.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Chunks.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Combos.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Dragon.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Fit.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Flash.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Hands.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Land.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Lapse.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Lay.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Liquids.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Machines.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Mix.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Pack.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Place.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Play.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Raiders.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.React.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Room.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Save.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Shatter.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Sim.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Spells.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Spread.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.StillWater.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Strike.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Things.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Time.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Triggers.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Waves.cs` (used): ValleyChemistryTests
- `packages/com.anweather.chemistry-core/Runtime/World.Weather.cs` (used): ValleyChemistryTests
- `unity/Assets/Boat/Scripts/CityKinds/Faces/CityZone.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/CityKinds/Faces/IKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/Far/IslandsSeen.cs` (a start-up filler): BoneVillageTests, CityCorridorsTests
- `unity/Assets/Boat/Scripts/IslandMaker/Biome.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/BiomeChoice.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/Biomes.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneFace.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneHamlet.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BonePlay.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/CapKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/ChalkKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/ConeKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/GiantKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/HulkKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitBuildings.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitStair.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/RookeryKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/SaltKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/StiltKit.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityIslands.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityOpen.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/Embankment.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/HouseForms.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandCheck.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandDraft.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandLayout.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandMaker.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandRecipe.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/SitePlanner.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/Sites.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/StreetBeds.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/Views.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/IslandMaker/WorldSites.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/Land/VillageHomes.cs` (a start-up filler): BoneVillageTests, CityCorridorsTests, EditorNumbersTests, MadeIslandsOutlineSeenTests, MadeLookTests
- `unity/Assets/Boat/Scripts/MadeIslands/HomeLaneFilled.cs` (a start-up filler): AfternoonStormsMeasureTests, BirdTests, BreakingCrestsTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, GrownDressingTests, GrownHillPathTests, HomeWindTests, PathEverySeedTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WhirlpoolTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/MadeIslands/NearestCity.cs` (used): AfternoonStormsMeasureTests, CalmTests, EditorNumbersTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherKindTests, WeatherTests, WorldWrapTests
- `unity/Assets/Boat/Scripts/Play/PlanFacesFilled.cs` (a start-up filler): BoneVillageTests, CityCorridorsTests, GrownDressingTests
- `unity/Assets/Boat/Scripts/Sea/SeaDangers.cs` (a start-up filler): AfternoonStormsMeasureTests, HomeWindTests, MadeIslandsOutlineSeenTests, StormDiscTests, StormPassTests, StormTests
- `unity/Assets/Boat/Scripts/Sky/SkyFaces.cs` (a start-up filler): BoneVillageTests, CityCorridorsTests
- `unity/Assets/Boat/Scripts/Sky/Tests/GreatStormSeas.cs` (used): GreatStormTests
- `unity/Assets/Boat/Scripts/Sky/Tests/WeatherKindTests.cs` (used): AfternoonStormsMeasureTests, CalmTests, FogTests, GreatStormTests, HomeWindTests, StormDiscTests, StormPassTests, StormTests, WeatherTests, WorldWrapTests

## The month: 1514 commits, 303 of them ran everything

- long class runs the picker asked for: 3476; the map of what ran would have asked for: 4231
- over-picked: 524.1 minutes in the month (the classes' times here), 0.4 a commit that did not run everything
- class runs the map would have asked for and the picker did not: 941

| class | commits it was over-picked in | minutes |
|---|---|---|
| QuickRunTests | 12 | 171.4 |
| BreakingCrestsTests | 12 | 126.2 |
| WhirlpoolTests | 9 | 49.4 |
| PlayedCrewTests | 9 | 35.0 |
| PatchFireTests | 9 | 23.3 |
| AfternoonStormsMeasureTests | 4 | 11.7 |
| IslandSeedsTests | 5 | 10.8 |
| FogTests | 4 | 8.3 |
| StormPassTests | 4 | 8.3 |
| HomeWindTests | 4 | 8.1 |
| EditorNumbersTests | 4 | 7.1 |
| PatchWeatherTests | 9 | 7.0 |
| MadeLookTests | 7 | 6.9 |
| MadeIslandsMemoryTests | 8 | 5.7 |
| WorldWrapTests | 4 | 4.9 |
| CalmTests | 4 | 4.8 |
| ValleyChemistryTests | 3 | 4.5 |
| PassageTests | 14 | 4.4 |
| MadeIslandsOutlineSeenTests | 6 | 4.3 |
| WeatherTests | 4 | 3.9 |
| CityCorridorsTests | 6 | 3.7 |
| GrownDressingTests | 8 | 2.8 |
| BoneVillageTests | 6 | 2.4 |
| StormTests | 4 | 2.0 |
| GreatStormTests | 4 | 1.9 |
| WeatherKindTests | 4 | 1.9 |
| MadeIslandsBackgroundTests | 5 | 1.8 |
| PathEverySeedTests | 3 | 0.7 |
| BirdTests | 5 | 0.4 |
| GrownHillPathTests | 3 | 0.3 |
| StormDiscTests | 3 | 0.3 |
