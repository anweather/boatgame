# B307. The wind pushes on a boat's hull always; one rower still makes way; a ship left beam-on in a great storm is lost in about ten minutes

**Size:** M · **Milestone:** M1 · **Needs:** B288 · **The user, 2026-11-23, on the core builder's questions**

## Goal

The user's four answers on B284 to B288:

- The wind on the hull: "Yes, always", whether her sails are up or down, with the sails tuned again so her planned speeds
  hold.
- One player rowing her into a fresh wind: "One rower still makes way" (she goes backwards at 0.7 knots today).
- A ship left lying beam-on in a great storm: lost "over ten minutes or so" unless she is turned, bailed or put on her sea
  anchor (she lives today: rolled 64 degrees, 12% full after three minutes).
- Her roll period: left at 5.1 s, to judge in play.

## Build

1. In the core, on top of `task/B288-which-boat-lives-in-which-sea`. The wind on every boat's hull and rigging counted
   always, by one area a boat (a parameter); the sails tuned so the ship's speeds are the plan's again.
2. One player rows the ship into a fresh wind at 0.5 knots or more (the kept rule stands), by her hull's wind area or her
   oars; say which gave and by how much, and what two and three rowers then make.
3. Her turning circle 140 m or less again.
4. Beam-on in a great storm with sails down and nobody bailing she fills and is lost in 8 to 12 minutes, by one parameter
   for how fast breaking water comes aboard; turned head to sea, or on her sea anchor, or bailed, she lives the same time.
   The table of which boat lives in which sea made again over 12 minutes for her rows.
5. The raft's and canoes' kept lines: each that moves, before and after.

## Done when

- The ship's three speeds within a twentieth of the plan's with the hull's wind counted; her turning 140 m or less.
- One, two and three rowers into a fresh wind: knots, the one 0.5 or more.
- The ship beam-on in a great storm: minutes to lost, 8 to 12; head to sea, on her anchor and bailed: lives 12.
- Every kept line that moved, before and after: `docs/backlog/pictures/B307/kept-lines.txt`.
- `dotnet test core` and the boats' long tests: the three failures of B287 gone, none new.

## Not in this task

- Unity (B309). Her roll period.
