# T70. The scripted run's build-stamp test passes every time on Windows

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch 2**

## Goal

`tour.test.mjs`'s test for B38 (a build counts only if it worked) fails 2 runs in 5 on the PC: the stamp and the changed file are written within the file system's time step.

## Build

1. The test, or the stamp, no longer turns on two writes having different times to the millisecond (compare by content or a counter, or set the times apart on purpose).

## Done when

- The tools' tests 20 times in 20 on the PC and 5 in 5 on the Mac.
- The check layers the change touches.

## Not in this task

- B38's behaviour.
