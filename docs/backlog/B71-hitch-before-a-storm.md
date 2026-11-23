# B71. No hitch before a storm reaches the village

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: B56 measured, in the Editor, a 51 ms frame about two minutes before a storm reached the village (likely the wind stepping up), and 57 to 64 ms when a tool sets the weather.

## Build

1. Measure it in a build first (the Editor's own frames reach 25 to 30 ms). If it is there, find the cost and smooth it.

Also found by B82: since the rocks came, the scripted run's slowest frame on the first crossing is 67 to 80 ms in three runs of six (42 to 45 ms in the others and without rocks, `-no-rocks`); building them is off the main thread, so likely memory clean-up landing there. Look at it with the same profiler pass.

## Done when

- In a build, a storm arriving at the village (`pace.mjs village`): the slowest frame from the first warning sign to the end, before and after; under 33 ms after.
- The check layers the change touches.
