# No snow and no blocks on coming out of a cloud (481)

All pictures are the sky bench's (the game's own shaders and weather, no Unity, no sea under the horizon): noon, 2,500 m up, flying at 500 m/s toward the sun. Rows: the full clouds before and now, the light clouds before and now; about a second from left to right.

![Before and now](before-and-now.jpg)

Close (before at the left; the full clouds above, the light ones below): [close.jpg](close.jpg). Moving, before above and now below: [the full clouds](before-and-now-full.mp4), [the light clouds](before-and-now-light.mp4).

**Where the snow came from.** Inside the clouds' height, each dot's march began at a place of its own up to 75 m off, and on meeting cloud stepped back, even behind the eye. So in the last thin mist one dot met cloud and the next none, and cloud already
flown out of was still drawn. Each suspect alone (grain in the sky's upper part, of 255, ten frames apart; a clear sky here has 1.0):

| | full clouds | light clouds |
|---|---|---|
| as it was | 1.6 4.4 6.4 6.6 5.0 3.7 1.4 | 4.1 2.2 2.9 4.6 7.0 3.2 1.7 |
| no picture kept | 4.6 5.3 5.9 6.1 2.6 2.0 1.1 | 5.1 5.6 6.1 6.6 2.0 1.5 1.1 |
| near mist not moved with the eye | 1.3 3.7 4.7 6.1 5.5 3.7 1.4 | 3.1 2.4 1.6 1.2 1.1 1.1 1.0 |
| the traced quarter smoothed | 1.6 4.3 6.4 6.6 5.0 3.7 1.4 | 4.1 2.1 2.8 4.5 6.9 3.1 1.6 |
| steps a quarter as long near by | 2.1 2.4 2.7 2.6 1.0 1.0 1.0 | 5.4 1.9 2.3 6.4 9.5 4.3 2.1 |
| **every march begun alike** | 0.3 0.6 0.7 1.0 1.0 1.0 1.0 | 0.3 0.8 1.3 1.6 1.7 1.2 1.0 |
| the march's mend alone | 0.3 0.6 0.8 1.0 1.1 1.0 1.0 | 0.3 0.9 1.4 2.4 5.2 2.8 1.6 |
| **both mends** | **0.3 0.6 0.8 1.0 1.0 1.0 1.0** | **0.3 0.6 0.7 0.9 0.9 0.9 0.9** |

**The mends.** *The march* (`SkyCommon.hlsl`) looks at the eye and some 30 m off first; where it meets cloud it goes from the eye in short steps that grow, and none of the way is left out. *The gathering* (`CloudTraced.hlsl`, `CloudPass.shader`): thin mist by the
eye no longer says how far off the whole dot is; and while the eye flies over 1 m a frame, the light clouds hold the old picture to the new one, by bounds that change evenly across a block, which takes the blocks off their edges.

**The other cases.** A cut into the last mist: 6.1 to 0.8 (light 6.6 to 0.7). Flying into a cloud, a quick turn and a cut at sea level had no grain on the bench before, and look as they did. In the light clouds' first frames after a cut the outlines still have steps, as before.

**A still eye:** the same to the byte at sea (noon, dusk, light clouds) and, with the full clouds, among and over them; the light ones among them 0.03 of 255 on the mean, 10 at most. Standing inside the mist itself it is 2.9 off on the mean, over the 1 asked: the cloud behind the eye is gone from it.

**The cost,** the whole sky's sums a dot:

| | before | now |
|---|---|---|
| the dearest frame, before a big cloud | 11,523 | 11,662 (+1.2 %) |
| inside the cloud; coming out | 9,582; 9,572 | +1.1 %; -1.2 % |
| clear air among the clouds, full; light | 8,076; 2,574 | +1.4 %; +1.2 % |
| at the sea | 4,799 | 4,811 (+0.2 %) |

So not quite nothing on the others: two looks near the eye, only within the clouds' height. No memory is added.

**The compilers.** The newer one takes all variants (Direct3D 11 and Metal). The older one (Windows' own, under Wine) takes the march in all 16 forms asked, with two or three at a time here `SKY_ALL` in 106 s for 112 before and `SKY_HEAPS` in 77 for 73; it refused a first writing of this (X8000), so only a build in Unity is the word.

**The test:** `tools/sky-bench/out-of-a-cloud.test.mjs`, a minute; four of its six fail on the old shaders.

**Not proved:** that the game's own picture has this cause. The bench shows the same grain at the same moment, but no Unity, sea or card was here. **To look at in the build:** the same flight, with the full and with the light clouds.
