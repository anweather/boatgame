# B147. The forest island: its place and its shape

**Size:** M · **Milestone:** M2

## Goal

The second island (D03, D04; the user, 2026-11-19: "make sure it's unique when compared to the first two").
The home island is a low green hill (118 m across the round, 27 m high) with palms, a reef and the village; the wreck
island a bank of sand. The second is **the forest island**: big, tall and dark, a different place to stand on.
Its design is in `docs/backlog/D04-the-second-island-specs.md`.

Where it lies and what its ground is, as plain C# (the plan, no drawing), the same on every seed in the ways the story needs.

## Build

1. `IslandPlan.Forest(seed)`, placed as the wreck island is (fixed by rule, not left to the squares): 6 km from the village's dock, on a bearing chosen so the crossing runs across the usual wind and the home swell (a reach both ways, not dead before or into it), the middle out of sight of both islands from a raft's eye (land under the horizon for at least 1.5 km).
2. Its shape, unlike the other two: about 900 m long and 500 m wide, a ridge rising to a peak about 150 m high; on the weather side sheer cliffs straight into deep water, no beach and no reef; on the lee a cove with a short beach of black sand, the one landing; a steep valley from the peak down to the cove carrying a stream; ledges and a step in the cliff for a waterfall (B151).
3. A new kind if the kinds there are cannot make it (`IslandKind.Tall`, GLOSSARY: forest island, added), and named places on it as the home island has: the landing, the stream's mouth, the waterfall's foot, the shrine's ledge (B154), where the logs come down (B152).

## Done when

- `IslandPlanTests`: its place for seeds 1 to 5 (distance and bearing from the dock), its size and peak, the cliff side's depth 20 m out, the cove's beach, the named places on land and reachable on foot from the landing.
- The crossing's middle out of sight of land, by the curve of the world (`tools/weather.mjs` or a core test), for seed 1.
- No other island within 2 km of it on seeds 1 to 5 (the squares' islands kept clear).

## Not in this task

Drawing it (B148, B149, B150); a teleport to it (B155).
