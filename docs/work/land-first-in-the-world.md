# Every new city, for the PC to look at (#1794, D68)

Branch `batch/land-first`. All of it is behind `-land-first`, off. **No Unity was here: nothing below was built, walked or timed in the game.** Pictures from the bench are at the foot.

Everybody in one game needs the same five switches. Paste a whole line. `A` to `I` stand you on the quay of one city with nothing else in the sea, your face to the city; `A2` to `I2`, below, bring you in from the sea in the real world.

```
A  Boat.exe -city -city-at chalk:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
B  Boat.exe -city -city-at cone:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
C  Boat.exe -city -city-at cliff:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
D  Boat.exe -city -city-at giant:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
E  Boat.exe -city -city-at hulks:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
F  Boat.exe -city -city-at stilt:26 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
G  Boat.exe -city -city-at bone:26 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
H  Boat.exe -city -city-at grid:8 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
I  Boat.exe -city -city-at caps:12 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
```

How the places are told: metres straight from where you stand at the start, on a clock whose twelve is straight ahead, and how much higher it lies. The way there by the streets is longer. `PageOfStartsTests` lays every city as the game does and holds each number of this page.

## The first ten minutes: the most telling place of each

| Start | Go to | Is it this? |
|---|---|---|
| A, chalk | **market**, 101 m at 10 o'clock, 3 m up | a wedge of a square on a slope with stalls and people, white houses drawn up round it |
| B, cone | **market**, 99 m at 11 o'clock, 2 m up | the market is itself a flight of broad steps, and the stair goes on from it straight up the black mountain |
| C, cliff | **quay's end**, 12 m at 6 o'clock | turn round there: a white face of rock with rows of doors and lights one over another |
| D, the city tied down with ropes | **The Spine Walk**, 136 m at 11 o'clock, 42 m up | one walk along the top; from it streets hang down both sides between great ropes, and no ground is cut anywhere |
| E, old ships | **market**, 120 m at 12 o'clock | through the ship that is sawn open, up a gangway to the big ship's deck: the market round her mast |
| F, stilt | **market**, 152 m at 11 o'clock | boards and water under everything, no bank of earth |
| G, bone | **The Spine**, 169 m at 12 o'clock, 17 m up | the main street goes up between the ribs of a whale, houses on both sides |
| H, salt | **market**, 131 m at 12 o'clock, 1 m up | salt heaped in the middle, cloths round it; straight dikes with a pan between every four |
| I, mushrooms | **market**, 104 m at 1 o'clock, 4 m up | look up on the way: gills for a sky, rope bridges and hung rooms overhead, people crossing. Is it the town you love, grown to a city? |

`grid` is what the game calls the salt city. World 8's islands are not handed out with the game as those of worlds 1, 12 and 26 are: its first start looks for them, some 6 to 8 s longer, once.

## Everything, city by city

