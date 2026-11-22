# T38. The two-player hands run: the rafts far apart

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch (B230)**

## Goal

In `net.mjs` hands mode, "raft at most N m apart" read 125, 13 and 162 m over three runs. It looks like the
host's "lay the raft 70 m off" jump being counted, not a real drift between the two machines.

## Build

1. Reproduce; find whether the gap is the jump (measured across it) or the joiner's raft really lagging.
2. If the jump: measure from after it settles. If a real lag: fix it.

## Done when

- Three hands runs with the gap under a metre or two, as the plain run gives.
- The two-player runs.
