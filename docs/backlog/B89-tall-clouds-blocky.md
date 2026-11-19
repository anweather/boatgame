# B89. Tall clouds drawn in blocks and vertical streaks

**Size:** S · **Milestone:** M1

## Goal

Seen by the curator in B81's pictures (`docs/backlog/pictures/B81/4-shrine.jpg`, left of the shrine):
the tall clouds building out to sea are drawn as flat-sided blocks with hard vertical streaks down them,
like a wall, not a billowing cloud. The low clouds beside them look right.

## Build

1. Find the cause (likely too few steps through a tall cloud in `CloudPass.shader`, or its noise
   stretched upward) and make tall clouds billow and soften like the low ones.

Also (found by B129, and B123's "blocky white bits"): tall clouds near the horizon at noon from the hilltop draw as flat pale blocks with straight sides.

## Done when

- The same view as B81's picture 4 (`tools/sky.mjs`, `tools/shrine-views.txt`), before and after, and
  one tall cloud close up; no hard vertical edges.
- Frame rate on the sky and island views (the 7% rule); the check layers the change touches.
