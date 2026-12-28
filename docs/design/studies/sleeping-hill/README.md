# A new kind of island: the sleeping hill

READY, sixth round (brief 407, 24 December 2026). A table of pale limestone a kilometre high that steps down toward a prow, with one tower alone before it, a green skirt of scree under two walls of layered rock with a wood on the ledge between, caves inside, and a cloth of cloud that tells of wind. The city in the cave lies inside the greatest one. Behind `-sleeping-hill`, off.
**Never seen in Unity.** It compiles as Unity would (68 assemblies), and every picture is a bench's: the game's own sea, sky and air, a stand-in for the ground and the plants, and on the walls the cliffs' own shader from `look/1660-every-cliff-in-flows`, borrowed in a scratch copy.
How to raise it, what to look at first, what can go wrong: [`unity/docs/sleeping-hill.md`](../../../../unity/docs/sleeping-hill.md).

![The greatest from 25, 8 and 2 km and 300 m, morning, noon and grey](great.jpg)

## 1. The kind

| | Great | Middle | Small |
|---|---|---|---|
| Across | 5.1 by 4 km | 3.2 by 3.4 km | 2.2 by 2.4 km |
| High | **1,058 m** | 535 m | 363 m |
| The top falls toward the prow, in two steps | 240 m | 125 m | 85 m |
| The tower before it | 490 m | 260 m | 180 m |
| Land | 14 km² | 7.3 km² | 3.6 km² |
| Holes, valleys that end in one, springs | 28, 4, 4 | 13, 3, 3 | 1, 1, 1 |
| Inside | the city | a cave, nobody | a cave, nobody |

Seeds 1, 2 and 3 give other numbers by some tenths. The rock is limestone, laid flat in thick beds. Rain takes the lime away in the cracks, so the inside is hollow and the top has a tarn but no brook: what
sinks into the holes comes out at the foot. A green skirt with fans of scree climbs some 330 m
inland to the first wall, about 240 m high; over it a wooded ledge, and then the second wall, about 330. Gorges cut the rim, one corner has fallen, fans of scree lie at the foot, and water falls out of the upper wall. The top is flat, over 3 km² of it, and two dry valleys cut right through it, so they show as notches against the sky. The city's cape is a green forefoot under the south wall.

**Its outline from eight sides,** black on white, as from 25 km:

![The outline from eight bearings](outlines.png)

| From the | N | NE | E | SE | S | SW | W | NW |
|---|---|---|---|---|---|---|---|---|
| Wide, km | 5.1 | 4.3 | 4.0 | 4.8 | 5.2 | 4.5 | 4.1 | 4.8 |
| Steepest from the shore | 61° | 54° | 59° | 58° | 39° | 55° | 45° | 56° |

The first round had 15 degrees, the Tetons have 18. From the south one looks over the city's cape, from the west along the prow. The home island lies to the east-south-east.
North and south are told by the tower's side, east by the notch and the long foot on the left, west by the same turned round. North-east and south-west are the least sure.

![The middle and the small one](others.jpg)

## 2. The cavern, to the metre

![From the south-west, the bar of the cove, the sea cave; the water gate, down the hole, the cloth as it was first drawn](places.jpg)

| What the city's and the ways' own files want | Here |
|---|---|
| Rock over the hall, 300 m across | 50 m at the thinnest |
| Rock over both ways | 15 m at the thinnest, but where they open |
| The hole at 150 m, facing the noon sun | on a ledge at 150.4 m; the sun's way to it is free for the whole of the Light |
| The sea cave's water, the lake, the water gate | all at the sea's own height; a boat comes to the cave and to the gate |
| **The river's cove, 4 m over the sea** | **does not fit.** See the first question |

## 3. As the game needs it

