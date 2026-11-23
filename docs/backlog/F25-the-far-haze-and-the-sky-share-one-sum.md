# F25. The far haze and the sky are one set of sums, not two copies

**Size:** M · **Milestone:** M1 · **Needs:** F28 · **Found by the review of the far field's batch (`docs/studies/audit-2026-11-22/review-batch2.md`, findings 5 and 8)**

## Goal

`FarHaze` was built as a second copy of the sky's sums: about twenty numbers typed twice, the gloom weights already differing (`Sky.cs:515` against `Sky.shader:154`), the night fade frozen at level (`FarHaze.cs:129`), and its test is the function against itself. One owner means one sum.

## Build

The first try (`origin/task/F25-the-far-haze-and-the-sky-share-one-sum`) took the numbers typed twice from 28 to 0, but its picture test fails: the sky just over the line differs from the far haze by up to 50 of 255 in fair weather and 100 in a grey dawn, because the far haze is worked out without clouds and far cloud now stands on the line (F24). The far field has one owner: the far haze takes in the far cloud band on its bearing. Start from that branch, after F28.

1. The sky's shader and `FarHaze` take their numbers from one place (a shared include and one plain C# table the shader's values are set from), so a number is typed once.
2. A test that reads the sky's drawn colour just over the horizon from the build's pictures at 16 bearings, 4 hours and 3 weathers against `FarHaze` there.
3. Storms and the sky's rain ask `FarHaze`, as D20 says; near land greys toward the haze on its own bearing, not the ring's mean.
4. Lint: a number that appears in both the sky's shader and `FarHaze.cs` fails.

## Done when

- The count of numbers typed twice: before and 0 after (the lint's list).
- The picture test's table: the sky over the line against `FarHaze`, within 6 of 255 a channel, with the grey and storm cases not empty.
- The horizon set and the golden views before and after: what moved, with pictures.
- The check layers the change touches.

## Not in this task

- The sea's reflection (F11).

## After F28 (the curator, 2026-11-23)

On F28 its picture test still fails: fair 37 of 255, grey 79, storm 75 against 6 (`task/F25-on-F28-blocked`). What is left is the build's first line as re-written: the far haze takes in the far cloud band on its bearing, so the ring under the line is the sky over it. That is this task; it merges alone, with its pictures before and after.
