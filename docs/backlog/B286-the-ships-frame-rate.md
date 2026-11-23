# B286. The frame rate from the ship's wheel is within a tenth of the raft's

**Size:** S · **Milestone:** M1 · **Needs:** B261 · **Found by B261**

## Goal

From her wheel the game runs 154.6 frames a second against 196.2 aboard the raft in the same run (21% under). The cost is her simulation, not her drawing: `Hull.FixedUpdate` 1.31 ms against 0.72 (her hull's faces in the water), `Boat.FixedUpdate` 0.49, `Boat.LateUpdate` 0.34 against 0.10.

## Build

1. Her hull's faces in the water worked out at the cost of a raft's, or less often, with no change she can be measured to feel: her course, speeds, roll and lean as B281's and B283's tables.
2. A kept frame-rate line for the view from her wheel.

## Done when

- The view from her wheel within a tenth of `aboard-fair` in the same run, three rounds; the line kept.
- B283's speeds, B281's lean and the weather table made again: the same within their own limits.
- The check layers the change touches.

## Not in this task

- Her drawing.
