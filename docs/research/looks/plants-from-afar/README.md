# Plants from afar are the plants they are close by (25 December 2026)

The user, over the Valley Island: "when you're the middle distance plants are just like cones that turn into better plants as you get closer." They were cones: [picture 1](1-valley-shore-the-cones.jpg), top.
Every picture shows before, now, and the same view with every plant in its whole form, which is what it should look like. Drawn by the ashore bench with the game's own shaders. **Nothing here was seen in Unity or in motion.**

| | what to look at |
|---|---|
| [1](1-valley-shore-the-cones.jpg) | the Valley Island's beach shrubs without the drawn-edge leaves (`-not cut-leaves`, or low detail): the cones |
| [8](8-one-shrub-near-middle-far.jpg) | the same shrubs from 20, 60 and 150 m, the far ones through a longer lens |
| [2](2-home-cape-noon.jpg), [3](3-home-cape-low-sun.jpg) | home's cape at noon and by a low sun: the yellow-green diamonds are bamboo again; trunks, forks and colour are the tree's |
| [4](4-valley-thickets-noon.jpg), [5](5-valley-thickets-low-sun.jpg) | the valley's thickets from 70 m, noon and low sun, taken anew for the second round from another place than the first; 5 has the first round's pointed heaps on top |
| [9](9-thickets-at-45-70-120-200-m.jpg) | thickets at 45, 70, 120 and 200 m, noon and low sun, beside the whole plant |
| [6](6-forest-island-from-a-raft.jpg) | the forest island from a raft 900 m from its middle |
| [7](7-valley-from-above.jpg) | the Valley Island from 60 m up: its bushes were not drawn at all past 220 m |

## Which failed worst, and why

Every form of every plant was drawn small, at the size it takes over at, beside the plant itself, from eleven sides (`ashorelaid.dll levels`). The worst that stand in numbers:

| plant | where | its far form was | kept of its outline | off in colour (of 255) |
|---|---|---|---|---|
| bamboo, past 130 m | home | three diamonds on stalks | 35% | 48 |
| beach shrub, almond, hibiscus, croton | the Valley Island and every shore, without the drawn-edge leaves | cones, green plates, a dark lump | 24 to 57% | 5 to 67 |
| dwarf ohia, beach hibiscus | hilltops, stream banks | two crossed boards; upright green boards, twice too big | 33 to 44% | 24 to 64 |
| ironwood, the great uncut tree | home | diamonds; no limbs | 43%, 68% | 20, 9 |
| candlenut, hill tree | home, thousands | one crown for all shapes, too light | 50 to 55% | 12 |
| forest bush | forest island | one dark lump | 56% | 70 |
| bushes, thickets, screwpines | the Valley Island | **whole to 220 m, then nothing**: dear, and a pop | - | - |

Why: each far form was shaped by hand, on its own, and never set beside its plant. At the Valley Island there was a second fault: 1,275 thickets of 1,464 triangles each drawn whole.

## What was done

- **A far form is made from the plant itself** (`Look/PlantAfar`): its leaves gathered in heaps, one of its own leaves grown to answer for each heap, on its own trunk. No new texture, shader or material. The bench tries some twenty to forty ways for each and
  writes the best down (`Look/PlantAfarKept`, 625 lines of numbers; `node tools/ashore-bench/afar.mjs`). A way that costs more triangles or covers more dots than before pays for it.
- **Bushes and screwpines** are whole to 45 m, then a form of 39 or 40 triangles to 500 m; thickets have two (below). The shore's few trees are drawn to 2.6 km, the island's own line, where they stopped at 1.5 km.
- **No square changes at a stroke:** the plants of a square go over in four lots, strung out over a tenth of the distance either side of the line (13 m either side at 130 m), each lot by the dither there was.
- **The tropical almond** was a bare pole from the side even close by, for its flat sprays vanish edge on. They are tilted a little now, near too.

## The second round: the thickets

The first round's thicket was a no: seen from 70 m it was pointed, smooth-sided heaps. Each heap had been answered by one clump of six sides with a point on top. Now nothing is made up: `PlantAfar.Seen` looks at the thicket from thirteen sides
and keeps **its own faces that are seen most**, for most of its 1,464 lie inside it or behind another. So the round heaps, the leaves that stick out and the dark between them are the thicket's.

| thicket | from, to | triangles | its outline kept | light and dark inside it, off by (of 255) |
|---|---|---|---|---|
| first round | 45 to 500 m | 60 | 82% | 11.7 |
| **now, middle** | 45 to 110 m | 280 | 98% | 3.9 |
| **now, far** | 110 to 500 m | 150 | 92% | 5.0 |

Measured from eleven sides at the size it takes over at (`ashorelaid.dll levels --only "plant Thicket"`; `patches` is the new column).
Two views from 22 m up toward the thickets, both dearer than the one in the table below: **432,000 to 81,000** and **399,000 to 58,000** triangles of plants. The first round's rows for the thickets in the table below are no longer right: 70 m at the new place
is 484,000 to 123,000. A square of thickets is one more draw where it has both forms. Bushes and screwpines are as in the first round.

## What it costs

Plants only, at 1080 lines; dots are the area its faces cover, seen or not.

| view | triangles | draws | dots |
|---|---|---|---|
| home's cape from the water | 746,000 to 756,000 (+1%) | 36, 36 | -9% |
| the same, more of the hill | 885,000 to 909,000 (+3%) | 42, 42 | -9% |
| forest island from a raft | 363,000 to 325,000 (-10%) | 7, 7 | -23% |
| Valley Island, 22 m up off the beach (first round) | 167,000 to 32,000 (-81%) | 11, 11 | +6% |
| Valley Island, thickets at 70 m (first round) | 182,000 to 46,000 (-75%) | 15, 17 | -17% |
| **Valley Island from 60 m up** | 1,600 to 8,000 | 6, 11 | 6,000 to 12,000 |
| **the same from 160 m up** | 1,700 to 3,300 | 6, 10 | 3,000, 3,000 |

**The last two are over the tenth,** and "thickets at 70 m" is by two draws: the bushes that were missing are there now. Beside the isle's ground (840,000 triangles) it is under one in a hundred, but it is four or five draws more.
On the processor a square now changes in four small steps for one, so its list is sent to the card on more frames as one walks: not measured, there is no Unity here.

## Checked

The core's Look (169) and Land (250) tests and 101 of the islands' (the planted islands, home as planted, the big island, the animals' landing, the kept fingerprints: nothing has moved its place) are green; all 68 assemblies compile as Unity would; the lint ends
"no errors". Some older tests were changed, since they held a far form to the hand-made one before it: they hold it to its own plant now (`CutPlantsTests`, `IslandPlantShapesLeafedTests`), or count with the old forms (`TrueCrownsTests`, `WindCushionTests`).
No shader was touched. The rest of the core's tests were not run.

## Left

- **To see in the game:** the change of forms while moving, and `Islands`' cost lines while flying over the Valley Island at full speed.
- "I saw the tree pop into the village" may be the shore's trees, which came in at 1.5 km; I could not tell which tree it was.
- Home's candlenuts show larger leaves than they have if one looks through a glass (picture 2).
- An island's own trees without a drawn-edge leaf still stop at 1.5 km, as before.
- The bushes and screwpines of the Valley Island are nearly black against the sun from any distance, near too: their leaves are lit from one side only (`PlantStand` does not ask for `_LitAlike`). Not touched, since it changes the near look.
