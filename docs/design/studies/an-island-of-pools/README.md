# An island of pools: water that has built its own steps

Brief 419, 2026-12-24. The user, on this morning's eight rough islands: "Seems like a new island type for these?"
A kind of the island maker's own, made from a seed. Behind `-pool-isles`, **off. Nothing here has been seen in Unity**: the shape, the stone, the water, the way up and the
tests are the game's own C#, the pictures the sea bench's, with the game's own sky, sea, rock and water shaders. The trees, the raft and the people are the bench's stand-ins.

![Eight places, by day and in the evening](sheet.jpg)

## Tonight: how a builder with Unity raises it

| To | Start the game with |
|---|---|
| have them in the sea | `-pool-isles` (one switch; without it nothing is read, made or drawn) |
| lie off a landing | `-pool-isles -pool-start -new-game`; also a row on the Debug page, "Sail to the nearest island of pools" |

**Look at first:** 1. the landing, then the first basins: does one stand, wade and climb where the picture shows stone and water? 2. the water: does it lie in its basins, and is it
turquoise? 3. sailing in from 5 km: does the pale slope jump where the far shape gives way to the stone (1.5 to 2 km off)? 4. the frame's time half way up.

**What can go wrong**
- *No water:* its look is `Resources/Pool water.mat`. If that is not found, the basins are dry and nothing else breaks.
- *The climb out of the water:* the sailor swims where it is deep. No basin is deeper than 1.4 m, but the game's own rule for when a wader swims was only read, not tried here.
- *A crew must start alike,* or somebody sails through the island.
- *Seconds to make:* the shape 0.7 s; all its stone at 4 m and 2 m some 6 s on four cores without Unity.

## The kind

| | |
|---|---|
| The hill | Limestone, wooded, 290 to 580 m high, 600 to 780 m from its middle to the shore |
| The cleft | A split in a cliff of 62 m, 105 to 205 m over the sea. The warm water comes out here |
| The slope below it | A fan 48 to 92 degrees wide, laid over the hillside like a cloth, 7 m thick, down into the sea |
| Its basins | 1,000 to 2,000 half moons 4 to 40 m across, and as many small ones that hang under the lips of the great. Every one at its own height |
| A step | 0.3 to 5 m. Its rim a hand's breadth over the water, its wall in folds, in one place lying back so that one climbs it |
| Colour | White where the water runs, cream, ochre and rust where it is slow, grey where it has gone elsewhere (12 to 42 in a hundred of the slope) |
| How many a world | 3, at 22 to 60 km from home. `PoolPlaces.Asked` is the line to change |

**Why it no longer looks built.** This morning's seven benches were levels cut into a bowl. Here each basin is a lobe that bulges out of the slope and hides the upper half of the
one below, as fish scales lie. A test holds that no level has more than a twelfth of the great basins on it.

**Two seeds, two islands:** the hill has one of three forms (a horn, a long crest, three arms), and the height of the cleft, the width of the fan, the island's outline, how much is
dry and how rusty it is all come from the seed.

![Another seed](another-seed.jpg)

## The way up

From the beach over the dry grey edge to the first basins, then from pool to pool, wading and climbing over rims, to the highest pool, and through it into the cleft.
From the highest pool one looks over its rim straight onto the sea: a test holds that nothing stands in that view, 14 degrees to either side.

