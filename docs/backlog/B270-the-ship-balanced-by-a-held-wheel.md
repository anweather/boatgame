# B270. The ship is balanced by a small held wheel and turns in five of her lengths

**Size:** M · **Milestone:** M1 · **Needs:** B269 · **Found by B269 (the core half)**

## Goal

B269 (`origin/task/B269-the-ship-holds-her-course`) made her hold her course broad and running with the wheel
centred (under 5 degrees a minute), but across the wind with two or three sails, at 40 degrees and lying in a
swell she still drifts 5 to 16 degrees a minute, and her turning circle grew from 290 m to 384 m. The curator's
ruling: a ship that wants a little wheel across the wind is right; one that cannot be balanced, or needs 14 of her
own lengths to turn, is not. The wheel holds where it is left (B262), so one player sets it and walks away (D21).

## Build

1. In the core, from B269's branch: for each wind (40, 90, 135, 180 degrees off her) and each set of sails, the
   wheel angle that balances her, found by a plain search, and her drift with the wheel held there.
2. Her turning: the rudder's grip measured, not reckoned (B269 said it was reckoned), and her shape or rudder
   changed by the plan's numbers so she turns hard over at 6 knots in a circle no wider than 140 m (five lengths).
3. The false turn of 1.1 to 1.9 kN m at rest from buoyancy placed at each face's middle: say what mending it would
   move in the raft's and canoes' kept numbers; mend it only if they move by less than their limits.
4. No force or damping added to hold her; the raft's and canoes' `sailing.mjs` lines unchanged.

## Done when

- The table of balancing wheel angles: each within 10 degrees of rudder, and her drift with the wheel held there
  under 5 degrees a minute over 5 minutes, on every wind and sail set where she makes over 2 knots.
- No sail in a 1 m swell, wheel centred: the drift said, and why it is or is not a fault (a ship lying still turns
  beam on to the swell).
- Her turning circle hard over at 6 knots: 140 m or less, with her speeds across, broad and running within a tenth
  of B260's.
- `dotnet test core` and the boats' long tests.
- The check layers the change touches.

## Not in this task

- Anything in Unity (the PC's builder merges and compiles the branch).
