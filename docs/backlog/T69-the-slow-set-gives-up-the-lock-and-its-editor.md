# T69. The slow set after a batch gives up the graphics lock between every step and shuts its Editor

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch 2 (T64's first night)**

## Goal

T64's slow set made a builder's quick scripted run wait 38 minutes: it held the graphics lock from the first horizon guard to the end of the guards (05:50 to 06:24), and each later step took the lock again before a waiting builder's tool could. It also left its Editor open after it ended (open at 08:00, the run over at 07:33, its log saying closed at 06:52), which costs every frame rate measured beside it about 8%. Its own two-player step failed by waiting 8 minutes for a builder's take, not by disagreeing.

## Build

1. The lock is given up after every guard and every step, and a tool that has waited goes first (the waiters in order of asking).
2. The Editor it opened is shut when it ends, checked by the process being gone, not by a log line; a run that finds its Editor still open says so and shuts it.
3. A step that only waited for the lock past its deadline is reported as waited, not failed.

## Done when

- A slow set beside a builder's quick scripted run: the builder's longest wait for the lock, under 5 minutes (the two logs' lock lines).
- After the run: no Unity process of the nightly's clone (the check's own line).
- A step made to wait past its deadline on purpose: reported waited.
- The check layers the change touches.

## Not in this task

- A second Editor beside a builder's.
