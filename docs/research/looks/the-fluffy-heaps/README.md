# The fluffy heaps for less (#1647, brief 402)

Counted on the sky bench, not timed: there is no graphics card where this was made. A Mac's milliseconds must say what it is worth.

## What it was

In the seed's own weather a storm, a tower, a rain sheet or a thick overcast lies within 11 km of nearly every place. That shut off every short way through the clouds, over the whole
map, so each step asked for the whole cloud (`HeapsOfMap`). Off home's beach at noon 30 of 39 askings a traced dot found nothing. **Views with the weather held by hand do not show it:**
there the heaps cost less than the sky without them. Judge the clouds' cost in the seed's own weather.

A traced dot of the clouds' pass, sums (texture reads). Off the beach (x 455.7, z 372.2), pitch 5, every look on:

| view | before | now | before, without the fluff |
|---|---|---|---|
| seed's weather, noon, out to sea (yaw 81) | 100,400 (1,226) | 53,100 (642) | 76,900 (1,094) |
| seed's weather, noon, toward the island (yaw 261) | 97,400 (1,241) | 82,500 (1,016) | 49,000 (710) |
| seed's weather, ten o'clock, great heaps near (yaw 200) | 126,400 (1,545) | 104,900 (1,221) | 65,800 (927) |
| held: a fair sea | 36,500 (361) | 31,100 (350) | 62,600 (726) |
| held: sunset | 47,500 (560) | 41,300 (542) | 59,300 (686) |
| held: many heaps at one o'clock | 40,600 (403) | 34,300 (392) | 41,700 (489) |
| held: looking up | 38,300 (309) | 31,800 (301) | 72,200 (834) |

Steps a ray at noon out to sea: 109, now 77, without the fluff 80; of them looks at the cloud 107, now 57, without 77. So where the sky is open the fluff's extra work is gone; where great
heaps fill the view about a third of it is. There two thirds of the askings truly are in cloud.

## Where it went, dearest first

`node tools/sky-bench/where.mjs --hour 12 --x 455.7 --z 372.2 --yaw 81 --pitch 5` prints this for any view (`--lines` by line). Noon, out to sea:

| function | before | now | what the fluff adds |
|---|---|---|---|
| `HeapsOfMap`, the whole cloud | 32,900 (244) | 10,700 (64) | the gathered field, the swells, cotton and crown; and the sea of cloud's noise, read twice a look and thrown away |
| `RegionNear`, the weather map read smoothly | 8,900 (341) | 3,500 (135) | nothing of its own, asked with the above |
| `Smooth` | 9,500 | 3,000 | as above |
| `LandTops`, `LandCloudNear`, `LandAt`, the islands' clouds | 14,400 | 3,000 | nothing |
| `Clouds`, the march and the light's sums | 3,900 | 3,400 | the grading, the floor, the tops |
| `StormBodyAt` | 3,000 | 1,600 | all of it (brief 398's) |
| `CeilingsAt` | 2,000 (86) | 1,500 (66) | nothing |
| `BetweenHeaps`, may one stride here | 900 | 4,200 (102) | this is what saves the rest |
| `Fluff`, `FluffRead`, the billows | 1,200 (20) | 1,100 (19) | all of it |

The billows, which the brief suspected, are a fiftieth of it.

## What was mended, the same picture to the bit

1. `CloudWilds`: how high wild weather can stand over each 1.9 km, each kind only as far off as the shader can pull it. The march strides over what is clear of it.
2. Where it must look, three reads say whether a heap can stand there before the other fourteen (`NothingStands`).
3. The sea of cloud's noise is behind a branch: this shader language works out both sides of `a ? b : c`.
4. The islands' clouds are asked for only where an island is near.
5. The billows are not read where they are multiplied by 0, and the light's march stops at the depth where a high sun's shade is held.

## What the middle detail could leave out

Not done; to be judged. Toward the island at noon, a still camera, 1280 x 720:

![What could go](what-could-go.jpg)

| | work left, of now | dots more than 4 of 255 off | seen? |
|---|---|---|---|
| **one dot in nine traced a frame, not one in four** | 44% | 1.0% | no, standing still |
| the light kept over thin steps (`LightLeastSoft` 0.008 to 0.04) | 84 to 94% | 1.5% | no |
| steps up to 1.7 times as long past 6 to 14 km | 86 to 89% | 1.8% | a little grain at the far rims |
| three light steps and not six past 6 km | 91 to 98% | 9.4% | **yes:** a storm's soft shade breaks into flat patches |

**Advice: one dot in nine alone, first.** It is the most for the least. The picture kept from frame to frame hides it while the camera is still. Turning at 30 degrees a second it is softer than now
(mean 3.1 of 255 off the still picture, now 2.1; top still, middle now, below one in nine), and that is for an eye on a real screen:

![Turning](turning.jpg)

The light clouds (`CloudsLight`), which a weak card has at middle detail already, trace one in sixteen; one in nine would stand between.

## With the storm's branch (brief 398, `perf/a-storm-near`, 0b4e4d1e2)

Tried together: sums at ten o'clock 88,600, toward the island 72,800, out to sea 49,900; six skies no dot more than 1 of 255 off; every form of the clouds' trace compiles for Windows, the longest (`SKY_MIXED`) in 303 s of the 600 Unity allows. Four shader files collide. What held: in `ClearAir`, `PlainHeaps` theirs, with every `LandNear` of ours
called `LandCloudHere` and `LandReaches` with `LandFarthest` gone; in `HeapsDensity` both sets of statics; in `SkyCommon`'s `Density` theirs, with our `NothingStands` block inside its `if (!PlainHere)`.

## The compiler of Windows

`d3dcompiler_47` refused two earlier forms of this (X8000, a number not set) that every other compiler took: a pair of numbers worked out inside a branch, and a `return` from the middle of
`HeapsOfMap`, the second only once merged with the storm's branch. `unity-compile` says nothing of it off Windows. So after any merge of these files compile the clouds' trace there.

`unity-compile` on Windows calls a form that takes over 60 s an error. Side by side here, four at once under Wine, the trace with every look (`SKY_ALL`) took 143 s before, 179 with this, 200 with the storm's branch
alone and 201 with both: a quarter to two fifths longer. If it took over 43 s on the PC before, it may now be over the 60.
