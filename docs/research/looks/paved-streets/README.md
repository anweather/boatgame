# The chalk city's streets, laid in flat flags of its chalk (#1769, brief 488)

Drawn without Unity by the test bench. **Not seen in Unity, and no time on a graphics card was measured.** Off until a build has been seen: `-paved-streets`.

**Start it (brief 495's join; the houses are off of themselves too):** `-city -city-at chalk:6 -paved-streets -chalk-houses` for the chalk city; `-city -city-at caps:4 -city-houses-whole` for the town in the caps, `-city -city-at bone:13` for the bone city. The walls and cuts have no switch.

- [streets.jpg](streets.jpg): the market, a side street, a back lane, before beside now.
- [meeting-roof-corner.jpg](meeting-roof-corner.jpg): a lane meeting a street, the market from a roof, a forsaken corner, before beside now.
- [road-far-off.jpg](road-far-off.jpg): one road of 80 m in all three layings, standing and from 4 m up, before beside now.
- [weeds.jpg](weeds.jpg): a forsaken road with every weed drawn, beside only the near ones.
- Larger, now only: [market](market.jpg), [side](side.jpg), [lane](lane.jpg), [meet](meet.jpg), [roof](roof.jpg), [forsaken](forsaken.jpg).

The city is Tonos (world seed 6), a great city laid from its plan, on its own island. **I took "the chalk city" to be this one**, because the brief names its plan and its code. The harbour quarter made by hand
(`chalk-quarter`) has its own streets and is not touched.

## What to judge

- **The streets differ by where they are.** The market, the quay and the main street are whole and worn. Side streets have a stone gone here and there. Back lanes have lost their sides to earth and grass, each lane
  to its own degree. Two corners are forsaken.
- **Where two meet,** the greater runs through and its kerb of long flags runs on across the mouth of the lesser.
- **Round a bend** the rows turn with the street.

## What was made

1. **The line far off.** Stones now fade by their own size on the screen, over a longer way, into a colour and light that match. Across a joint the blur follows the way one looks, so the mean no longer drifts:
   cobbles had grown up to 15% too light before they went. From 4 m up their pattern goes out between 9 and 19 m, where it was 10 to 15. The match holds within about 6% at every age; brand new stones are the
   ones furthest off it.
2. **Weeds near by only.** Each has its own distance where it ends, never past 38 m or under nine dots tall, and shrinks before it goes. Where they crowd they thin sooner.
3. **The streets** (`PavedStreets`, `StreetUpkeep`, `StreetWeeds`, plain C#): every street, square, quay's way and door's path is one piece, all their stones in one map, so the whole city is one material.
   All of it comes from the plan, so friends have the same.
4. **Walls, steps and doors.** No flag's middle lies nearer a building's foot than about 20 cm; a strip of earth is left there. A raised street's wall follows its rounded edge. Wells, stalls and posts stand on the flags.
   The plan has no drains, so none are drawn.

## What it costs

Instructions gone through a dot, lighting and all:

| | before | now |
|---|---|---|
| rounded cobbles, looking down | 2740 | 2866 |
| sunk stones, looking down | 2779 | 2836 |
| flat flags, looking down | 1979 | 2009 |
| the dearest dots of any | 3749 | 3765 |
| the market, a side street, a back lane (flags) | not counted | 1731, 1835, 1639 |

**The streets of today are not counted.** Their shader is the houses'; I tried to count it on the bench and it drew nothing, so that comparison is for the PC.

| Triangles | before | now |
|---|---|---|
| all the city's streets | 87,246 | 224,623 |
| weeds round the eye at the forsaken corner | none | 9,097 |
| weeds round the eye in a back lane | none | 5,816 |
| a forsaken road of flags, 80 m | 34,213 with every weed whole | 12,748 |
| a forsaken road of cobbles, 80 m | 187,140 with every weed whole | 49,253 |

- The brief's 83,000 was counted in the picture with the plants' usual far shapes; mine are all round the eye. A long road of forsaken cobbles is still dear, and no city has one.
- The streets are cut into tiles of 64 m, so only those in view are drawn. Their map is 464 by 1795 stones, 3.3 MB.
- Laying them takes about 4 s more on the worker here, so the city stands that much later. No frame waits for it.

## What the PC has to do

1. Build this branch. No scene has to be built again: the material is in `Resources` (`Paving cut`), so a build has its form.
2. Start with `-city -city-at chalk:6 -paved-streets`, then the same without the last word.
3. Look for: the stones drawn at all; the weeds drawn, and none left standing in the air; the earth by the flags against the ground's own; the line far off, while walking.
4. Walk the market, a side street and a back lane. The feet still stand on the ground, some 5 cm under the flags (8 on a square), as they did.
5. Time the market and the main street with the switch on and off, and read `paved streets` in the log's `CITY sums` line.

## What is not right yet

- The rough ground, the slanting lanes and the folded kerb are mended: "The squares lie level" and "Squares dug in and built out", below.
- **Weeds a few metres off** show square leaves: the plants' own middle shapes.
- **The guide** calls the main street flint set in chalk, the side streets packed chalk and the lanes a chalk track. The brief asks for flags everywhere, so the plan page says so now.
- The bench draws houses in plain colours, without the game's paintings.

## Checked

All of `Tests.Materials` (74), `Tests.Kit` (195), `Tests.World` (412), `Tests.Citykind` (54), `Tests.Measure` (108), and 60 of the island maker's, the new `PavedStreetsTests` (10) among them. The rest of the island
maker's tests and the other projects were not run. All 68 assemblies compile, and the paving's shader in every form for Windows and Mac. The lint ends "no errors".

Draw it again: `node tools/ashore-bench/bench.mjs draw 6 536543248 <folder> --city paved --plants --eyes market1,side2,lane16,meet9,roof,forsaken1` (`--city today` for before).

# The squares lie level (brief 489)

**Brief 491, further down, changed what stands round the squares since.** All pictures are the test bench's, before beside now. **Not seen in Unity.** This is in the plan's ground, so it is on for every great city, with `-paved-streets` or without it.

- [level/market.jpg](level/market.jpg): the chalk city's market from a roof, at eye height and along its rim. The mound is gone.
- [level/squares.jpg](level/squares.jpg): three squares the hill ran through. Flags climbed a 10 m bank; now they lie flat with the bank behind them.
- [level/meetings.jpg](level/meetings.jpg): a lane over a street, the forsaken corner, a side street.
- [level/other-kinds.jpg](level/other-kinds.jpg): the bone city and the city in the caps, in plain colours; and the bone city's market on the game's own seed.

## What to judge

- **Every market, square, well and yard has one height,** in all kinds of city but the hulks', which float. The hill meets it with a bank, a rock face where it is high, or stairs.
- **At the quay** a harbour square's ground slopes to the beach over the last 12 m, so a boat can still land; its flags stay flat over it.
- **The streets come to it.** They run level to 6 m past a square's edge, then climb or fall back. Where two streets meet, the lesser comes to the greater.
- **The price is on the hill.** Terraces are 10 m apart and some squares lie across one, so a street that ended at the top of a drop now ramps down to the square, some of them steep, with a bare wall at its side. If you find
  these too steep, the squares should move or shrink; that is the plan's.

## Measured, before and now

"Off" is the share of the squares' drawn ground more than 15 cm off level. "Steps" are streets that end more than 15 cm over or under the street they run into, with no stair.

| City | Squares | Off, before | Off, now | Steps, before | Steps, now |
|---|---|---|---|---|---|
| Tonos (chalk, seed 6) | 18 | 50% | 4% | 43 of 333 | 4 of 335 |
| Ran (chalk, seed 4) | 14 | 54% | 4% | 34 of 353 | 5 of 352 |
| Lor (chalk, seed 24) | 30 | 62% | 4% | 109 of 474 | 12 of 543 |
| Mawas (bone, seed 13) | 4 | 44% | 1% | 10 of 401 | 1 of 401 |
| Rik (bone, seed 1) | 5 | 42% | 3% | 87 of 485 | 5 of 485 |
| Perinen (bone, seed 3) | 3 | 74% | 2% | 122 of 816 | 2 of 816 |
| Woval (bone, seed 9) | 2 | 63% | 7% | 30 of 317 | 0 of 317 |
| Nineduk (grid, seed 9) | 4 | 26% | 3% | 3 of 375 | 0 of 375 |
| Kes (stilt, seed 5) | 4 | 72% | 3% | 0 of 24 | 0 of 24 |
| Vidukin (caps, seed 4) | 7 | 85% | 4% | 18 of 229 | 1 of 229 |
| Niras (cone, seed 1) | 5 | 12% | 1% | 2 of 198 | 0 of 198 |
| Fan (cliff, seed 1) | 2 | 21% | 0% | left out | left out |
| Per (giant, seed 1) | 3 | 40% | 1% | 0 of 326 | 1 of 326 |

- **The steepest square** falls 1.3% on its drawn ground (23% before). In the plan's own numbers they are dead level: I gave them no fall for the rain.
- **The steps left** are mostly lanes of a few metres between two heights, too short to climb. The worst is 15.6 m, in Lor, which stands on a cliff; the chalk city's own is 5.2 m. The cliff city's galleries lie over one another by design and are left out.
- **What is still off** lies at a square's rim beside a lower street: the ground's grid is 4 m, so the ground dips there while the flags stay flat, and feet sink in by the edge.
- **Flags by walls:** none of the 315,000 flags has its middle under a building. No bench, post or stall stands in the air; 8 of 92 pieces stand 20 cm or more too deep (16 before), the worst a washing line by 1.8 m.
- The green slivers along the market's earth are gone.

## Found on the way

- **Streets stood over their ground.** On steep streets the feet walked under the flags: 44% of the chalk city's street points hung over 30 cm above the drawn ground. It is 35% now (bone 30% to 18%). It is an old fault, not wholly mended.
- **A road could be laid through a wall's tower.** The roads to the farms now keep off the towers.

## In worlds already begun

- The great cities' ground, streets' heights and some houses move, so a boat, a thing or a person left in one may stand a few metres off, over or under the ground. Every other island is untouched. The islands kept on disk are made again by themselves.
- Two friends must have the same version, as for any change to the plan.
- The user's word of 5 December, "levelled whole only where every such street has its stair, otherwise it stays stepped", gives way to this brief: a square with a street that takes no stair is level too, and that street is ramped.

## Checked

- **One test failed (mended by brief 491, below):** `CrowdTests`, the chalk city at nine in the evening: two people stand in one place, 400 m from the market. Homes moved a little and the crowd's rule for where one stops does not see the clash. I did not find
  the cause in the time.
- **All 60 of `RaisedTheSameTests` failed on this branch before I began,** and still do: the numbers it keeps are old. I set the two runs beside each other: every home island and near isle comes out the same to the last bit, and only the 20 great cities
  moved, as meant. I did not retake the numbers.
- The other tests of the cities, their streets, walls, people and roads (about 430) pass, with all of `Tests.Citykind` and `Tests.Measure`; 2 are left out as before. The rest of the core's tests were not run.
- **Tests restated:** those that held the stepped squares; lists of known small faults (two bone streets now have ground up to 24 cm over them at a crossing, the shore's one is smaller); a stair under a metre high may miss its foot by a whole riser;
  how many sit in the bone city's inn and great building of an evening; the bone plan's exported heights, made again; the walk between two doors, which takes 3,000 pairs in place of 600, as with 600 it moved by chance (with 6,000 it is 1.41 before and now).
- New: `CitySquaresLevelTests`, thirteen cities of eight kinds. All 68 assemblies compile; no shader was touched. The lint ends "no errors".

Draw it again: as above, with `--eyes roof,market4,rim2,meet3,forsaken,over1`; another kind with `--city today` (`draw 13 539164736`, `draw 4 535232368`).

# Squares dug in and built out (brief 491)

Every square of every great city now stands on level ground wider than itself, held up by a stone wall below and cut into the hill's rock above. All pictures are the test bench's. **Not seen in Unity, not walked, and no time on a
graphics card was measured.** It is in the plan's ground and has no switch.

- [squares/chalk-squares.jpg](squares/chalk-squares.jpg): the chalk city's square by the shore, from above and from inside, and the two squares up the hill.
- [squares/chalk-market.jpg](squares/chalk-market.jpg): its market. It lay on flat ground already, so little changes.
- [squares/wall-and-cut.jpg](squares/wall-and-cut.jpg): a wall and a cut at eye height from 5 m.
- [squares/other-cities.jpg](squares/other-cities.jpg): a square in the bone city and one in the city of caps.

"Before 489" is this branch before the squares were levelled, not develop itself: develop's bench cannot draw a city.

## What to judge

- **Do the squares look dug and built?** The bare grey sides and torn cliffs round them are gone. There is more stone in the city than there was: about 1.3 km of wall and 0.8 km of cut round Tonos's squares, and 4.4 km along its streets.
  If that is too much, the streets' sides are the part to thin.
- **Two things asked for are not met:** some streets are still too steep, and the walls are dear to draw. Both are below.

## What was made

1. **The shelf.** The level ground runs 4.5 to 11 m past the square's edge, long along the hill and narrow up and down it. Its height is the one where digging and filling come out about even. On a steep hill it shrinks.
2. **Built out.** The city's own stone, leaning in, with a coping and a parapet; a high one steps down in terraces. Chalk's is chalk block with bands of flint.
3. **Dug in.** The hill's rock with its beds, tool marks, broken stone at the foot and a lip of turf; a high one steps back in benches. How clean, green or slipped it is follows the paving's two dials, age and keeping.
4. **Streets.** Each is eased as far as it may be cut or filled. Where one still climbs more than 1 in 4 it has steps. No street side is left bare grey. Houses round a square stand at its height, and the harbour squares still slope to the beach.
5. **The two people in one place** (489's failing test). Someone whose walk ended where it began stayed on their seat, but the seat was given up as if they had left, so another sat down on it. They keep it now, and a test holds it.

## Measured

Main and side streets steeper than 1 in 7, in metres, on the plan's lines:

| City | All of them | 489 | Now | Steeper than 1 in 1: 489, now | Walls and cuts round squares |
|---|---|---|---|---|---|
| Tonos (chalk, seed 6) | 4,450 | 874 | 619 | 12, 38 | 2,132 m |
| Ran (chalk, seed 4) | 2,111 | 360 | 217 | 3, 17 | 1,018 m |
| Lor (chalk, seed 24) | 4,369 | 1,390 | 1,326 | 91, 266 | 4,808 m |
| Mawas (bone, seed 13) | 7,853 | 400 | 224 | 0, 0 | 169 m |
| Rik (bone, seed 1) | 9,451 | 2,737 | 2,020 | 89, 111 | 547 m |
| Vidukin (caps, seed 4) | 3,922 | 934 | 512 | 8, 5 | 835 m |
| Niras (cone, seed 1) | 4,502 | 261 | 187 | 7, 5 | 306 m |

- **Shelves:** in Tonos 99.9% of their ground is level, and the worst house corner is 18 cm off. In all thirteen cities tested no house round a square has a corner more than 30 cm off.
- **The highest wall** is 5.2 m and the highest cut 5.0 m. That wall is a limit I set, not the drop: over a cliff the bare rock goes on under it.

## What it costs to draw

Triangles standing at two spots in Tonos, all round the eye, with the game's own distances. The game draws only what is in view.

| | 489 | Now |
|---|---|---|
| buildings, walls and cuts, by the shore square | 52,000 | 540,000 |
| the same, from the market | 62,000 | 762,000 |
| the finer ground the walls stand on, whole city | none | 887,000 |

**This is the thing to time on the PC first.** The cheapest saving is to draw the walls plain nearer than 150 m, or to leave the low ones along lanes out.

## What is not right yet

- **Steep streets.** The brief's 1 in 7 is not met. Less of the streets is over it than in 489, but in Tonos, Ran, Lor and Rik the short bits steeper than 1 in 1 grew. The rest lie where the hill would need a deeper cut than I allowed, or where two
  streets close together lie at different heights. They have steps, which are only drawn: the feet walk the slope under them.
- **Lor stands on a cliff.** About 1.1 km of its walls end over bare rock. It wants its squares moved, which is the plan's.
- **Spikes of bare rock** stand beside some cuts, most where a street comes through: the old 4 m ground meeting the new half-metre ground. The bone city's cuts look jumbled.
- **Few houses stand round some squares.** There is room for them now; the plan has not put more there.
- 489's stairs from a square to another terrace are no longer laid; street steps took their place.

## In worlds already begun

As in 489: the great cities' ground, streets and some houses move again. Friends need the same version.

## Checked

- `SquareShelfTests` (4) and `SquareShelfCityTests` (26, two for each of thirteen cities of eight kinds) are new, and pass.
- The island maker's quick tests: 2,118 pass, 3 fail. The three (`ALooksColourIsItsPaintingsMean`, `NoMakerOfAVillageOrAQuarterNamesAGroundsType`, `APlaceIsOneLineInOneFile`) fail on 489 as well.
- Its long tests of cities pass, those I ran: about 20 classes, not every one. `Tests.Landplan`: 577 of 579; the two that fail do so on 489 too. All of `Tests.Materials`, `Kit`, `World`, `Citykind`, `People`, `Land` and `Measure` passed, before the last small changes.
- **Not run:** `Tests.Integration.Islands` (its `RaisedTheSameTests` failed before 489), and the rest of the core.
- **Tests restated:** the levels test leaves out ground past a shelf and allows 3.5 cm; the shore test lets a wet stretch of up to 3 m be (Mawas has one of 2 m, 5 cm under at its corner); a house may stand where the ground counts as cliff if the ground under it is level within 30 cm, as beside a cut; how many sit in the bone city's inn of an evening; the known small slivers at street meetings; the bone plan's exported heights, made again.
- All 68 assemblies compile; no shader was touched. The lint ends "no errors".

Draw it again: as above, with `--eyes wall,cut,roof,market4` or a place, `"495:-315:22>455:-275:0"`; `-city -city-at chalk:6` in a build.
