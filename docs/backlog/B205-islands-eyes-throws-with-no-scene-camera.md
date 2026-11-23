# B205. No error from the islands when the Scene view has no camera

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac in T24**

## Goal

Islands.Eyes throws a NullReferenceException in edit mode when the Scene view has no camera (Islands.cs, about line
345). crossing.mjs counts these as console errors, 12 a run, so its error check fails for nothing.

## Done when

- A crossing.mjs run with none, and the count before.
- The check layers the change touches.
