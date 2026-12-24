# Light clouds that do not wait (#1647, brief 286)

Nothing here was timed: no Mac and no graphics card where it was made. Given is how often a ray waits and how much it reads, counted from the shader as
compiled by the sky bench (`views.mjs`' weathers by `bench.mjs draw --count`; `tools/sky-bench/waits.mjs` says what a wait is), and the pictures.
`full-light-new.jpg`: the full clouds, the light ones of before, the light ones now, in thirteen skies. All on stack/1224-next at f0093134d.

**A wait:** reads that do not hang on one another cost one together; one that needs another's answer, or stands behind a branch or a loop's next turn,
costs one more. It is a measure of the code and not of a card, which may order the reads otherwise.

## The light clouds, a ray's mean (99th of a hundred, worst)

| sky | waits before | waits now | reads before | reads now |
|---|---|---|---|---|
| noon | 272 (665, 937) | 33 (74, 99) | 351 | 401 |
| five | 498 (1001, 1196) | 49 (90, 110) | 802 | 548 |
| sunset | 379 (1008, 1197) | 52 (92, 105) | 539 | 506 |
| dusk | 373 (1021, 1219) | 51 (92, 103) | 526 | 502 |
| a grey day | 367 (622, 746) | 43 (119, 139) | 612 | 570 |
| under a storm | 716 (1611, 2107) | 69 (150, 200) | 957 | 680 |
| a day of all weathers | 928 (2499, 3519) | 58 (97, 137) | 1301 | 824 |
| night | 265 (595, 827) | 33 (75, 96) | 345 | 405 |
| from a hill | 388 (870, 1122) | 41 (87, 101) | 581 | 525 |
| a storm 30 km off | 600 (1274, 1784) | 98 (169, 186) | 849 | 1142 |
| 14 km off | 575 (1097, 1645) | 129 (213, 226) | 820 | 1419 |
| 6 km off | 395 (1261, 1714) | 67 (189, 214) | 568 | 779 |

A quarter was the aim; it is a seventh to a sixteenth but for a storm seen whole (a fourth to a sixth), which reads up to three quarters more than it did: the clouds' map cannot
say where such a sky is clear, so its rays go by long steps all the way.

The full clouds, with `-clouds-together 2`: noon 399 to 49 waits, sunset 616 to 72, a grey day 460 to 54, a storm 930 to 80; reads 537 to 615, 909 to 788, 772 to
735, 1240 to 847. They look as near to the old full ones as the old light ones do, not the same to the byte, so they stay as they were until asked.

The reflection still marches the old way (noon 132 waits, 547 for one ray in a hundred; sunset 175 and 789): it is the Mac's (the curator, 23:05).

## What changed

1. **Several places at once** (`CloudsTogether.hlsl`, `HeapsTogether.hlsl`). Twelve places ahead on the clouds' map in one go, then four long steps, then four short
   ones, their light worked out at two of the four. The weather map is asked twice for a stretch, not at each step. The rain goes eight places at a time, the ring of haze
   by the same march. `TracedClouds.hlsl`'s `TracedOf` is a whole ray in one function: the drawn pass calls it, and it compiles as a compute job (tried, `CLOUDS_COMPUTED`).
2. **Longer steps, better placed:** the first at a cloud's face as short as it was, each after it a fifth longer; neighbours start at the four quarters of a step, a
   pixel's next turn moves on by the golden share. Turned at 60 degrees a second it flickers as before (`flicker.mjs`: 0.03 to 0.04 of 255 for both).
3. **What the fluffy heaps read:** at a step the wander, the wobble, their field, the ragged base, two lumps, two wisps and four billows, and eight more at each of six places toward
   the light. They now go out in three waits for four steps, and three for their light. None was laid in the map beforehand.

## What differs to the eye

Side by side at 960x540 I could not tell any from the old light clouds but by the difference: 0.4 to 3.8 of 255 on the mean, where the old light ones stand 0.1 to 2.3 from the full.
Lit edges at five and at sunset move most (43 and 36 at one dot in a hundred); straight overhead under a storm one gap in the deck is brighter than it was. Lightning in a cloud is lit by a guess of its depth, not a march to the bolt: look at one in the game.

## For the Mac to time, in this order, at the bench's `sunset` and the fair sea

1. As it is.
2. `-clouds-steps 56`: the shorter steps back, so what part 2 gives.
3. `-clouds-together 0`: the old march with its old steps, so all of it (the ring of haze too).
4. `-clouds-together 2` with the full clouds.
5. A storm at 6 to 14 km, 1 against 3: the one sky where more reads could cost what fewer waits give.

The new march draws only with every look on and the eye under the clouds' base; with one left out by `-not`, or from above, the old one does, so do not compare looks one by one with it.

## Taken apart for Unity's older compiler (brief 324)

As it stood, one form took that compiler (d3dcompiler_47, which every build of Unity goes through) 9 minutes 17 seconds on the Mac, and the next was given up at ten.

| form | older compiler, before | older compiler, now | newer compiler, before | now |
|---|---|---|---|---|
| trace | 1,712 s (three to five others beside it) | 77 | 7.5 | 2.1 |
| trace, lightning | not timed | 64 | | 2.1 |
| ring of haze | not timed | 57 | | 2.1 |
| ring of haze, lightning | not timed | 78 | | 2.4 |
| compute job | stopped at 869, not done | 63 | | 2.0 |
| compute job, lightning | not timed | 73 | | 2.1 |
| all | | 412 (6 minutes 52) | | 13 |

Seconds of one processor on a cloud machine under Wine, one form at a time. **So a minute is not reached there: five of the six are over it, by up to 18 s.** The machine's pace swings by more than half (the same text, an older trace
with lightning, took 40 to 65 s in one afternoon; 46 when these were taken), and from one form to the next too, so two forms closer than a quarter are alike. Nobody has timed them on the user's machines. By
`look-clouds-compile-fast/README.md` the Mac is about as fast as that machine at its best and the PC some two and a half times as fast; by the curator's times of the browser's clouds the PC took half to 0.71 of its seconds. The one-step
march and the skybox, which the game builds already, take 61 to 96 s in the same tool. With no storm compiled in, the trace takes 0.4 of its time: the next thing to cut, if a minute must hold everywhere.

