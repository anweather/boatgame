# What of the old planner still has a reader (#1794, brief 510)

The old planner of the great cities is everything the game reaches only through `CityLayouts.Lay`. This page says what falls when that one call is taken out, what does not fall because something else reads it, and who.

**How it was found:** a small program (not kept) read every C# file of the game with the compiler's own library, followed every reference from every member, and asked what nothing reaches once the call in `IslandMaker.Tread` is cut and `TownPlans` is gone. In 81 files some 10309 lines of code fall (blank lines and field groups are counted roughly). One reference in 29 could not be followed, nearly all of them to Unity's own types; before a file is deleted let `node tools/check/unity-compile.mjs` say so too.

## Who still calls it

| Caller | When | What must happen first |
|---|---|---|
| `IslandMaker/IslandMaker.cs`, `Tread` | in every game without `-land-first`, which is off for everybody | the switch on for all |
| the same | with the switch on, for a kind with no recipe: **caps**, and **hulks** until its own planner's branch is in the world | the caps need land of two heights at a place; the hulks are brief 511's |
| the same | with the switch on, when none of twelve islands fits a city's place in a seed (`FirstIslands.Choose` gives nothing) | more turns, or a bare island there |
| `IslandMaker/TownPlans.cs` | never in the game; only the text tool `core/Islands city` asks it | nothing: it can go today |
| `core/Islands/CityTool.cs`, `ShoreTool.cs`, `PlanExport.cs`, `EdgesTool.cs` | by hand: the city in letters, the shore, the paper map (`tools/city/planner.html`) | they are pointed at the new plan or go too |

## Files that go whole (29, 4975 lines)

Nothing in the game reads these but the old planner itself.

| File in `IslandMaker/` | Lines | Tests and tools that name it |
|---|---|---|
| `CityForks.cs` | 192 | none |
| `CityFurnishing.cs` | 145 | `CityPlanTests.cs` |
| `CityGreatGround.cs` | 96 | `CityPlanTests.cs`, `Islands/CityTool.cs` |
| `CityGreens.cs` | 218 | `CityOpenTests.cs` |
| `CityHooks.cs` | 104 | none |
| `CityHousing.cs` | 253 | `PlanExportTests.cs`, `Islands/PlanExport.cs` |
| `CityKnits.cs` | 245 | none |
| `CityLandings.cs` | 118 | `CityPlanTests.cs`, `TerraceStairFitTests.cs`, `Islands/EdgesTool.cs` |
| `CityMending.cs` | 334 | none |
| `CityOnTheBeds.cs` | 238 | `CityCorridorsTests.cs` |
| `CityPatterns.cs` | 346 | `PlanExportTests.cs`, `Islands/PlanExport.cs` |
| `CityPlaceThings.cs` | 63 | none |
| `CityRehoused.cs` | 234 | none |
| `CityRowFill.cs` | 165 | none |
| `CitySights.cs` | 356 | `CityLandmarksTests.cs`, `Islands/SightsTool.cs` |
| `CitySpots.cs` | 156 | `CityPlanTests.cs` |
| `CitySquareEnds.cs` | 78 | none |
| `CitySquareFit.cs` | 157 | none |
| `CitySquareFronts.cs` | 75 | `CityCorridorsTests.cs`, `CitySquaresTests.cs` |
| `CitySquareStreets.cs` | 192 | none |
| `CityStreetLines.cs` | 88 | none |
| `CityTakenGround.cs` | 36 | none |
| `CityTrades.cs` | 195 | `CityPlanTests.cs` |
| `CityWorkshops.cs` | 148 | `CityPlanTests.cs`, `CitySquaresTests.cs`, `Islands/CityTool.cs` |
| `CityYardHomes.cs` | 88 | none |
| `LineBox.cs` | 84 | `CrossingRunsTests.cs` |
| `StreetTurns.cs` | 133 | none |
| `TownCore.cs` | 313 | `Experiments/E1121/Program.cs`, `Experiments/E1121/RowTrial.cs`, `TownCoreTests.cs` |
| `TownPlans.cs` | 125 | `Islands/CityTool.cs` |

