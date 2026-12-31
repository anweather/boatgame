# The fifth play build, on one branch

Brief 648, 31 December 2026, branch `stack/play-full-speed-5`, on `stack/play-full-speed-4` as it was judged whole, with what the PC mended there since. It was joined with no Unity; **since then the PC built it, walked it and timed it, below.**

**In short.** Fourteen branches are in, each a merge of its own with its tests, and the great fall has a start file, a row on the Debug page and a list of nine pictures for the PC. Six faults lay where the pieces meet; all six are mended. So are three small things the PC found in the real game. One test is red and left so: the cone city of world 5 can hold a player in two narrow slots, where one was known.

## On the PC, 31 December

The build stands in `unity/Builds/play-full-speed-5`, made from `stack/play-full-speed-5-unity`. Programs walked it, no person.

![Nine of the great fall, out of the game](great-fall-in-the-game.jpg)

[Behind the water](behind-the-water.jpg), [up the gorge](up-the-gorge.jpg), [the river's mouth and under it](river-mouth.jpg), [home, the castle town, the castle island, the Valley Island](starts-1-to-4.jpg).

**From the click until one can move:** 32 to 35 s the first time, 18 to 19 s after that. The fourth build took 47. A game saved at sea stands on its deck and one saved on foot in the village stands on the ground.

| Frames a second at 2560x1440, late in a run | This build | The fourth |
|---|---|---|
| Great fall: shore, gorge, close | 136, 153, 180 | |
| **Great fall: behind the water**, by the old fire | **166**, 221 | |
| Great fall: rim, above, low sun, night | 161, 143, 170, 157 | |
| Home, middle of the village | 136 | 133 |
| Valley Island | 127 to 148 | 132 to 146 |
| River's mouth | 123 to 149 | |
| The city above the clouds, on the lift | 161 | |
| Home past midnight | 134 | |
| Castle town | 121 to 159 | 122 to 160 |
| Castle island | 152 to 219 | 153 to 214 |
| Start 9, the beach | 120 | 119 |

The first two or three minutes after a start are slower: 56 to 77 was read at the river's mouth in there, with stops of up to 0.7 s, and 81 in the castle town.

**Found and mended here:**

- The start stood still for some 20 s while the castle town and the castle island were worked out. That is done beside the game now.
- Rock under water was pitch black from below, behind the great fall as well. [Before and after](rock-under-water-before-after.jpg).
- Blue slits in the sand of the Valley Island's beach and above the fall: the last mend for ground without gaps turned corners it should have left. [Before and after, with the raft's lane](slits-and-lane-before-after.jpg).
- A raft in a river drew a dark lane behind her. The fourth build has it too.
- **A far city that never stood:** the stilt city of world 5. A stream with no stretch over land gave an empty map, and its island was never raised to the end. Any island with such a stream had it.
- The list of nine pictures looked at the wrong river.

**#1804, black dashes on far land:** none seen on the giant's city and the cliff city of world 1 or the stilt city of world 5, from 100 m at sea and from the quay. The ship city was not looked at.

**Looked at and right:** the surf over the river, a boat in it, the river from under water; the castle town's lanterns, glass at noon and light at night.; home's fire and lantern at night, and its board and stall whole over midnight; the rock under the city above the clouds in its stone's colour, not black. [Four of these](night-clouds-start-9-cliff-city.jpg).

**Not done:** the shaders' forms were not recorded. No recording was ever made on this PC, so there was nothing to add to, and the whole takes about three hours. The lists can be laid into the finished build without building it again. Also not tried: the torch at the old sticks, the canoe out to the ship, sailing to the nearest worn island, the first wind on the beach, and anything with two players.

## What is in

| | Branch | Switch |
|---|---|---|
| One weather for sky and sea; a village's new day, the stall and the board come a part a picture | `perf/no-stops-second` (638) | none |
| The cliff cities' stairs with room of their own; then their edges as one broken line, and the black cone's stairs | `bugfix/city-ground-second` (630), `feature/city-ground-third` (644) | none |
| Sand close up: round grains, black sand that shines when wet | `look/sand-close-up` (642) | none |
| The great fall one can walk behind, both rounds, with somebody's old fire in there | `feature/great-fall` (634), `-second` (646) | **`-great-fall`**, new in all ten start files |
| Every ember glows; home's rooms are read from the disk after the first start | `feature/embers-and-rooms` (647) | none |
| Whoever comes along goes with the ship, or home by the village's own canoe | `feature/any-boat-home` (641) | `-somebody-comes`, on already |
| Far woods, and then far rocks, that match the near ones | `look/far-woods-match` (643), `look/far-rocks-match` (657) | none |
| Less held in memory: home 274 MB where it was 313 | `perf/what-is-held` (649) | none |
| No chips and no hard line at a river's mouth; the surf runs over the river | `look/river-meets-beach` (650) | none |
| A saved game goes straight to where one was; a second start does a fifth of the work | `perf/saved-game-start` (661, with 655) | none |
| The mends of the fourth build's tests: no hill of fallen stone in a wide gully | `bugfix/fourth-build-tests` (645) | none |
| The PC's mends: black sand on a flat harbour bed, black rock under the city above the clouds | `stack/play-full-speed-4-unity` | none |

