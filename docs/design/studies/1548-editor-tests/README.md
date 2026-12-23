# The Editor's tests sorted for plain C# (#1548)

Counted on `develop` at `ebe0bc1`, 2026-12-22: every test file under `unity/Assets/Boat/` (130 files, 655 `[Test]` and
`[TestCase]` lines; 127 files hold a test and three are helpers, where the issue counted 128) sorted by what of the engine
it really needs. A file's needs were read from the types it names: its own use of the engine, and the game classes it
reads that `core/World/World.csproj` does not compile, with whether each is a MonoBehaviour or touches the engine
(`unity/Assets/Boat/Scripts/...` below). A test counts as a `[Test]` or `[TestCase]` line; `dotnet test` counts each
case. The reading is by name, so it can over-count: a game type the core stands in for under the same name reads as
one the core lacks (`GreatStormSeas.cs`, which the core builds, shows it). The files moved here were compiled and run; the sky's marked plain today were not tried.

| Group | Files | Test lines |
|---|---|---|
| Moved now: ran only in the Editor, run in plain C# today | 6 | 12 |
| Moved now: the core already built them from their Unity folder, and the Editor ran them again | 51 | 338 |
| Left in the Editor: fails in plain C# (a finding) | 1 | 1 |
| Left in the Editor: could run in plain C# after a small plain half is cut out of a game class | 18 | 74 |
| Left in the Editor: could run in plain C# after a larger cut | 6 | 30 |
| Left in the Editor: needs the engine (GameObjects, meshes, shaders, textures, sound clips, scenes, the Editor) | 26 | 62 |
| Not touched: the sky's, which another builder holds (Editor only) | 7 | 22 |
| Not touched: the sky's, which another builder holds (the core runs them too) | 15 | 116 |
| All | 130 | 655 |

**After a cut** means the test reads only statics or a plain nested class of a game class that is a MonoBehaviour or
touches the engine elsewhere: the sums it reads would go into a plain file `core/World/World.csproj` compiles, the
engine's part left where it is. **Larger** means the class it reads is spread over many partial files or pulls in
other MonoBehaviours. Neither was done here: the issue changes no game code beyond what lets a file compile.

**The moved tests in plain C#:** 359 tests, 165.2 s summed over their own run times
(`dotnet test` with a trx log on this cloud machine, 4 cores; 12 of them, the six files that were the Editor's
only, 0.93 s).

## Moved now: ran only in the Editor, run in plain C# today

| File (on develop) | Tests | Now |
|---|---|---|
| `Scripts/Boats/Tests/SplitMastsTests.cs` | 3 | `core/Tests.Boats/SplitMastsTests.cs` |
| `Scripts/City/Look/Tests/CityBlocksTests.cs` | 2 | `core/Tests.Islandmaker/CityBlocksTests.cs` |
| `Scripts/City/Look/Tests/CityPavingTests.cs` | 1 | `core/Tests.Islandmaker/CityPavingTests.cs` |
| `Scripts/IslandMaker/Tests/MadeIslandsAsChartedTests.cs` | 1 | `core/Tests.Islandmaker/MadeIslandsAsChartedTests.cs` |
| `Scripts/Meteor/Tests/CharmShelfPlaceTests.cs` | 2 | `core/Tests/CharmShelfPlaceTests.cs` |
| `Scripts/Sea/Tests/SeaCliffsTests.cs` | 3 | `core/Tests.Sea/SeaCliffsTests.cs` |

## Moved now: the core already built them from their Unity folder, and the Editor ran them again

