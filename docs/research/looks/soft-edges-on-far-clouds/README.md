# Far clouds' edges in steps, and a white patch cut straight, while the eye flies (470)

All pictures are the sky bench's (the game's own shaders and weather, no Unity, no sea under the horizon). 1,700 m up, 450 m/s, 9 in the morning, the full clouds at 1920x1080, a near cloud passing in front. It is the
flight of `../a-far-cloud-whole/` some five seconds on, turned to pass the near cloud and not to fly into it: there its thin edge crosses the far clouds fastest, and both faults stand side by side.

![Before](before.jpg)
![Now](now.jpg)

Moving, one second each: [before](before.mp4), [now](now.mp4). Close, six times as large, before at the left and now at the right; above a pale patch cut off along an upright line, below an outline in steps:

![Close, before and now](close.jpg)

**One cause for both.** The clouds are traced one dot in four, and the rest is the picture before, moved to where it now belongs and held within the lightest and darkest of the nine traced dots round about (`Resolve`,
`CloudPass.shader`), or old cloud would smear over the sky. Those bounds were the same for a whole traced block, 4 dots of the screen wide, and jumped at its border. While nothing moves the kept picture hardly meets them
and nobody sees it. Flying, it is a little off, most of all through the thin edge of a near cloud, where one distance has to do for two clouds; the bounds then cut it, and the cut has the blocks' shape. The game's picture
has the same measure: its steps are 4 dots, or a few times 4.

**The patch** is, on the bench, a small cloud of its own 3.5 to 5 km off, seen through the near one's edge and cut where a block ends: nothing in the weather or the march is cut there. That the game's own patch is the
same is taken from its look (its side is cut on the same steps), not proved.

**Each suspect, switched off alone** on the same 77 traced frames (light's jumps on the blocks' borders over those within them, 1 is no steps; the longest straight cut on a border):

| | steps | cut, dots |
|---|---|---|
| as it was, a card's filter steps of 1/256, 468's mend in | 1.34 | 24 |
| the bounds off | 0.93 | 9 |
| the farther cloud's distance taken in each block | 1.29 | 24 |
| no distance at all | 6.93 | 59 |
| **the mend** | **0.98** | **8** |

So 468's mend alone does not take the steps away. No block there was new to the view, so the soft gather for those (`Fresh`) has no part in it. The bounds cannot simply go: without them the far clouds smear into level streaks.

**The mend.** The same nine dots give four overlapping bounds, one for each corner of the block, and a dot takes its share of each by where it lies (`BoundsAcross`), so they change evenly across a border; half as wide
again, or the picture swims. It comes in with the picture's own movement, whole from about a sixty-fourth of a kept dot a frame, and is not worked out where nothing moved.

| | before | now |
|---|---|---|
| swimming (a dot off the mean of the frames beside it, of 255), past the near cloud | 0.436 | 0.417 |
| the same, flying at it | 0.213 | 0.202 |
| the whole sky's sums, at the sea in a moving boat | 4785 | 4833 (+1.0 %) |
| among the clouds, flying; the light clouds there | 9728; 2671 | +0.1 %; +0.5 % |
| texture reads | | the same |

A moving edge is a shade softer for it: set beside the same place standing still it is 2 to 4 % farther off.

**The still picture** (noon and dusk at the sea, among the clouds, the light clouds): the same to the byte.

**The tests.** `tools/sky-bench/soft-edges.test.mjs`, one for the steps and one for the cut, half a minute: 1.39 and 32 dots on the old shader, both fail; both pass now. All variants of `CloudPass.shader` compile for D3D11 and
Metal; Windows' older compiler and Unity itself were not at hand. The bench's older tests (the whole far cloud, the dark boxes, the flights) pass too.

**What is left.** Fine grain and short level streaks where a far cloud is seen through the near one's edge: there one distance serves two clouds, and a second one kept a dot would cost more than was asked. Single steps of
2 dots on hard bright tops are the half-size picture's own.

**To look at on the PC:** the same flight, two seconds after the far cloud was soft. If steps of 4 dots are still there, set `kept = was` in `Resolve` for one run: if they stay even then, they do not come from the bounds.
