# B173. The save as a plain snapshot the core can test

**Size:** M · **Milestone:** M1

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 8; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: `SaveGame` (today's `PauseMenu.Save`, `Castaway.Saved`, `LooseSaved`) in the core, with
  `ISaveStore` (a file adapter, and a memory adapter for tests). `PauseMenu` keeps the menu.
- **Gain**: saves can be tested (round trips, upgrades from older versions); the menu file halves.
- **Risk**: low.
- **Size**: S-M.
- **Proof**: a core test that loads v1-v10 saves and gives the same snapshot; save and load in the
  Editor; the tour hash.
