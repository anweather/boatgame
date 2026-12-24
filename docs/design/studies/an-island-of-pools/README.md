# An island of pools: water that has built its own steps

Brief 419, 2026-12-24. The user, on this morning's eight rough islands: "Seems like a new island type for these?"
A kind of the island maker's own, made from a seed. Behind `-pool-isles`, **off. Nothing here has been seen in Unity**: the shape, the stone, the water, the way up and the
tests are the game's own C#, the pictures the sea bench's, with the game's own sky, sea, rock and water shaders. The trees, the raft and the people are the bench's stand-ins.

![Eight kilometres off and the one spot by day; then 3 km, 1 km, the landing, half way and looking back, by day and in the evening](sheet.jpg)

## Tonight: how a builder with Unity raises it

| To | Start the game with |
|---|---|
| have them in the sea | `-pool-isles` (one switch; without it nothing is read, made or drawn) |
| lie off a landing | `-pool-isles -pool-start -new-game`; also a row on the Debug page, "Sail to the nearest island of pools" |

**Look at first:** 1. the landing, then the first basins: does one stand, wade and climb where the picture shows stone and water? 2. the water: does it lie in its basins, and is it
turquoise? 3. sailing in from 5 km: does the pale slope jump where the far shape gives way to the stone (1.5 to 2 km off)? 4. the frame's time half way up.

**What can go wrong**
- *No water:* its look is `Resources/Pool water.mat`. If that is not found, the basins are dry and nothing else breaks.
- *The climb out of the water:* the sailor swims where it is deep. On the way up it is 0.7 to 1.4 m deep, but the game's own rule for when a wader swims was only read, not tried here.
- *A crew must start alike,* or somebody sails through the island.
- *Seconds to make:* the shape 1.3 s on average, now and then far longer (29 s for one of 80); all its stone at 4 m and 2 m some 6 s on four cores without Unity.

## The kind

| | |
|---|---|
| The hill | Limestone, wooded, 290 to 580 m high, 600 to 780 m from its middle to the shore |
| The cleft | A split in a cliff of 62 m, 105 to 205 m over the sea. The warm water comes out here |
| The slope below it | A fan 48 to 92 degrees wide, laid over the hillside like a cloth, 7 m thick, down into the sea |
| Its basins | Some 2,000 to 3,500 half moons, nearly all 5 to 20 m across; three or four great ones of 25 to 40 m (one half way, the highest). Every one at its own height |
| A step | 0.3 to 5 m. Its rim a hand's breadth over the water, its wall in folds, in two places lying back so that one climbs it |
| Colour | White where the water runs, cream, ochre and rust where it is slow, grey where it has gone elsewhere (12 to 42 in a hundred of the slope) |
| How many a world | 3, at 22 to 60 km from home. `PoolPlaces.Asked` is the line to change |

**Why it no longer looks built.** This morning's seven benches were levels cut into a bowl. Here each basin is a lobe that bulges out of the slope and hides the upper half of the
one below, as fish scales lie. A test holds that no level has more than a twelfth of the great basins on it.

**Two seeds, two islands:** the hill has one of three forms (a horn, a long crest, three arms), and the height of the cleft, the width of the fan, the island's outline, how much is
dry and how rusty it is all come from the seed.

![Another seed (419), a kilometre off](another-seed.jpg)

## The way up

From the raft over the sand to the foot of the stone, then from pool to pool, wading and climbing over rims, to the highest pool, and through it into the cleft.
From the highest pool one looks over its rim straight onto the sea: a test holds that nothing stands in that view, 14 degrees to either side.

**Put right:** the first round's page said "from pool to pool", but on some seeds the way it had proved went up through the wood beside the stone. The walker is now kept out of
the wood, and the island finds its own way while it is made (`PoolWay`). If there is none it lays its basins again, and after three times it takes the next seed: so
every island of the game has one. Of 80 seeds one needed the next.

