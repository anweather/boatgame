# T37. The tools clean up after themselves

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch 8**

## Goal

Stopping a background shell does not stop the `node tools/compile.mjs` or `tools/build.mjs` it started; later
builds then wait on the Editor until those are killed by hand. An interrupted build leaves
`unity/Assets/Resources/PerformanceTestRunInfo.json` in the tree.

## Build

1. `compile.mjs` and `build.mjs` end what they started when they are stopped, or a later run finds and ends a
   stale one (by its pid, never by name).
2. A build removes `PerformanceTestRunInfo.json` however it ends, or the next run does.

## Done when

- Stopping each tool mid-run, then running it again, works without a hand kill, and the tree is clean.
- The tools' tests.
