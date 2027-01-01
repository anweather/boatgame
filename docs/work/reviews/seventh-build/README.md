# The seventh play build, on one branch

Brief 709, 31 December 2026 and the night after, branch `stack/play-full-speed-7`, on the sixth build with everything the PC mended in it until 18:30. **No Unity was here: nobody has walked this build, and no frame was timed.** The pictures are drawn by the game's own shaders on the test bench.

**In short.** Ten branches are in, each a merge of its own with its tests. New to see: a plank walk along a sea cliff, a cliff city that stands on its hill, real blocks under every cliff, worn edges on loose rock, and no more old hillside hanging beside brooks. New to feel: calmer first minutes, and no stop every two seconds from the birds. **Not in, though you said yes: the steps of what lies there (704) and the island with the dam (702).** They came with an hour left and meet this build in twelve and six files.

![The plank walk from its boards](on-the-boards.jpg)
![The cliff city's great stair from its foot, each step now told apart](the-great-stair.jpg)
![The chalk city with its own houses](the-chalk-city.jpg)

Also: [the plank walk from the sea](the-plank-walk-from-the-sea.jpg), [the cliff city from its quay](the-cliff-city-from-its-quay.jpg). The last two and the stair were drawn before the heaps of blocks joined.

## What is in

| | Branch | Switch |
|---|---|---|
| The first three minutes: one budget of 2 ms a picture for some twenty pieces that each had their own; four cores left to the picture | `perf/first-three-minutes` (696) | none |
| Loose rock with worn, chipped edges | `look/worn-cliff-edges` (697 by 711's "READY join") | none |
| The birds' look every two seconds (13 to 26 ms) asked beside the picture; the castle's animals and the sky's first look too | `perf/birds-and-the-first-stop` (710, whole) | none |
| Under every broken cliff a slope of real blocks, stone close by | `look/heaps-on-seven` (692, 712, whole) | **on for everybody**; `-not real-heaps` |
| No old hillside hangs before cliffs by a brook; the water runs down over the bare rock | `bugfix/brooks-over-cut-rock` (694) | none |
| The plank walk: 14 islands in eight worlds, with a stair, a chain and a fog bell | `feature/plank-walk-in-game` (703) | `-plank-walks`, in all start files |
| The cliff city on its hill: stair, terraces, yards, a trodden quay | `look/cliff-city-on-its-hill` (707) | `-city-on-its-hill`, in all start files |
| The chalk city's own houses; paved streets; the surf that was nowhere; no gale's spray on a fair day | `stack/play-full-speed-6-unity` to 583a81a0b | `-chalk-houses` on for everybody; `-paved-streets` in all start files |

**New here:** start 12, *The plank walk*. **Mended on your word:** each tread of the great stair has a dark line under its edge. At the quay that costs six draws: 410, where the city without its hill has 412.

**Not taken:** `feature/steps-in-game` (704), `feature/the-dam-in-game` (702), and what had no yes yet: `bugfix/shafts-let-out` (708), the rest of 711.

## Where the pieces met

| What would have happened | Between | Now |
|---|---|---|
| Each player would have had a stop at the first sight of the boards: their shader stood on no list of what the PC records | the plank walk, the tour of the forms | the tour has a stop there |
| The joined test project for islands would not build | worn edges, the sixth's packed rock | mended; every test project was built once more |
| The castle town would have hung its joined blocks by the clock of its own, outside the one budget | 696, the sixth's joined blocks (691) | the blocks ask the one budget, what is behind you last |
| The brook's bed would not have been cut into the rock one stands on | 694, the sixth's faster columns of rock | cut in both |
| Two looks for the same birds, one undoing the other | 710, the PC's own mend | 710's; the PC's test passes on it |
| A walk tried without heaps might have been buried by them | plank walks, heaps | all 14 walked again with heaps on |

**The ground's shader has more forms again:** counted for its main pass, 120 in a play build where the sixth has 100, and the cliffs' 160 for 120. The recording on the PC takes longer.

**Save 55 and network 28, as before.** The islands kept on a disk are made anew once.

**The kept prints of sixty islands** were taken anew once: worn edges changed what every rock is told, and, held part by part against the sixth build, nothing else. They are the same on the last code. Where this meets the Mac's round 36, make them again and do not merge them.

## Look here first, on the PC

Before the build, as for the sixth: lay the scene and commit it, record the forms from this branch (`node tools/measure/play/forms-tour.mjs`), then `node tools/make/build.mjs --mountain --played`, and put everything in [`folder/`](folder/) beside `Boat.exe`.

| Min | Start | Do | Right | Wrong |
|---|---|---|---|---|
| 5 | any | The first five minutes beside the sixth: `node tools/measure/play/first-minutes.mjs <the sixth> <this one>` | more frames in minutes 1 to 3, shorter stops | things come in too late: raise `BudgetMs` in `FrameShare` |
| 6 | 12 | **Never tried in Unity.** From the landing up the stair, along the boards, hand on the chain, ring the bell | one stands on every board; the chain slides along | one falls through, sticks on the stair, or the start puts one in the sea |
| 5 | 11 | The bay, the quay, up the great stair and past its top | steps one can tell apart, and a way up | frames at the quay: **59% more triangles in the shadows** |
| 4 | 4 | The valley's cliffs from 3 and 15 m | blocks of stone on gravel | fewer frames than the sixth's 133 to 154 |
| 3 | 1 | "Sail in to the nearest great city" | flint, straw, pale paving | |
| 3 | 1 | "Sail to the nearest worn island", a brook to the sea | bare rock beside the water | a slab of earth in the air; water that stops |
| 2 | 10 | The river's mouth, standing still for a minute | no stop every two seconds | |

## The great stair, which the script did not get up

Asked with `noplaceholds stairs 1/cliff`: by steps of a foot alone, never a jump, one gets from the quay to the stair's top at 52 m and 606 m on along Fowlers' Way, and back. **That is so with the city on its hill and without.** So nothing built shuts the way, and the new walls do not either. Why the scripted walk stuck in the sixth I do not know; the walk itself was not run here.

## What is not right, worst first

1. **Nobody has seen this in Unity, and no frame was timed.** Likeliest to cost: the cliff city's shadows at the quay, and the heaps in the valley (8% more triangles, but about half the sums a dot close by).
2. **The log still fills with one warning,** some 270 MB an hour (first on the PC's list for this build). I read the code and did not touch it: whether the likely cure works shows only in Unity.
3. The stop of 2.8 s on arriving at the cliff city, the brown strip at the great fall's gorge mouth and the first ten seconds at home are as the PC found them.
4. **A swimmer can be lifted through a thin wall.** That is how one gets into the honey seller's closed house in world 5's stilt city and cannot get out; its steps were never missing. Hauling oneself out reaches 0.6 m ahead and does not ask whether a wall stands between (`SailorTown.HaulsOutOfTheWater`). I left it: a wrong mend could keep people in the water, and only Unity can try it.
5. A slot of 0.5 m² in the chalk city (-1.4, -393.6) holds a player, behind a retaining wall where the ground falls away from its back. It is older than the city's houses. **The sixth's slot by the cliff city's quay is gone:** the heaps lie in it. But 21 m of the cliff city's shore (594.6, 150.3) now has no way out of the water nearer than 40 m.
6. The cliff city's road is still straight, and a tall pale wall left of the stair ends in the air.
7. The gravel under the cliffs is a flat picture, and the blocks are simple boxes.
8. By brooks the turf at the cliffs' edge is bare, and a brook's fall looks like paper. Three squares of hillside still hang.
9. In world 1's plank walk the lowest steps go through a dark slot between two blocks.
10. What the [sixth build's list](../sixth-build/README.md) says and this one does not touch.

## Proved

With no Unity. "Last code" is this branch as it stands.

| | |
|---|---|
| All 88 assemblies as Unity compiles them; the lint | compile; no errors, last code |
| Ground, cliffs, rivers and the plank walk's shader for Windows and Mac | compile. Not asked: Unity's older compiler |
| Everything together, with the start files' switches | 29 green, last code |
| The prints of twenty worlds | 60 of 60, last code |
| The great fall's path walked; the cliff city on its hill holding nobody, worlds 1 and 8 | 5 green, last code |
| The plank walks on all 14 islands, brooks' banks, heaps, cliff city rock | green with the heaps on |
| Places that hold a player, last code, world 1 | home none, the Valley Island none, the cliff city none, the chalk city one. World 5's stilt city one. The brief's three brook islands none, asked before the heaps were on |
| The island maker, its long tests too | 2,295 green, before the last three branches |
| All of the land's plans | 1,202 green and three red for one cause, mended: a print that counted what a rock tells its shader |
| Land 385, life 200, kit 352, player 855, look 265, sound 367, save 104, crossing 367, castles, network, far, menu, faces and the rest | green, before the last three branches; one of look was red and is mended |
| The tools' tests | 947 green and none red, then cut off by its time: some 700 were not run |
| Not run | the sky's and the sea's own sets, two machines against each other beyond what "everything together" does |

## What comes next

- A worker for 704, then 702, in that order: 704 moves the paths of home, so its prints come anew.
- The PC: the table above, then the warning in the log.
- The haul out of the water: one line of sight at head height before it lifts, tried in Unity at a quay with a rail and at the stilt houses.
- The user and a friend: the plank walk, one at the bell and one in the boat.
