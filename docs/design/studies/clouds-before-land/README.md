# Clouds pass in front of land

Brief 346, 2026-12-24, on `feature/clouds-before-land`. The first two mends of `../a-mountain-above-the-clouds/README.md`: clouds in front of land, and the lid on the fair clouds round a mountain. They are in the game's own shaders and code now. **Nothing is raised, so nobody sees or pays for any of it.**
All of it was drawn and counted without Unity; what only Unity can say is the list at the end. How it works, for whoever changes it: `unity/docs/sky-and-light.md`, "The clouds before land".

Left the game as it is, right with the clouds before land. From 25 km, by dawn, noon and grey:

![From 25 km](sea-25.jpg)

From 8 km:

![From 8 km](sea-8.jpg)

From 2 km off the bay:

![From 2 km](sea-2.jpg)

The wall from the harbour; the grey hour; the last steps out; from the town down. (Left in the third: today the cloud under the horizon is painted over the very stair one stands on.)

![The way up](the-way-up.jpg)

## What one sees

- **From the sea** a belt lies round the mountain and hides its slopes, its top over it at 25 km and just over it at 8; from 2 km the wall goes up into cloud and does not come out. In a wind a banner streams from the top. Under a grey sky the mountain is a foot with no head, in rain.
- **In it** one sees 11 m, at every height from 1,310 to 2,050 m; the stairs go one by one and the next post is a shadow. It grows brighter as one climbs, and is brighter above than ahead, and ahead than below.
- **Going in or out** there is no step: up the way the cloud begins in rags at about 1,290 m (17 m of sight at 1,295, 11 at 1,310; one hole at 1,355 to 1,370) and ends over the last fifty (17 m at 2,060, 26 at 2,090, 32 at 2,095, all of it seen at 2,105).
- **From the town** the sea of cloud lies under one, and the mountain's own ground stands out of it uncovered.

## What it costs, counted

Steps and texture reads, not milliseconds: only a built game on a real card says those.

| | |
|---|---|
| **No mountain** | Nothing. All 54 programs of the sky and the clouds are the same **byte for byte** as before (`tools/peak-bench/off.mjs`); no pass is added, no picture kept. What is left is a few looks at a null each frame |
| **A player's build** | Leaves the new shaders out until `CloudsBeforeLand.RaisedInThisBuild` is set; then it compiles some 20 minutes longer on one core of the older compiler |
| **Microsoft's older compiler** (under Wine, three side by side) | The clouds' march 117 s today, 125 s with the mountain in it; the new march 91 s; everything else under 12 s |
| **Unity's own D3D11 and Metal paths** | All variants compile, the slowest under 4 s |

With the mountain standing, at 1600 by 900, one place in sixteen of the screen's pixels traced a frame, as the sky's own clouds:

| Where | The sky's march, reads a look, before and with it | The new march: share of looks | Reads for each of those | Reads a look over the whole picture |
|---|---|---|---|---|
| 25 km, noon | | 1% | 136 | 2 |
| 8 km, noon | 1,382, then **632** | 4% | 118 | 5 |
| 2 km, noon | | 21% | 76 | 16 |
| The quay | | 82% | 98 | 81 |
| In the grey | 1,562, then **367** | 100% | 259 | 259 |
| The last steps out | | 24% | 291 | 69 |
| The town | | 5% | 190 | 9 |

So **the sky's march gets cheaper near the mountain** by more than the new one takes: the lid takes the tall heaps away, and in the grey a look ends after a few steps. Besides, for every pixel that holds something solid: 9 reads to lay the clouds (more at an edge, most at a far ridge's), two pictures of 800 by 450 kept twice (12 MB),
and the pass between the solid things and the see-through ones is broken once more, which an Apple card feels. The weak card's cheaper march (`CloudsTogether.hlsl`) knows nothing of a mountain: within 117 km of one that card marches a step at a time, as it did before #1647.

## The edges: how others do it, and what this takes

