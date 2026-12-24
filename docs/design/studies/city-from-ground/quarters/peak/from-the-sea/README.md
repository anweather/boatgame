# The city above the clouds, from a raft

Brief 393. **It no longer looks like a mushroom cloud:** in the last two rounds none of six strangers took the island for an explosion, a bomb, a mushroom, an eruption or a tree, and all six would sail there. It is the user's "huge tall mountain and very tall
spires". Drawn on the benches by the game's own sea, sky and clouds, 1600 by 900; nobody has seen it in Unity.

![Before, left; now, right. 25 km above, 8 km below](before-and-after.jpg)

![Twelve looks](all-twelve.jpg)

| | morning (7:24) | noon | evening (17:06) | a grey day |
|---|---|---|---|---|
| 25 km | [picture](sea-25-morning.jpg) | [picture](sea-25-noon.jpg) | [picture](sea-25-evening.jpg) | [picture](sea-25-grey.jpg) |
| 8 km | [picture](sea-8-morning.jpg) | [picture](sea-8-noon.jpg) | [picture](sea-8-evening.jpg) | [picture](sea-8-grey.jpg) |
| 2 km off the shore | [picture](sea-2-morning.jpg) | [picture](sea-2-noon.jpg) | [picture](sea-2-evening.jpg) | [picture](sea-2-grey.jpg) |

| ![Red needles over the cloud](red-evening.jpg) | ![The town's lamps](night-with-lamps.jpg) |
|---|---|
| 17:33, 8 km off | 20:30, 5 km off, the look 30 degrees high. The lamps stand where the 35 houses do, but are a stand-in of mine, each 9 m wide |

The two farther rows are measured to the mountain's middle. The look is 30 degrees high at 25 km, 46 at 8, 62 at 2 (74 before).

## What was made

| | Before | Now |
|---|---:|---:|
| The highest top | 2,430 m | 3,230 m |
| Across at the shore, from the raft's side | 1.9 km | 4.5 km |
| Across at 1,500 m, where the cloud lies | a neck | 2.7 km |
| Over the cloud | the last 340 m | the last 1,400 m, over two fifths |
| The cloud's thickness | some 600 m | 340 m |

- **The mountain:** ridges that run down to the sea, a long one to the east and a steep one to the west, and 37 spires in rows, each with one or two lower ones grown to its foot. The greatest stands right behind the town. Seven stand in the sea.
- **A needle's form is `PeakMountain.Blade`:** six sheer flat sides that meet in edges, each with its own steepness, so that some lean; a top broken off aslant; a shoulder where a slab has fallen; in some a cleft. `Spires` says where they stand, how high and how thick, `Needles` joins two lower ones to each, `Grown` spreads its foot into the ridge. Whoever wants such needles elsewhere takes `Blade`.
- **The town has not moved:** its rock and its ways are untouched, 35 of 35 doors, rooms and all 34 ways are walked. The market over the edge looks as it did.
- **Its seat in the voyage holds:** the land reaches 2,550 m from its middle, and the paper on the three cities allows 2,850. But that paper reckons with 2,600 m of height, so at 3,230 it is seen from farther away than it says.
- **The cloud** is a flat sheet, two to three times as wide as the mountain there: thicker on the side the wind comes from, falling away and torn behind it, its floor level.

What real ones measure, and what was not found: [real mountains](real-mountains.md).

## The strangers

Agents, not people, each told nothing and shown 25 km first, then 8.

| Round | What it is | A forbidden word | Would sail there |
|---|---|---|---|
| 1, no spires | A mountain island, three of three | "explosion ring" (the cloud), "tree stump" (the shape) | 3 of 3 |
| 2, spires | 25 km: a castle on a rock; 8 km: a mountain with stone spikes | "rotten tree stump" | 3 of 3 |
| 3, more unlike spires, the sun on the rock | The same | **None** | 3 of 3 |
| 4, as it is now | The same | **None of the island.** One guessed "a ruin, a nest, a giant tree" of the pale patch that is the town | 3 of 3 |

- **From 25 km all nine who saw the spires took it for a castle first,** then for rock from 8 km. All wanted to find out which.
- **How high? 400 to 800 m.** It is 3,230. Nothing on it gives a scale.
- **A name:** **The Broken Crown** (two of the last three); before that The Crown, six of seven. Needle Island and Spire Island came second.

## Its other days

Counted on worlds 1 to 6, 60 days each, from 6 to 18 o'clock:

| Belt | [Cap](rare-cap.jpg) | [Banner](rare-banner.jpg) | [Nothing](rare-nothing.jpg) | A storm over it | A closed sea of cloud |
|---|---|---|---|---|---|
| 71 to 89 % | 0 to 10 % | 0 to 1 % | 0 to 4 % | 7 to 15 % | never |

A closed sea of cloud never comes, as the weather there is never that overcast. Wanting it means changing the weather's rule at that place; not done.

## From home's beach

No longer drawn: the user wants the island farther out, over 100 km. For what it is worth, at 33 km the top did not float at dawn: the whole mountain stood on the sea's edge. On a fair day the foot was gone in the haze and a pale top was left.

## What is weak

- **The town reads as a glitch:** from 8 km its rock is a pale speckled patch on the darker mountain. The two are painted by different code, and the mountain's is the bench's stand-in. The cliffs' new rock (`look/1660-every-cliff-in-flows`) would mend both; it was not merged.
- **The spires are still too many and too alike,** said two of the last three, the thin ones on the slopes worst.
- **The rock is one muddy colour with little light and shade,** said all of them; at noon most.
- **The cloud is a sausage** from 8 km for some, a thin straight smear from 25.
- **The foot meets the sea in a straight line,** with no surf.
- At 2 km the greatest needle and one more stand over the belt; the town itself stays behind it.
- **In Unity it will be coarser:** the isle is 5.8 km wide now and its ground is laid in 560 steps a side whatever its size, so 10.4 m each where it was 3.9. A thin spire is some ten steps wide. The cost is not measured.
- The cloud before the needles past 7 km goes by a picture of the ground with 33 m a dot, which misses the thinnest.

## Found on the way

**Every picture with a low sun by the sea bench had no sun on the land and the water,** since the sun's disc got a pass of its own (#1647): the bench did not draw that pass. It does now. The game was never wrong. Pictures of mornings and evenings made
by that bench since then are darker than the game.

```sh
node tools/peak-bench/real.mjs <folder> [--only sea-8,market.noon,rare.cap,two.red-evening]
```
