# The sixth play build, on one branch

Brief 669, 31 December 2026, branch `stack/play-full-speed-6`, on the finished fifth build with everything the PC mended there since. **No Unity was here: nobody has walked this build, and no frame was timed.**

**In short.** Twenty branches are in, each a merge of its own with its tests, and all the PC's mends. The game holds far less in memory, a great city stands within seconds, and the rock is new wherever one looks: the ordinary islands' cliffs, the cliff city's wall, the great outcrops and every loose stone. **Holes one falls through along rivers and brooks, which the fifth build has, are closed.** Seven of the great cities have houses of their own shape instead of plain boxes, and an eleventh start lies in the cliff city's bay. **The chalk city, the great city nearest home, still stands in plain blocks:** its houses have a switch of their own that nobody has said yes to (the question is at the end).

## What is in

| | Branch | Switch |
|---|---|---|
| Less held in memory: the city of lashed ships 39 MB where it was 560, the castle town's houses and people half; rocks and sand packed smaller on the card | `perf/what-is-held-second` (660) | none |
| A great city is seen whole within 6 s of its island being raised and stands in 9, reckoned; its far shape stays until then | `perf/city-stands-sooner` (665) | none |
| The islands' cliffs without columns: beds, lumps and broken steps by the kind of stone, from afar too; then nearly nowhere on them that holds a player, and made in little more than half the time | `stack/no-columns-on-five` (656), `bugfix/new-rock-holds-nobody` (679) | `-no-columns`, in all eleven start files |
| The cliff city's wall in its own pale rock, three rounds: plain faces over dark hollows, streaks each of its own, small trees on the edge | `look/cliff-city-rock` (662), `-second` (670), `-third` (681) | **on for everybody**; `-not city-rock` leaves it out |
| Loose rocks of four shapes, with lichen, moss and cracks, for half the work a dot; then soil, bare earth and long grass where they stand; the great outcrops as squat blocks in tilted beds | `look/loose-rock-close` (667), `look/stone-meets-ground` (676), `look/great-outcrops` (684) | none |
| The evening sea from high up holds the sky's light on its waves, in fine grain; the line of the sea is even at every height, and no red box stands on it under a far storm | `look/sea-from-high` (673), `-second` (678), `look/the-seas-line` (687) | none |
| Heaps after sunset are soft, blue-grey below and rose above; a grey deck opens in soft holes; the clouds' shadows fade as one climbs over them | `look/deck-holes` (680), `look/clouds-at-low-sun` (686) | none |
| No holes in the ground along rivers and brooks, no sheet of turf in the air before a cut cliff; the check for places that hold a player stands on the game's own ground | `bugfix/fifth-build-tests` (671) | none |
| The frames, counted: the valley's cliffs and banks for some 30% fewer sums a dot, its shadow for a third of the triangles, islands far off no finer than the picture's dots | `perf/sixth-build-frames` (683) | none |
| The forest island is a wood from afar, and nobody flies into it | `bugfix/1762-flying-faults` (674) | none |
| The great fall as it stands in the game: no posts, no blue oval, a way out up onto the heath, a fire both see and a save keeps; no gravel wall at the Valley Island's falls | `look/great-fall-in-game` (688) | `-great-fall` |
| The castle town and the great cities in half the draws with the same triangles: 490 at the castle's market for 983, 378 at the cliff city's quay for 625 | `perf/town-draws` (691) | none |
| The PC's mends: a quicker start; rock no longer black from under water; no blue slits in a beach beside a river; no dark lane behind a boat in one; the stilt city of world 5, which never stood | `stack/play-full-speed-5-unity` | none |

**Turned on here, as you asked:** `-city-houses-whole`, for everybody (`-not city-houses-whole` leaves it out). **New here:** start 11, *A great city*: aboard the ship in the cliff city's bay, 300 m off the quay, in the morning (`-sail-in cliff:1 -sail-in-ship -sail-in-bay`). Two rows on the Debug page lead to the cliff city and to the giant's city from any start.

**Everything you said yes to is in,** the last of it from 13:00.

**One line of numbers for all: the save is 55, the network 28,** as in the fifth build, for the form of what is saved and sent is the same. One thing more goes by its name in the list of what burns, the great fall's old fire. **The fifth build has the same save number and would open a game saved here,** without the fire's state; the read me says not to. Two different builds still turn each other away and say why. The islands kept on a disk are made anew once.

## Where the pieces met

