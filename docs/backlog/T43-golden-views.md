# T43. Golden views: the look the user approved, compared each night

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22**

## Goal

Visual regressions (a muddy horizon, too much fog, a flat sun disc) are found by the user in play. A fixed set of
views, each with a picture the user approved, compared every night and in each batch, catches them first.

## Build

1. About 25 views in a build, fixed seed and hour, covering what has broken before: the horizon with a player and
   a palm in front (noon, sunset), the dock at noon and at night, the village from the hill, inside a hut, the raft
   from the deck with the sail up, the low sun, the night sky north, a grey day and a fog bank, a storm's edge,
   the forest island's trees, the beach sand, the whitecaps, the second player beside you.
2. `tools/golden.mjs take|compare|approve <view>`: the approved pictures in `docs/golden/` (small JPEGs), the
   comparison a perceptual difference by region (the sky, the horizon band, the sea, the near things), with a
   heatmap of what changed. A change over a view's threshold fails; `approve` takes the new picture as the golden
   one, and only after the user has seen it.
3. Run in the nightly (T42) and as a batch layer (the batch-merge skill): a batch that moves a view says so and
   shows the before and after.

## Done when

- The goldens taken at the tip and sent to the user to approve (the 0.0.10 problems noted where they show).
- A deliberate change (the fog doubled, a palm moved) fails the views it touches and no others.
- `tools/CLAUDE.md` and the batch-merge skill updated.