## Files that go but for a little (27, 4428 lines fall)

Move what stays to where it is read, then delete the rest. "Never the planner's" are members the old planner does not reach: tests, tools and measurers ask most of them.

| File in `IslandMaker/` | Falls | What stays, and who reads it |
|---|---|---|
| `CityCornersInside.cs` | 296 of 297 | `OutsideMost`: CityWalls |
| `CityRoads.cs` | 275 of 277 | `JoinWithin`: CityMajors, CityWallLoops, CityWallRoads; `FrontWithin`: CityFronting; `FrontWithin`, `JoinWithin`: CityNetwork |
| `CityStandings.cs` | 100 of 101 | `Upwind`: CityOpen |
| `StreetGrades.cs` | 82 of 83 | never the planner's, only in the same file: `StepsFrom` |
| `CityQuarterEdges.cs` | 216 of 219 | never the planner's, only in the same file: `Length` |
| `CityLandmarks.cs` | 124 of 126 | never the planner's, only in the same file: `GreatLeast`, `GreatAfloat` |
| `LevelPlaces.cs` | 181 of 186 | never the planner's, only in the same file: `TopAt` |
| `CityJoins.cs` | 99 of 102 | `IsJoint`: CityDecks, PavedStreets, StreetSides, CitySums, CityTrodden, CityBare, CityRows; `LaneJoint`: CityFloors, SquareStairs, StreetUpkeep; `IsJoint`, `LaneJoint`: CityPaving |
| `CityLayouts.cs` | 299 of 310 | `Lane`: SideStreets, CityQuarterLooks, CityWords, SquareStairs, StreetUpkeep, CityDoorsFilm; `Major`: CityFronted, CityStreetSides, PavedStreets, Levelled; `Minor`: DikeGrid, FreshTerraces, GirthRows, RibRows; `Major`, `Minor`: FreshLife, MainWays, CityMainStreet; `name`, `theme`, `weatherFrom`: LandFirstCities, FirstIslands, WorldSites; `Lane`, `Major`: CityPaving; `name`, `theme`: IslandMaker; and 3 more groups; never the planner's, only in the same file: `key` |
| `StreetBedLaying.cs` | 332 of 347 | `MeetMost`, `MeetWithin`, `StairAt`: SquareStairs; `StairSteepest`: TerraceAlong; never the planner's, only in the same file: `RampLeast` |
| `CityStreetEnds.cs` | 103 of 108 | `End`: CityWords, HinterlandMaker, SquareStairs |
| `CitySquares.cs` | 188 of 199 | `Stone`: CityFurniture, ChalkKit, KitBuildings; `IsSquare`: CityNetwork, CitySquareSites; `Discs`: CityPlotRules |
| `CityFronting.cs` | 157 of 169 | never the planner's, only in the same file: `UnnamedFronted` |
| `CityMeetings.cs` | 112 of 121 | never the planner's, only in the same file: `NarrowestHalves` |
| `CityBeside.cs` | 119 of 129 | `Raised`: CityBlocks; `Back`, `Left`, `Mirrored`, `None`, `Right`: ChalkCitySides |
| `HouseForms.cs` | 214 of 234 | `Bone`, `depth`, `width`: BoneVillage; `depth`, `width`: CityPlot; `Key`: CityOpen; `Bone`: CityThemes |
| `CityPlaces.cs` | 143 of 166 | `IsPlace`: CityJoins, TerraceAlong; `Kind`, `places`: FittedOut; `PlaceAt`: CityClear; `IsPlace`, `Sarsen`: CitySquares; `Gate`, `IsPlace`, `RectOff`: CitySquareSites; `Kind`, `Sarsen`, `Well`, `Yard`: FreshLife |
| `CityPlotRules.cs` | 63 of 74 | `OffTheLine`: SquareStairs |
| `EarthRuns.cs` | 265 of 325 | `line`: TalkTowns, SquareEdges, FreshBanks; `Every`, `line`, `of`: FreshLife; `Every`: StreetBed; `area`, `closed`, `face`, `line`, `name`, `of`, `outward`, `street`, `terrace`: EarthworksLaid; `Whole`, `face`, `line`, `name`, `outward`, `street`: Levelled; `face`, `line`, `name`, `outward`, `street`: SteppedWalls; `Skirt`, `face`, `line`, `outward`: StreetBedRuns; never the planner's, only in the same file: `Length` |
| `CityQuarterLooks.cs` | 275 of 342 | never the planner's, only in the same file: `laneWidth`, `footprint`, `touching`, `apart`, `houses`, `dressing`, `KindAt`, `byFloors` |
| `CityWords.cs` | 81 of 102 | `GateSigns`, `Sign`: FittedOut |
| `CityRows.cs` | 143 of 191 | `Clear`, `FrontedBy`, `Line`, `Met`: CityMainStreet; never the planner's, only in the same file: `InPlay`, `Mouth`, `CoreStreets`, `Share`, `CoreStreet`, `Core` |
| `CityStreetSurface.cs` | 211 of 305 | never the planner's, only in the same file: `OverlapCellPairs`, `OverlapPair`, `OverlapMetres`, `SeenAcross`, `Covered`, `Slivers`, `Widths` |
| `SquareShelf.cs` | 123 of 189 | `Off`: LevelPlaces, CitySquareSites; `Lean`: EarthworkFace, EarthworkFaceBoarded; `FaceHigh`, `Lean`, `behind`: EarthworksLaid; `Bearings`, `Way`, `at`, `reach`, `rim`, `widest`, `y`: SquareForm; `Off`, `Reach`: PavedStreets; `Off`, `Shaped`: StreetBed; `Reach`: CityPaving; and 2 more groups |
| `CityOpen.cs` | 141 of 223 | `Green`: TalkTowns, CityOpenGround, CityPaving, CityStreetSides, FreshLife, FreshPlots, CityBare; `Open`, `UsesOf`: FittedOut; its constructor, `Downwind`, `Edge`, `Water`: CityThemes; never the planner's, only in the same file: `PlayPath`, `PlayGround`, `PlaySand`, `PlayPathWide` |
| `StairBed.cs` | 40 of 65 | never the planner's, only in the same file: `Reaches`, `Cut`, `FootUnder`, `FloorUnder`, `CutUnder` |
| `CityStreetCrossings.cs` | 46 of 87 | `Line`, `Nearest`: CityLandGate; `DirAt`, `HalfOf`, `Line`: CityStreetSurface |

