# The stilt city: its materials

Describes: `stilt.own` in `CityThemes.cs` (`CityMaterials`: wall, frame, roof, panel, footing), the city looks `stilt.*` in
`City/CityLooks.cs`, the colours of their entries in `Natures.cs` (`Tone`, `Good`, the stones' colours), and
`City/StiltKit.cs`. Colours are the entries' own, in red, green and blue from 0 to 1.

## Its materials

The plan's roles on its home ground, the mangrove maze: walls, roofs and panels of nipa palm, frames of red mangrove,
footings of black mangrove. The kit builds them from seven city looks:

| Material | Biome entry | Colour | Used for |
|---|---|---|---|
| red mangrove (look `stilt.mangrove`, drawn as log) | plant, mangrove maze | 0.52, 0.29, 0.20: red-brown bark | the stilts under every deck, the poles of the bark tannery, the stilts and shores of the canoe yards, mooring posts, the sign's bracket |
| black mangrove (`stilt.blackwood`, worn plank) | plant | 0.29, 0.23, 0.19: dark brown | decks, planks, corner posts, tables, benches, the sign's board |
| nipa palm (`stilt.nipa`, thatch) | plant | 0.61, 0.53, 0.33: straw | the steep roofs, the market's awnings, sleeping mats, crab pots woven of its ribs |
| grey mud (`stilt.mud`, earth) | stone | 0.40, 0.38, 0.32 | daubed walls of houses and the smokehouse, the mud hearth box |
| shell banks (`stilt.shell`, shell) | stone | 0.82, 0.78, 0.70: white | the lime band under the eaves, the sign's letters, the candle's cup, the ferry bell |
| tannin bark (`stilt.tannin`, cloth) | good | 0.45, 0.24, 0.14: red-brown | dyed nets over the beds, awnings, cloth drying at the bark tannery and the tanner's |
| honey (`stilt.wax`, resin) | good | 0.87, 0.65, 0.25: amber | the wax candles, the light of the city |

On another biome the same roles are filled from that biome's own stones and plants (`CityMaterials.For`). Seed 5's Kes
stands on palm isle, so its plan reads walls of black lava boulders, frames of coconut palm, roofs of bird's-nest fern,
panels of pandanus and footings of black lava boulders.

## How it is worked

Proposed for the owner, from the entries' own words:

- Red mangrove is cut as poles (its entry gives "mangrove poles") and driven into the mud as stilts; its stilt roots are
  left to grow round the foot.
- Black mangrove is split into planks and laid as decks 2.2 m over the mud (the kit's `Deck`).
- Nipa palm leaves are folded over a rib and tied in rows from the eave up (the entry gives "nipa thatch").
- Grey mud is daubed on a wattle of nipa rib and limed with burnt shell (the kit's walls and shell band).
- Shell is burnt for lime and set whole for letters.
- Tannin bark is soaked in pits at the bark tannery; its liquor dyes cloth and nets red-brown and keeps them from rot.
- Honey's wax is moulded into candles, kept in the honey store and sold at the honey seller's.

## What it lacks

Proposed for the owner: stone of any size (its stones are mud, shell and oyster-crusted roots), so anything heavy, an
anchor stone, a grindstone or a hearthstone, comes by sea; iron and its tools; grain, since nothing is farmed on the mud;
and sailcloth, since its canoes are paddled. It buys stone and iron at the cone or the chalk city and grain where it is
grown. See [goods.md](goods.md).

[Back to the stilt city](README.md).
