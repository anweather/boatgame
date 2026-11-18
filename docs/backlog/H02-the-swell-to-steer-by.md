# H02. A swell to steer by: felt in the boat and seen on the water

**Size:** S · **Milestone:** M1 · **Needs:** H01 (decided)

## Goal

The user, 2026-11-18 (H01): a crew holds a heading out of sight of land by keeping the swell on the
same quarter, so it must be steady across a crossing, felt in the boat and seen.

## Build

1. On open water a long swell runs from one direction, set by the weather far off (D12) and changing
   only slowly (over an hour of game time), under the local wind's waves.
2. It shows as a clear set of long, low crests from that quarter, and the raft's roll and pitch follow it,
   so turning the boat across it changes how it moves.

Since the core part merged (2026-11-18): the swell is 1.1 m and 190 m long, too gentle to feel (roll
about 1 degree whatever the heading). The user: steeper, so heading is felt: around 100 m long and 1.2 m
high, a clear roll abeam and pitch ahead, still gentle; together with B112 (the raft keeps its way).

## Done when

- By script on a crossing: the swell's direction over 20 game minutes (drift under 10 degrees), its
  height and period; the raft's roll against heading relative to it (a clear difference).
- Pictures from the raft, swell ahead and abeam; frame rate on the sea views (the 7% rule); the check
  layers the change touches.
