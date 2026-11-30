# C95: a great city's island is about ten times the city, and its hinterland planned

The user, 2026-11-30: "The islands should be bigger if they have a large city. Only exception would be a city that
subsists entirely on trade. Then it can fill the whole island. But overall, the island should have more than just the
city. City should be like 10% of the island area in most cases. The rest of the island exists to support the city."

Made by `dotnet run --project core/Islands -c Release -- hinterland --png docs/design/studies/C95` (the island tool's
`hinterland`, `core/Islands/HinterlandTool.cs`). "Before" is the city laid on its island as `IslandLayout` places it;
"after" is the island as `WorldSites.Make` now leaves it (`CityIslands.Grow`). City is the **built extent**
(`CityExtent`: land within 12 m of a plot, green, square or city street, the closes between them filled; for the hulks,
which float, the water they cover too); land is the island's land above the sea on a 4 m grid.

## The cities, before and after

| City | Seed | Kind | Biome | Island before | Island after | City ha before | Land ha before | Share before | City ha after | Land ha after | Share after |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Per | 1 | giant | giant | Large 444 m | Huge 703 m | 14.5 | 85.9 | 0.17 | 15.5 | 215.1 | 0.07 |
| Niras | 1 | cone | ashgarden | Large 379 m | Huge 688 m | 22.9 | 65.8 | 0.35 | 19.2 | 216.1 | 0.09 |
| Rik | 1 | bone | downs | Large 620 m | Huge 696 m | 25.1 | 177.4 | 0.14 | 23.2 | 223.7 | 0.10 |
| Magoth | 1 | hulks | downs | Large 544 m | Huge 632 m | 20.3 | 108.5 | 0.19 | 19.3 | 146.3 | 0.13 |
| Fan | 1 | cliff | organ | Large 459 m | Huge 662 m | 16.2 | 110.1 | 0.15 | 22.6 | 227.5 | 0.10 |
| Perinen | 3 | bone | ice | Huge 708 m | Huge 782 m | 25.9 | 181.6 | 0.14 | 20.4 | 221.1 | 0.09 |
| Woval | 9 | bone | organ | Medium 248 m | Huge 641 m | 21.8 | 32.4 | 0.67 | 23.0 | 215.4 | 0.11 |
| Mawas | 13 | bone | whalefall | Huge 506 m | Huge 910 m | 22.7 | 72.1 | 0.32 | 17.1 | 233.3 | 0.07 |
| Nelo | 15 | bone | whalefall | Huge 670 m | Huge 947 m | 18.1 | 123.4 | 0.15 | 16.4 | 246.4 | 0.07 |

Every island is grown to the same land (`CityIslands.LandWanted`, 181 ha estimated, about 225 ha measured), so the
share after is the city's own size over that: 0.07 for the compact cities (Per, Mawas, Nelo) to 0.11 (Woval). Magoth
(the hulks) is the one stopped short: its land would have come within 250 m of a neighbour at 146 ha. No city lives by
trade alone by its guide, so none fills its island (a question for the owner in the report).

## The hinterlands after (ha)

| City | Hinterland | Gardens | Fields | Pasture | Woods | Quarry | Mine | Its own | Wild | Villages | Farmsteads | Fishing hamlets | Roads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (giant) | 196.5 | 19.6 | | 94.3 | | | | | 82.5 | 2 | 8 | 3 | 6.2 km |
| Niras (cone) | 193.5 | 38.7 | | 19.3 | 38.7 | 6.1 | 4.7 | | 85.9 | 2 | 4 | 3 | 4.8 km |
| Rik (bone) | 197.0 | 23.6 | 43.3 | 29.6 | 19.7 | 5.9 | | wrack 19.7 | 55.2 | 2 | 6 | 2 | 5.8 km |
| Magoth (hulks) | 125.6 | | 51.2 | 29.3 | 21.9 | 3.7 | | | 38.8 | 2 | 5 | 2 | 3.3 km (7 of 9 found) |
| Fan (birds) | 199.6 | 29.9 | | 39.9 | | 4.0 | | bird cliffs 29.9 | 95.8 | 2 | 5 | 2 | 7.4 km |
| Perinen (bone) | 197.9 | 67.3 | | 49.5 | | 5.1 | | wrack 19.7 | 56.4 | 2 | 8 | 3 | 8.1 km |
| Woval (bone) | 188.8 | 64.2 | | 47.2 | | 3.6 | | wrack 18.9 | 55.0 | 2 | 7 | 3 | 7.9 km |
| Mawas (bone) | 213.0 | 72.4 | | 53.2 | | 6.4 | | wrack 21.3 | 59.6 | 3 | 8 | 4 | 9.6 km |
| Nelo (bone) | 228.1 | 77.6 | | 57.0 | | 6.8 | | wrack 22.8 | 63.9 | 3 | 9 | 4 | 11.2 km |

Only Rik's downs and Magoth's downs are farmed biomes, so only they have fields; elsewhere the kind's fields are
gardens. Whalefall, ice and organ pipes grow no trees, so the bone city's woods there are pasture.

## The pictures

`<city>-before.png` and `<city>-after.png`, from above, north up, 4 m a pixel, each pair at one scale. Grey: the city;
yellow-green: gardens; gold: fields; green: pasture; dark green: woods; beige: quarry; brown-red: mine; olive: kelp
wrack; pale grey: bird cliffs; white: salt pans; the island's own ground, dimmed: wild. Red dots: villages; orange:
farmsteads; blue: fishing hamlets; yellow: the city's gates; brown lines: the roads to them. Rik and Mawas are the
task's; the other seven are drawn the same.

## What the grown islands break (the long set, 2026-11-30)

The city maker was tuned on the islands as they were; on the grown ones 19 of the island maker's long tests fail for
the bone cities (`picked.mjs --long --run`, all on this branch, none on its base):

- Rik: its major roads fall into 4 pieces; 245 homes for 295 wanted; no workshop in a row; a lane dead end of 128 m
  (120 the rule); two people in one place at 21:00; a comb carver who never sleeps.
- Mawas: the open plot at (938, 52) outside its wall; a rib house 3.7 m from the wall (4 the rule); no tower carried past
  its outlying houses; its evening at the great building 7 (11 kept).
- Nelo: no houses outside its wall. Zel (seed 26): no inner wall end at the water.
- Perinen: 2 of 3 houses on Raru Rib of one form; Ranor Rib 3.0 m short of the street it meets; three lanes not level
  across. Woval: 18 m² of street on street; a lane 0.04 m under the drawn ground past a walled fill's edge; its built
  ground now meets the water all round (no wall).
- The talk's 300 nearest at noon find 226.

One kept number moved for the plain reason that Rik's island grew: its outline's half reach in
`MadeIslandsBackgroundTests` 1672 to 1864 m (kept). The rest are the city maker's own rules failing on new ground, and
are not mended here.
