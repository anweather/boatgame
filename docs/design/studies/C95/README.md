# C95: a great city's island is about ten times the city, and its hinterland planned

The user, 2026-11-30: "The islands should be bigger if they have a large city. Only exception would be a city that
subsists entirely on trade. Then it can fill the whole island. But overall, the island should have more than just the
city. City should be like 10% of the island area in most cases. The rest of the island exists to support the city."

The user's answers, 2026-11-30 (`docs/work/RULINGS.md` on `u1-sailing-test`): the city's own ground stays exactly as it
was laid; the hulks are the one trade city (they may fill their island); the hinterland's shares are accepted. Round 2
grew the island away from the city, a second lobe on its far side; seeing Mawas, whose lobe read as a second island
stuck on by a thin neck, the user: "Redo the approach": **the island grows outward round the city, as one island**
("City islands grow outward round the city, as one island"), and **the giant's island grows as a bigger giant**, its
farmland on the giant's own back. This is round 3.

Made by `dotnet run --project core/Islands -c Release -- hinterland --png docs/design/studies/C95` (the island tool's
`hinterland`, `core/Islands/HinterlandTool.cs`), the necks by `... -- neck docs/design/studies/C95/*.png`. "Before" is
the city laid on its island as `IslandLayout` places it; round 2 is the far-side lobe (commit 7d9bc565); round 3 is the
island as `WorldSites.Make` now leaves it (`CityIslands.Grow`). City is the **built extent** (`CityExtent`: land within
12 m of a plot, green, square or city street, the closes between them filled; for the hulks, which float, the water they
cover too); land is the island's land above the sea on a 4 m grid.

## How it grows round the city (round 3)

- The island keeps its own recipe (as fitted) and gets a broad island of its biome (`IslandRecipe.GrownLand()`): rolling
  (a shelf on a shelf), no wider than 1.3 times its breadth and no rougher than 0.22, its long axis across the way the
  harbour faces; on the giant, the giant's own form and lie, so it is one bigger giant.
- Where: the harbour is the landing nearest the city's site (`CityIslands.Harbour`, as `Port` takes it). The grown
  land's shore runs 40 m inside the harbour's shore and round both flanks of the city; its middle lies inland of the
  harbour, straight in or turned up to 40 degrees where that gives 15% more land.
