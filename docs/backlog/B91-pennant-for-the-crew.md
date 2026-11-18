# B91. The pennant moves on every player's screen

**Size:** S · **Milestone:** M1

## Goal

Found by B87: on the other player's machine the masthead pennant never moves, because the sail is not
run there and the pennant has no wind to follow. Everyone aboard should see the wind in it.

## Build

1. The pennant on a crew member's screen follows the wind where the boat is (the weather is the same on
   every machine from the seed), streaming and drooping as on the host's.

## Done when

- The two-player check (`net.mjs`): the pennant's angle on both machines, in a breeze and in a calm,
  within 10 degrees of each other.
- The check layers the change touches.
