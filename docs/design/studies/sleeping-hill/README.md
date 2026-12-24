# A new kind of island: the sleeping hill

READY, fourth round (brief 407, 24 December 2026). A table of pale limestone a kilometre high, its walls now near the shore all round, with caves in it. **The goal of the last note, strangers who say 800 m or more, is not reached:** they say 250 to 450 from close by, 120 to 400 from afar (part 6). The city in the cave lies inside the greatest one. Behind `-sleeping-hill`, off.
**Never seen in Unity.** It compiles as Unity would (68 assemblies), and every picture is a bench's: the game's own sea, sky and air, a stand-in for the ground's shading and the plants.
How to raise it, what to look at first, what can go wrong: [`unity/docs/sleeping-hill.md`](../../../../unity/docs/sleeping-hill.md).

![The greatest from 25, 8 and 2 km and 300 m, morning, noon and grey](great.jpg)

## 1. The kind

| | Great | Middle | Small |
|---|---|---|---|
| Across | 5.1 by 4 km | 3.2 by 3.4 km | 2.2 by 2.4 km |
| High | **1,088 m** | 550 m | 375 m |
| Land | 14 km² | 7.3 km² | 3.6 km² |
| Holes, valleys that end in one, springs | 42, 4, 4 | 21, 3, 3 | 10, 2, 2 |
| Inside | the city | a cave, nobody | a cave, nobody |

Seeds 1, 2 and 3 give other numbers by some tenths. The rock is limestone, laid flat in thick beds. Rain takes the lime away in the cracks, so the inside is hollow and the top has a tarn but no brook: what
sinks into the holes comes out at the foot. The first wall begins some 160 m from the shore. Where it is stepped, three stand over each other,
200 to 300 m each, with wooded ledges between; elsewhere the ledges run out and two walls become one of over 500 m. From shore to rim is about 500 m, so the top stands some 60 degrees up; the first round had 15. Gorges cut the rim, one corner has fallen, fans of scree lie at the foot, and water falls out of the upper wall. The top is flat, over 4 km² of it. The city's cape is a green forefoot under the south wall.

![The middle and the small one](others.jpg)

## 2. The cavern, to the metre

![From the south-west, the bar of the cove, the sea cave; the water gate, down the hole, the tarn on top](places.jpg)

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
| To make, off the main thread | 8 to 10 s | 4 s | 2 s |
| Memory held | 280 MB | 60 MB | 14 MB |
| Near ground, all of it, triangles | 1.9 million | 1.6 million | 0.9 million |
| Far ground | 119,000 | 100,000 | 56,000 |

- Finding the three places takes 2.2 s before the scene loads, only with the switch.

## 4. Where it stands

World 1: the city's hill 84.0 km from home to the west-north-west, the middle one 58 km, the small one 47 km. **Each is one line** in `SleepingHillPlace.All`, a bearing and a distance; the rule finds free water next to it.
A near place, 42 km, is tried by the same tests on worlds 1 to 6. The city's hill always keeps to one latitude, 31 km north of home, or the noon sun misses the market. So its distance is free and its bearing follows.

## 5. The signs

Rules with tests, in `HillSigns`: cold air runs out of the lowest mouth on a hot day and is drawn in on a cold one; mist there when it is hot and damp; bats leave a hole as the swallows go in; a spring swells an hour and a half after rain on top.
**Only the thread of smoke is drawn,** from the hole on the forefoot and now as high as the table. The falls are drawn on the bench alone. A cloth of cloud over the rim, the birds, the cold air and the springs' water wait for a builder.

## 6. What strangers said

Programs that were told nothing, six pictures each; no person has looked.

| Round | Three words | Known again from afar | How big, from 25 to 2 km | Looks further at |
|---|---|---|---|---|
| 1, a hill of 550 m | green, quiet, hollow | no | a fifth to a half of the truth | the sea cave |
| 2, with a head and a saddle | green, quiet, hollow | "barely" | a tenth to a quarter | the sea cave |
| 3, the mountain | walled, massive, secretive | "yes, by the flat top and stepped sides" | an eighth; near by "now a mountain" | the sea cave |
| **4, walls near the shore** | **sheer, tiered, secretive** | not asked | see below | the sea cave; the low point in the south-east |

The fourth round was drawn in the open sea's usual damp air, with trees and gulls at their true size and layers of rock 4 m thick. Four strangers, two of them after the ledges were made uneven, guessed the height of 1,088 m:

| From | 25 km | 8 km | 2 km | 300 m | off the cape |
|---|---|---|---|---|---|
| They came from afar | 120, 120 | 150, 130 | 160, 130 | 250, 250 | 270, 260 |
| They began close by | 400, 400 | 400, 400 | 350, 400 | 350, 350 | 400, 450 |

- **Trees do nearly all the work,** and only from 300 m: "this is where it suddenly got big". They count them, at 6 to 8 m each. From 2 km the woods read as bushes.
- **All four call it a cliff or a table island and not a mountain:** "a mountain's size but not its shape", no peak, no slopes. A flat top is what was asked for. If the word matters, it wants a peak on the table or a broken rim, and that is a decision.
- **The bench's rock looks like corduroy or stacked paper,** with no cracks and no fallen blocks. That is the stand-in's fault and not the game's; the real rock in layers is the next thing to try.
- What tells height from afar is still missing: surf at the foot, something known beside it, cloud across it, haze that lies low (#1745, #1746).

## What the user decides

1. **The raft goes into the cove over the bar of shingle, hauled by hand** (the curator's word). A worn groove shows where others did it. The bar's slope is right for it; that the game's hauling works there nobody has tried.
2. **May the city's hill stand only at that latitude?** *Yes: the Light is worth more than the last word on its place.*
3. **Should the two others' caves be raised?** *Yes, after the first: they are planned and tested from the sea to a hole in the turf, but closed today.*

## What is weak

- The other two hills' caves are plans. Nothing of them is raised, and no opening is cut.
- Nothing grows on it in the game yet but what grows on every island's beach; the wood and the gulls in the pictures are the bench's.
- The cliffs are smooth from close by. The branch with rock in layers (`look/1660-every-cliff-in-flows`) is **not merged**: it and the city's branches have both rewritten the same rock shader, and today they clash in 17 places. It is what these walls need most. Once it is in `develop`, `-cliffs-in-layers` should reach them.
- The walls stand on a grid of 6 m, so each is six or seven steps wide. From below look for that first.
- The city's green forefoot looks like a mound pushed against the wall. The cave needs its low roof there.
- The lamps seen through the hole are plain sparks here; the town's own light is laid in the game.
- The project's own lint still counts nine errors. All nine are there on a bare merge of the two city branches; none names a file of this work, though one share it holds (how much of the land's code runs in a browser) fell by a further 0.3 through one new file.
