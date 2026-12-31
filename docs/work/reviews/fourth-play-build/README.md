# The fourth play build, on one branch

Brief 613, 30 December 2026, branch `stack/play-full-speed-4`, on `stack/play-full-speed-3` as it was judged ready. **No Unity was here: nobody has walked this build, and no frame was timed.** The PC compiled its shaders in Unity at 20:35; one was refused and is mended.

**In short.** Twenty-three branches are in, each a merge of its own with its tests, and what refused the third build is mended. Counted on the bench, home's village by day costs a quarter of the grass's sums and throws two fifths of its shade, and the sea costs a third less, with no person, flame or plant fewer. One command times each speed piece by itself from the one build.
**618 (rock without columns on every island) is left out:** its join was not clean. It clashes in the very rule that says what is stone, which the lighter rock and the second look have changed since.

## What is in

| | Branch | Switch |
|---|---|---|
| The grass for a quarter of its sums | `perf/grass` (605) | `-no-grass-map` turns it off |
| Home's shade, softer corners at half size, the castle's bay | `perf/home-and-bay` (602) | `-shade-all-day`, `-village-whole`, `-corners-whole`, `-people-shade-whole` turn it off |
| Whose raft is whose; a city's doors, eggs, the dog, alike for two friends | `bugfix/whose-raft` (603), with the small module `Boat.Doors` | none |
| The weaver and the boatwright come along; hands in the water, your own too; ashore on any shore; what they bring goes from hand to hand | `feature/somebody-comes-along-second` (599), `-third` (615) | `-somebody-comes`, on already |
| People in a fifth of their draws | `perf/people-draws` (607) | none |
| No place that holds a player, and the second look at the rock once an island stands | `bugfix/no-place-holds` (601), `bugfix/no-place-holds-second` (619) | none |
| The Valley Island's rock broken as rock breaks, in place of the mix | `feature/1770-valley-rock-broken` (604) | none: `-worn-valley` has it |
| The crew's own wall at home, both rounds | `feature/the-shelf-at-home-second` (608) | **`-our-shelf`**, new in start files 1 and 9 |
| The fire's and the moon's shade, the castle's far wood | `perf/fire-and-far-wood` (614) | `-shade-all-day` and `-tree-cards-whole` turn it off |
| Water that falls in ropes and drops, with foam where it lands | `look/falling-water` (620), and `-third` (631) in its place | **`-torn-falls`**, in all nine start files |
| The great cities' ground: roads at one height where they meet, people by the stairs | `bugfix/city-ground` (606) | none |
| The same sea for a third fewer sums | `perf/the-sea` (624) | none |
| Rivers and brooks end in no sawtooth at the sea | `bugfix/river-mouth` (628) | none |
| No picture waits for the plan of a fog or a calm | `perf/no-stops` (627) | none |
| Fewer forms of the dear shaders: a build for its start files alone | `perf/fewer-forms` (621) | `build.mjs --played` |
| Small faults of the third build: nobody of home jumps forty metres, old Neth is at the fire on another's evening, the near village's gleaners stay out of the sea | `bugfix/third-build-faults` (623) | none |
| The straight lane by the near village gone; an island wears its woods from its first far shape on | `bugfix/lane-and-bare-hill` (637) | none |
| The sand one lands on: forking ripples, a weed line, tracks, shingle | `look/landing-sand` (635) | none: it takes the old sand's place |
| The castle town's rooms lit from the first moment; what burns glows; whoever comes along sits out of everybody's eyes | `bugfix/third-build-last` (640) | none |
| Nine mends found by reading this branch | `bugfix/fourth-build-read` (633), [its report](../fourth-build-read/README.md) | none |
| The third build's own mends: shaders, the late boat's lamp | `stack/play-full-speed-3` again | none |
| An island is seen once its leaves are painted; nobody is dropped as the crossing begins | two mends of `develop` (357eb0bec, 1cfeb7eed) | none |
| The dry island's red stones, mended | from `look/cliff-feet-second` (612), nothing else of it | none |

