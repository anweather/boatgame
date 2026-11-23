# B79. Jump between the dock and the boat

**Size:** S · **Milestone:** M1

## Goal

The user's playtest, 2026-11-17 (`docs/playtests/2026-11-17-the-users-first-playtest.md`): "When I try to jump off the boat near the dock, I dive. I should jump up onto the dock. And when I jump off the dock I immediately end up in the water and don't actually jump. I should be able to jump from the dock to the boat and the boat to the dock, and not try to dive through the dock."

## Build

1. Space aboard, near the dock and facing it: a jump that lands on the dock, not a dive. A dive only where there is open water ahead.
2. Space on the dock: a real jump (up and forward), landing on a boat alongside if it is there, else in the water.
3. Never a dive into or through the dock or a boat.

## Done when

- By script, the raft tied alongside the dock: jump from the raft to the dock and back, each landing on its deck or boards (numbers: where the player lands); from the dock's end with no boat, a jump's height and distance before the water.
- Diving from the raft in open water as before; the check layers the change touches (two players: the joiner sees the jumps).
