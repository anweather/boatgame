# The ground somebody has trodden for forty years

Behind `-trodden-ground`, off. Pictures, before on the left, 1920 x 1080 from 1.7 m looking ten degrees down, are in `pictures/`; all again:
`node tools/kit-bench/scenes.mjs docs/design/studies/trodden-ground/views.json <folder> --fine 1 [--trodden]`.

![the ships' landing](pictures/7-lashed-ships-landing-noon.jpg)

**See first:** `7-lashed-ships-landing-noon`, `3-bone-village-wet`, `1-home-square-noon`. Then `8-home-square-in-the-games-own-shader`: the
same square by the game's own `Land.shader`, without its houses.

## Twenty things that lie or show on such ground, and why

**Only one photograph was got**, [puddles on a bridleway](https://commons.wikimedia.org/wiki/File:Muddy_Puddles_-_geograph.org.uk_-_728680.jpg)
(Andy Beecroft, CC BY-SA 2.0): Wikimedia Commons and Openverse turned this machine away for too many requests, again after long waits. From it:
pale silty water, a ragged rim of coarse stones, a sheen on the packed middle, grass lush to the edge. The rest of this list is from
general knowledge and wants holding against photographs.

| | Thing | Why | Made |
|---|---|---|---|
| 1 | a smooth dark lane from each door to the fire and the well | everybody takes the same line | yes |
| 2 | crumbs and small stones beside it | feet kick them aside | yes |
| 3 | mud round the well, a runnel out of it | buckets slop | yes |
| 4 | two planks over that mud | nobody likes wet feet | yes |
| 5 | dark drips from the well to the doors | full pails | yes, faint |
| 6 | soot, black ends and a heap of ash to one side of the fire | it is raked out | yes |
| 7 | shells and husks round the seats | people eat there | yes |
| 8 | chips, bark and split ends at the wood pile | the axe | yes |
| 9 | straw at the stack, and a trail of it to the beasts | an armful sheds | yes |
| 10 | scales and small bones under the fish rack | gutting | yes |
| 11 | floats, sinkers and rope's ends where nets are mended | dropped | yes |
| 12 | keel grooves, rollers and weed at the landing | boats are hauled | yes |
| 13 | feathers, droppings and scratched hollows | hens and geese | yes, the scratches weak |
| 14 | a stone before the door, a hollow behind it | the first step | yes |
| 15 | a dark fan beside the door | the washing water | yes |
| 16 | nettles, moss and tufts at every wall's foot | no foot goes there | yes |
| 17 | sand blown against the windward wall | the lee keeps it | in the map, weak to the eye |
| 18 | a line of drips under the eaves | the roof's rain | yes, seen when wet |
| 19 | cracked plates where a puddle dried | clay shrinks | yes |
| 20 | a barrow's one groove, two hollows at a bench, one under the swing, red petals under the tree | the same place each time | yes |

Not made: hoof and foot prints, a dog's hollow, a child's drawing in the dust.

## How it is told

A place's plan says it (`TroddenPlaces`: pieces by their names, houses by their use, ways, fences), never dice. One map a place holds four
things: how trodden, how dark or pale, how much fine litter, how hollow. The shader reads it once. The loose things are twelve shapes.

## Where the teeth came from

1. **On the bench**, the stepped pale plates: wet shore was chosen a square of the mesh at a time (12 cm). Now by the height of each
   pixel, for every place, switch or no switch. The streaks were grain painted into the ground's picture and smeared at a slant: with the switch on the
   grain is made in the shader.
2. **In the game**, on sand: the path kit draws a dark ragged line "under the grass's edge" even where there is no grass. With the switch on it is drawn
   only where grass is, on every island's paths. Off, as before.
3. Not mended: the teeth of far hills against the sky (`3-bone-village`) are the bench's coarse far ground.

## The rounds

![the rounds](pictures/the-rounds.jpg)

1. Green stones, straw too bright, a dotted pattern from imprecise numbers far from the map's corner, bare plates past the paths.
2. A hash that repeated along diagonals made stripes. Cracks were a clean net, tufts stood in rows.
3. Puddles were ribbons; water, straw and chips now trail between the places they go to. The ground could be told from its work.
4. In the game's own shader the earth was too dark and pebbles lay on the lawn; both mended. The loose things cost 36,000 triangles: cut to 15,000.
5. Lanes from each door to the fire and the well; no puddle on a slope over 13 to 20%.

## What it costs

| | before | after |
|---|---|---|
| texture reads in the land's pixel | 27 | 28 |
| sums in it, every branch counted | 13,142 | 14,485 |
| the map | none | 0.3 to 1.6 MB a place |
| loose things, the worst sight, all round | none | 15,438 triangles in 21 draws (`chalk-village`); the home village 10,081 in 21 |

No time was measured: that needs a build. A small machine can leave out the bits first.

## Where the bench and the game differ

- The bench's settlements are drawn by the kit's light over a painted ground, **not by `Land.shader`**; only `TroddenGround.hlsl` and the bits are the
  game's own there. The home square was also drawn by `Land.shader` itself (`tools/sea-bench`, `--beach village`), without houses, bits or grass.
- In that shader the ground is paler and less stony than on the bench. Trust that picture for colour.
- Puddles mirror only the sky on both. In the game it is the sky's soft light, on the bench its picture.
- In the game only the starting village has this ground: the other places here are not drawn in play at all.

## What still gives it away

- Puddles do not mirror houses or people. Far ones are flat white.
- The ships' village foreground is still emptier than a real one; hen scratches, drips and blown sand are too faint to read.
- Larger loose stones look like cut blocks. The fine straw is one length.
- Nothing is pressed into the ground's shape: grooves and hollows are shade and water only.
- "The first landfall" was read as the nearest farmstead on the game's own world (`bone-farmstead`); no place has that name here.

## What a builder with Unity does

1. Compile: `Land.shader`, `GroundLookStep`, `TroddenBitsStep`. None has been compiled by Unity.
2. Switch off: the golden views as they were (here one picture by the old shader and the new, no pixel different).
3. `-trodden-ground -home-village-made`, the home fire at 12:00 and 17:00: does the grass (`Grass.shader` does not read the map) stand in the lanes?
4. The bits: the right colours, facing up, gone past 18 m without a visible pop; frames a second looking down, with and without.
5. Rain: nothing sets `TroddenLook.Wet` yet. Hand it the towns' rain (`WetWeather`: soak, puddles, drying) when that branch lands.
