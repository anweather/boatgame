# Level stripes in the far cloud over home's trees (#1795)

All pictures are the sky bench's (the game's own shaders and weather, no Unity). The view is the user's: half past ten, home's shore, the turn's 60th frame.

![Before](before.jpg)

**What it is.** The striped cloud is not a heap but the torn overcast's far bank, some 30 to 45 km off, seen almost edge on under the big heap's foot.

**The cause.** How much overcast there is (`CastShare`) was asked once every 1,500 m along a look and held until the next asking. Looks at one height enter the clouds at one distance, so all of them
jumped at the same places: a shelf every 1,500 m, one above the other. The places hang on where a look enters the layer, not on its shift from frame to frame, so nothing blurred them.

![One thing changed at a time](the-cause.jpg)

| one thing changed | level gaps |
|---|---|
| nothing | 7.5 % |
| asked every 3,000 m | 8.2 %, half as many stripes, twice as thick |
| asked every 100 m | 2.7 %, none to see: the hollows a whole cloud has |

Finer steps, no longer strides, no hurried steps, more steps in the far band, no clear air skipped, and the heaps' wobble, lumps, billows and foot, the rain, the storms' bodies and the islands' clouds taken away
one by one all left the stripes as they were (by eye).

**The count.** `node tools/sky-bench/level-stripes.mjs`: the share of dots darker than the lightest within a tenth of a degree on both sides. `level-stripes.test.mjs` holds it under 3.5 %.
Upright gaps: 0.04 %. The upright joints between the groups are too soft for the count.
