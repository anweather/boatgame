# B171. A network port and one list of boats

**Size:** M · **Milestone:** M1

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 6; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: `Shared` (am I the keeper, who am I, and the sends `LooseThings`/`VillageMast`/`WashUp`/
  `Sandcastles` make), with a solo adapter and a `NetWorld` adapter. `Boat` reaches the net through
  it, not through `NetBoat`. A `Boats.All` list replaces the 25 `FindObjectsByType<Boat>`.
- **Gain**: breaks the Land↔Net and Boats↔Net cycles; the three copied keeper checks become one;
  less work a frame.
- **Risk**: medium (the network order). The net tests cover it.
- **Size**: M.
- **Proof**: `net.mjs <folder> 30` and the `Net*Test` set; the tour hash; the bench (one less
  scene search a frame in several Updates).
