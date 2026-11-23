# T71. The blank-block rule does not fail a night storm's smooth glow

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch 2 (after T66)**

## Goal

T66 excused a smooth night sky from the blank-block rule, but a storm at night still reads 0.255 and 0.218 against 0.2 at midnight and 20:00: a smooth glow down to the line with stars over it (`docs/backlog/pictures/F28/night-storm-grey-before-after.jpg`). And `hz-1600-storm` reads 0.27 on the tip taken alone and passes in the set.

## Build

1. The rule on those three views: what it sees as a block, shown in a picture; mended so a smooth glow passes and T66's painted block and the under-the-sea bands still fail.
2. No limit loosened.

## Done when

- The tool tests with the three pictures as fixtures (pass) and T66's failing fixtures (still fail).
- The two lines for these views taken off `tools/guards/horizon-known.txt` by the curator: name them.
- The check layers the change touches.

## Not in this task

- A view depending on the views before it (T65).
