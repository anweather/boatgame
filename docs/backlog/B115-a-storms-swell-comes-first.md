# B115. A storm's swell arrives before the storm

**Size:** S · **Milestone:** M1 · **Needs:** H02, B105

## Goal

The user, 2026-11-18: keep the waves realistic. Real swell is raised by distant storms and steady winds over
long open water; the long waves outrun the short and travel thousands of kilometres, smooth and regular.
Islands bend it, and Pacific navigators read that to sense land beyond sight (the Marshall Islands' stick
charts). Ours today: one swell from one quarter (H02, `SeaWaves.FarSwell`). This: a storm's long waves outrun it, so a new swell from a new quarter is an early warning of a
storm coming from there: a sign to read (D2), before its clouds show.

## Build

1. Each storm sends a swell outward from where it is (B105: storms drift), its longest waves first; at a
   place, a storm's swell arrives an hour or more of game time before the storm, from the storm's
   direction, growing as it nears, under the steady swell (H02); one that will not come near sends less.

## Done when

- By script (the core where it can): at the village and on a crossing, for three storms, when their swell
  arrives, its direction against theirs, its period and height, against when their clouds are in sight.
- The check layers the change touches.