Proved on five seeds with the walker the other islands are proved with (`WalkerReach`, the sailor's own steps), and again in steps of a quarter of a metre, body height kept free:

| Seed | The way | Pools waded through | Deepest water on it |
|---|---|---|---|
| 1 | 331 m, 5 minutes | 54 | 1.1 m |
| 7 | 378 m, 6 minutes | 66 | 0.8 m |
| 12 | 505 m, 7 minutes | 81 | 0.6 m |
| 419 | 588 m, 8 minutes | 66 | 0.8 m |
| 90210 | 409 m, 6 minutes | 64 | 0.9 m |

The minutes are at 1.4 m a second. Nearly every pool can be reached (2,031 of 2,044 on seed 1). The steepest stretches are 1.8 m up for 1 m along: the
sailor's scramble with hands and feet.

## Beside the real ones

| | Real | Ours |
|---|---|---|
| Whole height | Pamukkale: about [160 m](https://en.wikivoyage.org/wiki/Pamukkale) above the valley by one count, [some 200 m](https://earthobservatory.nasa.gov/images/149127/turkeys-cotton-castle) by others | 105 to 205 m |
| A step | Pamukkale: [under 1 m to 6 m](https://worldheritageoutlook.iucn.org/node/1111) | 0.3 to 5 m |
| How many basins | Huanglong: [over 3,000](https://en.wikipedia.org/wiki/Huanglong_Scenic_and_Historic_Interest_Area) along 3.6 km | 2,000 to 3,500 |
| The water | Pamukkale: [35 degrees](https://yichuans.github.io/datasheet/output/site/hierapolis-pamukkale) and hotter | warm; it steams in the cool of the morning (built, not in these pictures) |

I found no trustworthy figure for how wide the real pools are; the 3 to 40 m are the brief's. The colours of Mammoth and Badab-e Surt are from the brief as well, not looked up.

**What ours lacks beside them:** dead trees standing in the dry terraces; close by, a thread of water still has a hard, ragged edge.

## Walk it in the browser

Branch `pages/pools`: one long way up, some nine minutes. One begins on a raft 330 m off (left alone she is in after 100 s; Shift hurries), steps on to the sand, wades and climbs from pool to
pool (water slows the feet and is heard), passes the row under the drip and comes to the spring; from the highest rim one looks down over all the pools as evening comes. Places and the hour can
be chosen only once one has been up. The stone, the water's places and the way are the game's own; the raft, the light, the trees and the hours are the page's.
How it is made: `tools/walk-page/README.md`, "The pools".

- The page's own body walks the whole way in a test, and on the stone: that test first found holes in the drawn stone, one 30 m deep, that the game would have had too. They are closed and held by tests.
- Every shader draws by Windows' own way of drawing (`windows.mjs`: 27 of 27). **Not tried on a real computer or phone by anybody.** On a phone it opens at 0.23 to 0.25 million triangles and
  reaches 0.33 million looking down from the top.
- The row hangs near the top (162 of 173 m), by the highest wall one can stand under, not half way.

## What one does there: hang something under the drip

By the highest wall one can stand under, beside the way up, a pole lies on two forked posts with five pegs. A sandal, a small boat and a doll have hung there so long that they are
stone; a glove three days, with a skin of it. **The fifth peg is free.** What a crew hangs there has a skin of white stone after a day and is stone after ten of the game's days, with the
thing still to be known in it. Taken down early it keeps the stone it has; hung again it goes on.

![The row on seed 419](row.jpg)

- **The rule** is `TurnsToStone` (plain C#, no roll: the day it was hung says all), its shapes and place `PoolDrip`. Hot springs lay 1 to 5 mm a day
  ([Hammer and others, 2010](https://sseh.uchicago.edu/doc/Hammer_et_al_2010.pdf)): ten days are 1 to 5 cm, ours is 2.
- **Built:** the rule with its tests, the row drawn on every island, seven things' shapes (glove, shell, scrap of sail, coconut, sandal, boat, doll).
- **Not built:** hanging something in play. It wants the hand's rule for letting go at a peg, a line in the save (thing, day hung, stone it had) and the same between two players. The four
  things on the row do not age yet either: the glove always has three days.

## The third round

Sizes as at Mammoth: the great pools are three or four and the rest small. Rims are pale and dry, and the water crosses each in one to three narrow places that wander down the wall and leave
it ochre. The walls at the landing go down to the sand, and the lowest pools lie on the beach.

## The second round

| The curator asked | Now |
|---|---|
| The fronts tell it from the sea | White rims, a blue shade under each, streaks straight down, grey at the dry side: from 3 km the slope is in white and blue bands. It flashes only where the stone itself is drawn (2 km and nearer), not in the far shape |
| The water runs | Narrow threads over the rims and down the walls (sheets in the second round: they looked like torn film). Five places roar, near and far, by the game's own water sound |
| The lowest pools lie on the beach | Four basins from the foot of the walls down to where the waves run |
| In the pools | Milky at the rims, a deeper blue where one could swim, nets of light on the floor. **No floating leaf** |
| Something left on the highest rim | A small cairn |
| Real leaves (`look/1709-leaves-elsewhere`) | **Not here:** they are not in this branch's base. The pictures' trees are the bench's |
| Warm water takes the cold out of a wet crew; two who sit let time run by | **Not built.** The game has no cold body to warm: its warmth is the air's and the sea's. A rule to decide first, then a small thing to add |

## How the game carries it

| Part | How |
|---|---|
| The stone | A shape of its own a basin and a tile of the slope (`PoolStone`), not cut from a grid of cells: so the thin rims stay sharp. Four finenesses, streamed as every broken cliff is (`PoolCliffs`) |
| The cliff with the cleft | A solid, skinned as the city's rock |
| Its paint | `PoolRock.hlsl`, a keyword of its own (`_ROCK_POOLS`): not compiled into what others are drawn with |
| The water | A face a basin, and sheets where it runs over the rims, drawn within 220 m (`PoolWaterStep`, `PoolWater.shader`); its level is what a wader stands in |
| The ground | The island maker's height map, under the stone everywhere |
| Trees | The island maker's own wood, some 19,000, none on the stone or the landing: the way of the island of spires |
| From afar | `PoolFar`: a pale sheet, the fronts of its basins and the cliff, 36,000 to 54,000 triangles, as far off as every island is seen (40 km) |

**What it costs to draw** (seed 1): the whole slope at its coarsest is 0.18 million triangles (0.26 on seed 419), at 2 m 0.59 million, and only what lies within 380 m is drawn so.
On seed 419 the water is 0.34 million more and the threads 0.32 million if all of them were drawn. Half way up, with 1 m and half-metre stone round the eye, the stone is
more than its 2 m sum. I have not measured what the game would draw there, nor a frame, so the million of the great spire island is **not proved to be kept**.

## What strangers said

Three new ones (AI readers, not people), told nothing, shown six of the second round's day pictures (they have not seen the third).

| | First | Second | Third |
|---|---|---|---|
| From 8 to 1 km | rubble, then "a huge waterfall or scree", then a quarry's tip | the same island three times | scree or a frozen waterfall, "perhaps travertine", then quarry waste or a white town |
| After all six | "a great white staircase of hot-spring pools" | "a Pamukkale-style mineral terrace shelf" | "mineral springs have built a giant staircase" |
| Built? | natural; the cairn says somebody was here | "generated": the patterns repeat | nobody: "irregular rims look water-made"; the cairn says visitors |
| How high, the pale part and the island (really 173 and 471 m) | 100 and 250 m | would not say | 100 and 250 m |
| Where to | the dark notch, "possibly a way inside" | the beach, then the pools | the top pool, to find the spring |

What they agree is wrong:
1. **The landing is worst:** the lowest walls hang over the sand with cut-off edges, "like broken mesh". Mended in the third round.
2. **The running water** looks like torn grey film that floats off the rock near by. Now narrow threads.
3. **From afar it is still rubble before it is pools,** though two now also think of falling water. No turquoise can be seen from below.
4. The ripples on the stone are stretched and repeat.
5. The height is guessed at little more than half: better than the first round's third, not good.

## What is weak

- The rock of the hill above the wood is the bench's paint; in the game it is the island's own ground, which nobody has seen at these slopes.
- The layered cliffs of `look/1660-every-cliff-in-flows` are not merged: the cliff with the cleft has beds of its own.
- Haze that lies low is brief 422's; these pictures have today's.
- `sheet.jpg` was drawn just before the holes were closed and the coarsest stone made lighter; from 1 km it looks the same, at the landing one gap between two walls is closed since.

**Next:** hanging a thing in play, the leaf, dead trees in the dry terraces.

## Made again

`node tools/peak-bench/pools.mjs <folder> [--seed 419] [--only spot.day,3]`; `pools <seed>` and `pools-map <file.ppm> <seed>` of `core/Experiments/CloudPeak` print its numbers and draw it from above.