| Start | Stand | Look for | Time |
|---|---|---|---|
| A | on the quay, then the stone quay to both sides | can one step from pier to quay to beach? No sharp pale wedges in the ground beside the pier | the wait from the start to standing here |
| A | **market**, 101 m at 10 o'clock, 3 m up | no deep pit beside the paving where streets cross, no wedges in the paving, no orange earth on the banks | the frame, at noon and after dark |
| A | **slip**, 212 m at 8 o'clock | order the ship, watch her grow, take her out: this must work in every city but E | |
| A | **highest home**, 409 m at 10 o'clock, 24 m up | behind the last row the city's wall: a bank of turf and a ditch | |
| A | **Hazel Upper Steps's end**, 141 m at 10 o'clock, 6 m up | the worst foot of a lane: ground through the flags and a step of up to 0.9 m. Does it catch the feet? | |
| A | **Withyford**, 390 m at 11 o'clock, 20 m up | a town: its road crosses a stream at a ford, 34 or more homes | the frame |
| A | **Whitepit**, 516 m at 9 o'clock, 3 m up | a town before a white pit cut into the hill; **Face Street's end**, 586 m at 9 o'clock, 1 m up, is under the face | |
| B | **market**, 99 m at 11 o'clock, 2 m up | stalls on the steps; nobody and nothing hangs in the air | the frame, looking up |
| B | **great house**, 314 m at 12 o'clock, 76 m up | climb the whole stair: can the feet take every first step, does every stair end on something? | |
| B | **slip**, 56 m at 8 o'clock | people wait at its gate | |
| B | **Blacksand**, 615 m at 10 o'clock, 2 m up | a town on a second beach, its own boats drawn up | |
| B | **Glassface**, 382 m at 1 o'clock, 12 m up | a town under a face of black glass, its market a flight of steps | |
| C | **Kittiwake Gallery**, 138 m at 2 o'clock, 38 m up | a gallery: look over the rail. Is the rock white and bare, are the stairs from ledge to ledge easy to walk? | the frame here, and from the quay's end |
| C | **great house**, 149 m at 2 o'clock, 51 m up | the hall at the top | |
| C | **market**, 58 m at 2 o'clock, 2 m up | nobody stands inside a stall's wall | |
| C | **slip**, 115 m at 9 o'clock | in a cove with a beach | |
| D | **market**, 134 m at 12 o'clock, 25 m up | round the well | the frame |
| D | **great house**, 168 m at 9 o'clock, 44 m up | the hall at the highest end | |
| D | **Zetas Girth**, 92 m at 12 o'clock, 22 m up | a street along a great rope, houses on lashed posts, each with a pad under it. Does any hang over a hollow? One walks through the ropes: they have no solid yet | |
| E | **the finger**, where you stand | the landing: can a boat come alongside and tie up? | |
| E | **Hawser Street**, 35 m at 12 o'clock | through the open ship to the market: do the planks carry you everywhere, does nothing catch the feet? | |
| E | **market**, 120 m at 12 o'clock | buy something; then over the planks from deck to deck and down through a house | the frame, on the big ship's deck and on the finger; the longest frame while she is laid; memory |
| E | **the Captains' Row**, 132 m at 1 o'clock | the most there is to draw | the frame |
| E | **slip**, 52 m at 8 o'clock | the yard mends and breaks ships and builds none | |
| F | **market**, 152 m at 11 o'clock | round an open pool, water under every walk | the frame |
| F | **slip**, 245 m at 2 o'clock | the canoe yard on its hard of mud; sail out over the edge of the flats: the ship must ground where the water looks shallow | |
| F | **Crabwater**, 399 m at 10 o'clock | a town by a channel in the flats, its market round a pool. A few people may stand in a house's corner: known | |
| F | **Rootend**, 375 m at 1 o'clock | a town where the boards end and firm ground begins | |
| G | **market**, 211 m at 12 o'clock, 21 m up | under the arches. Smoke and trees must not be balls | the frame: this kit is the heaviest, 1.9 million triangles on the bench |
| G | **great house**, 387 m at 12 o'clock, 23 m up | the hall at the head | |
| G | **slip**, 241 m at 2 o'clock | | |
| H | **market**, 131 m at 12 o'clock, 1 m up | twelve cloths with goods on the ground | the frame |
| H | **Well Dike**, 280 m at 1 o'clock, 1 m up | pans with brine, rakes, heaps, wind pumps. The brine is a flat colour as yet | |
| H | **slip**, 37 m at 8 o'clock | on a hard of earth beside the landing | |
| I | **market**, 104 m at 1 o'clock, 4 m up | one great cap over the whole market, stalls so close one squeezes between them; go into a round shop by its door | the frame: the bench counts 853 thousand triangles at its worst place |
| I | **Puffball Yard**, 123 m at 1 o'clock, 7 m up | a lane round one great stem, houses facing in. Look for a stem with steps round it, go up, cross a bridge, come down by another stair: does anything catch the feet, can one step through a rail? | the frame, on a bridge |
| I | **great house**, 263 m at 2 o'clock, 5 m up | the queen, the one pale cap in the wood, seen from the landing down an open ride: in by her door, up her stair to the deck and on to the gallery, and look out | |
| I | **slip**, 99 m at 3 o'clock | order the ship there | |
| I | anywhere, with ` -start-hour 19.5` | amber everywhere: lanterns on lines over the market, on stalls, posts, rooms and bridges; only a little moss, green, low on the stems; people with lamps overhead | the frame |

