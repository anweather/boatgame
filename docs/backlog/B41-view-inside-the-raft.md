# B41. The view never goes inside the raft

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: swimming at the raft the view goes inside something about 7% of the time (B41), and hanging on to the raft's side in a storm the view goes inside its logs (B34). One task now: B34 is folded in.

## Build

1. Find why the eye enters the raft's logs when swimming beside it and hanging on its side, and keep it out (push the eye back, or fade what it is inside), without changing how swimming and hanging on play.

## Done when

- The scripted run's swimming and hanging-on scenes: the measurer's "view in something" share 0%, and the lines' other numbers unchanged but for that.
- The check layers the change touches.