| What would have happened | Between | Now |
|---|---|---|
| **The cliff city's ground would have been pink:** its shader would not compile | the loose rock and the city's wall, two things of one name | one has another name, and the ground compiles in every form |
| The grains of near sand would have been read from a picture that has no pebbles in it | the fifth build's round grains, the packed sand | read from the whole picture; a test fails without it |
| The city of ships would have held its 560 MB again | less held, a city that stands sooner | its shapes are let go as they are packed; the test that asks it goes that way now |
| The first start of a new build would have packed the sand on every core, just while the first island is made | packed sand, the fifth build's quick start | packed by the workers that give way to the game |
| Splinters of old ground would have stood before the cliff city's wall, and two places there would have held a player | the islands' rock without columns, the city's second round | a way in a cliff city holds its rock 7 m down, as it was judged, any other 16 |
| The islands' far core would have been cut from another skin than the one they are drawn with | the city's third round split a file that the rock without columns had changed | the split file has the newer rule |
| Teeth would have come back under the city's hollows | the city's rock, a guard against thin stone meant for the old rock | the guard stays off for rock in masses |
| A play build would have been refused by the check that counts the ground's forms | the city's wall, the count of forms | counted: **1,069 forms where the fifth build has 987**, so the PC compiles longer |
| The way out of the great fall would have been called flooded, and every dry place under a river too | the fifth build's tests (the check stands on the game's own fine ground), the great fall | the check asks a river's depth over that ground; the body walks the whole way in three worlds, and a test holds it |
| Two friends, one with the city's rock and one without, let into one world | the city's wall, the list of what friends must share | on the list |

**Older faults found on the way, and mended:** three tests red since the fifth build (two files more are kept on the disk than a test expected; the page of starts said 56 m where a pier now lies at 60); four of the tools' checks, among them the walking page's clouds, turned anew from the joined sky; and the test of 679's far granite, which stood on no list and had never run: it was red, for each corner leaned to the side its square is split. It is on the list, and the far granite is lit a little more evenly than in 679's pictures; nobody has looked at it since.

**The kept prints of sixty islands are taken anew.** Each was held against the build before, part by part. The ground's mended edge (671, and the fifth build's before it) moved the ground of 19 homes and 20 cities. The loose rocks' new shapes moved the rocks of all sixty, the great outcrops those of 19 near islands and 16 cities. **Nothing else moved.** The Mac took the homes' twenty anew too (round 35): **where the two branches meet, make them again.**

## Look here first, on the PC