## Files that stay and lose a part (25, 906 lines fall)

| File in `IslandMaker/` | Falls | What stays, and who reads it |
|---|---|---|
| `CityWork.cs` | 176 of 359 | `H`, `MarkPlot`, `Unplace`, `afloat`, `plan`, `seed`: CityOpen; `plan`, `theme`: CityWords; its constructor, `Free`, `H`, `Kept`, `Lay`, `Line`, `Mark`, `MarkCircle`, `MarkPlot` and 11 more: FittedOut; `Free`, `H`, `Kept`, `Mark`, `State`, `afloat`: CityYard; `Line`: CityWallRoads |
| `CityMajors.cs` | 84 of 178 | never the planner's, only in the same file: `points`, `within`, `All`, `road`, `Metres`, `metres` |
| `CityShore.cs` | 133 of 294 | `Boards`, `Floats`, `MarketDeck`: CityYard; `Boards`, `FillPad`, `Reach`: FittedOut; `Margin`: CityScene; `FillPad`: CityGround; `Line`: CityWallSite; never the planner's, only in the same file: `to`, `points`, `Length`, `Wet`, `Within`, `Metres`, `StreetMetres`, `street` |
| `CityWallOutside.cs` | 44 of 112 | `FromPlot`: CityLandGate, CityWallCliffTops, CityWallWater; `OutsideRoom`, `Things`: CityWallBeyond, CityWallTown; `FromPlot`, `OutsideRoom`: CityWallLine; `AreaPoints`, `FromPlot`: CityWallWayRound; `Crossed`, `TakeIn`: CityWalls; `AreaPoints`: CityWallLoops |
| `StreetBeds.cs` | 92 of 313 | `Add`, `All`, `byTheMetre`: BedsOnLand; `Add`, `Clear`, `DrawnUnder`, `UnderFlags`, `byTheMetre`: FreshLife; `Cell`, `Key`, `cells`: StreetBedRuns; `Bank`, `Count`, `Deepest`, `Fills`, `FillsFrom`, `FillsOver`, `FillsTwice`, `FillsWhole`, `KeptEases` and 17 more: StreetBedShaped; `Add`, `DrawnUnder`, `UnderFlags`, `byTheMetre`: FittedOut; `Count`, `byTheMetre`: MadeGroundWorked; `Apply`, `Count`: IslandShape; and 2 more groups; never the planner's, only in the same file: `HeldAtItsFoot`, `Kept`, `LineUnder`, `MoveSign`, `Drawn`, `FineGrid`, `CarriedSlope`, `CarriedPast` |
| `CityLines.cs` | 18 of 62 | `Segment`: CityWaysClear, FieldPlot, HinterlandVillages, SquareStairs; `Cross`: CityLandGate, CityWallLoops, CityWallRoads, CityWallSite; `Along`, `Perp`: FittedOut; `Segment`, `Within`: CityWall; `Cross`, `Segment`: CityWallGates; `Within`: CityWallPast |
| `CityPlan.cs` | 39 of 142 | `theme`: CityDoorLamp, CityIndoorsShown, BrinePans; `wall`: CityWaysClear, CityWallGates, CityWallLoops; `stairs`: CityStairs, StreetBedLaying; `wind`: CitySmoke, HinterlandVillages; `slip`: CityBoats, FirstIslands; `Rules`: CityPlotRules, CityRows; `shipyard`: CityWallWater, CityWallWayRound; and 66 more groups; never the planner's, only in the same file: `Laid`, `planted`, `pans`, `boarded`, `FurnitureByKind`, `rock`, `wornEdges`, `moved` |
| `CityMainStreet.cs` | 26 of 100 | never the planner's, only in the same file: `narrowest`, `FrontedShare`, `Measure`, `fronted`, `Every`, `measured`, `widestOther`, `shops` |
| `CityYard.cs` | 78 of 354 | `Square`: CityPaving, PavedStreets, StreetSides, FreshLife, CityTrodden, CityBare, CityStreetLevel; `Beyond`, `Head`, `KeepRun`, `Lay`, `Run`, `Slips`, `Square`: FittedOut; `afloat`, `along`, `depth`, `foot`, `wayOut`, `yard`: CityBoats; `GradeOf`, `afloat`, `along`, `footHeight`, `head`, `headHeight`, `yard`: SlipInPlay; `afloat`, `headHeight`, `keelFrom`, `keelTo`, `shipFrom`, `shipTo`, `yard`: CityBlocks; `afloat`, `depth`, `dredged`, `footHeight`, `headHeight`, `wayOut`, `yard`: CityScene; `Beyond`, `along`, `foot`, `head`: CityKeep; and 2 more groups; never the planner's, only in the same file: `DoorsOverWater`, `Holds`, `SquaresLaid`, `PromisedSquares` |
| `Embankment.cs` | 30 of 140 | `Clear`: IslandMaker; `Apply`, `Count`, `Made`, `On`: IslandShape; `Count`: MadeIslands; never the planner's, only in the same file: `DrawnReach`, `Carried`, `Masonry`, `Drawn`, `ByAWall`, `Top` |
| `CityWallCliffTops.cs` | 22 of 107 | `CliffBack`: HinterlandMaker; `OnTheCliffTop`: CityWallEnd |
| `StreetBedRuns.cs` | 10 of 59 | `runs`: TalkTowns, CitySums; `runCells`, `runs`: StreetBeds; `Ran`: FreshLife; never the planner's, only in the same file: `AnyBy`, `StreetNear`, `OnASeam`, `Works` |
| `CityPlans.cs` | 19 of 126 | `Freeboard`: SlipInPlay, CityDecks, CityMarketPlace, CityPaving, HulkCityHulls; `Households`: CityTowns, FreshLife; `Radius`: CityWalls, Sites; `Home`: CityMainStreet, CityPlotRules; `Margin`: CityShore; `BerthDepth`, `BuildingMostRise`, `Cell`, `CliffSlope`, `Densify`, `Freeboard`, `Margin`, `PlotLowest`, `PlotMostRise` and 4 more: CityWork; `Cell`, `Freeboard`, `Margin`, `QuayDepth`: CityYard; and 4 more groups; never the planner's, only in the same file: `HarbourRadius`, `DeckAt`, `WalkPace`, `PontoonStep`, `HouseholdMean`, `PontoonLongest`, `WalkSeconds` |
| `CityNetwork.cs` | 34 of 302 | its constructor, `Nearest`: CityFronted, CityStay, CityWalk; its constructor, `Belongs`, `Nearest`, `RouteNodes`, `market`, `nodes`, `plan`, `streetOf`: CityMainStreet; `Counted`, `Door`, `Joined`, `Nearest`, `market`, `nodes`, `piece`, `plan`: CityWalks; `Door`: CityFronting; never the planner's, only in the same file: `From`, `Apart`, `Gap`, `StreetsApart`, `Route` |
| `CityThemes.cs` | 43 of 479 | `YardDeep`, `YardWide`: BoneKit, CapKit, ChalkKit, ConeKit, RookeryKit, SaltKit, StiltKit; `KitOf`: BrinePans, CityAfloat, CityBoardwalks, CityDecks, CityFronts, EarthworksLaid; `afloat`: StreetSteps, CityExtent, CityWalls, HinterlandMaker; `kit`: CityDoorLamp, CityWindowsShown, CityStairs, CityPeople; `id`: CityFacesFilled, CityIndoorsShown, CityFieldWalls; `name`: CityBoats, CityScene; `Rules`: CityPlan, CityWallStyles; and 42 more groups; never the planner's, only in the same file: `Names`, `Assign`, `SameAs`, `Best`, `OwnRecipe`, `Fit`, `merged`, `NearestTakes` |
| `SquareStairs.cs` | 19 of 238 | `EndsAtOne`, `Serves`: CityNetwork; never the planner's, only in the same file: `ToTheHead`, `Along`, `street`, `fromItsEdge`, `FromAnotherTerrace`, `Put`, `OnEdge`, `Keep` |
| `CityPlanRules.cs` | 15 of 204 | `laneHalf`: CityLandGate, CityNetwork; `terrace`: CityKinds, IslandMaker; `Ordered`: CityWallRoads; `HalfOf`, `majorHalf`: CityWork; `Squares`: CitySquares; `Of`: CityThemes; `HalfOf`: FittedOut; and 6 more groups; never the planner's, only in the same file: `HalvesOf`, `ForTown` |
| `CityWallGates.cs` | 8 of 125 | `GatePiers`, `Gates`, `LeadsOut`, `OnTheLandSide`: CityWalls; never the planner's, only in the same file: `GatesAtTheWall`, `MainRoadsUngated`, `GatesOffTheMainRoads` |
| `CityCells.cs` | 8 of 141 | its constructor, `Free`, `H`, `Holds`, `Kept`, `Mark`, `MarkCircle`, `Plot`, `Road` and 3 more: CityWork |
| `CityPlot.cs` | 2 of 41 | `Side`: CityRows, CityYard, BankAndDitch, RoundTheCity; `street`: CityAfloat, KitDoorstep, CityWallRoads; `Points`: CityExtent, CityWallOutside, CityWallWayRound; `at`, `depth`, `form`, `front`, `mirrored`, `standing`, `type`, `width`: CityFarmsteads, CityHamlets; `Building`, `BuildingDepth`, `BuildingWidth`, `floor`: CityNightLights, CitySkyline; `type`: CityBoats, CityBlockSkin; `Building`, `BuildingDepth`, `BuildingWidth`: SquareEdges, CityHoused; and 27 more groups; never the planner's, only in the same file: `onPoles`, `Open`, `onBoards` |
| `CityStreet.cs` | 1 of 30 | `island`: CityExtent, CityLandGate, CityNetwork, CityRows, CityWallBeyond, CityWallLoops; `way`: CitiesInWorld, CityBlocks, CityBoardwalks, CityFarmsteads, CityFronts; `Lane`: CityPromises, FreshPlots, Levelled; `level`: KitDoorstep, CityStreetLevel; `Length`, `island`: CityQuarterLooks, CityStreetSurface; `name`: CityHouses, CityTowns; `foot`, `street`, `top`: TerraceAlong, TerraceStairFit; and 29 more groups |
| `StreetBed.cs` | 2 of 95 | `before`, `half`, `path`, `stands`, `street`, `under`: BedsOnLand, FittedOut; `Length`, `before`, `half`, `path`, `stands`, `street`, `under`, `walls`: FreshLife; `Bounds`, `Measured`, `Nearest`, `Off`, `Segments`, `at`, `fillsTheSea`, `half`, `path` and 5 more: StreetBeds; `Nearest`: StreetBedRuns; `Nearest`, `Off`, `Round`, `Stands`, `Walled`, `shelf`, `small`, `y`: StreetBedShaped |
| `TerraceStairFit.cs` | 1 of 118 | `Fits`: SquareStairs; `Fits`, `Out`: TerraceAlong; `Tread`: StairBed; never the planner's, only in the same file: `MostSteps` |
| `City/KitStair.cs` | 1 of 162 | `Stone`: ChalkKit, ConeStreetKit, SaltStreetKit; `Of`, `Wide`, `cut`: CityStairs; `Laid`: BoneFace; never the planner's, only in the same file: `Cheek`, `Sloped`, `Coping`, `Parapets`, `OverTheGround`, `.ctor`, `turn`, `Landing` |
| `IslandShape.cs` | 1 of 621 | `Compass`: SailToThePools, SailToTheSpires, CountryBone, CountryCaps, CountryChalk, CountryCliff, CountryCone and 1 more; `Height`: CitiesInWorld, CityExtent, CityPeopleFace, CityCells, CityWallWater; `site`: PoolLand, SleepingHillIsle, SpireLand, StemLand, CutLand; `GroundAt`, `Height`: CityLandGate, CityWallEnd, CityWallShore, CityWallWayRound; `Edge`: CityKeep, Earthwork, DoorWind, IslandMark; `Bearing`: PoolIsle, SpireIsle, CutIsle, CutPlaces; `kept`: IslandsKept, SitePlanner, EveningDoorHanded, NewHomeLaid; and 41 more groups; never the planner's, only in the same file: `GrownShape`, `Shore`, `CliffAt`, `FieldAt`, `Sand`, `clipped`, `Under`, `gorge` |

## What does not fall

- **The plan's record** (`CityPlan`, `CityPlot`, `CityStreet`, `CityArea`), the themes and the kits: the new planner writes the same record, so all that draws, walks, talks and lights a city reads on as before.
- **The city's wall** (`CityWall*`): the new cities have it laid by the same rules.
- **`CityWork`, half of it, and `CityYard`:** `LandFirst/FittedOut` finds the shipyard's place and the gardens with them.
- **`StreetBeds`, `EarthRuns`, `SquareShelf`:** the record of a street's bed and of a wall stays; what lays them for the old plan falls.
- **`HinterlandVillages`** and all of the land round a city: both planners' cities get it.

## An order for the task

1. `TownPlans` and its half of `CityTool`: today, on its own.
2. The switch on for everybody, the hulks in the world, the caps' land.
3. The call in `Tread`, with the files of the first table and their tests.
4. File by file the second table, then the third. After each, the compile and `core/Tests.Freshcity`.
