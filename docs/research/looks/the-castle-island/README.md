# The island with the Japanese castle, first round (#1823, brief 523)

![Before people and after, from the same place](before-and-after-people.jpg)

A granite island, some 700 m across, made land first in plain C#: rock, 12,000 years of water, the forest; then the people who came for the spring, the rice and the shrine, and last the castle and the
cherry groves. One walks all of it in a browser page of one file, by the game's step, door and height. **It is not in the game yet**; what that takes is at the end.

**To walk in it:** `node tools/castle-page/make.mjs`, then open `tools/castle-page/out/the-castle-island.html` (9 MB, needs no server; it is not kept in git). Buttons for fifteen places, for the hour, for low
water, for the island before people. Stand still at the pond's edge for three seconds and the koi come.

## Twelve pictures

| | |
|---|---|
| ![](01-from-the-sea-morning.jpg) 1. From the sea, morning | ![](02-sea-gate-morning.jpg) 2. The sea gate, 16 m high, morning |
| ![](03-sea-gate-low-water-noon.jpg) 3. The same at low water, noon | ![](04-low-way-morning.jpg) 4. The low way under the cherries |
| ![](05-rice-terraces-morning.jpg) 5. The rice and its channel, the castle over it | ![](06-red-gates-noon.jpg) 6. The high way, noon |
| ![](07-shrine-noon.jpg) 7. The mountain's shrine | ![](08-pond-noon.jpg) 8. The pond |
| ![](09-castle-noon.jpg) 9. The keep from its court | ![](10-top-storey-noon.jpg) 10. From the top storey |
| ![](11-pond-lanterns.jpg) 11. The pond by lantern light | ![](12-street-lanterns.jpg) 12. The village street by lantern light |

Besides: [from three kilometres](from-3km.jpg), [the hall open through the storeys](hall.jpg), [the koi](koi.jpg).

## What is right

- **Every place can say why it lies there** (`CastleIslePlan`): the landing on the one sheltered beach, the pond where the cold spring water once warmed for the rice, the shrine where the sea gate, the bay
  and the summit lie in one line, the groves along the pilgrims' way because of the shrine. The fields follow the ground's contours; none is a rectangle; the water comes in at the top and steps down.
- **It can be walked, held by 17 tests:** every way both ways, no dead end, nothing in a walking line, level bridges and paths, every door in and out, every storey of the keep, the raft and
  its mast through the sea gate at high water and feet to it at low, the koi, the groves in flower from the foot up.
- **It is light:** at most about 379,000 triangles in the views measured near by (the landing is the dearest), about 100,000 from three kilometres, where all that is built is one shape of 1,400.
- **Windows can draw the page:** all 11 of its shaders pass the compiler of Windows (`tools/walk-page/windows.mjs`, from `feature/walk-page-third`).

## What is not

- **The light, the sea, the haze and the materials are the page's own stand-ins, not the game's.** The brief asks for the game's own; only the leaf sheet is painted by the game's code. The sea near by reads as painted streaks (pictures 1 and 2).
- **From 3 km the outline and the pale castle read, the red gate is a dot.**
- **The frame rate on a real graphics card is not known.** It was only drawn by a software card here.
- **No people live there**, and the deer and herons stand still. There is no sound.
- **The far trees** are few cards each and look like stars on the bare headlands (picture 2).
- **The outer ends of some fields** run out in ragged grass against the rock when seen from high above; from the ways one does not see it.
- **The pond's boulders** are smooth and plain close to.

## The rounds, and the worst three of each

| Round | The worst three | What was done |
|---|---|---|
| 1 | Things vanished when one stood inside them; the grass was poison green; the blossom grey and coarse | The near limit taken away; the grass darkened toward olive; the blossom painted finer and paler |
| 2 | Ragged banks in the village; a milky pond that mirrored nothing; terrace walls straight and speckled | Plots levelled with walls; the pond clear with a true mirror; walls on the contour, stone or grassed |
| 3 | Rock like crazy paving; rooms too dark; gables sticking through walls | Granite in long joints; light let in by the lattices; the gables cut to the roofs |
| 4 | Far trees as single star cards; lamps glaring; trees hiding the castle | Five levels a tree; lamps dimmed and warmed; the slopes under its walls kept open |
| 5 | Spikes along the channel; spiky field ends; over 400,000 triangles at the landing | The channel laid as a stone trough; the edges cut finer; the levels drawn in |
| 6 | Bald headlands; plain sand at low water; rings like wood grain on smooth banks | More pines; wet, rippled sand with pools; a jump in the rock's roughness taken out |
| 7 | Broken strips of bank lying in the rice water; koi heaped on one spot, and a grass skirt in the sea under the landing; shallows with straight sides, and open slits in the top of every boulder | Each bank cut exactly along its own line; the koi keep apart, sand under the landing; the shelf's edge made uneven; the boulders closed |

## What the game needs to take it

1. **A place in the world and a switch,** off by default and then costing nothing; the module (`Boat.CastleIsle`) compiles for Unity already and nothing uses it.
2. **Its stuffs given the building kit's materials** (`CastleStuff`: stone, tiles, plaster, boards, paper, mats), and its ground the game's sand, rock and grass.
3. **Its plants through the game's leaf path,** each a material kept as a file, or a build leaves them out.
4. **What is firm** (`CastleSolid`) made into colliders, and the far shape handed to the far view.
5. **A tide, if the walk to the sea gate is wanted.** The page's low water, 1.9 m down, is a button. Without one the gate is for sailing through only.
6. **Koi and petals** stepped by the game's clock; sound; people.

**For the curator:** the module's rows in `tools/work/modules.txt` are written by this branch, though that file is yours; please confirm or change them.

Where it is: `unity/Assets/Boat/Scripts/CastleIsle/` (its `CLAUDE.md` says the order), `core/Tests.Castleisle/`, `core/Experiments/E1823/` (packs the page), `tools/castle-page/`.

**Two of the tools' tests are red on this branch,** the ones asking that every named doc and tool path is there. Most of the names were missing before it; this branch adds `tools/walk-page/windows.mjs`, as the
erosion page and the fresh city's page do, until `feature/walk-page-third` is joined.
