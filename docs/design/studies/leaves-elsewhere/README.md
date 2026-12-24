# The other islands' woods with a drawn edge (#1709, `-cut-leaves`)

Home's leaves were cut from a sheet of pictures first (`../cut-leaves-soft-flames/`). Here every other planted kind of island gets the same: a sheet of eight pictures in its own plants' colours,
and its trees, bushes and bank plants made of a few cards out of it. In every pair the left is as it is, the right with the switch.

| Look at | |
|---|---|
| `pines-*.jpg`, `jungle-*.jpg`, `mangrove-*.jpg` | from the landing, the wood's edge, inside it, and the view from the height; morning, noon, dusk |
| `other-islands.jpg` | green downs, thorn scrub, dry reef, ash garden, high moor, palm isle, smoking cone, at noon |
| `from-the-sea.jpg` | 300 m, 1 km, 2 km and 3 km, and the far shape taking over |

An eye steps clear of what stands there, so where a new plant is wider the two views of a pair can stand a few metres apart (downs, moor, dry reef, palm isle).

## What makes each island's look, worst first (before)

| Kind | What one sees from the beach and the sea | What was wrong | Now |
|---|---|---|---|
| pine fells | red pines on the skyline, heather, creepers on the banks | needles as flat green kites, trunks as pipes, heather as pink crystal on purple lumps, creepers as green pebbles, ledges as black shards | cut |
| mangrove | the crowns over the mud, stilt roots | green boulders on spider legs, trunks sawn off in the air | cut |
| cloud jungle | great trees, tree ferns, creepers | crowns as dark lumps, ferns as scraps of paper, creepers as turtles | cut |
| dry reef | the fans up the slope | sheets of plastic on sticks | cut; the corals are plain still |
| ash garden | rings of flowers | eight-sided plates in the air | cut |
| high moor | heather, standing stones | pink spearheads | heather and banks cut; its cotton grass and rushes plain |
| green downs | oaks, bluebells | green cushions with loose card | oaks, hawthorn, gorse, bracken cut; flowers, grass and the vanes plain |
| thorn scrub | flat-topped thorns | green surfboards | thorns and bushes cut; jar trees plain |
| smoking cone, palm isle | tree ferns; hibiscus | layers of paper plates | cut; the fan tree and the lilies plain |
| bird mountain, organ pipes, bamboo | tussocks; bare banks; canes | little of their look is leaf cards | banks and ferns cut; the rest plain |
| the valley, the near isle, the fjord | palms, home's shore plants | drawn by home's own stands (`PlantStand`, `FloraStand`), not an island's | **not done here** |
| ice, glass, salt's crusts, whalefall, giant, mushrooms, lantern moss, geode, rust's trees | stone, crystal, caps | their look is not leaves | left |

## How it is made

- **Seven sheets** (`World/IslandLeaves.cs`): fells, jungle, mangrove, downs, warm, dry, reef. A plant names a picture, never its place. 2048 x 1024, 2.8 MB packed with its smaller copies.
- **Painted and packed on a worker** (`Kit/IslandSprayPaint.cs`, `Kit/BlockPacked.cs`), in 0.4 to 2.1 s here, when the island is first drawn. The start waits for nothing: until its sheet is ready an island shows its
  plain plants. **Two sheets at most** are held, the nearest islands' (`World/LeafSheetsHeld.cs`); an island past those, and low detail, show the plain plants. Painting takes about 45 MB of memory for that second or two.
- **A trunk is on the sheet too:** its bark wraps round it, so a whole tree is one mesh and one draw.
- **Nothing that stands moved.** The rules, animals, sounds, saves, trails and solid trunks read the plain plant as before; only the drawing changed (`IslandPlantShapes.Leafed`).

## Fewer plants

A tree is still one for one: trunks are solid. Of the low plants one drawn stands for several, a third wider: heather 1.8 of today's, bilberry 2, bank creeper 1.7, bracken 1.4. The pine island draws 9,546 plants in place
of 14,365, the moor 21,797 of 30,698.

## What it costs

Triangles of plants, the dearest of twelve ways looked at five eyes (`ashorelaid.dll counts --cut-leaves`), in thousands:

