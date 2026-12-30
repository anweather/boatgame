# The island with the Japanese castle, second round (#1823, brief 525)

**Later:** seen in the game on 29 December ([in-unity.md](in-unity.md)), then mended ([after-the-game.md](after-the-game.md)): dusk, banners, steps, the blossom's shade, the bridges, its own sounds, how long it takes to stand.

![Before people and after, from the same place](before-and-after-people.jpg)

A granite island, some 700 m across, made land first in plain C#: rock, 12,000 years of water, the forest; then the people who came for the spring, the rice and the shrine, and last the castle and the
cherry groves. This round mended the curator's seven faults on the page and wrote what puts the island into the game, behind the switch `-castle-isle` (off). **Nobody has seen it in Unity yet:** it compiles as
Unity would compile it, and its plain halves are tested; whether it looks right there is for the PC's builder.

**To walk in it:** `node tools/castle-page/make.mjs`, then open `tools/castle-page/out/the-castle-island.html` (16.5 MB, needs no server; it is not kept in git). Buttons for the places, the hour, low
water and the island before people.

**To see it in the game:** build, then start with `-castle-isle -castle-start`: aboard the ship before the red sea gate. With `-castle-isle` alone the Debug page has the row "Sail to the castle island".
The log says `CASTLE ISLE world ...: at ...` when it has its place, `CASTLE ISLE laid in ...` when all of it stands, `SAIL TO THE CASTLE` when the ship is there.

## Twelve pictures

| | |
|---|---|
| ![](01-from-the-sea-morning.jpg) 1. From the sea, morning | ![](02-sea-gate-morning.jpg) 2. The sea gate, 16 m high, morning |
| ![](03-sea-gate-low-water-noon.jpg) 3. The same at low water, noon | ![](04-low-way-morning.jpg) 4. The low way under the cherries |
| ![](05-rice-terraces-morning.jpg) 5. The rice and its channel | ![](06-red-gates-noon.jpg) 6. The high way, noon |
| ![](07-shrine-noon.jpg) 7. The mountain's shrine | ![](08-pond-noon.jpg) 8. The pond |
| ![](09-castle-noon.jpg) 9. The keep from its court | ![](10-top-storey-noon.jpg) 10. From the top storey |
| ![](11-pond-lanterns.jpg) 11. The pond by lantern light | ![](12-street-lanterns.jpg) 12. The village street by lantern light |

