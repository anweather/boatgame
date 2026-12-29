# The mushroom city, land first (#1794, brief 513)

**Beside the town made by hand: [by day](beside-by-day.jpg), [in the evening](beside-by-evening.jpg), [at dusk](beside-by-dusk.jpg).** [Its sheet](caps-sheet.jpg), [beside today's city](caps-pairs.jpg), [its grey plan](plan-grey.jpg), both levels from above, [in world 12](in-the-world.jpg).

All pictures are the bench's. Nobody has seen this city in Unity, and nobody has walked it but a program.

## What the town made by hand is

Written before anything was made, and held beside every sheet since.

1. **The caps are the sky.** One looks up into gills; the houses are small under them.
2. A great cap stands alone, its stem as thick as a house, and people keep a yard round it.
3. The houses are soft: round, a cap for a roof, one round window like an eye, a real door.
4. It is dim under the caps and bright between them, and one walks from one into the other.
5. The way goes between stems, never straight for long; something is always half hidden behind the next one.
6. There is a second town overhead: decks, rope bridges, rooms hung under the caps, somebody crossing.
7. At night it is lit by what grows there: amber lantern caps, green moss, no flame.
8. The market is the thickest place: stalls under young caps, goods in heaps, cloth in two colours only.
9. Red-brown above, pale flesh below, lilac sand, and one purple: few colours, always the same.
10. The queen is seen from everywhere, and nothing stands beside her.

## What was made

- **The stems first.** A mushroom comes up where it is wet, sheltered and undisturbed, so the island grows its caps before anybody comes: some hundreds on the city's island. The ground is not cut anywhere. Each settled stem has a ring lane, the houses face in across it, and lanes join ring to ring. The oldest cap in reach of the market is the queen.
- **Two heights at one place.** Decks round the stems, bridges between them, stairs round the stems, and 48 homes hung under the caps, all over the lanes of the ground.
- **A program walks it with a player's own body** (0.18 m round, 1.68 m tall, steps of 0.36 m): from the landing to every deck, every hung room, the queen's hall and her gallery, over the very boxes the game will use as colliders. It also looks for any place where one could walk off and fall more than 2 m.
- **The market stands under a cap of its own,** eight metres up and seventeen across: stalls in rounds about its stem, near enough to touch, goods in heaps between them, young caps over the outer ones, lanterns on lines overhead.
- **People on both levels:** two cross every bridge from door to door and back, others stand by their doors, most at dusk, some with a lamp. In the game they are drawn with the crowd below.
- **New shapes, in the style of the hand-made ones:** houses, huts, seven shops and workshops one walks into, hung rooms, bridges, the queen, stalls, young caps for the market's shade.

## Measured

| | today's | now |
|---|---|---|
| homes | not counted | 147 of 188, of them 48 under the caps |
| decks, bridges, stairs | none | 29, 29, 12 |
| walked above the ground | nothing | 2,800 m² |
| places above where one walks off into the air | no such places | none |
| worst view of 343 street places | not counted | 853 thousand triangles of 900 allowed |
| islands of 40 the game can use | not counted | 18, under its own wind |

**What stops the other 22 islands:** on 14 too few homes find ground; on 3 one door on a steep bank cannot be reached; on 3 some deck or the queen's hall cannot; on 2 no ship's slip fits or the pier would stand on a beach. The first count was 8 of 40: the queen was chosen for her size alone and often stood on a slope nobody could climb to her door from.

## One round of looks, after the first judging

| Asked | Done |
|---|---|
| amber leads at night | every street lamp is a lantern cap on a bent stalk now, and the night's own light is amber on people, ground and gills; moss is a few green spots low on the stems. The guide's lines are changed |
| the market, thickest in the middle | twenty-six stalls asked for instead of twenty, the first round 4 m from the middle, heaps, lamps on lines; the four stone counters were seats every square of the game gets, and this market gets none |
| round houses everywhere | a small round house takes the hut's place wherever people are not poor; the hut has a cap for a roof and stands in the poor rows alone; store, mill, dye house and workshops are round on a stone foot |
| black slits at the rims | each gill's last face ended in a point, and a point has no direction to be lit from. Mended in the shapes' own code, which the town made by hand uses too (its pictures were not taken again) |
| moss | spots of two hands at the most, broken at the edge, lying on the bark |
| the queen | she alone is pale, with red spots; the wood leaves an open ride from the landing to her, and more room. It cost some homes, so the city asks for ten fewer |
| the stem's foot | knee high, its edge soft, thinning out in a few small spots (the first try was torn triangles from an arm's length) |
| the sacks | hip high ones are gone: baskets heaped with small caps, and at most one small sack to a stall |
| the people | none in a block on the pier; keepers and buyers at the stalls |

**What pays for it:** the round first took the worst place from 888 to 1,022 thousand triangles. Lanterns, sacks, stalls and puffballs of fewer faces, in the same shapes, brought it to 807; with what the joined branch brought since, and the second round's baskets, it is 853. Nothing near was thinned out.

## In the game's world

