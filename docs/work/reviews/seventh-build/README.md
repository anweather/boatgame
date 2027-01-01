# The seventh play build, on one branch

Briefs 709 and 718, 31 December 2026 and 1 January 2027, branch `stack/play-full-speed-7`, on the sixth build with everything the PC mended in it. **No Unity was here: nobody has walked this build, and no frame was timed.** The pictures are drawn by the game's own shaders on the test bench.

**In short.** Everything you said yes to is in: fourteen branches, each a join of its own with its tests. 718 added the last four: **nobody held on volcanoes and by rivers, islands made faster, steps in the steep paths with a pass through broken ledges, and the island with the dam.** Each join is pushed, so a play build can be made from any of them.

![The plank walk from its boards](on-the-boards.jpg)
![The cliff city's great stair from its foot, each step now told apart](the-great-stair.jpg)
![The chalk city with its own houses](the-chalk-city.jpg)

Also: [the plank walk from the sea](the-plank-walk-from-the-sea.jpg), [the cliff city from its quay](the-cliff-city-from-its-quay.jpg). The last two and the stair were drawn before the heaps of blocks joined.

## What is new for the player

- **A dam and its lake.** One island a world, 45 to 80 km off. A wheel two can turn lets the lake down for the whole crew, and a drowned street comes up. The save keeps it.
- **Steps in steep paths,** set into the ground: timbers, logs, slabs or drift wood, by what lies there. At home, on the islands' paths and out of the great fall's gorge.
- **A pass through broken, mossy ledges** to a seat over the sea, on two islands in each of worlds 1 to 8. In world 1 they lie 30 and 65 km from home. No path leads to it.
- **A plank walk** along a sheer sea cliff, with a chain and a fog bell.
- **A cliff city on its hill,** and the chalk city's own houses.
- **Real blocks of stone** under every cliff, worn edges on loose rock, no hillside hanging by brooks or rivers.
- **Fewer places that hold you:** closed craters have a ledge out, and three places by rivers are open.
- **Calmer first minutes,** no stop every two seconds near birds, and fine rock near you before the far side of the island.

## The start files, a line each

| | Where it puts you |
|---|---|
| 1 The whole game | from the beginning on the small island, everything on; goes on where you stopped |
| 2 The castle town | aboard in the bay, in the morning |
| 3 The castle island | aboard before the red gate in the sea |
| 4 The Valley Island river | aboard before the river's mouth |
| 5 The city above the clouds | on the way up to it |
| 6 The city in the cave | at it, in the morning |
| 7 The city under the sea | at it, at noon |
| 8 The rocks at sea | aboard at home, late in the afternoon |
| 9 Two evenings at home | two players, aboard at home before dark |
| 10 The great fall | aboard before the shore its path starts from |
| 11 A great city | aboard in the cliff city's bay |
| 12 The plank walk | on the landing at the foot of its stair, at noon |
| **13 The dam and its lake** (new) | aboard off the beach below the wall, at noon |

Every one of them has every switch of the table below on.

## Never seen in Unity

All of it, so these first: **the dam** (its wheel in the hand, its water, two players at it), **the steps and the pass** (what a foot stands on, the new material), **the plank walk**, **the heaps** in motion, **the cliff city on its hill**, and the new order in which near rock comes in. No frame rate of this build is known.

## What is in

| | Branch | Switch |
|---|---|---|
| The island with the dam | `feature/the-dam-in-game` (702) | `-dam-isle`, in all start files |
| Steps of what lies there; the pass | `feature/steps-in-game` (704) | `-steps-of-what-lies`, `-ledges-pass`, in all start files |
| Nobody held: blocks that stone fell into, craters, river banks | `bugfix/nobody-held` (708, 716) | none |
| Islands made in about 12 plain sums for 15 | `bugfix/1827-islands-made-faster` | none |
| The first three minutes: one budget of 2 ms a picture for some twenty pieces that each had their own; four cores left to the picture | `perf/first-three-minutes` (696) | none |
| Loose rock with worn, chipped edges | `look/worn-cliff-edges` (697 by 711's "READY join") | none |
| The birds' look every two seconds (13 to 26 ms) asked beside the picture; the castle's animals and the sky's first look too | `perf/birds-and-the-first-stop` (710, whole) | none |
| Under every broken cliff a slope of real blocks, stone close by | `look/heaps-on-seven` (692, 712, whole) | **on for everybody**; `-not real-heaps` |
| No old hillside hangs before cliffs by a brook; the water runs down over the bare rock | `bugfix/brooks-over-cut-rock` (694) | none |
| The plank walk: 14 islands in eight worlds, with a stair, a chain and a fog bell | `feature/plank-walk-in-game` (703) | `-plank-walks`, in all start files |
| The cliff city on its hill: stair, terraces, yards, a trodden quay | `look/cliff-city-on-its-hill` (707) | `-city-on-its-hill`, in all start files |
| The chalk city's own houses; paved streets; the surf that was nowhere; no gale's spray on a fair day | `stack/play-full-speed-6-unity` to 583a81a0b | `-chalk-houses` on for everybody; `-paved-streets` in all start files |

**Not taken, for they had no yes:** the rest of 711. **719** (the cities that hold a player) is the PC's and was not ready; it joins without a clash.

## Where the pieces met

| What would have happened | Between | Now |
|---|---|---|
| Each player would have had a stop at the first sight of the boards: their shader stood on no list of what the PC records | the plank walk, the tour of the forms | the tour has a stop there |
| The joined test project for islands would not build | worn edges, the sixth's packed rock | mended; every test project was built once more |
| The castle town would have hung its joined blocks by the clock of its own, outside the one budget | 696, the sixth's joined blocks (691) | the blocks ask the one budget, what is behind you last |
| The brook's bed would not have been cut into the rock one stands on | 694, the sixth's faster columns of rock | cut in both |
| Two looks for the same birds, one undoing the other | 710, the PC's own mend | 710's; the PC's test passes on it |
| A walk tried without heaps might have been buried by them | plank walks, heaps | all 14 walked again with heaps on, and once more with steps and passes on |
| Blocks added late would have been left out of the new nearest-first order, or finer rock begun before they were there | 716, #1827 | they join before the second look counts as over |
| The ground dug under a step would have been filled again, for the seventh draws it in squares; by a brook it would have forgotten the brook | 704, the sixth's squares, 694 and 716 | one ground for all four |
| A first sight of a step or of the dam's bed would have stopped the picture: neither shader stood on the PC's list | 704, 702, the tour of the forms | both have a stop |
| The Debug page would have had the dam and the plank walk on one row | 702, 703 | the dam has row 176 |
| The dam would have been laid by a budget of its own, and worked out on all cores | 702, 696 | the one budget, the shared workers |
| The check for held players asked the islands with the pass as if it were not there: it was never given the pass's file | 704, the check | given; asked with it |

**The ground's shader has more forms again:** counted for its main pass, 120 in a play build where the sixth has 100, and the cliffs' 160 for 120. The recording on the PC takes longer.

**Save 56 and network 29,** each up by one, for the dam's lake. A sixth build cannot open a game saved here. The islands kept on a disk are made anew once.

**The kept prints of sixty islands** were taken anew once: worn edges changed what every rock is told, and, held part by part against the sixth build, nothing else. They are the same on the last code. Where this meets the Mac's round 36, make them again and do not merge them.

## Look here first, on the PC

Before the build, as for the sixth: lay the scene and commit it, record the forms from this branch (`node tools/measure/play/forms-tour.mjs`), then `node tools/make/build.mjs --mountain --played`, and put everything in [`folder/`](folder/) beside `Boat.exe`.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 5 | any | The first five minutes beside the sixth: `node tools/measure/play/first-minutes.mjs <the sixth> <this one>` | more frames in minutes 1 to 3, shorter stops | things come in too late: raise `BudgetMs` in `FrameShare` |
| 6 | 12 | **Never tried in Unity.** From the landing up the stair, along the boards, hand on the chain, ring the bell | one stands on every board; the chain slides along | one falls through, sticks on the stair, or the start puts one in the sea |
| 5 | 11 | The bay, the quay, up the great stair and past its top | steps one can tell apart, and a way up | frames at the quay: **59% more triangles in the shadows** |
| 4 | 4 | The valley's cliffs from 3 and 15 m | blocks of stone on gravel | fewer frames than the sixth's 133 to 154 |
| 8 | 13 | **Never tried in Unity.** Beach, stair, the wheel with one and with two, the street when it is dry | the lake falls for both alike, the street is dry after 7 minutes | the wheel does not take the hand; the water stands in the wall; one falls through the bed |
| 4 | 1 | Home's hill path, up and down | timbers one stands on, no edge in the ground beside them | a foot sinks or hangs; a hole beside a step |
| 5 | 1 | To the pass: in world 1 the jungle island 30 km off (537591808; no row of the Debug page goes there) | up between the walls to the seat, and frames | a fall through the ledges; fewer frames than beside them |
| 3 | 1 | "Sail in to the nearest great city" | flint, straw, pale paving | |
| 3 | 1 | "Sail to the nearest worn island", a brook to the sea | bare rock beside the water | a slab of earth in the air; water that stops |
| 2 | 10 | The river's mouth, standing still for a minute | no stop every two seconds | |

## The great stair, which the script did not get up

Asked with `noplaceholds stairs 1/cliff`: by steps of a foot alone, never a jump, one gets from the quay to the stair's top at 52 m and 606 m on along Fowlers' Way, and back. **That is so with the city on its hill and without.** So nothing built shuts the way, and the new walls do not either. Why the scripted walk stuck in the sixth I do not know; the walk itself was not run here.

## What is not right, worst first

1. **Nobody has seen this in Unity, and no frame was timed.** Likeliest to cost: the cliff city's shadows at the quay, the heaps in the valley (8% more triangles, but about half the sums a dot close by), and the pass (100,600 triangles within 34 m).
2. **Great cities can still hold a player,** the worst in world 4's cone city: a pit of 363 m², 3.6 m deep, at (228, 10, -505). Places in five more cities are in [716's list](../islands-asked/nobody-held/README.md). 719, on the PC, is mending them: **take it in before this build goes to players.**
3. **The dam:** the small boat on its lake cannot be rowed, one patch of turf pokes through the road at the landing, and the flooded stream's foam looks like camouflage.
4. **The pass's rock is coarse close by,** from the hill below it reads as a rubble wall, and no path leads there. In world 1 the nearest is 30 km from home and no row of the Debug page goes to it.
5. People who walk a path with steps ask the old ground: a foot can be some centimetres in or over a step. The village's way over the beach gets a flight of logs beside the canoes.
6. 549 islands are still not asked whether they hold anybody, or not since rivers count (716).
7. **The log still fills with one warning,** some 270 MB an hour (first on the PC's list for this build). I read the code and did not touch it: whether the likely cure works shows only in Unity.
8. The stop of 2.8 s on arriving at the cliff city, the brown strip at the great fall's gorge mouth and the first ten seconds at home are as the PC found them.
9. **A swimmer can be lifted through a thin wall.** That is how one gets into the honey seller's closed house in world 5's stilt city and cannot get out; its steps were never missing. Hauling oneself out reaches 0.6 m ahead and does not ask whether a wall stands between (`SailorTown.HaulsOutOfTheWater`). I left it: a wrong mend could keep people in the water, and only Unity can try it.
10. A slot of 0.5 m² in the chalk city (-1.4, -393.6) holds a player, behind a retaining wall where the ground falls away from its back. It is older than the city's houses. **The sixth's slot by the cliff city's quay is gone:** the heaps lie in it. But 21 m of the cliff city's shore (594.6, 150.3) now has no way out of the water nearer than 40 m.
11. The cliff city's road is still straight, and a tall pale wall left of the stair ends in the air.
12. The gravel under the cliffs is a flat picture, and the blocks are simple boxes.
13. By brooks the turf at the cliffs' edge is bare, and a brook's fall looks like paper. Three squares of hillside still hang.
14. In world 1's plank walk the lowest steps go through a dark slot between two blocks.
15. What the [sixth build's list](../sixth-build/README.md) says and this one does not touch.

## Proved

With no Unity, on the last code but where it says otherwise.

| | |
|---|---|
| All 90 assemblies as Unity compiles them, all 111 shaders for Windows and Mac; the lint | compile; no errors. Not asked: Unity's older compiler |
| The prints of twenty worlds, without the new switches | 60 of 60 |
| Everything together, with the start files' switches | 29 green |
| **Nobody held** on the dam's island, home in worlds 1 and 2 (the hill path with its steps), and the four islands with the pass in worlds 1 and 2 | 0 places, no spot over nothing, no shore without a way out |
| The player's body up the pass and back, on both islands of worlds 1 and 2 | 4 of 4 |
| The great fall's path there and back, mud and slabs, worlds 1, 2 and 8 | 6 of 6 |
| The plank walks with every switch of the start files on | 14 of 14 hold |
| The cliff city on its hill, worlds 1 and 8; no bank hangs by brooks; volcano 1/538116115 | green |
| Land 390, land's plans 1,221, paths 74, player 856, life 200, look 265, sound 368, save 104 and 56, network 46, boats 621, crossing 367, the castles, the dam 34 and the rest | green |
| Sea | 334 of 335 green; the one is a limit of time, and passes alone |
| Sky | one red, older than these joins: the plank walk's gusts come on top of a wind that already has gusts in it (`PlankWalkStep.GustAt`). The boards may be harder in a storm than meant; I left it |
| The tools' tests | 1,393 green; four red ones mended; two are left and were red before: a check takes the word `Skin` in the rock's code for the boats' patches and wants 22 projects to compile them |
| Before the very last code | the prints, the great fall, the plank walks, the cliff city and brooks ran before the steps' sums moved into a file of their own, word for word; the volcano ran on 716's join alone |
| Not run | the whole of the islands' own set and of the island maker's (only what these joins touch), two machines against each other beyond "everything together" |

**What an island costs to make,** once each, in plain sums (`island-sums`), before these joins and now. None grew by a tenth.

| | Before | Now |
|---|---|---|
| The test's jungle island | 14.1 | 13.9 |
| Home | 41.9 | 44.8 |
| Pines | 18.2 | 18.5 |
| Valley Island | 8.6 | 8.6 |
| The castle's island | 4.1 | 4.1 |
| The jungle island with a pass and 250 pieces of steps | 47.2 | 47.5 |
| The dam's island, new | | 30.7, some 12.6 s of one core |

This machine has four cores and counts higher than the PC in #1827's table. Finding which islands have the pass takes 5 to 9 s once a world, beside the game, and is not in the table.

## What comes next

- The PC: 719 into this branch once it is ready, then the table above, then the warning in the log.
- The 549 islands not asked yet, on the PC over a night.
- The haul out of the water: one line of sight at head height before it lifts, tried in Unity at a quay with a rail and at the stilt houses.
- A trail from the landing to the pass, and people's feet on the steps.
- The user and a friend: the wheel at the dam, one on each side of it; the plank walk, one at the bell and one in the boat.
