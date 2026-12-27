# Home from afar (457)

Drawn with no Unity by the ashore bench and the sea bench, on the game's own shaders. In 1 and 3, left to right: the island itself, its far shape before, its far shape now.

**1. The far shape of home did not look like home.** Neither picture of 455 was right. Its "island itself" was drawn from 2 to 2.2 km off the *dock*, 3.1 km from the island's middle. The game measures
the hand-over (2 to 2.5 km) from the middle, and draws home's hill trees to 2,600 m from the eye (`IslandPlantShapes.LevelsOf`, `Wood.far`; `PlantSquares.Look`): the bench had lost the forest, the game has it.
From a true 2.2 km the island is an open wood, pale and dark crowns apart from each other over dark ground. The far shape drew the same trees as one closed canopy, on greens of its own, lit as one lump, with no light through leaf and grass:
by a low sun the near slope glowed and the far one was nearly black. Now each of its points has the near ground's own colour, the trees that stand there in their own colour and only as thick as they hide the slope, each lit in its own way, and the fall.

![](1-home-near-before-after.jpg)
![](2-home-at-noon-full-size.jpg)

How far apart the island and its far shape are at 2.2 km, in 21 patches of the slope (CIE Lab, mean and worst; about 2 is just seen side by side), and the outline in dots of a 1440-row screen, on average:

| | noon, east | noon, west | sun behind it | sun on it | shut sky, east | shut sky, west | outline |
|---|---|---|---|---|---|---|---|
| before | 9.1, 15.9 | 6.8, 13.2 | 21.3, 25.7 | 8.6, 13.6 | 7.8, 14.2 | 5.8, 11.5 | 1.6 to 1.9 |
| now | 3.1, 6.8 | 2.2, 9.2 | 3.2, 7.2 | 2.3, 4.7 | 2.4, 5.8 | 1.5, 7.6 | 0.9 to 1.0 |

The same 170,272 triangles; 273 sums a pixel for 264, no texture read; some more work at its 85,908 points, and 24 bytes each. Making it takes a worker 0.8 s for 0.4, once.
`node tools/ashore-bench/far-near.mjs <folder>` draws and measures this again in a minute and a half and fails when the two part.

**Another high island** (a jungle peak of 255 m, seed 1, 537591808). By noon the step is small (7 apart). Before a low sun it was as large as home's: 26 apart, now 5, by the same mend (its grass lets the sun through).
With the sun on it, 18 before and 17 now: its cliffs are paler near by, and its trees on the near shore are not on its far shape. That is not mended.

![](3-another-high-island.jpg)

**2. The grid of light on the shallow bed.** The game draws it too, not only the bench: the sun's nets (`BeachNets` in `BeachBed.hlsl`) are one tile repeated every 0.95 m, 1.43 m in deeper water. With the eye from 6 to 18 m over the sea they now
give way to soft, uneven light of the same mean. From eye height not one dot of the picture differs. The ground's pass: 3,628 sums a dot from 40 m up for 3,884; 3,565 for 3,608 from 12 m; 3,348 for 3,351 at eye height. Before, after, from 40 m, 15 m and 1.7 m:

![](4-the-light-on-the-shallow-bed.jpg)

**What is left.** The flame tree in the village, a red dot by day, is not on the far shape. The single trees are not either: the far slope is smooth where the near one is speckled. The grass is coloured for a fair breeze: in a gale the near slope is paler.
Between 2.3 and 2.5 km the game lets go the trees of home's far half while the far shape is still fading in over them. From 12 m up and more, no moving nets of light are seen on the bed. The largest made islands could not be drawn by the bench.

**Where to look first in Unity.** Sail from 3 km to 1.8 km of home's middle, from the village's side, by noon and an hour before sunset with the sun behind the island: nothing should change but single trees coming out. Then climb or fly from the
beach to 40 m over the shallows and watch the nets fade between 6 and 18 m.
