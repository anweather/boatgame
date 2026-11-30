# C95: a great city's island is about ten times the city, and its hinterland planned

The user, 2026-11-30: "The islands should be bigger if they have a large city. Only exception would be a city that
subsists entirely on trade. Then it can fill the whole island. But overall, the island should have more than just the
city. City should be like 10% of the island area in most cases. The rest of the island exists to support the city."

The user's answers, 2026-11-30 (`docs/work/RULINGS.md` on `u1-sailing-test`, "City islands grow away from the city"):
grow the island away from the city, so the city's own ground stays exactly as it was and the new land is added on the far
side; the hulks are the one trade city (they may fill their island); the hinterland's shares are accepted; islands grown
to about 225 ha (a city 7 to 13% of its land) are close enough.

Made by `dotnet run --project core/Islands -c Release -- hinterland --png docs/design/studies/C95` (the island tool's
`hinterland`, `core/Islands/HinterlandTool.cs`). "Before" is the city laid on its island as `IslandLayout` places it;
"after" is the island as `WorldSites.Make` now leaves it (`CityIslands.Grow`): the island as it was, with **grown land**
joined to its far side. City is the **built extent** (`CityExtent`: land within 12 m of a plot, green, square or city
street, the closes between them filled; for the hulks, which float, the water they cover too); land is the island's land
above the sea on a 4 m grid.

## How it grows away from the city

- The island keeps its own recipe (as fitted) and gets a second, rolling island of its biome (`IslandRecipe.GrownLand()`),
  centred on the far side: away from the city's site through the island's middle, turned up to 40 degrees where that
  gives 15% more room. Its near edge is laid 60 m inside the island's farthest land that way and drawn in until the two
  are one land with no water between.
- The ground is the higher of the two, but the grown land is held down behind a bent line 560 m past the city's site
  (or 60 m inside the far shore, if nearer) and, once the city is laid, under the city's own ground (`CityKeep`: its
  built extent, waterfront, wall and towers, slip and the water its ship swings in, faded over 40 m).
- The city is laid on the island as it was (`Settle` settles the island's own recipe, `IslandRecipe.Bare()`, then hands
  its works to the grown island), so its plan is the same plan, and its ground the same ground: **0 cells moved** for
  every city below (the tool's "the city's ground" line; `CityIslandsTests.TheCitysOwnGroundStaysAsItWasOnTheGrownIsland`,
  long, for the five bone cities). Every quay's end is where it was (moved 0 m).
- The grown land stops where its land would come within 250 m of another island, of its square's edge or within 4 km
  of home: Rik's (seed 1) and Perinen's are held to 335 and 350 m across by their neighbours.

## The cities, before and after

| City | Seed | Kind | Biome | Island before | Island after | City ha before | Land ha before | Share before | City ha after | Land ha after | Share after |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Per | 1 | giant | giant | Large 444 m | the same and grown land 577 m | 14.5 | 85.9 | 0.17 | 14.5 | 229.8 | 0.06 |
| Niras | 1 | cone | ashgarden | Large 379 m | the same and grown land 607 m | 22.9 | 65.8 | 0.35 | 22.9 | 238.3 | 0.10 |
| Rik | 1 | bone | downs | Large 620 m | the same and grown land 335 m | 25.1 | 177.4 | 0.14 | 25.1 | 216.2 | 0.12 |
| Magoth | 1 | hulks | downs | Large 544 m | not grown (a trade city) | 20.3 | 108.5 | 0.19 | 20.3 | 108.5 | 0.19 |
| Fan | 1 | cliff | organ | Large 459 m | the same and grown land 505 m | 16.2 | 110.1 | 0.15 | 16.2 | 219.8 | 0.07 |
| Perinen | 3 | bone | ice | Huge 708 m | the same and grown land 350 m | 25.9 | 181.6 | 0.14 | 25.9 | 222.3 | 0.12 |
| Woval | 9 | bone | organ | Medium 248 m | the same and grown land 625 m | 21.8 | 32.4 | 0.67 | 21.8 | 204.6 | 0.11 |
| Mawas | 13 | bone | whalefall | Huge 506 m | the same and grown land 664 m | 22.7 | 72.1 | 0.32 | 22.7 | 238.5 | 0.10 |
| Nelo | 15 | bone | whalefall | Huge 670 m | the same and grown land 587 m | 18.1 | 123.4 | 0.15 | 18.1 | 234.4 | 0.08 |

