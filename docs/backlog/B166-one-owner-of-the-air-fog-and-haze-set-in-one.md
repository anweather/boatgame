# B166. One owner of the air (fog and haze set in one place, the look unchanged)

**Size:** M · **Milestone:** M1 · **Needs:** B164

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 1; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: a plain `Air` value in the core, made once a frame from the weather (clear haze,
  weather haze, fog bank, storm murk, underwater, colour). One component (`AirInPlay`) writes
  `RenderSettings.fog*`, `_FarAir`, `_FogLook` and `_StormMurk`. `ForestBeacon.Air`, Sky's
  `keptFog`/`hazeFelt`, `SkyFog`'s density writes and `Underwater`'s save and restore all go.
- **Gain**: removes the three-writer, order-dependent fog and the global haze owned by the forest
  island's drawer. It is what step 2 needs first.
- **Risk**: low to medium (the order inside a frame, the reflection probe's `ShowAsPlayed`).
- **Size**: S-M, about 250 lines touched in 6 C# files plus a new core file and its tests.
- **Proof**: core tests of `Air` against today's formulas (the ×1-4, `FogAdded`, `extra`); the
  pictures identical pixel for pixel on the far-island, forest-far, fog and storm views; the tour
  hash unchanged; the bench within 1%.