Proved on five seeds with the walker the other islands are proved with (`WalkerReach`, the sailor's own steps), and again in steps of a quarter of a metre, body height kept free:

| Seed | The way | Pools waded through | Deepest water on it |
|---|---|---|---|
| 1 | 366 m, 5 minutes | 15 | 1.0 m |
| 7 | 371 m, 6 minutes | 15 | 1.3 m |
| 12 | 409 m, 5 minutes | 7 | 1.6 m |
| 419 | 515 m, 7 minutes | 8 | 0.6 m |
| 90210 | 321 m, 5 minutes | 8 | 0.8 m |

The minutes are at 1.4 m a second. Nearly every pool can be reached, not only those on the way (1,541 of 1,547 on seed 419). The steepest stretches are 1.8 m up for 1 m along: the
sailor's scramble with hands and feet.

## Beside the real ones

| | Real | Ours |
|---|---|---|
| Whole height | Pamukkale: about [160 m](https://en.wikivoyage.org/wiki/Pamukkale) above the valley by one count, [some 200 m](https://earthobservatory.nasa.gov/images/149127/turkeys-cotton-castle) by others | 105 to 205 m |
| A step | Pamukkale: [under 1 m to 6 m](https://worldheritageoutlook.iucn.org/node/1111) | 0.3 to 5 m |
| How many basins | Huanglong: [over 3,000](https://en.wikipedia.org/wiki/Huanglong_Scenic_and_Historic_Interest_Area) along 3.6 km | 1,000 to 2,000 great ones, as many small |
| The water | Pamukkale: [35 degrees](https://yichuans.github.io/datasheet/output/site/hierapolis-pamukkale) and hotter | warm; it does not steam yet |

I found no trustworthy figure for how wide the real pools are; the 3 to 40 m are the brief's. The colours of Mammoth and Badab-e Surt are from the brief as well, not looked up.

**What ours lacks beside them:** the film that runs over every rim is a shine on the stone and does not move; no real falls; no steam; no dead trees standing in the dry terraces.

## How the game carries it

| Part | How |
|---|---|
| The stone | A shape of its own a basin and a tile of the slope (`PoolStone`), not cut from a grid of cells: so the thin rims stay sharp. Four finenesses, streamed as every broken cliff is (`PoolCliffs`) |
| The cliff with the cleft | A solid, skinned as the city's rock |
| Its paint | `PoolRock.hlsl`, a keyword of its own (`_ROCK_POOLS`): not compiled into what others are drawn with |
| The water | One flat face a basin, milky, so nothing is drawn through it (`PoolWaterStep`, `PoolWater.shader`); its level is what a wader stands in |
| The ground | The island maker's height map, under the stone everywhere |
| Trees | The island maker's own wood, some 19,000, none on the stone or the landing: the way of the island of spires |
| From afar | `PoolFar`: a pale sheet and the cliff, 3,600 to 5,300 triangles, as far off as every island is seen (40 km) |

**What it costs to draw:** the whole slope at its coarsest is 0.23 to 0.36 million triangles. All of it at 2 m would be 1.0 million, but only what lies within 380 m is drawn so.
Half way up, with 1 m and half-metre stone round the eye, it is more than that. I have not measured the sum the game would draw there, nor a frame.

## What strangers said

Three (AI readers, not people), told nothing, shown six of the day's pictures.

| | First | Second | Third |
|---|---|---|---|
| From 8 and 1 km | a landslide or sand fan; rubble | sand pouring from a hole; a quarry tip | a sand spill; rubble or a shanty town |
| After all six | "mineral terraces, like Pamukkale" | "hot-spring terraces, like Pamukkale" | "warm spring pools stepping down to the sea" |
| Built? | nobody: the rims curve irregularly | nobody: "no stairs, tools or straight lines" | nobody, though the landing "looks like a ruined ziggurat" |
| How high, the pale part and the island (really 204 and 496 m) | 50 and 110 m | 90 and 200 m | 65 and 145 m |
| Where to | up pool by pool, to the dark slot in the cliff | the highest pool's rim, then the slot | up pool by pool, to the slot: "I'd want to look inside" |

This morning all three took the Steps for the work of hands; now none does, and all three want to reach the cleft. What they agree is wrong:
1. **From far off it is sand and not pools:** nothing blue shows before one is up there.
2. **The water does not move:** nothing runs over a rim, the cleft is dry, nothing steams.
3. **The landing** shows the grey dry edge and no water: "looks like a different place".
4. **Its height is guessed at a third to two fifths** by trees they take for 8 to 10 m high (they are 8 to 15). The raft is nearer than the island and helps nobody.
5. The ripples on the stone look stamped, and the bench's reflection has a hard edge.

## What is weak

- The rock of the hill above the wood is the bench's paint; in the game it is the island's own ground, which nobody has seen at these slopes.
- The layered cliffs of `look/1660-every-cliff-in-flows` are not merged: the cliff with the cleft has beds of its own.
- Haze that lies low is brief 422's; these pictures have today's.

**Next:** the water that moves over the rims and a few real falls (the game's `FallingWater`), steam in the cool of the morning, dead trees in the dry terraces, then a page to walk it.

## Made again

`node tools/peak-bench/pools.mjs <folder> [--seed 419] [--only spot.day,3]`; `pools <seed>` and `pools-map <file.ppm> <seed>` of `core/Experiments/CloudPeak` print its numbers and draw it from above.
