# B19. The view is never inside your own body

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

The player never sees the inside of their own shoulders, chest, arms or hat,
in any pose; and the scripted run can tell when they would.

## Now

- The player's body is the dressed robot (`Look/RobotBody.cs`), posed from
  the eyes by `Sailor` (`robot.Pose(...)`, two call sites: aboard, and afoot).
  The head is shrunk away; the chest is set back (`back`); hanging on and
  swimming set it back and down further (`Sailor.cs`, "var from =").
- The user reported shoulders in view while swimming (fixed by eye, in two
  pictures). **Nothing measures it**, so it will come back: `Play/Probe.cs`
  only counts the view inside *colliders*, and the body has none.
- The camera's near plane is 0.05 m (`Editor/SailingTestBuilder.cs`).

## Build

1. **A measure**, in `Probe`: each frame, the least distance from the camera
   to a set of the body's bones that can come into view (both shoulders, both
   upper arms' midpoints, the chest, the neck), less a bone's radius (take
   0.09 m for arms, 0.16 m for chest and shoulders). `RobotBody` exposes those
   transforms (a small read-only list). Also whether any of them is in front
   of the camera and inside a cone of 50 degrees about the view's forward at
   under 0.25 m.
   Report: `body nearest the view 0.31 m, in the view 0.0%`.
2. **Test scenes that try it**, added to the scripted run (`tools/tour.sh`)
   as test scene 10: standing
   and looking straight down, then up; running; swimming looking level, down
   45 degrees and up; under water swimming down; hanging on to the raft's
   side; carrying a log looking down; on a dive; aboard holding the tiller
   looking down and back over each shoulder. A few seconds each, driven by
   `TestLook` and the test hooks.
3. **Fix every pose where the body is in the view** (nearer than 0.12 m in
   that cone). Prefer moving the body (`from`, `back`) or shrinking the
   offending bone's scale for the owner only, over moving the eyes. Do not
   change how the body looks to *other* players.

## Done when

- The scripted run's new line says the body was in the view 0.0% of frames over all
  of test scene 10's poses, and gives the nearest it came.
- Deliberately undoing the swimming fix (`from` back to `head`) makes the
  same line say more than 0%: the measure works. (Put the fix back.)
- Pictures of four poses (looking down ashore, swimming, hanging on,
  carrying) in `docs/backlog/pictures/B19/` show hands and legs where a
  person would see theirs, and no inside faces.

## Not in this task

- A new figure (B18).
- The body's look to others.

## Notes

- Looking straight down ashore should show legs and feet; looking down
  aboard, knees. If a fix hides the body entirely in a pose, that is worse
  than a little clipping: say so and stop short.
