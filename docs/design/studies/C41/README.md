# No street washed by the sea (C41)

**Conclusion.** No great city's street, market or door now lies where a wave reaches. The sea runs up every studied
city's shore to 1.20 m (the game has no tide; this is the surf's highest run-up, and no studied city's shore is
sheltered behind a reef away from its channel), and the line the plan keeps clear is that and 0.3 m: 1.50 m, the quay's
own height. Before, 107 to 1,788 m of each city's streets lay under the reach (the bone city of seed 13, Mawas: 1,788 m
of its 13.6 km, Pel Street's 48 m among them, as the Mac saw in play); after, 0 m on all 32 cities on land of the four
seeds of each theme (the city of lashed hulks floats and has no reach). Nothing was moved: every low stretch could be
raised, so the streets, the plots, the joins and the walks between doors are the plans' own (C35's, C36's and C37's
tests pass unchanged).

## The rule, as built (`CityShore`, in `unity/Assets/Boat/Scripts/IslandMaker/CityShore.cs`)

- **The sea's reach** on a city's shore: the sea's still level (no tide, `Tide` 0) and the surf's run-up of the
  highest sea it takes, `Surf.RunUpPerHeight` 0.4 of `Surf.HighestSea` 4 m, at most `Surf.HighestRunUp` 1.2 m. The swell
  may come from any side (the wind wheels in a storm), so a shore's own facing gives it no shelter; a shore inside a
  reef has the lagoon's share (`ShoreField.LagoonShare` 0.2), fading back to the open sea's within `GapFade` 25 m of the
  channel the city dredged through the reef. The city's number is the most over its shore within 30 m of a street.
  `CityShoreTests.TheReachIsTheSurfsOwnRunUpAndTheReefsOwnShelter` reads those numbers from `Surf.cs` and
  `ShoreField.cs`, so the two cannot drift apart.
- **The line:** the reach and `Margin` 0.3 m. A street is measured as play paves it (`CityPaving`): every 2 m, the
  ground at its middle and both edges; a stretch is under the line where the least of the three is (2 cm allowed).
- **Raised, not moved:** every stretch under the line is lifted to the quay's height (`CityPlans.Freeboard`, 1.5 m over
  the sea), one sample (2 m) past its low ground each way, then ramped down at its own street's grade (a major road 1 in
  12, a minor street 1 in 8, a lane 1 in 5), so the grade test of every street holds. Each stretch is a `CityEdge` in
  `CityPlan.waterfront`: its kind, the street, where along it, its line and heights, its sea edge and its moorings.
  - an **embankment** (`Embankment`, in the island's `IslandShape.banks`, heaped earth under the street and 0.5 m beside it, its bank sloping to
    the sea at 0.67 and to the land at 1 in 4), where the water beside it is shallow;
  - a **quay**, walled (a face of 4 in 1) where water a boat floats in (`CityPlans.BerthDepth` 1.2 m) lies alongside on
    at least half its length, with a **mooring** every 12 m where it does;
  - a **boardwalk** on posts at the same height, where nothing may be heaped: the giant's back (nothing is cut into or
    heaped on it: its earthworks and banks stay none) and the stilt city's mud (its channels stay open to the tide). The ground is
    not raised; the street's way carries the deck's heights.
- **The market** under the line is raised the same way (a disc of fill, or a deck on the giant), and **every door**
  (`CityPlot.floor`) stands at the line or over any ground heaped against it.
- **The island's ground** carries the fills: `IslandShape.Height` applies the embankments after the rivers and before
  the ways (a street over a stream crosses on its fill, as over a culvert), and `GroundAt` reads a fill's top and banks
  above the sea as road, so a landing may run up onto it as onto the island's own cut ways.
- **What it costs:** `Banks` keeps an island's embankments over a grid of 16 m cells, so a height asks only the fill
  segments that can reach it, and none where the ground already stands over the quay's height. 71,289 heights over a
  city's box (`shore <seed:theme> --again`, the least of three): Mawas 63 ms with its 65 embankments against 50 ms
  without, the chalk city of seed 2 90 against 88, the cliff city of seed 1 81 against 69, the bone city of seed 9 69
  against 64, the white grid of seed 9 51 against 46 (a first try, a list of earthworks each walked whole, cost Mawas
  78 against 43).
