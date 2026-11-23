# T68. The Mac has its own kept frame-rate lines

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch 9**

## Goal

A frame rate measured on the Mac is judged against nothing: `tools/bench-lines.txt` is the PC's. The Mac's sea
views ran 17 to 34 frames a second at 2560 by 1440.

## Build

1. `bench.mjs` reads `tools/bench-lines.mac.txt` on the Mac (by the machine, not a switch someone forgets).
2. The Mac's lines from three rounds on the tip, at a stated size of window.

## Done when

- The lines file with its three rounds behind it, and a run judged against it: PASS.
- A view slowed on purpose by a tenth: FAIL.
- The check layers the change touches.

## Not in this task

- Making the Mac faster.
