# B183. The woven sail breaks the raft's mast too soon

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B155 (the Mac)**

## Goal

On the crossing toward the forest island the woven sail (B10, 12 to 18 m2) broke the raft's mast at wind level
2.7, a moderate breeze (`docs/backlog/LOG.md`, B155). The sail the village weaves for you should be usable in the
winds you sail in; a mast should break only in a strong wind, with its warning sign first (D2), as the first
trip's gust does (B39).

## Build

1. Find why: the load the woven sail puts on the mast against the mast's limit, at each wind level, beside the
   old sail's.
2. Set the limit (or the sail's load) so the raft's mast under the woven sail holds to wind level 5 at least,
   breaks only past it, and the mast creaks and the sail strains as the warning before it does. The first
   trip's gust still breaks the old mast near the dock (B39 unchanged).

## Done when

- A table, wind level 1 to 8: the load on the mast, the limit, holds or breaks, old sail and woven, before and after.
- The first trip's gust still breaks the mast (the quick run).
- The check layers the change touches.

## Not in this task

How the crew reaches the forest island (B155, waiting on the user).
