# T13. The boat's forces through a seam, not the Rigidbody

**Size:** S · **Milestone:** process · **Needs:** T12

## Goal

The user, 2026-11-18: decouple the boat from Unity first, so sailing can be changed and proved without an
Editor (on cloud builders, in seconds). Split from T11. Today every force-maker (`Boats/Sail.cs`, `Oars.cs`,
`Motor.cs`, the rudder, `Anchor.cs`, `Hull.cs`, `Bilge.cs`) takes a Rigidbody and a Transform, but only to
ask a point's velocity, the mass and centre, to turn local into world, and to add a force at a point.

## Build

1. A small plain interface for a body (a point's velocity, mass, centre of mass, velocity, local to world
   and back, add a force at a point; whatever the force-makers ask), implemented in Unity by a thin
   wrapper of the Rigidbody and Transform. Sail, oars, motor, rudder and anchor take it instead.
2. Those files build in the core (`core/`), with a core test of each one's force for a few set cases.

## Done when

- The scripted run's hash unchanged (the same sums in the same order); `dotnet test core` runs the new tests.
- The check layers the change touches.
