# B157. Storm seas in long ridges, not lumps

**Size:** S · **Milestone:** M1 · **Needs:** B141

## Goal

From the storm sea study (`docs/studies/storm-sea-look.md`: the user's six reference pictures, the four-phase
plan, and the bench that measures and draws the game's sea without Unity, `core/SeaLook` and `tools/sealook/`). At a great storm's wind the crests run only about 0.8 wavelengths across (a real storm sea's run 2 to 3), so 10 m seas read as rolling lumps. Phase 1 of the plan.

## Build

1. Above wind level 4 the wave bank's spread of ways narrows (the bench's `--spread`), so crests line up into long ridges across the wind; below it the sea is as now.
2. The raft and the swell feel the same sea (the bank is shared; every machine agrees, D2).

## Done when

- `node tools/sealook.mjs stats` at wind 4, 5.05 and 5.83, before and after: crest run 2 wavelengths or more at 5.05; steepness and folding (foam) within a quarter of before.
- `SeaLookTests` and the sea's kept answers moved on purpose and rewritten; the quick scripted run, the raft upright.
- Pictures and a short film of a great storm from the raft, before and after; frame rate on the storm views (the 7% rule).
