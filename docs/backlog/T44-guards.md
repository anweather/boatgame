# T44. Guards: each playtest problem a check that fails while it is there

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22**

## Goal

Each of the user's playtest problems, and each thing proved once by a task's own tool, becomes a guard: a pass or
fail with a number, run in the nightly (T42) and in every batch. A guard written before its fix fails today and
turns green when the fix lands (the Mac is fixing 0.0.10's problems now: B239 to B249).

## Build

1. `tools/guards.mjs [name...]`: one runner, each guard a small file in `tools/guards/`, against a build (or the
   Editor where a build can't). Each prints its number, its limit and pass or fail, and saves a picture or a short
   film when it fails.
2. Guards for 0.0.10's problems first:
   - the body never inside the boat, the mast or the spars, for every hold (B241);
   - walking on grass and up the hill at least 85% of the path's speed; no grass on the path (B245);
   - a jump off the boat overboard only where the water is 1.5 m deep (B240);
   - the moored rafts still, seen from each of three players, and one taken by a joiner (B246);
   - how far you see on a clear and a grey day (B242);
   - the horizon the same with and without a near thing in front (B239);
   - no exception from our code in the build's log at start and over the playthrough.
3. Then the existing proof tools that still matter wrapped as guards (hands within reach, the tied raft loads
   tied, the hut walked into, the gust, the poured castle, the frame meter's slowest frame arriving at each
   island). List the tools left out and why.
4. A rule in `docs/backlog/README.md`: a playtest problem is done only with its guard in the set.

## Done when

- `guards.mjs` run at the tip: which pass and which fail (the 0.0.10 ones failing, each with its film), and the
  time the whole set takes.
- The tools' tests; `tools/CLAUDE.md` updated.
