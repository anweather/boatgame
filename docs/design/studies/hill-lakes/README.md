# Hill lakes and springs on the island maker's islands (#1593): the sheet

`sheet.png`, made by `dotnet run --project core/Islands -c Release -- water <folder>`: the ten islands of
[#1119](../../../research/experiments/1119-hill-lakes/README.md) (the top two rows) and the ten of
[#1316](../../../research/experiments/1316-springs-by-the-rock/README.md) (the bottom two), each settled as the game settles
it, seen from above, each drawn to fill its square. Lakes are blue, their lips red, rivers and streams light blue, the spring
cyan, sites grey rings, ways brown.

| island (row, place) | its hill lakes: m2, deepest m, m up |
|---|---|
| jungle Mesa 141 m (1, 2) | 3,432, 3.7, 101; 2,836, 1.9, 100 |
| palms Crescent 413 m (2, 1) | 4,012, 2.6, 51; 2,476, 3.0, 50 |
| jungle Mesa 219 m (2, 2) | 6,636, 3.1, 86; 2,804, 4.2, 85; 3,720, 2.2, 38 |
| jungle Mesa 323 m (3, 1) | 8,608, 6.7, 148; 5,300, 4.0, 148; 4,420, 3.2, 69; 4,092, 3.5, 68; 5,332, 3.1, 67 |
| jungle Mesa 295 m (4, 4) | 6,960, 4.9, 149; 8,960, 5.2, 149; 5,956, 6.8, 149; 3,400, 2.6, 67; 4,404, 2.4, 66 |
| pines Ridge 159 m (4, 5) | 10,096, 13.4, 20 |

The first three islands are the trial's, with its seven lakes. The trial read them on 8 m cells (2,197 to 6,526 m2, 1.7 to
3.4 m deep); here each is read again at 2 m, so its edge is true, and comes out a little larger and deeper.

To judge: whether a lake on a mesa's very top reads as odd (#1119 asked), and whether five lakes on one mesa are too many.
The most an island may have is `HillWater.MostLakes`.

## The view test the lakes tipped, mended in the stack

`ViewsTests.EveryIslandKeepsTheViewRules` (long) allows 4 of its 44 islands to have no lookout showing something out of
reach, and with the lakes it found 5. The island that tipped it, a glowmoss dome, had been given a ring of stones to look at
from its summit, but a way passed inside the 19 m at which a ring that size counts as reached: the search for something out
of reach asked only for 8 m (`Views.OutOfReach`), whatever the thing's size. It now asks by the rule's own distance
(`Views.Walked`), and the test finds 3 of 44 on its seed. On seeds 4, 5 and 6 of the same islands the count stays 5, 3 and
8, so on seeds the test does not read more than a tenth can still lack one. No kept print of seeds 1 to 20 moved.
