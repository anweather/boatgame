# T53. The horizon set: about 80 views of where sea and sky meet

**Size:** S · **Milestone:** M1 · **Needs:** T52 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

A fixed set of horizon views at many hours, weathers, heights and detail levels, taken from the build each batch.

## Build

1. `tools/horizon-views.txt`, in T52's syntax: from 300 m off the dock at eye height, 8 hours (0, 5.5, 6.3, 10, 12, 16, 17.9, 20) by 5 weathers (fair, grey, fog, a storm's edge, wind level 4); 6 heights (2, 15, 60, 250, 500 m, and 3,000 m marked `high`) level, 30 degrees down and straight down at noon; over the home and forest islands looking down from 60, 300 and 500 m; 4 below the surface as a swimmer (0.5, 3, 10, 30 m); a player, a palm, a sail and a mast across the horizon at noon and sunset with the camera rocking as on a raft in a 1 m swell (three pictures a view, at fixed moments); ten of the above again at detail 0.
2. `node tools/views.mjs tools/horizon-views.txt <folder>` and a contact sheet of the set.

## Done when

- The whole set from the build in under 10 minutes; twice running, each picture's two takes within the golden limits (views marked `loose` named).
- The contact sheet in `docs/backlog/pictures/T53/`.
- The check layers the change touches.

## Not in this task

- Judging the pictures (T54).
