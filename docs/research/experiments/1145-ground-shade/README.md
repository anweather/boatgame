# 1145: the ground taking the screen's shade

## The question

The renderer already works out how shut in each pixel is, from the screen's depth and normals
(URP's screen-space ambient occlusion on `PC_Renderer.asset`: intensity 0.4, radius 0.3 m). The
kit, the sail and the palms read it, but the island's ground (`Land.shader`) and its grass
(`Grass.shader`) light their sky light by their own hand. Would reading it make a rock, a hut's
foot, a beached plank or a barrel sit on the ground, where now only the sun's shadow does?

## What was built

A switch, off by default: `-ground-shade` on the command line (`World/GroundShade.cs`) sets the
global `_GroundShade`. `World/Shaders/GroundShade.hlsl` gives `GroundShadeAt(positionCS)`: the
screen's shade at that pixel when the switch is on and the renderer makes it, else 1. `Land.shader`
multiplies its sky term by it (`SampleSH(n) * (1 - palmShade.g) * GroundShadeAt(...)`), and
`Grass.shader` its `ambient`. The sun's light is untouched; its shadow already darkens there. Both
shaders gain the `_SCREEN_SPACE_OCCLUSION` variant. Without the switch every pixel is as before.

## What was seen

Eight views, each taken without and with the switch on the same build
(`unity/Builds/pictures/E1145/`, not kept): the wreck beach at noon and overcast, the wreck's
frame, the huts at noon and overcast (the eye there faced the sky, so they show trees only), the
cove at noon and overcast, a stream overcast.

![the wreck beach's planks and barrel, without (left) and with (right), noon then overcast](wreck-without-with.jpg)

![where the wreck at noon changed, darker as black: a rim round each plank and the barrel and nothing else](wreck-noon-difference.png)

- The switch works where it should and nowhere else: the only change on the sand is a soft dark rim
  round each plank and the barrel, a hand's width wide. The sea, the sky and the far islands are
  untouched (the speckle on the reef is the foam moving between the two runs).
- It is small. A whole view's mean brightness moves by under 0.2 of 255; pixels darkened by more
  than 8 of 255 are 0.1 to 0.3% of a view. The rim is darkest, about 60 of 255, at the plank's
  very edge at noon.
- Overcast, where the sky's light is all the light, the planks gain a faint grey foot that they
  lack without it. At noon the sun's cast shadow already does most of that work.
- The 0.3 m radius is the limit: it darkens a crease the size of a plank's thickness, not the
  metre round a hull or a hut's wall. The issue's second try, 0.8 m, changes the renderer for
  everything drawn, so it is not behind this switch; it is the real question left.

## The cost

The renderer made the shade already (the kit reads it), so the switch adds one texture read in the
ground's and the grass's pixels. `tools/measure/bench.mjs 2560 1440`, two views, three rounds each,
the same build without and with `-ground-shade`:

| view | without: fps (GPU ms) by round | with: fps (GPU ms) by round | median fps |
|---|---|---|---|
| looking-down | 295 (2.23), 302 (2.17), 309 (2.13) | 283 (2.24), 296 (2.22), 282 (2.33) | 302 against 283 |
| village-night | 184 (4.59), 192 (4.98), 188 (5.09) | 185 (5.16), 188 (5.10), 190 (5.05) | 188 against 188 |

About 0.1 ms more GPU looking down on the island's ground and grass. The rest of looking-down's
drop is its main thread (2.44 against 2.56 ms), which the switch does not touch, so it is the run's
noise. Night: nothing. (looking-down fails its kept line, 353, on develop as well; that line is
stale, not this.)

## The verdict

**Take it**, as a small, cheap win: the ground under a plank, a barrel or a rock gets the soft foot
the kit's walls already have, for about 0.1 ms, with nothing else moved. Don't expect it to sit a hut
or a beached hull down by itself: at today's 0.3 m radius it is a crease, not a pool of shade.

The real task: make it the default (drop the switch, keep `GroundShadeAt` in `Land.shader` and
`Grass.shader`), re-take the golden views it moves (beach and village ground), and in the same task
try the renderer's radius at 0.8 m once beside 0.3 m on the hut's foot and a beached boat, overcast,
keeping whichever reads better for every shader that takes the shade, with a bench of both.
