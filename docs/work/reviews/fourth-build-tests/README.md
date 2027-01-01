# The fourth build's long tests

Brief 645, 31 December 2026, branch `bugfix/fourth-build-tests`, from `stack/play-full-speed-4` at "WHOLE" (6c8683533). **No Unity was here: run, read and counted, nothing was seen.**

**In short.** Everything 633 left of the everyday tests has run, and the worn hills of worlds 2 and 3. **Of the 148 long classes 94 ran whole, 6 in part and 48 not at all:** six hours were not enough on four cores, and the ships' sailing is most of what is left. Every red found is mended. One was a fault a player could meet, one would have stopped a release, the others change nothing in the game.

## The two that matter

1. **A hill of rubble over a gully.** On island 537591792 of world 1, without worn land, the rock's second look (brief 619) laid 25,600 m³ of fallen stone, 59 m high, over a gully some seconds after the island stood, and buried what grew there. It took the gully for a cleft, for one cannot get back out of it, and filled it from its lip down. A place over 150 m² now gets only a stair, no stone over 6 m: 218 m³. The same check as before finds nobody stuck there who was not before (one spot of 0.9 m², elsewhere, with the old code too).
   **With the start files' own words:** 14 islands nearest home were laid with `-old-land`. The 9 with such rock have 24 columns of stone at most, so no hill. Farther islands were not asked.
2. **A release would have been refused:** the castle town's kept room light (`CastleLight/rooms.bytes`) was on no list of the game's licences. It is worked out by the game itself and is on that list now.

## Every red, and from which piece

| Test | `develop` | From | Now |
|---|---|---|---|
| What grows on broken ground is on its top | green | a62a39834, nowhere to be stuck, the rest | mended in the game, with a test of its own |
| The game's licences (2 tests) | green | 4657e82a3, the castle town's rooms lit | mended |
| The walking page's water from below | green | d7c0f0121, a cheaper sea | turned anew, the same picture |
| The islands of seeds 1 to 20 (2 tests, one of them everyday) | not run | c386be25a, the bare hill: a new field, `woodsAfar` | the test passes over it; all old numbers are back, so no island moved |
| No place holds a player: the castle island | not run | the check itself | it took a slit of 2.6 cm in the hard shape under the rock for a hole. A hole now is one only where a body fits through |
| The vastest island's memory | green, 198 MB | a62a39834: notes of 41 MB, kept until the second look has run | the test lets it run, as the game does: 199 MB of 200 |
| The kept print of island 537460720's rock | green | mend 1 above | a new number: one stone of 7 m at a gully's edge is no longer laid, nothing else moved |
| An island takes no more than a tenth longer to make | green | time | red beside other tests, **green alone** |
| The other worlds' places that hold | not run | memory | stopped once for lack of memory, **then 20 of 20 green** |

**Close to its limit:** the time an island takes to make was 16.95 plain sums alone, where 17.6 is allowed and `develop` has 12.85. The vastest island has 1 MB to spare.

## What ran

| | Ran | Result |
|---|---|---|
| The island maker, everyday | 2,598 tests, all | green, one leaves itself out |
| The islands, everyday | 1,998 tests, all | green but for the one mended |
| The tools | all 245 files, 1,686 tests | 1,368 green, 315 leave themselves out (most want a page that is not made here), 3 red and mended |
| Long classes, all projects | 94 of 148 whole, 6 in part | green, or in the table above |
| The hills of the worn islands | worlds 2 and 3: 104 and 55 islands with cliffs | none open. World 1 was 633's |

**Red on `develop` in 625's report and green here:** the people and animals of the home village in 200 worlds, the cliff city's landmarks (`CityLandmarksTests`) and the chalk city's lanes (`TownCoreTests`).

**On what it ran:** the build as it stood at "WHOLE", with 625's three commits laid over it for the speed (not on this branch). After the mends only the classes they touch ran again, and the everyday tests of the raised, kept and quickly standing islands. `unity-compile` built all 88 assemblies after mend 1, the only one in the game's code. `lint`: no errors.

## Not done

**In part:** `EveryWorldStartsTests` (without the rest of a start in 200 worlds), `VillageOverADayTests` (home over a day in 300 worlds and the near village on 300 days are green; the new village, the islands' places and the nine cities are left), `PlayedVoyageTests`, `PlayedCrewTests`, `QuickRunTests`, `WhirlpoolTests`.

**Not at all, shortest first; the first 20 or so are one to three minutes of work each:**
`TwoWorldsLandFirstTests`, `WorldWrapTests`, `WornCityTests`, `PatchFireTests`, `ShipAccessTests`, `CalmTests`, `RamTests`, `CityWallTests`, `OutriggerTests`, `EditorNumbersTests`, `RollDampingTests`, `GrownHomeEverySeedTests`, `ValleyChemistryTests`, `HullDriftTests`, `WeatherTests`, `NewVillageTests`, `EveningDoorPlaceTests`, `SongCitiesTests`, `LastVoyageTests`, `StormPassTests`, `HomeWindTests`, `AfternoonStormsMeasureTests`, `TownHandsTests`, `ShipFireTests`, `SquareShelfCityTests`, `KeelLiftTests`, `DinosaurTests`, `HillWaterTests`, `ThreeCitiesTests`, `IslandPlantsTests`, `UphillFireTests`, `HomePlacesWalkTests`, `ThreePlacesTests`, `BreakingCrestsTests`, `FirstEveningsTests`, `ShipSpeedTests`, `OarsMakeWayTests`, `TownKeptTests`, `MateRescueTests`, `WhichSeaTests`, `ShipPlanTests`, `TheWholeVoyageTests`, `ShipSailsTests`, `ShipOarsTests`, `SeaAnchorTests`, `NoStoneInTheAirTests`, `ShipInAStormTests`, and `TownsTriedTests`, stopped unfinished after 50 minutes beside others.

## What comes next

- **The Mac takes this branch with the build.** Rock kept on a player's disk is made anew once, as after any new build.
- **The rest above on the Mac or the PC before a release:** `slow.mjs --only <classes>`, one of the checks on `chore/slow-checks`, the ships overnight. **`slow.mjs` stops a class after two hours at most here:** the worn hills and the village over a day need longer beside others, so run those alone.
- **To look at in the game:** a rocky island in the first minute after it stands. Right: a stone or two in a cleft. Wrong: a slope of rubble that comes while one looks.
