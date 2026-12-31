# What the long tests have ever found

Read on 31 December 2026 from every issue (1,825, pull requests counted), every comment (2,058) and every commit message of
`develop` (9,067), for the long classes' names beside words such as red, fails, caught. **Read, not run again.** A fault nobody
wrote down is not here, and a test written for a fault already known counts one. Only separate faults that no everyday test met
are counted; the same red named ten times is one.

**36 of the 141 long classes have found something. 105 have not,** but many of those are a week old: 23 and 24 December
brought most of the voyages, the dinosaurs, the hill lakes and the walks.

| Class | Faults | What, and where it is told |
|---|--:|---|
| `FogTests` | 3 | fogs at the edge of a bank that never thickened (#89); a fog's minutes and how far one sees in it, broken by "breezes, fog and calms by heat" (#1294); fogs too shallow (#1334) |
| `CityPlanTests` | 3 | an oil seller on a cut face (#831); a name sign left at a corner's old end (#856); street furniture in the ways (1aa4b48e3) |
| `WhichSeaTests` | 2 | the village canoe beam-on in a gale (#1477); again after the currents (#1504) |
| `PlayedCrewTests` | 2 | a crew poor for 23 hours after the forest island moved (#782); one crew's share at 8% (ce23a9f4e) |
| `PlayedVoyageTests` | 2 | somebody hops 0.9 m at midnight; the crew's launch comes later (`docs/research/checks/the-long-reds.md`) |
| `StormPassTests` | 1 | too many storms over the village (#681) |
| `StormTests` | 1 | storms weighed with no home lane, as its finder was missed (e14cca811) |
| `HomePlantedTests` | 1 | home's plants on five other worlds (98bc7b034) |
| `MadeIslandsOutlineSeenTests` | 1 | far outlines 2.5 m off (#251) |
| `MadeLookTests` | 1 | 467 rocks in no stone of their island (dd32e83ba) |
| `RaisedTheSameTests` | 1 | the near isle's print moved by a merge (d38889652); its other reds were meant changes |
| `SettlementMeshesKeptTests` | 1 | the paint counted as shape after a merge (`the-long-reds.md`); its other reds were meant changes |
| `IslandSeedsTests` | 1 | seeds 4 and 9 moved over four merges with nobody knowing (#957) |
| `RoostCircleTests` | 1 | cd22ba4d6 |
| `MastTests` | 1 | the masts after the boats' new speed (#837) |
| `OarsMakeWayTests`, `QuickRunTests`, `WhirlpoolTests` | 1 each | three things the first cut of the roll's damping broke (#1524) |
| `SeaAnchorTests`, `ShipInAStormTests` | 1 each | the ship rolls 38 degrees and one start of twelve is lost, after the currents (#1504) |
| `ShipOarsTests` | 1 | one rower no longer brings the stiffer ship into the wind (#640) |
| `ShipSinkTests` | 1 | a ship full of water at no place and with no end of speed (#865) |
| `CityHouseFormsTests` | 1 | three of six houses in a lane alike (#754) |
| `CityJoinsTests` | 1 | streets narrower than their rank (44c5f59d9) |
| `CityOpenTests`, `CrowdTests` | 1 each | a lane's front wholly open; people within walls (#869) |
| `CityShoreTests` | 1 | streets under the sea's reach (#701) |
| `CityYardTests` | 1 | a slip that does not run into the water (34f7ecb7b) |
| `CityLandmarksTests` | 1 | streets of the cliff city that see no landmark: **red now** |
| `StreetBedsCityTests` | 1 | the chalk city's streets not level (#1005) |
| `TalkCityTests` | 1 | an ask under the wrong sky (6f86e7007) |
| `TownHandsTests` | 1 | 16 of 53 ladders nobody could climb (`the-long-reds.md`) |
| `TownKeptTests` | 1 | 36 places that could not be read again (b62e0fbcb) |
| `KitFurnishTests` | 1 | two rooms alike (#740) |
| `IslandsKeptTests` | 1 | the island cache copied what the catalogs hold (#883). **It never saw that no other process could read the cache** |
| `MadeIslandsMemoryTests` | 1 | the largest island's memory (a740b923a, #1763) |

Not counted: `WorldWrapTests` (13 mentions, all of them the Editor's order of tests), `MadeIslandsBackgroundTests` (13: it times its own thread and
fails on a busy machine), `ViewsTests` (one island over its limit, called luck in #1593), `StartsQuicklyTests` (numbers taken anew for a larger island),
`EditorNumbersTests` and `ShipSpeedTests` (they catch faults planted to try them, which says they can).
