# B37. A skip point puts the raft on the water where it is

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: a skip point sets the raft at a fixed height, so in a high sea it can be thrown out of the water.

## Build

1. Each skip point that places the raft sets it at the sea's surface at that place and moment, level with the water, at rest.

## Done when

- F6, F8 and F9 in a high sea: the raft's height against the surface at the moment of the skip (within 0.2 m) and its largest jump in the next 5 s.
- The check layers the change touches.
