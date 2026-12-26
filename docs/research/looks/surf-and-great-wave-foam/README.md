# The surf off a beach and the great wave's foam: no net, no squares (475)

**The surf.** The net showed from every raft and from 10 and 100 m up: past the wash, a breaker went through the wide lace (cells of metres) or, within 60 m, through the wader's bubble lace. Now `SurfFoam.hlsl` draws it: how thick it lies is read as an age, a torn white front, then strands along the shore and patches from 11 m down to 0.3 m, then a soft film, carried up and back with the run. The wader's lace is kept for water one can wade in.

**The great wave's squares** were the sea mesh's own: the wave's white was worked out at the mesh's corners and stretched over its triangles. `SeaRingFoam.hlsl` works it out at every dot from the same wave: a torn crest, a boiling band down the face and behind it where it breaks, streaks down its back lying still in the water and fading with age. The water it sends up a beach had the same fault and the same mend. How high the water stands, for the eye and for boats, is unchanged.

**The whitecaps from 100 m in a fresh wind** are blocky too (`surf-aloft`, wind 3), but not by the same line, so they are left. By their size it is the foam square's half-metre texels, each breaking or not; I did not prove that by a finer square.

**The pictures** (1920x1080, the sea bench): `<view>-<light>-before.jpg` and `-now.jpg`, at noon and under a low sun (17:24); the surf in a fresh wind blowing onshore. `wave-ashore` is 960x540. Moving, before left and now right: `surf-moving.mp4`, `wave-moving.mp4`, 18 frames at 6 a second. Drawn by `tools/sea-bench/foam-views.mjs`.

**The cost**, counted by `--count` at noon, a mean dot of sea:

| View | Sums before | Sums now | Reads before | Reads now |
|---|---|---|---|---|
| surf, raft 30 m off | 5285 | 4905 | 64.3 | 63.4 |
| surf, raft 100 m off | 5470 | 5168 | 65.7 | 65.7 |
| surf, raft 300 m off | 6263 | 5987 | 66.0 | 66.0 |
| surf, 10 m up | 11691 | 11353 | 63.8 | 62.7 |
| surf, 100 m up | 11228 | 10965 | 52.2 | 51.4 |
| great wave, deck | 4196 | 4125 | 33.5 | 32.3 |
| great wave, 10 m up | 9430 | 9368 | 32.4 | 31.6 |
| great wave, 100 m up | 9547 | 9431 | 26.6 | 26.2 |
| great wave past its height, 100 m up | 9545 | 9475 | 26.8 | 26.2 |
| no wave, no beach, 100 m up | 9523 | 9221 | 25.7 | 25.7 |

The wave's own foam costs more than its old white. What pays for it is in the same shader: the breakers, the wash and the light through a crest are no longer worked out where they come to nothing, nor reflections under solid foam. The dearest hundredth of dots is some 3% dearer with a great wave in view.

**Not proved.** No Unity: the shaders compile for D3D11 and Metal, but nothing was seen in the game or timed on a card. The running ashore was looked at in two moments, its cost not counted. The wash at a wader's knees is a little more open than before. A whitecap within some 15 m of the eye still shows the bubble net of `FoamNet.hlsl`, which is not the surf's and was left.
