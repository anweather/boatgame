# Leaves with a drawn edge, flames that are soft (#1709, a try)

Three rounds of strangers had called every leaf "folded paper" and the fire "orange card". Two switches, both off and in no list: `-cut-leaves` (the flame
tree over the village, its bushes, its taro and the taro gardens behind it) and `-soft-flames` (the village's gathering fire and hearths).

| Look at | |
|---|---|
| `tree-path.jpg`, `tree-under.jpg`, `tree-near.jpg`, `tree-sea.jpg` | from the path, from under it, two metres off, from 300 m out at sea; morning, noon, evening |
| `bush.jpg`, `taro.jpg`, `gardens.jpg` | the bush by the path, the village's taro, the gardens behind it |
| `fire.jpg`, `fire-moments.jpg` | the hearth by day, at dusk, at night, three ways; the new one at four moments 0.3 s apart |
| `no-samples.jpg` | upper row with four samples a pixel, lower with none (a plain cut), drawn large |

## How it is made

- **One sheet of pictures** (`Kit/SprayPaint.cs`, 2048 x 1024, drawn from numbers in about a second on a worker, 2.8 MB with its smaller copies once packed): flowers over ferny leaves
  twice, fronds, a bush's twig three ways, a taro leaf whole and torn. Each smaller copy keeps every picture's share of leaf, so far crowns do not thin.
- **Few bent pieces** (`HomeSprays`, `IslandPlantShapes.CutTaro`): each a spray, lit by the crown it is part of. Turned edge on, one thins away.
- **One shader** (`Look/Shaders/CutLeaf.shader`): the outline a pixel wide, given to the picture's samples; the sun lies in spots under a crown.
- **A fire is one sum of the second** (`World/HearthFlames.cs`): bodies, tongues, coals, sparks, smoke, and the light they give. It is drawn with the game's own baked fire
  and smoke, which were soft already; no new shader and no new picture.

## What the pictures do not show as the game does

The benches never drew the game's own gathering fire: the paper tongues the strangers saw stand, in play, only in the huts' hearths. `fire.jpg`'s middle column lays the game's fire
again from its numbers. The samples are the bench's 2 x 2, the shadow one map, no wind blows, and nothing here ran on a card.

## What it costs, at 1920 x 1080 (`layers.py`)

| | Triangles of leaf | Layers over a pixel | Pixels worked out, by blocks of four |
|---|---|---|---|
| the crown from the path | 88,920, now 8,112 | 8.1, now 7.0 | 2.98 M, now 2.01 M |
| the crown from under it | 88,920, now 8,112 | 6.3, now 6.2 | 4.29 M, now 3.16 M |
| the grove, if every tree and bush were cut | 167,000, then 53,000 | 3.8, then 4.7 | 2.15 M, then 4.00 M |
| behind the village, the same | 570,000, then 507,000 | 4.6, then 6.5 | 2.58 M, then 4.38 M |
| the old wood (the worst on home), the same | 728,000, then 483,000 | 7.1, then 10.0 | 5.00 M, then 8.03 M |

The last three are a sum, not a drawing: sprays laid round each plant's box, which also cover more of the picture than today's sparse crowns do (71% against 52% in the wood). Without samples
the count is the same; the edge is then a hard step, clean in a still, and untried in motion.

## What strangers said

Three told nothing, then a fourth after a last round; the versions unnamed and in mixed order. All four chose the new leaves at every place.

| | As it is | The try |
|---|---|---|
| the tree | "folded paper scraps", "origami, confetti", from the sea "raw meat slabs" | "a real flame tree"; still "printed on flat sheets" close by, nearly black at dusk |
| the bush | "crumpled dark paper with orange paper scraps" | "a real garden shrub"; makes the plain plants beside it look unfinished |
| the taro | "folded card", stalks through the leaves "like pegs" | "real leaves, veined and insect-bitten"; rather alike |
| the fire, the kit's tongues | "a stiff red plastic spike", "a toy" | |
| the fire, the game's own | "the most convincing fire", but "swallows the food rack"; by day "a big sheet of jelly" | |
| the fire, the try | | at night "soft orange silk", the right size, chosen by three of four; by day chosen by all, convincing nobody |

**Which belongs with the rest of the picture?** The new one, each time but for one stranger's night fire (the game's own). Two warned that beside it the plants still in plain faces,
the fallen petals and the hill's round trees look like placeholders. The "bullseye" they saw in the flame is a log's end seen through it.

Draw them again: `node tools/kit-bench/scenes.mjs docs/design/studies/cut-leaves-soft-flames/views.json <folder> [--cut-leaves] [--flames soft,12.3 | game,12.3]`, and
`node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --hour 12 --eyes gardens --cut-leaves`.
