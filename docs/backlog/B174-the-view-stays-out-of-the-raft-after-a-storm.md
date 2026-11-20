# B174. The view stays out of the raft when swimming beside her after a storm

**Size:** S · **Milestone:** M1 · **Needs:** B158

## Goal

Found merging B158 (storm sets): in the full scripted run the swim beside the raft, which comes right after the storm scenes, now puts the view inside the raft 0.9% of the time (0% before; B41 kept the eyes 0.17 m clear of a hull) and ends 79% aboard. Probably the raft still moving from the storm's sets when the swim starts, faster than the clearance follows.

## Build

1. Find why: the raft's motion at the swim's start before and after B158, and where the eye is when it goes inside.
2. The eyes kept clear of the hull whatever the raft is doing (B41's rule holding for a moving, heaving hull), not by changing the scripted run.

## Done when

- The full scripted run's swim: view inside the raft 0%, as before B158.
- The quick run as kept; B41's tests pass.
