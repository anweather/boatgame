# #1660: every high island's cliffs built as the Evening Door's now are

The Door's way, layer on layer, is one plain rule now, and an island asks for its rock by name. Behind `-cliffs-in-layers` (beside `-broken-cliffs`), off. In every sheet **before is
left, now right**: from a raft 600, 200 and 40 m off, and from the foot. Each picture is 1600 by 900. Drawn by the sea bench: the rock's paint is the game's own shader; trees, turf and
the light on the land are stand-ins. Nothing here was seen in Unity.

1. A smoking cone, basalt flows: [noon](1-basalt-noon.jpg), [evening](2-basalt-evening.jpg) (its cliff looks away from the evening sun).
2. The green downs, chalk with flint lines: [noon](3-chalk-noon.jpg), [evening](4-chalk-evening.jpg).
3. A bird mountain, sandstone ledges: [noon](5-sandstone-noon.jpg), [evening](6-sandstone-evening.jpg).
4. [A jungle island nobody tuned anything for](7-a-jungle-never-tuned.jpg), world 1's, now only, 600, 200 and 40 m: the page of basalt flows alone, on a wet island, with grass on the steps and a thread of water.

## Which islands have a cliff over 25 m

Ten worlds, each sailed from the wreck to the village and on to the nearest island not yet landed on, ten times, in straight lines (`e1660flows voyage <seed>`); every island within 5 km
of that line. Tall: the tallest face steeper than 55 degrees. Near: how near the line passes a face over 25 m; a crew steering round it would pass farther off.

| world | island | rock, as made before | tall | near |
|---|---|---|---|---|
| all ten | home | chalk, blocks | 273 m | 4 to 560 m |
| 1, 2, 3, 4, 5, 7, 10 | the forest island | basalt, its own cut cliffs (`CliffFace`) | 68 to 96 m | 15 to 131 m |
| 1 | jungle 536936432 | basalt, blocks | 78 m | 47 m |
| 1 | jungle 537067520 | basalt, blocks | 39 m | 2 m |
| 1 | **downs 536674352** | chalk, blocks | 40 m | 38 m |
| 2 | jungle 537198560 | basalt, blocks | 40 m | 25 m |
| 3 | downs 536805376 | chalk, blocks | 27 m | 214 m |
| 4 | bird mountain 536805360 | basalt, blocks | 31 m | 24 m |
| 5 | **bird mountain 537067520** | basalt, blocks | 34 m | 10 m |
| 6 | bird mountain 536674323 | basalt, blocks | 26 m | 9 m |
| 6 | downs 536543248 | chalk, blocks | 38 m | 2.6 km |
| 8 | **cone 536674308** | basalt, blocks | 91 m | 14 m |
| 8 | cone 536674307 | basalt, blocks | 36 m | 3 m |
| 8 | bird mountains 536674304, -305, -306 | basalt, blocks | 40, 29, 26 m | 306, 108, 48 m |
| 9 | pines 536674320 | granite, blocks | 33 m | 378 m |
| 10 | cone 536281056 | basalt, blocks | 83 m | 64 m |

The three in bold were made. They are the nearest of each rock that also shows it: two basalts pass nearer (2 and 3 m) and one bird mountain by a metre, but they are lower. Home was left
alone, as asked, and so was the forest island, which has cliffs of its own.

**Bird mountains were basalt and are sandstone now**, for the sake of level ledges. That is a choice of mine; one word in `CliffsKept.PageOf` undoes it.

## The real place each should look like