- **A hole in a ground that has one height a spot:** whole squares of its grid are left out round each opening and finer ground is laid in them, cut where the cave's air is. One walks on what one sees.
- **Inside nothing of the island or the sea is drawn,** outside nothing of the city but by the hole and the gate. The rule is tested at a dozen places; the change itself nobody has seen.
- **What it costs** (.NET, four cores; Unity is slower, how much is not known):

| | Great | Middle | Small |
|---|---|---|---|
| To make, off the main thread | 8 to 11 s | 4 s | 2 s |
| Memory held | 280 MB | 60 MB | 14 MB |
| Near ground, all of it, triangles | 1.9 million | 1.6 million | 0.9 million |
| Far ground | 119,000 | 100,000 | 56,000 |

- Finding the three places takes 2.2 s before the scene loads, only with the switch.

## 4. Where it stands

World 1: the city's hill 84.0 km from home to the west-north-west, the middle one 58 km, the small one 47 km. **Each is one line** in `SleepingHillPlace.All`, a bearing and a distance; the rule finds free water next to it.
A near place, 42 km, is tried by the same tests on worlds 1 to 6. The city's hill always keeps to one latitude, 31 km north of home, or the noon sun misses the market. So its distance is free and its bearing follows.

## 5. The signs

**The table lays its cloth** (`Sky/TableCloth.cs`, with tests). Cloud lies on the top and pours over the rim away from the wind to come, two to three hours of the world's clock before a hard wind (strength 3 and more). It reads the weather the seed already holds, at the hill itself; it makes none.

| Worlds 1 to 4, 40 days each | |
|---|---|
| Laid | 38 times |
| Hard winds, and how many it told | 37, all |
| Warning on the mean | 2.8 to 3.0 hours; half an hour and an hour after two short lulls |

![The cloth from 3 km on the lee side, and from the cove](cloth.jpg)

It is laid in dry air too, or the sign would fail who has learnt it. It is drawn in the game with `-sleeping-hill` (`HillClothShown.cs`), from 60 km on, by the peaks' own cloud with a branch for a table, over the hill's own heights: over the whole top and every step of it, down the lee wall not quite half way.
**Not measured:** what it costs a frame; it reads the heights up to ten times a sample, so it is dearer than the peaks' caps. A weather held by the command line shows none.

Rules with tests, in `HillSigns`: cold air runs out of the lowest mouth on a hot day; mist there when it is damp; bats leave a hole as the swallows go in; a spring swells an hour and a half after rain on top.
**Of those only the thread of smoke is drawn in the game.** Falls, gulls, the stream and the boulders are on the bench alone.

## 6. What strangers said

Programs that were told nothing, six pictures each; no person has looked.

| Round | Three words | Known again from afar | How big, from 25 to 2 km | Looks further at |
|---|---|---|---|---|
| 1, a hill of 550 m | green, quiet, hollow | no | a fifth to a half of the truth | the sea cave |
| 2, with a head and a saddle | green, quiet, hollow | "barely" | a tenth to a quarter | the sea cave |
| 3, the mountain | walled, massive, secretive | "yes, by the flat top and stepped sides" | an eighth; near by "now a mountain" | the sea cave |
| 4, walls near the shore | sheer, tiered, secretive | not asked | see below | the sea cave |
| **5, a prow, a tower, rock** | **sheer, layered (banded), fortress** | **yes, both: "the lone stack beside the flat, stepped block", even from 25 km** | see below | the beach with the stream, the dark cleft behind it |
| **6, the third round's body with all that** | **sheer, walled, lonely** | **yes: "the lone stack, the flat top, two cliff bands split by a green ledge"** | see below | **the way up: the clefts, the green ledge** |

The fourth round was drawn in the open sea's usual damp air, with trees and gulls at their true size and layers of rock 4 m thick. Four strangers, two of them after the ledges were made uneven, guessed the height of 1,088 m:

