# The third play build, on one branch

Brief 598, 30 December 2026, branch `stack/play-full-speed-3`, on `stack/play-full-speed-2` (f7794cbbe: judged ready, and three mends since). **No Unity was here: nobody has seen this build.**

**In short.** Everything the brief names is in, the four late pieces too, each a merge of its own; nothing was left out. The first evenings no longer get in each other's way: the hens have the first, the late boat the second, and an evening somebody comes home with you is theirs. A saved game of the version given out and of both earlier play builds opens here. The PC has to record its shaders from this branch before it builds.

## What is in

| | Branch | Switch |
|---|---|---|
| No litter in the middle of a frame | `perf/no-litter` | none |
| Two friends: faults found with everything on | `bugfix/two-friends-hunt` (in the second build already) | none |
| The made islands' yards and banks, home's village right in 299 of 300 worlds, nobody of a city in the water; the giant city's third round with its headland and a solid landing | `bugfix/yards-and-banks`, `feature/1794-giant-third` in it | `-land-first -life-first` for the giant |
| No stop the first time something is seen: the PC's recording, and what takes long made in pieces | `perf/first-seen` | `-warm-ahead`, on by itself |
| Four slow places: home, the castle's market, hall and bay | `perf/four-slow-places`, inside the one above | `-no-depth-first` turns one of them off |
| Somebody comes along on the raft | `feature/somebody-comes-along` | **`-somebody-comes`**, new in start files 1 and 9 |
| The last boat, second round | `feature/the-last-boat-second` | **`-last-boat`**, new in start files 1 and 9 |
| An island stands sooner on the second visit, plants in fewer draws, an island seen whole or not at all | `stack/faster-islands` | `-plants-apart` and the others of its write-up turn them off |
| The Valley Island's rock, the best of two | `feature/1770-valley-rock-mix` | none: `-worn-valley` has it |
| Each of the first evenings is one thing's | here | none |
| The villages' supper, and people who go in for the rain that falls | `feature/villages-lived-in` | `-city-clothes`, on already; the mended hour of the rain is for everybody |
| Worn land's rock with half the triangles, raised in today's time but for the jungle | `perf/worn-land` | `-old-land`, on already |
| Whole fallen blocks at a cliff's foot, torn water at a river's fall | `look/cliff-feet` | **`-cliff-feet`**, new in every start file |

Start file 9, "Two evenings at home", is new, for two players.

**One line of numbers for all: the save is 53, the network 25.** Both are held by a test. A save of 0.0.14 (46), of the first play build (50) and of the second (51) opens; an older build refuses this one's in plain words. The kept rock on the disk is version 4, so the first start makes it anew.

## Which evening is whose

`WhoseEvening` decides, for the hens (`-first-evening`), the last boat (`-last-boat`) and somebody the raft brought (`-somebody-comes`).

| Evening at home | Whose |
|---|---|
| the first | the hens |
| the second | the last boat |
| one on which somebody comes ashore at home between 18 and 20.6, or is still on the way home then | theirs. What was due waits for the next |
| after that | whichever has had none yet, or had its own longer ago |

- From 20.6 on, whoever is not in turn may begin in the place of one that has not come: a crew by the fire hears nothing of the hen pole, and one by the pole sees no boat. So no evening stands empty while something still waits.
- Nobody asks to come along after 19, and whoever comes ashore by day takes nobody's evening.
- The first hour's things are over before the hens are out. Held for worlds 1 to 6, wherever the crew sits, and with a crew that was away the first days.
- **Odd still:** on an evening that turns out to be somebody else's, the old one of the last boat is missing from the fire and does not come.

![The Valley Island as the test bench draws it from this branch: the feet of a cliff from 5 and 20 m, the fall, the crag](the-valley-together.jpg)

*Drawn by the test bench with the game's own shapes and shaders, all of the rock's pieces on together. Not Unity.*

## What clashed, and what was done

