# T62. The far field's standing checks: every radius, three rounds, and no screen read on a far pixel

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the review of the far field's batch (`docs/studies/audit-2026-11-22/review-batch2.md`, findings 1 and 8)**

## Goal

What the last batch proved once and nothing holds: the horizon at 600 and 6,371 km and flat; the frame rate from one round, not three; and "no screen read in far code" met only by definition, since the lint counts by file and the sea's file is both near and far (all 12 remaining reads run on far pixels too).

## Build

1. The horizon set has six views at radius 600 km, six at 6,371 km and six flat (deck, 60 m and 500 m, noon and sunset), in the batch's take.
2. The sea's mesh is not rebuilt back and forth at one height: slack at its 64, 128 and 256 m steps (a core test: an eye bobbing 1 m about a step rebuilds once).
3. `bench.mjs --rounds 3` judges the median of three against the kept lines, and the batch uses it.
4. Until F07 gives the sea a far branch, the lint reports the screen reads that run on far pixels as a number that may only fall (12 today).
5. A view's picture does not depend on the views taken before it: found by T60, `d0-alt-250m-level` reads 7.0 alone and 8.5 after the swimmer views, its clouds differing (the cloud pass keeps state from frame to frame). Each view starts the cloud pass from the same state.

## Done when

- The eighteen views against the horizon's rules (the table), the failing ones named with their owner.
- The core test of the mesh's slack.
- Ten views taken alone and in the whole set: each pair within 1 of 255 at every pixel.
- The lint's count: 12, and a thirteenth added on purpose fails it.
- The check layers the change touches.

## Not in this task

- Fixing what the new views show.
