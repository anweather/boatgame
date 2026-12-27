# The whitecaps: no net close by, no blocks from above, and a great wave that is blue until it breaks (478)

**Close by.** A whitecap was cut out of the wader's bubble net. Now `FoamFroth.hlsl` cuts it from noise of many sizes, 3.7 m down to 4 cm, with no cell: a torn white crest carried down the front in tongues, then patches of fine bubbles, then strands along the wind. The foam lasts as long as before (a third left after 3 s). The net is left to the wash one wades in. The gale's sheets of foam (wind 4 and 5) had a net of their own, of cells of metres; it is gone too.

**From above: the cause was not the half-metre texels.** `why-blocks.jpg`, the same sea three ways: as it was; with the far caps off, no blocks; with the foam's square off, the blocks all there. They are the caps strewn a cell each (`FoamCaps.hlsl`): each a thin bar, which the patterns combed along the wind then cut into teeth. Now a cap has an uneven thickness and a bowed line, longer along the crest than across, and the froth tears its edge. Where each cap lies and how many there are is unchanged; at wind 3 from 100 m the white is 1.2% of the picture, from 1.7%. At wind 1 there are next to none, as before.

**The great wave.** Its foam was laid by the distance over the ground, and a face 9 m high is only some 5 m deep, so everything on it was drawn out: that was the smear. It is now measured down the face. The lip hangs in torn tongues, and the white comes down only once the wave is past its peak. Blue share of the face from the deck: rising 100% (was 31%), at its peak 96% (was 17%), broken 63% (was 39%).

**The merge** of `bugfix/the-great-wave-is-solid`: one conflict in `Sea.shader`. That branch says how deep the water is where a wave stands over the eye (`SheetDeep`); this one asks for it only near a shore. Both hold: its sum, inside this branch's condition. Its test looked for the line with `float` before it, and now looks for it without.

**The pictures** (1920x1080, the sea bench): `<view>-<light>-before.jpg` and `-now.jpg`; `noon1` to `noon5` are the winds, `low` a sun at 17:24. Moving, before left and now right, 3 s at 6 frames a second: `surf-mast-moving.mp4`, `wave-deck-moving.mp4` (peak to broken), `caps-aloft-moving.mp4`, `caps-mast-low-moving.mp4`, `caps-mast-gale-moving.mp4`.

**The cost**, counted, a dot of sea; the last pair is what 99 dots in a hundred stay under. All 28 views counted are cheaper in all three; these are the nearest and the farthest:

| View | Sums before | now | Reads before | now | 99 in 100 before | now |
|---|---|---|---|---|---|---|
| surf, 10 m up, noon | 11359 | 11122 | 62.7 | 57.0 | 13881 | 13361 |
| surf, 100 m up, noon | 10969 | 10843 | 51.4 | 46.4 | 12559 | 12128 |
| great wave at its peak, deck | 4124 | 3749 | 32.3 | 26.6 | 5308 | 4714 |
| great wave broken, deck | 3538 | 3466 | 29.5 | 28.8 | 5147 | 4567 |
| open sea, 100 m up, wind 1 | 9040 | 9032 | 30.2 | 29.9 | 9858 | 9836 |
| open sea, 100 m up, wind 3 | 10183 | 10063 | 29.1 | 24.1 | 11042 | 10946 |
| open sea, deck, wind 4 | 6002 | 5526 | 37.5 | 35.5 | 7838 | 7550 |
| open sea, 10 m up, wind 5 | 13176 | 12641 | 42.6 | 40.9 | 14480 | 13963 |

**Not proved.** No Unity: the shaders compile for D3D11 and Metal, but nothing was seen in the game or timed on a card. There is less white than before close by: at wind 5 from the deck 17% of the water, from 25%; at wind 4, 2% from 7%. If a gale should look whiter, `bubbled` in `FoamTorn.hlsl` is the number. Right at the horizon the caps are still small flat dashes. The surf's foam takes its noise from the same file now and is a hair softer far off.
