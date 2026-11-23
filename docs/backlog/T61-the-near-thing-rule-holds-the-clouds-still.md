# T61. The near-thing rule holds the clouds still, and a clipped sun glow is not a blank block

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the far field's batch**

## Goal

Two false alarms in the horizon's rules. The near-thing rule failed a different view in each of three takes: every
differing pixel a cloud, because the cloud pass traces differently a frame apart between the picture with the thing
and the one without. And `hz-0618-fog` reads a blank block of 0.21 against 0.2: the sun's glow on the line in dawn
fog, clipped at white.

## Build

1. The with and without pictures of a near-thing view are of the same frame: the game's time and the cloud pass held
   between them (or both drawn in one frame). Say which.
2. The blank-block rule does not count the sun's own glow where the sun stands within a few degrees of the line; it
   still fails a blank block anywhere else in that picture (a tampered one in the tool tests).
3. The `errors` guard failed in the last batch on an assertion inside the robot body's arm reach: find what raised
   it and whether it is ours; fix it if it is a line or two, else say what it needs.

## Done when

- Five takes of the eight near-thing views from the build: the same pass and fail in all five, and the clean ones
  (sail, mast, palm) reading under 4.
- `hz-0618-fog` passes; the same picture with a blank block painted 20 degrees from the sun fails.
- The `errors` guard's line, before and after.

## Not in this task

- Any change to a rule's limits.
