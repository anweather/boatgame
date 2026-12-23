# #1660: broken rock for every island's cliffs

**Verdict: take it, by walls made beforehand (way A).** Every steep face of the made islands, the home island and the birds' cliff city goes from draped
cloth to broken rock, in 2.4 to 3.4 s of one thread for the worst kilometre of cliff 60 m tall. It is behind `-broken-cliffs`, off. Nothing in Unity draws it yet.

![From the sea](1-from-the-sea-noon.jpg)

Each row is an island; each pair is before and after, from the same eye. Sheets 1, 2, 5 and 6: from 1 km and 150 m. Sheets 3, 4, 7 and 8: the beach under the wall and the
top looking down. 1 to 4 at noon, 5 to 8 in a low sun. Rows of 1, 3, 5, 7: seed 1's birds' rock, home, seed 1's jungle, seed 1's pines, seed 2's small stacks, seed 2's
smoking cone, seed 3's ice. Rows of 2, 4, 6, 8: seed 3's pines, seed 4's organ pipes, seed 4's thorn, seed 5's cone, seed 5's downs, seed 5's moor.

**Look first at** home (`s1-home`), the birds' rock (`s1-birdmount-538116080`) and seed 5's moor (`s5-moor-535887968`).

The pictures are the ray tracer's of #1661: light, sea, trees (cones) and colours are stand-ins, not the game's shaders. They were judged by the builder's eye only.

## The two ways

| | A: made beforehand | B: made on the spot |
|---|---|---|
| what | twelve walls a rock, 64 m square, by the falling of #1661, without its settling | the same falling on coarser blocks, twelve walls for this island alone |
| time as an island is raised | none (read once) | 1.13 s a wall at A's blocks, 0.35 at 1.5 times as long, 0.18 at 2, 0.08 at 3 |
| shipped | 1.1 MB (basalt 444 KB, chalk 425, sandstone 250) | nothing |
| looks | the finest | at 2 times nearly as good from the sea; plainer and boxier at the foot |
| the same on every machine | yes, as far as could be tried here | not sure: its cracks and noise use sines |

A wall of its own for every place, with no set, would be some 27 walls a kilometre: 30 s at A's blocks, 5 s at 2 times. So B only fits as a set of its own per island: 2.2 s
at 2 times. A was chosen for the fineness at the foot and for being the same everywhere. B stays possible with the same code (`WallMaking`), if the user would rather no two
islands share a wall. Sheet 9 has them side by side: in each pair A is left, B (2 times) right.

## How it is laid

1. **Where:** ground of the drawn grid steeper than 55 degrees somewhere and at least 6 m high, with what joins it down to 48 degrees (`BrokenCliffs`).
2. **How deep behind the old face** a place lies: the exact distance to the grid's steep triangles, smoothed, so the grid's folds go.
3. **Which wall:** the island is in cells of about 40 m, each facing its own way with a wall of its own, mirrored, lifted and stretched by the seed, never the same as the
   cell beside it; between two cells a gully or a step. Walls stack for tall cliffs. Low cliffs get smaller blocks, very tall ones larger, and some stretches stay whole.
4. **What is spared** (`CliffsKept`): the ground under ways, sites, landings, water, fields, a city's level ground and each tree, on a footing that widens downward; crests.
5. **The foot:** scree at 34 degrees, noisier and higher in fans, rising to the wall behind; pits filled with it; stones (`CliffStones`), the biggest farthest out.
6. **The skin** (`BrokenSkin`) in chunks at any grid, flat faces merged (`FlatFaces`), each triangle knowing its bed, its scar and how lately it fell.

