# B168. One distance policy and one far-shape drawer

**Size:** M · **Milestone:** M1 · **Needs:** B166

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 3; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: a core `Reach` class: the near-to-far handover for every island, seen-to (tied to the
  air from step 1), where far shapes are drawn nearer, the sea's reach, and LOD shares from the real
  field of view instead of `1.1547`. Merge `FarIslands` and `ForestBeacon`'s island drawing into one
  `FarShapes` drawer (ForestBeacon keeps the rain and the cloud cap). Use `World.Near` for the wrap.
- **Gain**: the handovers stop drifting with the FOV setting; the 1200/2000/4200/6500/7000 numbers
  live in one place; about 100 copied lines go.
- **Risk**: low-medium (the handover points are visible).
- **Size**: S-M.
- **Proof**: core tests of `Reach` (the handover picked for each island, seen-to against
  `Air.Seen`); `IslandFarTests` and `ForestFarTests`; shots at the handover distances; the bench.