- **Nearest-depth upsampling** (NVIDIA's OpacityMapping sample; told in [MJP, "Stairway to (Programmable Sample Point) Heaven"](https://therealmjp.github.io/posts/programmable-sample-points/)): the four coarse places round a pixel are weighed by their depth, and where they differ too much the nearest in depth is taken alone.
  It holds only where the coarse picture caught the thing at all: a rope is lost. The same page: with several samples a pixel the edge can be found by the rasterizer, not guessed from depths.
- **Unreal's clouds** ([Epic's forum, "VolumetricCloud"](https://forums.unrealengine.com/t/volumetriccloud/688516)): one mode traces at a quarter up to the solid depth and keeps that depth for the rebuilding; the mode that only reprojects leaks cloud over meshes. Users report trouble at edges with both a nearest and a farthest depth kept
  ([one such thread](https://forums.unrealengine.com/t/volumetric-cloud-blending-issue-in-5-7/2729227)).
- I could not open the slides of the Red Dead Redemption 2 talk (SIGGRAPH 2019), so nothing here rests on them.

**Taken:** the depth-weighed four, the nearest and the farthest in a chequer between neighbours, and one thing of our own: a coarse place's cloud is **brought to the pixel's own distance** by the law light follows in cloud, so a rope 2 m off beside a slope 40 m off gets 2 m of cloud and not 40. The same sum brings last frame's cloud to this frame's look.
The sky's clouds are never cut by land, and the new layer is laid only on samples that hold something solid, so no edge can glow.

**Measured** (`tools/peak-bench/steady.mjs`: the head turning 6 degrees a second, against every pixel marched by itself at rest; of 255, 2 is just seen):

| | All solid pixels, mean and 99th percentile | Beside an edge |
|---|---|---|
| In the grey | 0.4, 2.7 | 2.3, 11 |
| The last steps out | 0.0, 0.1 | 0.1, 0.7 |
| The ridge, with a net and ropes | 0.7, 3.0 | 4.5, 66 |
| 8 km | 0.7, 11 | 6.7, 59 |

At 8 km what differs is the belt's own upper edge, a few pixels softer than the truth; the rock's outline is clean. On the ridge it is single far pixels of a net's cords.

## What is weak

- **Smoke, flames, spray and other see-through things** are drawn over the cloud and get none of their own: a fire 100 m off in the grey would burn clear through it. Laid after them, a torch in the hand would vanish instead.
- **The shadow of the clouds lies on the land over them too**: the ground above the belt is shaded by the belt under it (`CloudShadow` knows no height). It is so today; no land stood high enough to show it.
- Looking toward the sun near the cloud's top the glare fills a quarter of the picture. True of thin fog, but strong.
- The sky's light on the land, its mirror in the sea and the far haze's ring are made with the clouds as they were with no lid.
- The belt's foot shows small teeth against the sky from 2 km.
- A mountain in the bench is a stand-in: shading, plants, houses.

## For the builder with Unity

1. Open the project: `CloudsBefore.shader` is on both renderers' Clouds feature (`beforeLand`; I wrote the two asset files by hand and `CloudsPart` lays the same). Rebuild the scene and see that the tree stays clean.
2. **With nothing raised:** the quick scripted run's hash, the golden views and the bench on a build, against `look/the-sea-of-cloud-from-above`. Nothing may move.
3. Raise a trial mountain in the Editor: `sky.Raise(MountainCloud.Of(at, CloudPeakGround.Farthest, CloudPeakGround.Natural))`, and a mesh of that ground (`CloudPeakGround`). At 8 km, on the shelf, at 1,700 m and in the town, look for: the cloud the right way up over the rock (the bench turns the depth over,
   the game must not need it); edges with and without Edge smoothing; one's own hand, a mast, a friend; land past 7 km beside land nearer.
4. The same with a moving boat and a turning head, and with the light clouds.
5. The first frame with the keyword on (117 km off): is there a hitch? The mixes are drawn once out of sight as they are when the looks change, but the new shader's own are not.
6. **The cost in a build**, on the Mac and the PC, at the quay, in the grey and at 8 km: with `RaisedInThisBuild` true, and the same place with no mountain. The Mac's pass between the solid and the see-through is what I would watch.
7. Then the see-through things in the grey, and the shadow above the cloud.
