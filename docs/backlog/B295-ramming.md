# B295. Ramming: a boat struck by another's bow is holed and left sinking, never sunk outright (D24)

**Size:** S · **Milestone:** M4 · **Needs:** none · **From the design session, the user's answers of 2026-11-23**

## Goal

D24: a boat is a weapon and a target. A bow that strikes another hull fast enough holes it (`Boat.Strike`, as on a
reef: harder is worse) and it takes water; a fight never sinks a boat on its own (the user, 2026-11-23): bailing
and patching can still save her, only the sea finishes a boat.

## Build

1. In the core: boat against boat uses the hull strike both ways, the rammed side holed by the closing speed and
   the two masses; the rammer's bow holed less (a ram's bronze less still, a later part).
2. Holes from a fight cap the inflow so that a crew bailing as hard as it can keeps her afloat.
3. The boats pushed apart by the strike, through their physics.

## Done when

- The ship ramming a canoe beam-on at 3 m/s holes it; at 0.5 m/s it doesn't.
- No fight alone sinks a boat that is being bailed by its full crew.
- `dotnet test core`.

## Not in this task

- Boarding.
