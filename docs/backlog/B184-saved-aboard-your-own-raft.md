# B184. Saved aboard your own raft, loaded aboard it

**Size:** S · **Milestone:** M1 · **Needs:** B182 · **Found by B182**

## Goal

A player aboard their own raft (B182) when the game is saved comes back where they stood, not aboard: the raft is
kept with its owner but the player is not put on it. A load should put them back on their raft as on the shared one.

## Done when

- Save aboard one's own raft at sea, load: aboard it, where it was (`landing.mjs save` or a two-player save).
- The check layers the change touches.
