# T50. Two players' rafts apart at skip points in a calm

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B91**

## Goal

In calm two-player runs the raft is 3.9 to 7.1 m apart between the machines around skip points (0.6 m in normal
play). Not from the pennant fix.

## Build

1. Reproduce with `net.mjs` in a calm; find what the skip does differently on the joiner (the sea's time, the
   raft's state sent before or after the jump).
2. Fix it so the gap stays under a metre through a skip.

## Done when

- The calm two-player run's gap at skip points before and after; the two-player runs.