| What a player would have met | Between | Now |
|---|---|---|
| Hens, boat and passenger in one evening, or none | the three evenings | the rule above |
| The oar and the canoe's paddle counted as one thing in a person's hand | passenger, last boat | the paddle is a thing of its own (`PersonThing.CanoePaddle`) |
| A friend at home with the host far out: hens and last boat each had their own way to begin there | last boat, two friends | one way for both |
| **An island one comes back to is read from its file, and that file knew nothing of rivers to follow, of the holes opened and filled at worn cliffs, nor of their lee side**: another rock, or no water, the second time. The five speed pieces were written for `develop`, which has none of these | faster islands, rivers, worn land | joined by hand: the file holds them too, and tests read it back |
| The leaf shaders could not be checked: the shader check did not know Unity's own includes | faster islands | its mend of the check is in; both compile |
| The Valley Island's file held the rock of the round before | valley's rock, second build | made anew (`worn-rock`), and a test reads it |
| The tour the PC records from knew no last boat and no rocks at sea | first seen, everything | it does; start files are read from this folder |
| The villages would have read the sky by one clock and a waited night by another | villages, last boat | one clock: the villages' own mend of it is for everybody, and the last boat's is gone |
| The giant's headland was left out of the second build by hand; the third round has it in another form | giant's third round, second build | the third round's, whole. What the second build left out is not left out any more |
| Worn land asks each point of its rock a shorter way; the valley's columns are laid by other rules | worn land's lighter rock, valley's rock | the short way for every island but the valley's columns, which keep their own |
| **The Valley Island would have had no such feet at all, or its own columns gone:** both rounds paint the same rock, each in a form of its own | cliffs' feet, valley's rock | a form for both together, as drawn above; Unity's older compiler makes it in 39 s |
| The valley's handed rock was worked out without the feet: with them on, its heaps would have stood otherwise than they were painted | cliffs' feet, valley's file | with the feet on it is worked out at the first start and kept. The test raises the island three times, with and without |
| A scene with a town in it could not be laid; the mend and the villages' supper changed the same lines | second build, villages | both |

## For the PC

1. Lay the scene (`node tools/make/compile.mjs build`) and commit what it makes.
2. **Record the shaders' forms from this branch**: `node tools/measure/play/forms-tour.mjs`, about three hours, then commit the lists (`docs/research/speed/first-seen/README.md`). Not before: the tour was made longer here.
3. `node tools/make/build.mjs --mountain --played` (its shaders for these start files alone: `docs/research/speed/fewer-forms/`). Copy the build to `unity/Builds/play-full-speed-3`.
4. Put everything in [`folder/`](folder/) beside `Boat.exe`: nine start files, `read me.txt`, `for two people.txt`.
5. `node tools/make/three-cities.mjs files unity/Builds/play-full-speed-3` lays the files of cities 5, 6 and 7. **Make them anew, do not copy the second build's:** a town's file now holds its suppers and its roofs, and an old one is refused. Without them, leave those three start files out.

**Ten minutes to look at, the likeliest fault first:**

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 1 | 1 | Wait till one can walk, look round at the palms, bushes and flowers; walk into the wood | every plant stands where it did, sways, and has its own colour | plants missing, all of one kind, or in a heap at one place: the one call a look did not take. `-plants-apart` is the old way |
| 1 | 1 | Debug, "Sail to the nearest worn island"; watch it from 1 km to the beach; sail 2 km off and back | it is there whole, at once; the second time sooner; brooks run | a bare hill with things popping up; no brooks the second time |
| 1 | 1 | Home's village: look at walls, floors and far rocks while walking | solid | holes or flicker in walls |
| 1½ | 4 | From the beach up the river to the fall and the crag; read the frame 5 m from the fall; close, start again, look at the same cliff | brown calm rock, dark columns at the fall and over the spring, whole blocks in grass at its foot, water in ropes; the same both times | a hole, pink rock, another rock the second time; far under 120 at the fall, whose water costs up to four times what it did |
| 2 | 9, two PCs | By the fire from dusk, lamps in hand. Then sleep by the fire, and stay for the second evening | the first evening: three hens off into the dark. The second: a small light out at sea | nothing by 21; both in one evening; the friend sees other things than the host |
| 1½ | 1 | Debug, sail to the village over the water, by day. Stand on its beach a minute; raise a hand to whoever asks; cast off | they sit on the raft and point | they float beside it, or stand in the water |
| 1 | 2 | Fly and walk through the market | squares near are fine, none missing | a square that stays coarse close by |
| 1 | 8 | Sail out and rest till a rock stands ahead | as in the second build | pink stone |