| Kind | Near | Middle | Far | All |
|---|---|---|---|---|
| pine fells | 22, now 11 | 263, now 73 | 1, now 0 | 283, now 75 |
| cloud jungle | 33, now 17 | 259, now 99 | 0 | 270, now 106 |
| mangrove | 24, now 21 | 205, now 164 | 16, now 4 | 231, now 186 |
| green downs | 34, now 26 | 260, now 176 | 50, now 25 | 326, now 219 |
| high moor | 23, now 12 | 346, now 131 | 2, now 0 | 368, now 135 |
| smoking cone | 22, now 20 | 241, now 114 | 95, now 33 | 323, now 147 |
| thorn scrub | 27 | 145, now 132 | 45, now 16 | 207, now 151 |
| palm isle | 43 | 326, now 265 | 149, now 103 | 420, now 332 |
| dry reef | 37, now 22 | 495, now 289 | 329, now 184 | 848, now 468 |
| ash garden | 22, now 12 | 385, now 245 | 26, now 22 | 426, now 272 |
| bird mountain, organ pipes, bamboo | about the same | 2 to 8% less | less | 2 to 8% less |

Pixels, at 1920 x 1080, every plant in view (`layers.py`):

| | Layers over a pixel | Pixels worked out, by blocks of four |
|---|---|---|
| inside the pine wood | 3.0, now 4.9 | 2.87 M, now 5.72 M |
| inside the jungle | 4.0, now 5.1 | 3.43 M, now 4.86 M |
| among the mangroves | 3.9, now 6.8 | 2.79 M, now 4.80 M |
| the downs from the landing | 4.7, now 6.2 | 2.23 M, now 3.48 M |

So a third to a quarter of the triangles in the pine wood, the jungle and the moor, and one and a half to two times the pixel work everywhere. **That is a count; no graphics card has timed it.** The pine wood is the one to time.

## From the sea

Trees went out at 1.5 km. With the switch they are drawn to 2.6 km, and the island's far shape, which had no trees at all, holds the crowns of every tree over 5 m (`LandPlan/PlantedCrowns.cs`, about 0.1 s of a worker for an
island). On the pine island one passes for the other at 2 km. **On the jungle it still shows:** the far shape is a cloth over the crowns, so its woods look thicker and darker than the near ones.

## What strangers said

Four, told nothing, the two versions unnamed and in mixed order, twelve places each. **All four chose the new plants at all twelve** (dry reef grudgingly: "neither belongs on a lawn").

| | As it is | Now |
|---|---|---|
| pine wood | "green kites on poles" | "a pinewood above a beach. I'd walk there" |
| mangrove | "robot spiders with green boulders on their heads" | "mangroves, right away" |
| jungle | "a jungle made from a craft kit" | "a real jungle"; one's best of the twelve |
| thorn scrub | "flat green surfboards" | "African savanna, believable" |
| moor | "pink plastic spearheads" | "Stonehenge country"; one's best of the lot |

**What kind of country?** The same answers from all: a Highland glen, a Scots or Baltic pine coast, Queensland or a Pacific island, a tidal mangrove shore, East Africa by the sea, southern England or Brittany in May,
Orkney, Namaqualand in flower, New Zealand's or Hawaii's volcanoes, and "a coral reef with the water drained".

The first three saw an earlier round. They named the bark "crazy paving", trunks with no roots, ferns "like flat cards" and creepers sticking out of the bank; all were made anew, and the fourth stranger's three worst things
were not plants but for the reef's: **the bare painted ground under them**, the reef's fans, and paths "like a rug". Said by all four: the better the plants, the worse the smooth ground looks.

Changed since the fourth looked, and seen by no stranger: the oak's trunk top, the climbers' places, the far crowns, and home's new light in the leaves (its last change, a darker heart to a crown, came after these pictures).

## What the pictures do not show as the game does

No wind, one shadow map, 2 x 2 samples, a stand-in sea. A plant changes level at its own distance with no cross-fade. The change from plain plants to cut ones when a sheet comes was not seen.

Draw them again: `node tools/ashore-bench/bench.mjs draw 1 537067584 <folder> --plants --cut-leaves --eyes landing,by14-RedPine,by10-Birch,top,sea300,sea2000,farsea2000`, without `--cut-leaves` for as it is; the other
islands' seeds and keys are in `../ashore/README.md`. A sheet alone: `dotnet tools/ashore-bench/build/laid/ashorelaid.dll sheet Fells <file.f32>`.
