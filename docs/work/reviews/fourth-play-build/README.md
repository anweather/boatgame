# The fourth play build, on one branch

Brief 613, 30 December 2026, branch `stack/play-full-speed-4`, on `stack/play-full-speed-3` as it was judged ready. **No Unity was here: nobody has seen this build, and no frame was timed.**

**In short.** All twelve pieces the brief and its later notes name are in, each a merge of its own. Counted on the bench, home's village by day costs a quarter of the grass's sums and throws two fifths of its shade, with no person, flame or plant fewer. One command times each speed piece by itself from the one build.
The PC has to lay the scene and record its shaders from this branch before it builds.

## What is in

| | Branch | Switch |
|---|---|---|
| The grass for a quarter of its sums | `perf/grass` (605) | `-no-grass-map` turns it off |
| Home's shade, softer corners at half size, the castle's bay | `perf/home-and-bay` (602) | `-shade-all-day`, `-village-whole`, `-corners-whole`, `-people-shade-whole` turn it off |
| Whose raft is whose; a city's doors, eggs, the dog, alike for two friends | `bugfix/whose-raft` (603), with the small module `Boat.Doors` | none |
| The weaver comes along; hands in the water; a friend's raft and the ship take them too | `feature/somebody-comes-along-second` (599) | `-somebody-comes`, on already |
| People in a fifth of their draws | `perf/people-draws` (607) | none |
| No place that holds a player | `bugfix/no-place-holds` (601) | none |
| The Valley Island's rock broken as rock breaks, in place of the mix | `feature/1770-valley-rock-broken` (604) | none: `-worn-valley` has it |
| The crew's own wall at home, both rounds | `feature/the-shelf-at-home-second` (608) | **`-our-shelf`**, new in start files 1 and 9 |
| The fire's and the moon's shade, the castle's far wood | `perf/fire-and-far-wood` (614) | `-shade-all-day` and `-tree-cards-whole` turn it off |
| Water that falls in lumps, threads and drops | `look/falling-water` (620) | **`-torn-falls`**, in all nine start files |
| The great cities' ground: roads at one height where they meet, people by the stairs | `bugfix/city-ground` (606) | none |
| The dry island's red stones, mended | from `look/cliff-feet-second` (612), nothing else of it | none |

`-cliff-feet` is in no start file; its code stays, off. **One line of numbers for all: the save is 54, the network 26,** above every branch's own. The kept rock on the disk is version 5, so the first start makes it anew. The made islands kept on the disk are laid anew once too, for the cities' ground changed. Not in, because not judged by then: 615, 619, 621, 623, 627, 628.

## Home's frame, counted again

Bench and counter, all switches of start file 1 on, eye in the middle of the village. **Counts, not milliseconds.** "Before" is the third play build, or this one with the piece switched back.

| | Before | Now |
|---|---|---|
| Grass, for each dot of the picture | 5,486 sums, 7.4 reads | **1,455 sums, 4.1 reads** |
| The same by a stream, where the two pieces met | 6,492 sums | 2,904 |
| Triangles in the sun's shade, whole | 1,419 thousand | **589 thousand** |
| of them the village's houses | 1,027 thousand | 223 thousand |
| Draws in the sun's shade | 289 | 313: the path's stones are in blocks now |
| Houses handed to the picture, by where one looks | 515 | 160 to 414 |
| People at home of an evening | 143 draws, 321 thousand triangles | **26 draws, 261 thousand** |
| People at a village's supper | 85 draws | 16 |
| People in the castle's market | 170 draws, 306 thousand | 14 draws, 243 thousand |
| The fire's shade at 21 h | 1,037 thousand | **349 thousand** |
| The moon's shade at 21 h | 1,469 thousand | **656 thousand** |

**The dearest at home now is the ground close by:** it covers half the picture at 6,666 sums and 18 reads a dot, so about 3,270 sums and 9 reads for each dot of the whole picture, more than twice the grass. Then palms' leaves with 700 and trees with 600, each on what they cover.
Whether home reaches 120 is open: 602 could not explain its 16 to 17 ms by what can be counted.