| island | place | what was found |
|---|---|---|
| cone | Skaros, Santorini | a [250 m cliff of lava flows, each edged by a red band of oxidised rubble](https://media-podcast.open.ac.uk/feeds/s339-island-arc-magmatism/transcript/s339santorini4.pdf) |
| jungle, forest island | Kalaupapa, Moloka‘i | [1,101 m by the park's own words](https://home.nps.gov/kala/learn/nature/geology.htm); no thickness of a flow found. The Faroes' and Skye's are in `../1660-the-door-in-flows/` |
| downs, home | Møns Klint; the Seven Sisters | [up to 128 m](https://en.wikipedia.org/wiki/M%C3%B8ns_Klint); [14 to 79 m](https://data.jncc.gov.uk/data/118b87ed-d7dd-4ea0-99ad-36ed62d2eab0/gcr-v28-coastal-geomorphology-c4.pdf), [regular flint seams, some bands also in upright cracks](https://assets.sussexwildlifetrust.org.uk/Files/information-about-the-seven-sisters-and-seaford-head.pdf), [marl seams weathered into grooves](https://www.bgs.ac.uk/lexicon/lexicon.cfm?pub=SECK) |
| bird mountain | the Noup of Noss, Shetland | [181 m of red sandstone](https://www.nature.scot/doc/noss-nnr-visiting-reserve-leaflet), gannets on every ledge |
| thorn scrub, lodestone | Kalbarri, Western Australia | [red and white banded](https://www.wa.gov.au/organisation/geological-survey-of-western-australia/trace-fossils-of-the-tumblagooda-sandstone), over 100 m, [units of 0.5 to 2 m](https://www.cambridge.org/core/product/C2097EFAEE908B55117747F0A8CB17EE/core-reader), [dipping about 5 degrees](https://library.dbca.wa.gov.au/static/Journals/080052/080052-19.027.pdf) |
| pines (granite) | Lundy | [up to 120 m](https://lundy.org.uk/about-lundy/climbing), [joints widened by the sea into gullies](https://lfs-resources.s3.amazonaws.com/is/LFS_Island_Studies_Smith_Roberts-Geology.pdf) |
| organ pipes | Cape Raoul, Tasmania | dolerite columns; [about 300 m](https://en.wikipedia.org/wiki/Cape_Raoul), others say 180 |
| risen reef | Niue | [a raised atoll, its rim about 70 m, terraces cut by the sea, chasms and caves](https://ui.adsabs.harvard.edu/abs/2012Geomo.141..170K) |

All of it as a search gave it; the pages themselves were not read through. **Not found:** how far apart flint lines lie, in metres; the thickness of Noss's beds. **Not looked for:** salt, ice,
geode and glass. None of those, nor organ pipes, thorn, lodestone, moor or risen reef, had a cliff over 25 m on these voyages.

## How

- **`StoneLayers`** (`LandPlan/`) says of any place which layer it lies in, how far up it, which column, block or plate it belongs to and how far that stands back. `BrokenCliffs` asks it instead
  of its walls made beforehand. A layer's front is upright where the old face sloped, so the slope climbs in steps. Rock is only ever cut back, never added; heaps, fresh scars, ways up, the
  notch at the sea and what has no hold are as they were.
- **`LayerPage`**, a page a rock. In metres unless said; the Door itself keeps its own table.

| | basalt flows | chalk with flint lines | sandstone ledges |
|---|---|---|---|
| layer thick, and how much that varies | 15 (less on low cliffs), 0.8 of it | 9, 0.6 | 3.9, 0.95 |
| dip, a metre in | 22 | 50 | 17 |
| soft foot, and how far it is eaten back | 0.9 to 2.4, 1.6 | 0.2 to 0.45, 0.3 | 0.4 to 1.1, 1.3 |
| breaks in | columns 1.6 wide over half its height, a crooked mass above | plates 7.5 wide, through all layers | blocks 3.7 by 5, their own joints a layer |
| each layer back from the last | up to 4, and 0.5 more a layer | none: one sheer face | up to 2.4, 0.25 |
| noses, and gullies cut in | 3, 3.6 | 5, 3.4 | 3.8, 4.2 |
| fine dark lines | none | flints every 1.4 | bedding every 0.95 |
| water | dark runs; on a wet island a thread down some gullies | faint runs | runs |
| on a step | bushes, grass on the worn top | few | half as many, birds' white |

- **`RockLayers.hlsl`** paints by the same sums, compiled only with `_ROCK_LAYERS`; `StoneLayersTests` holds the numbers together. A new rock is a new page and a line in `CliffsKept.PageOf`.

## Costs

Sums a dot (`sums.mjs`), every branch taken; no texture is read. **Milliseconds on a card: not measured.**

| a pixel is | before | basalt | basalt, wet | chalk | sandstone |
|---|---|---|---|---|---|
| 0.4 cm (4 m) | 6,017 | 5,187 | 5,373 | 5,248 | 5,070 |
| 10 cm (95 m) | 4,446 | 3,616 | 3,802 | 3,677 | 3,500 |
| 1.1 m (1 km) | 1,275 | 1,040 | 1,226 | 1,214 | 910 |
| 4 m, low detail | 3,988 | 3,193 | 3,379 | 3,253 | 3,082 |

| faces of rock from | 600 m | 200 m | 40 m | the foot |
|---|---|---|---|---|
| basalt | 16,617 to 14,442 | 69,926 to 60,886 | 141,377 to 135,074 | 176,018 to 176,407 |
| chalk | 63,023 to 56,705 | 91,289 to 80,107 | 148,474 to 125,871 | 168,051 to 143,524 |
| sandstone | 52,402 to 54,974 | 87,465 to 93,183 | 193,106 to 208,366 | 221,168 to 238,239 |

**Sandstone costs 5 to 8% more faces**; the other two cost fewer but for the basalt's foot, which is level.

Raising: no new file, and nothing new on the game's own thread, which still lays what is made in slices of 1.2 ms (`BrokenCliffsStep.SliceMs`). On the worker, one thread of a cloud machine, the whole island (the two finer from a share of the chunks):

| before, now | the plan | all at 4 m | all at 2 m | all at 1 m | all at 0.5 m | slowest chunk at 0.5 m |
|---|---|---|---|---|---|---|
| basalt | 1.5, 1.4 s | 0.7, 1.2 | 1.1, 1.4 | 6.1, 7.6 | 81, 89 | 325, 594 ms |
| chalk | 2.1, 2.0 s | 4.2, 5.6 | 3.3, 4.3 | 59, 54 | 696, 1,091 | 426, 612 ms |
| sandstone | 1.2, 1.1 s | 1.8, 2.0 | 1.7, 2.3 | 18, 24 | 334, 456 | 389, 500 ms |

The two finest are made only round the player, a chunk at a time. **So the worker has more to do**, half as much again at worst (chalk at 0.5 m): a fine chunk comes in a little later. Six sums a
crossing find which way a face looks; four would do, and that is where I would save first.

## Strangers

Two agents told nothing, shown the noon pictures from the raft.

| | rock | where | how high, and by what | in truth |
|---|---|---|---|---|
| basalt | both: lava flows, columns, red soil between | Antrim; also Skye, the Faroes, Iceland | 80 to 120 m, 90 m: the flows, the columns, the lone tree | 91 m |
| chalk | both: chalk with flints | Dover, the Seven Sisters, Normandy | 30 to 50 m, 35 m: the trees on top | 40 m |
| sandstone | both: thick jointed sandstone | Orkney, Caithness; one unsure, for the white hill | 25 to 40 m, 25 m: the beds and the boulders | 34 m |

## Not right yet, worst first

- **Sandstone from 200 and 600 m is a wall of masonry:** square blocks, joints that do not run on from bed to bed. Close by it is the best of the three.
- **White shards** stand in the bird mountain's face near the top, as they did before.
- **The chalk's fresh scar** is a jagged hole with grey folded plates, where chalk leaves a clean white face. Dark slivers stick out along some joints.
- **The flint lines are ruled:** too many, too even; and one whole layer is paler, with a hard edge, like a tidemark.
- **From far the basalt's columns** are grooves that fade into blank rock, for the shape has none beyond 130 m. The red soil is on every step alike.
- **Turf** hangs over the rim in torn triangles, and the cone's green heap runs to the waterline. Old, and partly the bench's flat green.
- A lone pyramid of rock stands before the jungle's wall (sheet 7).
- No broken-off columns: the first ones hung by a thread in the drawn skin, so they were left out.
- Granite, organ pipes, risen reef, salt, ice and the rest keep the old blocks.

## Again

```sh
dotnet build core/Experiments/E1660Flows -c Release
dotnet core/Experiments/E1660Flows/bin/Release/net8.0/e1660flows.dll voyage 1        # the cliffs a voyage passes, half a minute
dotnet core/Experiments/E1660Flows/bin/Release/net8.0/e1660flows.dll cost 8:536674308
node core/Experiments/E1660Flows/pictures.mjs <out> 8:536674308 --hours 12.4,17.6 --fine     # PLAIN=1 before it: as it was
node core/Experiments/E1660Flows/sums.mjs
```

# The second round

In every sheet **left is the first round, right is now**, from 600, 200 and 40 m and from the foot: sandstone at [noon](8-sandstone-second-noon.jpg) and [evening](9-sandstone-second-evening.jpg), chalk at
[noon](10-chalk-second-noon.jpg) and [evening](11-chalk-second-evening.jpg). Basalt is the same to the byte (the cone laid by the old tool and the new, from 200 and 40 m). Drawn by the sea bench, not seen in Unity.
What the first part of this page says of chalk's and sandstone's numbers, and its "Not right yet", is of the first round.

## What was wrong, and what was done

- **Sandstone was masonry** because each bed had joints of its own. Now the joints run through every bed (`LayerBreak.Buttresses`): uneven, about 6.4 m apart, many of them flush; one in five is a cleft about 1.2 m wide, one in six
  a geo about 3.6 m wide and 6 to 10 m deep, cut only across the face. About two beds in seven are soft and weather back into one long notch. Red, ochre and grey come bed by bed, with lines about 1.9 and 0.42 m apart, and the brow is worn round.
- **Chalk:** a fresh fall is one smooth hollow down to the foot, with a fan half as tall again, and the sea before it is milky. Flint lines lie 0.6 to 2.3 m apart, some in pairs, and break off. No paler layer; no soft seams in the shape, which
  were the little triangles along the foot and the dark slivers.
- **The white shards** were neither snow nor droppings: they were pieces of the island's own ground, white crags on a bird mountain, set in the face wherever the old ground was firm. The same fault hung the turf in triangles. Turf is now only what lies on
  the old ground, ends at the rim, and is not left in specks; the curtain that hides seams no longer shows through the face. On a bird mountain what grows on a ledge is dry grass, not the crags' white.

## What was found of the real ones

[Orkney's flagstones lie in cycles of 5 to 10 m](https://earthwise.bgs.ac.uk/index.php/Middle_Old_Red_Sandstone_of_Orkney); [Hoy's sandstone is nearly level, with upright joints the sea has opened into cliffs and stacks](https://earthwise.bgs.ac.uk/index.php/Upper_Old_Red_Sandstone_of_Orkney);
[Noss's cross-bedded sets are up to 1.8 m](https://geoguide.scottishgeologytrust.org/page/6872). As a search gave it; the pages were not read through. **Not found:** the thickness of single beds, how far apart the joints or the flint lines are, how far a fall of chalk runs out: those numbers are the brief's, or mine.

## Costs

| sums a dot | old blocks | chalk, first round, now | sandstone, first round, now |
|---|---|---|---|
| 0.4 cm (4 m) | 6,017 | 5,248, 5,262 | 5,070, 4,974 |
| 10 cm (95 m) | 4,446 | 3,677, 3,691 | 3,500, 3,414 |
| 1.1 m (1 km) | 1,275 | 1,214, 902 | 910, **1,037** |
| 4 m, low detail | 3,988 | 3,253, 3,269 | 3,082, 2,985 |

| faces of rock from | 600 m | 200 m | 40 m | the foot |
|---|---|---|---|---|
| sandstone: old blocks, first round, now | 52,402, 54,974, 49,021 | 87,465, 93,183, 80,476 | 193,106, 208,366, 187,163 | 221,168, 238,239, 213,571 |
| chalk: old blocks, first round, now | 63,023, 56,705, 52,391 | 91,289, 80,107, 73,518 | 148,474, 125,871, 112,535 | 168,051, 143,524, 127,716 |

On the worker, one thread of a cloud machine with other work beside it, the whole island at 0.5 m, blocks and now: sandstone 246 and 333 to 424 s, slowest chunk 302 and 559 ms; chalk 657 and 714 s, 483 and 387 ms. **The sandstone's finest chunks still take the worker
a third to two thirds longer** than the blocks' (the first round's a third).

The milky sea is a variant of the sea's shader, so with no such scar near nothing is asked; its own cost while on, and any milliseconds on a card, are not measured.

## Strangers

Four, told nothing, shown the noon pictures from 600, 200 and 60 m. The first two saw a sandstone with evener joints; one said of it at 200 m "at first glance yes; on a second look, no", so it was changed (joints flush or uneven, the worn brow, rubble of the cliff's own colours).
The last two saw what is here:

| | rock | where | how high | did somebody build this? | in truth |
|---|---|---|---|---|---|
| sandstone | both: sandstone, one "Old Red" | both: Orkney, Caithness | 50 to 60 m; 40 to 60 m | no, six times of six; "at a glance it could be yes" at 600 m | 34 m |
| chalk | both: chalk with flints | both: Dover, the Seven Sisters, Étretat | 30 to 40 m; 30 to 50 m | no, six times of six; the hollow at 600 m "like a church doorway" | 40 m |

## A moving eye

Twelve frames from 600 to 100 m, each laid on the one before, and how much of the fine drawing did not fit (0 the same, 1.4 nothing alike): sandstone 0.82 on average, the old blocks 0.85, chalk 0.72. No line was seen to crawl. The great jumps are where a finer rock comes in, about 550 and 140 m off, as with the old blocks. Drawn without smoothing, 45 m a step: a real eye's
small steps are for the builder with Unity.

## Not right yet, worst first

- **From 600 m** both are flattest. The chalk's hollow is a pointed arch of a few flat sides there, for the rock is 4 m coarse; the sandstone's geos are hard black slots, and some stop halfway.
- The long notch in the sandstone comes in at about 140 m; farther off it is only painted.
- Turf has no thickness; the flint lines are paint alone.
- Hardly any surf at the foot, which every stranger missed; nothing by the sandstone to tell its size, and all guessed it too high.
- The bird mountain's hilltop is blank white in the bench.
- On **basalt** the turf still ends in triangles, for its look was not to be touched: `turfToTheRim` on its page would mend it.

# Two more rocks: granite and organ pipes

**Left the old blocks, right now**: granite at [noon](12-granite-noon.jpg) and [evening](13-granite-evening.jpg) (world 9's pines 536674320, 33 m, the one a voyage passed), organ pipes at [noon](14-organ-pipes-noon.jpg) and
[evening](15-organ-pipes-evening.jpg) (world 4's 537722960, 46 m where measured, higher behind).

**Why these two:** of ten worlds' islands with no page (`e1660flows often 10`), 153 of 236 granite ones and 85 of 159 organ ones are over 40 m high; geode 59 of 155, fungus 33, ice 12, the rest five or fewer. Risen reef has 3 of 268 and salt none, so geode comes before both.

| | jointed granite (Lundy, Land's End) | organ pipes (Cape Raoul) |
|---|---|---|
| parted | joints 5.4 m apart through everything, sheets 8 m thick, every edge worn round by 1.5 m; clefts, geos to 11 m deep | columns 2.5 m wide in one layer 90 m thick, so they run from foot to top; bays 6 m deep |
| rock | grey and faintly pink, no bands, lichen, a broken dark line at a sheet's edge | warm grey, dark runs, a little of the birds' white |

[Three sets of joints part Land's End's granite into blocks, and its cliffs are castellated](https://webapps.bgs.ac.uk/Memoirs/docs/B01677.html), as a search gave it, not read through; Cape Raoul is above. **Not found:** how far apart granite's joints are, how wide the Cape's columns are: those numbers are mine.

| sums a dot | old blocks | granite | organ pipes |
|---|---|---|---|
| 0.4 cm (4 m) | 6,017 | 4,855 | 5,177 |
| 10 cm (95 m) | 4,446 | 3,283 | 3,606 |
| 1.1 m (1 km) | 1,275 | 921 | 1,030 |

| faces of rock from | 600 m | 200 m | 40 m | the foot |
|---|---|---|---|---|
| granite, blocks and now | 6,255, 6,823 | 13,110, 14,365 | 57,138, 63,973 | 77,116, 85,719 |
| organ pipes, blocks and now | 145,516, 111,167 | 264,944, 200,611 | 388,036, 287,543 | 471,634, 361,335 |

**Granite costs 9 to 12% more faces** than its blocks, for the round edges; organ pipes a quarter fewer.

**Strangers,** two new ones, told nothing, at 600, 200 and 60 m. Granite: both granite, Land's End; 20 to 30 m, by the trees (is 33). Pipes: both columnar basalt, Staffa, the Giant's Causeway or Iceland; 40 to 60 m (is 46). Did somebody build this: no, twelve times of twelve;
nearest to yes, the granite's level courses at 60 m and the pipes' level ledge at 600 m.

**Not right yet, worst first:** the pipes' upper slope from afar is a cloth with wavy lines drawn on it, for no column stands there beyond 130 m; granite's blocks lie in rows like loaves near by; a smooth fin at the granite's right end; a white patch on the pipes' skyline, not looked into. No moving eye was drawn for these two.

# All of it in one branch

The five rocks, the high Evening Door (`look/1660-how-high-the-door-is`) and the rule that no stone hangs (`bugfix/stones-in-the-air`) are one code, and `-cliffs-in-layers` is on for everybody (`AllNew`).
**The join kept the look:** [the Door from 3 km in the evening](16-the-door-joined-evening.jpg) (beside the high Door's own file: the same but for grains) and [granite from 400 m](17-granite-joined-400-m.jpg), drawn by the bench.
The islands were made larger on the other line, so world 9's granite and world 4's pipes are other cliffs than in sheets 12 to 15 (40 and 67 m tall).

- **`rock.bin` is baked from the joined code:** 5.3 MB, 16,087 stones, nothing of 4 m3 or more without a hold (the largest 3).
- **The arch's foot:** a shelf of stubs stood out over the weathered flow under the sea and hung there. The stubs go down to the sea's floor now, 2 m and more under water.
- **The baker** stops at the bar the test sets (4 m3); before, it chased smaller crumbs for ever, each cut loosing others. It keeps each round's skins (`skin-Round*`). Six squares by the arch were skinned with the new
  foot on falls kept from before it, so a bake from nothing will differ there by a few stones.
- **The test's reading:** the whole arch, 152,513 m3, once counted as hanging, at one laying of the metre cubes of four; at the others it is held. `DoorStanding.Fallen` asks a piece of over 500 m3 at two more layings.
- **Worlds 1 to 20 in their layers:** nothing hangs. Four loose stones of 1 m tipped by a centimetre, so big stones on layered rock lie 9 cm deeper (`SinksInLayers`).
- Beside a worn gorge the cliffs keep their layers and the gorge its own colours: one more form of the cliffs' shader, `_ROCK_GORGE_LAYERS`.

**Not right yet:** two slits of sky show through the Door's wall right of the arch from 3 km, as they did in the high Door's own file. The curator's points on the Door's birds (flocks, no salt) and its haze below middle detail were not part of this and are open.

# Granite near by, the pipes from afar, and geodes

- **[Granite from 60 m](18-granite-steps-60-m.jpg):** each block has level joints of its own height (`LayerPage.steps`), one line in some five is missing so blocks are twice as wide, and three pairs in ten are one block twice as high. No rows of loaves.
  Steps of 0.7 of a layer's play left 2 m3 hanging on world 1; 0.5 leaves nothing.
- **[The pipes from 600 m](19-pipes-heads-600-m.jpg)** (old paint above, new below): on the worn brows the joints were drawn in plan, which is the cloth. Column heads step down now, a lit top and a dark drop each: paint alone, for this page alone.
  The white patch on their skyline is no fault: it is the island's own ground, "bird-white rock".
- **[Geode](20-geode-60-m.jpg)** (`LayerPage.GeodeCrust`), the sixth rock.

**What a geode is in life:** a hollow in lava, lined from the outside in with green celadonite, agate, clear quartz and last amethyst ([Ametista do Sul](https://geoscienceinfo.com/visit-to-ametista-do-sul-brazil/), in a flow 40 to 50 m thick);
the largest of Uruguay's Catalán flow are [under 7 m](https://www.scielo.br/j/bjgeo/a/mMQ3WJHyNcyMDV44SMLPBqM/?lang=en). The one a person can stand in is Pulpí's, in limestone and lined with gypsum: [11 m3, crystals up to 2 m](https://en.wikipedia.org/wiki/Pulp%C3%AD_Geode).
As a search gave it; the pages were not read through. **Not found:** how thick the rind and the agate are.

**What was made of it:** dark crust in great uneven blocks with clefts and geos; hollows 3 to 10 m across, lopsided, in two of five cells of 14 m, open where the face cuts them; crystals to 2.3 m grown inward, 1.5 m wide; round each mouth a green rind and a pale banded
rim; violet inside, brighter where light falls in. Farther than 130 m the hollows stay and the crystals are paint.

**Not right yet:** the crystals are blunt pyramids, for the finest rock is half a metre coarse; a hollow that only just meets the face is a small ringed eye; light does not pass through a crystal. The violet line on every ledge and along the brow was the island's own ground; it is gone (`docs/research/looks/the-evening/`).
No strangers were asked, no moving eye was drawn, and the sums a dot were not counted for these three.