| File (on develop) | Tests | Now |
|---|---|---|
| `Scripts/Air/Tests/AirTests.cs` | 8 | `core/Tests.Air/AirTests.cs` |
| `Scripts/Boats/Tests/GripsTests.cs` | 6 | `core/Tests.Boats/GripsTests.cs` |
| `Scripts/Boats/Tests/SeaAndHullTests.cs` | 9 | `core/Tests.Boats/SeaAndHullTests.cs` |
| `Scripts/Chart/Tests/BoatPaceTests.cs` | 2 | `core/Tests.Chart/BoatPaceTests.cs` |
| `Scripts/CityKinds/Tests/CityKindsTests.cs` | 16 | `core/Tests.Citykind/CityKindsTests.cs` |
| `Scripts/Far/Tests/ForestFarTests.cs` | 5 | `core/Tests.Far/ForestFarTests.cs` |
| `Scripts/Far/Tests/IslandFarTests.cs` | 6 | `core/Tests.Far/IslandFarTests.cs` |
| `Scripts/Far/Tests/ReachTests.cs` | 9 | `core/Tests.Far/ReachTests.cs` |
| `Scripts/Far/Tests/WorldShapeTests.cs` | 8 | `core/Tests.Far/WorldShapeTests.cs` |
| `Scripts/IslandMaker/Tests/IslandGrowthTests.cs` | 7 | `core/Tests.Islandmaker/IslandGrowthTests.cs` |
| `Scripts/IslandMaker/Tests/MadeIslandStepsCostTests.cs` | 1 | `core/Tests.Islandmaker/MadeIslandStepsCostTests.cs` |
| `Scripts/Land/Tests/CanoeBuildTests.cs` | 4 | `core/Tests.Land/CanoeBuildTests.cs` |
| `Scripts/Land/Tests/HaulTests.cs` | 8 | `core/Tests.Land/HaulTests.cs` |
| `Scripts/Land/Tests/LooseGripsTests.cs` | 5 | `core/Tests.Land/LooseGripsTests.cs` |
| `Scripts/LandPlan/Tests/BeachPlantTests.cs` | 9 | `core/Tests.Landplan/BeachPlantTests.cs` |
| `Scripts/LandPlan/Tests/FallsShapeTests.cs` | 1 | `core/Tests.Landplan/FallsShapeTests.cs` |
| `Scripts/LandPlan/Tests/ForestIslandTests.cs` | 13 | `core/Tests.Integration.Islands/ForestIslandTests.cs` |
| `Scripts/LandPlan/Tests/ForestTreeTests.cs` | 8 | `core/Tests.Landplan/ForestTreeTests.cs` |
| `Scripts/LandPlan/Tests/InlandPlantTests.cs` | 13 | `core/Tests.Integration.Islands/InlandPlantTests.cs` |
| `Scripts/LandPlan/Tests/IslandTests.cs` | 5 | `core/Tests.Landplan/IslandTests.cs` |
| `Scripts/LandPlan/Tests/MadeIslandsBackgroundTests.cs` | 1 | `core/Tests.Landplan/MadeIslandsBackgroundTests.cs` |
| `Scripts/LandPlan/Tests/OldShrineTests.cs` | 7 | `core/Tests.Landplan/OldShrineTests.cs` |
| `Scripts/LandPlan/Tests/PathEverySeedTests.cs` | 2 | `core/Tests.Landplan/PathEverySeedTests.cs` |
| `Scripts/LandPlan/Tests/SeededIslands.cs` | 0 | `core/Tests/SeededIslands.cs` |
| `Scripts/LandPlan/Tests/StrewnTests.cs` | 6 | `core/Tests.Integration.Islands/StrewnTests.cs` |
| `Scripts/Life/Tests/BirdTests.cs` | 11 | `core/Tests.Life/BirdTests.cs` |
| `Scripts/Life/Tests/CryTests.cs` | 1 | `core/Tests.Life/CryTests.cs` |
| `Scripts/Life/Tests/FishTests.cs` | 4 | `core/Tests.Life/FishTests.cs` |
| `Scripts/Look/Tests/ForestShapeTests.cs` | 5 | `core/Tests.Look/ForestShapeTests.cs` |
| `Scripts/Look/Tests/FrondPlanTests.cs` | 5 | `core/Tests.Look/FrondPlanTests.cs` |
| `Scripts/Look/Tests/GrassPlanTests.cs` | 4 | `core/Tests.Look/GrassPlanTests.cs` |
| `Scripts/Look/Tests/GroundLayersTests.cs` | 6 | `core/Tests.Look/GroundLayersTests.cs` |
| `Scripts/Look/Tests/GroundPaletteTests.cs` | 3 | `core/Tests.Look/GroundPaletteTests.cs` |
| `Scripts/Look/Tests/PalmGroveTests.cs` | 8 | `core/Tests.Look/PalmGroveTests.cs` |
| `Scripts/Look/Tests/PalmPlanTests.cs` | 4 | `core/Tests.Look/PalmPlanTests.cs` |
| `Scripts/Look/Tests/SwayPlanTests.cs` | 9 | `core/Tests.Look/SwayPlanTests.cs` |
| `Scripts/Materials/Tests/SwatchTests.cs` | 8 | `core/Tests.Materials/SwatchTests.cs` |
| `Scripts/Patches/Tests/PatchCostTests.cs` | 1 | `core/Tests.Patches/PatchCostTests.cs` |
| `Scripts/Patches/Tests/PatchPackCostTests.cs` | 1 | `core/Tests.Integration.Patches/PatchPackCostTests.cs` |
| `Scripts/Play/Tests/FlightTests.cs` | 10 | `core/Tests.Player/FlightTests.cs` |
| `Scripts/Play/Tests/FootingTests.cs` | 6 | `core/Tests.Player/FootingTests.cs` |
| `Scripts/Play/Tests/FreeHandsTests.cs` | 6 | `core/Tests.Player/FreeHandsTests.cs` |
| `Scripts/Play/Tests/HurryTests.cs` | 28 | `core/Tests.Player/HurryTests.cs` |
| `Scripts/Play/Tests/RestTests.cs` | 11 | `core/Tests.Player/RestTests.cs` |
| `Scripts/Play/Tests/SailorIntentTests.cs` | 8 | `core/Tests.Player/SailorIntentTests.cs` |
| `Scripts/Play/Tests/ThirdPersonTests.cs` | 9 | `core/Tests.Player/ThirdPersonTests.cs` |
| `Scripts/Play/Tests/ViewClearTests.cs` | 5 | `core/Tests.Player/ViewClearTests.cs` |
| `Scripts/Sea/Tests/StormSwellTests.cs` | 8 | `core/Tests.Sea/StormSwellTests.cs` |
| `Scripts/Sea/Tests/SwellBendTests.cs` | 7 | `core/Tests.Sea/SwellBendTests.cs` |
| `Scripts/Sound/Tests/MuffleTests.cs` | 8 | `core/Tests.Sound/MuffleTests.cs` |
| `Scripts/Sound/Tests/SurfHeardTests.cs` | 3 | `core/Tests.Sound/SurfHeardTests.cs` |

