# T75. The bar for the slowest frame is a sixtieth of a second, not 50 ms

**Size:** M · **Milestone:** M1 · **Needs:** I16 · **The user, 2026-11-24**

## Goal

The user: "Why is 50ms the frame time bar? We need to be targeting 60fps, so 16.6 ms per frame." The 50 ms was the
arrive guard's limit on the single slowest frame while sailing up to an island; a 48 ms frame is three frames dropped at
60 a second and is seen as a stutter. On a quiet machine the slowest frame arriving at a generated island is 48 ms (the
city, a garbage collection as its whole island is handed over) and 35 ms (the gorge island); the average frame is 3 to
4 ms.

## Build

1. Say first where 50 ms is written (the guard, the bench, the docs, the specs) and what each arrival's slowest frame is
   today, hand-made islands and generated, three quiet runs, at 2560 by 1440: the table, with each long frame's cause.
2. The limit is 16.6 ms for the slowest frame in every place it is written, on the bench's machine; a second number,
   the share of frames over 16.6 ms in a run, is kept beside it.
3. Mend what is over, worst first: the collector (incremental collection on, the island maker's and the raising's
   buffers kept and used again), then whatever the table shows next.

## Done when

- The table before beside after: each arrival's slowest frame and share of frames over 16.6 ms, three quiet runs.
- Every arrival's slowest frame under 16.6 ms, or the one cause left named with its number and a task.
- The guard fails on the tip before and passes after.
- The scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- The average frame rate's kept lines. Slower machines than the bench's (a task once there is a target machine).
