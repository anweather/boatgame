# W02. The world wraps east to west

**Size:** S · **Milestone:** M2

## Goal

The user, 2026-11-18: the world wraps east to west, with an ice wall to the north and a long sandy beach
with a sandstorm beyond it to the south. Size (the user): 40 map squares around (240 km, about 12 hours'
sailing to circle it) by 20 north to south (120 km), about 480 islands. Today the sea goes on for ever
(D13: 6 km squares from the seed). This: the wrap.

## Build

1. The map is 40 squares around: sailing east past the last square brings you to the first, seamlessly.
   The islands' grid, the weather (cells, fronts, storms, B105's drift), the swell and the sea's waves
   all repeat with that period, in the sums the core builds; no seam to see or feel.
2. Positions stay small: a raft crossing the seam is moved by the circumference with everything near it
   (the crew, loose things, the camera), the same on every machine in a session.

## Done when

- Core tests: the islands, weather and waves equal across the seam (x and x + 240 km); a raft sailed
  across it by script, and two players across it together.
- The check layers the change touches; ADR D13 updated (the world's size and edges).