Known and not mended: the sheets under `docs/research/looks/last-city-kinds/` and `more-city-kinds/` say what is not right yet in each.

## From the sea, in the real world

The raft is put 510 m off the quay's end with a fair wind, and there is deep water all the way in.

```
A2 Boat.exe -sail-in chalk:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
B2 Boat.exe -sail-in cone:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
C2 Boat.exe -sail-in cliff:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
D2 Boat.exe -sail-in giant:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
E2 Boat.exe -sail-in hulks:1 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
F2 Boat.exe -sail-in stilt:26 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
G2 Boat.exe -sail-in bone:26 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
H2 Boat.exe -sail-in grid:8 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
I2 Boat.exe -sail-in caps:12 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole
```

| Start | Look for | Time |
|---|---|---|
| A2 | the city nearest home in world 1 (without the switch it is the bone city): white terraces, the slip's long roof on the left | from the start to the first picture, with the switches and without |
| B2 | houses up a black mountain, one stair through them all | |
| C2 | from 300 m and 100 m: rows of doors in white rock; no flat grey wall | the frame, with the whole face in view |
| D2 | does it look like a city and like nothing else you know? | |
| E2 | from 1.5 km masts and one tall ship, from 300 m a town; is she a town or a heap? | the seconds from "laying" to "ready" as she comes near |
| F2 | the sea grows shallow long before the houses | |
| G2 | whales with their ribs, whole from far off | |
| H2 | a low town on straight lines | |
| I2 | from 500 m a wood of red caps on pale stems, the queen pale among them; no cap may stand in the air | the frame |
| any of them with ` -start-hour 19.5` | lit windows; E2's lanterns and ports red-gold | the frame |

More on the city of old ships, point by point: [ships-in-the-world.md](ships-in-the-world.md).

## What the switch does

- **The nearest city to home in world 1 becomes the chalk city.** Without the switch it is the bone city. The other eight kinds are made land first wherever a world has them; the city of caps is the ninth and the last (`docs/research/looks/city-of-caps/README.md`). Any kind that gets a recipe joins by itself.
- The island is made for its city, worn by water and read; the city is planned on it; then come paths, sites, farms, villages and field walls, round it and never through it.
- If an island takes no city, the next of a fixed list is tried, in the same order for everybody. An island is passed over when people could not live there, when its pier would stand on a beach, or when no shore takes a slip. (The planner puts the landing well inland on about one island in ten, where a low beach is wide.)
- The islands chosen for worlds 1, 12 and 26 are handed out with the game (`Resources/CityRecipes/chosen.txt`). In another world the first start finds them, 6 to 8 s longer here, and keeps them. After a recipe or the planner is changed: `dotnet run --project core/Experiments/E1794 -c Release -- choices 1 12 26`; a test says when it is due.

## What was missing and is there now

| | |
|---|---|
| the slip and the yard | on the nearest shore that takes one, with a lane or a boardwalk to it and water deep enough all the way out: 212 m from the chalk city's landing, 56 m from the cone's, 245 m from the stilt's. An island without one is not taken |
| the quay's wall | on both sides of the chalk and the cone city's pier; the stilt city has boards |
| signs, yards, gardens | names on streets, shops and the quay; kitchen gardens, apple garths, drying greens in the gaps between houses. None on the stilt city's mud |
| the shore's line, the count of places | said as today's planner says them |
| **the city's wall** | the chalk city's is planned as a bank and ditch, and the game has pieces for the bone city's wall only, so nobody ever saw it, today's chalk city included. On land made first it is raised in the ground itself: turf, 2.4 m high, its ditch outside |
| **how deep the sea is on the flats** | the surf, the chart, the hulls and the island's coarse form all read the island as raised; that had a causeway of earth under every boardwalk, 1.3 m over the mud. Gone; a test holds the forms together. Only from beyond where an island is settled is its shape still the hills before the water wore them: 1 to 2 m off on the average |

## Measured before the towns, the cliff, the giant's and the ships' city came in (that machine, no Unity)

