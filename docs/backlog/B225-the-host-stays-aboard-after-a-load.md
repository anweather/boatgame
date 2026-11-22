# B225. In two players the host is put back aboard after a load

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B215**

## Goal

In a two-player session (B215's check), after the host saved and loaded, the host ended up off the main raft; the
joiner stayed aboard their own raft and kept it, and the other moored raft was moored again. One player's save and
load aboard the main raft works. Find whether B215 or something older does it, and mend it.

## Done when

- `net.mjs` two players: the host on the main raft and the joiner on a raft taken from the dock, saved and loaded:
  each back aboard their own within 0.3 m.
- The check layers the change touches.
