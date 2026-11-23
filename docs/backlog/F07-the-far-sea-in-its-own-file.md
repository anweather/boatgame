# F07. The far sea's drawing sits apart from the near sea's

**Size:** M · **Milestone:** M1 · **Needs:** F06 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The function that colours every sea pixel has been edited by 38 commits for 17 tasks; a far-view change and a near-view change meet in it.

## Build

The review of the far field's batch (`docs/studies/audit-2026-11-22/review-batch2.md`, finding 1): the sea has no far branch today, so all 12 of its remaining screen reads run on far pixels too, and nothing stops a far colour being read from the screen again. This task makes the branch real: past a set distance the sea's pixel runs only the far include.

1. The far sea's colour (haze, far whitecaps, glitter) in its own include, marked far in `tools/layers.txt`; the near water (seeing through to the hull and seabed, the wake, the near foam) in another, marked near, the only place that may read the screen.
2. Lint: the screen's colour and depth pictures are named only in the near-water include.

## Done when

- The screen reads that can run on a far pixel: 0 (T62's lint count, 12 today), and one added to the far include on purpose fails lint.
- The horizon set and the golden views before and after: nothing moves past the golden limits.
- A change made on purpose to the far include (the haze doubled) moves no near-only picture; one to the near include (the wake's foam off) moves no far-only picture: the two tables.
- The check layers the change touches.

## Not in this task

- Any change to the look.
