# C84: the city's streets from above

The user, playing Mawas (the bone city, seed 13) on 2026-11-29: "the streets are too wide and they cross in weird ways
... fly up above it ... 100 feet above it ... the roads just all kind of overlap and clip and they're too wide ... my
biggest problem with the city is just the way the roads in the streets are laid out". The road outside the walls, each
house with its own path up to it, looked good and is kept.

Mended in the city's plan, in the core (`unity/Assets/Boat/Scripts/IslandMaker/CityJoins.cs`, run by `CityLayouts.Lay`
once the streets are named), and measured by `CityStreetSurface.cs` beside it: each street drawn as play draws it (a
ribbon as wide as its way, its sides square to its line every 2 m, `CityPaving`'s triangles) on a 0.5 m grid.

```sh
dotnet run --project core/Islands -c Release -- above [seed:which ...] [--png <folder> <tag>] [--at x,y ...]
```

(`core/Islands/AboveTool.cs`; by default the four bone cities of `CityShoreTests`; `--at` draws a close view 120 m
across round a place given from the market and names the streets ending there.) `before.txt` and `after.txt` are its
output for the four cities. Before is this branch with the mend's one call taken out (and without the demoted major's
width, below), which is the plan of `integrate/core-waiting-2026-11-29`.

## The pictures