| | without | with |
|---|---|---|
| world 1 laid, first time | 1.4 to 1.6 s | 1.2 to 1.4 s |
| the island of the city nearest home, first time | 7.7 s (bone) | 5.1 to 8.4 s (chalk) |
| the same kind of city: chalk of world 2, first time and again | 11.8 s, 8.2 s | 2.3 s (planned already to choose its island), 4.5 s |
| cone of world 1 | 7.1 s, 3.8 s | 5.7 s, 3.5 s |
| stilt of world 26 | 6.6 s, 3.7 s | 4.2 s, 2.3 s |
| held in memory: chalk, cone, stilt | 5.3, 3.9, 3.9 MB | 3.9, 5.7, 4.3 MB |
| kept on the disk: chalk, cone, stilt | 3.8, 3.0, 3.2 MB | 6.3, 5.3, 4.1 MB |
| the fine ground: chalk of world 2, cone of world 1 | 327,000, 142,000 triangles | 256,000, 237,000 (the chalk of world 1: 206,000; 250,000 are allowed) |
| houses, things and people from a boat 240 m off: chalk, cone | 461,000, 209,000 triangles | 255,000, 199,000 |
| the same from the market | 488,000, 199,000 | 259,000, 202,000 |

## What the PC saw in today's cities, asked of the new ones

In plain code (`BENCH_CITY_FAULTS=1` on the ashore bench, which now also says where) and in pictures of the market, crossings and side streets.

| Seen today | In the new cities |
|---|---|
| chalk: a deep open pit beside the paving | none seen in six pictures |
| chalk: wedges in the paving | **nearly gone.** Strips of a street no longer lie over a square's floor and no spot is left bare (below). What stays: ground stands through 30 m of its 3,560 m of street, 0.9 m at the worst (today's Tonos: 139 m of 12,900), at the feet of lanes; the place to look at is in the table above, start A. The cliff city's mend for it was tried on all kinds: it took chalk to 13 m and gave the cone two steps too high to take, so it was taken out again |
| chalk, cone, old ships: strong orange earth | not in the bench's pictures of chalk and cone, where it is brown. The PC then saw it in the game, in the **cliff** city: that is its rock's painting, and the PC's |
| cliff: egg sellers inside their stall's wall | **mended,** for today's cliff city too: the stall had a stone wall where its keeper is stood |
| cone: stray stair ends, first steps too high | none: of 192 flights the highest first step is 0.20 m (24 cm is the most a foot takes); chalk 0.18, cliff 0.22 |
| giant: a hut on stilts over a hollow | not found: no street hangs over a dip, houses stand on their pads; two stores by the landing lie 1.8 and 2.1 m under the way beside them |
| bone: smoke like balls, round trees | not asked: the bench draws no smoke, and its three pictures show no tree |
| not on the list: cliff | pale three-cornered slivers of rock beside a gallery's foot, as at a wall's end in chalk |

## What the PC saw in the new cities, one by one

The pictures and their list: `docs/research/looks/land-first-in-the-game/`. This is the part plain code can find; the cliff's rock, the flat slabs, the volcano's stair, the smoke, the black dashes and the lamps are the PC's. Counted in all eight kinds, each in its own world, before and after. **None of it was seen in the game again.**

