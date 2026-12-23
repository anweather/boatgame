# The island the old song leads to (S05, #1625): seeds 1 to 60

Found by `NewHome.Of` (`unity/Assets/Boat/Scripts/IslandMaker/NewHome.cs`), printed by
`dotnet run --project core/Islands -c Release -- new-home 1 60`; the sheet, `new-homes.png`, by `new-home 1 3 <folder>`:
home and the new homes of seeds 1, 2 and 3 from above at one scale, and each from the sea 2 km off its shore.

- Every world has one, with fresh water, a landing, an anchorage (the longest row in is 178 m) and room for the village
  and as much again.
- **54 of 60 pass every rule but the one on sight.** Four have a hunter bigger than a fox, two lie a little over 60 km off.
- **Out of sight of everyone: 1 of 60.** 59 are in sight of at least a hermit's hut, 45 of a farm, a village or a city. On
  seed 1, of the 220 islands 18 to 62 km from home, 17 are out of sight of every farm, village and city and 6 of every
  hermit: a hill 25 m high shows over the sea for 14 km, and there is nearly always someone nearer. So this rule gives way
  first, and nobody names the island instead (`Untold`).
- The finding takes 6 to 17 s a world alone on one core (4 to 61 s with four worlds at once), once a world.
- Most are low, gentle islands (seed 2's is 27 m high) beside a home that stands 290 m. The commonest kinds: green downs 22,
  palm isles 14, mangrove mazes 9.

| seed | km | biome | warmth | land (ha) | highest (m) | water from the fire | landing | row in | the village's ground | as much again | gave way |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 52.0 | Palm isle | 0.94 | 76.8 | 72 | a stream 433 m | 36 | 144 m | 1.00, 8.4 m up | 1.00 | in sight of a hermit's hut |
| 2 | 36.7 | Palm isle | 0.86 | 51.9 | 27 | a stream 380 m | 0 | 144 m | 1.00, 7.4 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 3 | 44.7 | Palm isle | 0.87 | 75.2 | 41 | a stream 317 m | 0 | 144 m | 1.00, 6.4 m up | 1.00 | in sight of a hermit's hut; a hunter bigger than a fox |
| 4 | 36.0 | Thorn scrub | 0.95 | 187.2 | 41 | a fresh spring 661 m | 213 | 100 m | 1.00, 4.5 m up | 1.00 | in sight of a hermit's hut |
| 5 | 36.9 | Green downs | 0.62 | 28.3 | 25 | a waterfall pool 139 m | 339 | 104 m | 1.00, 10.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 6 | 26.3 | Green downs | 0.82 | 18.5 | 18 | a waterfall pool 171 m | 27 | 68 m | 1.00, 7.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 7 | 47.1 | Mangrove maze | 0.94 | 72.4 | 9 | a waterfall pool 1083 m | 0 | 108 m | 1.00, 5.8 m up | 1.00 | in sight of a hermit's hut |
| 8 | 23.7 | Green downs | 0.75 | 12.1 | 26 | a fresh spring 70 m | 21 | 100 m | 0.75, 16.5 m up | 0.88 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 9 | 39.0 | Green downs | 0.83 | 12.5 | 18 | a waterfall pool 211 m | 114 | 94 m | 1.00, 10.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 10 | 29.3 | Mangrove maze | 0.84 | 17.2 | 3 | a waterfall pool 186 m | 42 | 108 m | 1.00, 3.4 m up | 1.00 | in sight of a hermit's hut |
| 11 | 49.1 | Thorn scrub | 0.96 | 20.6 | 32 | a fresh spring 161 m | 315 | 128 m | 0.99, 12.9 m up | 1.00 | in sight of a hermit's hut |
| 12 | 32.5 | Palm isle | 0.88 | 48.0 | 37 | a stream 158 m | 252 | 178 m | 1.00, 10.4 m up | 1.00 | in sight of a hermit's hut |
| 13 | 29.9 | Bird mountain | 0.88 | 100.3 | 103 | a waterfall pool 123 m | 291 | 98 m | 0.98, 14.8 m up | 0.99 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 14 | 31.3 | Cloud jungle | 0.89 | 396.9 | 379 | a fresh spring 370 m | 300 | 94 m | 0.89, 13.4 m up | 0.98 | in sight of a hermit's hut; in sight of a farm, a village or a city; a hunter bigger than a fox |
| 15 | 21.1 | Green downs | 0.58 | 71.8 | 29 | a fresh spring 363 m | 45 | 90 m | 1.00, 15.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 16 | 29.1 | Green downs | 0.67 | 19.2 | 14 | a waterfall pool 314 m | 12 | 72 m | 1.00, 9.1 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 17 | 46.5 | Palm isle | 0.88 | 10.9 | 29 | a stream 18 m | 30 | 142 m | 0.97, 10.9 m up | 0.98 | in sight of a hermit's hut |
| 18 | 24.5 | Green downs | 0.65 | 25.3 | 23 | a waterfall pool 272 m | 0 | 138 m | 1.00, 14.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 19 | 32.3 | Green downs | 0.83 | 14.3 | 17 | a waterfall pool 229 m | 129 | 92 m | 1.00, 7.6 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 20 | 22.0 | Green downs | 0.90 | 51.4 | 30 | a fresh spring 323 m | 153 | 96 m | 0.99, 18.3 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 21 | 59.8 | Cloud jungle | 0.86 | 64.1 | 187 | a stream 334 m | 177 | 164 m | 0.89, 12.7 m up | 0.86 | in sight of a hermit's hut; in sight of a farm, a village or a city; a hunter bigger than a fox |
| 22 | 47.9 | Mangrove maze | 0.94 | 11.8 | 5 | a fresh spring 171 m | 63 | 124 m | 0.99, 4.6 m up | 1.00 | in sight of a hermit's hut |
| 23 | 57.6 | Mangrove maze | 0.84 | 67.2 | 6 | a fresh spring 596 m | 0 | 112 m | 1.00, 5.0 m up | 1.00 | in sight of a hermit's hut |
| 24 | 48.5 | Bird mountain | 0.86 | 30.0 | 49 | a fresh spring 220 m | 144 | 142 m | 0.96, 10.6 m up | 0.99 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 25 | 21.2 | Smoking cone | 0.71 | 163.9 | 271 | a waterfall pool 779 m | 108 | 114 m | 0.86, 11.0 m up | 0.95 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 26 | 25.5 | Palm isle | 0.84 | 24.8 | 32 | a stream 685 m | 45 | 114 m | 0.99, 13.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 27 | 50.4 | Bird mountain | 0.59 | 203.1 | 158 | a lake 251 m | 300 | 138 m | 0.97, 2.5 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city; a hunter bigger than a fox |
| 28 | 24.4 | Green downs | 0.71 | 36.1 | 22 | a fresh spring 92 m | 21 | 156 m | 1.00, 15.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 29 | 21.8 | Palm isle | 0.92 | 24.8 | 40 | a waterfall pool 181 m | 114 | 130 m | 1.00, 13.9 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 30 | 47.8 | Cloud jungle | 0.86 | 155.2 | 216 | a waterfall pool 961 m | 204 | 154 m | 0.79, 9.2 m up | 0.82 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 31 | 43.6 | Green downs | 0.67 | 22.1 | 16 | a fresh spring 217 m | 99 | 74 m | 1.00, 7.5 m up | 1.00 | in sight of a hermit's hut |
| 32 | 24.6 | Green downs | 0.82 | 27.7 | 33 | a fresh spring 178 m | 291 | 156 m | 1.00, 14.7 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 33 | 45.4 | Green downs | 0.91 | 58.5 | 33 | a waterfall pool 855 m | 180 | 100 m | 0.99, 16.4 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 34 | 57.7 | Palm isle | 0.81 | 26.9 | 26 | a fresh spring 97 m | 252 | 102 m | 1.00, 23.4 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 35 | 42.8 | Thorn scrub | 0.85 | 15.9 | 26 | a fresh spring 93 m | 162 | 96 m | 0.81, 11.5 m up | 1.00 | in sight of a hermit's hut |
| 36 | 35.1 | Green downs | 0.54 | 31.7 | 26 | a fresh spring 262 m | 345 | 78 m | 1.00, 19.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 37 | 32.4 | Green downs | 0.69 | 20.2 | 16 | a fresh spring 105 m | 0 | 138 m | 1.00, 9.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 38 | 20.9 | Wind moor | 0.56 | 21.8 | 63 | a fresh spring 248 m | 108 | 82 m | 0.99, 26.7 m up | 0.77 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 39 | 36.8 | Green downs | 0.78 | 45.4 | 38 | a fresh spring 209 m | 6 | 100 m | 1.00, 23.6 m up | 0.98 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 40 | 23.5 | Palm isle | 0.92 | 85.6 | 64 | a stream 322 m | 117 | 132 m | 1.00, 8.8 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 41 | 49.4 | Palm isle | 0.88 | 13.6 | 28 | a stream 6 m | 138 | 96 m | 1.00, 12.0 m up | 0.99 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 42 | 21.9 | Green downs | 0.85 | 40.3 | 33 | a fresh spring 370 m | 348 | 136 m | 1.00, 8.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 43 | 41.8 | Mangrove maze | 0.95 | 47.0 | 6 | a fresh spring 546 m | 0 | 106 m | 1.00, 5.4 m up | 1.00 | in sight of a hermit's hut |
| 44 | 32.5 | Green downs | 0.86 | 111.4 | 43 | a fresh spring 950 m | 252 | 106 m | 1.00, 24.8 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 45 | 40.5 | Mangrove maze | 0.91 | 189.6 | 12 | a fresh spring 923 m | 285 | 122 m | 1.00, 6.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 46 | 41.7 | Green downs | 0.73 | 52.8 | 26 | a fresh spring 620 m | 159 | 116 m | 1.00, 21.3 m up | 1.00 | none |
| 47 | 21.0 | Palm isle | 0.87 | 12.9 | 19 | a stream 27 m | 252 | 104 m | 0.99, 12.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 48 | 22.5 | Palm isle | 0.79 | 61.2 | 50 | a stream 271 m | 321 | 108 m | 1.00, 6.9 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 49 | 27.4 | Thorn scrub | 0.91 | 30.4 | 30 | a waterfall pool 89 m | 0 | 100 m | 1.00, 7.4 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 50 | 25.1 | Mangrove maze | 0.86 | 90.7 | 8 | a fresh spring 549 m | 0 | 98 m | 1.00, 5.6 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 51 | 21.4 | Green downs | 0.79 | 55.6 | 23 | a fresh spring 584 m | 0 | 120 m | 1.00, 12.3 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 52 | 9.5 | Palm isle | 0.82 | 106.2 | 43 | a stream 266 m | 342 | 108 m | 0.99, 7.7 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city; not 20 to 60 km from home |
| 53 | 63.6 | Mangrove maze | 0.91 | 23.4 | 6 | a fresh spring 95 m | 105 | 92 m | 1.00, 6.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city; not 20 to 60 km from home |
| 54 | 45.0 | Cloud jungle | 0.86 | 50.4 | 143 | a stream 287 m | 33 | 150 m | 0.85, 7.8 m up | 0.92 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 55 | 51.4 | Palm isle | 0.97 | 22.8 | 40 | a stream 134 m | 354 | 104 m | 0.99, 12.5 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 56 | 25.7 | Green downs | 0.79 | 62.4 | 19 | a waterfall pool 448 m | 0 | 134 m | 1.00, 5.2 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 57 | 24.2 | Smoking cone | 0.78 | 129.1 | 251 | a waterfall pool 814 m | 258 | 98 m | 0.86, 7.8 m up | 0.84 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 58 | 46.9 | Mangrove maze | 0.97 | 40.6 | 5 | a fresh spring 467 m | 0 | 112 m | 1.00, 4.6 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |
| 59 | 53.8 | Wind moor | 0.53 | 26.0 | 61 | a fresh spring 197 m | 69 | 100 m | 0.83, 10.8 m up | 0.97 | in sight of a hermit's hut |
| 60 | 25.9 | Green downs | 0.78 | 53.3 | 25 | a waterfall pool 659 m | 18 | 122 m | 1.00, 13.0 m up | 1.00 | in sight of a hermit's hut; in sight of a farm, a village or a city |

Too plain to end the story on, so three were shaped by hand for the user to choose from: `by-hand/README.md`.