From above at 0.5 m a pixel (the whole plan) and 8 a metre (the close views, 120 m across, as from about 30 m up: the
middle of the built ground, the market, the wall's first gate, or the quay where there is no wall). Streets by rank:
major roads the palest, minor streets grey, lanes brown; two streets' surfaces on one another red; the market's square
and the small squares where streets meet pale blue; plots brown-red. Before, a sliver is ringed yellow and a gap
magenta.

- `mawas-before.png`, `mawas-after.png`: the whole plan.
- `mawas-middle-before-after.png`, `mawas-market-before-after.png`, `mawas-gate-before-after.png`: the three places.
- `perinen-*`, `woval-*`, `nelo-*`: the other three bone cities (seeds 3, 9, 15), whole and their middle.

## What I saw before, by fault

- **Two streets' surfaces on one another** (red), four kinds of it:
  - A lane ending inside the street it meets, its end poking across that street (a red triangle at nearly every T).
  - Two streets crossing as two ribbons laid over each other (a red diamond at every crossing: Mawas had 40).
  - Two major roads laid inside each other near the quay and the market: the spine on Hata Road (259 m2), Vira Street
    on Mos Street (137), Saval Street on Vira Street (64), Riwalith on Zerar (59); Saval Street, the main street from
    the quay, ran inside Keri Street for over 200 m.
  - A lane laid along a rib street, inside it or a metre or two beside it: Mawas's Zen Rib on Rikik Lane (151 m2),
    Rarath Rib on Kek Lane (108). In Perinen (seed 3) every rib had back lanes laid over it, many times over: 1,506
    lanes, 82 km of lane, 41,395 m2 of street on street, 45,708 places where two of them crossed.
- **Slivers:** a lane meeting a street at 2 to 30 degrees, leaving a long thin wedge of ground between them, or two
  streets crossing at a slant (Mawas 70 under 60 degrees).
- **Gaps:** a street ending one to ten metres short of the street it was meant to join, bare ground between (Mawas 66):
  the dead-end joins (`JoinEnds`) and the rib ends stopped where their line did, not at the other's edge.
- **Wider than its rank:** Perinen's Tolonos Spine, a major road the plan demoted to a minor street when it could not
  join it to the other majors (`JoinMajors`), kept its 12 m.

## What the plan does now (`CityJoins.Mend`)

1. A street of lower rank (or the shorter, of one rank, by its length before any of this) is taken off where it runs
   inside another or within 3 m of its edge at under 45 degrees, away from the other's ends; its pieces of 12 m or more
   are kept (a later piece names no sign of its own), and its plots keep the street they were laid along. Two major
   roads alongside each other are left to `CityMajors.Apart` (C47), as before.
2. A street that crosses another is cut in two there, each half ending on the other's edge, so the crossing is the
   other street's surface alone (the lower rank cut; a street cut into the ground, the main street from the landing, or
   the island's own path is never moved). Two major roads crossing keep their lines and get a small square.
3. Each end on another street, or up to 10 m short of it, is laid again to end on that street's edge, square to it: a
   short stub square to it where it meets within 30 degrees of square, else straight across from where it stands clear;
   two streets meeting end to end, with no third street between them, end on one mitred line. A major road's end joins
   a major road within reach before any lane, and a street never moves a more important one. The ends are mended in
   passes until none moves (at most 4). A new point's height is the street's own graded height where it stays on its
   old line, else held to its rank's grade from the point before.
4. A new line keeps 0.5 m off every plot and stays above the sea; where none does, and over anything the measure still
   finds (a sliver, a crossing, a gap, street on street), a small square is laid, a disc of the streets' own surface
   (`CityArea` of kind `joint`, or `lane joint` where two lanes meet; play draws it, `CityPaving.Joint`).
5. A quay landing left off its street is moved onto the nearest street within 15 m, still 70 m from the quay and the
   others.
6. A major road demoted to a minor street takes the minor street's width (`CityLayouts.JoinMajors`).

The plan is the same on every machine: the mend is plain arithmetic in a fixed order on the plan's own lists.

## The numbers (outside the market's square; the island's own paths apart)

| city | street on street (m2) | slivers | gaps | streets | metres | small squares |
|---|---|---|---|---|---|---|
| Mawas (13) before | 3,337 | 70 | 66 | 223 | 12,930 | 0 |
| Mawas (13) after | 0 | 0 | 0 | 223 | 12,099 | 59 |
| Perinen (3) before | 41,395 | 43,689 | 132 | 1,577 | 94,857 | 0 |
| Perinen (3) after | 0 | 0 | 0 | 454 | 17,809 | 84 |
| Woval (9) before | 3,172 | 20 | 48 | 254 | 13,891 | 0 |
| Woval (9) after | 0 | 0 | 0 | 283 | 13,099 | 62 |
| Nelo (15) before | 17,270 | 312 | 53 | 316 | 20,879 | 0 |
| Nelo (15) after | 0 | 0 | 0 | 283 | 12,478 | 102 |

The island's own paths on one another, kept as they are: Mawas 12 m2 before, 9 after; Perinen 23, 12; Woval 168, 131;
Nelo 8, 8. Rik (seed 1, the bone city near the start) after: 0, 0, 0, 70 small squares. Every city's streets are one
network still (`streets`: 0 pieces apart in all five; Mawas's middle walk between two doors 1.26 times the line).

Mawas's mend: 40 streets taken off where they ran inside another (627 m), 22 crossings cut in two, 245 ends squared by a
stub, 59 laid across square, 46 ends mitred, 377 square already, 17 left as they were (each under a small square), the
ends in 4 passes (359, 16, 6 and 3 laid again). Of its 59 small squares, 34 cover a patch of street on street where
three streets meet (13 of them under 2 m2, the largest 20 m2), 4 a crossing (the spine over Hata Road, 13.5 m across in
radius, and three lane crossings), 13 an end with no room to mend (a plot or the water in the way 3, no room to mitre
two ends 4, no square way at all 6), 6 an end left short and 2 a slanted meeting.

## The widths by rank, against the guide

The guide (`docs/design/cities/bone/plan.md`, `README.md`): major roads 12 m, minor streets 8 m, lanes 4 m. Laid is each
rank's widest street; seen is the street surface across a street's middle at every point outside the market, other
streets' surfaces counted (so a crossing or a street on another reads wider).

| city | rank | laid before | laid after | seen, the middle, before | after | seen, 95th in a hundred, before | after |
|---|---|---|---|---|---|---|---|
| Mawas | major | 12.0 | 12.0 | 11.8 | 11.8 | 41.8 | 41.8 |
| Mawas | minor | 8.0 | 8.0 | 7.8 | 7.8 | 38.0 | 38.0 |
| Mawas | lane | 4.0 | 4.0 | 3.8 | 3.8 | 46.0 | 17.5 |
| Perinen | major | 12.0 | 12.0 | 13.0 | 12.0 | 58.0 | 56.0 |
| Perinen | minor | 12.0 | 8.0 | 8.3 | 7.8 | 37.0 | 30.3 |
| Perinen | lane | 4.0 | 4.0 | 8.5 | 3.8 | 39.3 | 21.8 |
| Woval | major | 12.0 | 12.0 | 11.8 | 12.0 | 41.8 | 63.5 |
| Woval | minor | 8.0 | 8.0 | 7.8 | 7.8 | 31.5 | 29.8 |
| Woval | lane | 4.0 | 4.0 | 3.8 | 3.8 | 64.0 | 9.3 |
| Nelo | major | 12.0 | 12.0 | 14.8 | 12.0 | 58.5 | 60.3 |
| Nelo | minor | 8.0 | 8.0 | 9.3 | 7.8 | 38.5 | 29.5 |
| Nelo | lane | 4.0 | 4.0 | 9.3 | 3.8 | 50.3 | 16.0 |

(0.2 m under the laid width is the grid's half cell.) Every street is now as wide as its rank (`CityJoinsTests`). In
Perinen and Nelo the streets read twice their width before because two lay on each other; in Mawas the middle of every
rank already read as the guide's width, so what the user sees as too wide there is the guide's own 12 m and 8 m (a
question for the user, below). The 95th in a hundred is the width where streets meet, where a crossing street is read
along its length; Woval's major roads read wider there after (41.8 to 63.5 m), not looked into.

## Left

- The market's square: the streets end inside its circle as before, and play paves only round the market's building;
  the circle is counted as one surface (`CityStreetSurface`), as the plan says it is.
- Streets on slopes (C85).
- The question for the user: the guide's widths are 12 m for a major road, 8 m for a minor street and 4 m for a lane, and
  Mawas's streets are now laid at exactly those; if they still read too wide from 30 m up, the guide's widths are the
  thing to change (for example 8, 6 and 3 m), which moves every plot in every city.
- Not seen in a build: no Unity here. Play draws the small squares (`CityPaving.Joint`: its new lines compile against the
  core; the file's two older lines naming play's buildings cannot there), but no picture from a build was taken: `unity/Builds/pictures/C84/` is still to be made on the PC.
