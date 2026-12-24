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
