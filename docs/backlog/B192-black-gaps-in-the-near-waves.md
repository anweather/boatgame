# B192. Black gaps in the waves seen from the deck

**Size:** S · **Milestone:** M1 · **Needs:** B178 · **The user's playtest of 0.0.8**

## Goal

The user, standing on the boat in 0.0.8: "It happens occasionally, where I just see a black background instead,
like a wave is there but not really there." B178 mended the black strip under the horizon; this one is in the
waves themselves, near or in the middle distance, now and then, standing on a moving raft.

## Build

1. Catch it: films from standing on the raft in a fair and a fresh sea, sailing and turning; count frames with black
   pixels where sea should be (B178's measure over the whole sea, not only the horizon).
2. Find what shows black (the sky's strip through a gap between the near and the far sea, a wave's back face, the
   sea mesh's edge) and mend it where it is made.

## Done when

- The count of black frames in the same films before and after (after: none), and the frames that showed it.
- The check layers the change touches.
