# F01. A new game's world bends as one of 2,000 km radius

**Size:** S · **Milestone:** M1 · **Needs:** T53 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user (2026-11-22): the horizon 1.5 km from the raft "feels a little close"; 2,000 km. The radius is only the drawing's: the boats and waves stay flat and the sailed world keeps its size.

## Build

1. `WorldShapes.NewGameKm` 2,000. A save keeps the radius it was made with.
2. Whatever was tuned to 600 km (the sea's hazed edge, the sky's hidden strip, far islands' rise) follows the radius; name any number that had to be typed again.

## Done when

- From the deck (eye 2 m) the horizon at 2.8 km and a 10 m palm top first seen at about 9 km: the two numbers from `WorldShapes`, and the horizon set's deck views before and after in `docs/backlog/pictures/F01/`.
- A save made at 600 km loads at 600 km (a test).
- The check layers the change touches.

## Not in this task

- The bent sea (F05).
