# The fifth play build, on one branch

Brief 648, 31 December 2026, branch `stack/play-full-speed-5`, on `stack/play-full-speed-4` as it was judged whole, with what the PC mended there since. **No Unity was here: nobody has walked this build, and no frame was timed.**

**In short.** Twelve branches are in, each a merge of its own with its tests, and the great fall has a start file, a row on the Debug page and a list of nine pictures for the PC. Five faults lay where the pieces meet; all five are mended. One test is red and left so: the cone city of world 5 can hold a player in two narrow slots, where one was known.

## What is in

| | Branch | Switch |
|---|---|---|
| One weather for sky and sea; a village's new day, the stall and the board come a part a picture | `perf/no-stops-second` (638) | none |
| The cliff cities' stairs with room of their own; then their edges as one broken line, and the black cone's stairs | `bugfix/city-ground-second` (630), `feature/city-ground-third` (644) | none |
| Sand close up: round grains, black sand that shines when wet | `look/sand-close-up` (642) | none |
| The great fall one can walk behind, both rounds, with somebody's old fire in there | `feature/great-fall` (634), `-second` (646) | **`-great-fall`**, new in all ten start files |
| Every ember glows; home's rooms are read from the disk after the first start | `feature/embers-and-rooms` (647) | none |
| Whoever comes along goes with the ship, or home by the village's own canoe | `feature/any-boat-home` (641) | `-somebody-comes`, on already |
| Far woods that match the near ones | `look/far-woods-match` (643) | none |
| Less held in memory: home 274 MB where it was 313 | `perf/what-is-held` (649) | none |
| No chips and no hard line at a river's mouth; the surf runs over the river | `look/river-meets-beach` (650) | none |
| The first two mends of the fourth build's tests | `bugfix/fourth-build-tests` (645) | none |
| The PC's mends: black sand on a flat harbour bed, black rock under the city above the clouds | `stack/play-full-speed-4-unity` | none |

**Not in:** 636, the rock without columns, which 656 joins on top of this; 655.

**One line of numbers for all: the save is 55, the network 28.** The build before cannot join, and is told why. The Valley Island's kept rock (`rock.bin`) was made anew from the joined ground, not chosen. Islands kept on the disk are made anew once.

## Where the pieces met

| What would have happened | Between | Now |
|---|---|---|
| **The PC could not have recorded the shaders' forms:** the command stopped at once. The checks made without Unity had been weaker since that merge, too | the great fall's branch had brought an old copy of the compile tool | the fourth build's tool is back; everything since was compiled again with it |
| Somebody paddles the village's canoe out to sea, and at home takes things off the crew's wall and answers whoever speaks to them | any boat home, the wall | whoever paddles counts as away; a test fails without it |
| Two friends, one with the great fall and one without, are let into one world | the great fall, the list of what friends must share | it is on the list |
| A release is refused for want of a licence: the ship's kept light had no row | embers and rooms, the list of files worked out here | it has one |
| The prints of twenty worlds were red, and nobody could have told what had moved | far woods, the list of fields added since | on the list. All twenty are green with their old numbers: **nothing merged here moved an island by accident** |

**Where both sides wanted something else, in 641:**

- **When somebody asks of an evening.** The fourth build: not on an evening that is another's, and not twice. 641: only who is up. Now all three.
- **Where they sit.** On the raft the fourth build's places, out of everybody's eyes, and leaving one that is built on; on the ship 641's.
- **Who can paddle.** The fourth build had the paddling move for the late boat at home only, 641 for both villages. Now whichever needs it.

## Look here first, on the PC

**Before the build:** as for the fourth. Lay the scene and commit it, record the shaders' forms from this branch (`node tools/measure/play/forms-tour.mjs`; it goes to the great fall by itself), then `node tools/make/build.mjs --mountain --played`. Put everything in [`folder/`](folder/) beside `Boat.exe`, and make the three cities' files anew.

