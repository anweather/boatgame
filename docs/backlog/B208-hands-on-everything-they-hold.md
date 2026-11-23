# B208. Hands on everything they hold: the oars, the lines, the tiller, the paddle

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-21**

## Goal

The user: the arms "work for carrying the logs, so that's great, but it's not working for rowing the raft or
raising the sail or trimming the sail or any of the other" places a hand takes hold. Arms.cs already solves each
arm to wherever its hand is (two-bone IK); Sailor puts the hand on what it carries but not on what it works. A
hand that works a thing is seen on it, moving with it.

## Build

1. List every place a hand takes hold (the oars, the halyard, the sheet, the tiller, the paddle, the steering oar,
   the mast's lashings, a raft frame's log places, the loom, the canoe yard, the dock line, anything else in
   Sailor's holds), and for each the grip point or points on it.
2. For each, the hand on its grip while held, following it as it moves (the oar's loom through its stroke, the
   halyard hand over hand as the sail goes up, the sheet's pull, the tiller swung); both hands where a thing takes
   two.
3. The same for other players' bodies (the robot body) as for one's own.

## Done when

- A short film of each, from one's own eyes and from another player's.
- A test that every hold has a grip (a new one added without fails).
- The check layers the change touches, two players included.
