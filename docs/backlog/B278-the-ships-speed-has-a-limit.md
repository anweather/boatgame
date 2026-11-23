# B278. The ship's speed has a limit: the waves she makes hold her near 12 knots

**Size:** S · **Milestone:** M1 · **Needs:** B273 · **Found by B277**

## Goal

B277 measured the ship at 20 to 44 knots in a strong wind or a gale: nothing limits her speed. A hull 28 m long
makes waves that hold her to about 12 knots however hard she is pushed. That is a fault, not a choice; what the
sails do to her heel and what a storm costs are the user's (B279) and are not changed here.

## Build

1. In the core, from B273's branch: the drag of the waves a hull makes, rising steeply as her speed nears the
   speed her waterline length allows, from the plan's own length, in the shared hull code only if the raft's and
   canoes' lines stay as they are (else for hulls that state a waterline length).
2. Her speeds in a fresh wind stay within a tenth of B273's (8.7, 9.0, 7.4 knots).
3. B277's weather table made again (`node tools/sailing.mjs weather`): what now goes over and when, beside before.

## Done when

- Her greatest speed on any wind in a strong wind, a gale and a storm: 13 knots or less, with the table before.
- Her fresh-wind speeds and rowing speeds within a tenth of B273's; the raft's and canoes' `sailing.mjs` lines
  unchanged.
- The weather table before and after in `docs/backlog/pictures/B278/`.
- `dotnet test core` and the boats' long tests.
- The check layers the change touches.

## Not in this task

- Sails that heel her, reefing, the oar ports' lids, what a great storm costs (B279, the user's).
