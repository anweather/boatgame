# B276. The joiner's hour at the gong is the host's, every time

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch 8 (fails at random)**

## Goal

The switches check's "joiner's hour" fails about one run in two or three, on the tip as on a batch: the joiner is one tick late on the gong. A check that fails at random hides real regressions.

## Build

1. Find whether the game or the check is a tick out (the hour is sent before the joiner's clock steps, or read before it arrives) and mend that one.

## Done when

- The switches check passes 10 times in 10.
- What was a tick out, in the log.
- The check layers the change touches.

## Not in this task

- The gong's sound.
