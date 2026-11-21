# B181. A new world is 600 km round: low islands found by sailing

**Size:** S · **Milestone:** M1 · **Needs:** B175

## Goal

The user, 2026-11-20, on B175's table: "Let's go for the 600 km and see how it is." A new game's world radius
(`worldRadiusKm`, B175) defaults to 600 km in place of the earth's 6,371 km, so a 10 m island is seen from the
raft to about 5 km and low islands are found by sailing. The dial stays live on the debug panel to try others.

## Build

1. The default of `WorldShapes.RadiusKm` and `pace.json` 600 km for a new game; a save keeps its own radius (an
   old save stays 6,371 km).
2. Anything that assumed the earth's horizon at the start (the first trip's view of the village's smoke, the
   far shapes' reach, the clouds bunching overhead on a small world, the cay's pale box seen from the home hill)
   checked at 600 km and mended if it shows.

## Done when

- The village's smoke still seen from the wreck island at the start, and the first crossing still about six
  minutes (the quick run; a moved hash explained).
- Pictures from the raft, the dock and the home hill at 600 km beside 6,371 km.
- The frame rate (the 7% rule).
- The check layers the change touches.

## Not in this task

Choosing the final radius: the user's, by playing.