Behind `-land-first` (off). **World 12 has it as the city nearest home, 19 km out:** Sukil, 105 homes and the rooms under the caps, 189 people, a slip the ship gets out of 109 m from the landing, its lights at night. What to look at on the PC: rows `I` and `I2` of `docs/work/land-first-in-the-world.md`; a test holds every distance there. World 1 has no city of caps.

- Its island is handed out with the game, so world 12 is laid in 2 s here; without that the first start took 29 s, for the caps are the dearest city to prove. Another world with a city of caps still looks for its island once, some 10 s.
- The island is kept in 4.1 MB, written and read back to the bit, the second level with it.
- With the switch off nothing of this is read, drawn or laid, but for the mended gills.

## Not right yet

- **The upper town has no green for its children:** the one line of the bench's table that is not ok.
- **The shade under a cap** is the sun's shadow only; the hand-made town's pictures also dim the sky's light there.
- **Along the core's streets houses stand on both sides for only 5 in 100.** They stand round stems instead. That is the plan's nature, but Stem Street has long bare stretches.
- **The queen's gallery has one way up,** her own stair. The reason to go is the view.
- **A room under a cap is seen from its door only:** a bench and a lamp, not furnished by who lives there.

## The old planner, now that every kind has moved

`CityLayouts.Lay` is called at one place in the game, `IslandMaker/IslandMaker.cs`, for a city no recipe takes. Nine kinds have a recipe now, so with `-land-first` on for everybody it is only the fallback: a world where none of a kind's first 12 islands takes its city. **Nothing was removed.** Counted by which type names which, comments left out: `CityLayouts`, `TownPlans` and what only they reach.

**Falls at once, 22 files, about 4,000 lines:** `CityFurnishing`, `CityGreatGround`, `CityHousing`, `CityLandings`, `CityLandmarks`, `CityMainStreet`, `CityOnTheBeds`, `CityPatterns`, `CityPlaceThings`, `CityQuarterLooks`, `CityRehoused`, `CityRowFill`, `CitySights`, `CitySpots`, `CitySquareFronts`, `CitySquareStreets`, `CityStreetLevel`, `CityTrades`, `CityWalks`, `CityWorkshops`, `CityYardHomes`, `TownPlans`.

**Held up by one call each, and could fall after it is parted:**

| Who still reads it | What it holds up |
|---|---|
| `FreshLife` asks `CityWalls.Lay` for the chalk city's bank and ditch and the bone city's wall | some 20 files of walls: `CityWallGrid`, `CityWallLoops`, `CityWallWayRound`, `CityWatchtowers`, `CityLandGate` and the rest |
| `FittedOut` uses `CityWork` for the slip, the yards and the signs, and `CityWork` calls back into the old planner | `CityRoads`, `CityFronting`, `CityMajors`, `CityGreens`, `CityHooks`, `CityKnits`, `CityMending`, `CityMeetings`, `CityForks`, `CityCells` |
| `CityLayouts.cs` itself also declares `CityOrder` and `RoadRank`, which 29 files of the game use | the file: move the two out first |

**Stays whatever is done,** because the new planner and the game read it: `CityPlan`, `CityPlot`, `CityStreet`, `CityThemes`, `CityPlans`, `CityClear`, `CityOpen`, `CityPlaces`, `CityYard`, `CityShore`, `CityFloors`, `CityWords`, `CityEdge`, `CityLines`, `CityJoins`, `CityIslands`, and the squares.

**What else falls with the 22:** ten test files and eight text tools that ask the old planner by name (`core/Islands`: `CityTool`, `LevelTool`, `MainStreetTool`, `OpenSpaceTool`, `QuartersTool`, `ShoreTool`, `SightsTool`, `WorkTool`), and the "today" half of every pair of pictures.

**Before it goes, three things must be true:** `-land-first` is on for everybody; a kind whose islands are all refused has another answer than the old city; and old saves in a city laid the old way are either moved or let go, for the streets will not be where they were.

## Checked

- **With the switch off nothing moves:** the home island, the isle near it and a great city of seeds 1 to 20 have the prints they had, all sixty, and the chalk city is the same to the bit.
- **The city's own tests** (`core/Tests.Freshcity/CapsAboveTests.cs`): the stems are older than the streets, the ground is not cut, every deck and room is walked to, nobody falls, those above keep to the boards, the same city comes twice. Two faults are planted, a rail taken off a bridge and the steps of the queen's stair, and both are found.
- **The market has its people:** 4 stood there at noon of world 12's third day, for the crowd knew the stalls of the great ship and of the squares but not these; now a keeper and buyers are called to each stall, and 30 do (`FolkStandWellTests`). Nobody stands in the water or in a crowd.
- **Red before this work too:** the stilt city's people in `FolkStandWellTests`, 59 shoulder to shoulder where 47 are allowed, the same number on `batch/land-first` at dc1e0e6f6.
- **Two tests of `Tests.Islandmaker` are red, and are red on `batch/land-first` without this work:** the bone city's shore (`NoGroundDrawnOverTheSea...`) and the ground round the eye on one chalk island (`WhatStandsRoundTheEye...((24, chalk))`, 230 thousand triangles where 150 are allowed).
- **Not run to its end:** the whole of `Tests.Islandmaker`. It ran out of this machine's memory after 2,032 tests that passed.
- Every assembly compiles for Unity. No shader was touched.
