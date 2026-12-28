# The mushroom city, land first (#1794, brief 513)

**[Its sheet](caps-sheet.jpg)** by day and at dusk, **[beside today's](caps-pairs.jpg)**, **[beside the town made by hand](beside-the-town.jpg)**, [its grey plan](plan-grey.jpg), both levels from above, [in world 12](in-the-world.jpg).

All pictures are the bench's. Nobody has seen any of this in Unity, and nobody has walked it but a program.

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

- **The stems first.** A mushroom comes up where it is wet, sheltered and undisturbed, so the island grows its caps before anybody comes: some hundred on the city's island. The ground is not cut anywhere. Each settled stem has a ring lane, the houses face in across it, and lanes join ring to ring. The oldest cap in reach of the market is the queen.
- **Two heights at one place.** Decks round the stems, bridges between them, stairs round the stems, and 48 homes hung under the caps, all over the lanes of the ground.
- **A program walks it with a player's own body** (0.18 m round, 1.68 m tall, steps of 0.36 m): from the landing to every deck, every hung room, the queen's hall and her gallery, over the very boxes the game will use as colliders. It also looks for any place where one could walk off and fall more than 2 m.
- **The market stands under a cap of its own,** eight metres up and seventeen across, stalls in rounds about its stem and young caps between them, lanterns hung under all of it. It was a bare round first; a test that no two cities may have the same market asked for better.
- **People on both levels:** two cross every bridge from door to door and back, others stand by their doors, most at dusk, some with a lamp. In the game they are drawn with the crowd below.
- **New shapes, in the style of the hand-made ones:** houses, huts, seven shops and workshops one walks into, hung rooms, bridges, the queen, stalls, young caps for the market's shade.

## Measured

| | today's | now |
|---|---|---|
| homes | not counted | 151 of 198, of them 48 under the caps |
| decks, bridges, stairs | none | 29, 29, 12 |
| walked above the ground | nothing | 2,800 m² |
| places above where one walks off into the air | no such places | none |
| worst view of 352 street places | not counted | 888 thousand triangles of 900 allowed |
| islands of 40 the game can use | not counted | 20, under its own wind |

**What stops the other 20 islands:** on 15 too few homes find ground; on 2 one door on a steep bank cannot be reached; on 2 no ship's slip fits or the pier would stand on a beach; on 1 the queen's hall cannot be reached. Two of the 15 are a single home short. The first count was 8 of 40: the queen was chosen for her size alone and often stood on a slope nobody could climb to her door from.

## In the game's world

Behind `-land-first` (off). **World 12 has it as the city nearest home, 19 km out:** Sukil, 102 homes and the rooms under the caps, 189 people, 61 signs, a slip the ship gets out of 94 m from the landing, its lights at night. What to look at on the PC: rows `I` and `I2` of `docs/work/land-first-in-the-world.md`; a test holds every distance there. World 1 has no city of caps.

- Its island is handed out with the game, so world 12 is laid in 2 s here; without that the first start took 29 s, for the caps are the dearest city to prove. Another world with a city of caps still looks for its island once, some 10 s.
- The island is kept in 4.1 MB, written and read back to the bit, the second level with it.
- With the switch off nothing of this is read, drawn or laid.

## Not right yet

- **888 of 900 thousand triangles is close to the limit.** A richer island would go over it. The stalls and young caps are the newest weight.
- **At dusk the city is darker than the town.** The lantern caps burn amber, but the light that falls on people and ground is the lamp posts' moss green, as the guide has it. In the hand-made market amber leads. See the questions.
- **The shade under a cap** is the sun's shadow only; the hand-made town's pictures also dim the sky's light there.
- **Along the core's streets houses stand on both sides for only 5 in 100.** They stand round stems instead. That is the plan's nature, but Stem Street has long bare stretches.
- **The queen's gallery has one way up,** her own stair. The reason to go is the view.
- **A room under a cap is seen from its door only:** a bench and a lamp, not furnished by who lives there.

## For the user to decide

1. Should the market's lamps be amber, as in the town made by hand, or stay moss green, as the guide says?
2. Is 48 homes overhead enough, or should more people live up there?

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
