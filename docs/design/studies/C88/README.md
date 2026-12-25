# C88 and C89: Woval's ribs end at the terrace's edge; plots stand on level ground after the street beds

C85 cut every city street level into its hill (`docs/design/studies/C85/`). It left two things:

- **C89:** a plot whose street was cut deep into the hill stood on the top of a cut face, its door over a drop to the
  street (Rik's oil seller on Tan Spine, 6 m). `CityPlanTests.NoPlotInTheSeaOnACliffOrAcrossAStreet` stopped at the
  first one; the bone cities held 95 of them (below).
- **C88:** Woval's waterfront ribs ran off the city's 23.5 m terrace to the quay at 1.5 m in one or two pieces, 1 in 0.1
  to 1 in 1.3: a cliff in the plan, and 363 points of the ground as drawn above them.

## What was done

- **A plot set down to its street (C89):** last in the city's laying, a plot left on a cliff by a bed's cut gets a
  **plot bed**: the ground under its building and 2.5 m round it cut level at its street's height before its door, banked
  0.6 m a metre up into the hill behind, never into another plot's room, in up to four rounds (a cut leaves a neighbour on
  a face, which is set down in turn). A plot its street stands above, or more than 8 m under, is taken off (a house as a
  cliff took one before C85, an open plot built on again in its place).
- **A rib ended at the terrace's edge (C88):** a street whose waterfront end drops steeper than the guide's vertebra stair
  (1 in 1.8), with no more than 16 m of it past the drop, ends at the top of the drop; its waterfront pieces past it are
  taken off and its corner sign moved to its new end, and the plan holds a **terrace stair** from its new end down to the
  foot of the drop. Play does not lay the stair yet: the player sees the rib end at the terrace's edge with its low side
  wall, and the quay below reached by the quay's own streets.

## The numbers (`dotnet core/Islands/bin/Release/net8.0/islands.dll level <seed:which>`)

Plots on a cliff (any point of a building, read as `CityPlanTests` does), at C85's tip and after:

| city | seed | on a cliff at C85 | after | set down | taken off | terrace stairs |
|---|---|---|---|---|---|---|
| Rik | 1 (3rd) | 33 | 0 | 32 | 4 | 1 |
| Mawas | 13 | 7 | 0 | 8 | 0 | 0 |
| Perinen | 3 | 18 | 0 | 14 | 4 | 2 |
| Woval | 9 | 11 | 0 | 10 | 2 | 8 |
| Nelo | 15 | 26 | 0 | 24 | 5 | 0 |

Ground as drawn above a street (points of those read every 0.5 m), at C85's tip and after: Woval 363 to 44 (the most
2.86 m to 0.48 m), Perinen 81 to 0, Rik 54 to 33, Mawas 3 to 3, Nelo 0 to 0.

Woval's steepest climb along any street (pieces of a metre or more), at C85's tip: Zene Rib 1 in 0.14 off the terrace
(then Suli, Nelor, Mok, Nel, Perakil and Rir Ribs, all 1 in 0.3 or steeper, all off the terrace); after: Peho Lane 1 in
0.37 (the island's own path, as the island laid it), then Rath Rib 1 in 0.63 (a stepped climb inland the plan graded
before C85).

**Not 0 on Woval:** 30 points (0.24 m at most) on Kerar Rib, whose foot comes down to an embankment and doubles back on
itself (its first piece, 9.9 m, runs back along its own edge from the embankment), and 14 (0.48 m) on Peho Lane's end,
the island's own path with 20 steps, which the beds keep as the island laid it.

## The pictures (from the core, not a build)

Each file shows, left, the plan before C85 and, right, the plan as laid then (`-at-c85`) or now (`-at-c88`), from above,
120 m across, streets coloured by their tilt, magenta where the ground stands above a street, cyan a street's edge over
its ground; the `section` files a section across the most tilted street near there.

- `woval-at-150_160-*`: Rir and Mok Ribs at the terrace's edge over the quay (west of the market).
- `woval-at201_11-*`: Zene, Suli, Nelor and Nel Ribs (east).

Not taken: the build's picture from 30 m up (`unity/Builds/pictures/C88/`), for the PC.
