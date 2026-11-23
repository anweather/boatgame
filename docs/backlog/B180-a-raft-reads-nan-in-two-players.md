# B180. A raft's position reads NaN in a two-player game: find why and mend it

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B152 (the Mac)**

## Goal

In a two-player run of `tools/haul.mjs` (B152's branch) the host's raft read NaN from the first logged moment
(clock 30 s, mast broken, wind 0), before any timber touched it, and the joiner's copy went NaN after the host
let go of a log (`docs/backlog/LOG.md`, B152). A NaN position is a broken game for both players, so it blocks
B152's merge. A suspect, not a finding: the player's file split and the player's intent as data (B170), merged
2026-11-20.

## Build

1. Reproduce it on the tip without B152 first (`net.mjs`, two players, the raft at the dock and at sea), then
   with it: does the tip alone do it?
2. Find the first NaN: which value (the body's position, velocity, a force, the sea's height under it) and the
   line that makes it; bisect the day's merges if the tip alone does it.
3. Mend the cause where it is made, and add a guard test that fails on it (a core test where the code is in
   the core).

## Done when

- The cause named: the value, the line, the commit that brought it.
- Two-player runs (`net.mjs` and `haul.mjs`'s two-player steps), 5 runs each, no NaN in either player's log.
- A test that fails before the mend and passes after.
- The check layers the change touches.

## Not in this task

B152's own numbers (timber speeds, the tow), the user's to judge.
