# Half the draws (#1647, brief 274)

Branch `chore/land-at-half-the-cost`, with `stack/1223-both` at 25a75dd0 merged in. **Nothing here has run in Unity and no frame has been timed.** It compiles as Unity does; every number below is a count
or, where it says so, a reckoning. The PC's and the Mac's numbers rule.

## Where it stands

| Draws a frame, everything on | the PC counted | today's game | aim (1.3 times today's) | now, reckoned |
|---|---|---|---|---|
| sunset, off home | 940 | 311 | 404 | **about 400** |
| the village's beach | 1,437 | 670 | 871 | **about 960: the aim is not shown to be met** |

**How it is reckoned.** The count below holds the land, the village as made and the plants. The PC's number less that count is "the rest": boats, people, loose things, the sea and the screen's own passes. At sunset
the rest is 107 of 940, so the reckoning is good. On the beach it is 794 of 1,437, and only the game can say what is in it. The count there falls by 265; the raft's dressing should give some 170 more and the dock's
shade some 40, both worked out by hand. What thin things no longer throw is not counted in.

## What the draws were, and are

Every solid thing is drawn **twice** in the picture (its depth and slope for the soft shade in corners, then its colour) and once more for each of the sun's four shadow squares it falls in.
So one thing near by is up to six draws. The eyes are the PC's own (`BenchViews`).

| Draws (thousand triangles in the picture, in the shadows) | everything on, before | now | nothing on, before | now |
|---|---|---|---|---|
| sunset: land | 675 (1,151, 624) | **168** (438, 230) | 139 (1,106, 713) | 92 (333, 202) |
| sunset: plants | 158 (514, 113) | 126 (367, 0) | 103 (2,133, 117) | 60 (1,432, 0) |
| island 700 m off: land | 594 (1,547, 0) | **62** (510, 0) | 156 (1,503, 0) | 46 (414, 0) |
| island 700 m off: village and plants | 100 | 100 | 34 | 34 |
| beach: the village as made | 390 (698, 1,955) | **106** (699, 355) | not counted | not counted |
| beach: land | 64 (422, 283) | 85 (193, 126) | 56 (405, 236) | 73 (180, 123) |
| beach: plants | 189 (256, 491) | 187 (211, 156) | 114 (830, 720) | 111 (533, 173) |

No column has more triangles than before, and with everything on the land and plants have fewer than today's game. "Nothing on" leaves out the old village's houses.

**The dearest, everything on** (draws; thousand triangles in the picture and the shadows together):

| | place | seen from | before | now |
|---|---|---|---|---|
| the village's looks, 92 of them | beach | 30 to 90 m | 184 (698) | 70 (699) |
| the village's shade | beach | the same | 206 (1,955) | 36 (355) |
| turf on the broken cliffs | sunset | 100 m to 1.5 km | 251 (45) | 29 (42) |
| broken rock, 4 m and 2 m | sunset | the same | 286 (218) | 48 (204) |
| the ground, all shapes | sunset | underfoot to 1.5 km | 76 (1,232) | 65 (284) |
| loose rocks | sunset | the same | 60 (263) | 26 (138) |
| three beach trees' kinds | sunset | over 80 m | 42 (123) | 14 (8) |
| palms and their shade | beach | 5 to 600 m | 40 (667) | 40 (290) |
| screwpines | beach | 10 to 80 m | 21 (25) | 21 (25) |
| the ground, all shapes | beach | underfoot | 38 (490) | 47 (180) |
| breadfruit | beach | 20 to 80 m | 13 (6) | 13 (6) |
| husks under the palms | beach | 5 to 80 m | 12 (3) | 12 (3) |
| hill trees | beach, sunset | 80 m and more | 12, 10 | 12, 10 |
| path stones | beach | 5 to 160 m | 5 (193) | 14 (62) |
| the grass's eight layers | beach | to 40 m | 8 | 8 |
| tree heliotrope | beach | 40 to 90 m | 12 (10) | 10 (6) |
| the raft's 36 looks (by hand) | beach | some 35 m | about 180 | about 16 |

The whole table: `ashorelaid.dll where 1 -all-new --at sunset,home-noon,beach-walk`, and with `--before` as it was.

## What was done

| Cut | In today's game too | Can it be seen? |
|---|---|---|
| Far ground, rocks, broken rock and its turf: one draw for each wide square (`JoinedPieces`, `JoinedDrawn`). The list of triangles is written again when a piece comes, goes or is hidden, so a hill still hides it | yes | no: the same triangles |
| The village's looks: 90 of 92 are one plain colour each. Those of one paint share a draw and a small table of colours (`KitTogether`, `ColourTable`). All kit-built things gain | wherever the kit draws | no: worked out to be the same colour, not seen in Unity |
| The village's shade: its light shapes joined, 24 m squares | yes | no |
| The raft's shade is two meshes, not 36. From 30 m her dressing is one draw in mean colours; back at 27 m | raft made only | `raft-at-30-m-before-above-now-below.jpg`: 237 to 310 of 2 million dots differ by over 16 of 255 |
| No shade from what can throw none into the 50 m where shadows are drawn (`ShadeThrown`), or what is thinner than two of the shadow's dots there (`ThinShade`: boats and loose things) | yes | a rope's or a coconut's faint shade goes at 25 m |
| Beach trees and island plants over 80 m off throw none, as palms and forest already did | yes | only at a very low sun, a long tree shadow from over 80 m |

