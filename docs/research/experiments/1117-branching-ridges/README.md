# #1117: branching ridges grown from the summit

**Verdict: needs Unity to tell, and the outside half says it is worth it.** From above, a tree of ridges grown by
diffusion-limited aggregation (DLA) and laid on the Dome and Ridge islands gives them branching spurs and valleys
between, and streams that follow and join in those valleys; the ring of heights halfway up is about twice as broken as
today's (half-way to Moorea and Kauai). It still shows its grid (straight 45 and 90 degree trunks near the summit) and
reads lumpier than Kauai's knife ridges from the slant. Whether that reads as a real high island from the boat, under
trees, is Unity's to tell.

## The question

Would a branching ridge network grown by DLA from an island's summit, doubled and blurred into heights, give the made
islands spurs, valleys between them and a drainage pattern like a real high island, where now a Ridge is one smooth
spine and a Dome a smooth cone?

## What was built

`core/Experiments/E1117/` (reads the core; uses #1116's `Relief.cs` and `RaisedTrial.cs`, the game's ground copied
exactly, through its `lift` hook, and #1118's `Flood.cs` and `Streams.cs`):

- `RidgeTree.cs`: on a 24 x 24 grid over the island, walkers spawned inside the coast wander (eight ways) until they
  touch the tree and stick, keeping their parent, until a tenth of the island is tree; the tree is doubled, each link
  redrawn through a midpoint moved a cell sideways (axis links), and grown again; down to cells of 6 m or less. The
  start is the highest cell, and on a Ridge island the line of cells along its spine. Every walker's start and step is
  `Seeded.Unit` of the island's seed, so the tree is fixed by the seed (D2). Each tree cell's height is its longest way
  to a tip, eased (`1 - 1 / (1 + 3 w / w_most)`), blurred at four sizes and set against its own wide blur (so valleys
  show down the flanks, not only at the summit), sampled with a small seeded warp so its straight lines bend.
- The ground: the landform's height times `0.4 + 0.6 * tree`, under the game's own detail, so the coast, the beaches and
  the cliffs are as before.

Run: `dotnet run --project core/Experiments/E1117 -c Release -- <folder> <real>`; output in `run.txt`.

## What was measured

Three Dome and three Ridge islands from high biomes:

| island | tree | time to grow | landings before, after | ring's height spread before, after |
|---|---|---|---|---|
| cone Dome 129 m, peak 137 m | 96x96 of 4.4 m | 8 ms | 4, 5 | 0.45, 0.99 |
| jungle Dome 386 m, peak 146 m | 384x384 of 3.4 m | 155 ms | 5, 5 | 0.49, 0.80 |
| pines Dome 256 m, peak 96 m | 384x384 of 3.1 m | 100 ms | 7, 7 | 0.63, 0.85 |
| jungle Ridge 164 m, peak 94 m | 192x192 of 3.6 m | 23 ms | 3, 6 | 1.62, 1.86 |
| palms Ridge 444 m, peak 64 m | 384x384 of 5.3 m | 113 ms | 1, 1 | 0.38, 0.82 |
| jungle Ridge 77 m, peak 61 m | 96x96 of 4.2 m | 7 ms | 5, 4 | 0.95, 0.98 |
| Moorea (real) | | | | 1.49 |
| Kauai (real) | | | | 1.52 |

*Ring's height spread:* on the ring halfway from the coast to the point farthest inland, (90th - 10th percentile of
height) / median: how deep the valleys between the spurs are. Today's domes 0.45 to 0.63, grown 0.80 to 0.99, the real
islands 1.5. (A count of spurs round that ring does not tell them apart: today's coast noise already makes 8 to 15
creases, as many as the real islands' 11 and 14.)

**Time** (the process's processor time): 7 to 155 ms for the islands above. A huge island (pine fells, 2.9 km across, peak 184 m): 750 ms to 3.8 m
cells, **117 ms to 10 m cells**, so the 200 ms asked for a 3 km island is met at 10 m cells, not at 4 m.

**Landings:** kept on every island (one went 5 to 4, two gained).

**The second look, streams in the valleys** (#1118's network on each ground, streams joined before the sea in
brackets):

| island | from 0.02 km2, before, after | from 0.005 km2, before, after |
|---|---|---|
| jungle Dome 386 m | 7 (0), 7 (0) | 16 (1), 19 (4) |
| pines Dome 256 m | 1 (0), 2 (0) | 15 (0), 15 (2) |
| palms Ridge 444 m | 5 (0), 10 (3) | 36 (5), 40 (18) |

The streams lie in the grown valleys and begin to join (`streams.png`); on today's ground they run parallel to the sea.

## The pictures

- `relief-dome.png`, `relief-ridge.png`: rows: today's ground, the tree (red) and its field, the grown ground.
- `slant-dome.png`, `slant-ridge.png`: from 35 degrees off the first beach, today's above.
- `huge.png`: the 2.9 km pine fells island, today's and grown (its tree at 3.8 m cells).
- `streams.png`: the grown islands' streams from 0.005 km2.
- The real islands: `../1116-slope-faded-bumps/kauai.png`, `moorea.png`.

Honestly: the grown islands read as dissected high ground with spurs and valleys, which no made island has now; but
the summits keep straight trunk lines from the first 24 x 24 grid, the smallest island (129 m) reads as a crumpled
castle in the slant view, and none has Kauai's long parallel knife ridges and amphitheatre heads.

## What a Unity builder would still have to do

Lay the grown ground on two or three Dome and Ridge islands behind a flag (the plain part: `RidgeTree` into
`IslandShape`, grown once per island on the worker, 10 m cells for huge islands) and look from the boat at 1 to 3 km,
from a landing and from the summit, with the forest on: do the spurs read as land, do the straight trunks show, does
the trail still find its view. Before that, in the core: a finer first grid (48) or jiggled diagonals to take the
grid out, and the stream network (#1118) laid in the grown valleys.
