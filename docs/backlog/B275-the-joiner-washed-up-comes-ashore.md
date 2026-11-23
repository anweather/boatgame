# B275. A joiner washed up goes from swimming to ashore, and both see the pennant the same way

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch 8 (fails on the tip too)**

## Goal

The two-player wash-up check fails on the tip: the joiner never goes from swimming to ashore, and the pennant is 73 degrees apart between the two machines.

## Build

1. See it wrong first in a build; find which commit broke it (`stack.mjs bisect` over the last week with the washup check) and say so.
2. Mend it at its cause.

## Done when

- The washup check passes 5 times in 5.
- The commit at fault named in the log.
- The check layers the change touches.

## Not in this task

- Other net checks.
