# The cliff city of the birds: its materials

Describes: `cliff.own` in `CityThemes.cs` (`CityMaterials`), the `rookery` looks in `City/CityLooks.cs`, the colours in
`Natures.cs` (`S(...)`, `Tone`, `Good` for `birdmount`), and `City/RookeryKit.cs` for what each is used for.

## Its materials

On its home ground, the bird mountain. Colours are the field guide's, in linear 0 to 1, with a near hex.

| Material | Biome entry | Colour | Used for |
|---|---|---|---|
| guano-white rock | stone, cliff (`birdmount`) | 0.90, 0.88, 0.80 (#e6e0cc) | the walls: the fronts in blocks, the caves' faces, the great hall's tall front |
| basalt boulders | stone, beach | 0.30, 0.30, 0.32 (#4d4d52) | the frames and footings: corners, lintels and the ledge over each door, seats, tables, hearths, the stair's steps, the windlass's blocks, the cistern's walls, the sign's pecked board |
| burrow earth | stone, low | 0.54, 0.50, 0.40 (#8a8066) | the floors of the houses and caves |
| tussock grass | plant, ground | 0.67, 0.61, 0.39 (#ab9c63) | the roofs: the turf lip over a door, the porch's thatch, the market's shades; cushions; the hearth's fuel; packing for eggs |
| low scrub | plant, understory | 0.41, 0.37, 0.27 (#695e45) | the panels and poles: the galleries' brackets and decking posts, the lift frames, the ledge rails, baskets, stall counters |
| feathers | good | 0.95, 0.95, 0.93 (#f2f2ed) | quilts on the beds; the feather seller's baskets |
| seabird egg | good | 0.82, 0.84, 0.74 (#d1d6bd) | the shop sign (an egg hung on a bracket), the egg baskets |

The theme's own line (`cliff.own`): walls of guano-white rock, frames of basalt boulders, roofs of tussock grass, panels of
low scrub, footings of basalt boulders. Its roof is of stone (`roofOfStone`): the rock itself is the roof, and on another
biome the roof is taken from the wall's stone.

On another biome the same roles come from that biome's own entries (`CityMaterials.For`). Seed 1's Fan, on the organ
pipes: walls, roofs and footings of column tops, frames and panels of hazel.

## How it is worked

- **The rock** is not built so much as dug: rooms are cut 8 m back into the face (`cutInto` 8 m; the great hall 24 m),
  and the cut blocks stack into the front that closes each cave. Proposed: the white crust is left on for its colour.
- **Basalt** is gathered from the beach at the cliff's foot and hauled up by the lifts; it is the only hard, dark stone
  and so goes where a thing must bear weight or take fire.
- **Burrow earth** is tamped for floors. Proposed: dug from the puffins' slopes in the season the birds are away.
- **Tussock** is cut, dried on the ledges and laid in bundles: a lip of turf over each door sheds the drip off the rock.
- **Scrub** is short and crooked: it makes poles, brackets and wicker, never a long beam, which is why the galleries' decks
  stand on many short brackets and nothing spans wide.
- **Feathers** are sorted in the feather seller and sewn into quilts; **eggs** are packed in tussock in wicker.

## What it lacks

No timber long enough for a beam or a hull (scrub only; on the organ pipes, hazel): the cave slip builds with plank
and tar bought in. No farmland to
speak of (seed 1's Fan has 9.0 ha of gardens and fields inside the city). No fresh water but rain off the rock, caught in
cisterns. Proposed: it buys timber and grain from its region's pine fells and downs, rope fibre (flax) for the lifts, and
fresh water in a dry season, and pays in guano, eggs and feathers.
