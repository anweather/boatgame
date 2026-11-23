# B88. Every world has its path and shrine

**Size:** S · **Milestone:** M1 · **Needs:** B81

## Goal

Found by B81: the path's planner finds no way up the home island's hill on 6 of 30 world seeds, so
those worlds have no path and no shrine. Every world should have both.

## Build

1. Find why those seeds fail (the hill's shape, the village's place, the planner's limits) and make the
   planner always find a winding way up, easing its limits step by step rather than giving up.

## Done when

- For seeds 1 to 50: each has a path and a shrine, at least 1.5 times the straight line, nowhere steeper
  than the player can walk (a test, beside `PathTests`).
- Seed 1's path unchanged, or its pictures redone if it moved; the check layers the change touches.
