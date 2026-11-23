# T11. A raft that sails in the core (a split node)

**Size:** S · **Milestone:** process

## Goal

The user, 2026-11-18: decouple more from Unity, so more work runs (and is proved) without an Editor:
on cloud builders, in seconds, beside the core weather. Today the core has the weather, the sea's waves
and the island plans, but not the raft: every question about sailing (the first trip, a gust, a calm's
coasting, the swell's roll) needs a Unity scripted run.

## Build

1. The curator, with a builder's survey of `Boats/Boat.cs`, `Hull.cs`, `HullShape.cs`, `Bilge.cs`: split
   into short specs (each under 6 "Done when" lines) to move the raft's sums (floating, the sail's push,
   the keel and drag, the rudder) into plain C# the core builds, the Rigidbody and drawing staying in a
   thin Unity part, with the forces the same to the last bit (the scripted run's hash unchanged).
2. Last of them: a core "quick run" that sails the first trip and the calm and gust scenes without Unity.

## Done when

- The specs in `docs/backlog/` and `tasks.json` with their needs; the first one ready.

## Split (the curator, 2026-11-18)

T13 the forces through a body interface; T14 the hull in the water; T15 a raft that moves in the core
(a plain rigid body, the boat's step out of `Boat.FixedUpdate`); T16 the quick run without Unity.
