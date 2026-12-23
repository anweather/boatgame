# Villages laid by rules: the sheets

## The fishing quarter's worn ways (#1616)

`dotnet run --project core/Islands -c Release -- village-ways <folder>`. Left, a walker who minds a slope of 1 in 8 (what
the quarter is laid with); right, 1 in 4. White marks are flights of steps. The houses, road and front row are as they were.

![From above](quarter-ways-above.png)

![At eye height: up the busiest mouth, then the old lane-up and terrace-down views](quarter-ways-eyes.png)

| | 1 in 8 | 1 in 4 |
|---|---|---|
| hill doors joined to the road | 52 of 52 | 52 of 52 |
| the walk, against the straight line | 1.53 times | 1.33 times |
| mouths, by the doors each takes | 17, 16, 5, 4, 2, 2, 2, 1, 1, 1, 1 | 18, 16, 5, 4, 3, 2, 1, 1, 1, 1 |
| flights of steps | 29 | 34 |

The curator picks: `FishingQuarter.EasyGrade`, and the quarter's kept prints retaken if it changes. The trial had three
busy mouths and no fences in the way; the quarter's front fences leave two broad gaps, so two mouths take most doors.
The pictures are the core's: flat colours, no grass, no path kit.

## The fjord villages laid by rules (#1595, #1596)

`dotnet run --project core/Islands -c Release -- village-laid <folder> [quick]`. Top row: the village made by hand, the one
laid by rules on the same ground, the one laid on fjord island 1's second inlet; below, islands 2 and 3. Red are cottages,
yellow better houses, blue boat sheds, cyan the fish store, dark brown the smokehouse, purple the byre and hay barns,
orange stores and lean-tos; white bars fish racks, black net racks, plum the gut heap; pink a pad cut or filled past half
a metre; yellow rings gates; the red ring the landing; dots the cover on ground nobody can reach.

![From above](villages-above.png)

![At eye height, a village a row in the same order: from the water, among the homes, a better house](villages-eyes.png)

| | by hand | test ground | island 1 | island 2 | island 3 |
|---|---|---|---|---|---|
| doors reached from the landing | - | 24 of 24 | 24 of 24 | 24 of 24 | 29 of 29 |
| homes | 18 | 14 | 14 | 14 | 19 |
| pads | 45 | 41 | 41 | 41 | 46 |
| deepest cut / fill, m | 2.46 / 2.47 | 2.19 / 2.20 | 1.90 / 1.83 | 0.23 / 0.63 | 0.24 / 0.49 |
| the steepest way | - | 1 in 3.3 | 1 in 3.5 | 1 in 4.7 | 1 in 5.3 |
| a home's farthest nearest home, m | - | 27.2 | 26.0 | 26.1 | 27.9 |
| gates; ways through a wall | - | 28; 0 | 29; 0 | 31; 0 | 34; 0 |
| left out | - | nothing | nothing | nothing | the gut heap: no shore near is downwind of the homes |

The jagged feet under some buildings are this drawing's half-metre ground, not the plan's.
