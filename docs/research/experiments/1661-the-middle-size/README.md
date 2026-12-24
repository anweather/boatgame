# #1661: the cliffs' middle size

Between the blocks of three metres and the grain of two centimetres there was nothing. Now there is. In every sheet **before is above, now below**, from the same eye. Drawn by
the sea bench: the rock's paint is the game's own shader; trees, bushes, ground, water at the foot and the light on the land are stand-ins. Nothing here was seen in Unity.

1. [From the beach, 15:00](1-from-the-beach.jpg), [110 m off at noon](2-noon.jpg), [600 m](3-from-the-sea.jpg), [three metres from the wall](4-a-hands-reach.jpg).
2. [The Evening Door from its landing](5-door-landing.jpg), [its fresh scar and heap](6-door-fresh.jpg).
3. [Evening](7-evening.jpg), [a grey day](8-grey-day.jpg).
4. [The bird cliffs at noon, a trial](9-bird-cliffs.jpg): not in this branch's game, only as [a patch](bird-cliffs-trial.patch) on `look/1709-bird-cliffs`.

## How

- **`RockMiddle.hlsl`**: three sets of cracks part the stone into courses about half a metre high (some two or three grown together) and blocks one to two metres long; a second set, a quarter
  the size, in patches. Each block stands a little proud or back, leans a little, and may have a corner bitten off. The same sums give the turned normal, the shade under what
  stands out, the dark of the joint, earth on the small ledges. The courses bend with the broad noise, so they are no masonry. Near a hand the cracks fray and the stone is pitted.
- **In shape** (`BrokenSkin`, the skins of 1 m and half a metre): edges are bitten back by up to 0.42 m here and there; a lone cube standing out, or a hole one cube wide, is tidied away.
- **Shade where blocks meet** (`CliffPiece`): the lip of an overhang takes light from outside, its inner corner less; earth and moss lodge in the dark places.
- **The dark star** was a pit, not a gap: the scar's hollow was cut through an old hollow behind the wall, and the corners of the blocks round it met over the hole. Rock behind a scar's
  floor is now always whole (`BrokenCliffs.At`). `NoWayIntoTheRockTests` found 8, 15 and 4,350 such places on home and two made islands before, none now.
- **Real rock, for the sizes:** limestone beds of [10 to 40 cm on the Gardesana road's falling cliffs](https://nhess.copernicus.org/articles/26/6469/2026/nhess-26-6469-2026.pdf) (as a search gave it, the paper itself not read);
  the bands across basalt columns [several to a few tens of centimetres](https://www.physics.utoronto.ca/~nonlin/preprints/GM_JGR08.pdf). No source found gave the joints' spacing in centimetres.

## Costs

Sums a dot, counted in the compiled shader with every branch near that distance taken (the paint reads no texture, before or now). Distances for a 60 degree lens on a 1080 screen, face on.

| a pixel is | from about | home before | now | the Door's rock before | now |
|---|---|---|---|---|---|
| 0.4 cm | 4 m | 3,932 | 5,992 | 4,768 | 6,781 |
| 3 cm | 28 m | 3,240 | 5,295 | 3,887 | 5,900 |
| 10 cm | 95 m | 2,896 | 4,421 | 4,441 | 5,924 |
| 20 cm | 190 m | 2,811 | 3,607 | 4,321 | 5,085 |
| 35 cm | 330 m | 2,473 | 3,269 | 3,893 | 4,657 |
| 70 cm | 650 m | 1,676 | 1,693 | 3,532 | 3,534 |

So half as much again close by, off from about 420 m. The Door's columns do not pay it, only its lumps. **Milliseconds on a card: not measured.**

Triangles of rock: home from the beach 361,534 to 365,693, from 110 m 269,461 to 271,291, from 600 m 119,473 to 119,467, by the wall 399,711 to 407,344. The Door's shape is as it was, with 4,501 more
stones (16,094 to 20,595), all on three places: most from the bay's wall, 25,060 to 30,360 faces of stone, the way up 20,474 or so to 21,088. `rock.bin` 5.8 MB as before.

## Strangers

Two agents told nothing, before the last change to the near paint. From the beach: "the middle of the cliff could pass at a glance", "the weight, shadow and old-against-fresh contrast are believable"; the
smallest thing seen, cracks of 2 to 5 cm. 110 m: "close behind", the smallest 10 to 30 cm. A hand's reach was the worst: "cracks drawn on in pencil", "plaster"; the pits and the frayed
cracks were made after that, and no stranger has seen them. Both, unasked by us, would not stand or moor under the pale scars.

## Not right yet, worst first

- **The Door's upper rock** still reads as "mud", "draped cloth", with dark wedges "bitten out of clay": that is its shape, and paint does not mend it.
- **Its columns read as planks**: flat strips, few showing their ends or their many sides.
- From 600 m home's blocks are "shards" stuck on; joints do not run on from one great block to the next in shape, only in paint.
- One row of teeth is left under the overhang at the top left of `2-noon.jpg`, smaller than it was.
- The foot meets the sea in a straight clean line; home's heap lacks truly big stones.
- A fallen block is made solid in Unity's half (`ScarStones`), which compiles and has never been run.

## Again

As `../1661-old-scars/README.md` says. The Door's fresh stones: `e1660door strew <kept folder> 0.5 <out> <folder with the rock.bin of before>`; twice on the same file lays them twice.
