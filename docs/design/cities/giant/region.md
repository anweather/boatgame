# The city on the giant's back: its region

Describes: the theme's `biomes` and `forms` (`CityThemes.cs`: `"giant=1", "other=1"`), `CityThemes.Assign` and
`WorldSites.GiantBiome`, the `giant` biome in `Biomes.cs` and `Natures.cs`, `CityRegions.cs` (the fading rule) and
`regions 1`.

## The ground it fits

One ground only: the sleeping giant (biome weight 1), on any landform (every landform 1; the giant's biome takes `Shelf`
and `Dome`). No other theme can be laid on a giant and this one on nothing else: `CityThemes.Assign` gives it first, to
the giant city (`giantKey`), before any other theme is placed, and `WorldSites.Make` picks a giant of size Small or more.

Why: the riders cannot dig, quarry, level or terrace. Nothing is cut into the giant (`uncut`: every way is laid on the
hide and follows it) and no earthwork is laid (`levels = false`). So the city is made only of what can be tied on and
taken off: poles, woven panels, shed scale and rope.

## What its island gives

From the field guide (`Natures.cs`, "giant", and `Biomes.cs`):

- Plants: **back thicket** (a thicket 1 to 4 m high on the low and middle back), **weed meadow** (0.2 to 0.8 m, the back's
  cover from the flanks to the brow), **barnacle bed** (on the shore, gives barnacles).
- Stone: **barnacle shore** (crust on the beach, jagged and sharp: "shells on grey hide") and **hide plates** (flat slabs
  everywhere: "warm; something beats far below").
- Grounds: barnacle shore, grey hide, weed back, the brow, the blowhole pool.
- Animals: **oxpecker** (picks the giant's skin clean), **gull** (rides along), **hide crab** (lives in the folds),
  **back goat** (brought by the riders; grazes the weed). The biome's roamer is the remora gull and its fish the pilot fish.
- Creature of myth: **the giant** itself, "sleeps; turns a little each day; opens an eye on its hour", its sign "the
  ground breathing under you". No ask names it as a beast to drive off: it is the island (#1643).
- Goods: **barnacle pearl** and **giant's scale**. Wrecks: "boats that tied up to it". Signs: "the island is not where the
  chart says", "a slow spout at dawn".

## Its region and the fading rule

Every island looks to its nearest great city (`CityRegions`), and takes after it by its share, its distance from the city
over how far, on that bearing, the next city's region begins (`PlanBelow` 0.35, `HouseBelow` 0.55, `RoofBelow` 0.75):

- under 0.35: the plan, the house, the roof, the colour and the mark: a village laid out along ropes;
- 0.35 to 0.55: the house, the roof, the colour, the mark: poles and woven panels lashed at four points;
- 0.55 to 0.75: the roof (a curved shell-shingle), the colour (grey and glinting), the mark (the lashing knot);
- 0.75 and over: the colour and the mark only;
- at the edge with another city's region: the plan from here and the roof from the neighbour.

Each settlement builds from its own island's ground ("materials its own"): a bamboo farmstead that looks to the giant
ties bamboo poles at four points and roofs it in a curve, but has no scales to roof with unless it buys them (proposed).

## An example: Per, seed 1

Per is seed 1's city 1, on a Large Dome of Sleeping giant at square (-17,2), 102.9 km from home: the farthest of seed
1's cities from home. 89 islands look to it. Its region from `regions 1` (nearest first):

| Settlement | Its ground | Kind | From Per | Share | Takes |
|---|---|---|---|---|---|
| Moseme | bamboo | hermit | 11.1 km | 0.38 | house, roof, colour, mark |
| Wol | bamboo | hermit | 12.0 km | 0.41 | house, roof, colour, mark |
| Lok | fungus | hermit | 12.8 km | 0.22 | plan, house, roof, colour, mark |
| Kali | bamboo | farmstead | 13.0 km | 0.45 | house, roof, colour, mark |
| Vil | fungus | hermit | 14.2 km | 0.49 | house, roof, colour, mark |
| Sun | fungus | a town of caps (its site `capcity`) | 17.6 km | 0.59 | roof, colour, mark |
| Falon | giant | village | 27.1 km | 0.49 | house, roof, colour, mark |
| Farital | giant | hermit | 29.3 km | 0.97, at the edge with Fan | plan, the cliff city's roof, colour, mark |
| Zesegor | downs | farmstead | 41.8 km | 0.75 | colour, mark |

Wokil, Ris and Falon are on smaller giants of their own, 24 to 27 km off: riders' outposts, by the ground.
