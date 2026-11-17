# B04. Getting back aboard after going over the side

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

Falling off is a fright, not a dead end. Know by numbers whether a swimmer
can catch and climb back onto the raft, in fair weather and in the storm,
alone and with a crew mate aboard; and make it possible where it is not.

## Now

- You go over the side by a tilted deck with empty hands (`Sailor.Work`,
  `slipRaft` 0.34), by walking off the edge, or by a jump or a dive.
- From the water: looking at the boat within reach (`reach` 2 m, plus 0.8)
  and closing a hand hangs you on its side (`HangingOn`); both hands and
  forward haul you up in 2.5 s on a raft, a quarter more each wind level
  (`climbRaft`); a crew mate aboard who looks at you and holds a hand pulls
  you up in 0.7 s (`pullFor`).
- Swimming is 1.2 m/s, 1.6 m/s swimming hard (Shift). **The raft under sail
  makes 0.95 m/s and in the storm drifts at 0.2 to 0.6 m/s.** Nobody has
  measured whether a swimmer left behind can catch it, or reach up to a deck
  that is going up and down six metres.
- With nobody aboard, a raft with its sail up sails away.

## Build

1. **Two test scenes in the scripted run** (`tools/tour.sh`, `Play/Probe.cs`):
   - *Overboard in fair weather under sail:* from the open sea (`SkipToSea`),
     sail up, tiller amidships; the player is put in the water 3 m off the
     beam, then swims at the raft (look at it, forward, Shift), closes a hand
     when the aim ring is on it, and hauls up. Report: seconds to get hold,
     seconds to be aboard, or "never: the raft was N m off after 60 s".
   - *The same in the storm* (`SkipToStorm`), sail down.
   The measurer (`Probe`) needs: the time at which `HangingOn` first became the raft, and
   the time `Aboard` came back.
2. **If fair weather fails** (the raft outruns a swimmer): the fix is the
   boat's, not the swimmer's. A boat with nobody at its tiller and nobody
   aboard should not sail on forever: **with no crew aboard, the sail spills
   its wind** (as letting go the rope that sets the sail's angle does: treat
   `Sail.set` as 0 for the force while `Crew.Count == 0`, leaving the drawn
   sail up and flapping). One line
   in `Boat.FixedUpdate`, where the crew's hands are read. Say so in D4's or
   D9's "As built".
3. **If the storm fails** because the deck is out of reach as it rises:
   allow taking hold of a boat from the water at up to 1.5 m above the
   swimmer's head as well as ahead (the cast in `Sailor.Afoot` that looks for
   a boat). Do not make the climb faster.
4. Record both numbers in the scripted run's lines from now on.

## Done when

- The scripted run prints both test scenes, and in both the swimmer is aboard within
  60 s (fair) and 90 s (storm), on two runs.
- With a crew mate left aboard (a second sailor is hard to script: use the
  `-net-test-pull` mode of `tools/net.sh`, which exists), the pull still
  works: `tools/net.sh <folder> 36 local pull` prints its two `NET PULL` lines.
- A raft left with its sail up and nobody aboard is within 30 m of where it
  was left after 60 s at wind level 2 (if step 2 was needed).
- The scripted run's other lines are unchanged within noise.

## Not in this task

- Tiring in the water, drowning, life lines, a rope to throw.
- Making falling off rarer (Q8, the user's).

## Notes

- In the storm test scene the first scripted run kept a player with empty
  hands aboard for 30 s and an earlier one threw them off in 8: which waves
  arrive matters. The test scene puts the player in the water itself, so it does
  not depend on that.
