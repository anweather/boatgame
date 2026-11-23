# T36. Arriving at an island in a build: measured, and its last slow frames

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Found by T34**

## Goal

T34 spread an island's trunks and palms over frames, but no tool measures the slowest frame of a real build
arriving at an island (the scripted run makes islands all at once). About 10 ms of the forest island's work is
left (sorting its trees into squares), and an island made all at once spends 12–22 ms on its collision shape.

## Build

1. A way to measure a build sailing up to each island: the slowest frames as it comes into view (a mode of
   `bench.mjs` or a scripted sail).
2. Move the tree sort and, if it shows in the build, the collision shape off the frame it lands in.

## Done when

- The slowest arriving frame for each island in a build, before and after.
- The check layers the change touches.
