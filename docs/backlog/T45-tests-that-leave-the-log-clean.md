# T45. The Editor tests leave the log clean: Destroy in edit mode

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch 2 (the errors guard)**

## Goal

`FlaxTests` makes `BuildingKit.Round` call `Destroy` out of Play mode: 50 "Destroy may not be called from edit
mode" errors, which fail the errors guard (T44) when it runs after the tests. Builds have none.

## Build

1. `BuildingKit` (and any kit part) uses `DestroyImmediate` out of Play mode, `Destroy` in it.
2. The errors guard reads only its own run's log, so a test run before it can't fail it.

## Done when

- The Editor set, then the guards: the errors guard passes.
