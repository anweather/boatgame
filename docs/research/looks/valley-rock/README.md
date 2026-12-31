# The valley's rock, a third way (#1770)

Behind `-river-to-follow -worn-valley` together, off by default. Worker 585, 2026-12-30.
Drawn by the ashore bench with the game's own shaders, from the rock a player's game would make. **Nobody has opened this in Unity or walked it, and no frame rate is measured.**

## Choose from these

Each picture was drawn at 1920x1080 from the same eye. The first three are the last branch as it stood; only the fourth is new.

![](1-from-the-lake.jpg)
![](2-from-the-boat.jpg)
![](3-at-the-fall.jpg)
![](4-over-the-bends.jpg)
![](5-at-5-m-from-a-wall.jpg)

At the wall, today's picture stands on today's slope at the same spot: the ground there is 11 m higher, and today it has no wall.

Two more of the third way, the great cliff from the meadow and the crag over the spring:

![](6-the-great-cliff-and-the-crag.jpg)

## What a stranger said

An agent told nothing ranked the four in every sheet. That was before the last change, which was made for the two views the third way lost; **nobody has ranked them again since.**

| View | Best to worst |
|---|---|
| From the lake | without layers, third way, in layers, today |
| From the boat | **third way**, without layers, in layers, today |
| At the fall | **third way**, without layers, in layers, today |
| Over the bends | without layers, third way, in layers, today |
| 5 m from a wall | **third way**, in layers, without layers, today |

So the third way was best from the sea and near by. From far off its many blocks were restless where the rock without layers is calm.
The last change made the blocks of the thin flows greater and their steps lower. It helps; from the lake the right-hand peak is still busy.

## What it is

- **The flows.** One wall of columns about 38 m thick, one of 23 m, and between them flows of 3 to 10 m that are broken stone. They tilt by about five degrees, and
  the thin ones pinch out. Gullies cut through all of them, and in places the front of a flow has fallen away. Some ledges are green, most are bare.
- **The columns** break off in whole lengths and step back, as basalt does. The far rock is the same rock in greater blocks.
- **The fall's walls** are columns of that basalt, in its colour, with worn edges, cracked across, wet and mossy near the water. No facets are left.
- **The crag** over the spring is a tower of columns, up to 19 m higher, with a bare top. It shows over the fall and from the bends.
- **Nobody is held.** The last round's test finds no place. A program looks at the whole mountains, finds each place that would hold a player and fills it with
  fallen rock (903 small fills), then looks again until there is none. It could do the same for the rock without layers and its 57 clefts.
- **The file** `rock.bin` (1.9 MB) is made for this rock.
- **No other island changes.** Another may ask for such flows later: they are a page of numbers (`LayerPage.UnlikeFlows`).

## What it costs

- The wait: the rock's part took 2.4 to 3.8 s where the last branch took 1.8 to 2.8, on this slow machine, measured before the last two changes. So about half a second to a second more.
- Rock always held: 61 thousand triangles, where it was 49. Rock near the eye from the boat: 136 thousand, where it was 124. The most seen was 488 thousand, close under the crag.
- The new paint is a word of its own (`_ROCK_FLOWS`), compiled only for a rock that asks. The cliffs' shader has one form more to build.

## What is not right, worst first

1. No frame rate, and never seen in Unity.
2. From the lake and over the bends the right-hand peak is still a field of blocks, calmer than it was but not calm.
3. The ground at the cliffs' feet is hard-edged green and grey shards. All three strangers named it. It is the fallen rock every island has, so it was left.
4. The fall's water looks like a flat sheet close by, and a dark sliver of wood pokes through the pool's foam. Neither was touched. The new columns leave the fall narrower.
5. At 5 m a few nicks and one or two dark slots are left between columns, and the red layer looks painted on.
6. The columns at the fall are neater than the cliff behind.
7. This rock has no fresh pale rockfalls, which other cliffs have and which now and then drop stones in play. A stranger took the one seen from the sea for a fault.

## What comes next

- The user chooses the rock.
- The PC: `-river-to-follow -worn-valley`, the frame rate in the meadow, on the beach and under the crag, and a walk from the landing over the fall to the crag.
- If this one is chosen: the ground at the cliffs' feet, for every island, and the fall's water close by.

## Checks

Passed on the last state of the code: the valley and its worn mountains 38, the stone's layers 97, the valley and river on the raised island 31. All 79 assemblies compile, and the cliffs' shader by the newer compiler. Lint: no errors.
Passed before the last change, which moved this valley's rock alone, and not run again: broken cliffs and rivers 64, island plants and broken cliffs raised 34, and every island raised with the switches off
the same to the bit, 60. Unity's older compiler took both shaders before that change, which altered three numbers in one. It needed up to 233 s for a form of the cliffs' shader here, with other work running, where 60 is the limit; the slowest were older forms.
Not run: the rock's long tests over many seeds.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --river --worn --cliffs --layers --played --eyes "20:-212:1.7>70:60:25,250:-300:1.6>265:-130:22,r0:104:4:1.7>0:83:0:2.4,60:-60:60>112:75:0,@389:10.2:-29>384:14:-19,@60:30:95>-5:62:180,@128:48:200>122:66:262"

An eye that begins with `@` is a place in metres, height over the sea included. The other three ways are drawn from the last branch, `6e7312ee`: with these words in layers,
without `--layers` the second, without `--river --worn --cliffs --layers` today, whose fall is `@114.77:15.97:137.25>112.23:22.06:158.68` and whose wall is `389:-29:1.7>384:-19:0`.
After a change to this rock, in this order:

    dotnet run --project core/Experiments/E1770 -c Release -- worn-chokes unity/Assets
    dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle
