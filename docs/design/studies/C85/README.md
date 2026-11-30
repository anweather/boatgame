# C85: a street across a hill lies level side to side, and the ground never cuts through it

The user, playing build -30f at Mawas (the bone city, seed 13): "I'm seeing a road that's kind of laid out on a hill that
doesn't really make any sense ... the road should run on flat ground when they're running horizontally"; "The textures
don't lay right in the streets the hills kinda cut through the grass".

**What was wrong:** the city's streets never shaped the island's ground. Play laid every street on the ground at each
corner of its strips (every 2 m along, every 1.5 m across), so a street along a hill tilted with the hill (up to 54
degrees on Mawas, 82 on Perinen), and between its corners the ground mesh (4 m triangles) rose through it wherever the
hill was convex: 9,673 points of Mawas's streets (read every 0.5 m), up to 0.42 m.

**What C85 does** (`IslandMaker/StreetBeds`, `CityPaving.Street` and `Side`; `IslandMaker/CLAUDE.md` has the detail):
each street on land gets a **street bed**. Its line's heights are smoothed along it first (a stair where the old grading
could not keep its grade becomes a steeper stretch), brought to the height of the streets it meets, and kept at the sea's
line where it or its ground stood at it. The plan's ground is cut down level across the street's width at its line's
height, banked 0.6 m a metre up into the hill (not by a plot's building), and never heaped. The ground's 4 m grid takes the
street's height at every grid point whose triangles reach under it (the lowest where several do, 5 cm under), so no
triangle stands above a street and the low side is raised under the street too. Play lays the street level across at its
line's height and carries each edge down into the ground (a low side in its kerb's stuff, the guide's low wall) where
the grid falls away from it.

## The numbers (`dotnet core/Islands/bin/Release/net8.0/islands.dll level`, the plan as play lays it on the ground as drawn)

| city | seed | the most side-to-side tilt of any street, before / after (deg) | ground above a street's surface, before / after (points of those read every 0.5 m) | the most it stood above, before / after (m) |
|---|---|---|---|---|
| Mawas | 13 | 54.4 / 0.0 | 9,673 / **3** of 637,854 | 0.42 / 0.03 |
| Perinen | 3 | 82.4 / 0.0 | 38,821 / **81** of 932,201 | 2.70 / 0.33 |
| Woval | 9 | 78.9 / 0.0 | 18,920 / **363** of 746,192 | 9.06 / 2.86 |
| Nelo | 15 | 53.9 / 0.0 | 25,684 / **0** of 647,763 | 0.77 / 0 |

- Mawas's tilt, before: the middle 0.9 degrees, the 95th in a hundred 16.8, 6,456 m of street over 2 degrees, 3,812 m
  over 5; after 0 everywhere. The worst before: Logo Lane at its end by the shore (54.4), Nililo Lane (34.3), Fatas
  Lane (33.2), Mora Lane (33.2).
- **Not 0 everywhere.** Every point left is on a street of the waterfront whose stretch on its quay fill keeps the plan's
  heights (the fill's top), so it is not smoothed: Mawas's 3 (3 cm) where Sudur Lane comes down onto its quay fill (the
  sudden flattening a 4 m grid triangle cannot follow); Perinen's 81 (up to 0.33 m) on Raripas Rib; Woval's 363 on eight
  of its ribs (Rir, Mok, Zene, Kerar, Nelor, Nel Rib, Peho Lane), which the plan runs off the city's 23.5 m terrace down to
  the quay's fill in one or two pieces, 1 in 0.1 to 1 in 1.3: a cliff in the plan. `StreetBedsCityTests` holds every
  other point at 0.
- The cut and fill against the ground as drawn before: Mawas at most 3.8 m cut and 3.8 m fill at a street's edge;
  Nelo 7.4 and 6.3; Perinen 18.5 and 13.2; Woval 25.0 and 23.2 (its terrace's ribs).
- Streets moved to meet those they meet: Mawas 190 (at most 2.95 m), Perinen 433, Woval 234, Nelo 243.

**Where a street's edge stands over its ground** (an edge point on no other street more than 0.3 m over the ground as
drawn; play draws its side down to the ground there): Mawas 3 m before (draped), about 10,200 m after (of about 27 km of
edges), over 1 m at 1,661 points (about 800 m), the most 4.5 m; Perinen about 28,100 m (25 m at most), Woval 13,600 (25
m), Nelo 16,500 (9.7 m). Two causes: the plan's ground is never heaped, so on a street's low side the grid falls from
the street's edge to the ground as it lay; and where an upper terrace and a lower street lie within a cell or so of each
other, a grid point between them must take the lower street's height or the ground would stand above it.

## The pictures (from the core, the plan as play lays it on the ground as drawn; not a build)

- `bone-seed13-above-before-after.png`: 120 m round the most tilted point before (Logo Lane's end on the shore bank),
  from above: the ground shaded by its height with a line every metre, the streets coloured by their tilt (green level,
  yellow 4 degrees, red 8 or more), magenta where the ground stands above a street, cyan an edge over its ground. Before
  left, after right.
- `bone-seed13-section-before-after.png`: a section across Logo Lane there, 60 m wide at ten pixels a metre, the ground
  brown, the street's surface grey: before (top) it lies on the hillside at 54 degrees; after (bottom) a level shelf cut
  into the hill with the bank above it.
- `bone-seed13-at406_-240-above-before-after.png` and `-section-`: Mawas's eastern streets on the hill (Kaliduth Street,
  the street the ground rose through most before, 625 points): before red and magenta along the wide street across the
  slope; after level, the low sides cyan along the upper terraces' edges.
- The same two for Perinen (`bone-seed3-`), Woval (`bone-seed9-`) and Nelo (`bone-seed15-`), each at its most tilted
  point before.
- Not taken: the build's pictures (`unity/Builds/pictures/C85/`), for the PC.

## What is not known

- How the level streets, the banks and the sides look in play: `CityPaving` compiles against the core here (with a
  stand-in for `CityBlocks`) and its own paving on Mawas puts 0 corners of the paved, smooth and worn surfaces under the
  ground; the sides' faces are wound outward by the same rule as the strips' (not seen).
- The grass: `CityBare` keeps it 4.5 m off every street; a bed's banks farther out are the island's own ground and grow
  as it does (marking them made ground put a coastal tower's foot on "road"); not seen.
- Rik (bone, world 1's third city): an oil seller's plot stands 1.5 m from Tan Spine, which the plan graded 6 m under
  the terrace the plot is on; cut level into the hill, the spine leaves a 6 m face at the plot's front, and
  `CityPlanTests.NoPlotInTheSeaOnACliffOrAcrossAStreet` fails there (below, the report).
