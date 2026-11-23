# T65. A view taken alone is the same picture as in the whole set

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Split from T62 (its fifth line, not met)**

## Goal

T62 made the clouds agree to the bit between a view taken alone and in the set, but the sea still differs: foam, the sunset's reflection (worst 162 of 255) and the village's smoke carry what happened in the views before. Its try also left a storm view with less foam than play has and let the raft drift out of `raft-near`. A check whose picture depends on its neighbours cannot be bisected.

## Build

1. Each view begins from a state made by the view alone: the foam, the wake, the smoke, the reflection's picture and anything else that remembers are set as they would be after a stated time of play in that view's weather (run forward, not cleared), so a storm view has a storm's foam.
2. Things that float are held where the view puts them.
3. The list of what remembered, in the log.

## Done when

- Ten views (two at night, one at sunset, one storm, one with a raft) alone and in the whole set: each pair within 1 of 255 at every pixel.
- The storm view's foam share against play's after five minutes of that storm: within a tenth.
- The horizon set's time: no more than a third longer than before.
- The check layers the change touches.

## Not in this task

- Any change to play.
