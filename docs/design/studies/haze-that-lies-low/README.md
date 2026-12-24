# Haze that lies low: a mountain's head clear, its foot lost in the air

Brief 422, #1746, 2026-12-24, on `look/1746-haze-that-lies-low`, from `stack/three-cities-in-the-game`. `-low-haze`, on for everybody. **Never seen in Unity**: the pictures are the benches', by the game's own shaders.

## The answer

- **The picture comes right.** From 50 km on a damp day the great mountain's head stands clear and its foot is lost, as Fuji's is from the sea.
- **It does not make the mountain look higher**, which is what it was for. Eighteen strangers a side, three rounds: never higher with it, once lower. With the foot truly lost they put the mountain a third farther off, at the same height.
- **The Evening Door and home do not change.** They are too low: at 20 km on a damp day 38% of the Door's top is left instead of 37%.

So it is worth having for its beauty and for the view from on high, and not as the cure for heights. What nearly every stranger named was the belt of cloud on the great mountain, thin falls on the table mountain and single trees on the Door: that is #1745.

![The great mountain from 50 km, noon, damp: before, then now](peak-50.jpg)

## How high is it? Strangers told nothing

Six a side, each a new one, told only that it is an island seen from a small boat. Metres, then km.

| | it is | haze as it was | haze that lies low |
|---|---|---|---|
| The great mountain, 25 km, damp noon | 3,230 m | 1,200 (all six), 5.8 km | 933 (700 to 1,200), 5.0 km |
| The table mountain, 12 km, damp noon | 1,088 m | 450 (350 to 500) | 408 (350 to 500) |
| The Evening Door, 10 km, damp noon | 285 m | 123 (120 to 130) | 110 (90 to 130) |
| The great mountain, 50 km, the foot still dark with rain | 3,230 m | 867 (600 to 1,000) | 817 (600 to 900) |
| **The same, the rain in the air too (the look as it is now)** | 3,230 m | 1,050 (900 to 1,100), 7.5 km | **983 (900 to 1,200), 9.7 km** |

The Door's two pictures are all but the same, so a tenth between two groups is chance. The strangers are language models looking at pictures; earlier rounds' were too. The first two rounds saw the great mountain with its rain still dark; the first three rows saw all three islands, in turned order.
The likely reason: a clear head reads as a near one.

## What it does

The haze is as it was up to 100 m, then halves for every 830 m, as the sky's own does. The clear air (1 in 75 km) thins too, by half in 5.5 km. What a look meets is the mean along its whole line, in one step, with the world's curve bringing the line's middle down.

| left of it, damp air (0.8) | before | now | added up in 4,000 steps |
|---|---|---|---|
| the great mountain's head, 25 km | 29% | 54% | 54% |
| its head, 50 km | 9% | 28% | 28% |
| its head, 90 km | 1% | 8% | 7% |
| the table mountain's top, 12 km | 55% | 63% | 63% |
| the Door's top, 20 km | 37% | 38% | 39% |
| the sea 20 km off, from the city above the clouds | 37% | 55% | 55% |
| the sea 60 km off, from there | 5% | 15% | 15% |

In dry air (0.3) the great mountain's head goes from 65 to 73% at 25 km: little.

## Every place that lays air over something far

| | |
|---|---|
| Land near and far, cliffs, trees, grass, houses, people, sails, ice, beasts, whales, birds, still and falling water, smoke, far specks, caps, rain and lights, the shores' signs, the sea | the one sum (`AirSeenToward`, `AirSeenAt` in `Air.hlsl`; `LowHaze.cs`). 49 shaders |
| The hue far land takes from the sky (`DulledFar`) | comes on by the same thinner air |
| **The rain under the mountain's belt** | had no air over it at all: at 50 km the foot was the darkest thing there. With the look it is hazed; without, as it was |
| How far a shape is drawn (`Reach.AirSeenTo`) | asks the head now |
| Clouds, before land and behind | keep the sky's own law, which clears with height already (`HazeLessHigh`) and is what the horizon's ring is made of. Changing it would change the sky from home |
| Spray, fish, footprints, the fog's wall, the lamps' reach in C# (6 km) | near the eye or on the sea: the level sum |
| Rain, a storm's dark, fog | their own thickness has no height, as before |

