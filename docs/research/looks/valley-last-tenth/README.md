# The valley, the last tenth (#1770, #1756)

Behind `-river-to-follow -worn-valley` together, off by default. Worker 573, 2026-12-30.
Drawn by the ashore bench with the game's own shaders. **Nobody has opened this in Unity or walked it, and no frame rate is measured.**

## Look at this first: the rock was judged in a look players do not get

![](0-the-rock-both-ways.jpg)

The bench never drew the cliffs' layers. A player's build has them on by default (`-cliffs-in-layers`), and with them the
mountains are dark columned basalt in steps, not the brown broken rock of the last round's pictures.
This was so before this round; only the bench hid it. It now draws both (`--layers`). Every "now" below is what a player would get.
**The user has to say which of the two the valley is to have.** Everything else in this round is the same in both but for two things:
in layers nobody gets stuck, without them 57 places still trap a player; and the rock's file, which shortens the wait, is made for the layers alone.

## The sheets: today, last round, now

| | |
|---|---|
| ![](1-from-the-sea-150-m.jpg) | ![](2-over-the-bends-60-m.jpg) |
| ![](3-the-two-summits.jpg) | ![](4-an-old-arm-in-the-meadow.jpg) |
| ![](5-the-lake.jpg) | ![](6-the-beach-from-a-boat.jpg) |
| ![](7-the-fall.jpg) | ![](8-the-crag-from-behind.jpg) |
| ![](9-from-the-west-130-m.jpg) | |

The last round's list of eyes was not written down. The fall and the bends are its very eyes; the other seven were chosen anew, and all three rows were drawn from them.

## What a stranger pointed at, one by one

1. **The boulder over the fall: gone.** The river's last round stopped the pool from digging away the lip of its fall. Two great bed stones
   that had lain sunk there then stood on the lip. Now no stone over 30 cm lies across a lip, and two tests hold it: one for the river's stones
   at every fall, one that nothing the valley plants stands in or over the water but lilies and reeds.
2. **The smooth slab and the comb: broken rock.** The slab was an old bank beside the upper fall that the fall's rock did not reach; the rock now follows
   such a bank to its end. The crag is carved by the same rule as the mountains beside it, so it is lower and no longer a wall of its own.
   The rock at the falls is made anew, in blocks. A test walks the river up and down past it; it caught two blocked ways while this was made.
3. **The black boulders: rock's own colour.** The planted ones were simply painted too dark. The blocks on the shore were black because the cliffs' wet
   band stands 2 m high, as on an open coast; by this still lagoon it is a hand high.
4. **The moss cushions** were ant hills. They are half as high, ragged, of the turf's green, and far fewer.
5. **Flowers and seed heads:** daisies with five petals and a yellow heart, round poppies, thin nodding seed heads. The three together are
   351 triangles close by, where they were 363. Other islands with these plants get the better forms too.
6. **The cleft: closed, with 16 more.** A program looked at every half metre of the mountains for places one can drop into and not jump out of.
   17 spots are now left uncarved. The test finds none left a metre wide, with the rock in layers.
   **Without layers there are 57**, the largest 110 m² and 9 m deep at 220 east, 198 north; none of those was closed.
7. **Cost and wait:** below.

## The walk, every 40 m

![](10-the-walk-every-40-m.jpg)

The dullest were 40 m (bare water and sand), 160 m (a bare bank) and 240 to 280 m (reeds in one's face).
The beach has more and greater driftwood, the bank has gorse, foxglove and bracken, and the reeds are lower and stand in the water, so one sees the lake.

![](11-the-dullest-places-mended.jpg)

## What it costs

Worked out, not measured, as the game would hand it over: far trees as its pictures of two triangles, but nothing left out for standing behind a hill.
Ground, grass, water, the river's own stones and shadows are not in it.

| From | Plants | Draws | Trees as pictures | Cliffs | Pieces of cliff |
|---|---|---|---|---|---|
| the meadow | 230 thousand | 93 | 9418 | 230 thousand | 356 |
| the beach (the landing) | 202 thousand | 109 | 16853 | 201 thousand | 304 |
| the sea, from a boat | 92 thousand | 69 | 12888 | 124 thousand | 213 |
| the sea, 150 m up | 48 thousand | 29 | 20870 | 71 thousand | 143 |

The dearest kinds, in thousand triangles: in the meadow reeds 52, alders 39, bluebells 33, ashes 17, meadow grass 14; on the beach reeds 29, meadow grass 25, dune grass (marram) 25, driftwood 17, alders 16; from the boat alders 11, ashes 11, boulders 10, dune grass (marram) 10, reeds 9.
The cliffs count every piece, in the picture or not, so the game should draw fewer. Bluebells and reeds were thinned by a third.

**The wait:** the first is 1.5 to 1.8 s over today's, where it was 2.1 to 2.5. The rock comes from `rock.bin` (1.9 MB) beside `worn.bin`.
The very first island after a program starts still costs 2.0 to 2.2 s more, on this slow machine.
The file is used only with the rock in layers; without them the rock is worked out as before.

## What is not right, worst first

1. The rock's look is undecided, as said above.
2. No frame rate, and never seen in Unity.
3. The rock at the great fall is good from the pool, but from a few steps its blocks show straight edges, and it is another rock than the columns behind it.
4. The crag no longer stands up as a landmark of its own over the spring.
5. A few planted boulders still look plain from close by.
6. At 120 m the walk passes close under an overhanging bank, which is very dark.
7. From the west one white dot is left between two finenesses of the rock.

## What comes next

- The user: the rock in layers or not (picture 0).
- The PC: `-river-to-follow -worn-valley`; the frame rate in the meadow and on the beach, and a walk from the landing over the fall to the crag.
- If the rock is to be without layers: its 57 clefts closed and a file for it.

## Checks

All passed, on the last state of the code: the valley and the river 41, the river near, the river walked by a body and the islands' rivers 28, brooks 19,
island plants and broken cliffs raised 34, and every island raised with the switches off the same to the bit, 60.
Before the last mends of the fall's rock, and not run again: plants' shapes 29, stone layers, worn mountains 12, everything new 16.
Lint: no errors. All 79 assemblies compile. The two shaders touched compile, by Unity's older compiler too;
one variant of the cliffs' shader, that of the city above the clouds, took it 84 s here, where 60 is the limit. This round added a few sums to it; before them it was not timed.
Not run: the rock's long tests over many seeds.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --river --worn --cliffs --layers --played --eyes "520:-560:150>120:0:20,60:-60:60>112:75:0,100:-150:30>115:200:70,-60:-40:1.7>-30:160:40,20:-212:1.7>70:60:25,250:-300:1.6>265:-130:22,r0:104:4:1.7>0:83:0:2.4,110:330:75>125:255:45,-420:120:130>0:180:50"

Leave out `--layers` for the rock as it was judged, `--river --worn --cliffs --layers` for today.
After a change to the valley's ground, its river or the cliffs' rules, make the rock's file again:
`dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle`; `ValleyLifeTests` says when.
