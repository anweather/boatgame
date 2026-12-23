# Painted, not built: the other towns as light and as rich as the lashed ships

What the lashed ships got (`quarters/hulks/light/`), for the stilts, the fjord town, the caps, the giant, the cliffs and home: what was many flat parts is
one skin with its parts painted on it. No Unity was here: all pictures are the kit bench's, and nothing has been compiled or drawn by Unity.

**Look first at** `stilts/needle-lane.jpg`, `home/dock-foot.jpg`, `caps/crawl.jpg`, `giant/main-street-night.jpg`. In every sheet the left column is the whole
town as it was, the middle one what a player was drawn until now, the right one what they are drawn now; noon, a low sun, dusk, and last a narrower look at
what stands farther off. One picture a town is before beside after at full size (`full-size-...`). `<town>.json` takes them all again.

## What it costs (triangles), before and now

| | Stilts | Fjord town | Caps | Giant | Cliffs | Home | Ships |
|---|---|---|---|---|---|---|---|
| Near | 1,050,000, 561,000 | 667,000, 319,000 | 2,575,000, 2,459,000 | 1,916,000, 1,197,000 | 727,000, 686,000 | 508,000, 366,000 | 647,000, 648,000 |
| Plain | 842,000, 474,000 | 513,000, 277,000 | 1,716,000, 1,641,000 | 1,487,000, 862,000 | 637,000, 608,000 | 416,000, 274,000 | 551,000, 552,000 |
| Middle | 485,000, 328,000 | 360,000, 200,000 | 697,000, 648,000 | 848,000, 413,000 | 513,000, 489,000 | 253,000, 131,000 | 342,000, 343,000 |
| Worst sight on foot (budget 150,000) | 143,800, 145,700 | 119,000, 98,100 | 140,600, 134,700 | 145,200, 138,900 | 141,200, 144,100 | 139,400, 140,600 | 138,200, 140,500 |
| Places where detail is cut to half or less | 71%, 4% | 0, 0 | 8%, 5% | 23%, 2% | 26%, 21% | 72%, 35% | 21%, 24% |
| Most draws in one look | 212, 213 | 264, 200 | 279, 275 | 552, 171 | 256, 237 | 119, 114 | 413, 298 |
| For feet, the whole town | 240,000, 146,000 | 189,000, 105,000 | 479,000, 225,000 | 186,000, 125,000 | 201,000, 148,000 | 80,000, 21,000 | 129,000, 129,000 |
| For feet, most within 60 m | 189,000, 110,000 | 63,000, 40,000 | 161,000, 103,000 | 99,000, 62,000 | 91,000, 71,000 | 80,000, 21,000 | 111,000, 110,000 |

Where a town has more than its budget its detail is drawn in until it fits, so the worst sight lies near 144,000 whatever is done; what the paint buys there is
that far less is drawn in. The draws at the one heaviest place went up in the stilts, the cliffs and home while the most anywhere did not.

**Asked for and not reached:** home is cut to half in 35% of places (asked: under a quarter), for its flame tree now keeps its leaves; the caps' whole footing
is 225,000 (asked: 150,000), though 103,000 is the most round a player; the worst sights have 3% to 10% to spare but for the fjord town's 35%.

## What one sees now that one did not, and what still gives it away

- **The stilts.** Walks have boards with pegs and grain where there was one bare slab; roofs are courses of leaf, not torn sheets with black boxes behind;
  jars, stools and baskets stay; posts wear weed and mussels to the tide's height; lime walls are muddy at the foot. *Still:* a roof's edge is a painted fringe
  on few faces, the leaf's courses are more even than they were, and signs lose their letters.
- **The fjord town.** Board and log walls keep every joint at any distance and have no gap to see through; slates and dry stone are laid. *Still:* turf roofs are
  flat olive when light (as before), and with an eye against a wall no board stands proud.
- **The caps.** The gills run to the stem on every cap, deep and dark, and the holes of sky in the Queen cap are gone; the root huts and plinths are coursed tuff.
  *Still:* a real blade meets a painted one near the stem; the washing is crumpled into few faces; the undergrowth keeps the town heavy near to.
- **The giant.** Great ropes have lay and strands; walls are woven; the roofs' scales no longer turn to plain sheets at 25 m. *Still:* only one scale in ten and
  those at the edges stand proud, so a roof from the side is smoother than it was.
- **The cliffs.** Beds, cracks and streaks on the rock, coursed white walls, flagged ways with their white edging, a boarded market. *Still:* from the sea the
  far headland and the stacks are thinned to big facets as before; the rock's painting comes round every 20 m.
- **Home.** The gate keeps its bands and shells, the path its stones, the tree its leaves near to and its scarlet from the sea; thatch has strands. *Still:* the
  thatch's courses are darker underneath and more even than the loose ones were; the tree's leaves are larger and fewer; fallen petals look dark.
- **All of them:** a painting is flat when a low sun rakes it, and a wide wall shows it again after 5 to 20 m.

## Two things found on the way

- **A plank is not drawn in its look's colour.** A kit skin carries no place on its texture, so every unpainted plank, board or mat shows one corner of its
  texture: fresh boards at 0.36 of the colour they are said to have, worn at 0.54, tar almost black, in the game as on the bench. The towns have always been
  seen so, and the paintings are matched to what is seen (`KitPaintings.Seen`); measured on the pictures most are within a tenth, at most a fifth. Whoever mends the
  texture's places will make every such wall two to three times brighter, and must then take `Seen` out.
- The grass ship's gangway is not walked for 17 m (`APersonWalksAllOfTheLashedShipsAndTheirRoute`), and the seven kept village meshes
  (`EveryVillagesDrawnMeshIsTheOneKept`) are not the ones kept. Both failed the same way before this.

## The page where one walks in a browser

It draws one flat colour a look, so none of this shows there until it carries places on a painting. The least it must take:

1. `TownLight`'s levels in place of its own thinner: they have the places already, and no gap opens in a wall.
2. **One picture a town:** `TownLight.Sheet.Pixels()`, 2048 wide and 2,200 to 6,700 high, a band a painting and a swatch for every plain look. `Sheet.Laid(skins)`
   gives each corner its place on it. The shader reads it repeating across and clamped up, in place of the look's colour. Half size is enough for a page.
3. If it keeps its own `SoupOf`: carry each corner's `uvs`, and never weld two corners whose places differ.
4. `TownFooting` for its body: hand rails stop it now, leaves do not.

## To take it again

- Pictures: `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/painted/<town>.json <folder> --thin`, then `tools/kit-bench/painted_sheet.py`.
- Counts: `dotnet run --project core/Islands -c Release -- towns-light <key> [sight | levels | feet]`. Tests: `PaintedTownsTests`, `KitSheetTests`,
  `HulkSkinTests`, `TownLightTests`, `TownsWalkedTests`.
