# The town in the caps: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`, the `fungus` biome in `Biomes.cs` and `Natures.cs`,
`CityRegions.cs` (the fading rule) and the `regions 4` tool's output (seed 4). The reasons given for the fit are proposed.

## The ground it fits

| Biome (code id) | Weight | Why (proposed) |
|---|---|---|
| Mushroom wood (`fungus`) | 1 | its home: the giant caps stand ready to be lived under |
| Lantern moss (`glowmoss`) | 0.8 | the glow it lives by grows there too |
| Singing bamboo (`bamboo`) | 0.6 | tall stems to hang bridges from |
| Jungle (`jungle`) | 0.6 | a high canopy and wet ground |
| Pine fells (`pines`) | 0.3 | a canopy, but dry and cold for caps |

Landforms: Dome, Twins and Caldera 1; any other 0.8. The town takes no earthwork, so it fits the ground's own humps.
On a biome that is not its home its materials come from that biome's own plants and stone (`CityMaterials.For`).

The mushroom wood (`Biomes.cs`): warm 0.55, wet 0.95, strange 0.65; landforms Dome, Caldera, Twins; its oddity "trees
are fungi, and at dusk the whole wood glows".

## What its island gives

By the field guide's names (`Natures.cs`, `Biomes.cs`):

- **Grounds:** lilac sand (beach), cap forest (low), spore moss (mid), puffball hills (high), rotten rock (cliff), milky pool (lake).
- **Plants:** giant cap (the canopy, 15 to 40 m; gives cap flesh, light as cork), puffball (1 to 4 m; spore dust),
  shelf fungus (0.3 to 2 m; tinder), glow moss (the ground, on low, mid and high ground), slime mould. The biome's growth
  list also names the lantern gill.
- **Stone:** lilac sand; soft tuff on the cliffs ("crumbles in the hand, full of spore tunnels"); spore-dusted boulders.
- **Animals:** spore moth ("clouds of them rise from the caps at dusk"), cap bat (roosts under the giant caps), giant snail
  (silver tracks up the stems), spore beetle (rolls spore balls), truffle boar (roots under the caps; boar hide), giant
  centipede (hunts the litter by night; its tell "a clicking of many legs in the dark"; it eats the snails and beetles).
  In the sea: the blind eel.
- **Creature of myth:** the walking cap, on islands from strangeness 0.65: "a mushroom that walks; herds the snails"; its
  tell "rings of caps that were not there yesterday".
- **Goods:** lantern cap, dye, spore flour. **Wrecks:** the overgrown hulk. **Warning signs:** spores glowing on the water
  at night; a sweet rot on the wind.

## Its region and the fading rule

Every island looks to one city (`CityRegions`): the nearest across the sea and the wrap, or the nearer end of a sea lane
within 8 km, an archipelago whole. Its share is its distance to the city over how far, on that bearing, the next city's
region begins. A settlement keeps, as the share falls:

| Share | What it takes from the town in the caps |
|---|---|
| under 0.35 | the plan: houses round stems, bridges, a ring |
| under 0.55 | the house: a round house under its own dome |
| under 0.75 | the roof: a dome, whatever it is made of |
| to the edge | the colour (red-brown caps, pale stems, a glow at dusk) and the mark (the glowing cap) |
| at the edge (the two nearest cities within a fifth of each other) | the plan of the nearer, the roof of the farther |

Materials are always the settlement's own biome's: a hermit on a rust island under a cap-shaped dome builds it of rust
island stuff.

## An example: Vidukin, seed 4

Seed 1 has no town in the caps; the studies used seed 4. Vidukin stands on a Large Twins of Mushroom wood at square
(-13,-9), 95.4 km from home; 29 islands look to it, the fewest of seed 4's five cities. Its region from `regions 4`:

| Settlement | Biome | Kind | Distance | Share | Takes |
|---|---|---|---|---|---|
| Tanor | fungus | hermit | 24.8 km | 0.56 | roof, colour, mark |
| Mali | fungus | hermit | 29.6 km | 0.65 | roof, colour, mark |
| Sara | fungus | hermit | 30.1 km | 0.67 | roof, colour, mark |
| Vipa | giant | hermit | 37.3 km | 0.79 | colour, mark |
| Sur | bamboo | hermit | 37.9 km | 0.85 | colour, mark |
| Kekikith | rust | hermit | 42.6 km | 0.73 | roof, colour, mark |
| Kawa | dryreef | hermit | 43.6 km | 0.98, at the edge with Sunosel | plan caps, roof giant |
| Vigol | glass | village | 48.1 km | 0.90, at the edge with Sunosel | plan caps, roof giant |

And the other way: Rita, Vinerath and Hanemuk, fungus hermits 42 to 43 km off, look to Sunosel, the city on the giant's
back, at the edge with Vidukin; they take the giant's plan and the caps' roof. The region is thin and far (its nearest
settlement 24.8 km away): the town in the caps stands mostly alone in its wood.
