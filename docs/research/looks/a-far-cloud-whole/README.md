# A far cloud cut off along a hard line, seen from among the clouds (467)

All pictures are the sky bench's (the game's own shaders and weather, no Unity, and no sea under the horizon); nothing here has been seen in Unity. The eye is where the film of flying had it at about 74 s of its first take:
1,700 m up beside home, looking west by south, 9 in the morning, 450 m/s toward the near cloud.

![Before: the far cloud at the left ends in the air](before.jpg)
![Now: it goes down to its base](now.jpg)

Moving, 60 frames each: [before](before.mp4), [now](now.mp4).

**The cause.** The clouds are walked through step by step, 220 turns a look and no more. From inside the layer the steps begin at 25 m, and a look close to level ran out of turns 11 to 38 km off; what lay
farther was drawn as if nothing were there. One look in five of this view ended so (red below; blue came to the end of the layer, white is full of cloud). A look that brushes the near cloud spends its turns
there, which is why the line rose toward it. The curator's suspect was right; the other four were not needed to explain it: with 2,500 turns and nothing else changed the far cloud is whole.

![Why each look ended, before over now](why-each-look-ended.png)

**The mend.** Each turn asks how much longer the steps must be for the turns that are left to end at the end of the layer (`HurriedScale`, `ClearAir.hlsl`). While that is under three times today's step
nothing changes; from there the steps lengthen, wholly by seven times. Fourteen turns are kept for the band past 60 km. No look runs out of turns now in any view tried. The light clouds count how often they
look at a cloud, not only turns, and the same sum goes by that count; so does the reflection.

**What it costs** (sums and texture reads of the whole sky, counted on the bench, before to now):

| the eye | sums | reads | light clouds: sums | reads |
|---|---|---|---|---|
| at the sea | +1.3 % | -0.1 % | -2.5 % | -3.0 % |
| among the clouds, 2,400 m | +0.6 % | -1.3 % | +2.1 % | 0.0 % |
| beside the great cloud, 1,700 m | -6.5 % | -9.5 % | +2.0 % | 0.0 % |
| above, 6,000 m | -0.3 % | -1.3 % | +1.3 % | -0.4 % |
| just under the base, 1,350 m | not counted again | | -0.1 % | -3.1 % |

The clouds' trace alone, which is most of it, rises by 3.1 % at the most (light, 2,400 m).

**At the sea** the noon, sunset, overcast and storm views are the same to the byte. The light clouds there differ by 0.05 to 0.3 of 255 in the mean, in the grain of their edges.

**Does it swim?** How far a dot stands off the mean of the frames before and after, in the band of the clouds over 60 frames: 0.43 of 255 before, 0.45 now, 0.41 with 2,500 turns. The light clouds: 0.19 and 0.19.

**The test.** `tools/sky-bench/far-cloud.test.mjs`: every look ends at the end or full; and the far cloud's outline past the near one is set beside the outline with the near cloud taken away: 127 of 48,921 looks
differ, 1,209 of 48,818 before. Both tests fail on the old march.

**What is left.**
- Light clouds, the eye just under their base ([before](light-under-the-base-before.jpg), [now](light-under-the-base-now.jpg)): thin cloud at the upper right was a solid white block and now has its shape, but
  faint level stripes stand in the edges of the far heaps. They go with 2.5 times the looks (`LooksNearBase`, now 1.2), at 38 % more for the sky there; that is over the 3 % asked, so it is left to be chosen.
- Light clouds and the reflection still give up as many as 3 % of looks, every one past 60 km, where the haze has taken most of a cloud.
- Small dark boxes along the tops of the far clouds while the eye flies: in the pictures before and now alike, not looked into here.