## Left in the Editor: fails in plain C# (a finding)

| File (on develop) | Tests | Why |
|---|---|---|
| `Scripts/MadeIslands/Tests/HomeLaneFoundTests.cs` | 1 | it asserts the lane's face and its finder are in two assemblies, which Unity's assemblies make true and one plain test project cannot |

## Left in the Editor: could run in plain C# after a small plain half is cut out of a game class

| File (on develop) | Tests | Why |
|---|---|---|
| `Scripts/Boats/Tests/BoatRideTests.cs` | 3 | `BoatAfloat.SeaJumped`, `SeaRisesAtMost`: sums in a class that moves a Rigidbody |
| `Scripts/Boats/Tests/HullHoleMarkTests.cs` | 5 | `PatchesShown.MarkOf`, `There...`, `NearABreak`: statics of a MonoBehaviour |
| `Scripts/Boats/Tests/LoomTests.cs` | 6 | `Loom.Weaving` and `Loom.Step`: the weaving is a nested plain class of the loom's MonoBehaviour |
| `Scripts/Land/Tests/FootprintTests.cs` | 8 | `Footprints.Mine`, `WetSand.Wetness`: statics of two MonoBehaviours |
| `Scripts/Land/Tests/HomeAheadTests.cs` | 4 | `HomeAhead` is plain; `Islands.FirstSeed` is a static of the islands' MonoBehaviour |
| `Scripts/Land/Tests/PalmShadowTests.cs` | 2 | `PalmStand.ShadowReach`, `Shades`, `ShadeNear`: sums in a class that draws |
| `Scripts/Land/Tests/PathTests.cs` | 4 | `Islands.RocksOf`: a static of the islands' MonoBehaviour |
| `Scripts/Land/Tests/SaveTests.cs` | 6 | `Castaway.BreezeLoaded` (a static of a MonoBehaviour) and the plain `UnitySaveJson` |
| `Scripts/Land/Tests/WashUpTests.cs` | 8 | `WashUp.Weariness`, `Shores`, `LostAfter`, `AboveSea`, `Tick` and `Castaway.StormAt`: statics of two MonoBehaviours |
| `Scripts/Measure/Tests/BenchViewTests.cs` | 4 | `BenchViews` is plain; `Pace` (the sky's) is not |
| `Scripts/Measure/Tests/ViewSeaTests.cs` | 2 | `ViewTaker.SettlesTheSea`: a static of the view taker's MonoBehaviour |
| `Scripts/Play/Tests/PartsTests.cs` | 3 | `Arms.Elbow`, `UpperArm`, `Forearm`: statics of a MonoBehaviour |
| `Scripts/Save/Tests/OldSavesTests.cs` | 3 | `OldSaves.OldFolder`, `CarryOver`: file sums; only its caller reads `Application.productName` and logs |
| `Scripts/Sea/Tests/CalmWaterTests.cs` | 3 | `CalmWater.SlopeVariance`, `Rough`, `Stillest`: pure sums in a class that also sets the shader's globals |
| `Scripts/Sea/Tests/SeaRingsDrawnTests.cs` | 2 | `SeaHeightSources.RingsToDraw` is in the plain half already; `MostDrawn` is in the drawn half (`SeaHeightSourcesDrawn.cs`) |
| `Scripts/Sea/Tests/SprayCloudsStillTests.cs` | 2 | `SprayClouds.StillScatter`, `StillStep`, `StillSteps`: statics of a MonoBehaviour; the scatter is already `SprayScatter`'s (plain), the two numbers would go beside it |
| `Scripts/Sound/Tests/SoundTests.cs` | 4 | `Noise.Make`, `Db`, `Rms`: sums over samples in a file that also makes `AudioClip`s |
| `Scripts/World/Tests/ClockAsksTests.cs` | 5 | `GameClock.Rank`, `Speed`, `Ahead`, `GiveUp...`: the asks are sums; the clock itself reads Unity's `Time` and `Application.isPlaying` |

## Left in the Editor: could run in plain C# after a larger cut

| File (on develop) | Tests | Why |
|---|---|---|
| `Scripts/Boats/Tests/HullsAheadTests.cs` | 2 | `HullsAhead` and `Hull`, MonoBehaviours |
| `Scripts/Land/Tests/GlassSkipTests.cs` | 2 | `Castaway.Glass...` statics, and `Sky.SunDirection` (the sky's MonoBehaviour) |
| `Scripts/Land/Tests/SandcastleTests.cs` | 14 | `LooseThings.Made`: a static of the loose things' MonoBehaviour (five partial files) |
| `Scripts/Land/Tests/TorchTests.cs` | 8 | `Torch.NightSmoke`, `DaySmoke`; the loose things' MonoBehaviours (five partial files) come with them |
| `Scripts/Menu/Tests/SmoothingTests.cs` | 1 | `SettingsApplied.SamplesDrawn` is a sum; `Settings` is kept in `PlayerPrefs` |
| `Scripts/Play/Tests/GustThrowTests.cs` | 3 | `Sailor.Thrown`, `GustThrowsOut`, ...: statics of the sailor's MonoBehaviour (seventeen partial files) |

## Left in the Editor: needs the engine (GameObjects, meshes, shaders, textures, sound clips, scenes, the Editor)

| File (on develop) | Tests | Why |
|---|---|---|
| `Editor/Tests/MaterialColorKeptTests.cs` | 2 | uses `UnityEditor`, `Shader.Find`, `Material`, `Object.DestroyImmediate`, `AssetDatabase`; reads `MaterialColorKept` (touches the engine) |
| `Editor/Tests/ScenePartTests.cs` | 4 | uses `UnityEditor`, `GameObject`, `EditorSceneManager`, `AssetDatabase`; reads `ScenePart` (plain, not in the core yet), `SceneBuild` (plain, not in the core yet), `SailingTestBuilder` (touches the engine), `ModuleScenes` (touches the engine), `StandPart` (touches the engine), `CityScene` (a MonoBehaviour) |
| `Editor/Tests/TestGroundSceneTests.cs` | 1 | uses `UnityEditor`, `EditorSceneManager`, `GameObject`, `GetComponent`, `Physics`, `transform`, `Renderer`; reads `ModuleScenes` (touches the engine), `TestGroundPart` (touches the engine), `SailingTestBuilder` (touches the engine) |
| `Scripts/Air/Tests/FarHazeShaderTests.cs` | 1 | the haze's compute shader run on the graphics card |
| `Scripts/Boats/Tests/MadeSeaTests.cs` | 1 | a scene, Rigidbodies and physics steps |
| `Scripts/City/Game/Tests/CityBoatsTests.cs` | 1 | boats as GameObjects |
| `Scripts/Land/Tests/EverySaveField.cs` | 0 | `SaveTests`' helper, goes with it |
| `Scripts/Land/Tests/FlaxTests.cs` | 6 | the flax rack's slots made as GameObjects |
| `Scripts/Land/Tests/HomeGrownInPlayTests.cs` | 1 | `UnityEditor` |
| `Scripts/Land/Tests/IslandEyesTests.cs` | 1 | `UnityEditor`, a ScriptableObject |
| `Scripts/Land/Tests/KitPostTests.cs` | 1 | the building kit's GameObjects |
| `Scripts/Land/Tests/PlantShapeTests.cs` | 5 | a palm's `Mesh` |
| `Scripts/Land/Tests/QuayPostByPlaceTests.cs` | 2 | a bollard component on a GameObject |
| `Scripts/Land/Tests/RockTests.cs` | 7 | rocks raised as GameObjects with renderers |
| `Scripts/Materials/Tests/MaterialLibraryTests.cs` | 6 | materials, shaders and the scene's looks |
| `Scripts/Materials/Tests/StandInLooksTests.cs` | 2 | `Texture2D`, `Material` |
| `Scripts/Menu/Tests/MarksTests.cs` | 2 | a mark's `Texture` |
| `Scripts/Menu/Tests/MenuHoldTests.cs` | 3 | the pause menu, a MonoBehaviour on a GameObject |
| `Scripts/Net/Tests/VoiceTests.cs` | 1 | a voice's AudioSource on a GameObject (`NetVoice`) |
| `Scripts/Play/Tests/BoardingTests.cs` | 1 | a sailor and a boat as GameObjects |
| `Scripts/Play/Tests/FacesLifecycleTests.cs` | 4 | scenes loaded and reloaded |
| `Scripts/Play/Tests/HeldByAMateTests.cs` | 1 | a sailor, a boat and a handle as GameObjects |
| `Scripts/Sea/Tests/SeaKeptOutTests.cs` | 2 | the sea shader's keyword (`Shader.Find`, `GlobalKeyword`) |
| `Scripts/Sea/Tests/WetSandBindingTests.cs` | 1 | the wet sand's compute shader asset (`AssetDatabase`, `SystemInfo`) |
| `Scripts/Sound/Tests/AskedSoundsTests.cs` | 2 | `AskedSounds.Clip`, an `AudioClip` |
| `Scripts/World/Tests/SettingsTests.cs` | 4 | `PlayerPrefs` |

## Not touched: the sky's, which another builder holds (Editor only)

| File (on develop) | Tests | Why |
|---|---|---|
| `Scripts/Sky/Tests/FireAtEyeTests.cs` | 3 | reads `FireLights` (touches the engine), `Sky` (a MonoBehaviour), `SkyFog` (touches the engine), `SkyForestCap` (plain, not in the core yet) |
| `Scripts/Sky/Tests/FogLookTests.cs` | 3 | reads `Sky` (a MonoBehaviour), `SkyFog` (touches the engine), `SkyForestCap` (plain, not in the core yet) |
| `Scripts/Sky/Tests/GlowAloneTests.cs` | 2 | no engine type and nothing the core lacks: plain today |
| `Scripts/Sky/Tests/GreatStormSeas.cs` | 0 | the core builds it already (`Tests.Sky`, `Tests.Integration.Sailing`); reads `WeatherAheadInPlay` (touches the engine), `Sky` (a MonoBehaviour), `SkyFog` (touches the engine), `SkyForestCap` (plain, not in the core yet), `SeaWavesForJobs` (plain, not in the core yet) |
| `Scripts/Sky/Tests/PaceTests.cs` | 8 | reads `WeatherAheadInPlay` (touches the engine), `UnitySaveJson` (plain, not in the core yet), `Pace` (touches the engine) |
| `Scripts/Sky/Tests/StormSpreadTests.cs` | 3 | no engine type and nothing the core lacks: plain today |
| `Scripts/Sky/Tests/ToneCurveTests.cs` | 3 | reads `ToneCurve` (plain, not in the core yet) |

## Not touched: the sky's, which another builder holds (the core runs them too)

| File (on develop) | Tests | Why |
|---|---|---|
| `Scripts/Sky/Tests/BoltShapeTests.cs` | 8 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/BreezeTests.cs` | 6 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/CalmTests.cs` | 7 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/FogTests.cs` | 6 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/ForestCapTests.cs` | 5 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/GreatStormTests.cs` | 5 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/HomeWindTests.cs` | 2 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/NightSkyTests.cs` | 12 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/StormPassTests.cs` | 4 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/StormTests.cs` | 19 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/SunByPlaceTests.cs` | 5 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/WeatherKindTests.cs` | 7 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/WeatherMapBlendTests.cs` | 6 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/WeatherTests.cs` | 13 | in the core already, from its Unity folder |
| `Scripts/Sky/Tests/WorldWrapTests.cs` | 11 | in the core already, from its Unity folder |
