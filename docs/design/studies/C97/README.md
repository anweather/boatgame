# C97: why and how a city's main roads meet, every meeting a place

The user, after playing (2026-11-30, `docs/work/RULINGS.md` on `u1-sailing-test`, "Streets stay narrow (8/6/3 m) and
main roads meet for a reason"): "the wide roads are way too wide ... especially when the roads sort of met at like sub 45
or sub 90 degrees ... they joined really weird, like we needed a plaza or something to join them ... small roads branch
off main roads, that's fine, but how do main roads join together and why, and the places where they join should
probably be places of commerce or markets ... think about why the roads are doing what they're doing."

All numbers and pictures here are from the core (`dotnet core/Islands/bin/Release/net8.0/islands.dll meets 13:bone
1:bone [--png <folder> <tag> --at x,y ...]`, `core/Islands/MeetsTool.cs`), on the plan at the tip this task branched from
(`origin/integrate/core-waiting-2026-11-29`, a8819c09) and after. Places are given in metres from the city's market
(x east, y north). Not a build's picture: the build's look of a place is the small squares' paved disc (below), not
yet seen.

## What a meeting is, as measured

A **meeting of main roads** is a spot where three or more arms of major road leave (`CityPlaces.Find`): every end of a
major road on another and every crossing of two, gathered within 24 m, the arms read where the roads cross a circle
14 m past the gathered spots (the market's: 14 m past its edge), two arms within 12 m of each other there counted once.
Its **angle** is the narrowest between two neighbouring arms. Two arms of one road running on (a straight crossing) are
two arms. A road that only bends (two arms) is not a meeting.

The **wedge** of a meeting: for each two neighbouring arms under 60 degrees apart, the ground between them from the
meeting out to where their edges part (half the two roads' widths over the sine of half the angle: 38 m for two 12 m
roads at 18 degrees, 17.5 m at 40). Its road area is what of it lies on a street or a small square and not on a place
or the market: the wide wedge of paving the user saw.

## Before: where Mawas's and Rik's main roads meet, and why there

**Mawas** (seed 13; 16 major road pieces, 1,864 m): 7 meetings, 1 a place (the market).

| # | where | arms | angle | what met there, and why the plan put it there |
|---|---|---|---|---|
| 1 | the market | Saval Street, Hata Road, Keri Street, Nemu Cross | 18 | the market: the main street from the landing (Keri Street, laid from the island's own road's end to the market's edge), the cross street, the road on to the rib hall (Hata Road) and the road west (Saval Street) all end on its edge where they happen to arrive; Saval and Hata leave its south-west edge 18 degrees apart, a wedge of road 82 m2 past the market's edge |
| 2 | -59,-31 | Hata Road (twice), Kevak Spine, Saval Street | 20 | the spine's south-western end lies on the road to the hall, which the plan laid from the market toward the hall without regard to the spine; the plan's `CityMajors.Apart` then lifted the spine where they lay in each other; 213 m2 of wedge |
| 3 | -88,17 | Saval Street (twice), Loholon Street | 93 | a link to the west shore's works (a works spur, `Ensure`) joined to the nearest point of Saval Street |
| 4 | -147,-33 | Saval Street (twice), Kekir Street, Sarur Street | 20 | two works spurs to the stores and the fish landing on the west shore, each run straight to the nearest point of the road and stopping there; 266 m2 of wedge |
| 5 | -132,53 | Kekir Street, Loholon Street (twice) | 74 | the two spurs' other ends meeting |
| 6 | -147,14 | Mos Street, Sarur Street, Kekir Street (twice) | 40 | the same fan of spurs, a third and fourth joined among them; 163 m2 of wedge |
| 7 | -62,-122 | Hata Road (twice), Pos Street | 79 | the road out (Pos Street, 249 m to the island's east) joined to the road to the hall at its nearest point |

**Rik** (seed 1, the third city; 8 major road pieces, 1,805 m): 2 meetings, 1 a place.

| # | where | arms | angle | why |
|---|---|---|---|---|
| 1 | the market | Tan Spine (twice), Newa Road, Lono Cross (twice), Pomu Riwak Street, Ner Street | 31 | the spine and the cross through the market, the road from the landing, the road to the rib hall and the road out: seven arms, the narrowest pair (the spine and Newa Road) parting 24 m out, inside the market's 30 m |
| 2 | -120,-99 | Newa Road (twice), Rapath Street | 102 | a works spur to Newa Road's nearest point |

**Why they meet where they do.** The plan lays the theme's shape (the spine and the cross through the market), then the
main street from the landing to the market, the road on to the great building, the road out, the quay road, the joins
between pieces of major road (`JoinMajors`, the nearest two points) and a works spur to each works off the major roads
(the nearest point again). Each of those last is greedy: it runs straight to the nearest point of a major road and stops
there, so the plan's meetings fall where a spur happens to land, at whatever angle; one spur lands near another and
a fan of slanted meetings grows (Mawas's west shore, 4 to 6). Only the market was ever a place; the meetings beside the
road to the hall and among the spurs were covered by the small squares C84 lays where streets cannot be made to meet as
one surface (cyan in the pictures): a cluster of discs, a wedge of paving, no use and no name.

## What towns of the guide's kind do

The guide's city (`docs/design/cities/bone/plan.md`, `README.md`): a whaling port whose spine runs from the quay end to
the skull, with a market where the major roads meet, a quay, a try-works at the tail and a rib hall on the skull. In
towns that grew round a harbour, as in the old towns the guide follows: a main road joins two places that need each
other: the harbour to the market (the catch and the goods go up), the market to the great building (the hall, the
temple), each gate to the market (the country comes in). Where two such roads meet, people stop: a well, a shrine, a
cross, a few stalls; the meeting is a place first and a junction second. A fork under a sharp angle is a triangle of open
ground (the triangular market of many old towns), never a wedge of paving. Small streets branch off the main roads to the
houses, as the bone city's ribs off the spine. No grid, and nothing laid to the nearest point because it was nearest.

## The rule (now written in `unity/Assets/Boat/Scripts/IslandMaker/CLAUDE.md` and `docs/design/cities/README.md`)

1. **What a main road is for.** It joins two places the city needs joined: the quay and the market, the market and the
   great building, a gate and the market, a works and the roads (a works spur), and the theme's own shape (the spine and
   the cross). A main road laid for none of these is not a main road.
2. **Where main roads may meet.** Only at a place: the market, a square, a well, a shrine, a gate's yard, the great
   building's yard. Every meeting of three or more arms of main road is one.
3. **How they meet.** A place is sized to its roads: at least twice the widest road's half across its middle, and where
   two arms part under about 60 degrees, out to where their edges part (to 30 m at most), so no wedge of road is left; at
   the market, where two arms part past its edge, a square at its mouth.
4. **Lanes and minor streets** branch off main roads as now (C84's joins, `CityJoins`).
5. **Not a grid, and not greedy:** the places come from what the roads join, not from a pattern; a road is not laid to
   another's nearest point only because it is nearest. (This task names every meeting the plan makes; laying the spurs to
   a place rather than to the nearest point is the next step, a question below.)

## In the plan (`CityPlaces`)

- **Reserved early:** once the major roads are laid and joined (after the first `CityMajors.Apart`), each meeting's
  circle is kept from houses (`CityPlaces.Reserve`).
- **Laid once the streets are named** (before `CityJoins.Mend`, and again after it for a meeting its ends' passes
  moved): every meeting not at the market is a `CityArea` of kind `place` (`CityPlaces.Kind`), named from the world's
  syllables and its word, with its **use** from the guide: within 60 m of the quay, **stalls** (a square, "where the
  catch comes in"); within 45 m of the great building, a **yard** (benches); else a **well** (a well-head and a trough).
  At the market, a square of stalls at its mouth where two arms part past its edge. A place shrinks for any plot that is
  not a house (a works, a shop, the hall) or a green, never below twice the widest road's half; the houses and open plots
  in it are taken off. Where the ends' passes narrowed a meeting, its place grows.
- **It counts as the market does:** `CityJoins.Mend` leaves an end or a crossing in a place as it leaves one in the market
  (the place is its surface), `CityStreetSurface` counts it as a square (no sliver under it), and the street furniture may
  stand in it (`CityClear.InTheSquare`). Its furniture (`CityPlaces.FurnitureOf`) stands in the widest gap between its
  arms, off the roads.
- **In play:** a place is drawn as C84's small squares are (`CityJoins.IsJoint` takes it: `CityPaving.Joint`, a paved disc
  over the streets; `CityBare` keeps the grass off), with its furniture through `plan.furniture` (the well-head and
  trough as drawn in the market, the kelp stall, the jawbone bench). Not yet seen in a build.

## After

**Mawas:** 7 meetings, 7 places (the market and six named), 8 places laid (one, Petak Square, holds a meeting the ends'
passes later moved off it, and stays: the minor streets still meet there); 8 houses and 2 open plots taken off for them,
the homes 296 to 295, as many as its people want (the houses filled in elsewhere). The places are laid after the plan ranks its houses, so the poor houses fell 74 to 66; `HousedAgain` now builds on open plots while the homes are short and makes the poorest homes poor again to the 74 wanted, as the plan does after a cliff takes a house.

**Moved with it (restated in `CrowdTests`):** Mawas's evening at the rib hall, 11 at 19:00 and 11 at 21:00 before, 9 and 10 after (4 at the inn at both hours, so most still gather at the hall). Not the places' wells: laid without their well-heads, it is 9 at 19:00 as well; the houses moved off the places and the walks changed.

| # | where | angle (before / after) | place | radius | wedge road (m2, before / after) |
|---|---|---|---|---|---|
| 1 | the market | 18 / 18 | the market, and Har Square (stalls) at its south-west mouth, -33,-10 | 11.5 | 82 / 0 |
| 2 | -61,-32 (before -59,-31) | 20 / 19 | Virith Well | 30.0 (38 asked, the most) | 213 / 59 |
| 3 | -90,21 (before -88,17) | 93 / 79 | Nili Well | 30.0 | 0 / 0 |
| 4 | -114,-18 | (none there before) / 84 | Hath Well | 12.0 | 0 / 0 |
| 5 | -156,-43 (before -147,-33) | 20 / 27 | Ninen Well | 30.0 | 266 / 0 |
| 6 | -148,14 | 40 / 40 | Takil Well (grown from 15.3) | 23.6 | 163 / 0 |
| 7 | -59,-120 | 79 / 75 | Lor Well | 12.0 | 0 / 0 |

Angles of Mawas's meetings, before: 18 20 93 20 74 40 79; after: 18 19 79 84 27 40 75 (the ends' passes and the reserved
circles move the spurs a little; meeting 5 before, Kekir and Loholon at -132,53, became a bend of two arms; Hath Well's
meeting is new).

**Rik:** 2 meetings, 2 places (the market and Samur Well, 12.0 m, at -120,-100); no house taken off. Angles before 31
102, after 31 106. Wedge road 0 before and after (the market's 31 degree pair parts inside its 30 m).

**The two together:** meetings 9 to 9, a place 2 to 9, under 60 degrees 5 to 5, wedge road at those 724 m2 to 59 m2
(the 59 m2 is Virith Well's: a 19 degree fork of two 12 m roads asks a place 38 m round, past the 30 m most; at C94's
8 m roads it asks 25.7 m).

## At C94's widths (8 m main, 6 m lanes, 3 m alleys; tried, not kept)

With the halves set to 4, 3 and 1.5 m for one run (C94's widths, which follow this task): Mawas 5 meetings (43 28 45 43 43
degrees), 5 places (radius 12.0 to 22.9 m), 4 houses taken off; Rik 2 meetings (31 90), 2 places (Samur Well 8.0 m), 2
houses and 1 open plot taken off; wedge road 0 m2 on both. The places scale with the roads (twice the widest half, and
the parting of two arms), so C94 needs nothing more of them.

## The pictures

Each `*-before-after.png`: left the plan at the base, right after, 100 m across round the meeting (after's place),
north up, 4 pixels a metre: major roads dark grey, minor streets grey, lanes pale; small squares (C84) cyan; the
market and the places orange; plots brown; street furniture white dots.

- `mawas-1-market`, `mawas-2-hata-kevak`, `mawas-3-saval-loholon`, `mawas-4-saval-kekir`, `mawas-5-saval-sarur-vira`,
  `mawas-6-mos-sarur-kekir`, `mawas-7-hata-pos`, `mawas-8-kekir-loholon` (Petak Square);
- `rik-1-market`, `rik-2-rapath-newa`.

## Questions for the user

- **The guide is silent** on what stands where main roads meet, other than the market. Proposed: a well (a well-head and
  a trough) for a meeting among the houses, stalls within 60 m of the quay, benches by the great building; and the gate's
  yard when a meeting lies at a wall's gate (none does on Mawas or Rik; the wall is laid after the places). A shrine? The
  guide's ambergris censer ("at the market's mouth") or the jaw gate could stand at a place.
- **Big places:** a fork of 12 m roads under 20 degrees asks a place 60 m across (Virith and Ninen Wells on Mawas). Is
  that a square the bone city would have, or should such forks not be laid at all (the next step: lay the works spurs to
  a place, not to the nearest point of a road)?