The city's size is now the same before and after (the first try's city shrank or grew as its ground changed). The share
after is 0.06 (Per, the giant's small city) to 0.12 (Rik, Perinen, held by neighbours), the land 205 to 238 ha. The
first try (the whole island grown, 2026-11-30, commit 3aaeca35) read 0.07 to 0.13 at 215 to 246 ha, and broke 19 of
the island maker's long tests; this one breaks none of them.

## The hinterlands after (ha)

| City | Hinterland | Gardens | Fields | Pasture | Woods | Quarry | Mine | Its own | Wild | Villages | Farmsteads | Fishing hamlets | Roads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (giant) | 212.1 | 21.2 | | 101.8 | | | | | 89.1 | 3 | 8 | 4 | 8.6 km |
| Niras (cone) | 210.9 | 42.2 | | 21.1 | 42.2 | 10.5 | 6.3 | | 88.6 | 3 | 4 | 4 | 7.5 km |
| Rik (bone) | 186.9 | 22.4 | 41.1 | 28.0 | 18.7 | 5.6 | | wrack 18.7 | 52.3 | 2 | 6 | 3 | 6.9 km |
| Magoth (hulks) | 86.6 | | 38.0 | 21.7 | 16.3 | 3.3 | | | 27.4 | 1 | 4 | 2 | 3.1 km (6 of 7 found) |
| Fan (birds) | 198.3 | 29.7 | | 39.7 | | 4.0 | | bird cliffs 20.5 | 104.4 | 2 | 5 | 0 | 7.4 km |
| Perinen (bone) | 193.4 | 65.8 | | 48.4 | | 5.8 | | wrack 19.3 | 54.2 | 2 | 8 | 3 | 10.1 km |
| Woval (bone) | 180.0 | 61.2 | | 45.0 | | 5.4 | | wrack 18.0 | 50.4 | 2 | 7 | 1 | 9.5 km |
| Mawas (bone) | 211.4 | 71.9 | | 52.9 | | 6.3 | | wrack 21.1 | 59.2 | 3 | 8 | 4 | 9.4 km |
| Nelo (bone) | 213.5 | 72.6 | | 53.4 | | 6.4 | | wrack 21.4 | 59.8 | 3 | 8 | 4 | 9.9 km |

Only Rik's downs and Magoth's downs are farmed biomes, so only they have fields; elsewhere the kind's fields are
gardens. Whalefall, ice and organ pipes grow no trees, so the bone city's woods there are pasture.

## The pictures

`<city>-before.png` and `<city>-after.png`, from above, north up, 4 m a pixel, each pair at one scale. Grey: the city;
yellow-green: gardens; gold: fields; green: pasture; dark green: woods; beige: quarry; brown-red: mine; olive: kelp
wrack; pale grey: bird cliffs; white: salt pans; the island's own ground, dimmed: wild. Red dots: villages; orange:
farmsteads; blue: fishing hamlets; yellow: the city's gates; brown lines: the roads to them. Rik and Mawas are the
task's; the other seven are drawn the same.

## The long tests (2026-11-30, the grown land)

The island maker's long set passes but for none of the city's rules: the 19 that failed for the bone cities on the
first try's grown ground (Rik's roads in pieces, Mawas's open plot outside its wall, Perinen's lanes, Woval's street on
street, the talk's 300 nearest and the rest) pass again, as the city's ground is the ground it was laid on. One new
failure on the way, mended: a village on Woval's grown land had no road (its nearest gate's road could not reach it over
the neck its grown land joins by); a village now takes its road from the nearest gate or village that reaches it, and a
path where no road can.

The kept number of `MadeIslandsBackgroundTests` (Rik's made island's half reach) is 1856 m (1672 before C95, 1864 on the
first try).

## The passages

No city's quay moved (0 m for all nine), so the way from home to each quay's end is as long as before; Rik's is 21.19 km
from home. Sailed (`passage 1 bone`, 2026-11-30): from off the starting island 20.69 km in one straight leg (the same
way as C67's; no island but home and the starting island within 600 m of it); the raft 169 real minutes plain and 26 hurried by
C70's rules, the village canoe 199 and 31, the ship 51 and 9 (stopped for land once, the canoe twice). The other
cities are past a day's sail and were not sailed.