| From | 25 km | 8 km | 2 km | 300 m | off the cape |
|---|---|---|---|---|---|
| They came from afar | 120, 120 | 150, 130 | 160, 130 | 250, 250 | 270, 260 |
| They began close by | 400, 400 | 400, 400 | 350, 400 | 350, 350 | 400, 450 |

| Fifth round, from afar | 120 | 110 | 130 | 200 | 220 |
| Fifth round, from close by | 350 | 350 | 350 | 300 | 350 |
| **Sixth round, from afar** | 150 | 160 | 180 | 350 | 350 |

**The goal of 800 m or more was never reached, and is given up** (the curator's word: steeper is not higher). With the third round's body back, whoever comes from afar guesses more than the two rounds before, and wants to get up there.

- **Trees do nearly all the work,** and only from 300 m: "this is where it suddenly got big". They count them, at 6 to 8 m each. From 2 km the woods read as bushes.
- **All seven call it a cliff or a table island and not a mountain:** "a mountain's size but not its shape", no peak, no slopes. A flat top is what was asked for. If the word matters, it wants a peak on the table or a broken rim, and that is a decision.
- **The rock's level bands still read as cloth** from 300 m: the bench paints the layers on smooth ground. In the game `BrokenCliffs` cuts them.
- **The cloth of cloud looked like fur or wool on the rock** to three of them. It has been made anew since, softer and over the whole top, and shown to nobody. They guess wind; none guesses that it is still to come. That is for a crew to learn.
- One could partly tell the side one came from, by the tower and the green foot.
- What tells height from afar is still missing: surf at the foot, something known beside it, cloud across it, haze that lies low (#1745, #1746).

## What the user decides

1. **The raft goes into the cove over the bar of shingle, hauled by hand** (the curator's word). A worn groove shows where others did it. The bar's slope is right for it; that the game's hauling works there nobody has tried.
2. **May the city's hill stand only at that latitude?** *Yes: the Light is worth more than the last word on its place.*
3. **Should the two others' caves be raised?** *Yes, after the first: they are planned and tested from the sea to a hole in the turf, but closed today.*

## What is weak

- The other two hills' caves are plans. Nothing of them is raised, and no opening is cut.
- Nothing grows on it in the game yet but what grows on every island's beach; the wood and the gulls in the pictures are the bench's.
- **The rock in layers is in the pictures and not on this branch:** at 13:00 `look/1660-every-cliff-in-flows` (d9bf9d9f3) still said NOT READY YET, and the word was to merge it when it is. Tried in a copy, it clashes in 27 files, mostly lists that both grew; settled, all 68 assemblies compile.
  Two things it needs then: the hills' ground is a `GroundWhenAsked`, which `CliffsAnswered` must see through, or their walls stay smooth; and a page of their own, sandstone's numbers in pale stone. **With that the greatest one takes 104 s to make, not 8, and holds 810 MB, not 280;** the middle one 36 s and 167 MB, the small one 19 s and 70 MB. It is made off the main thread, but whether that is too dear is the curator's to say.
- The trees of `look/1745-true-to-size`, low and leaning on the rim, are not taken: it says "ready to judge" and is still being changed.
- The walls stand on a grid of 6 m, so each is about seven steps wide. From below look for that first.
- The dark bean on the sea in the third round's last picture is a cloud's shade, not this work: with other weather it lies elsewhere and in other shapes, and nothing of the hill lies there.
- The cave's mouth is wider and one side has fallen in (`HollowWays.FallenSide`), so whoever plays `-hollow-ways` without the hill has it too.
- The city's green forefoot looks like a mound pushed against the wall. The cave needs its low roof there.
- A few thin spikes stand on the walls and rims, most in the small hill's lower wall: the grid is too coarse for the smallest edges there.
- The lamps seen through the hole are plain sparks here; the town's own light is laid in the game.
- The project's own lint still counts nine errors. All nine are there on a bare merge of the two city branches; none names a file of this work, though one share it holds (how much of the land's code runs in a browser) fell by a further 0.3 through one new file.
