# B281. The ship can be rowed in a fresh sea, and a strong wind warns before it puts her rail under

**Size:** S · **Milestone:** M1 · **Needs:** B280 · **Found by B280**

## Goal

B280 found two things wrong with the values, not the mechanics. With the lids shutting themselves the oars can be
worked only 3% of a minute when she is rowed in the fresh sea, so the ship cannot be rowed in the weather where
her sails fail (B270: she is rowed at 40 degrees off the wind). And across a strong wind her rail goes under 4 s
after she passes 20 degrees: a warning a player cannot act on (D2: every danger has a sign that can be read).

## Build

1. In the core, from B280's branch. The oar ports sit higher in the plan (and the oars' length and angle with
   them), or the lower deck does, so that rowed in the fresh sea the oars work most of the time; the lids still
   shut in a gale. Say what moved in the plan and what it does to the headroom (2.0 m) and to B268's parts.
2. `SailLean` and what else it needs so that across a strong wind under all sail she settles leaning hard with her
   rail near the water and stays there, and only a gale under all sail puts the rail under, at least 20 s after
   she passes 20 degrees. Across a fresh wind she still leans 5 to 10 degrees.
3. B280's tables made again beside the old ones.

## Done when

- Rowed in the fresh sea, lids shutting themselves: the oars worked at least 80% of the minute, no water in; in a
  gale the lids shut.
- Across a strong wind, all sail: her steady lean and the rail's clearance; across a gale: the seconds from 20
  degrees to the rail under, 20 or more.
- Her speeds within a tenth of B278's, the turning circle 140 m or less, one player 3 knots in a calm.
- `dotnet test core`, the boats' long tests, B268's rules (no part in a walkway, rails, boards) on the moved plan.
- The check layers the change touches.

## Not in this task

- Unity.