**The great fall's pictures,** nine of them, each with its frames: start file 10's switches with `-home-try` and a copy of `tools/measure/play/tour/great-fall.isle.txt`. They are `great-fall-shore`, `-gorge`, `-close`, `-behind`, `-old-fire`, `-rim`, `-above`, `-low-sun` and `-night`. A test holds the list to where the fall is, and says how to lay it anew.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 3 | 10 | Land, up the left bank, behind the water, out on the other side. Read the frames in there | brown water in streams, rock with edges, a dry nook with an old fire | pink; far fewer frames behind the water, where it covers most of the picture |
| 1 | 10 | Hold a lit torch to the old sticks for eight seconds | they burn | nothing, or the village's fire goes out |
| 2 | 4 | Stand at the river's mouth for a few waves; then a boat in the river, and the river from under water | the surf runs over the river; no straight line | the river gone, or drawn over the boat: it is drawn in another order now |
| 2 | 9 | The ship off the near village: be asked, raise a hand, go aboard, watch | a canoe with two in it comes out, they climb up her side | somebody at two places at once, or an empty canoe |
| 2 | 1 | At home past midnight: watch the village's day turn over | nobody blinks out; the board and the stall whole | animals or people gone for a moment |
| 1 | 1 | The ship's stove and a hearth at home, by night and at noon | coals glow, fainter by day | white, or as bright as a lamp |
| 1 | 1 | "Sail to the nearest worn island" from 6 km to 1.5 km | no moment one can name when it changes | trees that vanish |
| 1 | 5 | The rock under the city above the clouds | its stone's colour | black |

**The stops,** against the fourth build: `node tools/measure/play/stops.mjs out/stops --before <the fourth's Boat.exe> --after <this one's>`. **What is held:** `node tools/measure/held.mjs`.

![The great fall in this branch, by the game's own shaders on the bench](great-fall.jpg)

*The test bench, not Unity.*

## Proved

With no Unity. **Pieces came in until 09:20, so each was tested as it came, and the wide runs were made in parts.**

| | |
|---|---|
| All 88 assemblies as Unity compiles them; the lint | compile; no errors, on the last code |
| The shaders a merge touched: river, ground, kit, broken cliffs | compile for both machines. Unity's older compiler took both river shaders; the ground's did not end in its eight minutes |
| Everything together, with the whole game's switches | 27 green, on the last code |
| Whole and green: sky 829, sea 312, sound 363, plants and sand 253, player 849, asks 296, kit 349, land 365, cities laid land first 365, and world, network, save, menu, faces, far, frame, dark, light, ship, Editor | about 4,500 |
| The land | 1,017 green at first and four red, which were the list above: mended and green |
| The cities and near islands of twenty worlds, made the same to the bit | 39 of 39 |
| The islands, the island maker | WIDE |
| Places that hold a player, asked again: home, its village, the near village, the Valley Island, the great fall's whole island, three cities on cliffs and cones | nobody but where it was known, and fewer: both cliff cities and two cones are off the list or smaller |

**Red and left so:** `NoPlaceHolds` for world 5's cone: 2.3 and 0.6 m², each a slot about a metre wide between a wall and a house, 1.6 m deep. One was known. Over all the cones asked there are four such places where there were six, and the largest is 2.4 m² where it was 13.4.

**Let the PC run the islands, the island maker and the long tests whole before a release.**

## What is not right, worst first

1. **Nobody has seen it, and nothing was timed.** Most in doubt: the frames behind the great fall, and the river's new place in the drawing order.
2. **A fire lit behind the fall is each player's own:** the friend does not see it, and it is not saved. The page under the stone cannot be taken up.
3. Ten of 24 worlds have no great fall. There the row on the Debug page does nothing, and says so only in the log. World 1, which a new game gets, has one, 47 km from home.
4. The black cone keeps 66 steps too high for a street, one of them over a metre.
5. The slots in world 5's cone, above.
6. The canoe takes two to three and a half minutes to come out to the ship.
7. For some four seconds after everybody has slept or a game is loaded, two players may have another wind.
8. The castle town's lanterns shine white by day: the PC saw it in the fourth build, and nothing here mends it.
9. What the fourth build's list says and this one does not touch: [its write-up](../fourth-play-build/README.md).

## What comes next

- The PC: recording, build, the pictures of the fall, the table above.
- 656 puts the rock without columns on top of this, and 655 what it mends.
- The old fire told to the friend and kept in the save, as the village's is.
- The slots between walls and houses in the cone, filled or widened by the city's own planner.
- The user and a friend: the six questions in [`read me.txt`](folder/read%20me.txt).
