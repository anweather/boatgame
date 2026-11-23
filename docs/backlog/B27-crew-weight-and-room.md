# B27. Two on a deck: crew weight heels the boat; nobody stands in anybody

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

Where the crew stands matters, as it does on a small boat: two people on one
side tip it. And two players standing still do not occupy the same place.
Nobody is ever blocked: on a canoe 0.8 m wide, crew must be able to pass.

## Now

- A player aboard is a point on the deck (`Sailor.Feet`, in the boat's
  frame). Players pass through each other. The boat does not feel them.
- `Boat.Weigh()` (`Boats/Boat.cs`) sets the body's mass and centre from the
  hull's mass in its boat stats, the water in it (`Bilge`) and beams, every
  physics step. The boat stats' `mass` already "includes crew" (a comment in
  `BoatDesign`), as one lump at the centre.
- `Boat.Crew` is the list of `ICrew` aboard (the local `Sailor`, and on the
  host each `NetSailor`). `ICrew` has no place on it.

## Build

1. **`ICrew.Place`**: where this crew member stands, in the boat's frame
   (`Sailor.Feet`; `NetSailor`'s shared deck place). 
2. **Crew weight in `Weigh()`**: each crew member is 75 kg at their place,
   0.9 m above the deck (their centre). Take the same total out of the
   boat stats' lump so an empty boat is lighter and a full one is what it was
   with one aboard: `design.mass - 75` for the hull, then 75 for each of the
   crew. Centre of mass and inertia follow (the parallel-axis term the
   method already uses for beams).
   - The host does this for everyone aboard. A copy on another machine does
     nothing (`remote`).
3. **Room:** in `Sailor.Work`, after the walking step: for every other crew
   member within 0.45 m (flat distance, on the same craft), move *this*
   player away along the line between them at up to 1 m/s until 0.45 m
   apart. Only when this player is not holding something fixed. It never
   pushes the other player and never stops a walk through: walking at 1.5
   m/s beats a 1 m/s nudge.
4. **The scripted run:** a test scene on the motor canoe (it is narrow: use
   `Helm`'s boats, or `BoatDesign.Canoe` on a built scene) and on the raft,
   in still water: the heel with the player at the centreline, at the
   gunwale, and with a second weight (a test `ICrew` stub added to `Crew`) at
   the same gunwale.

## Done when

- In still water (`Sea.flat` or wind 0, sail down): the raft heels under 2
  degrees more with one crew at its edge than at its middle; the canoe heels
  at least 6 degrees with one at the gunwale and at least 10 with two. It
  does not flip over from one person stepping to the side. (If the canoe goes
  over with two, that is right, and worth a line in the log.)
- `tools/polar.sh Raft` and `tools/polar.sh Canoe` speeds are within 5% of
  before the change (run them before starting).
- The scripted run's lines for the raft are within their usual noise.
- Two test crew placed on the same spot are 0.45 m apart within a second,
  and one walking straight at the other passes through without stopping
  (measure the walker's speed: not under 1 m/s).
- `tools/net.sh <folder> 30` passes, and the host's raft heels the same way
  when the joiner is put at its edge (`-net-test-...`: add a small flag, or
  check by eval in a hand-run session; say which).

## Not in this task

- Solid bodies, pushing, carrying each other.
- Crew weight on a boat nobody is steering mattering to the autopilot.

## Notes

- With crew weight real, **the raft will tip more under a player walking to
  its edge, and the slide threshold is 20 degrees** (`Sailor.slipRaft`). If
  a player can now tip themselves off the raft by walking to the side in
  fair weather, do not change the threshold: report it (it is Q8, the user's).
