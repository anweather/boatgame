# #1119: hill lakes filled to their lip

**Verdict: take it, small, but lay the lakes before the sites.** Hollows filled to their spill point come free from
the flood the river already runs (0.2 ms an island), are flat with an outlet at their lip, and 3 of 10 wet high islands
get one (the guess was 1 in 5). But they fall mostly on mesa tops and inside a crescent's ridge, and on 2 of the 3
islands a lake lies under a site and a way that today's planner put there.

## The question

Would a made island's lakes read as real if each were a hollow filled to its spill point, flat at that height with a
stream leaving at the lip, where now a lake is only inland ground under sea level?

## What was built

`core/Experiments/E1119/` (reads the core; #1118's `Flood.cs`, #1116's `Relief.cs` and `RaisedTrial.cs`, #1117's
`RidgeTree.cs` for a second look):

- `Lakes.cs`: on the flood of the island's natural ground (8 m cells, as `Gorge.River`), the cells whose filled height
  stands over their ground, joined into hollows; a hollow deeper than `LakeDeep` (1 m) and wider than `LakeLeast`
  (2,000 m2) is a lake, flat at its filled height; its outlet the cell the flood reached first, its lip the cell that
  flooded it. Smaller hollows are left as ground filled to their lip.
- The check: each island settled as the game settles it (`IslandMaker.Settle`, `SiteGrant.Own`), and each lake's cells
  set against the sites' radii, the ways and 40 m round each landing.
- A picture from the shore of the three largest: an eye 1.7 m over the ground on the far side from the outlet, looking
  across the lake to it.

Run: `dotnet run --project core/Experiments/E1119 -c Release -- <folder>`; output in `run.txt`.

## What was measured

Ten wet high islands:

| island | hollows | lakes (area m2, deepest m, surface m) | over a site / a way / a landing |
|---|---|---|---|
| pines Twins 291 m, peak 129 m | 12 | none | |
| jungle Mesa 141 m, peak 100 m | 17 | 2,761, 1.7, 100; 3,274, 3.3, 101 | 1 / 1 / 0 |
| pines Ridge 180 m, peak 52 m | 6 | none | |
| jungle Dome 137 m, peak 108 m | 9 | none | |
| glowmoss Ridge 445 m, peak 51 m | 8 | none | |
| palms Crescent 413 m, peak 62 m | 11 | 3,799, 2.4, 51; 2,254, 2.9, 50 | 2 / 1 / 0 |
| jungle Mesa 219 m, peak 86 m | 45 | 2,197, 3.4, 85; 6,526, 3.0, 86; 3,360, 2.1, 38 | 0 / 1 / 0 |
| pines Twins 297 m, peak 106 m | 4 | none | |
| jungle Mesa 124 m, peak 74 m | 8 | none | |
| pines Dome 132 m, peak 90 m | 5 | none | |

- **3 of 10 islands have a hill lake** (7 lakes, 0.2 to 0.65 ha, 1.7 to 3.4 m deep). Four of the seven lie on a mesa's
  flat top at its very peak height (the top's noise makes the hollows); one sits at 38 m on a mesa's step; two in
  the crescent's ridge at 50 m. None on a Dome or a Ridge: those landforms rise to their middle everywhere.
- **Today's low lakes:** none on these ten.
- **Over a site or a way:** on 2 of the 3 islands a lake covers part of a site's ground, and on all 3 a way crosses
  one; none reaches a landing. The planner knows nothing of them yet.
- **Cost:** 0.2 ms at most an island, on the flood today's river already pays for.
- **On #1117's ridged ground:** 4 of 10 islands get lakes, but deeper (1 to 15 m, most over 5 m) and lower (15 to 39 m): pits the
  multiplied ridge field leaves between spurs, not lakes a real dissected island would hold. A sign that #1117's lift
  needs its valleys to drain if both are taken.

## The pictures

- `lakes.png`, `lakes-2.png`: the islands with lakes, today's ground and #1117's, the lakes blue and flat, each
  outlet's lip red.
- `shore.png`: three lakes from their shore. The water is flat and held by its banks, and the far shore is the lip.
  How it reads with Unity's water and the trees is not seen here.

## The real task

In the island maker, after the shape and before the sites: run the flood once (the river's), keep each hollow over
1 m deep and 2,000 m2 as a lake (`IslandGround.Lake` at its flat surface, its outlet's lip kept), fill the rest to their
lip, and let the site planner and the way finder treat a lake as water (no site's ground, no way through, a way round
or a bridge). The one river, or #1118's network if taken, starts at the outlet. Keep today's low lakes as they are.
A Unity builder would then look at one mesa-top lake from its shore and from the sea: a lake on a summit can read as
odd, and the mesa may want its lake set a step down.
