# The Valley Island as one place (#1770, with #1756)

Behind `-river-to-follow -worn-valley` together, off by default. Worker 558, 2026-12-30.
Every picture shows today, the river and the mountains as they stood before this work, and the valley now.
They are drawn by the ashore bench with the game's own shaders. **Nobody has opened this in Unity or walked it.**

| | |
|---|---|
| ![](1-from-the-sea-150-m.jpg) | ![](2-over-the-bends-60-m.jpg) |
| ![](3-the-two-summits.jpg) | ![](4-an-old-arm-in-the-meadow.jpg) |
| ![](5-the-lake.jpg) | ![](6-the-beach-from-a-boat.jpg) |
| ![](7-the-fall.jpg) | ![](8-the-crag-from-behind.jpg) |
| ![](9-from-the-west-130-m.jpg) | |

## What is right

1. **The floor.** It is no longer a lawn. The land came first: low terraces, old arms the river left, and aprons
   where the walls end. It is only ever raised, and the river, the shore, the places and the landings stay where they were.
   Growth then follows from it: alder and willow by the water, groves at the foot of the slopes, meadow between,
   bracken and boulders where the scree ends, rushes in the damp hollows, deer tracks down to the ford.
2. **The walls.** Turf, ferns and small trees stand on the ledges and in the gullies. The thin falls after rain
   (they existed, #1748) now run down the broken rock.
3. **The beach.** The sand meets the grass in a soft broken edge with dune grass. The saw teeth came from this
   island's own file, so no other island had them and none was changed.
4. **The lake.** Blue, with the sky in the deep water and the bottom in the shallows; reeds and water lilies.
5. **The crag.** From behind it is broken rock with trees, not a smooth comb.
6. **Fire** burns on the ground that is walked on, and not on the river.

Two faults of the worn mountains were found on the way and mended. Both were there before this work:

- **Sky through the hill.** Beside a tall cliff the rock was carved deeper than the ground was cut away, so from the
  west one looked under the turf and out the other side. This was so along 15 % of the rock's edges before this work
  and 18 % with it; now it is 9 places in 15,700, one of them deep. The check for holes looks straight down and could not see it.
- **A second start raised another island.** The rock's kept file forgot which places the rock must leave alone:
  16,744 squares of ground cut away instead of 14,441, 87 of the extra ones by the river. Now the same both times.

## What is not right, worst first

1. **No frame rate was measured**, and there are many more trees. The bench hands over about 0.24 million triangles
   within 300 m and 0.36 million beyond from the meadow, 0.7 million from the sea; before, it was under 0.05 million.
   The bench does not use the game's far tree pictures, so the game should draw fewer. This decides whether it can be on.
2. **The first wait is a little over what was asked**: 2.1 to 2.5 s more than today, against 2 s. From the second start on
   it is 0.7 to 0.9 s more. The very first island raised after a program starts costs about 3 s more, measured here
   on a slow machine.
3. **The rock left of the fall is still partly smooth.** It is the river's own fine ground, which this brief may not change.
   The middle of the comb on the crag still shows a little for the same reason.
4. **A narrow dark cleft behind the crag**, about 1 to 2 m wide. It was hidden under the turf before. Somebody should walk it:
   a player may get stuck in it.
5. **By the river the turf's edge is left as it was**, so as not to open its bank.
6. Boulders look plain from close by. The stair-like edge in the shallows round the islet, and the black boulders and
   the pale scar on the shore cliff, were there before.
7. The whole island is planted by the new rule, not the valley alone.

## What comes next

- The PC: open it, walk the floor, the ford and the cleft behind the crag, and measure the frame rate in the meadow and from the sea.
- The river's worker (551): break the smooth rock left of the fall and the comb, in the river's own files.
- If the frame rate is short: fewer trees on the downs west of the mountains first; they are the least seen.
- To bring the first wait under 2 s, ship the broken rock's file with the game as `worn.bin` already is.

## Checks

- `dotnet test`: the valley's own tests 28 of 28, among them that nobody looks in under the turf's edge and
  that the rock read back is the rock made. Every island raised with the switches off is the same to the bit (60 of 60),
  broken cliffs raised 20 of 20, rivers 25 of 25, island plants 14 of 14, brooks 18 of 18.
- The rock's long tests over many seeds: 309 passed and none failed, but the run was stopped after 28 minutes before its end.
- Before the last mend of the rock's edges, and not run again: life first in the world 5 of 5, everything new 16 of 16, the valley's chemistry 60 of 60.
- `node tools/work/lint.mjs`: no errors. `node tools/check/unity-compile.mjs`: all 79 assemblies compile; the lake's shader compiles.
- The river's branch is taken in up to its READY, `e7828090`. That last push changed one file of the game (`IslandBrooks.cs`); after it the valley's own and the brooks' tests, lint and the compile were run again, the island tests were not.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --river --worn --cliffs --eyes "60:-60:60>112:75:0"

An eye is `east:north:height above the ground>` and what it looks at. Leave out `--river --worn` for today.
The wait: `dotnet tools/ashore-bench/build/laid/ashorelaid.dll worn-wait`, with `WORN_WAIT_KEPT=<empty folder>` for the second start.
After a change to how the mountains wear, make `worn.bin` again:
`dotnet run --project core/Experiments/E1770 -c Release -- worn-file unity/Assets/StreamingAssets/ValleyIsle`.
