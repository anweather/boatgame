# T32. sailing.mjs cross runs its legs side by side

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac in B155**

## Goal

sailing.mjs cross runs its 9 seed-and-mode pairs one after another on one core, about 78 minutes; as separate
processes they take about 20. Run them side by side, one process a pair, up to the machine's cores, with the same
results.

## Done when

- The same table from one-by-one and side-by-side runs, and both times.
- The tools' tests.
