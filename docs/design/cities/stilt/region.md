# The stilt city: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`; the mangrove maze in `Biomes.cs` and `Natures.cs`;
`CityRegions.cs` (`PlanBelow`, `HouseBelow`, `RoofBelow`, `EdgeWithin`); the `regions 5` and `city 5 stilt` tools' output.

## The ground it fits

Its fit is the biome's weight times the landform's (`CityTheme.Fit`):

| Biome | Weight | | Landform | Weight |
|---|---|---|---|---|
| mangrove maze (`mangrove`, its home) | 1 | | shelf | 1.2 |
| palm isle (`palms`) | 0.6 | | crescent | 1.1 |
| jungle (`jungle`) | 0.5 | | rolling | 0.9 |
| singing bamboo (`bamboo`) | 0.4 | | any other | 0.7 |
| salt pans (`salt`) | 0.2 | | | |

Why: low, flat, wet ground at the sea's edge, where no stone wall would stand and no street could be cut. The mangrove
maze is 3 to 10 m high at its peak, warm (0.9) and wet (0.95), on shelves and crescents. The plan lays no earthwork
(`levels = false`) and a plot may stand on wetter ground than any other city's (`wet`: down to `WetLowest`, 0.45 m above
the sea, where others need 0.6 m), so the city stands over the mud rather than levelling it.

## What its island gives

From the mangrove maze's entries (the field guide's names):

- **Plants:** red mangrove (canopy, 5 to 15 m, gives mangrove poles), black mangrove (understory), nipa palm (gives nipa
  thatch), swamp fern (ground), oyster beds (in the water, give oysters).
- **Stone:** grey mud ("sucks at a boot; the smell of rot"), shell banks on the beach, oyster-crusted roots ("cuts a hand
  or a hull").
- **Animals:** heron ("stands still in the shallows"), kingfisher ("a blue spark across the channel"), fiddler crab
  ("waves its one big claw at low water"), mudskipper, long-nosed monkey, barramundi, mangrove snake ("a shape that is not
  a vine"), and the saltwater crocodile, the hunter ("lies still as a log at a channel's turn"; its sign "a slide mark down
  the mud and rings on still water").
- **Creatures of myth:** none in the field guide; the mangrove is one of the calm biomes (strangeness 0.2).
- **Fish:** mangrove jack, barramundi. **Goods:** mud crab, tannin bark, honey. **Wrecks:** a smuggler's skiff.
- **Warning signs:** brown water far out, mosquitoes at dusk. **Its oddity:** channels that open and close with the tide.

## Its region and the fading rule

Every island looks to its nearest great city (`CityRegions`); its share is its distance to the city over how far, on that
bearing, the next city's region begins. Colour and mark always carry; the rest fade as the share grows:

| Share | What a settlement takes from the stilt city |
|---|---|
| under 0.35 | the plan (rings and spokes), the house on stilts, the peaked thatch, the colour, the heron |
| 0.35 to 0.55 | the house, the roof, the colour, the heron |
| 0.55 to 0.75 | the roof, the colour, the heron |
| 0.75 and over | the colour and the heron only |
| at the edge with another city's region | the stilt city's plan, the other city's roof, the colour and the heron |

A town always builds from its own island's materials, never the city's.

## An example: Kes, seed 5

Seed 1 has no stilt city; the studies used seed 5. Kes is city 4 of seed 5: a Large Ridge of palm isle at square (7,-6),
55.3 km from home, 368 m across its land, peak 31 m, three beaches; 23 islands look to it. It stands on palm isle, not
mangrove, so it is built of palm isle's own things (see [materials.md](materials.md)).

Its nearest settlements (`regions 5`):

| Settlement | Biome, kind | Distance | Share | Takes |
|---|---|---|---|---|
| Pepaner | dry reef, hermit | 18.8 km | 0.34 | plan, house, roof, colour, mark |
| Rakidur | jungle, village | 25.0 km | 0.50 | house, roof, colour, mark |
| Ranor | glass dunes, hermit | 33.6 km | 0.10 | plan, house, roof, colour, mark |
| Raril | dry reef, village | 34.2 km | 0.88 | colour, mark |
| Hawas | thorn scrub, hermit | 37.2 km | 0.95, at the edge with Sagorith | plan, the chalk city's roof, colour, mark |
| Tololol | mangrove, village | 43.1 km | 0.66 | roof, colour, mark |
| Fane | mangrove, hermit | 45.7 km | 0.46 | house, roof, colour, mark |

[Back to the stilt city](README.md).