**Before the build:** as for the fifth. Lay the scene and commit it, record the shaders' forms from this branch (`node tools/measure/play/forms-tour.mjs`), then `node tools/make/build.mjs --mountain --played`. Put everything in [`folder/`](folder/) beside `Boat.exe`, and make the three cities' files anew.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 2 | 1 | **Home, looking toward the forest island: the frames,** against the build before | as before | fewer. It was the likeliest loss (67,000 triangles where the fifth had 11,000); 683 draws it with 40,000 from home |
| 4 | 10 | **The great fall: up the gorge, behind the water, out on the far side onto the heath.** Hold a torch to the old fire; a friend does too | 153 and 166 frames as in the fifth, or little less | far fewer: `CloseTo` and `RockOffTheWay` in `GreatFall` |
| 3 | 2 | The castle town: the market, the hall, the bay | more frames if the game's own thread was the slow one | a flicker as blocks join and part; a hole for one frame |
| 3 | 4 | **The valley: its mouth, a cliff that fills the view, the falls** | the largest gain of this build, some 5 to 20 frames | no gain: read the main thread, for its ground is up to 40 draws more |
| 2 | 4 | Along the river's banks on foot | whole ground | one sinks, or sees the sea through it |
| 3 | 1 | Walk through home's wood and down to the beach | stones that sit in the ground, no stop | **a short stop every six metres:** the map of what stands in the ground is laid anew there |
| 5 | 11 | **Never tried in Unity:** the start itself. A minute or two on the open sea while the city is made, then the bay. Ashore, up the stairs, to a gallery | a pale wall with hollows, houses of stone and whitewash with turf on top | the ship aground or facing away; pink; frames near the wall, up to 720 draws; the wait, 8 to 10 s longer the first time |
| 4 | 11 | Debug, "Sail in to the giant's city"; then fly to the city of lashed ships | a far shape that turns into a city, the shore never bare | a bare shore; frames over 50 ms; houses that stay grey boxes. **The houses whole weigh up to two thirds more** close by (the ships' 1.8 million corners for 1.1), so the 9 s may be more |
| 3 | 1 | "Sail to the nearest worn island": from 2 km in, then along the cliff's foot | the same steps from afar and close by | a shape that jumps; far fewer frames |
| 1 | 1 | Dive beside a cliff at sea and look up | dim rock | black sheets |
| 1 | 1 | The crow's nest at sunset | the sky's light on the waves | flat peach marks like printed cloth |
| 1 | 2 | Click, and wait | the dark ends some half a minute sooner than in the fifth | |
| 1 | 2 | Walk to a castle room's window | the room is there | it comes some pictures late |

**What is held:** `node tools/measure/held.mjs out/held --before <the fifth's Boat.exe> --after <this one's>`. **The cities:** `node tools/measure/city/stands.mjs <the fifth's> <this one's>`.

![The cliff city from its quay, its wall, two great outcrops on the forest island](the-new-rock.jpg)

[What start 11 opens on](start-11-the-cliff-city.jpg), [the city from its quay](the-cliff-city-from-its-quay.jpg).

*By the game's own shaders on the test bench, not Unity. The spotted cloud is the bench's own and not the game's.*

## Proved

With no Unity. The last piece came at 13:00, so some of it was proved on the code of its hour, and it says so.

| | |
|---|---|
| All 88 assemblies as Unity compiles them; the lint | compile; no errors, on the last code |
| Everything together, with the whole game's switches | 29 green, with all twenty in |
| The prints of twenty worlds' homes, near islands and great cities | 60 of 60, with all twenty in |
| The great fall's path walked by the player's body, there and back, worlds 1, 2 and 8 | whole, on the last code. **It was red when joined,** see above |
| The castles 100, kit 352, land 384, save and network 206, far 69, frame 31, world 123, Editor 46; the falls and the old fire 48; the land's rivers, falls and ground 326 | green, with all twenty in |
| The cliff city's rock, the starts, the rivers, cities that stand sooner 66 | green, but one test at its limit: making an island asked for 419.4 MB where 419.1 are allowed. It passed when run again with fewer beside it |
| All of the land's plans 1,141, the sky 832, the sea 334, look 265, plants 23, ways 38 | green, before the last two (688, 691) |
| Every class of the islands | 159 classes without the long tests, 2,085 green and none red, before the last nine branches |
| The island maker | 210 classes without the long tests, 2,092 green and none red, before; the run was cut off by its time, so some classes are missing the last nine branches |
| Kit, player, asks, save, network, menu, faces, frame, materials, climate, sound, boats, ship, both castles, life, crossing, measure and the rest | about 5,000 green, on the way (the last of them after the eighth merge) and not again |
| The tools' tests | 1,653 without the sky's bench: 1,368 green, none red, 285 skipped here. Seven were red at the last joining, among them the walking page's gorge, which no browser would compile; mended and run again |
| Shaders a merge touched: ground, cliffs, the sea, the sky, the clouds' pass, and before that rivers, far islands, grass, sea rocks | compile for Windows and Mac. Not asked: Unity's older compiler |
| Places that hold a player | the Valley Island none, home one as known, the cliff city one, on the last rock; the great fall's whole island none. The giant's city none, the cone and the ships as known, with the houses whole but before the last nine branches |
| The chalk city's and the cliff city's drawn meshes under 665, once as you asked | the same, corner for corner |

## What is not right, worst first

1. **Nobody has seen this in Unity, and no frame was timed.** Likeliest to cost: the cliff city's wall (its rock took up to 720 draws when it was counted), the map laid anew every 6 m in home's wood, and the houses whole in the ships' city.
2. **The chalk city is still plain blocks,** and it is the one "Sail in to the nearest great city" leads to. `-chalk-houses` is off.
3. **The recording of the shaders' forms is longer:** the ground has 1,069 forms where the fifth build had 987.
4. **The cliff city, where start 11 begins, has a slot of 1.8 m²** between a street's wall and the rock, 3.7 m deep, 80 m from the quay (597.7, 238.6): whoever falls in does not get out. The third round's own report names another shaft there; the joined rock does not have it.
5. In the stilt city of world 5 one can climb into the honey seller's house over the water, 2.5 m up, and not get out again: it has no steps. Only with the houses whole. A new game gets world 1.
6. Other small places that hold a player: one at home (0.4 m²), three on the ships, two in world 12's city of caps, one on 6/536150050. 899 of 1,134 islands with the new rock were not asked. Beside brooks over cut rock two islands of worlds 2 and 3 hold a player in holes of 7 to 30 m².
7. The cliff city's wall: its foot is too smooth, with too little loose stone; its green is flat paint.
8. The islands' cliffs: from afar thin bands of the red stone are missing and come in as one nears. Tall basalt columns are low broken masses now.
9. The great outcrops' edges are too straight and their faces too flat; some look stacked and not broken.
10. After sunset at half cover the gaps between the clouds close within half an hour. The heaps are grey-blue and dusty rose where they were strong magenta: 686 asks whether that is the evening you want.
11. The sea from high up is a little too quiet at dusk, and its ripples too even. A far storm by day still has a sheer side.
12. One test of the sky's bench is red, as on `develop`: a shower's rim against the sky.
13. The great fall: the gorge's walls can still be taken for laid stone, and nobody sees from inside that there is a way up. More of the dear rock is in view up the gorge and behind the water. Two of its tests ask less than before: a step of 0.95 m is allowed on the way out where it was 0.45, and nine columns of beds are asked for 80% of their edges where one was asked for all.
14. A city's or the castle's block changes in one frame between near and far; nobody has seen whether that shows.
15. What the fifth build's list says and this one does not touch: the black cone's 66 high steps and the rest of [its write-up](../fifth-build/README.md).

## What comes next

- The PC: the recording of the forms, the build, and the table above from the top.
- Where this meets the Mac's round 35: the homes' twenty prints made again.
- Fallen stone in the cliff city's slot, and steps down from the honey seller's door, by the rule that gives the other raised doors theirs.
- The islands, the island maker and the long tests whole on the PC before a release.
- The user and a friend: the questions in [`read me.txt`](folder/read%20me.txt).

**One question:** may the chalk city have its whole houses too (`-chalk-houses`, judged yes on 27 December, never switched on for everybody)? It is one line, as for the other seven.