**Not in:** 636, the rock without columns, which 656 joins on top of this.

**One line of numbers for all: the save is 55, the network 28.** The build before cannot join, and is told why. The Valley Island's kept rock (`rock.bin`) was made anew from the joined ground, not chosen. Islands kept on the disk are made anew once.

## Where the pieces met

| What would have happened | Between | Now |
|---|---|---|
| **The PC could not have recorded the shaders' forms:** the command stopped at once. The checks made without Unity had been weaker since that merge, too | the great fall's branch had brought an old copy of the compile tool | the fourth build's tool is back; everything since was compiled again with it |
| Somebody paddles the village's canoe out to sea, and at home takes things off the crew's wall and answers whoever speaks to them | any boat home, the wall | whoever paddles counts as away; a test fails without it |
| Two friends, one with the great fall and one without, are let into one world | the great fall, the list of what friends must share | it is on the list |
| A release is refused for want of a licence: the ship's kept light had no row | embers and rooms, the list of files worked out here | it has one |
| Two of the tools' projects did not build, and the great fall's page had no door in `tools/see.mjs` | no stops, any boat home and the great fall, the tools' lists | they build, and it has one |
| The prints of twenty worlds were red, and nobody could have told what had moved | far woods, the list of fields added since | on the list. All twenty are green with their old numbers: **nothing merged here moved an island by accident** |

**Three small things from the real game:**

