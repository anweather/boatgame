# I13. No long frame while generated islands are made in the background

**Size:** M · **Milestone:** M1 · **Needs:** I12 · **Found by I12**

## Goal

With the switch on no island is made on the main thread any more (219 before, none after), and the worst frame arriving
fell from 9 to 88 s to 0.05 to 0.42 s. It is still over the 50 ms limit in every run, and the best and worst runs differ
tenfold (52.7 ms to 3,443 ms at the islet). The long frames come while the worker is making islands and stop when it is
idle; no step of ours on the main thread took over 30 ms. The suspect, not proved, is the garbage collector stopping
the game while the worker allocates. The film I12 owed the user was not made.

## Build

1. See it first, on a quiet machine (no other builder's tests beside it): the long frames beside the collector's runs
   and the worker's work, frame by frame, so the cause is known and not supposed.
2. Mend the cause: if the collector, the maker allocates next to nothing an island (its buffers kept and used again) or
   the collector is made incremental; if the CPU, the worker yields. Say which, with the number.
3. The freezes are seen by `Cost.Of` or the arrive guard, so the next one is caught by a check.

## Done when

- `bench.mjs` arrivals with the switch on at home, the city, the gorge island and the islet, three runs each on a quiet
  machine: the slowest frame of each, under 50 ms, beside I12's.
- The cause, with the measurement that shows it.
- A film of sailing up to the gorge island from 5 km, for the user: `docs/backlog/pictures/I13/`.
- Switch off: the scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- A generated island's look (I08).
