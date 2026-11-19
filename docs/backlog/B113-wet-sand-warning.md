# B113. The wet sand's compute shader warning

**Size:** S · **Milestone:** M1 · **Needs:** B94

## Goal

Found merging H02: the build warns `Compute shader (WetSand): Property (_SeaBed) at kernel index (0) is
not set`. From the wet sand (B94).

## Build

1. Set `_SeaBed` before the kernel runs in every path (or drop it if unused), so the build is quiet.

## Done when

- A build with no WetSand warning; the wet sand's pictures unchanged.