![Home's village from the middle, by the test bench](home.jpg)

## What clashed, and what was done

| What a player would have met | Between | Now |
|---|---|---|
| Grass growing on a stream's gravel, or the gravel asked at every blade | grass, streams | the map of what grows where knows the gravel. [Side by side](grass-by-a-stream.jpg): above with the map, below without |
| Somebody asking to come along on the hens' or the late boat's evening | weaver, evenings | nobody asks after 19, nor on an evening that is another's |
| Villagers past eleven metres drawn twice for their shade, or in their heavy clothes | people's draws, home's shade | the lighter shade is a second list of the one mesh |
| A cleft filled in the rock and open in the island's file | no place that holds, sooner islands | the file has it too |
| The columns' paint on a rock that has no columns | valley's rock, cliffs' feet | gone, with the form for both together |
| The valley's clefts filled by rule as well as by hand | no place that holds, valley's rock | by hand on the valley, by rule elsewhere |
| Whoever comes home with the crew hangs nothing on the wall | shelf, weaver | they hang one up |
| **No build at all:** three shaders asked for one word twice in a pass, and Unity 6 refuses that. It came with the third build | the PC's third build | the third build's mend is in, one line for each, and the lint finds it now |
| Torn falls only together with the ground that was judged no | falling water, cliffs' feet | a switch of its own |
| `-tree-cards-whole` giving back half of the old far trees | far wood, home's shade | it gives back all |

## For the PC

**Before the build:** 18 GB of memory free and nothing beside it; it takes 50 to 100 minutes.

1. Lay the scene (`node tools/make/compile.mjs build`) and commit what it makes.
2. **Record the shaders' forms from this branch,** when there is time for it: `node tools/measure/play/forms-tour.mjs`, about three hours, then commit the lists and build again. Without it the build is sound, and the first minutes still stop for up to three seconds. An older recording lacks the new grass, the falls and the people's one mesh.
3. `node tools/make/build.mjs --mountain`. Copy the build to `unity/Builds/play-full-speed-4`.
4. Put everything in [`folder/`](folder/) beside `Boat.exe`: nine start files, `read me.txt`, `for two people.txt`.
5. `node tools/make/three-cities.mjs files unity/Builds/play-full-speed-4`. **Make them anew from this branch, not an earlier copy:** the cities' ground is another since 606.

**Time each speed piece by itself,** eleven runs of two to three minutes, all from the one build:

```
node tools/measure/land/speed-pieces.mjs out/pieces --build unity/Builds/play-full-speed-4/Boat.exe -- -land-first -life-first -gravel-streams -river-to-follow -torn-falls -worn-valley -old-land -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -three-hours -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -last-boat -somebody-comes -our-shelf -first-hour
```

- That is home by day. `--castle` after the folder asks the castle's market, hall and bay, `--evening` home at 21 h.
- It runs with everything on, then without each of: grass map, shade by the hour, houses in the picture only, solid things first, corners at half size, people's lighter shade, far trees, plants in one call. Then without all of them, and with everything on again, to see how far two runs differ.
- **No switch of their own:** the people's draws (`node tools/people-draws/pc.mjs out/people --before <the third build's Boat.exe>`), the clouds' fewer sums, the foam's map and the path's blocks. For these compare with the third build.

**Ten minutes to look at, the likeliest fault first:**

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 2 | 1 | Middle of the village by day: turn round slowly, walk to the wood and back | grass as before, bare on paths and gravel; shade under every roof and palm | grass on paths, a line where the map ends, bare squares as one walks; a house with no shade, or shade that comes a second late (`-no-grass-map`, `-shade-all-day`) |
| 1½ | 1 | The same at 21 h by the fire, and look away from it and back | shade of people and houses from the fire and from the moon | the fire's shade in the wrong direction, or gone: the two share new shadow layers |
| 1 | 1 | Watch people from 5, 11 and 20 m, and at a supper | whole, dressed, in their own colours, each with a shade | somebody missing, twice, or in another's clothes |
| 2 | 4 | From the beach up the river to the fall; close, start again, look at the same rock | broken blocks and ledges, no columns; water in lumps and drops; the same both times | a hole, pink rock, another rock the second time |
| 1½ | 1 | Put a thing on the wall by the way from the dock; watch who comes | it lies where you looked, turned as you stood | it falls through, or pops as they are drawn together |
| 1 | 1 | Ask the weaver along; fall in and be hauled out | a hand takes a hand | arms that miss, somebody in the air |
| ½ | 5 | Walk a road down to the water and off the pier | no step one cannot walk up, steps at the pier's end | a hump at a bridge, a bank with no wall, somebody on a stair in the air |
| 1 | 9, two PCs | Both ring the bell, each with a raft of their own | each gets their own | a second raft, or the friend's |

## Proved

The full run is still going; its result comes here.

## What is not right, worst first

1. **Nobody has seen it, and nothing was timed.** The grass's ground map, the shade by the hour, the shadow layers and the people's one mesh have never run in Unity, alone or together.
2. **The stops of up to three seconds stay** until the PC has made its recording from this branch.
3. **Rock still holds a player in some places.** Of the 25 places asked, the castle town's sea cliff is the worst: 14 spots, the largest 39 m². Home has 8, high up and by its sea cliffs, where there were about 50; the largest is a pit of 21 m² and up to 5 m deep on the hill at (71, 132). 601 alone had 4: the rock of the branches together opens some again, and a second look cost three times the wait. All are in `core/Tests.Integration.Holds/left.txt`.
4. **Behind the Valley Island's falls river gravel stands upright,** where rock should be, seen through the gaps in the water. A grey patch of mist hangs before one stone. Both are in the picture below, both came with the branches.
5. Two machines have not tried any of it: raft, bell, doors, eggs, dog, the wall, somebody helped out of the water.
6. The bell moves a raft in one moment; a friend beside it sees it vanish.
7. Where somebody who comes along steps ashore was tried on one even beach. On cliffs or among mangroves they may stand oddly or stay aboard.
8. The storm's part of the wall needs `-storm-over-home`, which no start file has: nobody meets it in this build.
9. The path's stones are more draws in the shade than before.
10. In the great cities 229 steps over 25 cm are left on the roads of forty of them (1,079 before). The bird cliff cities still have drops of up to 9 m in their galleries, and in two places 606 made it worse: [its write-up](../city-ground/README.md).
11. What the third build's list had and this one does not mend: [its write-up](../play-build-three/README.md), "What is not right".

![The Valley Island from this branch: two falls from 5 m, and the river](the-valley.jpg)

*Drawn by the test bench with the game's own shapes and shaders. Not Unity.*

## What comes next

- The PC: scene, recording, build, the ten minutes and the timing above.
- The ground close by at home, the dearest thing there now, once the timing says the card is what is slow.
- Rock behind the Valley Island's falls in place of the gravel.
- 615, 619, 621, 623, 627 and 628 as they are judged.
- The user and a friend play it: the six questions in `read me.txt`.
