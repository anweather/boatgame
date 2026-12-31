# The cleaner modules under the evening's stack (brief 555, 30 December 2026)

Branch `stack/clean-modules`: the evening's stack (READY, `1d9299471`), the five weak modules made better (`README.md` beside this) and `develop`
with the Mac's round 30 (`f20eb8434`), all merged. Nothing else was cleaned up. **No Unity was here: nobody has seen this in the game.**

**In short.** It is whole: it compiles as Unity compiles it, the lint has no errors, no module scores lower than on `develop`, and no test is red
through this merge. The test that never ended ends now, and its first whole run found **a fault in the stack**: in worlds 115, 168 and 200 somebody of home's village stands in a wall or in the air.

## What clashed, and what was done

| What | Now |
|---|---|
| **The evening fires.** The stack had mended them (the nearest fire lights the ground, `FireHeld`); the clean branch had made the three copies one (`GatheringFire`), from before the mend | one `GatheringFire`, which asks `FireHeld`. The stack's rule holds for all three, and its test with it |
| **What is in one hand.** The stack asks each hand by itself (a coal in one, a rope in the other); the clean branch had moved the old question, "both", to another face | the new face asks each hand by itself |
| The things between two players kept a text for the save in a place of their own | a row of `KeptText`, as every other kept text |
| The same new part, and the cities' measurer from round 30, asked for the seed and the ground the old way | both ask `GroundHere` |
| The save's list, two project lists, the page list, how the start's dark is asked for | both sides kept |

No code or tool still asks by a name that is gone: the names were looked for in the tools' scripts too, which no compiler reads.

## The test that never ended

`EveryWorldStartsTests` neither hung nor was it only slow: **it got slower the more worlds it had under way.** The first day's asks are asked of the
one islands' world the whole process shares. That keeps 16 seeds, behind one lock. Whoever waits there blocks a thread, .NET gives another, and that one begins another world:
after half an hour 103 were under way, 102 of them waiting. Each threw the others' islands out and made its own again, one at a time.

**Now** no more worlds are under way than half of what is kept (one line, in the test alone). The class ends in **18 minutes** on four cores, the part that never ended in 7.
The last worker's 30 worlds had a second reason: `WORLDS=1-30` makes the islands and cities of all thirty, otherwise of two, which is some three quarters of an hour.

**What it found:** six of its seven long tests are green, one is red. All three worlds are right on `develop` and wrong since the stack's `53d4b24d1` ("Home's village stands well in every world"):

| World | What |
|---|---|
| 115 | the cat, 19.0 h, on the way to a warmer roof: 1.1 m under the ground |
| 168 | a hen, 17.9 h: 1.2 m over the ground |
| 200 | Fapahos (5.6 h) and Zepas (14.6 h) stand in the wall of the fishers' long house |

World 1, which every game opens on, is right. I mended nothing there: it is no part of this brief, and the test stays red until somebody does.

## The scores

`node tools/work/health.mjs`, `develop` at `f20eb8434` against this branch. **None is lower.**

| module | develop | here | | module | develop | here |
|---|---|---|---|---|---|---|
| land | 1.0 | 1.4 | | sky | 5.5 | 5.7 |
| city | 2.1 | 2.4 | | menu | 6.1 | 6.3 |
| boats | 2.9 | 3.7 | | life | 6.3 | 6.4 |
| player | 3.3 | 3.8 | | meteor | 6.5 | 6.6 |
| island maker | 4.1 | 4.4 | | trade | 7.6 | 7.7 |
| faces | 6.1 | 6.5 | | boat plans, light | 9.1 | 9.2 |

What others reach into land: 559 on `develop`, 269 here. What the cities reach out for: 388 and 153. Land stands at 1.4 and not at 1.5 as on its own branch: the stack and round 30 brought it some 500 lines.

## For whoever opens it in Unity

What could have changed for a player, the likeliest first. All of it should look **as before**. The stack's own walk of fifteen minutes (`../stack-of-the-evening/README.md`) is still to be done, and covers 2 and 3 on the way.

