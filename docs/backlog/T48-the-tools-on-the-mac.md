# T48. The nightly's and the golden views' tools on the Mac

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch 3**

## Goal

On the Mac `tools/nightly.test.mjs` fails (its Windows command file's path separators), and `tools/golden.mjs`
can't run because its Python needs numpy, which the Mac's python3 lacks. Each batch's layers should run the same on
both machines.

## Build

1. The nightly test checks the Windows file's text without running it, or skips that case off Windows.
2. The golden comparison without numpy (in Node, or with what the Mac's Python has), same numbers as now.

## Done when

- `node --test tools` all passing on both machines; `golden.mjs compare` run on the Mac.
