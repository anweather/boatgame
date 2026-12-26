# Small dark boxes along the tops of far clouds while the eye flies (468)

All pictures are the sky bench's (the game's own shaders and weather, no Unity). The view and the flight are those of `../a-far-cloud-whole/`: 1,700 m up, 450 m/s, 9 in the morning.

![Before](before.jpg)
![Now](now.jpg)

Moving, 60 frames each: [before](before.mp4), [now](now.mp4). Close, five frames, before at the left and now at the right:

![Close, before and now](close.jpg)

**Who makes them.** A line of the game's shader, but only on a driver that filters as finely as the bench's. On a graphics card a player most likely never saw them.

**The cause.** To find where a dot was a frame ago, `Before` (`CloudPass.shader`) asks how far off its cloud is. A dot of clear sky says 0, which is read as "nowhere". The question went through a smoothing
sampler at the texel's middle, `(block + 0.5) / size`, and in every fourth row of this picture (106, 110, 114, 118 of 180) that sum falls 0.000008 of a texel beside the middle. The bench's software driver
then mixes in a hair of the next dot, 11 km off: not 0 but a few centimetres. A thing that near, with the eye moving 7.5 m a frame, was last seen at the point one flies toward, so the dot fetched the middle of
the picture, here the near cloud's dark grey. In the middle of clear sky the clamp to the neighbours threw that out; beside a cloud's edge it passed. Hence boxes, in level rows, on the clouds' tops, only in flight.
The trace, the clamp and the bench's copy of the frame before are right.

**On a card.** Cards commonly filter in steps of 1/256 of a texel, which rounds that hair away. With the old line made to filter so, by rounding and by cutting off, no dot of the same flight differs from the mended one.
Not tried on a real card.

**The mend.** `Before` reads that one dot exactly (`SeenIn`, a load in place of a sample): one read for one read, no sum more, and no longer in the driver's hands.

| | before | now |
|---|---|---|
| boxes the test finds after 8 frames of flight | 15 | 0 |
| frames of the film with a box (a coarser count, of the finished picture) | 35 of 60 | 0 |
| a dot off the mean of the frames beside it, whole picture (of 255) | 0.081 | 0.075 |
| the same in the clouds' band | 0.259 | 0.230 |

**The still picture** (among the clouds, the same with light clouds, noon at the sea, dusk): with the old line filtered as a card does, the same to the byte. On the bench's own driver one view of the four is; in the
others 1 to 8 of 2.8 million numbers differ, by 1 of 255, since the old read's hair is gone there too.

**The test.** `tools/sky-bench/no-boxes.test.mjs`, half a minute: fails on the old line, passes now. All passes of `CloudPass.shader` compile for D3D11 and Metal (`unity-compile.mjs --shaders CloudPass`); Windows'
older compiler and Unity itself were not at hand.

**What is left.** `Fresh`, the soft gather for what has just come into view, still asks its distances through the smoothing sampler. No fault was seen from it, and changing it would change the still picture.
