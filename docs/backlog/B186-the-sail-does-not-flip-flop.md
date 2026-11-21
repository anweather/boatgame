# B186. The sail does not flip-flop side to side

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.8**

## Goal

The user: "When the sail is up, the boat seems to flip around left and right... maybe it was the trim, but I'd like
to avoid that flip-flop." With the sail up the sail (and the boat with it) swings from one side to the other and
back, again and again.

## Build

1. Reproduce it: the raft under sail at each point of sailing and trim, and dead downwind; log the sail's side, the
   boom's angle and the heading each frame. Find which flips: the sail across the wind (a gybe back and forth with
   the wind nearly astern) or the boat's heading.
2. The sail crosses only when the wind truly comes to the other side, and stays; near dead downwind it holds one
   side, as a real sail does until gybed, instead of flicking.

## Done when

- The logs before and after: crossings a minute at each heading (after: none unless the wind changes side).
- The check layers the change touches.
