# Cities made land first in the game's world (#1794, brief 507, part B)

Branch `feature/land-first-in-the-world`, on `batch/cities-joined`. All of it is behind one switch, `-land-first`, off.
**No Unity was here: the pictures are the bench's. Nothing below was built, walked or timed in the game.**

## On the PC

Add to every line: `-land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole`. Everybody in one game needs the same.

| Start | Stand | Look for |
|---|---|---|
| `-sail-in chalk:1` | on the raft, sailing in | the city nearest home in world 1, 22 km out: does it look like a place from the sea? White terraces, the slip's long roof on the left |
| the same | at the head of the pier, then on the stone quay to both sides of it | can one step from pier to quay to beach? In the bench the quay's top is 20 cm under the pier's boards |
| the same | the slip, 90 m left of the pier along the beach | order the ship there, watch her grow, take her out: this is the one thing that must work |
| the same | the market, up from the pier; then behind the top row of houses | the square; behind the houses a turf bank with a ditch, the city's wall |
| `-city -city-at cone:1` | the pier, the black beach, the long stair to the great house | the slip is 60 m left of the pier (seen from the sea), with people waiting at its gate |
| `-city -city-at stilt:26` | the pier, then right along the boards to the canoe yard | water under every walk, no bank of earth; the yard on its hard of mud; sail the ship over the edge of the flats: she must ground where the water looks shallow |
| `-new-game` in world 1 | anywhere | the wait at the start, with the switch and without |

`-city-at stilt:26` because **world 1 has no stilt city**.

![the chalk city of world 1 from a boat](../research/looks/land-first/chalk-from-the-sea.jpg)
![its slip](../research/looks/land-first/chalk-the-slip.jpg)
![its landing, from the pier](../research/looks/land-first/chalk-the-landing.jpg)
![the cone city of world 1, its pier and quay](../research/looks/land-first/cone-the-landing.jpg)
![the cone city from above](../research/looks/land-first/cone-from-above.jpg)
![the stilt city of world 26 from above: the yard on the right](../research/looks/land-first/stilt-from-above.jpg)
![the walk to the stilt city's yard](../research/looks/land-first/stilt-the-slip.jpg)

## What the switch does

- **The nearest city to home in world 1 becomes the chalk city.** Without the switch it is the bone city. The cone city is made land first too; the giant's, the hulks' and the cliff city keep today's planner beside them. Any kind that gets a recipe joins by itself.
- The island is made for its city, worn by water and read; the city is planned on it; then come paths, sites, farms, villages and field walls, round it and never through it.
- If an island takes no city, the next of a fixed list is tried, in the same order for everybody. An island is passed over when people could not live there, when its pier would stand on a beach, or when no shore takes a slip. (The planner puts the landing well inland on about one island in ten, where a low beach is wide.)
- The islands chosen for worlds 1 and 26 are handed out with the game (`Resources/CityRecipes/chosen.txt`). In another world the first start finds them, 6 to 8 s longer here, and keeps them. After a recipe or the planner is changed: `dotnet run --project core/Experiments/E1794 -c Release -- choices 1 26`; a test says when it is due.

## What was missing and is there now

| | |
|---|---|
| the slip and the yard | on the nearest shore that takes one, with a lane or a boardwalk to it and water deep enough all the way out: 92 m from the chalk city's landing, 60 m from the cone's, 67 m from the stilt's. An island without one is not taken |
| the quay's wall | on both sides of the chalk and the cone city's pier; the stilt city has boards |
| signs, yards, gardens | names on streets, shops and the quay; kitchen gardens, apple garths, drying greens in the gaps between houses. None on the stilt city's mud |
| the shore's line, the count of places | said as today's planner says them |
| **the city's wall** | the chalk city's is planned as a bank and ditch, and the game has pieces for the bone city's wall only, so nobody ever saw it, today's chalk city included. On land made first it is raised in the ground itself: turf, 2.4 m high, its ditch outside |
| **how deep the sea is on the flats** | the surf, the chart, the hulls and the island's coarse form all read the island as raised; that had a causeway of earth under every boardwalk, 1.3 m over the mud. Gone; a test holds the forms together. Only from beyond where an island is settled is its shape still the hills before the water wore them: 1 to 2 m off on the average |

## Measured (this machine, no Unity)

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

## Checked

- **Without the switch nothing moves:** the islands of seeds 1 to 20 have the same prints as on `batch/cities-joined`.
- `core/Tests.Freshcity/LandFirstTests.cs` and `LandFirstSeaTests.cs`: the ground kept is the planner's own to the bit; each recipe laid twice on two threads gives the same city; an island is written and read back to the bit; a ship gets out from every slip; the choices handed out are those the sums find; a changed recipe is another kept island; one depth everywhere on the flats.
- A save says a city by its place in the world, and the same world with the switch gives the same city, so a save made with it should open with it. **No save was opened in a game.**
- **Two prints were red in part A and not named there:** seeds 4 and 9. They alone have a great city within 8 km of home, and briefs 495, 502 and 503 changed how today's planner lays one. Taken again.

## Left

- The stilt city has no yards or gardens between its houses, and the cone and stilt cities no wall: their kinds are open.
- The bank and ditch has no gate of its own: it stops where a street goes through.
- **When `feature/more-city-kinds` (508) comes in.** Tried here with its commit 0e0d1e7fb, not pushed: it builds, the bone city of world 26 takes its new recipe by itself, and 16 of the 18 tests here pass. To do then:
  keep both sides of two lists that clash (`core/Tests.props`, `tools/crossing/crosses.txt`); make the choices again (the line above), for its recipes are new words;
  and teach `IslandMaker/LandFirst/FirstGround` the squares' new shapes (a wedge, broad steps), whose ground is sunk otherwise than a round one's: `TheGroundKeptIsThePlannersOwnToTheBit` is red for chalk and cone until it is.

## For the curator

- The island maker has one changing static more (57 → 58, `inside-known.txt`): who makes cities land first, handed in from above.
- The switch owes a tidy-up like every prototype; it stands in `prototypes.txt` under #1550.
