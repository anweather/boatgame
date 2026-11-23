# B134. The starting raft capsizes within a second

**Size:** S · **Milestone:** M1

## Goal

Found by the Mac (2026-11-19, on the tip 1bf80c2): starting aboard in Play mode (the Editor and a build),
the starting raft rolls 5 degrees at 0.34 s, 31 at 0.6 s, 75 at 0.93 s, throws the player off, then sits
upside down (150 to 176 degrees) from 1.5 s on. The quick scripted run does not catch it (its raft starts
elsewhere, or is set upright first; rest.mjs and NetRestTest set it upright). Candidates: the steeper swell
(H02, B112), the raft's step moved into plain C# (T15: BoatWeight, CoreBoat), B120's crew weight when
sitting, the dock berth (B102). Release 0.0.7 (v0.0.7-alpha) is the last known good build to test against.

## Build

1. Bisect (git bisect from v0.0.7-alpha to the tip, the test: start aboard, the raft's roll at 3 s) to
   the commit that does it; fix the cause.
2. Add a check that would have caught it: the start aboard, the raft upright for 30 s, in the quick
   scripted run (no setting upright first), and in the core's quick run (T16) if it can be.

## Done when

- Starting aboard: the raft's roll under 15 degrees for 60 s, in the Editor and a build; the commit at
  fault and the cause stated; the new check in the quick run.