- **The stop of 1.9 s when the wind first rises.** The ground's form with running sand is drawn for the first three pictures a ground stands, behind the dark. Of the other words that come on in play, the wet houses, the storm, a squall, run-off, whales, legends, dark places and every mix of the clouds' lightning were readied so already, and the embers have no word. **Two are not:** the ship burnt through (rare, and it would undo the wet houses' turn), and the great fall's three, which are drawn only on its island: a recording made from this branch goes there.
- **Whoever asks to come along and sees the raft drift off, with nobody on it, says so,** each in their own way, looks after it for seven seconds, and goes. Bring it back and they come down again the same day.
- **The castle town's lanterns are only glass by day,** and come up over six seconds at dusk. Those inside the rooms are as they were.

**Where both sides wanted something else, in 641:**

- **When somebody asks of an evening.** The fourth build: not on an evening that is another's, and not twice. 641: only who is up. Now all three.
- **Where they sit.** On the raft the fourth build's places, out of everybody's eyes, and leaving one that is built on; on the ship 641's.
- **Who can paddle.** The fourth build had the paddling move for the late boat at home only, 641 for both villages. Now whichever needs it.

## Look here first, on the PC

**Before the build:** as for the fourth. Lay the scene and commit it, record the shaders' forms from this branch (`node tools/measure/play/forms-tour.mjs`; it goes to the great fall by itself), then `node tools/make/build.mjs --mountain --played`. Put everything in [`folder/`](folder/) beside `Boat.exe`, and make the three cities' files anew.

**The great fall's pictures,** nine of them, each with its frames: start file 10's switches with `-home-try` and a copy of `tools/measure/play/tour/great-fall.isle.txt`. They are `great-fall-shore`, `-gorge`, `-close`, `-behind`, `-old-fire`, `-rim`, `-above`, `-low-sun` and `-night`. A test holds the list to where the fall is, and says how to lay it anew.

**Walk these first, in this order:** the start itself, the great fall, the river's mouth.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 2 | 1 | Save at sea, close, start again; the same on foot in home's village | at once where one was, on a deck or on ground | one falls, or the boat sinks into the sand: likeliest between the dark and the deck |
| 3 | 10 | Land, up the left bank, behind the water, out on the other side. Read the frames in there | brown water in streams, rock with edges, a dry nook with an old fire | pink; far fewer frames behind the water, where it covers most of the picture |
| 1 | 10 | Hold a lit torch to the old sticks for eight seconds | they burn | nothing, or the village's fire goes out |
| 2 | 4 | Stand at the river's mouth for a few waves; then a boat in the river, and the river from under water | the surf runs over the river; no straight line | the river gone, or drawn over the boat: it is drawn in another order now |
| 2 | 9 | The ship off the near village: be asked, raise a hand, go aboard, watch | a canoe with two in it comes out, they climb up her side | somebody at two places at once, or an empty canoe |
| 2 | 1 | At home past midnight: watch the village's day turn over | nobody blinks out; the board and the stall whole | animals or people gone for a moment |
| 1 | 1 | The ship's stove and a hearth at home, by night and at noon | coals glow, fainter by day | white, or as bright as a lamp |
| 1 | 1 | "Sail to the nearest worn island" from 6 km to 1.5 km | no moment one can name when it changes | trees that vanish |
| 1 | 1 | Wait for the first wind on the beach; step away from a raft that is not made fast while somebody asks to come | no stop; they say she is off | a stop of two seconds; they leave without a word |
| 1 | 2 | The lanterns at noon and at dusk | glass, then light | white by day, or dark at night |
| 1 | 5 | The rock under the city above the clouds | its stone's colour | black |

**The stops,** against the fourth build: `node tools/measure/play/stops.mjs out/stops --before <the fourth's Boat.exe> --after <this one's>`. **What is held:** `node tools/measure/held.mjs`.

![The great fall in this branch, by the game's own shaders on the bench](great-fall.jpg)

*The test bench, not Unity.*

## Proved

With no Unity. **Pieces came in until 11:05, so each was tested as it came, and the wide runs were made in parts, on the code of their hour.**

| | |
|---|---|
| All 88 assemblies as Unity compiles them; the lint | compile; no errors, on the last code |
| The shaders a merge touched: river, ground, kit, broken cliffs | compile for both machines, and the far islands' too. Unity's older compiler took both river shaders; the ground's did not end in its eight minutes, the far islands' was not asked |
| Everything together, with the whole game's switches | 27 green, on the last code |
| Whole and green: sky 829, sea 312, sound 363, plants and sand 253, player 849, asks 296, kit 349, land 365, cities laid land first 365, and world, network, save, menu, faces, far, frame, dark, light, ship, Editor | about 4,500 |
| Persons 372, the save 104, a saved game's start 11, far shapes 60, on the last code; the castle in the world 27, just before it | green |
| The land | 1,017 green at first and four red, which were the list above: mended and green |
| The cities and near islands of twenty worlds, made the same to the bit | 40 of 40, and the plans of all twenty, on the last code |
| The islands | 1,282 green and none red in the wide run, of some 2,150; besides them every class a merge touches. `BrokenCliffsRaisedTests` never came to its end here: more than seven minutes |
| The island maker | 1,302 green and none red, of some 3,000 |
| The tools' tests | 341 green; one was red over two lines of `.gitignore`, mended |
| Places that hold a player, asked again: home, its village, the near village, the Valley Island, the great fall's whole island, seven cities on cliffs and cones | nobody but where it was known, and fewer: both cliff cities and one cone are off the list, two cones hold in fewer or smaller places. Asked before the last five merges |

**Red and left so:** `NoPlaceHolds` for world 5's cone: 2.3 and 0.6 m², each a slot about a metre wide between a wall and a house, 1.6 m deep. One was known. Over all the cones asked there are four such places where there were six, and the largest is 2.4 m² where it was 13.4.

**Let the PC run the islands, the island maker and the long tests whole before a release.**

## What is not right, worst first

1. **The great fall's way out on the far side ends at a wall** of 7 to 15 m. With its hills worn, world 1's gorge has only 52 m to the sea, and the climb has no room. One goes back the way one came; nobody is held. The cause is in `GreatFall.Along` and `Climb`. A shorter climb was tried and is no better.
2. **The great fall's island is a smooth green hill for up to a minute** after the start, before its cliffs come.
3. **In the giant's and the cliff city most houses are plain blocks,** the stilt city is roofs on posts, and four more kinds are the same by the switch's own words: `-city-houses-whole` is off in every start. No start leads there; whoever sails that far meets it.
4. **A fire lit behind the fall is each player's own:** the friend does not see it, and it is not saved. The page under the stone cannot be taken up.
5. Ten of 24 worlds have no great fall. There the row on the Debug page does nothing, and says so only in the log. World 1, which a new game gets, has one, 47 km from home.
6. The black cone keeps 66 steps too high for a street, one of them over a metre.
7. The slots in world 5's cone, above.
8. The canoe takes two to three and a half minutes to come out to the ship.
9. For some four seconds after everybody has slept or a game is loaded, two players may have another wind.
10. A form of the kit's shader for a ship burnt through may still stop the game once.
11. What the fourth build's list says and this one does not touch: [its write-up](../fourth-play-build/README.md).

## What comes next

- The PC: the recording of the shaders' forms, about three hours, and what is left of the table above.
- Room for the great fall's climb on the far side.
- Whether the seven kinds of city get their whole houses, and what that costs in frames.
- On the Mac two shaders took longer to make than their limit of 60 s: the broken cliffs' 77 s, the ground's about 71.
- 656 puts the rock without columns on top of this.
- The old fire told to the friend and kept in the save, as the village's is.
- The slots between walls and houses in the cone, filled or widened by the city's own planner.
- The user and a friend: the six questions in [`read me.txt`](folder/read%20me.txt).
