# T54. Four horizon rules as guards, read from the build's pictures

**Size:** M · **Milestone:** M1 · **Needs:** T53 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The horizon's rules as numbers that fail on a picture: never black, never untextured, the sea meets the haze, the same with and without a near thing.

## Build

1. `tools/guards/horizon-rules.mjs` (and its picture sums beside it) over the horizon set taken from the build: **never black** (by day, the share of pixels within 3 degrees of the horizon line darker than a third of the haze just above it); **never flat** (the largest patch of sea or of the band under the horizon with no variation, as a share of the picture); **the sea meets the haze** (the step in brightness across the line, by day and by night, and its sign: the sea not brighter than the sky above it at night); **the same with a near thing** (the horizon round the thing's outline with it and without it, for each of the three rocking pictures, the worst and not the mean, so a thin line fails it).
2. Each rule a guard in the set with its limit, and the failing pictures kept with a heat map. Limits: set from the deck-height views the audit found clean (74 pictures, `work/me/horizon.csv` in the audit folder), so that those pass and a tampered picture fails.
3. The old `horizon` guard stays until this one has passed and failed where it should; then it is removed in this task's last commit.

## Done when

- A table of every view against each rule, from the tip's build. The views flown at 250 m and above fail never-flat or meets-the-haze today (the audit's pictures show smears and blank blocks): the task is done only if they do fail, with the pictures in `docs/backlog/pictures/T54/`.
- Tampered pictures fail each rule: a black wave-shaped patch painted on the line, a flat grey band under it, a smear beside the figure.
- Three runs on one build give the same pass and fail for every view.
- The check layers the change touches.

## Not in this task

- Fixing what fails (F02 to F06).
