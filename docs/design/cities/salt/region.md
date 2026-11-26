# The white grid: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`, the salt pans' entries in `Biomes.cs` and `Natures.cs`,
`CityRegions.cs` (`PlanBelow`, `HouseBelow`, `RoofBelow`, `EdgeWithin`) and the `regions 9` tool's table.

## The ground it fits

How well the white grid suits an island, from the code (a theme's fit is its biome's weight times its landform's):

| Biome | Weight |
|---|---|
| Salt pans (`salt`, its home) | 1 |
| Thorn scrub (`thorn`) | 0.7 |
| Glass dunes (`glass`) | 0.7 |
| Risen reef (`dryreef`) | 0.6 |
| Palm isle (`palms`) | 0.4 |
| Mangrove maze (`mangrove`) | 0.3 |
| Green downs (`downs`) | 0.2 |

| Landform | Weight |
|---|---|
| Shelf | 1.2 |
| Crescent, Mesa | 1 |
| Rolling, Caldera | 0.9 |
| Dome | 0.7 |
| any other | 0.5 |

Why: a grid wants flat, dry, low ground, where a dike a hand high decides where the water stands. The salt pans' peak
is 3 to 18 m, its radius 140 to 380 m, its forms the shelf, the caldera and the crescent; it is warm (0.8) and dry
(0.1), so the sun dries the pans. The theme lays no terraces (`terrace` 0) and has no shipyard (`shipyard` false).

## What its island gives

From the salt pans' entries (the field guide's names):

- **Ground:** white salt sand on the beach (0.94, 0.92, 0.88), salt crust low (0.92, 0.90, 0.90), crystal ridges mid,
  gypsum dunes high, and the lake of pink brine (0.86, 0.50, 0.58).
- **Plants:** date palm (canopy, 10 to 20 m, gives dates), saltbush (understory, 0.5 to 1.5 m), glasswort (ground,
  0.1 to 0.3 m, gives glasswort for glassmaking).
- **Stone:** white salt sand, salt crust (crunches like thin ice; its edges cut), salt pillars, gypsum crystals (clear
  blades you can see through).
- **Animals:** flamingo (pink flocks on the pink lake), avocet (sweeps the brine), brine shrimp (turns the lake pink),
  sand gazelle (drinks at the one spring), salt lizard (white as the crust), sand fox (takes lizards and eggs; its
  sign, tracks circling the flamingo colony), falcon (stoops on the avocets; its sign, the flock lifting all at once).
- **Creature of myth:** the salt wyrm, on strange islands only (from 0.7 strangeness): it swims through the crust like
  water and hunts the sand gazelle; its warning sign is the crust cracking in a long line at night.
- **Fish:** mullet. **Goods:** salt, pink pigment, brine shrimp. **Wreck:** the salt barge.
- **Its oddity:** a pink lake in a white island; salt keeps fish from rotting.

## Its region and the fading rule

Every island looks to one great city (`CityRegions`): the nearest across the sea, or the nearer end of a sea lane
within 8 km of it, an archipelago whole. Its share is its distance from the city over how far, on that bearing, the
next city's region begins. A settlement takes from its city by the share:

- under 0.35: the city's plan (a little grid of dikes), its house, roof, colour and mark;
- under 0.55: the house (the square courtyard house), the roof, the colour and the mark;
- under 0.75: the roof (flat, with a windcatcher), the colour and the mark;
- beyond: only the colour (white on white) and the mark (the square windcatcher), out to the region's edge.

At the edge (where the next city's region begins within 1.2 times the town's own distance from its city) a town takes
its roof from the neighbouring city instead. A town is always
built of its own island's materials, never the city's: a mangrove village in the white grid's region builds in
mangrove, square and white-washed, with a windcatcher on a flat roof.

## An example: Nineduk, seed 9

Seed 1 has no white grid; seed 9 does. **Nineduk**, the white grid, on a Large Crescent of Salt pans at square
(9,-5), 62.5 km from home; 33 islands look to it. Its island is 399 m across (x1.1), its peak 10 m, one beach, no
cliffs and no reef. 833 people.

Its nearest settlements, from the `regions 9` table:

| Settlement | Biome | Kind | Distance | Share | Takes |
|---|---|---|---|---|---|
| Ramuk | cone | hermit | 8.7 km | 0.35 | plan, house, roof, colour, mark |
| Polol | mangrove | village | 12.7 km | 0.12 | plan, house, roof, colour, mark |
| Sugoth | salt | hermit | 18.3 km | 0.60 | roof, colour, mark |
| Rarul | dryreef | hermit | 21.6 km | 0.91 | colour, mark |
| Suvas | ashgarden | hermit | 28.7 km | 0.61 | roof, colour, mark |
| Moho | thorn | hermit | 35.2 km | 0.53 | house, roof, colour, mark |
| Pene | bamboo | farmstead | 35.4 km | 1.00 | colour, mark |
| Powata | mangrove | hermit | 36.4 km | 0.73 | roof, colour, mark |

At the region's edges its roof reaches into its neighbours': Ripal (glass) and Penovath (salt), Karas's, take the
grid's roof at the edge with Nineduk, and so does Nehoth (palms), Sus's.

The other seeds of 1 to 10 that hold a white grid (`themes 1 10`): seed 3's Niri (thorn, Mesa, 20.2 km), seed 8's
Magoth (thorn, Dome, 52.1 km), seed 10's Topath (thorn, Dome, 64.7 km). On thorn scrub it builds in that biome's own
stone and plants (`CityMaterials.For`).

See also [materials](materials.md), [plan](plan.md), [the compendium](../README.md).