## Near the sea

Nothing under 100 m changes for an eye under 100 m: at most 0.05 of a step in 255 by the sums (`LowHazeTests`: land to 60 m, eyes to 60 m, 50 m to 60 km, four dampnesses, dry and in rain). In the 48 pairs of home, the Door, the table mountain and the great one in dry air at 25 and 50 km the sea is the same to within 2 of 255, and home and the Door (300 and 285 m) move by 3 at most, at their tops. So the line where sea, land and sky meet from a boat is untouched.

**From the city above the clouds the line is a little harder:** the step from sea to sky at noon goes from 35 to 41 of 255 in dry air and from 4 to 9 in damp, for less air lies before the sea. True, but it is a change.

## Against photographs

How much a mountain's head and its low flank stand out from the sky beside them, by light (0 is lost):

| | head | low flank |
|---|---|---|
| Fuji from Enoshima, some 75 km ([Wikimedia Commons, CC BY-SA 2.0](https://commons.wikimedia.org/wiki/File:Mt._Fuji_from_Enoshima_(5735409661).jpg)) | 0.34 (snow) | 0.00 |
| Pico from Faial at dawn ([CC0](https://commons.wikimedia.org/wiki/File:Monte_pico_da_faial_2023.JPG)) | 0.78 | 0.63 |
| Pico from Horta, grey ([CC BY-SA 4.0](https://commons.wikimedia.org/wiki/File:View_of_Mount_Pico_from_Horta_island.jpg)) | 0.63 | 0.45 |
| Ours, 50 km, damp noon, before | 0.04 | 0.40 |
| Ours, now | 0.17 | 0.10 |
| Ours, 25 km, damp noon, before | 0.06 | 0.45 |
| Ours, now | 0.22 | 0.30 |

Always the head more than the foot; ours was the other way round, is right now from 50 km, and at 25 km is nearer to it but not there. Fuji's bare flank under its snow is the very colour of the sky behind it. Our head is still weaker than theirs: what is left of the haze before it is the pale colour of the horizon, where a real head has the blue of its own height behind it (#1107). No photograph of Tenerife from the sea was found: Wikimedia Commons answered "too many requests" to most searches.

## What it costs

- **Off:** nothing. The word `LOW_HAZE` is not in a build at all made with `build.mjs --no-low-haze`.
- **On:** by Microsoft's older compiler, 23 to 34 instructions a dot in most of the shaders, one of them an `exp`; 83 at the most (the glowing tracks). Some 28 in a far island's 271, 55 in a cliff's 18,199.
- **A build made with it** compiles 1,243 shader forms, not 931.
- All 49 compile for Windows and the Mac, and by the older compiler under Wine in the fullest set of words I gave each, 42 of them there and seven more by hand; the slowest, the land, 160 s as before.

## For whoever has Unity

**On for everybody since the curator's yes of 2026-12-24.** `node tools/make/build.mjs --mountain`; `-not low-haze` starts the game with the old haze. Look at: the great mountain from 25 km and on, does its head change when the far shape gives way to the near one; the sea from the city's market; one flight of the bench with and without.

## The pictures

At full size, damp noon, before and now: [25 km](peak-25.jpg), [50](peak-50.jpg), [90](peak-90.jpg); the table mountain [12](hill-12.jpg), [25](hill-25.jpg); the Door [5](door-5.jpg), [10](door-10.jpg), [20](door-20.jpg); home [4](home-4.jpg), [8](home-8.jpg); [the sea from the city above the clouds](city-out.jpg).
All 132 are drawn by `node tools/peak-bench/low-haze.mjs <folder>` in some 50 minutes. Small, a row an hour (early, noon, evening): dry air before and now, damp air before and now:

![The great mountain from 25, 50 and 90 km, the table mountain from 12 and 25](mountains.jpg)

![The Door from 5, 10 and 20 km, home from 4 and 8, the sea from the city above the clouds](low-and-high.jpg)

The benches stand in for the ground's shading, and home is its far shape alone. The table mountain is `feature/a-mountain-with-a-cave`'s land drawn by this branch's shaders.
