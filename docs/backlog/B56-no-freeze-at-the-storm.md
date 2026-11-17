# B56. No freeze when the storm skip point puts you in the storm

**Size:** S · **Milestone:** M1

## Goal

The storm skip point (F8) puts the raft in a storm. In the scripted run's
"the storm, hands empty" scene the slowest frame is about 0.6 s (596 ms
on the tip before B07, 611 after; the spec's limit for a frame is 33 ms).
A player would see the game stop for over half a second. Find where that
frame goes and take it out; and check that a storm arriving in play, not
by the skip point, has no such frame.

## Build

1. Find the cost: the profiler or `GameClock.FrameTookSeconds` around the
   skip, by step (what the skip point sets up, what the first frame after
   it builds: the sea's memory of the wind, the sky's probe, the island
   streaming, the storm's clouds, sound).
2. Take it out: done ahead, spread over frames, or not needed. The skip
   point's end state (where the raft is, the weather) is unchanged.

## Done when

- The scripted run's storm scenes: the slowest frame under 33 ms in each
  (the line's own number), on three runs.
- A storm arriving in play at the village (`pace.mjs village`, the home
  waters as stormy as anywhere): the slowest frame from its first warning
  sign to its end, under 33 ms.
- The other skip points (F6, F7, F9): their slowest frame after the skip,
  before and after (a table); none worse.
- The scripted run's other numbers unchanged but for what this task means
  to change; the always-checks; lint clean.
