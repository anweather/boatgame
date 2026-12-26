# The raft's wake is foam and not a net (#473)

**What it was.** A hull laid one flat value over all the water she covered, so the band was as strong at its rim as in its middle; beyond some eight metres from the eye it was drawn through the lace made for wide foam (cells of metres), and that lace was the net.

**What it is.** The foam is torn as it is laid: strands drawn out along her way, patches between them, thin at her sides (`WakeLaid.hlsl`, asked only under a hull). It fades evenly, and what is left is read as an age (`WakeFoam.hlsl`): milk and bubbles right behind the logs, torn patches from some 5 to 10 m, the last strands at 20 to 25 m, then only a slightly smoother lane. Its bubbles are its own, of 3 to 25 cm. It is whiter with speed and in a chop, and none lies behind a raft that lies still (`WakeChurn`, tested). The foam now fades over the outer 36 m of its square of 128 m, for 8 before.

**The pictures** (1920x1080, the sea bench, the raft at 3 knots, 25 s under way): `<eye>-<light>-before.jpg` and `-now.jpg`, from her deck (`deck`), 10 m up (`mast`) and 100 m up (`aloft`), at noon, under a low sun (17:24) and in a fresh wind. Moving: `moving.mp4`, from the deck, 16 frames at 6 a second. They are drawn by `tools/sea-bench/wake-views.mjs` and `wake-film.mjs`.

**The cost**, counted by `--count` at noon, a mean dot of sea:

| From | Sums before | Sums now | Reads before | Reads now |
|---|---|---|---|---|
| the deck | 3840 | 3682 | 32.9 | 31.6 |
| 10 m up | 9198 | 9138 | 32.7 | 32.1 |
| 100 m up | 9557 | 9547 | 29.6 | 29.5 |

The wake's own step, over its million texels, is unchanged. The torn laying is some four small noises at the few hundred texels under a moving hull.

**The other foam.** The surf's and the whitecaps' foam is as it was: near the eye they keep `FoamNet.hlsl`. The surf further off still goes through the same wide lace as the wake did (`shoreLace` in `Sea.shader`), so where the beach's own lace does not cover it the same net could show; not looked at here, and left alone.

**Not proved here.**
- No Unity: the shaders compile for D3D11 and Metal, but the wake has not been seen in the game, nor timed on a card.
- The bench's raft is a plain box that lays the foam by the same shader code, at the same whiteness; the real hull's shape, her turning and her heaving are the game's. The oar's splashes go through the new look too, and were not drawn. The rudder still stirs nothing of its own, as before.
- `trailFrom`, `trailFull` and `trailWhite` left `Wake.cs`; four scenes still hold their old lines, which Unity ignores and drops when next saved.
- The bench did not build on this branch (`SeaFromHigh.Crossed` had become `Crossing`); mended here.