| Seen | Now | Held by |
|---|---|---|
| paving laid twice, pieces missing | every spot of a street or a square belongs to one of them. Bare spots: up to 1,364 in a city, now 0. A second floor over the first: 0.6 % of the chalk city, 0.2 % or less elsewhere | `OneFloorTests` |
| paving that ends in the air | it runs down into the ground where it ends: none left but one in chalk. The humps at `chalk-main0` and `bone-market1` are the backs of small stone bridges, and stay | `OneFloorTests` |
| people | in the water: 134 in the stilt city through a day, now 1 to 3; shoulder to shoulder: 165 in the giant's city, now 37, and 151 among the ships, now 108. The market on the great ship's deck has 21 people at noon, 14 of them at its stalls; it had 3. No keeper stands in a stall's wall | `FolkStandWellTests` |
| the slip | see below: **not mended, the PC must look** | |
| gables short of the roof | the wall follows the bent roof up to its underside, in every roof made that way: the giant's houses, a works in the chalk city, a shop on stilts | `GablesReachTheRoofTests` |
| the small top roof that floats | on four short posts, its ends closed | seen on the bench |
| the stall's ragged roof boards | five even courses of fern, one edge | seen on the bench |
| gaps in the decks | a plank was left out wherever another deck lay under its middle, though not under its ends. Holes a foot could go through: 2,795 spots in the stilt city, now 0; the squares' boards now reach the walks beside them | `SightsStandWellTests` |
| sand on house walls | **not found in the plain ground:** nowhere in the salt city is it higher than a house's floor within 25 cm of a wall. A house stands on the top of a dike and the ground falls away from it; if the game shows more, its drawn ground differs from the ground that is reckoned with | counted, not held |
| signs in the eye, three in one place | a post stands past the edge of any square, never in a house, and streets that meet within 7 m share one post, a board for each. Posts close by another, before: cone 63, stilt 50, cliff 34, salt 22, chalk 21, giant 4, bone 4; now 0 everywhere. In a square: up to 9, now 0. A few street ends have no room and no sign: chalk 4, cone 3, salt 2 | `SightsStandWellTests` |

The roof's gables, the giant's well roof and the volcano's stall are kits today's cities use too, so these three show **without** `-land-first` as well; the rest is behind the switch or `-paved-streets`.

**The slip.** Before a ship is ordered there is, in the plan and in the pieces of every city, a yard of about 17 by 41 m at the slip's head, with the way down into the water: chalk a long thatched shed with a cradle and stacks of timber, bone great ribs over a way of keels, cliff a cave with a way, cone a shed on black sand, salt an open frame. On the bench, from the PC's own standing place, it reads as a slip at once (pictures below). In `bone-slip.jpg` from the game it is **not drawn at all**. It is there after an island is written and read back. So it is lost between the city's sums and the screen, which needs Unity to see. In bone and cliff the yard is the only building in its 64 m tile, in chalk, cone and salt it is not. To look at: the object "Tile" at the yard, its `LODGroup`, whether its whole skins are enabled, and an exception in a job "a tile's whole skin" (`CityLaying.Tile`).

![the bone city's slip, and the chalk city's under it](../research/looks/land-first-in-the-game/after/slips-on-the-bench.jpg)
![the stilt city's boards, the volcano city's stall, the giant's house and well](../research/looks/land-first-in-the-game/after/shapes-on-the-bench.jpg)

![one floor at each place](../research/looks/land-first-in-the-game/after/one-floor-on-the-bench.jpg)

## What is red on this branch, and why

**None of the new cities' own tests is red** (Freshcity 152, Hulkcity 18, the kits 262, and in the world 68: the ships' city, the starts of this page, one floor, people, boards and signs, the mushroom city with them). **All 60 kept prints of the islands are green and none was taken again:** without the switch no island moves. The seven villages' meshes were taken again, for thin poles have fewer sides on purpose.

**One red is this branch's own:** `WhatStandsRoundTheEyeIsCheap...((24, chalk))`, today's chalk city in world 24, with every switch off: 230,292 triangles of walls and steps round the eye, 150,000 allowed. The walls' plain form is now drawn to 320 m, not 150 (`EarthworksLaid.PaintedTo`, 0c3e6cce8, the PC's mend for slabs seen from the water). It is a choice between a look and a cost that only the game's frame can settle, so neither the number nor the limit was touched here.

These are red on `develop` (23de77597) as well, each run there, and were left:

