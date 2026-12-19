# #1118: a branching stream network from the drained area

**Verdict: don't, not on today's ground.** The network is cheap and exact (it comes off the flood the river already
runs, in about 1 ms more), but on today's made islands it has almost nothing to branch in: at a stream's size (0.02
km2 drained) an island gets 1 to 12 short streams running straight to the sea, and 1 of 36 joins another before it.
The islands are too small and too smooth: a cone drains in parallel. It is worth taking together with #1117's valleys,
where the same network begins to branch (`../1117-branching-ridges/streams.png`).

## The question

Would a made island's streams read as real if every cell draining more than `StreamFrom` were a stream, small ones
joining larger ones, each as wide as its catchment makes it, where now an island has at most one river of one width
from its highest cell to the sea?

## What was built

`core/Experiments/E1118/` (reads the core; #1116's `Relief.cs` for pictures):

- `Flood.cs`: `Gorge.River`'s priority flood on any grid (the same 8 m cells, the same rule), keeping the order the
  flood reached each cell, its filled height and the ground each cell drains (summed highest first).
- `Streams.cs`: the cells draining `StreamFrom` or more; each traced from its head down the flood's ways to the sea or
  to a stream already traced (a join); Strahler orders; each point half `0.5 m * sqrt(area / StreamFrom)` wide, at most
  5 m (Leopold's square root: 1 m wide at the head, up to 10 m); cut as `RiverWork`s on a copy of the island, the
  game's own carving, so `IslandCheck` sees them.
- The same flood and network on Kauai's and Moorea's real heights (#1116's `real.py`).

Run: `dotnet run --project core/Experiments/E1118 -c Release -- <folder> <real>`; output in `run.txt`.

## What was measured

Six wet high islands (wetness 0.7 or more, peak 45 m or more: those `IslandMaker.Rivers` would give a river):

| island | today's river (points, time) | streams from 0.15 / 0.05 / 0.02 / 0.008 km2 | at 0.02 km2, joined | landings, fit, after | heights' time, after |
|---|---|---|---|---|---|
| jungle Mesa 428 m, peak 157 m | 94 points, 107 ms | 0 / 3 / 11 / 26 | 0 of 11 | 6, yes | 40 to 47 ms |
| pines Ridge 277 m, peak 122 m | 38, 17 ms | 0 / 1 / 3 / 9 | 0 of 3 | 5, yes | 49 to 50 ms |
| glowmoss Dome 483 m, peak 51 m | 41, 55 ms | 0 / 4 / 12 / 20 | 1 of 12 | 2, yes | 32 to 34 ms |
| palms Crescent 463 m, peak 62 m | 26, 68 ms | 0 / 0 / 4 / 10 | 0 of 4 | 2, yes | 25 to 33 ms |
| jungle Ridge 313 m, peak 124 m | 34, 33 ms | 0 / 2 / 5 / 10 | 0 of 5 | 5, yes | 38 to 43 ms |
| moor Mesa 194 m, peak 52 m | 41, 13 ms | 0 / 0 / 1 / 6 | 0 of 1 | 5, yes | 55 to 55 ms |

- The issue's 0.15 km2 gives **no stream at all**: it is more than most of these islands' whole slopes drain.
- **Time:** the network is 0 to 1 ms (processor time) on top of the flood (12 to 62 ms, which today's river already pays); the island's
  heights cost 0% to 32% more with the streams cut in (each `RiverWork` is looked at for every point within 120 m of it).
- **Landings and `IslandCheck.Fit`:** kept on all six.

**Against the real islands**, with the threshold the same share of the island's land:

| island | from 0.2% of the land: streams, joined, bifurcation | from 2%: streams, joined |
|---|---|---|
| Kauai (1,493 km2) | 124, 55 joined, 4.6 | 11, 0 |
| Moorea (166 km2) | 127, 64 joined, 5.1 | 12, 1 |
| the six made islands | 90 to 151, 35% to 79% joined, 4.5 to 7.7 | 6 to 13, 0 to 4 |

At the same share of the land the made islands' networks are real-like in number and branching (bifurcation 4.5 to 7.7
against 4.6 and 5.1). But on a made island 0.2% of the land is 600 to 1,800 m2: gullies a metre wide, a few cells of
the 8 m flood, set by the noise of the ground, not streams anyone would see from a hilltop. At sizes that read as
streams, the made islands, like a real island at 2%, give a handful of parallel ones. A real island has branching
streams because it is big; a made island is a few hundred metres across.

## The pictures

- `plan-1.png`, `plan-2.png`: above, today's one river; below, the network from 0.02 km2, both drawn twice their
  width. The streams are short and near the coast; on the mesas and the ridges with coastal cliffs they run along the
  foot of a step or behind the cliff's rim (the cliff stands the coast up, so water runs along it to a low).
- `slant.png`: the cut islands from 35 degrees, the water blue: a metre or two wide, hardly seen at an island's scale.
- `kauai-streams.png`, `moorea-streams.png`: the real islands' network from 0.2% of their land.

## If it is taken with #1117

The real task would be small: `Gorge.River` already floods every cell; keep its order, sum the drained area, trace
the streams from about 0.005 to 0.02 km2 (scaled by wetness), each as wide as `sqrt(area)` gives, and lay them as
`RiverWork`s, the widest first, with a tributary's bed met to the main's at the join (this experiment leaves a small
step there). The one river and its gorge stay as they are. A Unity builder would then look from a summit at a wet
island with the network and the trees on.