| | Where to stand, what to do | Right | Wrong |
|---|---|---|---|
| 1 | **The evening fires.** At dusk by the fire of the near village; then at an island with a few homes; then the new home. Walk from one toward another where two are in sight, then home | the ground round the fire you stand at is lit and flickers; flames, smoke and light come and go together at the right hour; back at home its own fire lights the ground | flames with dark ground; the light jumps between two fires; home's ground stays dark after you have been away |
| 2 | **Save and load.** Aboard the raft with her sail half out, rudder over, tied or at anchor, a song line learnt, an ask open. With `-between-two -leading-marks -find-the-way` too: a coal in the hand, a peg set, a mark planted. Save, quit, start, load | raft, sail, rope, anchor, village works, song and asks as they were; the coal back in its fire, peg and mark where they stood | the raft elsewhere or bare; asks or song gone; something in the hand by itself |
| 3 | **One hand full.** With `-between-two`, take the coal in one hand; try a rope or a nut with the other, then the rudder | the free hand takes hold, the full one does not | neither hand works, or the coal is dropped |
| 4 | **The four starts at sea,** one at a time: `-door-start`, `-spire-start`, `-stem-start`, `-pool-start`; and the "Sail to" rows of the Debug page | dark, then the ship under sail before the place in a fair afternoon (the stem: outside its crack, not staged) | the dark never lifts; the ship lies in the land; no ship |
| 5 | **A boat laid down.** Strike the bell at home's dock for a raft; the Debug page's ship by the dock; launch the canoe | each floats level at its place, sail down, no tie left over | it falls, stands in the dock, or is still tied to where it was |
| 6 | **The start's dark,** a first start after a build. Both sides changed how it is asked whether one still waits | it lifts within some seconds of being ready, no stop after it | it stays dark, or stutters on the first steps |
| 7 | **Plants,** walking from the beach into the wood at home, on a made island and in the forest | they fade from far to near in place | gaps, doubles, plants that jump |
| 8 | **Sitting and lying down** in the village, before and after a storm over home | the seats and beds are where they are drawn | a seat in the air, or none offered |
| 9 | **The far towns' quays** (`-town ...`, `-cap-town`): the start or the Debug row | on the quay, the raft tied to its post, the town's name on the dark | no raft, or no name |

Also: what a frame costs at home and in one great city. Nothing was added to a frame, but that is read from the code, not measured.

## Proved

| | |
|---|---|
| Core tests, the everyday set, on the whole with round 30 in it | 11,554 green, **none red**. The two that were red on `develop` this morning are mended by round 30 |
| `Tests.Freshcity` | in that number. It is in no solution file, so `dotnet test core` never runs it; I ran it by name |
| Long tests, **before** round 30 was merged | the ground plans, sky, land-first city, sailing, patches, song, the 46 of the boats and most of the island maker: green, but for two old ones (below) |
| `EveryWorldStartsTests`, long, before round 30 | six green, one red (above); after it, the everyday five are green |
| The tools' tests | 1,332 green, three red, none through this merge (below) |
| Lint; Unity's compiler with no Unity | no errors; all 81 assemblies (the Editor, Windows, the Mac) |

**Red, and not from here:**

- Two long tests of the city planner: `TonosMarketTerraces...` (0.779 where 0.8 is asked) and `FewStreetsSeeNoLandmark...(1, "cliff")` (0.179 where 0.15 is the most): the same numbers on `develop` as it stood before round 30.
- Tools: the page's cloud shaders, and five page files that hand out no shaders: red on `develop` too.
- Tools: `every page's rules can be turned today` is the stack's own. Its test came with one branch and the page of challenges for two with another; the test does not know that this page brings its rules' files along (`--with`). The page itself is made, and its own tests are green.

## What is not right, worst first

1. Nobody has seen it in the game, and no frame was timed.
2. Worlds 115, 168 and 200, above: a fault of the stack that nobody had seen, because its test never ended.
3. **Long tests not run:** all of them after round 30; and before it those of the voyage, the sea, the ship, life, legend, the measurers, the valley's chemistry, most of `Tests.Integration.Islands`, and a twelfth of the island maker's (the machine ran out of memory there).
4. No shader was compiled: this merge touches none, but those of the stack and of round 30 have not been compiled together.
5. The kept scores are not written (`health.mjs --write`): that belongs to the merge into `develop`.

## What comes next

1. The look in Unity by the list above, together with the stack's own walk.
2. The three worlds: the way of the cat, the hen's roost and the lane by the fishers' long house, since the houses moved in `53d4b24d1`.
3. The long tests once on whatever is merged. `dotnet test --filter` runs the long ones too, whatever the settings say; add `&TestCategory!=Long`.
4. One line in the pages' test for the page of challenges.
