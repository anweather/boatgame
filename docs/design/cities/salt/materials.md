# The white grid: its materials

Describes: `salt.own` in `CityThemes.cs` (`CityMaterials`: walls of salt crust, frames and roofs of date palm, panels
of gypsum crystals, footings of salt pillars), the city's looks in `City/CityLooks.cs` (`L("salt", ...)`), their
colours from `Natures.cs` and `Biomes.cs`, and `City/SaltKit.cs`.

## Its materials

Every look is one entry of the salt pans' own, painted as one of the building kit's looks and coloured with that
entry's own colour (red, green, blue, 0 to 1).

| Look | Biome entry | Painted as | Colour | Used for |
|---|---|---|---|---|
| `salt.saltblock` | salt crust (stone) | Stone | 0.92, 0.90, 0.90: white | walls cut in blocks, benches, ovens, troughs, the salt store's steps |
| `salt.pillar` | salt pillars (stone) | Stone | 0.95, 0.94, 0.94: the whitest white | corners, footings, the salt crock cut from one pillar |
| `salt.gypsum` | gypsum crystals (stone) | Shell | 0.88, 0.88, 0.92: clear, a little blue | window panes, lantern panes |
| `salt.saltsand` | white salt sand (ground) | Earth | 0.94, 0.92, 0.88: warm white | floors of the courts, the dikes' tops |
| `salt.datepalm` | date palm (plant) | Log | 0.60, 0.47, 0.30: brown | beams, roof joists, posts, string beds, tables, barrel staves, brackets |
| `salt.saltbush` | saltbush (plant) | Mat | 0.60, 0.64, 0.56: grey green | shade mats over the market, roof mats |
| `salt.pink` | pink pigment (good) | Cloth | 0.86, 0.46, 0.56: pink | awnings, the letters on signs, the dyer's cloth |

The kit's shared looks fill in the rest: a doorway's dark, rope (the well sweep's bucket rope, the string bed's
strings are palm rope), cloth.

So the city is, as the theme says, white on white: walls, corners and floors in three whites, the brown of palm only
in beams and frames, and the pink of the brine the one bright colour, kept for awnings and letters.

## How it is worked

Proposed for the owner, following from the entries:

- **Salt crust** is cut from the low ground in blocks while it is hard and dry, the way the pans are cut; it is
  sharp-edged (the field guide's `sharp`), so the blocks are dressed with a rubbing stone before they are laid.
- **Salt pillars** are taken whole for corners and crocks; a crock is hollowed with a bone scraper.
- **Gypsum** splits into clear blades along its grain; a pane is a blade set in a palm frame.
- **Date palm** gives the only timber: its trunks split for beams, its fronds for rope and the string bed, its dates
  to eat and sell.
- **Saltbush** is cut, dried flat and woven loose into mats that let the wind through.
- **The pink** is skimmed from the brine where the brine shrimp turn it pink, dried to a cake and ground.
- **Glasswort** is burnt in the glass kiln; its ash, with the white sand, makes the glass.

## What it lacks

The salt pans give little that is not white or salt (proposed for the owner, from the entries):

- **Fresh water.** The biome is dry (0.1); the sand gazelle "drinks at the one spring". The windcatchers cool a
  cistern; the well sweep draws from the well. Fresh water is the thing most dear here.
- **Timber.** Date palm alone: no long straight logs, no oak. The mending slip holds the ship to be mended and fitted,
  from palm logs and the plank and frames the wrecks give; planks and spars are bought.
- **Food beyond dates, mullet and brine shrimp.** Grain, fruit and meat come in by sea.
- **Iron and hard stone.** Salt and gypsum are soft; tools come from elsewhere.

See also [goods](goods.md), [architecture](architecture.md), [the compendium](../README.md).
