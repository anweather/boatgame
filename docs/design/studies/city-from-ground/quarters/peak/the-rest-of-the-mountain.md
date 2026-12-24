# Raising the way up and the crown with the town

Brief 379, point 5. **Not begun: the pieces are ready to look at, not to walk.** Of the three, only the hanging side can be walked in the game's own code today. Counted on `feature/one-mountain` (38766f201), where
another builder has already joined all three on one page; nothing was merged here.

## What is there, counted

`town-keep` made each piece's file as the game would. The hanging side's numbers are this branch's.

| | The way up | The hanging side | The crown |
|---|---:|---:|---:|
| The town's file | 30.0 MB | 3.5 MB | 17.6 MB |
| Triangles seen from its own eyes | 1,670 to 1,793 k | 320 to 405 k, and 25 to 424 k of rock | 1,251 to 1,254 k |
| Draws | 87 to 160 | 122 to 187, and 11 to 156 of rock | 158 to 159 |
| Doors one can come to | 4 of 10 | 35 of 35 | 0 of 37 |
| Rooms | 0 of 10 | 35 of 35 | 0 of 36 |
| Ways | 5 of 8 | 34 of 34 | 0 of 25 |

The crown's noughts are one fault, not ninety-eight: the walk is tried from a quay under it, and no way leads up from there. The way up's are real: five of its doors are under the ground, one is too low, and 252 m of
one way cannot be walked.

## What it takes

Hours are guesses. The one thing to hold them against: the hanging side went from its merge to its page in the game in 1 h 23 min by the commits' clock, and it had no height to settle.

| | | Hours, guessed |
|---|---|---|
| 1 | **One height.** On the page the pieces stand pressed together: the shoulder at 406 m, the street at 522, the crown at 622. In the game the town is at 2,225 m, so some 1,800 m of the walk is missing. The page cuts it inside the cloud, where one sees 10 m; the game needs the same cut, or a long bare stair | 1, after the decision |
| 2 | **One rock.** `PeakRock` differs on the two branches (there it ends under the crown's pinnacles, here it goes 630 m further down). Both changes are wanted | 2 |
| 3 | **Rock out of the towns' files.** The way up and the crown carry their rock as town, which is most of their megabytes and triangles. `PeakCliffs` streams the hanging side's in chunks; `WayUpRock` and `CrownRock` want the same | 3 to 4 |
| 4 | **More than one place on an isle.** `-town` holds one file, one lift, one edge to fall from | 2 to 3 |
| 5 | **The way up's doors**, and a quay a raft can land at | 2 |
| 6 | **The slopes under it.** `PeakMountain` is this branch's; the way up has a mountain of its own, and only one can be the ground | 2 |

About 12 to 14 hours in all, before anybody has seen it in Unity. The crown alone, over the hanging side by the ladder way that `feature/one-mountain` already has, wants 2, 3 and 4: some 6 to 8.

**Files:** 18 C# files of 4,125 lines make the two pieces. Merging `feature/one-mountain` here conflicts in 41 files: most are made by tools or belong to the page; the ones to settle by hand are
`PeakWays`, `PlaceList` and the five of the sky.

## To decide first

1. **Is the climb cut inside the cloud, as on the page?** *I would: the grey hides it, and 1,800 m of stair is an hour of nothing.*
2. **The crown before the way up?** *I would: it is seen from the town, and the lift already brings one there.*