`-cliff-feet` is in no start file; its code stays, off. **One line of numbers for all: the save is 54, the network 26,** above every branch's own. The kept rock on the disk is version 6, so the first start makes it anew. The made islands kept on the disk are laid anew once too, for the cities' ground changed. Home's start may hold 320 MB in its test where 310 were allowed, for the second look at the rock.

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
| The open sea at noon, each dot of water *(624's own count)* | 3,151 sums | 1,926 |
| The fire's shade at 21 h | 1,037 thousand | **349 thousand** |
| The moon's shade at 21 h | 1,469 thousand | **656 thousand** |

**The dearest at home now is the ground close by:** it covers half the picture at 6,666 sums and 18 reads a dot, so about 3,270 sums and 9 reads for each dot of the whole picture, more than twice the grass. Then palms' leaves with 700 and trees with 600, each on what they cover.
The third build ran at 93 in the village after two minutes, 75 in the first two, with the card at 10.6 ms ([measured](../play-build-three/in-unity.md)). Set this one beside that.

![Home's village from the middle, by the test bench](home.jpg)

## What clashed, and what was done

| What a player would have met | Between | Now |
|---|---|---|
| Grass growing on a stream's gravel, or the gravel asked at every blade | grass, streams | the map of what grows where knows the gravel. [Side by side](grass-by-a-stream.jpg): above with the map, below without |
| Somebody asking to come along on the hens' or the late boat's evening | weaver, evenings | nobody asks after 19, nor on an evening that is another's |
| Villagers past eleven metres drawn twice for their shade, or in their heavy clothes | people's draws, home's shade | the lighter shade is a second list of the one mesh |
| **Another rock the second time one comes to an island:** its file was written before the second look at the rock, and the stones of the first were missing far off | no place that holds (both rounds), sooner islands | what the second look finds is a part of the file, and a file without it is made anew. A test makes an island, reads it back and finds it the same |
| The columns' paint on a rock that has no columns | valley's rock, cliffs' feet | gone, with the form for both together |
| The valley's clefts filled by rule as well as by hand | no place that holds, valley's rock | by hand on the valley, by rule elsewhere |
| Whoever comes home with the crew hangs nothing on the wall | shelf, weaver | they hang one up |
| A friend's late boat, the sun after a waited night, islands made anew at every joining | two friends, evenings, sooner islands | 633's mends |
| The rock beside a fall dry where the new water soaks it, for its painter was gone | falling water, valley's rock | the broken rock is soaked too |
| Whoever comes home hangs nothing on the wall, for they are met first now | third round, shelf | they do. What they fetched lies by the loom as well |
| A knot of hair in the air behind four heads this branch alone has | third round, villages | mended with its own tool |
| **No build at all:** three shaders asked for one word twice in a pass, and Unity 6 refuses that. It came with the third build | the PC's third build | the third build's mend is in, one line for each, and the lint finds it now |
| Torn falls only together with the ground that was judged no | falling water, cliffs' feet | a switch of its own |
| `-tree-cards-whole` giving back half of the old far trees | far wood, home's shade | it gives back all |

## For the PC

**Before the build:** 18 GB of memory free and nothing beside it; it takes 50 to 100 minutes.

1. Lay the scene (`node tools/make/compile.mjs build`) and commit what it makes.
2. **Record the shaders' forms from this branch,** when there is time for it: `node tools/measure/play/forms-tour.mjs`, about three hours, then commit the lists and build again. Without it the build is sound, and the first minutes still stop for up to three seconds. An older recording lacks the new grass, the falls and the people's one mesh.
3. `node tools/make/build.mjs --mountain --played`: its sky, clouds, land, cliffs and sea for these nine start files alone, in a third of the forms. It stops if a start file asks for something else. Copy the build to `unity/Builds/play-full-speed-4`.
4. Put everything in [`folder/`](folder/) beside `Boat.exe`: nine start files, `read me.txt`, `for two people.txt`.
5. `node tools/make/three-cities.mjs files unity/Builds/play-full-speed-4`. **Make them anew from this branch, not an earlier copy:** the cities' ground is another since 606.

**Time each speed piece by itself,** eleven runs of two to three minutes, all from the one build:

```
node tools/measure/land/speed-pieces.mjs out/pieces --build unity/Builds/play-full-speed-4/Boat.exe -- -land-first -life-first -gravel-streams -river-to-follow -torn-falls -worn-valley -old-land -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -three-hours -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -last-boat -somebody-comes -our-shelf -first-hour
```

- That is home by day. `--castle` after the folder asks the castle's market, hall and bay, `--evening` home at 21 h.
- It runs with everything on, then without each of: grass map, shade by the hour, houses in the picture only, solid things first, corners at half size, people's lighter shade, far trees, plants in one call. Then without all of them, and with everything on again, to see how far two runs differ.
- **No switch of their own:** the people's draws (`node tools/people-draws/pc.mjs out/people --before <the third build's Boat.exe>`), the clouds' fewer sums, the foam's map and the path's blocks. For these compare with the third build.

**The stops, in one command:** `node tools/measure/play/stops.mjs out/stops --before <the third build's Boat.exe> --after unity/Builds/play-full-speed-4/Boat.exe` names every picture over 25 ms in the valley and the castle town.

**Ten minutes to look at, the likeliest fault first.** 633 has [ten more](../fourth-build-read/README.md), at the joins no test here can see.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 2 | 1 | Middle of the village by day: turn round slowly, walk to the wood and back | grass as before, bare on paths and gravel; shade under every roof and palm | grass on paths, a line where the map ends, bare squares as one walks; a house with no shade, or shade that comes a second late (`-no-grass-map`, `-shade-all-day`) |
| 1½ | 1 | The same at 21 h by the fire, and look away from it and back | shade of people and houses from the fire and from the moon | the fire's shade in the wrong direction, or gone: the two share new shadow layers |
| 1 | 1 | Watch people from 5, 11 and 20 m, and at a supper | whole, dressed, in their own colours, each with a shade | somebody missing, twice, or in another's clothes |
| 2 | 4 | From the river's mouth up to the fall; close, start again, look at the same rock | no sawtooth at the sea; broken blocks and ledges, no columns; ropes of water, foam where they land; the same both times | **pink anywhere: a form was left out of the build**; a hole, another rock the second time |
| ½ | 1 | The sea from the raft and from the masthead, noon and night | as before, only cheaper | a line across the water some way off, or far fewer frames up the mast: there it reads twice as much |
| 1½ | 1 | Put a thing on the wall by the way from the dock; watch who comes | it lies where you looked, turned as you stood | it falls through, or pops as they are drawn together |
| 1 | 1 | Ask the weaver along; land under a cliff; fall in and hold out both hands | they get ashore or say why not; your knees and hands go down to the water | somebody in the air, the camera in the raft |
| ½ | 5 | Walk a road down to the water and off the pier | no step one cannot walk up, steps at the pier's end | a hump at a bridge, a bank with no wall, somebody on a stair in the air |
| 1 | 9, two PCs | Both ring the bell, each with a raft of their own | each gets their own | a second raft, or the friend's |

## Proved

With no Unity. **Never all at once on the last code:** pieces came in until 22:00, so each was tested as it came, and the wide run is older than the last ten.

| | |
|---|---|
| All 88 assemblies as Unity compiles them, and every shader a piece touched | compile, on the last code |
| The lint; the whole solution builds | no errors, on the last code |
| 59 of the test projects whole | about 7,600 green, after 606. Two tests of time were over their limit on a busy worker and green alone |
| The island maker | some 2,500 green after 619 and 621, one red and mended (a bench named a village). Of the parts not reached then, all are green on tonight's code but one that did not end in its time: six classes about towns' work, dress and light |
| The islands | 1,770 green after 606 before the worker's memory ran out, four red and mended by 619. On tonight's code only a fifth was run again whole, and every class a merge touches |
| With every switch of the start files on, in one world | 27 green, after 633's first mends |
| Every form of the dear shaders the start files ask for is in the build | green, on the last shaders |
| Saves of 0.0.14 and the three play builds, the network's number | green |
| The kept file of an island gives the same island | green, after 619 |

**Red and left so:**

- One plant of the jungle island 537591792 lies inside the rock, for the second look fills the hollow it stood in. Nobody sees it.
- The vastest island holds 240 MB where 200 are allowed, until the second look has run (a long test).
- A shower's rim in the clouds is narrower than its test asks, 4.4 dots for 5.7, with the third build's shaders too. The clouds' test of flight did not end in 25 minutes.
- One long test of the near village, as in the third build, was not run again after 623.

**Let the PC run the island maker and the islands whole before a release.**

## What is not right, worst first

1. **Nobody has seen it, and nothing was timed.** The grass's ground map, the shade by the hour, the shadow layers and the people's one mesh have never run in Unity, alone or together.
2. **The stops of up to three seconds stay** until the PC has made its recording from this branch.
3. **Rock still holds a player in a few places.** Of 36 places asked, 20 hold somebody. The largest are 13 m² by the black cone's city in world 4 and 12 m² under one tower of the castle town. Home in world 1 has one spot of 0.4 m². All are in `core/Tests.Integration.Holds/left.txt`.
4. **Behind the Valley Island's falls river gravel stands upright,** where rock should be, seen through the gaps in the water. A grey patch of mist hangs before one stone. Both are in the picture below, both came with the branches.
5. From the mast and from a hill the sea reads its pictures twice as often as before, for 43 to 46% fewer sums. Only the PC can say which counts for more.
6. Two machines have not tried any of it: raft, bell, doors, eggs, dog, the wall, somebody helped out of the water.
7. The bell moves a raft in one moment; a friend beside it sees it vanish.
8. Whoever comes along stays aboard under cliffs and says so (89 of 1,971 places tried). When the player whose machine decides is far away, whoever is with the friend stays aboard anywhere.
9. The first start of files 5, 6, 7 and 9 is slow: each makes its own rock on the disk once.
10. The path's stones are more draws in the shade than before.
11. In the great cities 229 steps over 25 cm are left on the roads of forty of them (1,079 before). The bird cliff cities still have drops of up to 9 m in their galleries, and in two places 606 made it worse: [its write-up](../city-ground/README.md).
12. The new sand's wet ripples split the strangers who judged it: some see wood grain. Until its picture is made, some seconds after a start, a beach is smooth.
13. What the PC found walking the third build and this one does not mend: [its list](../play-build-three/in-unity.md), the litter of about 7 KB a frame first.

![The Valley Island from this branch: two falls from 5 m, and the river](the-valley.jpg)

*Drawn by the test bench with the game's own shapes and shaders. Not Unity.*

## What comes next

- The PC: scene, recording, build, the ten minutes and the timing above.
- The ground close by at home, the dearest thing there now, once the timing says the card is what is slow.
- Rock behind the Valley Island's falls in place of the gravel.
- 618, the rock without columns, joined with time and walked before anybody gets it; 630 for the bird cliff's stairs; then the whole of `develop`.
- The user and a friend play it: the six questions in `read me.txt`.
