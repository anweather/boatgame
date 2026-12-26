# The chalk city: its materials

Describes: `chalk.own` (`CityMaterials` in `CityThemes.cs`), the chalk city's looks in `City/CityLooks.cs` (their colours
from `Natures.cs`'s stones and tones, `Biomes.cs`'s crops and goods) and `City/ChalkKit.cs`. Colours are linear RGB
from the code.

## Its materials

| Material | Biome entry | Colour | Used for |
|---|---|---|---|
| flint nodules (`chalk.flint`) | stone, downs: "breaks to an edge sharper than a knife" | near black, 0.25, 0.24, 0.26 | the wall (`own.wall`): knapped flint coursed in lime |
| chalk (`chalk.chalk`) | stone, downs cliffs: "soft, white, stains the hands" | white, 0.93, 0.92, 0.87 | the footing (`own.footing`), the corners and bands, chimneys, the cresset, the sign's name block, cheese-shelf ends |
| sarsen stones (`chalk.sarsen`) | stone, downs high: "lying in the grass like sheep" | lichen grey, 0.62, 0.60, 0.55 | plinths (0.5 m), hearthstones, well rings, mounting blocks, the market house's pads, the mill's piers |
| oak (`chalk.oak`) | plant, downs canopy: acorns, oak timber | brown, 0.46, 0.34, 0.20 | the frame (`own.frame`): beams, the bressummer, settles, beds, chests, looms, presses, the shipyard's frame |
| ash (`chalk.ash`) | plant, downs canopy: ash poles for oars | pale, 0.72, 0.63, 0.48 | poles: trestles, stall awning poles, loom rails, the yard's sheer legs |
| wheat straw (`chalk.straw`) | crop, the downs' fields: wheat | gold, 0.80, 0.68, 0.34 | new straw: bedding, the wheat tufts, the harbour quarter's roofs |
| weathered wheat thatch (`chalk.roofstraw`) | made of the wheat | a deeper gold, 0.69, 0.58, 0.29 | the great city's roofs (`own.roof`): steep thatch, gable to the street |
| wool (`chalk.wool`) | good, downs: wool | cream, 0.88, 0.85, 0.76 | stall awnings, blankets, the fleece hung as a sign |
| hawthorn | plant, downs understory: the hedges | (no look of its own in the kit) | the panel (`own.panel`): hedges, wattle, the bank's quickset |

## How it is worked (proposed)

- **Flint** is picked from the ploughed fields and knapped square on one face, so a wall shows black glassy faces; the
  corners need a stone that cuts straight, so they are chalk blocks.
- **Chalk** is cut from the cliff in blocks and left to dry a season under thatch before it is laid; wet chalk crumbles.
- **Sarsens** are split where they lie on the high downs and dragged down on sledges; they are the only stone that keeps
  the wet off a flint wall's foot.
- **Oak** comes from the copses (the deer's ground); the best goes to the yard's frames, the rest to houses.
- **Ash** is cut young and straight for poles and oars.
- **Wheat straw** is threshed in the tithe barn and laid in bundles from the eaves up.

## What it lacks

The downs give no resin and no pitch for a ship's seams, no tar but what is boiled from its own wood in the tar sheds,
no hemp for great ropes (flax is grown, and its sailcloth runs out: the Goals module's `shipKitAtCity` says "the city has
timber, but its sailcloth and resin run out within a few game days"). It buys resin from pine and jungle islands, rope
fibre and sailcloth from wherever flax is spare, and iron for the smithy (no ore in the downs' stones). Salt for its
cheese comes from the white grid when a world has one (proposed).
