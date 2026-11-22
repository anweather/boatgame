# T52. The build writes its own pictures of a list of views

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user plays builds, and nothing has ever looked at a build's picture: of 271 finished tasks, 116 closed on pictures or films, none from a build. The built game takes the pictures itself.

## Now

`BenchViews` and `FrameMeter` already move the camera to named views in a build and hold their weather; `tools/golden.mjs` holds the view syntax; the audit's `sweep.mjs` (`C:\Users\Andrew\Audit\2026-11-22\work\me\`) flies the player to a view in Play mode. A Windows Firewall prompt appears for a new `Boat.exe` and covers the window: the pictures must come from the game's own frame, not the screen.

## Build

1. A switch on the built game, `-views <file> <folder>`: it goes to each view in the file, as the bench goes to each of its views, holds the clock and the weather the view names, waits until the islands and far shapes are made, saves a PNG named for the view, and quits. A view is a place, a height, a yaw and pitch, a field of view, an hour, a weather (as `tools/golden-views.txt`'s), a world radius, a detail level, a near thing in front (figure, palm, sail, mast, none), a camera that rocks or holds still, and a layer (all; far only: no boats, players, islands or near things; near only: the raft and one's own body on flat grey).
2. `node tools/views.mjs <views file> <folder>` runs it on the build (the graphics lock taken) and lists what was written. The same file runs in the Editor's Play mode with `--editor`, so the two can be set side by side.
3. `golden.mjs take` takes its pictures from the build by default (`--editor` for the Editor), from the same code path.
4. A view may place the eye anywhere, at any height and below the sea, with the player flown there so that everything keyed to the player follows.

## Done when

- The 24 golden views taken from the build twice: every region of every view within the golden limits between the two takes (the table).
- The same 24 from the Editor against the build: the table of each region's difference, whatever it is; any view over the limits named in the log with its compare picture.
- A far-only and a near-only picture of `horizon-noon`, in `docs/backlog/pictures/T52/`: no raft or figure in the first, no sea or sky in the second.
- The 24 views from the build in under 6 minutes.
- The check layers the change touches.

## Not in this task

- Any change to how the game draws. A difference between the Editor and the build is logged, not fixed.
