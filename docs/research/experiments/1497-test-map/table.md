3 long classes measured; 1524 first-parent commits on develop since 2026-11-22.

| class | project | s | tests passed/failed/skipped | game files run | game files the picker gives it | misses | over-picks | pass record misses |
|---|---|---|---|---|---|---|---|---|
| BirdTests | Tests.Life | 5 | 2/0/0 | 26 | 187 | 7 | 163 | 1 |
| EditorNumbersTests | Tests.Editor | 106 | 5/0/0 | 78 | 152 | 45 | 113 | 38 |
| PassageTests | Tests.Measure | 19 | 1/0/0 | 91 | 547 | 7 | 456 | 0 |

## Misses: a file the class runs whose change alone would not pick it (59)

- the stand-ins for Unity, `core/UnityMath/` (Color.cs, Mathf.cs, RuntimeInitialize.cs, Vector2.cs, Vector3.cs, Vector2Int.cs, Quaternion.cs): 3 classes
- `unity/Assets/Boat/Scripts/CityKinds/Faces/CityZone.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/CityKinds/Faces/IKit.cs` (used): EditorNumbersTests (6 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Biome.cs` (used): EditorNumbersTests (3 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/BiomeChoice.cs` (used): EditorNumbersTests (4 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Biomes.cs` (used): EditorNumbersTests (4 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneFace.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneHamlet.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/BonePlay.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/CapKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/ChalkKit.cs` (used): EditorNumbersTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/ConeKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/GiantKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/HulkKit.cs` (used): EditorNumbersTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitBuildings.cs` (used): EditorNumbersTests (11 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitStair.cs` (used): EditorNumbersTests (3 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/RookeryKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/SaltKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/City/StiltKit.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityIslands.cs` (used): EditorNumbersTests (21 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityOpen.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs` (used): EditorNumbersTests (16 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Embankment.cs` (used): EditorNumbersTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/HouseForms.cs` (used): EditorNumbersTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandCheck.cs` (used): EditorNumbersTests (9 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandDraft.cs` (used): EditorNumbersTests (6 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandLayout.cs` (used): EditorNumbersTests (10 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandMaker.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandRecipe.cs` (used): EditorNumbersTests (29 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs` (used): EditorNumbersTests (37 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/SitePlanner.cs` (used): EditorNumbersTests (27 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Sites.cs` (used): EditorNumbersTests (7 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/StreetBeds.cs` (used): EditorNumbersTests (2 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/Views.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/IslandMaker/WorldSites.cs` (used): EditorNumbersTests (13 methods)
- `unity/Assets/Boat/Scripts/Land/VillageHomes.cs` (a start-up filler): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/MadeIslands/HomeLaneFilled.cs` (a start-up filler): BirdTests (1 methods), EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/MadeIslands/NearestCity.cs` (used): EditorNumbersTests (1 methods)
- `unity/Assets/Boat/Scripts/Play/PlanFacesFilled.cs` (a start-up filler): BirdTests (1 methods), EditorNumbersTests (11 methods)

## Pass record misses: a file the class runs that its hash leaves out (39)

- `unity/Assets/Boat/Scripts/CityKinds/Faces/CityZone.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/CityKinds/Faces/IKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/Biome.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/BiomeChoice.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/Biomes.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneFace.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneHamlet.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BoneKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/BonePlay.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/CapKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/ChalkKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/ConeKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/GiantKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/HulkKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitBuildings.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/KitStair.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/RookeryKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/SaltKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/City/StiltKit.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityIslands.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityOpen.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/Embankment.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/HouseForms.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandCheck.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandDraft.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandLayout.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandMaker.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandRecipe.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/SitePlanner.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/Sites.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/StreetBeds.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/Views.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/IslandMaker/WorldSites.cs` (used): EditorNumbersTests
- `unity/Assets/Boat/Scripts/Land/VillageHomes.cs` (a start-up filler): EditorNumbersTests
- `unity/Assets/Boat/Scripts/MadeIslands/HomeLaneFilled.cs` (a start-up filler): BirdTests, EditorNumbersTests
- `unity/Assets/Boat/Scripts/MadeIslands/NearestCity.cs` (used): EditorNumbersTests

## The month: 1524 commits, 303 of them ran everything

- long class runs the picker asked for: 473; the map of what ran would have asked for: 528
- over-picked: 11.9 minutes in the month (the classes' times here), 0.0 a commit that did not run everything
- class runs the map would have asked for and the picker did not: 78

| class | commits it was over-picked in | minutes |
|---|---|---|
| EditorNumbersTests | 4 | 7.1 |
| PassageTests | 14 | 4.4 |
| BirdTests | 5 | 0.4 |