If time is left: litter (`docs/research/speed/no-litter/README.md`, "For the PC"), and the five minutes of `docs/research/speed/four-slow-places/README.md`.

## Proved

On the last code of this branch, with no Unity:

| | |
|---|---|
| Every everyday test of every project under `core/` | 13,039 green, **4 red**, and those four were red in the second play build already (below) |
| With every switch of start file 1 on, in one world | 24 green: each start file's switches known, no pair of files that cannot find each other, the tour's rocks where it stops |
| The evenings, worlds 1 to 6, by the fire, by the pole and between | green |
| Saves of 0.0.14 and both play builds; the network's number | 56 and 46 green |
| The Valley Island raised three times, with the feet and without | the same to the bit; a hurt file is made anew |
| All 87 assemblies as Unity compiles them; every shader these pieces touch; the cliffs' joined form by Unity's older compiler | compile; 39 s |
| The lint | no errors |
| The great cities' people over a day, worlds 1 to 6 (long) | world 1: one more half over an edge, world 3: one more in a building than its branch had counted. The test's numbers are raised by that one |
| Every worn island's hills whole, worlds 1 to 3; an island read from its file is the one that was made (long) | green |

**The four red ones** are two great cities' ground, in world 1 the cone's and in world 8 the grid's: a street that goes 32 cm over a hump, and bare steps by streams. The second build's write-up traces them; nobody has mended them.

**One number was raised for the giant's city:** in its third round 72 of the 1,670 seen through a day stand shoulder to shoulder, where 50 were allowed and 36 stood before. The most is still eleven round one, by the market.

**Not run:** most of the long tests over many seeds; anything between two machines.

## What is not right, worst first

1. **Nobody has seen it.** Leaves in one call, land read from its file, the depth of houses laid first, somebody on the raft, the late boat and the villages' supper have never run in Unity, alone or together.
2. **No frame was timed**, and the stops of up to three seconds stay until the PC has made its recording from this branch.
3. **The five speed pieces were joined by hand** with rivers, brooks and worn land. The numbers of their own write-up are `develop`'s islands, not these.
4. Two machines have not tried any of it: a friend at home with the host far out, somebody who asks while both are ashore, a friend who joins in a shower.
5. In the great city's market the people in clothes cost more triangles, and the villages' suppers 22 to 34 draws where there were 2 to 7.
6. On an evening that turns out to be another's, the old one of the last boat is missing from the fire.
7. A crew that sails after dark is asked by nobody. Only the crew's first raft takes somebody along.
8. A fall costs three and a half to four times the sums it did. The Valley Island has a dark pit with a ragged edge right of the crag; pale fresh rockfalls meet the green heap in a hard line. Unity's older shader compiler needs more than its minute for some of the cliffs' forms (up to 175 s), so the first build takes longer.
9. On made islands somebody still steps over a bank in 18 of 292 places, and in the cities on ledges 215 of 9,865 people are lifted at a ledge. **The near village's long test is red:** in 2 of 160 days somebody wades through the sea.
10. What the second build's list had, but for the valley's rock, is as it was: [its write-up](../second-play-build/README.md), last part.

## What comes next

- The PC: recording, build, the ten minutes above, two machines through start file 9.
- The user and a friend play it: the six questions in `read me.txt`.
- The near village's way through the sea, which keeps a long test red.
- If the falls are too dear: the veil behind the ropes left out, or the ropes past 30 m.
