# B39. The first trip ends at the village: the wind holds until you land, and a gust takes the mast

**Size:** M · **Milestone:** M1 · **Needs:** B35 (the starting wind), B43 (it changes the same weather code)

## Goal

The user, 2026-11-16: a new game's first act is always "build the raft, go
to the village". Two things make sure of it:

1. **The starting wind holds until you have actually landed** at the
   village, not just come near the dock.
2. **Close to the dock a huge gust snaps the mast**, and you have to row in
   for repairs ("have a random huge gust of wind that snaps the mast after
   you get close to the dock and you have to row in for repairs"). The
   village has a new mast waiting.

**It is not random** (the no-chance rule, D2): it happens in every new
game, at the same place, and it shows a warning sign first.

## Now

- The starting wind (B35, `breeze` in the code) is let go when the
  raft comes within 60 m of the dock's head or 30 m of the home island's
  shore (`Castaway.Blow`, `ArrivedDock`, `ArrivedShore`), and gives way to
  the weather's own wind over 90 s. In a hard weather wind that turns the
  wind against a raft that has not landed yet.
- A mast already breaks when the load on it passes its strength
  (`Boat.MastStrain`, `BreakMast`): the sail and yard go over the side. A
  spar let go on the mast's place is a new mast (`StepMast`); every boat
  carries one spare spar along its bottom, the raft too.
- The raft has two oars. Rowing makes about 1.4 m/s.
- A save does not keep whether the mast is broken.
- Nobody lives in the village; things show its work (decided).

## Build

1. **Landed.** The starting wind is let go when the raft is tied to a dock
   post, or any of the crew stands on the home island's ground or the
   dock's boards; not by distance. Then it gives way as now.
2. **The gust.** In a game that began at the start (not after a skip
   point), the first time the raft is within `GustAt` (120 m, one number)
   of the dock's head with the starting wind still blowing:
   - **the warning sign, for 8 s:** a dark band of ruffled water coming
     down the wind from astern, the wind's sound rising, the mast
     creaking; nothing on the screen;
   - **then the gust:** the wind where the raft is rises to a level that
     breaks the raft's mast if the sail is up (through the existing mast
     load, not by decree), holds 4 s, and falls back to the starting wind
     at half its strength, so the row in is not a fight.
   - **A crew who lowers the sail in time keeps the mast** (the warning sign
     can be read: the user's to confirm; behind one flag, `GustSparesLowered`,
     on by default). They still land: the wind still takes them in.
3. **The raft carries no spare spar at the start**, so the mast cannot be
   mended at sea.
4. **Repairs at the village:** a new mast (a spar with a rolled sail, as
   the wreck's was) stands in plain sight by the dock's landward end.
   Carried to the raft and let go on the mast's place, it is the new mast
   (the existing carrying and `StepMast`). It is there in every game,
   whether or not the mast broke; once used it is gone.
5. **Two players and saves:** the host decides the gust; both see the
   warning sign, the gust and the mast go at the same moment; a save keeps the
   broken mast, whether the gust has happened, and whether the village's
   mast has been taken.
6. **Skip points** (the debug shortcuts) skip the gust: the raft arrives
   whole.

## Done when

- The scripted run's first trip (sail up, steered at the dock): the log
  has the warning sign's line, then the gust's, then "the mast broke", all between
  130 and 100 m from the dock's head; the raft is then rowed in and
  reaches the dock (within 10 m of its head) within 4 minutes of the mast
  breaking; the starting wind is still blowing until the raft is tied up
  or the player steps ashore, and is let go then (the log's line).
- The same trip with the sail lowered 3 s into the warning sign: the mast is not
  broken (with the flag on); with the flag off, say what happens.
- From clock starts of 30 s, 1200 s and 1900 s (the weather's wind light,
  backed, and hard and against): the mast breaks at the same distance
  (within 5 m) and the raft still lands. The gust is the same every time:
  `repeat 3` agrees.
- The new mast: by script, carried from the dock to the raft and stepped;
  the raft then sails (over 1 m/s under sail in the starting wind's
  direction).
- Two players: on both machines the mast breaks within 0.2 s of the same
  clock time; the joiner can carry and step the new mast.
- A save made between the mast breaking and landing loads with the mast
  broken, the gust not due again, and the starting wind still blowing.
- The warning sign: a picture or a short film of the dark band coming, in
  `docs/backlog/pictures/B39/`, for the user.
- The other test scenes of the scripted run are unchanged, or the change
  is explained (the first trip's line will change: say how).
- The always-checks of `docs/backlog/README.md`, both lint rules clean.

## Not in this task

- Villagers, or the village making the mast (M2).
- Leaving the village afterwards (Q3, B21).
- Any other scripted event. This is the only one.

## Notes

- For the user to judge after: is 120 m the right place; is 8 s enough
  warning; should lowering the sail save the mast; is a mast simply
  waiting at the village enough of a "repair" for now.
- The warning sign must be the same thing a player will later meet before a real
  squall, so that the first trip teaches it.
