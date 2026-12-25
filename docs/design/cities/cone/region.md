# The terraced cone: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`, the smoking cone's and the ash garden's entries in
`Biomes.cs` and `Natures.cs`, the fading rule in `CityRegions.cs`, and the `regions 1` tool's table.

## The ground it fits

A theme's fit is its biome's weight times its landform's (`CityTheme.Fit`). The code's weights:

| Biome | Weight | | Landform | Weight |
|---|---|---|---|---|
| cone (Smoking cone, its home) | 1 | | Caldera | 1.2 |
| ashgarden (Ash garden) | 0.9 | | Dome | 1.1 |
| geode | 0.7 | | Spires, Ridge | 1 |
| rust | 0.7 | | Mesa | 0.9 |
| jungle | 0.5 | | Rolling | 0.8 |
| pines, bamboo | 0.4 | | Shelf | 0.5 |
| glass, birdmount, organ, dryreef | 0.3 | | any other | 0.8 |

Why: terraces need a high round mountain to ring. A caldera or a dome gives contours that close round on themselves; a
shelf gives too little rise for one row of houses to back against the next. Fire ground (the cone, the ash garden, the
geode, the rust) is the people's own; steep wet forest takes it at half.

## What its island gives

The smoking cone (`Biomes.cs`, `Natures.cs`): beach black sand, low fern slope, mid ash, high cinder, cliffs lava rock, a
crater lake.

- Plants: ohia (canopy, red blossoms, hard wood), tree fern (understory), pioneer fern (ground), lava lichen (on high
  ground and cliffs).
- Stone: black sand (beach, hot underfoot at noon), ropy lava (low, smooth folds like poured honey), clinker lava (high,
  ankle-breaking, sharp), pumice (beach, light enough to float), sulphur crust (high, yellow, stinking, round the vents).
- Animals: petrel (nests in old lava tubes, comes in at night), lava goose (walks more than it flies, grazes the ferns),
  feral goat (nimble on the clinker; gives goat hide), lava lizard (black on black rock), hawk (hunts the lizards from the
  rim; its sign a cry from the crater).
- Creatures of myth (only on strange islands): the salamander (lives in the glowing cracks, cool to the touch; its sign
  embers that move against the wind; from strangeness 0.5), the phoenix (burns and rises again on the crater's rim; its
  sign a column of sparks at dawn; gives a phoenix feather; from 0.7).
- Fish: tuna. Goods: obsidian, sulphur, pumice. Wrecks: a burnt galley. Signs at sea: a plume over the horizon, pumice
  rafts.

The ash garden, its second ground (and seed 1's Niras's): grey ash sand, fire flowers low, the ash plain, steaming vents
high, tuff cliffs, a hot spring for a lake; young ohia, fire lily (gives dye), fireweed, warm-spring moss; travertine
terraces (layered steps of warm stone), ash plain, pumice; hummingbird, swallowtail, ash deer, hare, fox; the phoenix
(nests where the ash is warmest, its sign sparks rising with no fire); the warm-water ray; goods spring salts, red dye,
ash pottery.

## Its region and the fading rule

Every island looks to the nearest great city (`CityRegions`); its share is its distance from the city over how far, on
that bearing, the next city's region begins. A town takes the terraced cone's street plan under a share of 0.35 (its
streets on the contours, one stair up the fall line), its house (two floors, a dark one under a pale one, backed into the
slope) under 0.55, its roof (flat, a walk) under 0.75, and its colour (black and pale grey, red blossom at the door) and
its mark (the plume) all the way to the edge. Where two cities are within a fifth of each other it takes the plan of the
nearer and the roof of the farther. Its materials are always its own biome's: a bamboo village in the cone's region builds
flat-roofed two-storey houses of bamboo.

## An example: seed 1's Niras

Niras is seed 1's city 2: a Large Dome of Ash garden at square (-12,-6), 80.6 km from home, peak 42 m, one beach, 39
islands look to it. It is the cone's theme on its second ground, so its materials are the ash garden's (below,
[materials.md](materials.md)). Its nearest settlements, from the regions table:

| Settlement | Biome | Kind | d (km) | Share | Takes |
|---|---|---|---|---|---|
| Hath | bamboo | hermit | 25.7 | 0.30 | plan, house, roof, colour, mark |
| Mali | bamboo | village | 30.0 | 0.56 | roof, colour, mark |
| Sar | birdmount | a rookery town | 31.0 | 0.50 | house, roof, colour, mark |
| Karak | birdmount | hermit | 33.6 | 0.37 | house, roof, colour, mark |
| Fameth | salt | hermit | 34.1 | 0.40 | house, roof, colour, mark |
| Momuth | cone | hermit | 35.9 | 0.52 | house, roof, colour, mark |
| Risehor | bamboo | hermit | 36.4 | 0.71 | roof, colour, mark |
| Fas | mangrove | hermit | 42.8 | 0.61 | roof, colour, mark |

So Sar, a cliff town of the birds, builds its rooms in the face but with the cone's two-storey fronts and flat roof walks,
in its own white rock; Hath, the nearest, lays its few huts on the contours.
