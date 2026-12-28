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

# The squares of the city's own stuff (brief 504)

All pictures are the **test bench's**. **No build was seen, walked or timed.** [Tonos, before beside now](of-the-city-tonos.jpg), [the other seven](of-the-city-others.jpg), [round 1](round-1-of-the-city.jpg).
**Start it:** as above; the other cities `-city -city-at <kind>:<seed> -squares-lived-in -city-houses-whole`.

| Asked | Now |
|---|---|
| 1. Flat colours | Every square's things and houses wear the pictures the city's own houses do: knapped flint and chalk in courses, straw, oak, lime wash, dyed cloth. Some houses are lime washed white, a few rose, yellow or blue. Each other city by its own kit |
| 2. White lamps | Orange firelight, home's lamp colour. Every other house's shop is lit, and an upstairs window in the houses between, each its own strength, some shuttered. A lantern hangs over the basin, a second lamp stands by it |
| 3. Nobody at seven | Two or three at lit tables or on seats, pairs talking under the walk, some walking home with a lamp. The same people as before; one may be asked at noon and again in the evening |
| 4. Goods in the air | Stilt city 47 cm, salt city 43 cm, small gaps in three others. All within 1 cm in the eight cities, held by a test. The stilt city has two low tables a stall |
| 5. The basin | Clear water over its floor, the sky in it at a glance, light playing on it, rings where it falls |
| 6. The Haho Stone | Two seats 2 m from the stone, a handcart and a stall 3 m from it, the kiosk 4 m, a table 7 m. Before, the square had seats and kiosks only, from 2.4 m. 145 ways people walk across Tonos's squares were tried, none is blocked. The other squares follow the same rule |
| 7. One grey | Chalk was done by brief 502. The other cities: undyed wool, about a third in a muted dye of the place. **Not by trade:** a dye goes by the person |

**Why the bench was warm and the game white.** A player's build gives each city its own night; the chalk city's was tallow, almost white, at 2.4 times the screen's brightest. The bench never turned that on, and drew an orange nobody saw. Now both read one set of numbers, and the bench has the city's own night.

**What Tonos's market costs** (counted, not timed)

| | before | now, whole | now, past 65 m |
|---|---|---|---|
| things | 69,072 triangles, 3 draws | 70,550, 22 draws | 17,228, 1 draw |
| houses round it | 50,240, 1 draw | 50,096, 19 draws | 16,546, 1 draw |

The new draws are all the material library's, one a stuff, only for a square within 65 m. Laying Tonos: 2.3 s off the main thread, was 1.9 s.

**Not right, or not known**
- **The 120 frames a second are not proved.** If the 41 draws are too many, `SquaresLaid.PaintedMost` (20) is the one number to lower.
- The other cities' own lamp colours were made to be seen from the sea; close by, the cone's was darkroom red and the cliffs' acid yellow. Close by they are now home's colour with a third of their own. The mushroom town stays green (glow moss) and the giant's blue (pearl). Lit windows keep each city's own colour.
- The bench's lamps shine through walls and people. In the game only the four lamps nearest the eye, and one carried lamp, throw light.
- The bone city's houses are older than the painted stuffs and still plain, so its squares now have more grain than they do.
- A talker sometimes stands alone, when nobody free lives near enough for the other.
- The city of lashed hulks still has no squares (brief 503 makes its floor). Floors outside the chalk city are the bench's flat colours, brief 503's too.

**The PC must look at:** Tonos's market at noon and at 19:00 from the fountain; the first time the stuffs show (do they come without a standstill?); a carried lamp in a hand; frames in the market with and without `-squares-lived-in`. In play together every player needs this version: people and things have moved.
