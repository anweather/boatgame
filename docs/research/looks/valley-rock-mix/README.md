# The valley's rock, the best of two (#1770)

Behind `-river-to-follow -worn-valley` together, off by default. Worker 596, 2026-12-30.
Drawn by the ashore bench with the game's own shaders, from the rock a player's game would make. **Nobody has opened this in Unity or walked it, and no frame rate is measured.**

## Look at these

The same eye in all four pictures of a sheet, each drawn at 1920x1080. The mix is at the bottom right.

![](1-from-the-lake.jpg)
![](2-from-the-boat.jpg)
![](3-at-the-fall.jpg)
![](4-over-the-bends.jpg)
![](5-at-5-m-from-a-wall.jpg)
![](6-the-great-cliff.jpg)
![](7-the-crag.jpg)

The mix alone, close to the great fall and along the river between the fall and the crag:

![](8-the-fall-close-and-the-river-above-it.jpg)

The older pictures in sheets 1 to 5, and the third way in 6 and 7, are cut out of the last round's sheets. "Today" and "without layers" in 6 and 7 are drawn new.
In sheet 7 "without layers" stands on the last round's higher crag, which the ground still has.

## What is right

- **The mountains** are the rock without layers, unchanged: a test compares the two place by place. The clefts that held a player are filled by the last round's program (604 small fills), and its test finds none left.
- **The crag over the spring** stands in columns, some broken lower. A column is wholly in the harder rock or wholly out of it, so the two rocks meet along a crack.
- **The fall's walls** stand in sets of a few columns. About a third of the columns lean, some have lost their upper part together, and single ones are stumps. Ferns grow where one broke off beside a taller. Three have fallen, their ends in the pool.
- **The water has its full width again.** The third way's columns stood in it, here and at a small fall higher up.
- **By the river between** are low outcrops of the same columns. No bank tree grows through them. The old ledges at the crag's foot are gone, because the crag's own columns stand there.
- **The colours** are near each other, the columns a little darker.
- **At 5 m from a wall** the dots are soft grain now, and the green is moss in patches that fade out.

## A fault found on the way, mended

On the second start of the game on this valley the island would have failed to be made. The rock read from its file (`rock.bin`) was written to the player's own folder with parts missing, and reading that back threw an error.
The code at fault was there before this round, so **the last round's branch probably has it too**; that was not tried. A test holds it now, and three starts in a row were run.

## The two older ways

Each by one word beside the two switches: `-valley-rock-plain` (without layers) and `-valley-rock-flows` (the third way). Two differences from the pictures of the last round:

- `-valley-rock-plain` has its clefts filled with the mix's fills. The "nobody is stuck" test was not run on it.
- `-valley-rock-flows` has the new leaning and fallen columns at the falls too.

Neither reads the rock from a file, so both take a little longer to start. When the user has chosen, the other two and `ValleyChokesOfFlows` can go.

## What it costs

| | the third way | the mix |
|---|---|---|
| rock always held, triangles | 60 thousand | 54 thousand |
| cliffs seen from the boat, triangles / draws | 136 thousand / 214 | 133 thousand / 226 |
| cliffs seen under the crag, triangles / draws | 488 thousand / 531 | 473 thousand / 658 |

- Fewer triangles, but up to a quarter more draws. Whether that costs frames is for the PC to say.
- The rock's part of the wait was 0.8 to 0.9 s here once warm, 2.4 s the first time.
- The paint is a word of its own (`_ROCK_KNOT`), compiled only for a rock that asks: one form more of the cliffs' shader to build. No other island asks for it.

## What is not right, worst first

1. No frame rate, and never seen in Unity.
2. To the right of the crag, by about 175 east and 235 north, is a dark pit with a ragged edge of turf over it. It is in the rock without layers too, so it was left; it belongs with the ground at the cliffs' feet.
3. To the left of the crag the older rock has a large square-edged hollow. It is that rock's own shape.
4. The crag's columns are all upright. Only the river's columns lean.
5. Close by, one or two flat faces of the older rock still show a faint straight edge in the green.
6. The fall's water and the ground at the cliffs' feet are as they were: another worker has them.
7. No stranger ranked the pictures this time.

## What comes next

- The user chooses the rock.
- The PC: `-river-to-follow -worn-valley`, the frame rate in the meadow and under the crag, and a walk from the pool up the river to the crag. Start it twice.
- If the mix is chosen: the mended close paint would suit every island's rock without layers. It is kept to this valley now, so that no other island changes.

## Checks

Passed on the last state of the code: the valley, its mountains and the new rock 46; the river walked and broken cliffs raised 30; the assemblies compile as Unity would, and the cliffs' shader by the newer compiler; lint, no errors.
Unity's older compiler took the new form in one set of words, the usual light and shadows, for Windows and the Mac: 60 and 64 s here with other work running, where 60 is the limit. Its other sets, dark places among them, were not tried.
Passed before the last tidying, which moved code and left three pictures the same to the dot: broken cliffs and the river 40, rivers and made looks on raised islands 60 (30 of them run again since), the switches 27, the shader's forms 10. Passed earlier still: the stone's layers and the isle's dress, among 122.
Not run: the rock's long tests over many seeds.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --river --worn --cliffs --layers --played --eyes "20:-212:1.7>70:60:25,250:-300:1.6>265:-130:22,r0:104:4:1.7>0:83:0:2.4,60:-60:60>112:75:0,@389:10.2:-29>384:14:-19,@60:30:95>-5:62:180,@128:48:200>122:66:262,@96:40:176>104:33:206,@104:22:147>112:19:158"

With `--valley-rock plain` or `--valley-rock flows` for the older ways. After a change to this rock, in this order:

    dotnet run --project core/Experiments/E1770 -c Release -- worn-chokes unity/Assets
    dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle
