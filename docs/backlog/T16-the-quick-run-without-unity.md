# T16. Sailing's quick run without Unity

**Size:** S · **Milestone:** process · **Needs:** T15

## Goal

The user, 2026-11-18: decouple the boat from Unity first, so sailing can be changed and proved without an
Editor (on cloud builders, in seconds). Split from T11. Today every force-maker (`Boats/Sail.cs`, `Oars.cs`,
`Motor.cs`, the rudder, `Anchor.cs`, `Hull.cs`, `Bilge.cs`) takes a Rigidbody and a Transform, but only to
ask a point's velocity, the mass and centre, to turn local into world, and to add a force at a point. This: the questions the quick scripted run asks about sailing, answered in the core in seconds.

## Build

1. A core tool (`dotnet run`, and a line in `tools/`) that sails the first trip from the wreck to the
   village with the starting wind and the gust (steered as `TourRunner` steers), a calm's coasting (B87),
   and the swell's roll against heading (H02), printing lines like the scripted run's.

## Done when

- Its lines beside the Unity quick run's for the same scenes (times and speeds within 15%), and what differs
  and why (no collisions, no players' feet).
- Written into `docs/backlog/README.md`'s check layers as a layer before the Unity run.
