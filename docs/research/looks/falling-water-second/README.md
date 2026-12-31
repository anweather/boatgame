# Falling water, second: ropes, a body, and where it lands (629)

Behind `-torn-falls`, off by default. 2026-12-30. Rounds 12 to 16, on from `../falling-water/` (620).
**Nobody has opened this in Unity, and no frame rate is measured.** It moves on the page `falling-water`: https://claude.ai/artifact/9d7VEJCvuiE5p2g1zFanSj (private).

## Look at these

![](1-in-the-games-own-valley.jpg)
![](2-beside-the-photograph.jpg)

## What it is now

- **The small falls have a body.** A few ropes of water, thick and thin, lean over and under each other. They are clear at the lip and whiten as they fall. Lumps and drops come off them.
- **Where it lands.** A splash and a low haze where each rope strikes, a boil under it, milky water round that, rings, and foam that drifts out in lines and turns in eddies. Between and beyond, the water is dark and clear.
- **The heavy curtain** has folds with shade in them, and its surface really stands out where a rope runs. In a great fall the ropes let go lower down and become veils.
- **More than one grain:** soft patches beside sharp ones, half see-through water, finer lumps in a great fall.
- **The rock walls beside a fall** are dark and shining.
- **The amber** is a little stronger. The grey cap at the thin fall's lip is now clear water that opens into ropes.
- The river away from falls is as it was: `RiverWater.shader` has only a new form of its own for this (`_RIVER_POOL`).

## What it costs

Counted, not timed, before the 5 m fall of the valley. For every dot of the picture, sums and picture reads. Round 11 was counted again from the same places.

| From | The fall, round 11 | The fall now | Its water and pool, round 11 | Now |
|---|---|---|---|---|
| 3 m | 322 and 7.0 | 413 and 7.3 | 1480 and 2.5 | 1381 and 2.9 |
| 5 m | 147 and 3.2 | 180 and 3.0 | 2122 and 3.7 | 1869 and 4.3 |
| 10 m | 47 and 1.0 | 54 and 0.8 | 2109 and 4.0 | 2087 and 4.2 |
| 40 m | 3.1 and 0.06 | 3.8 and 0.05 | 437 and 0.7 | 441 and 0.8 |

- **The aim for the fall itself is missed:** at 5 m it takes 23% more sums than round 11, where no more was asked. The reads are 6% fewer.
- **Fall and water together at 5 m are 10% cheaper in sums** (2050 against 2270), because the pool lost its dearest part. Together the reads are 6% more (7.3 against 6.9).
- The small lumps are out from 10 m on, as asked.
- The soaked rock's own cost is not counted.
- With the switch off none of it is made or compiled in.

## The strangers

Two at round 14 and two at round 15, each shown the drawn water and the photograph, unmarked. None saw round 16.

- **All four knew the photograph.** They gave it 9.5 to 10 of 10, and ours 3 to 5.
- They praised the bend over the lip, the whitening on the way down and the uneven curtains.
- What they faulted, nearly all of them: crumbs of one size with no fine spray, foam like a net, a landing too weak for the water. Round 16 was made against these three.

## Measured

- How many times longer than wide the bright shapes are at 5, 20 and 80 cm: 1.3, 1.7 and 5.5. The photograph gives 1.4, 1.1 and 1.5; round 11 gave 1.3, 1.3 and 5.2. So at 20 cm we are a little further from it than before: that is the ropes.
- Two seconds of the 5 m fall, 120 frames: its brightness swings by under 2 of 138, no frame jumps, and nothing repeats within the two seconds. Nobody has watched it at full speed on a real screen.

## What is not right, worst first

1. No frame rate, and never seen in Unity. The fall is dearer in sums than asked.
2. It still does not pass for a photograph. The spray between the ropes is too little, and close by the white can read as lace on a sheet.
3. The heavy curtain of the great fall still looks a little like cloth. No strands are thrown clear of its edge.
4. Close to the strike of a thin fall the foam is drawn out like a comb.
5. In the valley the rock behind the 5 m fall stands so near that it shows between the ropes as a lit pillar. That is the land, not the water.
6. The pool's foam is white even where the river is brown.
7. Loose stones beside a fall are not soaked, only the walls.

## What comes next

- The PC: `-river-to-follow -worn-valley -torn-falls`; the frame rate 5 m from the falls at 112:158 and 0:-1018, metres from the isle's middle.
- If it is too dear: leave out the second row of ropes from 10 m on.
- Then strands of their own off the heavy curtain's edge, and a finer spray.

## Checks

Passed on the last state: 52 tests of the falls and the rivers, 2 of the brooks and cliffs' feet. All 87 assemblies compile, and both shaders for Direct3D 11 and Metal, by the newer compiler and by Unity's older one. All 26 shaders of the page draw by Windows' own compiler under Wine. The page fits a phone's width. Lint: no errors.

## To do it again

    node tools/falling-water/make.mjs --with-now                         (--page: the shader alone)
    node tools/falling-water/shot.mjs <folder> now/tall/photo/noon --eye 2.5,2.2,4.5,-0.65,-0.5
    BENCH_ONLY=^river node tools/ashore-bench/bench.mjs draw 1 valley <folder> --river --worn --cliffs --plants --underfoot --torn-falls --laid <kept> --eyes "110.8:151.6:1.9>111.8:156.8:2.6"
    the same with --count rivertorn or --count riverpool

The photographs and their licences are in `../falling-water/README.md`; `2-beside-the-photograph.jpg` is under CC BY-SA 4.0.
