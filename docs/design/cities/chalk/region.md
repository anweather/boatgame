# The chalk city: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`, the `downs` entries in `Biomes.cs` and `Natures.cs`,
`CityRegions.cs` (the fading rule) and the `regions 1` tool's table.

## The ground it fits

A theme's fit is its biome's weight times its landform's (`CityTheme.Fit`). The chalk city's:

| Biome | Weight | Landform | Weight |
|---|---|---|---|
| downs (Green downs) | 1 | Rolling | 1.2 |
| moor | 0.6 | Ridge | 1 |
| pines | 0.5 | Dome | 1 |
| palms | 0.4 | Mesa | 0.9 |
| thorn | 0.3 | Shelf | 0.8 |
| bamboo | 0.3 | any other | 0.7 |
| jungle, ice, organ, glowmoss | 0.2 each | | |

Why it suits: rolling chalk country is gentle and dry underfoot, so one long street can climb straight from a harbour to
a hilltop at 1 in 12, with plots laid square to it. The downs give stone that splits (flint), stone that carves (chalk),
big stones for footings (sarsens), oak for frames and straw for thatch: everything a plot-and-street town needs, and the
timber a shipyard needs. Green downs are "an easy place to land" (the biome's `oddity`), with a 5% reef share and 30%
cliffs: the cliffs are white chalk.

## What its island gives

From `Biomes.cs` (downs) and `Natures.cs` (downs), by the field guide's names:

- **Grounds:** pale sand, meadow, sheep pasture, downland turf, white chalk (cliffs), mill pond, chalk track (roads);
  fields of wheat, barley, green crop, ploughed earth, hay meadow and flax in flower.
- **Plants:** oak (acorns, oak timber), ash (ash poles for oars), hawthorn (haws; the hedges), gorse, wildflowers
  (honey), downland grass, bracken, sea kale (greens).
- **Stone:** shingle on the beach ("rattles in the backwash"), chalk in the cliffs ("soft, white, stains the hands"),
  flint nodules low ("breaks to an edge sharper than a knife"), sarsen stones high ("grey, lichened, lying in the grass
  like sheep").
- **Animals:** skylark, buzzard, rabbit, hare, red deer (venison, hide), sheep (wool), fox (the one hunter: "a sharp
  musky smell and a scream at night"), mackerel; the biome's roams are sheep, hare and skylark, its fish mackerel and
  bass.
- **Creatures of myth:** none. The downs' strangeness is 0.03, the least of any city's ground.
- **Goods:** wool, grain, cheese, flax, cider. Wrecks: the grain barge. Signs from the sea: green hills on the horizon,
  smoke from farm chimneys, the smell of cut hay.

## Its region and the fading rule

Every island belongs to one city (`CityRegions`): the nearest across the sea, or within 8 km of a sea lane the nearer
end of it, an archipelago whole. Its share is its distance to the city over how far, on that bearing, the next city's
region begins. By the share a town keeps:

| Share | It takes from the chalk city |
|---|---|
| under 0.35 | the plan (one street and its plots), the house, the roof, the colour and the mark |
| 0.35 to 0.55 | the house (narrow, two floors, gable to the street), the roof, the colour, the mark |
| 0.55 to 0.75 | the roof (steep thatch), the colour, the mark |
| 0.75 to the edge | the colour (dark stone checked with pale) and the mark (the white horse) |
| at the edge (the two cities within a fifth of each other) | the chalk city's plan and the other city's roof |

A town's materials are always its own biome's: a pine-fells village near Rik builds its gable-end house of pine and its
own stone, but paints the white horse.

## An example: seed 1's Rik

From the `regions 1` and `city 1 3` tools: Rik is city 3 of seed 1, on a Large Rolling island of Green downs at square
(-2,3), 21.8 km from home; 55 islands look to it, and home looks to it (share 0.58; home keeps its own look). Its
nearest settlements:

| Settlement | Square | Biome | Kind | d | Share | Takes |
|---|---|---|---|---|---|---|
| Kepas | (-5,0) | palms | hermit | 26.9 km | 0.66 | roof, colour, mark |
| Tas | (3,3) | downs | farmstead | 28.5 km | 0.59 | roof, colour, mark |
| Moth | (2,6) | pines | farmstead | 28.9 km | 0.52 | house, roof, colour, mark |
| Sal | (4,2) | pines | farmstead | 33.9 km | 0.79 | colour, mark |
| Kek | (4,2) | pines | farmstead | 35.2 km | 0.86 | colour, mark |
| Woner | (4,2) | pines | farmstead | 37.3 km | 0.90, at the edge with Magoth | plan, the hulks' roof, colour, mark |
| Sukimel | (3,8) | moor | farmstead | 41.2 km | 0.68 | roof, colour, mark |

Seed 1 has no settlement near enough to keep Rik's plan but those at the edge with Magoth, the city of lashed hulks:
there a pine farmstead lays one street and its plots and roofs it with the hulks' sailcloth and plank.
