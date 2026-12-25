# The yard reaches the water, the squares, the doors (C42)

**Conclusion.** Before, no great city's yard on land could take the ship: of the 36 cities of `CityShoreTests` (four
seeds of each theme), 25 had a slip and the water at its seaward end was 0.8 m deep at most (most stood on dry ground,
the chalk city of seed 4's 12 m up a slope), so no ship could lie there or be launched; four had no yard at all (the
giant of seed 3 lost its floating pontoon, the chalk city of seed 2, the cliff city of seed 4 and the grid of seed 8 found
no ground). Only the giant's three pontoons and the hulks' four breaking yards, which float, held her: 7 of 36. After,
35 of 36 hold her: every slip runs down from its head at the street into water of her draught (2.9 m) at its foot and on
by water of that depth to the city's anchorage and the open sea; one (the cone of seed 1) had its way out dredged. The
cliff city of seed 4 (Nir) still has no yard, as before: its plan says why ("cave slip: no ground in the city fits it").
Every design promises one **square**, its market; before, no plan laid one (the giant's three were its market's deck,
laid by C41 where the market had to be raised), so the bone city's "no squares" was a fault, not its design; after,
all 36 lay theirs. Before, 32 doors in 22 cities opened onto ground the sea reaches (the bone city of seed 13, Mawas: its
fish landing); after, none: a quay is laid before each such door (31 over the 36).

## The rules, as built (`CityYard`, `unity/Assets/Boat/Scripts/IslandMaker/CityYard.cs`)

- **A slip is ground that runs down into the water.** Its **head** is at the plot's front, on the street, at the quay's
  height (1.5 m) or over it; its **bed** is the yard's plot, where the ship lies on her keel blocks and is built, at 1 in 24
  (steeper, to 1 in 9, where the head stands high, so the bed comes down to the quay's height); then the **ways** she is
  launched down, at 1 in 8, to its **foot** at her draught and 0.3 m (3.2 m), and a pocket of that depth 8 m past it. The
  ground is an earthwork (`EarthworkKind.Slip`), cut and filled; nothing else's ground is touched but within 1 m of the plot.
- **Where the ship lies:** the kit recipe's ship's room along the bed (`CitySlip.shipFrom`, `shipTo`), with her keel's
  heights there (`keelFrom`, `keelTo`); the bow end is always over the sea, the stern end at most 0.1 m under it.
- **Placed with its back to the sea** (`CityYard.Slips`): the head on land and no higher than the bed can come down from,
  the plot's middle on land, the run of the ways and the pocket all sea and free of streets and plots (and kept free:
  `KeepRun`). First at the old places by the quay, then along the whole shore (`CityLayouts.YardOnShore`).
- **The way out** (`WayOut`): water of her draught on a 4 m grid from the foot to the line from the anchorage
  (`ShipAccess`'s, now kept as `plan.anchorage`) to the open sea; where none runs, the water's shortest way to it is
  dredged to her draught and 0.6 m (`EarthworkKind.Dredge`, 10 m either side, never on land or within 2 m of a plot).
- **The floating yards** (the giant's pontoon, the hulks' breaking yard) hold her afloat: their foot is their seaward end.
- **Squares:** each city's `plan.md` says how many it promises ("Squares promised"); every one promises one, its market.
  The plan lays it as a `CityArea` of kind `market` at the market, its radius the market's. The market's circle is now kept
  before the great building is placed and again when a street is lifted (before, the white grid of seed 10's great
  building, its salt store, stood in the middle of its market); only the hulks' flagship stands in its square, as the
  square is its deck.
- **Doors:** a door "opens over water" when the ground a step (1 m) before it lies under the sea's reach (C41's, 1.2 m)
  and on no quay or boardwalk. After the raising, each such door gets a quay from its door to its street at the quay's
  height (`CityYard.DoorQuays`): heaped earth, walled with moorings where a boat floats alongside, a boardwalk on the
  giant and in the stilt city; a `CityEdge` with `door` in `plan.waterfront`.

## The nine (one of each theme; the tool's studied seeds)

`dotnet run --project core/Islands -c Release -- yards all` on this branch, and on C41's tip with this measure alone
added ("before"). The water at a yard's foot before is at the seaward end of its plot, as it was laid; a negative number
is dry ground that high. The way out is its length in metres, from the foot to the open sea.

