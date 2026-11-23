# B197. Win back the frame rate lost since B181

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's batch of B187 to B191**

## Goal

The frame-rate runs after the batch of B187, B192, B185, B186 and B191 read about 15% below B181's (aboard-fair
271 against 329.5 at 2560x1440). The drop came before that batch; B182's three spare rafts in the scene are the
likely cause, and the hull's physics is the biggest single cost (0.85 ms a frame).

## Build

1. Bisect the drop between B181 and B182's merge (the batch-merge skill's bisect), and name the commit.
2. Mend it: a spare raft nobody is aboard costs nothing until it is taken (asleep, or not in the scene).

## Done when

- The four frame-rate runs back within 7% of B181's, before and after.
- The check layers the change touches.
