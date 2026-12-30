# The ground at a cliff's foot, and falling water close by (597)

Behind `-cliff-feet`, off by default. 2026-12-30. Drawn by the ashore bench with the game's own shapes and shaders.
**Nobody has opened this in Unity or walked it, and no frame rate is measured.** No stranger has ranked the pictures.

## Look at these

Left is today, right is with the switch, from the same eye.

![](1-the-valley-isle.jpg)
![](2-the-dry-table-island.jpg)
![](3-in-the-surf.jpg)
![](4-three-falls.jpg)
![](5-in-a-low-sun.jpg)
![](6-beside-a-photograph.jpg)

At full size: `foot-full-size.jpg`, `fall-full-size.jpg`.

## Where the faults came from

- **The shards, first half.** It is no skirt that hides a join. The loose heap under a cliff was shared out among flat plates, each tipped its own way (`HeapStone`).
  Each plate had one colour, and was green or grey by its tilt. So the edges were as hard as the triangles.
- **The shards, second half.** The green and grey points on the lawn came from another rule: near a cliff, turf under 4.5 m was turned to bare wet rock one triangle at a time (`RimTurf`).
- **The dark sliver in the pool is not wood.** It is a slit in the water. A coarse 2 m square of the sheet lay beside half-metre ones; the boil lifts the fine corners and not the coarse edge, and the dark bed shows between.
  This is put right for everybody who has `-river-to-follow`, with the switch or without.

## What it is now

- **The heap** is one soft slope. Soil, grass, grit and pebbles are painted by the dot, so the grass ends in a torn soft edge. The grass has the colour of the island's own lawn; on the dry island it is straw and there is hardly any moss.
- **The blocks** are whole, with worn edges, sunk in the ground. The great ones lie at the toe, up to 4.5 m out on the lawn and in the surf, wet to the tide's line. Small ones and grit lie close under the rock. Moss grows on tops and shaded sides, ferns and bushes here and there.
- **A fall** leaves the lip as clear water, then tears into ropes and drops with the rock seen between. The pattern stretches as the water quickens. A ledge kicks it outward. It ends in a boil with a little mist. A thin fall has three ropes, a great one nine.
- The pool under it is white where the water strikes and clears outward; before, it was white all over. The flat piece of water that stuck out over the lip is gone.

## What it costs

Triangles of the heap and its stones, in thousands, at the same eye:

| Place | 5 m | 20 m | 80 m |
|---|---|---|---|
| The Valley Isle | 74 → 66 | 67 → 61 | 45 → 38 |
| The dry island | 51 → 45 | 53 → 47 | 34 → 30 |
| The jungle island, from the sea | 137 → 104 | 113 → 89 | 78 → 60 |

All the rock drawn is 5 to 15% less at each of the sixteen eyes counted.

- **The wait** until the Valley Isle stands: its rock took 1.5 s where it took 1.0, on this machine. A piece of rock made as one comes near takes no longer.
- **A dot of a fall** costs 990 sums where it cost 674, with the same 9 texture reads; a dot of mist 477. And they lie over each other, a veil, the ropes and the mist. So **a whole fall costs three and a half to four times what it did**.
  At 5 m from the widest one that is as if today's fall covered three quarters of the picture. Counted, not timed.
- Off, nothing of it is compiled into what is drawn. The cliffs' shader has two forms more to build, the river's one.
- Unity's older compiler takes them all. It needs 175 s for the cliffs' form with layers and 91 s for the one without; today's form with layers takes 105 s here. The limit is 60, which today's breaks too.

## What is not right, worst first

1. No frame rate, and never seen in Unity. The fall's cost is the thing to look at.
2. Fresh pale rockfalls still meet the green heap in a hard line (first picture, 5 m).
3. Close by, the painted grass is a blur beside the lawn's real blades, and a triangle of true lawn shows in it here and there.
4. A few small dark chips of cliff are left lying in the green.
5. The middle-sized stones are too even in size and spacing.
6. In a low sun the three falls stand mostly in their gorges' shade. Where the sun reaches a strand it turns warm white; no fall was found with the sun behind it, so that light is written and not seen.
7. A great block on the lawn keeps its middle clear of trees and paths, not its whole width. One stands close beside an acacia on the dry island.
8. Not touched: cliffs beside a worn gorge, the Evening Door, and the falls that are not a river's (home's, the forest island's, the brooks').
9. The green and grey zigzag high on the dry island's slope is in both pictures. It is that island's own coarse ground.
10. One photograph only. Wikimedia Commons turned most searches away (too many requests), so there is none of a cliff's foot. Looked for: "talus slope", "scree boulders cliff", "boulders foot of sea cliff".

## What comes next

- The PC: `-river-to-follow -worn-valley -cliff-feet`; the frame rate 5 m from the falls at 112:158 and 0:-1018, and under the cliff at 292:-116 (metres from the isle's middle).
- If the falls are too dear: leave the veil out behind the ropes, or the ropes past 30 m.
- Then the seam of pale and green, and real grass on the heap.
- The valley's rock of the third way (`feature/1770-valley-rock`) is not in this branch. The switch works on the heap, not the wall, but the two have not been drawn together.

## Checks

Passed on the last state: the blocks 9, the torn falls 5, broken cliffs 20, cliff pieces 9, the cliffs' stream 5, stone in layers 85, the river to follow 17.
Passed before the last changes of numbers and not run again: cliffs raised 20, island rivers 18, a river near by 7, walked by a body 2, no stone in the air 14 (one skipped itself), fresh scars 7, cliff feet 2.
All 87 assemblies compile, both shaders by the newer and the older compiler. Lint: no errors. Not run: the long tests over many seeds.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --cliffs --layers --river --worn --cliff-feet --eyes "foot2:5:1.7,foot2:20:1.7,foot2:80:3,fall0:5:1.7,fall1:5:1.7,fall2:4:1.6"

The other two: `537329568` with `foot1:5:1.7,...` without the river; `537460720 --river --hour 15` with `surf3:5:2,...`. The heaps are ranked anew with the switch, so draw today's picture from the coordinates in the first run's `scene.json` (`--laid <folder>`), as `at<x:y:z>><x:y:z>`.

Photograph: "Sgwd yr Eira waterfall, Brecon Beacons National Park" by Tomrobsonphoto, Wikimedia Commons, CC BY-SA 4.0, cropped here; `6-beside-a-photograph.jpg` is under the same licence.