Rock by biome: chalk for the downs and home (as #1661 drew it), sandstone for thorn, basalt for the rest in the biome's own colour. Granite is left out: nothing rounds its edges.

## What it costs (seed 1's jungle, one thread of a cloud machine, .NET 8)

| | for the steepest 500 m square (160,000 m2 of wall) | a kilometre 60 m tall |
|---|---|---|
| the island's plan, once | 0.77 s | the same |
| 4 m grid, far | 0.56 s, 57,000 triangles | 0.21 s, 21,000 |
| 2 m grid, middle, and the solid | 0.95 s, 192,000 | 0.36 s, 72,000 |
| 1 m grid, near | 4.1 s, 726,000 | 1.55 s, 272,000 |
| 0.5 m grid, only round the player | up to 47 ms a chunk of 16 m | 633,000 if all were made |

7 MB is held besides the triangles; the peak was not measured. Merging takes off a third at 1 m and over half at 0.5 m. The brief's 4 s holds for a kilometre 60 m tall
with the 4, 2 and 1 m grids made; a kilometre 160 m tall at 1 m would take about 6 s, so make the 1 m grid only near the player. Unity's Mono was not measured and is likely slower.

## What must not change, measured (`e1660 held`, eight islands)

- **Kept places** (trees, ways, sites, landings, water): of about 37,500 on broken ground, one moves over 0.3 m: a point on the lip of home's falls.
- **The outline:** moves 0.23 to 0.93 m on average, 1 to 6 m at the worst twentieth, up to 13 m in one place. That is more than the hair asked for; see the pictures.
- **Hanging rock:** 2 to 23 m3 round the face looked at, 104 m3 on seed 5's cone. The skin drops a loose piece that lies whole in one chunk.
- **Caught:** between stones, nowhere found. In pits on the wall a body could fall into and not jump out of (1 m): none worth the name on five islands, 4 to 17 m2 on three, 6 to 10 m up.
- **The same to the bit:** made twice, in two orders, and with the processor's vector instructions off, held by a digest in `BrokenCliffsTests`. Not tried on another kind of
  processor. Rock or air is decided in whole numbers; the rest uses only + - x / and square roots; heights and kept places are snapped to 1/64 m first, points to 1/256 m.
  What could still differ: a compiler that joins a multiply and an add into one step (Apple's processors under IL2CPP), and the islands' own height maps, which use sines.

## What still reads as cloth, or is wrong

- **Faces a way climbs** (seed 3's pines: a street winds up to a tower) are spared almost whole, so the old folds stay.
- **Small stacks** (seed 2) break little: their crests and landings are spared.
- **The scree** close by is smooth and ribbed between its stones, most of all where it rises behind the foot (seed 1's jungle).
- **Trees on a rim** stand on stepped blocks that look a little like chimneys.
- **Small teeth** along some cracks and between two cells; hairline gaps where two grids meet, which need a skirt.
- **Organ pipes** are blocks, not columns. No notch or wet band at the waterline but the painter's.
- The same twelve walls come round on a long coast. I did not see a repeat in the pictures, but nobody searched for one.

## Next, for a builder with Unity

1. A raising step like `CliffsStep` and `CliffRockStep`: `CliffsKept.Of` or `OfHome`, then `BrokenCliffs` with `WallSets.Of(StreamingAssets/Cliffs, CliffsKept.RockOf(biome))`,
   if `BrokenCliffsSwitch.On`. Leave the grid's cells in `hole` out of the ground's mesh and collider; stream `BrokenSkin.Chunks` at 4, 2, 1 and 0.5 m, with a skirt.
2. The 2 m skin as the solid far off and the 1 m skin within 40 m; each stone of `CliffStones` over 0.45 m its own convex solid. `BrokenCliffs.Top` for feet and things.
3. `CliffRock.shader` from each triangle's bed, scar and age; then the frame rate, and Mono's seconds.
4. Birds and creatures read the height map, which has not moved: seat the birds on `Top`, or they sit up to some metres off the new ledges.

## Rounds

1. Everything at once: the falls bite, but heaps climb the face and rim trees hold the whole wall. 2. Depth from a smoothed face: rock at last. 3. Holes in the beach, stones.
4. Seven islands in colour: the moor in patches. 5. Slopes joined, trees on footings. 6. Low cliffs break small. 7. Home: shingles from 1 km. 8. Larger blocks on tall faces,
quiet stretches. 9. Measured: kept ground was moving; fixed. 10. Crests held, so stacks stop floating. 11. Pits filled, a crater lake's bed mended.

## Again

```sh
dotnet run --project core/Experiments/E1660 -c Release -- look unity/Assets/StreamingAssets/Cliffs out 1:home,1:birds,1:537591792 --eyes 0123 --light noon,low
```

`bake <folder> <rock>`, `held <walls> <seed:key,...>` and `census` do the rest; a set is made again only if its file is not there. The times:
`dotnet run --project core/Islands -c Release -- broken-cliffs <walls> <seed:key>` (way A) and `-- wall-making <rock>` (way B).

## The islands' own digests

With the switch off nothing of this is called, and no island moves: the great cities of seeds 1 to 20 and the home islands of seeds 1 to 10 raise to the same digest
(`RaisedTheSameTests`) at the merge this branch starts from (ff27298d) and after all of it. Those digests are **not** the ones develop keeps: merging
`chore/T162-e-cliffs-that-break` into develop changed them before any of this was written, and seed 1's near isle with them. Six other tests fail on that branch by itself: the
evening's rain (seeds 1 to 3), a village maker naming a ground's type, a settlement's way through a wall, the firewood's lee. Whoever merges has that to look at first.
