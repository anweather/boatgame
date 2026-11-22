# T41. The Mac's scene rebuild rewrites Kit resin.mat

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch (T39)**

## Goal

On the Mac, `node tools/compile.mjs build` rewrites `Materials/Kit resin.mat` (a float 0.079999976 to 0.07999996),
leaving a tracked file changed (T27: a build leaves the tree clean).

## Build

1. Find the value (likely a kit look's number computed with a float sum that rounds differently on the Mac's CPU).
2. Write it from a fixed literal, or round it before it is written, so both machines write the same text.

## Done when

- A rebuild on the Mac and on the PC each leaves the tree clean.
