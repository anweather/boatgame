# B67. Steering by sound in fog

**Size:** S · **Milestone:** M1 · **Needs:** B66 (how fog looks), B64 (voices by distance)

## Goal

In fog a crew finds its way by what it hears: the surf on a reef, the
birds over their island, the village's fire and voices, a crew mate's
horn. Fog does not muffle them; their direction must be clear enough to
steer by. Nothing new on the screen. Split from the first fog spec by D02.

## Build

1. Check each of those sounds is placed where it comes from (B05) clearly
   enough to steer by in fog, and fix any that is not.

## Done when

- By script, in fog, 150 m off the home island's reef: the surf's level
  and its direction against the true bearing, within 20 degrees; the same
  for the horn at 100 m and the village's fire at 300 m.
- A short recording or list for the user of what can be heard; the check
  layers the change touches.