- **Laid again, the same:** `CityLayouts.Lay` takes a former laying's fills off first (`CityShore.Undo`), so laying the
  plan twice on one island gives the same ground (`shore 13:bone --again`: the ground's sum 150,472.5 both times).

## The nine (one of each theme; the tool's studied seeds)

`dotnet run --project core/Islands -c Release -- shore all --before` and `-- shore all`. "Under the reach before" is the
plan with its raising taken off again (`--before`), measured by the same check; the doors before are from the plan as
laid before this change. A market cell is 2 m square.

| city | theme | the sea's reach m | under the reach before m | under the line before m | under the reach after m | under the line after m | made quay m | made embankment m | made boardwalk m | moorings | market's 2 m cells under the line, before / after | doors under the line, before / after | moved m | streets km |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (seed 1) | giant | 1.20 | 296 | 475 | 0 | 0 | 0 | 0 | 490 | 1 | 382 / 0 | 10 / 0 (10 raised) | 0 | 9.5 |
| Niras (seed 1) | cone | 1.20 | 569 | 629 | 0 | 0 | 6 | 497 | 0 | 1 | 0 / 0 | 5 / 0 (69 raised) | 0 | 9.6 |
| Rik (seed 1) | chalk | 1.20 | 190 | 226 | 0 | 0 | 10 | 208 | 0 | 3 | 0 / 0 | 0 / 0 (48 raised) | 0 | 17.2 |
| Magoth (seed 1) | hulks | afloat | - | - | - | - | - | - | - | - | - | - | - | 8.7 |
| Fan (seed 1) | cliff | 1.20 | 1420 | 2051 | 0 | 0 | 17 | 2000 | 0 | 2 | 556 / 0 | 1 / 0 (46 raised) | 0 | 15.0 |
| Nineduk (seed 9) | grid | 1.20 | 605 | 960 | 0 | 0 | 0 | 876 | 0 | 0 | 41 / 0 | 1 / 0 (94 raised) | 0 | 11.9 |
| Mawas (seed 13) | bone | 1.20 | 1788 | 2245 | 0 | 0 | 26 | 2062 | 0 | 3 | 506 / 0 | 15 / 0 (74 raised) | 0 | 13.6 |
| Kes (seed 5) | stilt | 1.20 | 386 | 644 | 0 | 0 | 0 | 0 | 680 | 1 | 0 / 0 | 6 / 0 (6 raised) | 0 | 12.3 |
| Vidukin (seed 4) | caps | 1.20 | 107 | 171 | 0 | 0 | 13 | 144 | 0 | 2 | 0 / 0 | 3 / 0 (80 raised) | 0 | 8.2 |

## All 36 (four seeds of each theme: `CityShoreTests.FourSeedsACity`)

| city | theme | the sea's reach m | under the reach before m | under the line before m | under the reach after m | under the line after m | made quay m | made embankment m | made boardwalk m | moorings | market's 2 m cells under the line, before / after | doors under the line, before / after | moved m | streets km |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (seed 1) | giant | 1.20 | 296 | 475 | 0 | 0 | 0 | 0 | 490 | 1 | 382 / 0 | 10 / 0 (10 raised) | 0 | 9.5 |
| Lori (seed 2) | giant | 1.20 | 1029 | 1112 | 0 | 0 | 0 | 0 | 1117 | 0 | 296 / 0 | 7 / 0 (7 raised) | 0 | 11.4 |
| Marith (seed 3) | giant | 1.20 | 903 | 1032 | 0 | 0 | 0 | 0 | 1036 | 1 | 0 / 0 | 3 / 0 (3 raised) | 0 | 9.5 |
| Sunosel (seed 4) | giant | 1.20 | 401 | 505 | 0 | 0 | 0 | 0 | 519 | 0 | 49 / 0 | 13 / 0 (13 raised) | 0 | 8.6 |
| Niras (seed 1) | cone | 1.20 | 569 | 629 | 0 | 0 | 6 | 497 | 0 | 1 | 0 / 0 | 5 / 0 (69 raised) | 0 | 9.6 |
| Kekil (seed 2) | cone | 1.20 | 259 | 334 | 0 | 0 | 0 | 256 | 0 | 0 | 0 / 0 | 1 / 0 (56 raised) | 0 | 3.4 |
| Petath (seed 3) | cone | 1.20 | 247 | 325 | 0 | 0 | 0 | 311 | 0 | 0 | 0 / 0 | 1 / 0 (42 raised) | 0 | 8.6 |
| Magoth (seed 4) | cone | 1.20 | 675 | 734 | 0 | 0 | 342 | 270 | 0 | 29 | 0 / 0 | 4 / 0 (6 raised) | 0 | 11.6 |
| Rik (seed 1) | chalk | 1.20 | 190 | 226 | 0 | 0 | 10 | 208 | 0 | 3 | 0 / 0 | 0 / 0 (48 raised) | 0 | 17.2 |
| Wolo (seed 2) | chalk | 1.20 | 1564 | 2353 | 0 | 0 | 0 | 2270 | 0 | 0 | 709 / 0 | 41 / 0 (70 raised) | 0 | 8.0 |
| Ran (seed 4) | chalk | 1.20 | 465 | 806 | 0 | 0 | 0 | 440 | 0 | 0 | 0 / 0 | 3 / 0 (23 raised) | 0 | 22.0 |
| Sagorith (seed 5) | chalk | 1.20 | 397 | 585 | 0 | 0 | 0 | 327 | 0 | 0 | 0 / 0 | 4 / 0 (38 raised) | 0 | 35.3 |
| Magoth (seed 1) | hulks | afloat | - | - | - | - | - | - | - | - | - | - | - | 8.7 |
| Motar (seed 2) | hulks | afloat | - | - | - | - | - | - | - | - | - | - | - | 15.0 |
| Topath (seed 5) | hulks | afloat | - | - | - | - | - | - | - | - | - | - | - | 13.4 |
| Mahogo (seed 6) | hulks | afloat | - | - | - | - | - | - | - | - | - | - | - | 15.8 |
| Fan (seed 1) | cliff | 1.20 | 1420 | 2051 | 0 | 0 | 17 | 2000 | 0 | 2 | 556 / 0 | 1 / 0 (46 raised) | 0 | 15.0 |
| Nelor (seed 2) | cliff | 1.20 | 1331 | 1563 | 0 | 0 | 10 | 1513 | 0 | 4 | 526 / 0 | 31 / 0 (69 raised) | 0 | 7.5 |
| Nir (seed 4) | cliff | 1.20 | 503 | 535 | 0 | 0 | 404 | 116 | 0 | 36 | 0 / 0 | 3 / 0 (30 raised) | 0 | 10.0 |
| Sun (seed 8) | cliff | 1.20 | 785 | 989 | 0 | 0 | 28 | 965 | 0 | 4 | 290 / 0 | 15 / 0 (49 raised) | 0 | 4.7 |
| Niri (seed 3) | grid | 1.20 | 479 | 653 | 0 | 0 | 72 | 549 | 0 | 11 | 0 / 0 | 1 / 0 (3 raised) | 0 | 10.9 |
| Magoth (seed 8) | grid | 1.20 | 620 | 808 | 0 | 0 | 41 | 602 | 0 | 6 | 0 / 0 | 1 / 0 (11 raised) | 0 | 13.6 |
| Nineduk (seed 9) | grid | 1.20 | 605 | 960 | 0 | 0 | 0 | 876 | 0 | 0 | 41 / 0 | 1 / 0 (94 raised) | 0 | 11.9 |
| Topath (seed 10) | grid | 1.20 | 1432 | 1725 | 0 | 0 | 0 | 1531 | 0 | 0 | 0 / 0 | 5 / 0 (21 raised) | 0 | 15.5 |
| Perinen (seed 3) | bone | 1.20 | 817 | 1589 | 0 | 0 | 9 | 1126 | 0 | 1 | 0 / 0 | 14 / 0 (94 raised) | 0 | 29.8 |
| Woval (seed 9) | bone | 1.20 | 1362 | 2241 | 0 | 0 | 53 | 2160 | 0 | 11 | 75 / 0 | 32 / 0 (72 raised) | 0 | 13.2 |
| Mawas (seed 13) | bone | 1.20 | 1788 | 2245 | 0 | 0 | 26 | 2062 | 0 | 3 | 506 / 0 | 15 / 0 (74 raised) | 0 | 13.6 |
| Nelo (seed 15) | bone | 1.20 | 1384 | 1915 | 0 | 0 | 0 | 1868 | 0 | 0 | 0 / 0 | 14 / 0 (37 raised) | 0 | 11.7 |
| Kath (seed 3) | caps | 1.20 | 147 | 199 | 0 | 0 | 9 | 133 | 0 | 1 | 0 / 0 | 1 / 0 (61 raised) | 0 | 14.4 |
| Vidukin (seed 4) | caps | 1.20 | 107 | 171 | 0 | 0 | 13 | 144 | 0 | 2 | 0 / 0 | 3 / 0 (80 raised) | 0 | 8.2 |
| Lolo (seed 6) | caps | 1.20 | 551 | 772 | 0 | 0 | 0 | 768 | 0 | 0 | 0 / 0 | 6 / 0 (91 raised) | 0 | 14.5 |
| Kath (seed 7) | caps | 1.20 | 528 | 734 | 0 | 0 | 7 | 655 | 0 | 1 | 0 / 0 | 12 / 0 (103 raised) | 0 | 13.8 |
| Kes (seed 5) | stilt | 1.20 | 386 | 644 | 0 | 0 | 0 | 0 | 680 | 1 | 0 / 0 | 6 / 0 (6 raised) | 0 | 12.3 |
| Sagok (seed 7) | stilt | 1.20 | 592 | 747 | 0 | 0 | 0 | 0 | 781 | 1 | 0 / 0 | 13 / 0 (13 raised) | 0 | 44.7 |
| Taho (seed 26) | stilt | 1.20 | 426 | 709 | 0 | 0 | 0 | 0 | 761 | 1 | 0 / 0 | 2 / 0 (2 raised) | 0 | 11.4 |
| Niras (seed 46) | stilt | 1.20 | 778 | 1055 | 0 | 0 | 0 | 0 | 1121 | 0 | 0 / 0 | 25 / 0 (25 raised) | 0 | 29.4 |

## The pictures (`shore <seed:theme> --png <folder> before|after`)

From above, north up, 1 m a pixel over the city and 60 m round it: the sea blue (darker deeper), land under the line
sand, land over it green to grey by height, the buildings brown, the streets dark grey; **under the line red**; raised
stretches **a quay cyan, an embankment green, a boardwalk orange**, the sea's edge white, a mooring yellow; the quay's
landing a white dot.

- **The bone city, Mawas (seed 13):** [before](bone-seed13-before.png), [after](bone-seed13-after.png). Pel Street, the
  main street from the quay along the harbour's beach, and the waterfront under it are the red band round the dredged
  harbour before, the green embankment after; its 26 m of quay where the harbour is deep alongside.
- The giant's back, Per (seed 1): [before](giant-seed1-before.png), [after](giant-seed1-after.png) (boardwalks).
- The terraced cone, Niras (seed 1): [before](cone-seed1-before.png), [after](cone-seed1-after.png).
- The chalk city, Rik (seed 1): [before](chalk-seed1-before.png), [after](chalk-seed1-after.png).
- The cliff city of the birds, Fan (seed 1): [before](cliff-seed1-before.png), [after](cliff-seed1-after.png).
- The white grid, Nineduk (seed 9): [before](grid-seed9-before.png), [after](grid-seed9-after.png).
- The stilt city, Kes (seed 5): [before](stilt-seed5-before.png), [after](stilt-seed5-after.png) (boardwalks).
- The town in the caps, Vidukin (seed 4): [before](caps-seed4-before.png), [after](caps-seed4-after.png).
- The city of lashed hulks, Magoth (seed 1): [unchanged](hulks-seed1.png) (it floats).

## What the Unity half (`Scripts/City/`, C38) must read differently

Not changed here; what it must do once this is merged:

1. **Pave on the ground, and leave nothing out.** The island maker hands play the island's `IslandShape.Height`, which
   now carries the embankments, so the streets' ground under `CityPaving.Street` is already dry; its `DryAbove` (0.6 m)
   should become the plan's line (`CityShore.Line`, 1.5 m) as a check that leaves nothing out (`wet` 0), not a cut.
2. **Lay a boardwalk at the plan's height, not on the ground.** A street stretch in `CityPlan.waterfront` of kind
   `Boardwalk` (the giant's, the stilt city's) has no ground under it at that height: draw it as a deck at its
   `heights` (also the street way's points' y there) on posts to the ground, with a collider, ramped at its ends; the
   giant's market likewise from the `CityArea` of kind `market deck` (its `top`).
3. **Draw a quay's wall and its moorings.** A `Quay` stretch's `edge` is the line of its wall over the water: its face
   is too steep for the ground mesh's grid to show, so it wants a wall of the city's own stone or timber along it, and
   bollards or rings at its `moorings`; an `Embankment`'s bank is ground the mesh shows, perhaps faced with stone.
4. **Doors on their floors.** `CityPlot.floor` is now at the line or over the heaped ground: the buildings (C39) stand at
   it, with a step or a plinth where the ground is lower.
5. **The made ground is road:** `IslandGround.Road` on a fill's top and banks, so the look and the plants treat the banks
   as the streets' own (`CityBare` marks only each street's width and 1.5 m beside; a bank can reach 5 m).
6. **The seen numbers change:** the scene's "1.1 km of street left out under 0.6 m" should read 0, and the walk's ground
   along the waterfront is 1.5 m over the sea.

## Found on the way

- **Every studied shore takes the full 1.2 m.** None of the 32 lies inside a reef away from its channel; a city on a
  reef island is sheltered only far along its lagoon.
- **`IslandCheck.Landings` finds no landing on an island landable all round but for one bearing:** it bridges a gap of
  one ray and so never finds where a run starts. The white grid of seed 9 met it when its fill made one bearing fail.
  Not changed (it would re-roll islands in every world); the fill's banks read as road instead, and the landing holds.
- **A river's bed cuts through anything raised before it:** the rivers are carved after the earthworks, so the
  embankments are now applied after the rivers; a street over a stream crosses on its fill. A bridge would be better.
- **Why Pel Street lay on the beach:** it is the island's own main street from the landing, found by the island maker
  over ground down to `WayFinder.Lowest` (0.2 m) and cut into it, so it runs along the harbour's beach; and the city's
  own streets are laid where their middle is 0.4 m up (`CityWork.Land`, `StreetLowest`), their edges lower.
