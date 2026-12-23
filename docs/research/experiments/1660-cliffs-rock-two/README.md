# #1660, second round: the faults left in the islands' broken rock

The first round is [`1660-cliffs-of-the-islands`](../1660-cliffs-of-the-islands/README.md): how the rock is laid, what it costs and what a Unity builder does. This
round changes only the rock. Nothing in Unity draws it yet.

**Look first at** [the foot at home](look-first-1-the-foot-at-home.jpg), [the organ pipes](look-first-2-organ-pipes.jpg) and [granite](look-first-3-granite.jpg).

Sheets 1 to 8: in each pair **left is the first round's rock, right is this round's**, from the same eye. 1, 2, 5, 6 are from 1 km and from 150 m; 3, 4, 7, 8 from the
foot and from the top. 1 to 4 at noon, 5 to 8 in a low sun. Odd sheets, from the top: seed 1's birds' city, home, seed 1's jungle, seed 1's pines, seed 2's stacks,
seed 2's cone. Even: seed 3's ice, seed 3's pines, seed 4's organ pipes, seed 4's thorn, seed 5's moor, seed 5's downs. The painter changed too (old faces paler, fresh
scars dark, a wet band and weed), so not every change of colour is a change of rock. The pictures are a small ray tracer's, judged by the builder's eye only.

## What was done about each fault

1. **The foot.** Cones poured along the foot (`CliffFoot`), taller under a gully, flatter at the toe; the surface is stones, each with a tipped top and a tone of its own
   (`HeapStone`); more loose stones, the big ones farthest out; grass only where the heap is old. Beside a kept tree it slopes down instead of making a sheer-sided hole.
2. **Faces a way climbs.** The way's own surface and a little over a metre under it stay; the rock for a few metres below is held but broken shallow; the rest breaks.
3. **Trees on a rim** stand on ledges cut to blocks, some lean out, and a lone one may go down with its block and lie on the stones (`CliffTrees`).
4. **Organ pipes** and the birds' city are basalt columns 2.1 m apart, whole or gone a drum at a time, with drums among the fallen stones.
5. **Granite** (pines): its own twelve walls, peeled in shells with rounded edges.
6. **Small stacks** break; their spires are held.
7. **The waterline**: a notch up to about 2 m deep, a wet band, weed (`CliffTide`).
8. **Repeats** (`e1660 coast <walls> <rock>`): the first try at varying the walls folded them at their edges and made mirrored emblems, seen at once in a map of
   depths. Now a wall runs on into a different one, is sheared, shifted and stretched more, and dents of the place's own are added.

The regular upright bars and much of the old cloth came from one mistake: the floor that protects the beach also claimed terraces and slopes near 45 degrees.

## Numbers, first round beside this one

| | first | now |
|---|---|---|
| kept places moved over 0.3 m, nine islands | 1 of about 46,000 | 0, not counting 53 trees gone down with the rim |
| outline moved on average, by island | 0.00 to 0.43 m | 0.09 to 0.82 m; **1.22 m on seed 3's pines** |
| outline at the worst twentieth, and at most | 0 to 3.6 m, 13.2 m | 0.7 to 6.0 m, 12.8 m |
| loose rock by the face | 0 to 38 m3 | 4 to 63 m3 |
| pits by the foot a body is caught in | up to 16.6 m2 | up to 6.7 m2 |
| a kilometre 60 m tall: plan + 4, 2 and 1 m grids, one thread | 2.8 s | 3.3 to 3.5 s |
| its triangles far, middle, near | 21,000, 72,000, 272,000 | 21,000, 73,000, 286,000 |
| the 0.5 m grid round the player | 633,000, slowest chunk 64 ms | 911,000, slowest 108 ms |
| shipped | 1.1 MB | 1.25 MB |
| basalt coast of 3 km: 32 m stretches with a twin over 0.8 alike, of 186 | 32, 0.93 at most | 22, 0.89 at most |

First-round figures were measured again on this machine, with its own program. Its README gave 0.23 to 0.93 m for the outline, over eight islands of its own choosing;
seed 3's pines are over that. Organ pipes cost most: 556,000 near triangles for a kilometre 60 m tall (417,000 before), and that whole island's plan
takes about 5 s, as it did before. Puddles under 130 m2 are no longer
kept (they made holes in the heap), so slightly fewer kept places are counted.

## What still gives it away

- Seed 3's pines: beside the street the old zigzag folds still show, and its outline moved most.
- One comb of upright slots in the jungle's wall at 150 m.
- Small teeth along some thin ledges; a few chips that float on the skyline (the birds' city, the ice).
- Sandstone still repeats most: 51 of 186 stretches have a twin over 0.8. More walls would help; there is room for them under 2 MB.
- From far off the small stacks look nearly as before.
- Columns are left out of the 2 m and 4 m grids, so they appear as the player comes near.
- The heap's stones are the skin's facets 1 to 2 m wide with loose ones on top; there is no gravel.

## For the Unity half

The public names are as they were. New: draw a tree by `CliffTrees.Now`, not by its foot alone; `CliffsKept.RockOf` can now answer `columns` and `granite`, and `WallSets.Of`
knows both; heap triangles carry a tone a stone and `young` (0 is old and grassed); `CliffTide.Wet` and `Weed` for the shader; `CliffStones.Cut` has four more shapes.
