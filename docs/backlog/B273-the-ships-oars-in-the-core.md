# B273. The ship under oars, in the core

**Size:** M · **Milestone:** M1 · **Needs:** B270 · **Split from B263 (D21): its half that needs no Unity**

## Goal

B263 puts many oars on the ship, worked from one rowing place. B270 found that at 40 degrees off the wind her
square sails barely drive her (2.1 to 2.8 knots, 11 to 15 degrees of wheel): that is where a player rows. This is
the oars' numbers and their tests in the core, so the Unity half only draws them and takes the hands.

## Build

1. From B270's branch: the oars of the plan (24 ports, three rowing places) as forces on the hull from the blades'
   own pull through the water, in the game's own oar code where the raft's and canoes' fits; one place manned works
   every oar, a second and third add power.
2. Numbers set and said: one player about 3 knots in a calm, what each further player adds; rowing with sails adds.
3. Turning by oars alone (one side pulling, the other backing), and stopping her from 3 knots.
4. Into the wind where the sails fail: her speed straight upwind and at 40 degrees off it under oars, in a fresh wind.
5. The blades' reach against the sea's surface in a 1 m swell: the share of strokes that dip.

## Done when

- A table in a calm: one, two and three players' speeds; a full turn by oars alone (the time and the width); the
  stop from 3 knots.
- Straight upwind and at 40 degrees in a fresh wind, one player rowing: she makes way (the speeds).
- The share of strokes that dip in a 1 m swell.
- `dotnet test core` and the boats' long tests; the raft's and canoes' `sailing.mjs` lines unchanged.
- The check layers the change touches.

## Not in this task

- Anything drawn, heard or in Unity (B263).