| city | theme | yard before / after | water at its foot before / after m | way out of her draught before / after m | holds the ship before / after | dredged | the ship lies (her keel m) | squares promised | squares laid before / after | doors over water before / after | quays laid before doors |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (seed 1) | giant | floating pontoon | 3.8 / 3.8 | 426 / 426 | yes / yes | no | afloat | 1 | 1 / 1 | 1 / 0 | 1 |
| Niras (seed 1) | cone | black-sand slip | 0.4 / 3.5 | none / 654 | no / yes | yes | 5 to 33 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 3 / 0 | 2 |
| Rik (seed 1) | chalk | shipyard slip | -0.5 / 5.5 | none / 1056 | no / yes | no | 9 to 38 m down the slip (2.1 to 0.9) | 1 | 0 / 1 | 0 / 0 | 0 |
| Magoth (seed 1) | hulks | breaking yard | 30.0 / 30.0 | 581 / 581 | yes / yes | no | afloat | 1 | 0 / 1 | 0 / 0 | 0 |
| Fan (seed 1) | cliff | cave slip | -0.3 / 3.2 | none / 749 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 0 / 0 | 1 |
| Nineduk (seed 9) | grid | mending slip | -0.3 / 3.2 | none / 518 | no / yes | no | 6 to 34 m down the slip (1.6 to 0.4) | 1 | 0 / 1 | 0 / 0 | 0 |
| Mawas (seed 13) | bone | spine slip | -0.3 / 4.0 | none / 611 | no / yes | no | 11 to 39 m down the slip (1.5 to 0.3) | 1 | 0 / 1 | 1 / 0 | 1 |
| Vidukin (seed 4) | caps | root slip | 0.3 / 3.2 | none / 596 | no / yes | no | 11 to 38 m down the slip (2.5 to 1.3) | 1 | 0 / 1 | 0 / 0 | 0 |
| Kes (seed 5) | stilt | canoe yards | -0.9 / 3.2 | none / 578 | no / yes | no | 11 to 39 m down the slip (1.1 to -0.1) | 1 | 0 / 1 | 0 / 0 | 0 |

## All 36 (`CityShoreTests.FourSeedsACity`)

