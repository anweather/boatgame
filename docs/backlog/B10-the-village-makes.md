# B10. The village makes something of it, and the raft is better for it

**Size:** L · **Milestone:** M2 · **Needs:** B09. (Q4 and Q5 answered by the user, 2026-11-15: flax, to make the boat faster; "empty village for now. But need villagers eventually: adults and children, men and women, pets, life". So here nobody is seen working: the work is seen. The people are B32.)

## Goal

The loop closes once: what you brought home is turned into a part while you
are away, you fit the part with your hands, and the boat is better in a way
you feel on the next crossing (D6: the village works while you sail; D9:
boats are made of parts; `docs/IDEAS.md`: "coming home is a reward").

## Now

- B09 gives bundles of flax on a rack by the dock.
- The raft's sail is 12 m2 on a yard (9 until B22 made the raft quicker) (`BoatDesign.Raft`: `sailArea`,
  `sailHeight`); the sail's size is fixed when the boat is built
  (`Boat.Build`, `Sail`, the cloth mesh in `Boat.ShapeSail`).
- A mast can be broken and a new one stepped by hand with a spar
  (`Boat.BreakMast`, `StepMast`, `Sailor.PutSpar`): the pattern for fitting a
  part by letting go of it at the place it goes.
- The village's clock is the world's (`GameClock.World`, D17), which every machine
  shares and time-hurrying (F5) moves.

## Build

1. **A loom** in the village (an open frame under the shelter, drawn from a
   few poles, with cloth on it that grows). It takes flax from the rack: one
   bundle an hour of the world's clock (a day is 48 minutes: so one bundle
   every two minutes of play; put the rate in one place). Cloth woven is a
   number, shown by how much cloth is on the frame.
   - It works whether or not anyone is there, by arithmetic from the clock
     (D2, D3: no timers that depend on who is watching): keep "bundles on
     the rack at time T, cloth at time T", and work out now from then.
2. **A sail** when there is cloth for twelve bundles: the cloth is off the
   loom and a **rolled sail** lies on the dock's head (a loose thing, as the
   wreck's mast-and-sail is). The loom begins again if there is more flax.
3. **Fitting it:** carried aboard and let go at the mast (the ring on the
   mast's foot when you carry it within reach), it replaces the raft's sail:
   `sailArea` 12 to about 18 m2 (half again; written as 9 to 14 before B22), the yard longer, the cloth's mesh rebuilt. The old
   sail is left rolled on the deck (a loose thing; it can be put back the
   same way). A boat's sail becomes a thing it has, not only a number in its
   design: `Boat.Fit(sail)`.
4. **Shared and saved:** the rack's and the loom's numbers and the time they
   were true (the host's, in `NetWorld`); which sail the raft carries.
5. **A sign that it is working** (no words): smoke from a second, smaller
   fire by the shelter while the loom has flax; the cloth visibly longer each
   time you look.
6. **The tour:** a stretch on the open sea with the bigger sail: the raft's
   speed before the wind beside the old sail's.

## Done when

- By script: twelve bundles on the rack; the clock moved on twelve hours
  (by the game clock, D17); the loom is empty of flax, the rack empty, a rolled
  sail lies on the dock. Moved on six hours instead: half the cloth, six
  bundles left. The same numbers whether the hours passed with the player at
  the village or four kilometres off.
- The sail fitted: the tour's open-sea line shows the raft at least 20%
  faster before the same wind, and the polar probe (`tools/polar.mjs Raft`)
  shows it still sails (it does not capsize or break its mast in strength 3).
- The old sail put back: the old speed.
- A save between any two steps loads to the same state.
- Two copies: the joiner fits the sail; both rafts carry it.
- Pictures in `docs/backlog/pictures/B10/`: the loom empty, half, full; the
  raft under each sail.

## Not in this task

- Villagers (B32: wanted in time, not now), jobs to assign, more than one thing made, research.
- A sail's shape (a lateen is U3), reefing a big sail (it reefs as it does:
  the halyard).
- P5 on paper (Q7) would have tested whether this pulls you back out. It is
  being built first; say so in D6's "As built".

## Notes

- A bigger sail on the same raft and mast heels and strains it more
  (`MastStrain`): a 14 m2 sail in a gale may break the mast. That is the
  game (a better boat is a different boat). Say in the log at what wind it
  breaks.
