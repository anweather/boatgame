# The foot of the rocks at sea, third round

Brief 590, 30 December 2026, branch `feature/rocks-at-sea-third`, on `feature/rocks-at-sea-second`. Everything is behind `-sea-on-the-way`, off. The round before: [../README.md](../README.md).
**No Unity was here.** The pictures are the sea bench's, with the game's own shaders. Nobody has seen this in the game, and no frame is measured.

**In short.** The rocks stand on broad feet, with fallen blocks in the water and no floating boards. The surf is white and torn, comes with each swell and is gone in its trough. Spray is a broad burst that the wind carries off.

## Before beside after

Same eye and same moment on both branches: just after a swell strikes, when the white water is at its most. Between swells there is much less.

| | |
|---|---|
| Foot and surf at 10 m, by day | [anvil, tooth, stair](1-foot-and-surf.jpg), [arch and split loaf](2-arch-and-loaf.jpg) |
| The tooth: noon, dusk and night, in a calm, a fair wind and a gale | [10 m](3-tooth-10.jpg), [30 m](4-tooth-30.jpg), [110 m](5-tooth-110.jpg) |
| The shelf, the same nine | [10 m](6-shelf-10.jpg), [30 m](7-shelf-30.jpg), [110 m](8-shelf-110.jpg) |

Calm, fair and gale are wind 1, 2.6 and 4. The rock's middle stands a few metres farther off than the distance named. The 110 m pictures are through a lens of 24 degrees, the others at the game's 60. The bench does not draw the open sea's own whitecaps in these.

## What was asked, and what came of it

1. **The surf.** It is now drawn with the sea's own foam: its noise, its white and its light. It is thick on the side the swell strikes, on the crest and just behind it. It breaks into patches and threads, drifts down the swell's back and is gone in the trough. The lee has a few threads. In a near calm there is next to none, except over the shelf (below). At dusk the foam was the colour of rust; that is gone too.
2. **The foot.** Seen from four sides, every form is at least nine tenths as wide at the water as anywhere above it, and mostly wider. A test holds this for all thirteen forms on six seeds each. The notch is 14 cm deep. The anvil has a new body under its head, so its outline has changed most. Four to six fallen blocks lie round each rock, but not at the arch, the shelf or the seals' rock. The boards are gone, and a test holds that too. A sliver of stone that stood up in the split loaf's gap was found in these pictures and taken out.
3. **The spray.** The strips of wall it hung on are gone. It bursts on up to 24 soft cards round the stone, breaks into drops at its head, leans down the wind and falls back.
4. **The light.** Rock and foam take the clouds' shade by the sea's own sums: on the sun, on the sky's light, and from the weather over them.

**No photograph was looked at.** Wikimedia Commons answered "too busy", then "too many requests", over two hours of slow asking; Openverse refused as well. I worked from the brief's words. I would have looked for free pictures of sea stacks in a swell, from the water, showing the notch and the blocks at the foot.

## Cost, before and after

Counted by the bench, not measured on a card. "Sums" are single additions and the like.

| | Before | Now |
|---|---|---|
| White water, a dot: sums | 1,122 to 1,175 | 894 to 993 |
| White water, a dot: texture reads | 9 | 9 (8.6 at the shelf) |
| White water, a corner: sums besides the waves, whose sums are the same | 789 | 762 |
| White water, corners' triangles, all 13 forms | 14,030 | 14,050 |
| Rock, a dot: sums, five views | 11,642 to 13,821 | 11,656 to 13,935 |
| Rock, a dot: texture reads | 8 | 8 |
| Rock, triangles near, all 13 forms | 42,053 | 40,277 |
| Fullest place in worlds 1, 2 and 3: triangles | 8,292, 9,053, 21,989 | 6,836, 7,949, 21,183 |

**Two things do cost more.** A rock's dots cost up to 0.8% more in these views, though the dearest one is a little cheaper (14,427 against 14,450). And there are more of them: the tooth at 10 m covers 14% of the picture where it covered 8%, because its foot is broader; its white water also covers more while a swell strikes. Five forms have more triangles near than before: the leaning stack (2,922 against 2,295), the anvil (3,379 against 2,463), the pile (1,947 against 1,352), the tooth and the needles. The rest have fewer or the same.

## Checked

All of the crossing's tests (359 passed, 2 skipped), the lint, all 87 assemblies, and both rock shaders for Windows and Mac by Unity's newer and older compiler.

## Not right, worst first

1. Nobody has seen it in Unity. What to watch there: whether the spray's cards show as cards when one sails close past them, and whether they cut hard against the stone behind.
2. The shelf still breaks white in a near calm. I left it, since the shelf's sign was to stay as it is.
3. In a gale the trough bares the rock some metres down, and it is all dark weed there. Past wind 4 I did not judge the foot; one early picture at wind 6 showed the foot bare almost to where the rock ends.
4. At 110 m the surf is a thin line that comes and goes.
5. The tooth is one mass at the water now; the gap between its two parts has closed.
6. The bright streaks of water running off the stone are still a little too regular close by.

## Next

The PC sails close past the tooth and the shelf in a fair wind and a gale with `-sea-on-the-way`, and measures a frame 10 m from a rock as a swell strikes.

To draw again: `node views.mjs > views.json`, then `node tools/sea-bench/crossing.mjs views.json <folder> --fine 1` on both branches (the second round's `crossing.mjs` needs this branch's line that reads a view's `time`). To count: the same with `--count`.
