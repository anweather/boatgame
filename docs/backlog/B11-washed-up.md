# B11. Washed up: losing the boat is not the end

**Size:** M · **Milestone:** M2 · **Needs:** nothing

## Goal

A crew that loses its boat, or is lost from it, comes to on the nearest
shore with nothing, and the boat stays where it went (GLOSSARY: **wash up**,
**wreck**; `docs/IDEAS.md`, "Risk"). Nobody is ever stuck swimming in the
open sea until they quit.

## Now

- A player in the water swims for ever (a breath is only for diving). Left
  behind by the raft four kilometres out, there is nothing to do but the menu.
- The raft cannot sink (`awash`), cannot be holed (`Bilge.Hold` 0), and can
  break its mast. The other hulls can be swamped and holed, but the game
  begins with the raft.
- The game already begins by coming to on a beach (`Land/Castaway.cs`:
  `Strand`, the dark screen while the island's ground is made, `Waiting`).
- Islands near a place: `IslandPlan.Near(seed, xz, range, list)`; a point on
  an island's beach: `Castaway.Shore` does it for the starting island.

## Build

1. **When you are lost:** a player who has been in the water (not aboard,
   not hanging on, not standing in a depth they can wade) for 90 seconds
   with no boat of their craft within 60 m **and** no ground under 1.5 m of
   water within 150 m is lost. (Numbers in one place, on a new component.)
   The warning sign before it (D2): from 45 seconds the view darkens at its edges and
   the strokes slow, as it does for breath. Getting hold of a boat or
   reaching the shallows clears it.
2. **Washing up:** the screen goes dark over two seconds; the player comes
   to on the nearest island's shore (the nearest point of any island's beach
   to where they were lost, by the plans; a metre above the sea, facing
   inland), some hours later (move the hour on by 3: `Sky.ShiftHour`; in a
   session only when everyone aboard that craft is lost, and it is the
   host's clock). They hold nothing.
3. **The boat stays:** it is where it was left, drifting or anchored. It is
   not brought to them. (If its sail was up and nobody is aboard, B04's
   "spills its wind" keeps it from sailing off: do not depend on B04 here;
   leave the boat alone.)
4. **In a session:** each player washes up by themselves. A crew mate still
   aboard can sail back for them. Share nothing new: where a player is is
   already shared.
5. **Seen from outside:** a crew mate watching sees the lost player go under
   and not come up; then they are a body on a beach.
6. **Saved:** nothing new (a player's place is).
7. **The scripted run:** a test scene: put the player in the open sea 300 m from the
   raft (`SkipToSea`, `Strand`), wait: report the seconds until the dark,
   where they came to and how far that is from where they were lost.

## Done when

- The scripted run's new line: washed up after 90 s (within 5), on the nearest
  island's beach, standing on ground above the sea, not inside anything
  (the measurer's "view in something" 0%, `Probe`).
- A player 20 m from their raft for five minutes is not washed up; nor one
  standing in the shallows; nor one hanging on.
- Two copies (`tools/net.mjs`, a flag that puts the joiner overboard far
  off): the host sees the joiner's place become the beach; the host itself is
  not moved and its hour is not shifted.
- The beginning (`Castaway.Begin`) still works: the scripted run's first two lines.

## Not in this task

- Wrecks of hulls that sink (the raft cannot). Salvage. Mending.
- Losing what you carried (there is nothing to carry until B09).
- Death, hunger, cold.

## Notes

- The nearest shore from `StormAt` is about four kilometres off: the player
  comes to a long way from the raft, with no boat. That is the design
  (`docs/IDEAS.md`: "they reach the nearest shore with nothing"), and it is
  harsh on a first island with no logs. Say in the log where the storm's
  wash-up lands and what is there; do not soften it here (it is the user's).
