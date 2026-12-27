# Squares lived in (#1790)

The great cities' squares, laid by what each is used for. Off unless asked for: **`-squares-lived-in`**. Drawn only on the test bench so far; nobody has seen or timed it in Unity.

**Start it:** `-city -city-at chalk:6 -paved-streets -chalk-houses -squares-lived-in` (Tonos). Lor is `chalk:24`. In play together, every player needs the switch.

**Look first**
1. Tonos's market at noon, from the fountain, then the walk under the houses. Then after half past six in the evening.
2. The small square with the Haho Stone, up by the wool hall: is it a place now?
3. One other city's market: the bone city (`bone:13`) or the stilt city (`stilt:5`).

Pictures: [sheet 1, Tonos and Lor](sheet-1-tonos-and-lor.jpg), [sheet 2, the other seven](sheet-2-the-other-great-cities.jpg), [round 1](round-1.jpg).

**Round 1's six points**
- Dusk: some windows lit, lamps on the walk and by the water, one kiosk a square open until half past nine with its keeper. The new houses' windows would have been dark in play too, not only on the bench.
- Bare ground: taken up behind the houses, so the turf shows; a back yard (beds, wood, washing, a shed) where the ground is level.
- Benches: 104 in Tonos, some facing the water, some under the shop windows, some by walls.
- The small square: fountain, two kiosks, a stall, a cart, benches; a garden wall closes the side by the big plain house.
- A kiosk's back has a board of hung goods, a barrel and a crate; its sides have shutters.
- Buyers stand nearer and farther, turned a little; they still thicken into a line where two rows of stalls share a lane.

**What it took from old Madrid** (web pages, no survey; the plans in round 1 are my own drawings): Plaza Mayor's closed walls of houses, the walk behind posts, ways in at the corners, the free middle; Plaza de la Villa's smallness, unlike sides and arch over a lane. Not checked: Puerta del Sol, Plaza de la Paja, Puerta Cerrada. Sources: Wikipedia on both squares, esmadrid.com, aviewoncities.com.

**What Tonos's market costs** (counted, not timed)

| | before | now, whole | now, past 65 m |
|---|---|---|---|
| things | 17 things, 3,618 triangles, in the city's 6 shared tiles of furniture (6 draws) | 69,072 triangles, 3 draws | 16,910, 1 draw |
| houses round it | none | 50,240, 1 draw | 16,546, 1 draw |
| water | none | 480, 2 draws | the same |

Things and water go at 240 m; the houses become blocks. No people were added: 313 of Tonos's 370 are asked to the squares at some hour.

**Checked:** feet get from every way in to every other and to every counter in nine cities (one door in Tonos was shut before this, by a building of the plan). Unity's code compiles. Lint has no errors. Tests of what was touched pass, but for one that failed before this work too: `NoCityOnAnyGroundItCanBeLaidOnFallsToTheStandIn` (twelve plants with no colour). Not run: the whole island-maker suite and the long tests.

**Not right yet**
- The city of lashed hulks gets nothing: it has no firm ground.
- Only the chalk city has row houses, yards, walls and carts; the other seven squares are open at the edges.
- The largest crossings (24 m round) still have much bare paving in the middle.
- Tonos's market is open to the west, where the plan's own houses stand back from it.
- The row houses have no rooms, and nobody lives in them.
- The white grid rests at noon, so its market is empty then; it is full in the morning.
- Only the four lamps nearest the eye throw light, as with every city lamp; the rest are flames.
- In the first picture after dark the bench lights no grass; the game does.

**The PC must time:** the market with and without the switch, by day and after dark; the laying (1.5 s for Tonos here, 2 s for Lor, off the main thread); and check that a build has the fountains' water (`Resources/Square water`).
