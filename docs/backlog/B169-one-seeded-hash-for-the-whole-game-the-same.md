# B169. One seeded hash for the whole game, the same numbers

**Size:** S · **Milestone:** M1

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 4; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: a core `Seeded` class with `Unit(seed, i)` and named variants for the other constant
  sets. It replaces the ~25 private copies. Keep each caller's exact variant, so no number moves.
  `IslandRocks` then joins the core (it only needed `Islands.Unit`).
- **Gain**: removes about 300 lines; a new hash is no longer copied by hand; `IslandRocks` gets
  tested.
- **Risk**: low if every caller keeps its exact variant. Do not "fix" `Castaway.Hash`'s sin hash in
  this step, since that would move the world.
- **Size**: S.
- **Proof**: a core test that runs each old and new function over 10⁵ inputs for bit-equality
  (then delete the old ones); `editor-numbers.txt` unchanged; the tour hash unchanged;
  `PathEverySeedTests`.