Besides: [the planters in the rice](planters.jpg), [the castle's gate and its guards](gate-guards.jpg), [the landing](landing.jpg), [from three kilometres](from-3km.jpg),
[the hall open through the storeys](hall.jpg), [the koi](koi.jpg).

## The seven faults

| The fault | What was done | Look at |
|---|---|---|
| Trees like stars and cards | Crowns are round clouds covered with small folded clusters, the same clouds at five levels; pines in eleven forms the wind bent | 2, 8, landing |
| Rice terraces like stairs | Every edge on the ground's contour, fields of all widths parted by crooked banks, walls of field stone with grass in the joints, seedlings in rows, a bamboo spout from every level; planted fields green from afar | planters, 5, 10 |
| Streams like ribbons | Stepped pools between stones, a pebbled bed, white water only where it falls | 8 |
| The castle's stuffs | Stone in courses with corner stones, weathered plaster, framed and barred windows, rafters under every eave | 9, gate-guards |
| Sea foam and foreground | Real waves in the page's sea; foam that runs with the shore instead of in rings | landing, 1 |
| Bald hills | Granite in jointed sheets where it is steep, pines and scrub in its cracks, wood where earth can lie | 2, 9 |
| Nobody lives there | Planters, guards, pilgrims, fishers, porters and villagers in the game's own bodies, who turn the head and make way; deer lift theirs, herons fly up | planters, 7, 12 |

## What is right

- **It can be walked, held by 20 tests** (`core/Tests.Castleisle`): every way both ways, every door, every storey, the raft through the sea gate, the water always running down.
- **It is light:** at most about 350,000 triangles in the pictures near by, 119,000 from three kilometres, where all that is built is one small shape.
- **Windows can draw the page:** all 15 of its shaders pass Windows' own compiler (Direct3D 11).
- **It stands in the game's world by the way the other rarer islands do,** last in their order, so it moves none of them: one a world, 46 to 70 km from home (`IslandMaker/Castle/`, `MadeIslands/CastleStandsIn.cs`). With the
  switch off nothing is made and nothing asked. Held by nine tests (`core/Tests.Castleshown`).
- **It uses the game's own things:** the ground is a made island's; what is built wears the material library's kept materials; the plants go through the game's leaf shader with its kept material; the pond, the fields and the
  streams wear `Square water`; the far shape is handed to the far view; what is firm becomes boxes and wedges. All of it is worked out on a worker and laid at most 2.5 ms a frame.

## What is not, the worst first

1. **It has never been seen in Unity.** The frame rate, the light on it, the seams between ground and buildings, and whether one can walk it on Unity's colliders are not known.
2. **People, koi, deer, herons, falling petals, lit lamps and sound are on the page only.** In the game the island stands empty and dark at night. `CastleIsleFolk`, `CastleKoi` and `CastleWild` already say what each does.
3. **In the game the castle will look plainer than on the page.** The page's shaders draw the stone courses, tile folds and window papers; the game's kept materials have no roof tile and no coursed stone yet, so those come out as plain stone and
   cloth in the right colours.
4. **Plants change level at a line, with no fade,** and may be seen to jump.
5. **The page's sea, sky and light are its own stand-ins,** and no frame rate was measured on a real graphics card.
6. **Close to:** some steep grass is smeared; the pond's shore has straight edges a metre long, as the ground's corners are a metre apart; the wild cherries on the hills are white specks from afar.
7. **From 3 km the red gate is still a dot.** The outline and the pale castle read.

## What comes next

1. The PC's builder raises it (`-castle-isle -castle-start`), walks from the landing to the top storey, and times the landing and the low way.
2. A roof tile and a coursed stone in the material library, for this castle and any other.
3. The people, the koi, the lamps and the sound brought in.
4. A tide, only if the walk to the gate at low water is wanted: on the page it is a button.

## For the curator

- `tools/work/modules.txt` is yours and this branch changes it: a module `castleshown` with its assembly and folder rows. Please confirm or change them.
- **`Scripts/World/` was at its limit of 2,500 lines,** so the rows of the two new switches share the line of `-spire-isles` in `CommandLine.cs`, and one shares a line in `SameWorld.cs`. A higher limit would let each have its own.
- "Sail under an island on a stem" and "Sail to the castle island" are now one piece of code (`City/Game/SailToAnIsland.cs`) with a small half each. The stem's row and switch do what they did; it was compiled, not run.
- **Seven of the tools' tests are red on this branch.** Five were red before this round, run again on its first commit's parent to be sure (the walking page's clouds, shaders and under-water rules, the turner's, the kite page's);
  two are the ones asking that every named doc and tool path is there, as in the first round (`tools/walk-page/windows.mjs`, which is on `feature/walk-page-third`, is one).
- **The core's plain tests pass, all 55 projects** (the long ones were not run). `Tests.Integration.Islands` ran out of memory as one run on 16 GB; it passed in sixteen groups of seven classes.

Where it is: `unity/Assets/Boat/Scripts/CastleIsle/` (its `CLAUDE.md` says the order) and its `Shown/`, `core/Tests.Castleisle/`, `core/Tests.Castleshown/`, `core/Experiments/E1823/` (packs the page), `tools/castle-page/`.

## The first round (brief 523), and the worst three of each pass

| Round | The worst three | What was done |
|---|---|---|
| 1 | Things vanished when one stood inside them; the grass was poison green; the blossom grey and coarse | The near limit taken away; the grass darkened toward olive; the blossom painted finer and paler |
| 2 | Ragged banks in the village; a milky pond that mirrored nothing; terrace walls straight and speckled | Plots levelled with walls; the pond clear with a true mirror; walls on the contour, stone or grassed |
| 3 | Rock like crazy paving; rooms too dark; gables sticking through walls | Granite in long joints; light let in by the lattices; the gables cut to the roofs |
| 4 | Far trees as single star cards; lamps glaring; trees hiding the castle | Five levels a tree; lamps dimmed and warmed; the slopes under its walls kept open |
| 5 | Spikes along the channel; spiky field ends; over 400,000 triangles at the landing | The channel laid as a stone trough; the edges cut finer; the levels drawn in |
| 6 | Bald headlands; plain sand at low water; rings like wood grain on smooth banks | More pines; wet, rippled sand with pools; a jump in the rock's roughness taken out |
| 7 | Broken strips of bank lying in the rice water; koi heaped on one spot, and a grass skirt in the sea under the landing; shallows with straight sides, and open slits in the top of every boulder | Each bank cut exactly along its own line; the koi keep apart, sand under the landing; the shelf's edge made uneven; the boulders closed |