| Test | Why it stays |
|---|---|
| `FewStreetsSeeNoLandmark...`, cliff | today's planner, which gets no more mending: 18 streets in 100 see no landmark, 15 allowed |
| `TonosMarketTerracesLanes...` | today's planner: 78 in 100 of the lanes are fronted, 80 wanted |
| `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` | today's bone city: one spot of 2 m is painted as sea bed; its cause was not looked for |
| `TheRowStandsUnderAWall...(90210)` | the island of pools, off: the wall is 1.0 m high and 1.2 is asked |
| `EveryOtherPlaceIsReadAgain...("cap-landing")` | the kept town of caps is 63.7 MB, the same to the byte on develop, and 60 are allowed |
| the kite page's rules, the turner, `under.mjs` | C# those pages use now shares its sums among workers (`ConcurrentDictionary`, `ThreadLocal`), which the turner to JavaScript has not got; the diver's page is an older copy |
| the walking page's clouds and handed-out shaders | the sky's shader no longer says what the page's maker looks for; five page files hand out no shader |
| `no-scissor`: a shower's rim | 4.8 dots wide, 5.7 asked; no cloud was touched here |
| `own-saves`, three; `doc-paths`; `tool-paths` | three tools start the game without its own save folder; paths of other branches; the lists are develop's, line for line |

**Mended here:** the salt city's market, raker's hut, wind pump and sluice, the stilt market's sacks (`CityBuildingsTests`, `SevenCitiesDressTests`); six shaders that compiled twice for nothing; fourteen benches and pages with no door in `tools/see.mjs`; the kit bench, which drew no scene; the assemblies' plan without the ships' module. Of what the last page called red, a painting's mean, the peak's place, the grounds' types and the sea's forms were green when run.

**Not run:** the island maker's whole set (only the classes on kits, cities, squares, villages and grounds), most of `Tests.Integration.Islands`, and the projects no change here touches.

## Checked

- `core/Tests.Freshcity/LandFirstTests.cs` and `LandFirstSeaTests.cs`: the ground kept is the planner's own to the bit; each recipe laid twice on two threads gives the same city; an island is written and read back to the bit; a ship gets out from every slip; the choices handed out are those the sums find; a changed recipe is another kept island; one depth everywhere on the flats.
- A save says a city by its place in the world, and the same world with the switch gives the same city, so a save made with it should open with it. **No save was opened in a game.**
- **Two prints were red in part A and not named there:** seeds 4 and 9. They alone have a great city within 8 km of home, and briefs 495, 502 and 503 changed how today's planner lays one. Taken again.

## Left

- The stilt city has no yards or gardens between its houses, and the cone and stilt cities no wall: their kinds are open.
- The bank and ditch has no gate of its own: it stops where a street goes through.
- **`feature/more-city-kinds` (508) is in:** the squares' own shapes are kept, the choices are made again, salt and bone have their slip, quay's wall and signs. What it changed here, and the chalk city's other island: `docs/research/looks/more-city-kinds/README.md`.

## Pictures (the bench)

![the chalk city of world 1 from a boat](../research/looks/land-first/chalk-from-the-sea.jpg)
![its slip](../research/looks/land-first/chalk-the-slip.jpg)
![its landing, from the pier](../research/looks/land-first/chalk-the-landing.jpg)
![the cone city of world 1, its pier and quay](../research/looks/land-first/cone-the-landing.jpg)
![the cone city from above](../research/looks/land-first/cone-from-above.jpg)
![the stilt city of world 26 from above: the yard on the right](../research/looks/land-first/stilt-from-above.jpg)
![the walk to the stilt city's yard](../research/looks/land-first/stilt-the-slip.jpg)
![the cliff city from a boat](../research/looks/last-city-kinds/cliff-from-the-sea.jpg)
![the six towns](../research/looks/last-city-kinds/towns-at-eye-height.jpg)
![the salt city in world 8](../research/looks/more-city-kinds/salt-in-the-world.jpg)
![the bone city in world 26](../research/looks/more-city-kinds/bone-in-the-world.jpg)
![the city of old ships from 300 m](../research/looks/ships-in-the-world/from-300-by-day.jpg)
![the mushroom city in world 12](../research/looks/city-of-caps/in-the-world.jpg)

## What grew there first (`-life-first`, #1807, off)

Start A with ` -life-first -island-plants` after it: the chalk island gets its woods, meadows, reeds, great old trees and beasts' tracks before the city, and the city is planned round them. What to look for, what moved and why, and what it costs: `docs/research/looks/life-before-the-city/README.md`. Every other city made land first has its own since brief 528, with the same switches: `docs/research/looks/life-before-every-city/README.md`.
