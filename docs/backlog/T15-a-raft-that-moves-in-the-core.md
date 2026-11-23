# T15. A raft that moves in the core

**Size:** S · **Milestone:** process · **Needs:** T14

## Goal

The user, 2026-11-18: decouple the boat from Unity first, so sailing can be changed and proved without an
Editor (on cloud builders, in seconds). Split from T11. Today every force-maker (`Boats/Sail.cs`, `Oars.cs`,
`Motor.cs`, the rudder, `Anchor.cs`, `Hull.cs`, `Bilge.cs`) takes a Rigidbody and a Transform, but only to
ask a point's velocity, the mass and centre, to turn local into world, and to add a force at a point. This: a body in the core that the forces move, so a raft floats, sails and turns without Unity.

## Build

1. A plain rigid body for the core (mass and inertia as `Boat.Weigh` makes them, forces at points, gravity,
   stepped at `GameClock.PhysicsStep`), implementing T13's body; no collisions yet.
2. The boat's step out of `Boat.FixedUpdate` into a plain class both use (the crew's hands, the rudder,
   oars, sail, motor, anchor, the mast's strain), Unity keeping only what is Unity's.

## Done when

- The scripted run's hash unchanged; in the core a raft settles at its waterline, sails at a set wind
  within 15% of the speed the Unity scripted run gives, turns with the rudder.
- The check layers the change touches.
