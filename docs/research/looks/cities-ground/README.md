# The great cities' ground is made of something (#1790, #1785, brief 503)

Behind `-paved-streets` (with `-squares-lived-in` for what stands in the squares). All pictures are from the test bench, not a build.
The sheet is [final.jpg](final.jpg): before, now, and the walking page's street beside ours. The first round is [round-1.jpg](round-1.jpg).

A street of earth is no longer a ribbon laid on the hill. It is the hill's own ground, worn by the villages' trodden map: bare in the middle, with ruts, damp hollows, stones and a ragged edge. Grass, weeds, stones, logs, pots and mats lie along it.

## What serves any layout

It asks only a street's line, width, rank and upkeep, and the city's materials.

| What | Where |
|---|---|
| Which floor a street has, by city, rank and upkeep | `CityFloors`, each kit's `floors` |
| Worn earth, puddles, grass coming in from both sides (bare part 40 to 75 % of the width) | `CityTrodden`, `TroddenMap` |
| What lies along a street, thick by doors and crossings | `StreetSides`, `StreetBeside` |
| Boards level from post to post, with steps between | `CityBoardwalks` |
| The hulks' decks: rafts turned, sizes mixed, old hulls and hatches; the plank street in the same wood | `CityDecks`, `HulkDecks` |
| Stairs with landings, rails or stones at the sides, and the steps their foot needs | `StreetSteps` |
| Cuts held by posts and boards where the town builds in wood | `EarthworkFaceBoarded` |
| Paving for main streets: shoulder blade (bone), lava (cone), basalt (bird cliffs), salt crust (white grid) | the kits' `paving` |
| A star and rings in the stones of crossings over 7.5 m in radius (chalk) | `PavedStreets.Pattern` |
| Feet and people stand on what is drawn | `CityUnderfoot` |

## What only mends today's layouts

These may go when the cities are planned land first (#1794): short street cuts left as banks (`EarthRuns.ShortestCut`), houses lifted to the street beside them, door steps for the bone city, and rock lowered under a street's edge (`StreetsOverRock`).

## Counted over the nine cities, before → now

| | stilts | chalk | cliffs | bone | cone | giant | caps | grid | hulks |
|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| ground through a street, m | 226 → 0 | 188 → 239 | 140 → 72 | 0 → 26 | 918 → 31 | 9 → 0 | 0 → 0 | 2 → 20 | 146 → 0 |
| side bare over a dip, m | 1111 → 0 | 5874 → 3087 | 5508 → 1524 | 3993 → 75 | 6061 → 155 | 7453 → 0 | 6435 → 0 | 4638 → 58 | 307 → 0 |
| wall under a street, m | 1550 → 0 | 0 → 0 | 7831 → 0 | 6919 → 0 | 8334 → 0 | 13093 → 0 | 11028 → 0 | 8285 → 0 | 0 → 0 |
| torn by a broken cliff, m | 64 → 29 | 219 → 119 | 617 → 341 | 0 → 0 | 1493 → 99 | 35 → 0 | 0 → 3 | 0 → 0 | 23 → 22 |
| cuts that hold nothing | 8 → 0 | 19 → 0 | 5 → 0 | 4 → 0 | 26 → 0 | 0 → 0 | 3 → 0 | 0 → 0 | 0 → 0 |
| stairs with a step over 24 cm at the foot | 3 → 1 | 25 → 16 | 5 → 8 | 0 → 0 | 82 → 17 | 8 → 1 | 3 → 1 | 0 → 1 | 0 → 0 |
| feet over 2 cm off, of 2,000 places | 1911 → 0 | 1636 → 0 | 1766 → 0 | 1908 → 0 | 1305 → 0 | 1838 → 0 | 1813 → 0 | 1889 → 0 | 1586 → 0 |
| houses over 1.6 m under a street beside them | 1 → 2 | 12 → 7 | 2 → 16 | 2 → 0 | 2 → 6 | 0 → 1 | 0 → 1 | 0 → 0 | 0 → 0 |

"Before" is this branch's start, counted by the same tool (`BENCH_CITY_FAULTS=1`). Brief 502 counted the bone city's sunken houses another way and found 34; this tool found 6 of them just before they were given steps.

The orange earth was the city paving's `Bare` surface, drawn in the kit's flat earth colour on markets and open plots. Cities with worn ground no longer draw it.

## Cost

- Laying: 1.0 s (stilts) and 0.3 s (hulks) for the map, the loose bits and the street's edges, off the main thread, on this machine.
- Market of decks: 45,704 triangles near, no look that the hulls lack, so no more draws by material.
- Loose bits: 7,038 triangles at the worst sight, drawn within 18 m.
- The trodden map: 13 to 14 MB a city.
- **Over budget:** the fine ground is 379,872 triangles in the chalk city, 418,368 (cliffs), 486,176 (cone) and 264,576 (giant). Brief 495 allowed 250,000.

## Not right

- "No first step over 24 cm in every city" is not met: 45 stairs are left. Some in the cone and cliffs start over a drop of metres.
- The chalk city still has 239 m of street with ground through it and 3,087 m of bare sides.
- Sixteen cliff houses stand low under a gallery or street, against two before.
- The mushroom town's street still looks richer than ours, because its houses, lamps and people stand closer to it.
- Low sun shows fine stripes on the ground. The untouched grass has them too, so they look like the bench's one shadow map; a build has to confirm it.
- No mats, split logs or shells laid as a floor further up the stilts' hill; only the things along the streets.

## For the PC

Nothing here has run in Unity; all 68 assemblies compile. To check in a build: frame time in the cone and cliff cities, the hitch when paving's colliders are cooked, and the 1,857 small meshes of loose bits in the stilt town, raised one a frame. Every player in a game needs the same switches, because the flag changes the ground and where houses stand.

## Tests

New: `WornCityTests` (2,000 places in each of nine cities, and what the loose bits and the market's decks add), `WornStreetsTests`. The test's limits for stairs and low houses are today's counts, not nought.
Two tests fail on this branch's base as well and are left: `EveryStreetLiesLevelAcrossAndNoGroundStandsAboveOne` (chalk) and `FewStreetsSeeNoLandmarkAndTheOnesLaidStandClear` (cliffs). The other city, street, square and kit classes were run to the end and pass.
