# The forest's near trees have leaves (474)

Before at the left, now at the right; morning, noon, dusk, rain clouds from the top. The ashore bench draws them (the kit bench has no forest), with the game's own shapes, places and shaders, no Unity.

| Look at | |
|---|---|
| `one-tree.jpg`, `stand.jpg` | a spruce from eye height; a stand of them |
| `under-the-trees.jpg`, `under-the-tall-trees.jpg` | by the waterfall, much as in the game's own picture; among the tall grey trees |

**All nine kinds are made anew,** the spruce first: drooping boughs of needles with trunk and light between them, a ragged outline, scaly bark, moss at its foot. They are cut from one new sheet of eight pictures.
Trunks and crowns stand where they did, as tall and about as wide (`ForestLeafedTests`). It comes with `-cut-leaves`; low detail and everything past 240 m are as before.

| At 1920 x 1080, noon, all plants (`pixels.py`) | Layers over a pixel | Pixels worked out | Triangles |
|---|---|---|---|
| one spruce | 12.4, now 5.7 | 7.1 M, now 3.9 M | 212,000, now 218,000 |
| the stand | 17.5, now 9.5 | 12.3 M, now 6.1 M | 561,000, now 592,000 |
| by the waterfall | 14.8, now 9.3 | 7.8 M, now 3.6 M | 585,000, now 616,000 |
| among the tall trees | 16.7, now 8.5 | 7.1 M, now 6.0 M | 265,000, now 260,000 |
| the deepest spruce view found | 20.9, now 11.8 | 7.8 M, now 5.6 M | 500,000, now 520,000 |
| looking up through the whole wood | 22.7, now **12.7** | 5.5 M, now **6.0 M** | 920,000, now 897,000 |
| *home from its shore; from its dock* | *11.8; 14.3* | *2.2 M; 1.9 M* | |

So no deeper than home's shore but in the last forest view, which is under the dock's. Part of the fall in pixels is the order: the nearest squares are now drawn first, which would have helped the old trees too.
**Not in the count:** a cut pixel costs more than a plain one, and the sun's shadow of these trees is now cut too. No card has timed it: **the 120 frames a second are not proved.**

Triangles a tree: spruce 136, now 738; timber 1,248, now 1,208; resin 802, now 1,040; pine 416, now 578; aspen 536, now 496; young spruce 50, now 124; windfall 48, now 316; bush 1,440, now 32; fern 128, now 72.

**Why the wood is so dark:** mostly the look. In the game's picture the spruces are 30 times darker than the waterfall, because their colour gave back only 1 to 6% of the light. The light itself, judged by the waterfall, is about half of the
bench's noon, so the hour or cloud takes a part; the picture does not say which. The shade takes less: the grey trunks beside the spruces are five times as bright. The light is untouched; the new needles are about twice as light in colour.

**Not known or not done:** never seen in Unity (it compiles for the Editor, Windows and the Mac), nor moving in the wind, nor the moment the sheet is ready and the old trees change. At 240 m the old dark cones follow until #1766 is in. No stranger has looked.
A low spruce bough can hang in the eye's way, as the old cone did.

Again: `node tools/ashore-bench/bench.mjs draw 1 forest <folder> --hour 12 --size 1600x900 --eyes under:Spruce:7:110:12:3,stand:Spruce:14:0:3:0.25,forestfalls,under:Timber:8:120:20:3 [--no-cut-leaves] [--laid <kept>]`, then `python3 pixels.py <kept>`.
