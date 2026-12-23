# Can a person walk it? (2026-12-22, the curator)

The user, 2026-12-22, on the new towns: "Check that things like ladders don't end or start in walls".

`Program.cs` sends a person-sized body over a home's drawn triangles: in at the door, about the floor, up every stair, and says how much of each floor
it reached. A first, rough check: a home at a time, with no ground, no neighbours and no street but a flat one laid by hand. `Maker.cs` says how a branch
makes a home and names a plan; `KitMesh.Of` leaves out what the stilt city keeps in its own lists, so there every solid is added (`Solids`).

    dotnet run --project core/Experiments/WalkHomes -c Release -- <plan> [half its width 0.18] [its height 1.62] [a home to look into] [metres round it 2.6] [the street's level -0.15]

What it found, the body 0.30 m wide and 1.62 m tall:

| Town | Found |
|---|---|
| The caps (feature/quarter-cap-inside, db2eebc06) | Every home is walked into from the street and every upper floor inside is climbed to. The inn's outside stair runs under its own lower roof: a grown person must duck or hug the outer edge. The rope mender has "a rope ladder to nowhere" across a window |
| The stilts (feature/quarter-stilt-inside, d32027e25) | 21 of 22 lofts are climbed to by a body 0.24 m wide; the ropemaker's stair is stopped at 0.6 m. Ten more stop a body 0.36 m wide: 0.48 m is free between a stair's sides |
| The lashed ships, the giant, the bird cliffs | Not settled: the check says a doorway is blocked in most homes, but it may be reading a shut door leaf or a floor above a street it does not know. To be done with the town's own ground |
