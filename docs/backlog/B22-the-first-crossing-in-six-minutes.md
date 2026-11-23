# B22. The first crossing takes about six minutes

**Size:** S · **Milestone:** M1 · **Needs:** B01 (it measures the crossing)

## Goal

From pushing off the starting island to reaching the village's dock is about
six minutes of sailing (the user, 2026-11-15: "let's make first crossing
like 6 minutes"; earlier: "20 min might be too much"). It was 1.5 km and
about 26 minutes.

## Now

- The distance is one number: `IslandPlan.WreckAway` (1500 m), from the
  village to the starting island's beach (`Sea/IslandPlan.cs`, `Wreck`).
- The raft's speed under sail is 0.95 m/s in the 6 m/s wind the world
  starts with (`tools/tour.txt`, lines 2 and 5), from `BoatDesign.Raft`:
  `sailArea` 9, `slips` 0.35 (how much of the water's pressure drag it
  feels), and 1.43 m/s by oar (`pushPerRower` 260).
- B01 gives the scripted run a test scene that sails the whole crossing with a
  helmsman and prints the minutes.
- An island is lost in the haze at about 2 km, so at any distance that
  gives six minutes the village's island is in plain sight under its smoke
  from the beach. That is accepted with the six minutes.

## Build

1. **Both numbers, not one.** Make the raft a little quicker and the
   crossing much shorter:
   - The raft under sail: about 1.5 m/s in a 6 m/s wind (not over 1.8: it is
     still a raft, and the next boat has to feel faster). Use `slips` and
     `sailArea`; keep the oars a little slower than the sail in a fair wind
     and faster in a light one.
   - The distance: what then gives six minutes on B01's test scene. About
     550 m; find it by running the test scene.
2. **Room for both islands.** The two islands' grounds must not overlap:
   the distance between their middles must be more than `Home.half +
   Wreck.half + 20` (print both). The starting island must be outside the home
   island's reef and its rocks. If six minutes cannot be had without the
   islands touching, stop at the nearest distance that keeps them apart, say
   what time that gives, and leave the rest to the raft's speed.
3. **The starting island stays upwind:** north-east of the village, as now (the
   reason is in `IslandPlan.Wreck`'s comment). The village's dock and the
   home reef's gap face it, as now.
4. **Update what depends on the distance:** `IslandTests` (it checks
   `WreckAway` to 80 m), the smoke and glow (`Village.seenFrom`, the smoke's
   height: from 550 m a 250 m column is very tall; bring it to what looks
   like a village's fire from there and still shows over the palms: look at
   one picture from the beach), D16's "As built", the handoff's numbers.
5. **The boat speed table** (`tools/polar.sh Raft`) after the speed change:
   it sails, it does not flip over, it does not break its mast at wind
   level 3.

## Done when

- The scripted run's crossing line says between 5 and 7 minutes, twice running.
- The raft still gets off the beach (line 2: not aground more than 2 s) and
  can still be rowed out of the village (line 3).
- The tests pass, with `IslandTests` checking the new distance and that the
  two islands' grounds do not overlap.
- One picture from the starting island's beach at the start, by day, in
  `docs/backlog/pictures/B22/`: the frame, the sea, the island and its smoke.
- `tools/net.sh <folder> 70 local warp` passes (the skip points use the plans).

## Not in this task

- Any other boat's speed. The length of later crossings (islands are 6 km
  apart: D13). Time hurried on (F5) as an answer.

## Notes

- With the raft quicker, it heels more and a player with empty hands slides
  sooner (`Sailor.slipRaft`, 20 degrees; Q8). Report the scripted run's "tipped to"
  on the open-sea line before and after; do not change the threshold.
