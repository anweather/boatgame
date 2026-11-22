# T49. The guards steady: the jump's shallow spot, the castle's own errors, two players on the peg and switches

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch (B247 to T47)**

## Goal

- The jump guard's shallow test lands anywhere from 1.0 to 1.5 m deep, so it fails now and then (1.46 against
  1.5 once, then 1.56, 1.55).
- The castle guard fails on any console error, not its own.
- The autopilot peg (B253) and the gong, storm bowl and calm stone (B254) have no two-player check.

## Build

1. The jump guard picks fixed spots: one clearly shallow (under 1 m), one clearly deep (over 2 m).
2. The castle guard counts only errors from its own work.
3. A two-player guard: the joiner takes the peg, strikes the gong, calls and calms a storm; the host sees each.

## Done when

- The guard set run three times with the same result each; the new guard passing.
