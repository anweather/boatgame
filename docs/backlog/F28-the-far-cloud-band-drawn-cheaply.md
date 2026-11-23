# F28. The far cloud band drawn cheaply, so far clouds can reach the horizon

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Found by F24 (blocked on it)**

## Goal

F24 (`origin/task/F24-far-clouds-reach-the-horizon`) mends the night's black bank and the band on the line from height: the sky in the 2 degrees over the line at midnight goes from 7 to 19 of 255 up to 28 to 29, level with the sky 10 degrees up. But marching the clouds past 60 km costs 9 to 15% of the frame on every view with an open horizon (fair-sea 12.7%, sunset 13.3%), so it could not merge. The user on the same idea for the sea: "even if it's something that's like a LOD low quality thing."

## Build

1. Take F24's branch as the start. Past the distance where a cloud is smaller than a few pixels, draw the far band at a lower detail: fewer, longer steps, a coarser picture, or the band worked out once every few frames and kept; say which and why.
2. The hand-over from near clouds to the far band cannot be seen as a line, and B194's streaks do not come back.
3. The overcast night's pale glow band at the line (18 to 25 of 255 against 13 at 10 degrees up, found by F24) goes: the glow at the line no brighter than the sky above it.

## Done when

- Three rounds of the frame rate: every view within its kept line.
- F24's own numbers still hold: the night table (the sky 2 degrees over the line against 10 degrees up), and from 250 and 500 m no band on the line.
- The far-cloud views (B194's, the sunset, the storm's edge) before and after, for the user: `docs/backlog/pictures/F28/`.
- F24 and F28 merged together, F24 set done.
- The check layers the change touches.

## Not in this task

- The sea's own light at night (F11).
