# B187. A beached boat can be got off the shore

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.8**

## Goal

The user: "If the boat accidentally runs ashore, I can't seem to get it off the shore, even if I'm rowing full
backward." A boat run up on sand or a reef must come off by rowing astern, by pushing it off from the water (a
player in the shallows, hands on the hull), or both, as a real raft would.

## Build

1. Find why: the ground's grip on the hull against the oars' pull astern, aground on sand and on the reef.
2. Rowing astern frees a raft aground on sand within seconds unless it is high and dry; a player standing in the
   water pushing (hands on the hull, D7) frees it from further up. Hard on the reef, but never a trap.

## Done when

- Run aground at the home beach, the wreck island and the reef at full sail: rowing astern frees it, the seconds
  each; from higher up a push frees it (a scripted test).
- The check layers the change touches.
