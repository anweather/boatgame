# The cliff city of the birds: its region

Describes: the `cliff` theme's `biomes` and `forms` in `CityThemes.cs`, the `birdmount` and `organ` entries in `Biomes.cs`
and `Natures.cs`, `CityRegions.cs` (the fading rule) and the `regions 1` tool's table.

## The ground it fits

The theme's fit is its biome's weight times its landform's (`CityTheme.Fit`):

| Biome (id) | Weight | | Landform | Weight |
|---|---|---|---|---|
| Bird mountain (`birdmount`, its home) | 1 | | Spires | 1.2 |
| Organ pipes (`organ`) | 0.9 | | Mesa | 1.1 |
| Wind moor (`moor`) | 0.5 | | Ridge | 1 |
| Rust (`rust`) | 0.4 | | Dome | 0.9 |
| Ice (`ice`) | 0.4 | | any other | 0.6 |
| Geode (`geode`) | 0.3 | | | |
| Smoking cone (`cone`) | 0.3 | | | |

Why: the city needs a high, steep face to cut its galleries into and birds to live from. The bird mountain has the most
cliff of any (`cliffShare` 0.7) and the birds; the organ pipes have more cliff still (0.85) and gannets and puffins on the
column ledges. Spires and mesas give tall faces; a low rolling island gives none, hence 0.6.

## What its island gives

From the bird mountain (`birdmount`), its home biome, by the field guide's names:

- **Plants:** tussock grass (ground cover, on low, mid and high ground), low scrub (under it), scurvy grass on the beach
  and cliff ("greens against scurvy"). The island's growth is saltbush.
- **Stone:** guano-white rock on the cliffs ("white with droppings; reeks"), burrow earth on the low ground ("a foot goes
  through into a burrow"), basalt boulders on the beach.
- **Animals:** the gannet ("a million of them on the ledges"), the puffin ("in the burrows"), the booby ("nests on the
  flats"), the skua ("takes eggs and chicks"; its sign "a dark bird diving at your head"), the rat ("came off a wreck;
  eats eggs"), mackerel ("shoals the gannets dive on"). Roaming: booby, frigatebird, tern; fish: anchovy, skipjack.
- **Creature of myth:** the roc ("nests on the summit; carries off seals"; its sign "a shadow that covers the whole island
  for a moment"; it gives a roc feather), only on strange islands (from strangeness 0.55).
- **Goods:** guano, feathers, seabird egg. **Wreck:** a guano clipper. **Signs from the sea:** "every bird at sea flies
  here at dusk", "the smell". Its oddity: "a million birds; their guano makes the village's gardens grow".

On the organ pipes (seed 1's Fan): hazel, bracken, sea pink and sea campion; basalt pebbles ("ring when knocked
together"), hexagon columns, column tops ("a pavement of hexagons"); puffin, gannet ("dives like a dropped spear"), fulmar
("spits oil if you come near its nest"), rabbit, grey seal ("sings"), sea eagle, otter, mackerel. Goods: seabird egg,
samphire, guano. Oddity: "hexagon columns that boom like a drum when the swell hits them".

## Its region and the fading rule

Every island looks to one great city (`CityRegions`): the nearest across the sea, or the nearer end of a sea lane within
8 km, an archipelago whole. Its share is its distance to the city over how far, on that bearing, the next city's region
begins. By the share a town takes after the cliff city:

| Share | What it keeps of the cliff city |
|---|---|
| under 0.35 | its plan (galleries on a face where there is one), its house, roof, colour and mark |
| 0.35 to 0.55 | its house (a front closing a room in the rock), its roof, colour and mark |
| 0.55 to 0.75 | its roof (the rock itself, a turf lip over the door), its colour and mark |
| 0.75 to the edge | its colour (white-streaked rock and dark doorways) and its mark (the gannet) |
| at the edge (two cities within a fifth of each other) | the plan of the nearer, the roof of the farther |

A town's materials are always its own biome's. So a hermit on a pine fell near the cliff city cuts no rooms into the rock
but whitens his doorway and hangs a gannet over it.

## An example: seed 1's Fan

Fan is seed 1's fifth city: a Large Mesa of Organ pipes at square (14,5), 89.0 km from home, 459 m across and 83 m high,
one beach, cliffs 0.96 of its shore. 161 islands look to it. Its materials are the organ pipes', not the bird mountain's:
walls of column tops, frames of hazel, roofs of column tops, panels of hazel, footings of column tops.

Its nearest settlements (from `regions 1`):

| Settlement | Square | Biome | Kind | Distance | Share | Takes |
|---|---|---|---|---|---|---|
| Kelotath | (14,4) | organ | hermit | 5.9 km | 0.14 | plan, house, roof, colour, mark |
| Kedun | (15,6) | whalefall | hermit | 7.9 km | 0.09 | plan, house, roof, colour, mark |
| Fata, Kelik | (13,4) | ashgarden | hermits | 8.1 km | 0.22 | plan, house, roof, colour, mark |
| Ketapak | (13,6) | organ | hermit | 9.0 km | 0.11 | plan, house, roof, colour, mark |
| Pego | (12,3) | organ | hermit | 16.6 km | 0.45 | house, roof, colour, mark |
| Pogok | (16,2) | birdmount | rookery town | 20.7 km | 0.55 | house, roof, colour, mark |
| Zesek | (11,3) | pines | farmstead | 21.2 km | 0.51 | house, roof, colour, mark |
| Neri | (16,1) | salt | hermit | 23.9 km | 0.62 | roof, colour, mark |
| Talor | (7,6) | moor | hermit | 42.3 km | 0.84 | colour, mark |
| Viduse | (6,7) | pines | farmstead | 50.3 km | 0.97, at the edge with Rik | plan (cliff), roof (chalk), colour, mark |

Pogok is worth a visit: a rookery town on a true bird mountain, the cliff city's own way of building in its home stone.
