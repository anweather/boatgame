# The cliff city's own rock, third round (681)

Behind `-city-rock`, still **off** by default; it needs `-broken-cliffs -cliffs-in-layers`, which everybody has. 2026-12-31. Branch `look/cliff-city-rock-third`, from 670's.
**Drawn by the ashore bench with the game's own shaders. Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

![](full-wall-15-m-now.jpg)
![](full-headland-60-m-now.jpg)
![](1-noon.jpg)
![](2-low-sun.jpg)

## In short

- **The saw teeth and torn triangles are gone** from the hollows. Counted on 60 pieces of world 1's cliff: 5,880 torn points before, 136 now.
- **Each streak is its own**, and the wall reads as wet limestone. All six strangers took it over the last round at 15 m and 60 m, at noon and in low sun, 24 of 24.
- **The wall's foot is better painted, but it is now the weakest part:** large smooth slabs with little loose stone among them.
- **Thin points against the sky are fewer, not none.**
- Ways and houses are as they were. It costs no more to draw, and the island takes 1 to 2 s longer to make.

## What was asked

| | asked | now |
|---|---|---|
| 1 | no saw teeth under the roofs, no torn triangles, in all hollows | 136 left of 5,880. Two small bright shards still hang in the cave's roof at 15 m |
| 2 | the heap in the wall's paint and fineness, corners blunted, half sunk | paint and corners yes. The stones are sunk, but too few are left to see |
| 3 | streaks each their own, darkest at the lip, a paler dried rim, some rust and chalk, following the relief | yes. In low sun some still have hard edges |
| 4 | no thin point seen against the sky in worlds 1 and 4 | **not reached by the count**, see below |
| 5 | the pressed plants stood up or out | out, on the whole island |
| | plan, ways, doors | the walk of forty cities: 130 steps, 1 over a metre, 12 gaps, 26 humps, as before. No way moved and no house has rock in it, in worlds 1, 4 and 8 |
| | sums and triangles as they are | level or lower, but for 0.7% more sums at 15 m |
| | three strangers, two rounds | done, with new ones each time |

### Thin points

A point counts if it stands over 9 m above what is 6 m away on three sides. New this round: is it also seen against the sky from somewhere below?

| world | all: before, now | against the sky: before, now |
|---|---|---|
| 1 | 31, **20** | 9, **6** |
| 4 | 38, **33** | 13, **10** |
| 8 | 32, **23** | 16, **15** |

I looked at four of the places in world 1 and four in world 4. None is a standing pillar: they are the corners of long edges, a lumpy crest (world 4, at -146, -418) and broken ground on a top. The other eight in those two worlds, and all of world 8, I did not look at.

## What was behind it

- **Teeth:** a hollow's roof was a level step, and the rock's grid showed where it ended. The roof now slopes up into the rock, and points that stand out alone are drawn back (`BrokenSkinBlunt`).
- **The small dark chips that seemed to float at 3 m**, which the last round could not explain: loose stones of the ground's paths and banks, left hanging where rock had replaced that ground. Gone.
- **The pressed plants** were one kind of creeper made for steep banks (`BankMoss`).

## What the strangers said

Agents who knew nothing, not people. Eight unmarked pairs, last round and this one, in mixed order.

| | first look | second look |
|---|---|---|
| 15 m and 60 m, noon and low sun | new, 12 of 12 | new, 12 of 12 |
| the gallery | new, 2 of 3 | new, 3 of 3 |
| 3 m | new, 3 of 3, slightly | **last round, 2 of 3**, slightly |
| 300 m, noon and low sun | 3 of 6 each, slightly | **last round, 6 of 6**, slightly |

After the second look I mended what they named: from the sea it was "pale and puffy" (the soft shading had also reached the far shapes), and at 3 m the stains were cut off in a straight line and chips hung on the face. **No stranger has seen that last version**, and it is what the pictures here show.

## What it costs

Triangles of plants and cliffs together, in thousands; sums for each dot of rock, counted and not timed.

| | triangles: before, now | sums: before, now |
|---|---|---|
| 3 m | 647, **627** | 11,594, **11,451** |
| 15 m | 1,061, **1,039** | 9,590, 9,659 |
| 60 m | 995, **977** | 8,136, **8,112** |
| 300 m | 671, **668** | 6,723, **5,178** |
| the gallery | 1,039, **1,021** | 10,093, **9,166** |
| the whole face from the sea | 641, **632** | 7,441, **6,195** |

- The steep ground that stays under galleries: level or lower too.
- **The wait until the island first stands: 28.0 and 28.5 s, where the last round takes 26.4 and 26.7 on the same machine** (four cores, .NET).
- With the switch off, the rock's shape and look are as they were.

## Can a player be held?

Asked with 601's program:

| world | places that hold: before, now | shore over 40 m from a way out: before, now |
|---|---|---|
| 1 | 2, **1** | 118 m, **76 m** |
| 4 | 0, 0 | 10 stretches, **3** |
| 8 | 0, 0 | 7 stretches, **2** |

The one left is a shaft of 6 m², 9 m deep, at (-147, 0, 460) in world 1.

## What is not right, worst first

1. **Never seen in Unity, no frame rate.**
2. **The foot:** big smooth slabs, flat facets close to the eye, and too little rubble between.
3. **A player can fall into the shaft in world 1** and not get out.
4. Thin points against the sky, above.
5. Two shards in the cave's roof at 15 m, and a few spikes where a deep hollow's wall meets its floor (world 1, by -838, 322).
6. In low sun the side of the cave glows like a wooden beam.
7. From the sea the ledges are still rather even.
8. The skyline has single trees where the photographs have a thick wood.

## What comes next

1. In Unity: `-land-first -city-rock`, world 1's cliff city from Fowler Gallery: the frame rate and the wait.
2. The foot: more loose stones of many sizes, half sunk, in place of smooth slabs.
3. The shaft: filled with fallen stone.
4. A thicker line of trees and bushes along the edge.

## Checks

- Passed: the city's rock in worlds 1, 4 and 8 and the new test for teeth (`CityRockTests`); the rock's masses, layers, broken cliffs, hold, fresh scars and fine ground, 243; the paths.
- `BrokenCliffsRaisedTests`: all but `WhatGrowsAndLiesOnBrokenGroundIsOnItsTop("537591792")`, which was red before this round too.
- Lint: no errors. All 87 assemblies compile as Unity would; the cliffs' and the ground's shaders for Windows and the Mac. Unity's older compiler took one form of each: the cliffs' in 1 minute, the ground's in 3.
- Not run: the whole test sets, `RaisedTheSameTests` (red before this round), a body walking the ways.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 538771536 <folder> --city lived --houses --plants --trodden --underfoot --land-first --life-first --cliffs --layers --played --city-rock --size 1920x1080 --hour 11 --eyes "226:434:1.65>210:431:8,268:440:1.65>210:431:22,236:452:1.65>233:457:2,420:640:3>210:431:34,286:373.3:1.65>262:366:1,745:300:3>560:230:50"

Low sun: `--hour 17.6`. Sums: `--count cliffmasses` or `landfacedfoot`.
Held places: `HELD_WITH=-city-rock dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/538771536 --cell 0.25`. The walk: `e1794 walk 1 2 3 4 5 6 7 8`.
The wait: `ashorelaid.dll stand-steps 1 538771536 -all-new -land-first -life-first -city-rock`.
