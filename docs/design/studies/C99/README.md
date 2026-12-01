# C99: Mawas's west row stays outside the wall as a suburb

The user, 2026-12-01, seeing the first pictures (C99's first report): "Mawas's west row STAYS OUTSIDE the wall as a suburb
and keeps its play green; no walled corridor." The trial that ran the wall out to the row (`task/C99-mawas-west-row`) is
dropped.

At the 8/6/3 m streets (C94) Mawas's west row (on both sides of a lane from about (-580, 0) to (-571, -186), its play
green at (-564, -127)) lies 190 to 230 m from the wall, a patch of built ground under the wall's `AreaShare`, so no wall
goes round it and it was neither inside nor outlying. `OffTheWall` then laid its homes again inside and took its green
off. Now `CityWalls.Suburbs` (first in `OffTheWall`) counts such a group as outlying: every plot outside the wall, more
than its room and `BeyondReach` off its line, in a group (within `Close`, 30 m, of each other) of four homes or more,
and every area within `Close` of one; its open plots are taken off as before. Last in the plan (`NoFrontWhollyOpen`), a
street front left with open plots and no building gets one built on again inside the wall, or loses its open plots
outside it (Mawas's Manor Lane: one built on again).

| Mawas, seed 13 (`core/Islands open 13:bone`, `walls 13:bone`) | before | after |
|---|---|---|
| play greens | 5 | 6 (the row's, 29.6 x 14 m, 4 plots) |
| homes (wanted 295) | 295 | 296 |
| house plots laid, open plots | 353, 42 | 380, 64 |
| homes outside the wall (plots, areas) | 7 (8, 0) | 30 (31, 2) |
| the wall: m, runs, gates, watchtowers | 1,409, 1, 1, 5 | 1,409, 1, 1, 5 |
| walks between doors within 1.5 of the line (600 pairs) | 90% | 81% |

The row's homes stand where the plan laid them, outside, and their green is kept; the open plots inside that were built on
for them are left open again. Walks from the row to the rest of the city are longer (81% of 600 pairs of doors within 1.5
of the straight line, 90% before). The wall itself is the same. The crowd's test held a number that moved: the great
building's company at 21:00 is 8 (11 before), the walks from the row longer (`CrowdTests`, restated with its cause).

Picture (the core's plan from above, the west side, before and after): `mawas-west.png`.
- Other bone cities: Rik (1), Nelo (15), Tal (18), the second Mawas (22) and Zel (26) lay the same wall and the same homes outside before and after (`walls`, every column but its time).