**What the time went on**, found with the compiler's own symbols and a debugger: it carries every sum that stands still in a loop up to the loop's top, past one `if` or loop at a time, and reads the whole shader again at
each step. So the seconds are about such sums, times the branches over them, times the shader's length. It was not the arrays alone. What helped, the greatest first:

1. The reads are written side by side, but the sums made of them stand once, in a loop over the four places (`ReadsTogether.hlsl`): the shader is a third as long (31,400 instructions, now 10,600).
2. What hangs only on the ray, the storm or the frame is worked out before the march (`LightOnRayOf`, `StandingStill`, `AfarStormOf`). The one-step march got faster to compile by it too.
3. A number is picked out of four by products and not by `dot`, which cost four to eight of those steps at each use.
4. No arrays: four numbers are a `float4`, the six places toward the light two rows of one.
5. Six forms and not ten: these marches are drawn with every look or not at all, so nothing is compiled for the others.

Tried and left: the numbers the game never changes written in (nothing); a storm's own measures handed over by the game (4%); the far storms in a pass of their own (a fifth, but it reads the picture it lays them on, so it is a
new pass in Unity and on the Mac's compute job both). The browser's clouds (`look/clouds-that-open-at-once`) go further by a program for each sky.

**The same picture:** eight skies at 480x270, 32 frames each, before and now: noon, a grey day, night, under a storm, 14 and 6 km from one differ by at most 1 of 255; dusk by 2 at one dot in seventy, sunset by 6 at one in forty. The
one-step march, whose sums were moved too, by at most 1 in thirteen skies.

**Waits a ray, mean (worst), before and now:** noon 33 (99), 34 (101); sunset 52 (105), 53 (106); a grey day 43 (139), 43 (138); dusk 51 (103), 53 (106); under a storm 69 (200), 44 (139). Reads: 401 to 403, 506 to 508, 570 to 568, 502 to 503,
680 to 655.

**For the Mac to time first:** the build of the six forms; then `-clouds-together 1` against 0 at sunset and on the fair sea, drawn and computed; then a storm at 6 to 14 km. More sums stand in the march for looks that are never left out there, which the count of waits does not show.