**Undone because it was seen:** the raft's woven walls lost their weave at 30 m, so her mats keep their own draws.

## Faults found on the way

1. **Made islands' near ground was in the wrong looks**, all but its first tile: `GroundLookStep` told only `island.ground`, the first, that it is a made island's. It is so on `stack/1223-both` for any
   island over 128 squares a side. Now every tile is told. **This changes made islands' ground near by, on purpose: look at it.** It is one line in `GroundLookStep`, easily taken back.
2. `-no-hills-hide` was in no list of `SameWorld`; it is a picture's switch now.
3. **Left alone:** `VillageStandIns` drops each renderer's light layers as it merges, so the home village's rooms are probably lit as the open air is, not as rooms. Mending it would darken the rooms the night
   before friends play.

## Counting from now on

- **F3** in play: every ten seconds the log says `DRAWS <n> counted, ...` and the thirty dearest kinds, each with its draws in the picture and in the shadows.
- **`measure/bench.mjs`** writes the same for each view to `<out>.kinds.txt`, beside Unity's own count in `<out>.counts.txt`. The two will differ: the screen's passes, the sky and the interface are not in it.
- **`DrawsTests`** (`Tests.Integration.Islands`) raises home with everything new and fails when the land takes over 216, 70 and 72 draws at the three places (185, 60 and 62 today), or the village over 44 looks or 44 pieces of shade.
  It does not hold plants, boats or people.

## What to time first

1. **The PC, a build, `-all-new` and nothing on:** `beach-walk`, `sunset`, `home-noon`. Read `.kinds.txt` for `beach-walk` first: it names the rest that could not be counted here.
2. **The Mac:** 700 m off at noon, the land's part. If 297 draws were the cost and not the triangles, it shows here most.
3. **Look at:** the cliffs from the sea while sailing in from 1,500 to 100 m (a missing square, a flicker as the rock turns finer); the village's colours beside a picture of before; the raft while walking from 25 to 35 m;
   a made island's beach; hitches as an island is raised, for the joined meshes are filled then, one a frame. The joined meshes keep a copy in main memory, some tens of megabytes on home.

## Left out

- **The first pass for depth and slopes** draws every solid thing a second time, half of the picture's draws. Taking the corners' soft shade from depth alone, after the solid things, might save it, but it changes the
  picture and needs a graphics card to judge. It is the largest lever left.
- The cliffs' shade at a low sun: 61 of the 168 draws. Joined, it would be some eight times the triangles.
- People: each kind of body is a draw in the picture and up to four in the shadows. A plainer shadow would be seen.
- Small plants: a draw a kind, shape and distance, some 100 to 150 at the places above.

## Proof

- The game compiles as Unity does (67 assemblies, the Editor and both players); no shader was touched. The lint ends "no errors".
- `RaisedTheSameTests`: the isles' and the cities' digests were taken again from 25a75dd0's own code; the merged branch meets all 60, so no island has moved. Run before the last cuts, which touch only how things are drawn.
- Passed whole: `Tests.World`, `Kit`, `Boats`, `Land`, `Landplan`, `Look`, `Materials`, `Citykind`, `Islandmaker`, `Life`. The other projects were not run.
- **`Tests.Integration.Islands` no longer fits one run on a cloud machine of 15 GB:** some forty tests run out of memory, with this work and without it alike (44 of 816 fail on 25a75dd0). Run by their classes they pass
  here (`HomePlantedTests`, `HomeVillageAliveTests`, `HomeVillageMadeTests`, `IslandPlantsTests`, `EverythingNewTests`, `DrawsTests`).
- **One test fails with this work and without it:** the seeded walks through the town in the caps (`MakeWayWalksTests`, 200 walks): one walk where none should be.
- One of the tools' tests (`golden.test.mjs`, the shade softened) needs a Windows or a Mac build and fails on Linux, before and after.

## For whoever merges it into `stack/1224-next`

A trial merge (a16923cf) stops at eleven files: `GameModules.props` (make it again with `test-projects.mjs --write`), `Tests.props`, `RaisedTheSameTests` (its digests), `FarShapes.cs`, `PalmStand.cs`, `GrassPlan.cs`,
`Grass.shader`, and four of the benches' (`Stands.cs`, `Program.cs`, `Scene.cs`, `scenes.mjs`).
