# T14. The hull in the water, in the core

**Size:** S · **Milestone:** process · **Needs:** T13

## Goal

The user, 2026-11-18: decouple the boat from Unity first, so sailing can be changed and proved without an
Editor (on cloud builders, in seconds). Split from T11. Today every force-maker (`Boats/Sail.cs`, `Oars.cs`,
`Motor.cs`, the rudder, `Anchor.cs`, `Hull.cs`, `Bilge.cs`) takes a Rigidbody and a Transform, but only to
ask a point's velocity, the mass and centre, to turn local into world, and to add a force at a point. This: the floating, the drag and the water aboard.

## Build

1. The sums of `Hull.cs` (buoyancy over the hull's triangles from `HullShape`, drag, slam) and `Bilge.cs` (the
   water aboard and bailing) in plain classes taking T13's body and the core's sea (`SeaWaves`); the two
   components keep only their Unity parts and call them.

## Done when

- The scripted run's hash unchanged; core tests: a hull at rest in still water floats at its design's
  waterline; a swamped hull's water level.
- The check layers the change touches.