| city | theme | yard before / after | water at its foot before / after m | way out of her draught before / after m | holds the ship before / after | dredged | the ship lies (her keel m) | squares promised | squares laid before / after | doors over water before / after | quays laid before doors |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Per (seed 1) | giant | floating pontoon | 3.8 / 3.8 | 426 / 426 | yes / yes | no | afloat | 1 | 1 / 1 | 1 / 0 | 1 |
| Lori (seed 2) | giant | floating pontoon | 4.0 / 4.0 | 726 / 726 | yes / yes | no | afloat | 1 | 1 / 1 | 1 / 0 | 1 |
| Marith (seed 3) | giant | none / floating pontoon | - / 5.4 | - / 571 | - / yes | no | afloat | 1 | 0 / 1 | 2 / 0 | 2 |
| Sunosel (seed 4) | giant | floating pontoon | 5.1 / 5.1 | 934 / 934 | yes / yes | no | afloat | 1 | 1 / 1 | 2 / 0 | 2 |
| Niras (seed 1) | cone | black-sand slip | 0.4 / 3.5 | none / 654 | no / yes | yes | 5 to 33 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 3 / 0 | 2 |
| Kekil (seed 2) | cone | black-sand slip | -0.3 / 3.2 | none / 721 | no / yes | no | 5 to 33 m down the slip (1.6 to 0.5) | 1 | 0 / 1 | 1 / 0 | 1 |
| Petath (seed 3) | cone | black-sand slip | -0.3 / 3.2 | none / 502 | no / yes | no | 5 to 33 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 0 / 0 | 0 |
| Magoth (seed 4) | cone | black-sand slip | -2.8 / 3.2 | none / 661 | no / yes | no | 5 to 33 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 1 / 0 | 2 |
| Rik (seed 1) | chalk | shipyard slip | -0.5 / 5.5 | none / 1056 | no / yes | no | 9 to 38 m down the slip (2.1 to 0.9) | 1 | 0 / 1 | 0 / 0 | 0 |
| Wolo (seed 2) | chalk | none / shipyard slip | - / 3.2 | - / 794 | - / yes | no | 9 to 38 m down the slip (1.1 to -0.1) | 1 | 0 / 1 | 2 / 0 | 2 |
| Ran (seed 4) | chalk | shipyard slip | -12.0 / 3.2 | none / 772 | no / yes | no | 9 to 38 m down the slip (3.9 to 1.9) | 1 | 0 / 1 | 1 / 0 | 1 |
| Sagorith (seed 5) | chalk | shipyard slip | 0.8 / 3.2 | none / 696 | no / yes | no | 9 to 38 m down the slip (5.7 to 2.6) | 1 | 0 / 1 | 1 / 0 | 1 |
| Magoth (seed 1) | hulks | breaking yard | 30.0 / 30.0 | 581 / 581 | yes / yes | no | afloat | 1 | 0 / 1 | 0 / 0 | 0 |
| Motar (seed 2) | hulks | breaking yard | 30.0 / 30.0 | 584 / 584 | yes / yes | no | afloat | 1 | 0 / 1 | 0 / 0 | 0 |
| Topath (seed 5) | hulks | breaking yard | 30.0 / 30.0 | 602 / 602 | yes / yes | no | afloat | 1 | 0 / 1 | 0 / 0 | 0 |
| Mahogo (seed 6) | hulks | breaking yard | 4.7 / 4.7 | 593 / 593 | yes / yes | no | afloat | 1 | 0 / 1 | 0 / 0 | 0 |
| Fan (seed 1) | cliff | cave slip | -0.3 / 3.2 | none / 749 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 0 / 0 | 1 |
| Nelor (seed 2) | cliff | cave slip | -1.7 / 3.2 | none / 504 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 1 / 0 | 1 |
| Nir (seed 4) | cliff | none | - / - | - / - | - / - | - | - | 1 | 0 / 1 | 0 / 0 | 0 |
| Sun (seed 8) | cliff | cave slip | -0.3 / 3.2 | none / 572 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 4 / 0 | 4 |
| Niri (seed 3) | grid | mending slip | -8.6 / 3.2 | none / 931 | no / yes | no | 6 to 34 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 1 / 0 | 1 |
| Magoth (seed 8) | grid | none / mending slip | - / 3.2 | - / 415 | - / yes | no | 6 to 34 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 2 / 0 | 2 |
| Nineduk (seed 9) | grid | mending slip | -0.3 / 3.2 | none / 518 | no / yes | no | 6 to 34 m down the slip (1.6 to 0.4) | 1 | 0 / 1 | 0 / 0 | 0 |
| Topath (seed 10) | grid | mending slip | -0.3 / 3.2 | none / 981 | no / yes | no | 6 to 34 m down the slip (1.3 to 0.1) | 1 | 0 / 1 | 1 / 0 | 1 |
| Perinen (seed 3) | bone | spine slip | -0.3 / 3.2 | none / 817 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 1 / 0 | 0 |
| Woval (seed 9) | bone | spine slip | 0.5 / 3.2 | none / 630 | no / yes | no | 11 to 39 m down the slip (1.0 to -0.1) | 1 | 0 / 1 | 1 / 0 | 2 |
| Mawas (seed 13) | bone | spine slip | -0.3 / 4.0 | none / 611 | no / yes | no | 11 to 39 m down the slip (1.5 to 0.3) | 1 | 0 / 1 | 1 / 0 | 1 |
| Nelo (seed 15) | bone | spine slip | -0.7 / 3.2 | none / 425 | no / yes | no | 11 to 39 m down the slip (4.4 to 1.9) | 1 | 0 / 1 | 1 / 0 | 0 |
| Kath (seed 3) | caps | root slip | -2.5 / 5.5 | none / 506 | no / yes | no | 11 to 39 m down the slip (1.1 to -0.1) | 1 | 0 / 1 | 1 / 0 | 0 |
| Vidukin (seed 4) | caps | root slip | 0.3 / 3.2 | none / 596 | no / yes | no | 11 to 38 m down the slip (2.5 to 1.3) | 1 | 0 / 1 | 0 / 0 | 0 |
| Lolo (seed 6) | caps | root slip | -7.3 / 5.5 | none / 545 | no / yes | no | 10 to 38 m down the slip (2.2 to 1.1) | 1 | 0 / 1 | 0 / 0 | 0 |
| Kath (seed 7) | caps | root slip | -0.3 / 3.2 | none / 428 | no / yes | no | 11 to 39 m down the slip (1.1 to -0.1) | 1 | 0 / 1 | 0 / 0 | 0 |
| Kes (seed 5) | stilt | canoe yards | -0.9 / 3.2 | none / 578 | no / yes | no | 11 to 39 m down the slip (1.1 to -0.1) | 1 | 0 / 1 | 0 / 0 | 0 |
| Sagok (seed 7) | stilt | canoe yards | -0.3 / 3.2 | none / 843 | no / yes | no | 11 to 39 m down the slip (2.3 to 1.2) | 1 | 0 / 1 | 0 / 0 | 0 |
| Taho (seed 26) | stilt | canoe yards | -3.5 / 3.2 | none / 818 | no / yes | no | 11 to 39 m down the slip (4.5 to 2.0) | 1 | 0 / 1 | 1 / 0 | 1 |
| Niras (seed 46) | stilt | canoe yards | -0.3 / 3.2 | none / 801 | no / yes | no | 11 to 39 m down the slip (1.5 to 0.3) | 1 | 0 / 1 | 2 / 0 | 2 |

## The bone city's plan, Mawas (seed 13)

`yards 13:bone --png <folder> before|after`, drawn as C41's `shore` draws it (the sea blue, darker deeper; land green to
grey by height; the streets dark grey; the raised streets green, a quay cyan) and: the yard's plot as laid a violet line
with its seaward end a red dot where the ship cannot float (before); the slip violet from its head to its foot, the ship
on it white, the way out magenta (after); the market's square a yellow ring; a door over water a red dot.

- [before](bone-seed13-before.png): the spine slip lies along the beach by the quay, its end on dry ground (0.3 m up);
  no square; the fish landing's door on the beach.
- [after](bone-seed13-after.png): the spine slip runs from the street at the spit's north end down into the sea, 4.0 m
  of water at its foot and 611 m of her draught out to the open sea; the market a square; the fish landing opens onto a
  quay.

## What moved

C35's, C36's, C37's and C41's tests pass with no kept number moved (`CityPlanTests`, `CityShoreTests`, `CityBuildingsTests`).
The plans move where the yard now stands elsewhere (Mawas's was beside the quay, now at the spit's end), and with it the
houses and lanes laid after it; the white grid of seed 10 has its great building out of its market.