- How big: as large as brings the island's land to 195 ha (measured, not estimated), so the city is about a tenth and
  none under 7% (the giant's city, 14.5 ha, is the smallest: 7.5%); smaller where it would come within 250 m of
  another island, its square's edge or 4 km of home (none of the nine was held back this time).
- The ground is the higher of the two, but the grown land is held down seaward of a bent line square to the harbour's
  facing, 20 m past its shore, so a bay the harbour lies in stays open (Mawas's crescent bay: the first draft of round 3,
  which centred the land on the city's site, closed it into a lake), and, once the city is laid, under the city's own
  ground (`CityKeep`: its built extent, waterfront, wall and towers, slip and the water its ship swings in).
- The city is laid on the island as it was (`Settle` settles the island's own recipe, then hands its works to the grown
  island): **0 cells moved** for every city below, and every quay's end where it was (moved 0 m).

## The cities, before and after

| City | Seed | Kind | Biome | City ha | Land ha before | Round 2 | Round 3 | Share before | Round 2 | Round 3 |
|---|---|---|---|---|---|---|---|---|---|---|
| Per | 1 | giant | giant | 14.5 | 85.9 | 229.8 | 194.1 | 0.17 | 0.06 | 0.07 (7.5%) |
| Niras | 1 | cone | ashgarden | 22.9 | 65.8 | 238.3 | 191.4 | 0.35 | 0.10 | 0.12 |
| Rik | 1 | bone | downs | 25.1 | 177.4 | 216.2 | 194.7 | 0.14 | 0.12 | 0.13 |
| Magoth | 1 | hulks | downs | 20.3 | 108.5 | 108.5 | 108.5 | 0.19 | 0.19 | 0.19 (trade city, not grown) |
| Fan | 1 | cliff | organ | 16.2 | 110.1 | 219.8 | 193.5 | 0.15 | 0.07 | 0.08 |
| Perinen | 3 | bone | ice | 25.9 | 181.6 | 222.3 | 193.6 | 0.14 | 0.12 | 0.13 |
| Woval | 9 | bone | organ | 21.8 | 32.4 | 204.6 | 191.2 | 0.67 | 0.11 | 0.11 |
| Mawas | 13 | bone | whalefall | 22.7 | 72.1 | 238.5 | 195.3 | 0.32 | 0.10 | 0.12 |
| Nelo | 15 | bone | whalefall | 18.1 | 123.4 | 234.4 | 192.6 | 0.15 | 0.08 | 0.09 |

The grown land in round 3 (radius, its middle from the island's): Per a dome 647 m, 408 m out; Niras 676 m, 255 m;
Rik 657 m, 11 m; Fan 658 m, 189 m; Perinen 691 m, 94 m; Woval 665 m, 493 m; Mawas 639 m, 656 m; Nelo 737 m, 38 m.

## The neck

`IslandNeck` (and the tool's `neck`, on these pictures): the land cut into 32 m strips across each of 36 bearings; the
narrowest strip with a fifth of the land or more on each side, against the mean width that way (the land over its
length); the worst bearing's. A round island reads about 1.0 to 1.1; two lobes on a neck about a half.

| City | Before: narrowest / mean (ratio) | Round 2 | Round 3 |
|---|---|---|---|
| Per | 737 / 671 m (1.10) | 626 / 1024 m (0.61) | 1404 / 1317 m (1.07) |
| Niras | 658 / 605 m (1.09) | 748 / 1127 m (0.66) | 982 / 997 m (0.98) |
| Rik | 1331 / 1205 m (1.10) | 867 / 1144 m (0.76) | 1078 / 1085 m (0.99) |
| Magoth | 1030 / 982 m (1.05) | the same | the same |
| Fan | 729 / 662 m (1.10) | 921 / 1205 m (0.76) | 1471 / 1407 m (1.05) |
| Perinen | 1197 / 1207 m (0.99) | 616 / 978 m (0.63) | 1333 / 1260 m (1.06) |
| Woval | 371 / 362 m (1.02) | 852 / 954 m (0.89) | 1182 / 1271 m (0.93) |
| Mawas | 510 / 645 m (0.79) | 526 / 1006 m (0.52) | 1111 / 1033 m (1.07) |
| Nelo | 665 / 896 m (0.74) | 427 / 938 m (0.45) | 1190 / 1227 m (0.97) |

Round 3's narrowest is 0.93 of its mean or more for every city; round 2's was 0.45 to 0.89. Mawas and Nelo read under 1
before as their crescents. `CityIslandsTests.TheGrownLandRingsTheCityAsOneIslandWithNoNeckAndItsHarbourOpen` holds every
grown city of five seeds (22) at 0.85 or more on the island's own ground (an 8 m grid), its harbour's water open sea.

## The hinterlands, round 3 (ha)

| City | Hinterland | Gardens | Fields | Pasture | Woods | Quarry | Mine | Its own | Wild | Villages | Farmsteads | Fishing hamlets | Roads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (giant) | 176.6 | 17.7 | | 84.7 | | | | | 74.2 | 2 | 7 | 3 | 6.9 km |
| Niras (cone) | 164.2 | 32.8 | | 16.4 | 32.8 | 8.2 | 4.9 | | 69.0 | 2 | 3 | 3 | 5.0 km |
| Rik (bone) | 165.4 | 19.8 | 36.4 | 24.8 | 16.5 | 5.0 | | wrack 16.5 | 46.3 | 2 | 5 | 3 | 5.9 km |
| Magoth (hulks) | 86.6 | | 38.0 | 21.7 | 16.3 | 3.3 | | | 27.4 | 1 | 4 | 2 | 3.1 km (6 of 7 found) |
| Fan (birds) | 171.9 | 25.8 | | 34.4 | | 3.4 | | bird cliffs 20.1 | 88.3 | 2 | 4 | 0 | 5.0 km |
| Perinen (bone) | 164.9 | 56.1 | | 41.2 | | 4.9 | | wrack 16.5 | 46.2 | 2 | 6 | 3 | 8.3 km |
| Woval (bone) | 166.4 | 56.6 | | 41.6 | | 5.0 | | wrack 16.6 | 46.6 | 2 | 7 | 1 | 6.6 km |
| Mawas (bone) | 168.5 | 57.3 | | 42.1 | | 5.1 | | wrack 16.8 | 47.2 | 2 | 7 | 3 | 6.6 km |
| Nelo (bone) | 171.8 | 58.4 | | 42.9 | | 5.2 | | wrack 17.2 | 48.1 | 2 | 7 | 3 | 7.5 km |

Only Rik's downs and Magoth's downs are farmed biomes, so only they have fields; elsewhere the kind's fields are
gardens. Whalefall, ice and organ pipes grow no trees, so the bone city's woods there are pasture. The giant's are its
own back: gardens and pasture on the bigger giant, no woods, quarry or mine (nothing cut into it).

## The pictures

`<city>-before.png`, `<city>-round2.png` (the far-side lobe) and `<city>-round3.png` (round the city), from above,
north up, 4 m a pixel (before is drawn on round 3's canvas). The two enclosed pools on Fan look like the grown land's own lakes
(ringed as a rolling island's are); not probed. Grey: the city;
yellow-green: gardens; gold: fields; green: pasture; dark green: woods; beige: quarry; brown-red: mine; olive: kelp
wrack; pale grey: bird cliffs; white: salt pans; the island's own ground, dimmed: wild. Red dots: villages; orange:
farmsteads; blue: fishing hamlets; yellow: the city's gates; brown lines: the roads to them. Rik and Mawas are the
task's; the other seven are drawn the same.

## The long tests

Round 2: the island maker's long set passed (the 19 city failures of the first try passed again, as the city's ground
is the ground it was laid on); a village on Woval's grown land had no road over its neck and was mended (a village takes
its road from the nearest gate or village that reaches it, and a path where no road can).

Round 3, the first run: `ShipAccessTests.EveryGreatCityHasAQuay` failed for the giant's city (Per) and, once that was
mended, the cone's (Niras): the grown land's beaches ran on into the harbour's, so `IslandCheck.Landings` gave one
landing at the middle of a long arc, far from the floating quay or the dredged channel, and the ship found no quay.
Mended in `ShipAccess.All`: on a grown island, a floating quay or a dredged channel no landing lies by is come in to as
a landing of its own. The rule's first draft held for every island and moved Mawas's harbour as its city was laid on its
own island (7 of the city's long tests failed for Mawas); on a grown island only, every island before is as it was.

On the final code (2026-11-30): the island maker's long set 153 pass, 6 skipped (in the tests), 0 fail; landplan 5 of
5, measure 1 of 1, patches 5 of 5; goals 2 of 3: `ThePaceAgainstTheReference` fails the same on the base (e4f52902).

The kept number of `MadeIslandsBackgroundTests` (Rik's made island's half reach) is 1680 m in round 3 (1672 before C95, 1856 in round 2, 1864 on the
first try).

## The passages

No city's quay moved (0 m for all nine), so the way from home to each quay's end is as long as before; Rik's is 21.19 km
from home. Sailed again on round 3 (`passage 1 bone`, 2026-11-30), the same: from off the starting island 20.69 km in one straight leg (the same
way as C67's; no island but home and the starting island within 600 m of it); the raft 169 real minutes plain and 26 hurried by
C70's rules, the village canoe 199 and 31, the ship 51 and 9 (stopped for land once, the canoe twice). The other
cities are past a day's sail and were not sailed.
