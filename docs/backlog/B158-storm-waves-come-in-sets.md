# B158. Storm waves come in sets

**Size:** M · **Milestone:** M1 · **Needs:** B157

## Goal

From the storm sea study (`docs/studies/storm-sea-look.md`: the user's six reference pictures, the four-phase
plan, and the bench that measures and draws the game's sea without Unity, `core/SeaLook` and `tools/sealook/`). High waves come about 1.5 in a row with no rhythm; at sea big waves come in sets of several with lulls between. The bench found a narrower spectrum barely helps, because the bank's bands are 1.55 times apart in length.

## Build

1. Closer bands near the storm sea's peak length in the wave bank, so neighbouring waves beat into groups of 5 to 8 with lulls (the bank's structure changes; `TheDefaultKnobsAreTheGamesSea` moves on purpose).
2. Fair-weather seas unchanged in look and in what the raft feels; the count of drawn waves stays at 64.

## Done when

- The bench's sets measure (buoys) at wind 5.05 before and after: waves a set and the lull's length.
- Core tests and kept answers rewritten on purpose; the full scripted run and two players (net.mjs).
- Frame rate on the sea views (the 7% rule).
