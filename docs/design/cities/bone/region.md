# The bone city: its region

Describes: the theme's `biomes` and `forms` in `CityThemes.cs`, the whalefall's entry in `Biomes.cs` and in
`Natures.cs`, `CityRegions.cs` (the fading rule) and the `regions 13` and `themes` tools' output.

## The ground it fits

The bone city is given to a world's city by how well its island suits it (`CityTheme.Fit`: the biome's weight times
the landform's):

| Biome | Weight |
|---|---|
| Whalefall (`whalefall`, its home) | 1 |
| Ice-bound skerry (`ice`) | 0.6 |
| Risen reef (`dryreef`) | 0.5 |
| Wind moor (`moor`) | 0.3 |
| Organ pipes (`organ`) | 0.3 |
| Pine fells (`pines`) | 0.3 |

| Landform | Weight |
|---|---|
| Crescent | 1.2 |
| Ridge | 1.1 |
| Twins | 1 |
| Dome, Shelf | 0.9 |
| any other | 0.8 |

Why: the plan is a spine and its ribs, so it wants a long island with one clear axis (a crescent or a ridge), and a
low one (the whalefall's peak is 8 to 40 m). The theme lays terraces 3 m high (`terrace`) on what slope there is.
It is a cold-water city (the whalefall's warmth is 0.4), and its second ground is the ice-bound skerry: on another biome it keeps its
plan and its look but builds with that biome's own stones and plants (`CityMaterials.For`).

## What its island gives

The whalefall (`Biomes.cs`): "where the old whales come to die: their bones are the hills". Warmth 0.4, wetness 0.5,
strangeness 0.6; a reef on a tenth of them, cliffs on a fifth. Its grounds: bone sand on the beach, kelp wrack low,
rib arches in the middle, the skull hill high, bone cliffs.

- **Plants** (`Natures.cs`): kelp forest (in the water, 2 to 15 m; gives kelp), sea grass, beach rye (on the shore,
  0.5 to 1.2 m), bone lichen (on the land, a crust). The biome's growth list: bull kelp, sea kale.
- **Stone**: bone sand ("white and soft, ground from bone"), rib arches, vertebra boulders (everywhere), grey shingle
  (in the rivers).
- **Animals**: the great black-backed gull ("argues on every rib"), the crow ("picks the bones"; it eats bone crabs),
  the bone crab ("lives inside the vertebrae", by night), the sea lion ("hauls out between the ribs"), the hagfish
  ("cleans the newest bones underwater"), the orca ("hunts the sea lions in the shallows"; its sign: tall black fins
  in a line, close in). The biome also lists the albatross and the elephant seal roaming, and hagfish and squid as
  its fish.
- **Creature of myth**: the ghost whale ("the old ones come back to sing over their bones"; by night; its sign "a song
  through the hull at night"; only where the island's strangeness is 0.6 or more).
- **Goods**: whalebone, ambergris, baleen. Its wreck: a whaling ship. Its warning signs: whales heading the same way,
  an albatross circling.

## Its region and the fading rule

Every island looks to one great city (`CityRegions`): the nearest across the sea, or the nearer end of a sea lane
within 8 km, an archipelago whole. Its **share** is its distance to the city over how far, on that bearing, the next
city's region begins. By the share a settlement keeps (`PlanBelow`, `HouseBelow`, `RoofBelow`):

| Share | What it takes from the bone city |
|---|---|
| under 0.35 | the plan (a spine street and rib lanes), the house (two arches, roof to the ground), the roof, the colour, the mark |
| 0.35 to 0.55 | the house, the roof, the colour, the mark |
| 0.55 to 0.75 | the roof (arched to the ground), the colour, the mark |
| 0.75 to the edge | the colour (bone white, kelp brown and black) and the mark (the rib arch) |
| at the edge (the next city within a fifth as far) | the bone city's plan, the other city's roof |

Its materials are always the settlement's own biome's: a rib-arched roof on a pine-fell farm is pine poles bent to
the rib's shape, laid with that island's own thatch.

## An example: seed 13

Seed 1 has no bone city. Seed 13 does: **Mawas**, the fifth city, on a Huge Crescent of Whalefall at square (17,4),
104.0 km from home, the island 506 m across its radius (stretched 1.3), its peak 21 m, one beach, cliffs on 0.31 of
its shore, no reef. Fifty islands look to it. Its nearest settlements (from `regions 13`):

| Settlement | Square | Biome | Kind | Distance | Share | Takes |
|---|---|---|---|---|---|---|
| Petal | (16,1) | lodestone red | hermit | 19.6 km | 0.45 | house, roof, colour, mark |
| Nekik | (19,7) | geode isle | village | 20.6 km | 0.66 | roof, colour, mark |
| Sagon | (13,4) | green downs | farmstead | 22.9 km | 0.52 | house, roof, colour, mark |
| Mawan | (18,8) | lantern moss | hermit | 24.5 km | 0.63 | roof, colour, mark |
| Ketapak | (13,6) | lantern moss | hermit | 25.3 km | 0.49 | house, roof, colour, mark |
| Nirath | (15,8) | ice-bound skerry | hermit | 26.7 km | 0.21 | plan, house, roof, colour, mark |
| Vinogor | (13,2) | ash garden | hermit | 26.7 km | 0.67 | roof, colour, mark |
| Hamel | (12,1) | organ pipes | hermit | 33.8 km | 0.87 | colour, mark |
| Zepal | (11,2) | mushroom wood | village | 37.7 km | 0.90, at the edge with Tagol | the bone plan, the caps' roof |

Nirath, an ice-bound skerry hermit's at a share of 0.21, is a little bone city of ice: a spine path and rib lanes of its own, its
arches of that island's own ice and stone. Seed 13's other cities are Poras (the giant's back), Tos (the cliff city
of the birds), Rar (the terraced cone, home's city) and Tagol (the town in the caps).

The bone city also comes up on other ground: on seed 3 as Perinen on a Dome of the ice-bound skerry (50.8 km from home), on seed 9 as
Woval on organ pipes Spires (72.1 km). There it keeps the spine, the ribs and the arch but builds with ice or the
organ pipes' own stone; the bones are the whalefall's alone.
