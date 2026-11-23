# B17. Frame rate measured with everything in, and what it costs

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

Know the frame rate of the game as it now is, in the places a player will
be, and put right anything that has become slow. The last benchmark was
before the reef, the fish, the village, the wrecked beginning, multiplayer,
the robot body and the breaking waves.

## Now

- `tools/bench.sh [width height]` runs a build through ten fixed views
  (`Play/FrameMeter.cs`, `Views`) and prints a table; each view's main-thread
  costs by method go to `<name>.costs.txt` (`Play/Cost.cs`).
- Last numbers (2026-11-15, RTX 4080 Super, 2560x1440): 250 to 440 fps. The
  target is 60 fps on an RTX 4070 at 1440p (`unity/CLAUDE.md`).
- The ten views are all at the old start (the origin) or the home island.
  **None is at the starting island, the village at night, under water over the
  reef, in the storm, or with a second player.**
- A build with `-bench` begins aboard (`Castaway.Wanted` is false for it).

## Build

1. **Six more views** in `FrameMeter.Views` (same form as the others; places
   from `IslandPlan.Wreck(seed)`, `IslandPlan.Home(seed)`, `Castaway.StormAt`):
   - `wreck-beach`: on the starting island's beach looking out to the smoke.
   - `village-night`: in the clearing at hour 21, the fire lit.
   - `dock-night`: from the water at the dock head, the torches on the water.
   - `reef-under`: two metres under, over the home island's reef, looking along it.
   - `the-storm`: at `StormAt` with the storm forced (`Castaway.Storm(true)`
     needs `Begun`: give the bench its own way to force it, `Sky.force =
     Castaway.StormSky` and the sea by hand as `Storm` does).
   - `surf`: low over the starting island's shallows, looking along the shore.
2. **Run `tools/bench.sh 2560 1440`** and put the table in the log, beside
   the last one. Read each view's `.costs.txt`.
3. **Anything under 144 fps on this machine, or any view more than 25%
   slower than its last number, is looked into**: find the cost (the costs
   file for the main thread; for the graphics card, turn things off one at a
   time in an Editor session: clouds, the sea's foam, the reef, the fish,
   the village's lights and particles) and fix it if the fix is small
   (culling by distance, a lower update rate, fewer particles far off). If it
   is not small, write it up and add a row to the tracker.
4. **New components get their cost line** if they lack one: `Village`,
   `Castaway`, `Flotsam`, `Probe`, `PauseMenu`, `HelmHud` (check each
   `Update`, `LateUpdate`, `FixedUpdate`, `OnGUI` opens with `Cost.Of`).
5. Update the numbers in `unity/CLAUDE.md` and the handoff.

## Done when

- The bench table for all sixteen views is in the log, with the previous
  ten beside them.
- No view is under 144 fps on this machine, or the ones that are have a
  cause named and a tracker row.
- No single main-thread method costs over 1 ms in any view, or it is named.
- The scripted run's "slowest frame" numbers are not worse.

## Not in this task

- Another machine (B29). Quality settings (B14 has three levels).

## Notes

- The bench opens a window for some minutes; do not run anything else that
  uses the build meanwhile.
- A 24 to 33 ms single frame in island views was seen before and not chased
  (an island being raised, most likely). If it is still there, say where.
