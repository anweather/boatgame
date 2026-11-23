# B283. The ship's speed across the wind is the plan's again, and her speeds are judged against the plan

**Size:** S · **Milestone:** M1 · **Needs:** B281 · **Found by the curator (B273 to B281)**

## Goal

Across a fresh wind the plan (B260) gave her 9.4 knots. Each task since kept her "within a tenth of the last
one": 8.7 (B273), 8.5 (B278), 8.0 (B281), and the long speed test was moved to the last one each time. She is now
15% under the plan with nobody having decided it. A kept answer moves by a decision, not by a tenth at a time.

## Build

1. In the core, from B281's branch. Where the 1.4 knots went, in a table: the old steering-driven oars taken off,
   the wave drag near her cruising speed, the lean and the leeway it brings, the held wheel's drag.
2. Her speeds across, broad and running in a fresh wind within a twentieth of the plan's 9.4, 8.8 and 7.6, by the
   plan's own numbers (sail area, the wave drag's start), with her top speed still 13 knots or less, her turning
   140 m or less, her balance and lean as B281 left them.
3. The long speed test judges her against the plan's three numbers, written in the plan, not against the task
   before.

## Done when

- The table of where the speed went.
- Her three speeds against the plan's, each within a twentieth; top speed, turning, lean and the oars' share of
  the minute as B281's tables, made again beside them.
- `dotnet test core` and the boats' long tests; the raft's and canoes' `sailing.mjs` lines unchanged.
- The check layers the change touches.

## Not in this task

- Unity.
