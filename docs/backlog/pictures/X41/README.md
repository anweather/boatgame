# X41: the fire's colour and bolder bake, old against new

Each `<fire>-old-new.jpg` shows four frames of the loop, the old bake (X37) coloured by the old ramp (X36) above the
new bake coloured by the new ramp, with the numbers measured on each; each `<fire>-old-new.mp4` plays them side by side.
Frames come from `node tools/make/fire-bake.mjs --preview`, coloured as the flipbook's shader colours them (the ramp
`World/FireHeat`, faded in from heat 0.02 to 0.2) and clipped per colour onto black, as the game draws today (no tone
curve yet, #1113).

| Fire | Dimmest quarter G/R, old → new | Hottest tenth saturation, old → new | Change per 0.1 s as cards, old (8) → new (3) |
|---|---|---|---|
| torch | 0.53 → 0.34 | 0.15 → 0.27 | 0.13 → 0.27 |
| bonfire | 0.52 → 0.34 | 0.29 → 0.29 | 0.21 → 0.20 |
| meadow | 0.53 → 0.36 | 0.18 → 0.27 | 0.11 → 0.13 |
| ship | 0.52 → 0.34 | 0.41 → 0.29 | 0.10 → 0.21 |

Targets (the study T162, `fire-deep-dive.md` on its branch `chore/T162-video-research`): dimmest quarter G/R 0.45 or less (RDR2's campfire
0.33 to 0.42); hottest tenth saturation about 0.2 to 0.3 (Ghost of Tsushima 0.21); change about 0.2 a tenth of a
second (RDR2 0.18 to 0.23; ours in the game 0.11 to 0.15).

How they are measured (`measure.py <film folder> <loop seconds> [cards]`, Python with numpy and Pillow): fire pixels
are those whose brightest colour is over 140 of 255 and whose red is over their blue, every fourth frame; ranked by
luma, the dimmest quarter's mean green over red and the hottest tenth's mean HSV saturation. The change is the luma
that moves between two moments a tenth of a second apart (frames blended between), over the frame's luma, on a grid
32 cells wide, averaged over the loop. One sheet alone changes far more than a fire in the game, where several cards
overlap, so the comparable number stacks copies of the sheet, each started at its own place in the loop and every
other one mirrored, and averages them: 8 for the old (the X40 B bonfire keeps eight alive), 3 for the new (two to
four big cards). The old stacked numbers land near the study's in-game 0.11 to 0.15.
