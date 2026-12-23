# The new village (S09, #1629): a camp the first night, then the same eight households' homes

The same people as the starting village (`HomeVillageData`), laid on the island the old song leads to by
`NewVillage.Lay` (`unity/Assets/Boat/Scripts/IslandMaker/City/NewVillage/`), which knows its ground only by two marks (the
fire's place and the landing) and what is taken there already. `new-village.jpg` is seed 3's: the first evening, day 4 and
day 12, drawn by the kit bench (`python3 tools/kit-bench/new_village_sheet.py <folder> <out.jpg>`).

## Seeds 1 to 5

`dotnet run --project core/Islands -c Release -- new-village table 1 5`; `NewVillageTests` holds each of them to every rule.

| seed | island | fire from the landing | homes on stilts, stone platforms, footings | highest pad wall | steepest way (rise over run) | works with a place |
|---|---|---|---|---|---|---|
| 1 | palm isle | 106 m | 3, 5, 0 | 0.62 m | 0.51 | 6 of 6 |
| 2 | palm isle | 99 m | 3, 5, 0 | 0.47 m | 0.24 | 6 of 6 |
| 3 | palm isle | 78 m | 3, 5, 0 | 0.42 m | 0.33 | 6 of 6 |
| 4 | thorn scrub | 116 m | 3, 3, 2 | 0 | 0.22 | 6 of 6 |
| 5 | green downs | 85 m | 3, 1, 4 | 0.37 m | 0.39 | 6 of 6 |

On 29 made islands with room for a village (`new-village trial 40`) 27 are laid with no fault. The other two: a bird
mountain with no beach by the landing for the canoe shed, and a thorn island whose only way up is a steep bank. `faults` says so.

## What rises on which day

A plain sum of the clock and the deeds (`VillageRising`). "Brings timber": 4 a day for six days. "Two crossings": the growers,
the weaver, the net-mender and the old folk first, the rest on day 3, with the same timber. Days since the first landing; a
day is 20 minutes of play.

| what rises | brings timber | brings no timber | two crossings | timber and three works |
|---|---|---|---|---|
| the board and the stall | 1.3 | 1.9 | 1.7 | 1.3 |
| the old folk's hut | 1.9 | 3.1 | 3.1 | 1.9 |
| the walk-in hut | 2.6 | 4.3 | 3.7 | 2.6 |
| the weaver's hut | 3.2 | 5.4 | 4.3 | 3.2 |
| the net-mender's hut | 3.8 | 6.6 | 4.9 | 3.8 |
| the fishers' long house | 4.7 | 8.3 | 5.6 | 4.7 |
| the reef fishers' hut | 5.3 | 9.4 | 6.2 | 5.3 |
| the boatwright's house | 6.1 | 11.1 | 6.9 | 6.1 |
| the young fishers' house | 6.8 | 12.7 | 7.7 | 6.8 |
| the loom's shelter | 7.0 | 13.2 | 7.9 | 7.0 |
| the canoe shed | 7.5 | 14.3 | 8.3 | 7.5 |
| the smokehouse |  |  |  | 8.5 |
| the loom house |  |  |  | 10.6 |
| the longhouse |  |  |  | 14.7 |
| everyone under a roof | 6.8 | 12.7 | 7.7 | 6.8 |

The camp's fire is lit half an hour of the game's day after the landing (25 s of play), its first sail is up 38 s later and
its fifth 3.5 minutes after the landing. Building begins after one day.

## Settings, each a plain reading until the paper play (#1624)

| Setting (`RisingSettings`, `RisingDeeds`) | Now | What it answers |
|---|---|---|
| `RisingDeeds.ashore` | one crossing, all 24 | how many crossings, and who is on each; a household that never comes gets no home |
| `saved` | everything | what is saved: nets, loom, cloth, seed nuts, food, chest, canoes. Nets, loom and canoes left behind are made anew (`remadeDays` 2 each); the rest are gone |
| `worksThatCome` | all that were paid for | which of the village's works come over |
| `workTimber`, `workDaysATimber` | the ladder's own timber, 1.5 | what a work costs to raise again: no coins, only hands and timber |
| `campDays`, `fireHours`, `sailHours` | 1, 0.5, 0.75 | how long the camp takes |
| `grownHands`, `oldHands`, `buildShare` | 1, 0.5, 0.5 | whose hands build, and how much of their day (the rest is fish and water) |
| `cutDays` | 2 | hand-days to cut one timber the crew did not bring |
| `...Timber`, `...Days` | home: 2 and 4 (round), 3 and 5 (long) | what each thing takes |

Never settled by a setting: the order. The board and the stall, then homes with old folk and children first, the loom's
shelter, the canoe shed, what is made anew, the works.

## Where home is: everything that reads its place

For the curator and the user, before #1631. Nothing here was changed. **Moves**: should follow the village once it is
raised. **Stays**: is the old island's, or the world's own zero. **Ask**: a real choice.

| What | Where it is read | Should it move? |
|---|---|---|
| The home waters' calm: no storm within 6 km, fading over 4 | `Storms.Home`, `homeAt` (`Sky/Storms.cs`, `WeatherCells.cs`) | **Ask.** Moving it shelters the new home, but every storm of the seed is planned round it, so the whole sky changes at that moment. Advised: move it, once, while the crew is ashore |
| Storms turning aside, and coming together in sight of home (44 km) | `Storms.Together`, `Track`, `WatchedAt` | moves with the calm, as one |
| The stormy seas, 56 km from home | `Storms.SeasMiddle` | **stays**; it must not lie over the new home, so check it against `NewHome` |
| Fogs and calms kept off home | `Fog.cs`, `Calm.cs` | moves with the calm |
| How warm home is (heat, fog, breeze and ice prices measured against it) | `Warmth.HomeFromWall`, `Calm.Hot`, `LandAndSeaBreeze`, `IceTrade.HomeMean` | **stays**: it is the yardstick; the new home has its own warmth |
| The clock's noon (hours east of home) | `Warmth.HoursEast` | **stays** |
| The home lane, kept clear to the nearest city | `LandPlan/HomeLane.cs` | **Ask.** Left alone, the kept lane runs from an empty dock. Advised: move its home end |
| The ruining storm itself | `Sky/RuiningStorm.cs` | **stays** |
| The chart: its middle, its yardstick and scale | `Chart.cs`, `ChartSpan.cs`, `ChartSheetPlan.cs` | **stays**: redrawing round another middle would lose the crew's own chart |
| The chart's mark for the village, and whether one is in it | `CrewChartFeed.VillageAt`, `InVillage`, `CrewChart.cs` | **moves**; the old mark becomes a ruin's |
| Where an ask is given, delivered and paid; the board's reach | `Asks/AskPlaces.cs` (home's dock) | **moves**, with the asks open at the time |
| The stall, the market and the village's chest | `Settlement.Home` (place 0), `Economy` | **moves**: the same settlement and chest at a new place; how far it is to everyone changes, so its trade does |
| The village's works and their upkeep | `VillageWorks.place` | **moves**; none works until raised again |
| The people, their homes, spots and days | `City/Game/TalkTownsHome.cs`, `TalkTown.centre` | **moves** |
| The village drawn: huts, doors, beds, ground, ways, things | `HomeVillageDrawn`, `HomeVillageLaid`, `VillageHomes`, `IslandPlan.VillageGround` | **both**: the ruin at the old, the new plan at the new |
| The fire, its smoke and the torches | `Land/Village.cs`, `VillageFires.cs` | **moves**: `SmokeOverTheCamp`, then `SmokeOverTheVillage` |
| Where a crew washes up when no shore is near | `WashUpPlan.OrHome` (home's dock) | **moves** |
| The places one sits and sleeps | `Play/RestingPlaces.cs` | **moves**; the old hut only if it stands |
| The loom, the flax rack, the mould shelf, the canoe yard | `Loom.cs`, `CanoeBuild.cs`, `HomeVillageSite.Pieces` | **moves**; the new plan has no mould shelf, new mast or launching place yet |
| The dock, its bell and posts, and where the crew's own boats lie | `VillageDock.cs`, `DockPlan.cs`, `OwnRafts.cs`, `OwnRaftPlan.cs` | **Ask.** The new village has a landing and no dock; the quay is one of the works. Advised: a small dock as a thing that rises |
| The charm shelf in the village | `Meteor/CharmHands.cs`, `CharmShelfPlan.cs` | **moves** |
| The home island's places, path, birds' roost, gardens and shore plants | `HomePlaces`, `HillPath`, `Life/Colony`, `GardenFlora` | **stays** |
| The start: the wreck's shore, the first flax, the first sails, the whirlpools' distance from the dock | `Castaway.cs`, `CastawayPlaces.cs`, `Flax.cs`, `Strewn.cs`, `Whirlpools.cs` | **stays**: over by then |
| The islands fixed from home, the cities' grants, the seed's islands | `IslandPlan` (valley, near isle, forest), `FjordIsland`, `WorldSites`, `CityIslands` | **stays**, always: they lay the world out |
| The next storm said at home, and its arrival | `WeatherAhead`, `StormArrival.cs` | **moves** |
| The runs and measurers | `Measure/`, `Net/Runs/` | **stays** |

One way to do it: keep `World.HomeCentre` as the world's zero, and give the game a second place, "where the village is",
that only the rows marked **moves** read. It is the home dock until the first fire is lit on the new island.
