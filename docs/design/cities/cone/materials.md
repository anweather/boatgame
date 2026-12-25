# The terraced cone: its materials

Describes: `cone.own` and `CityMaterials.For` in `CityThemes.cs`, the cone's looks in `City/CityLooks.cs` (each named
for a smoking cone entry and coloured with that entry's colour from `Natures.cs`), and `City/ConeKit.cs`, which says
where each look goes. Colours are the code's red, green and blue from 0 to 1.

## Its materials

On its home ground (the smoking cone) the theme's own five are: walls of ropy lava, frames of ohia, roofs of ropy lava (a
roof of stone, `roofOfStone`), panels of tree fern, footings of clinker lava. The kit's looks:

| Material | From (`Natures.cs` / `Biomes.cs`) | Colour | Used for |
|---|---|---|---|
| ropy lava | stone, low ground | 0.22, 0.20, 0.20: near black | the dark lower storey, the flat roofs and their parapets, the temple's three courses, the stair's steps, benches, tables, troughs, the oven's dome, the tether stones, the anvil |
| clinker lava | stone, high ground | 0.30, 0.24, 0.22: rust-black | corners, the stair's cheeks, the gate's feet, the oven's ring |
| pumice | stone, beach | 0.70, 0.68, 0.64: pale grey | the light upper storey, the temple's pillars, the watchtower, the bath house, beds, lamps, table legs |
| ohia | plant, canopy (hard wood, red blossoms) | 0.50, 0.27, 0.20: red-brown | beams, posts, chests, the quench tub, sign brackets, the red tree in each door's trough |
| tree fern | plant, understory | 0.30, 0.22, 0.15: dark brown | rafters, the anvil's stump |
| pioneer fern | plant, ground | 0.56, 0.43, 0.25: straw | awnings, bed mattresses (dry) |
| sulphur crust | stone, round the vents | 0.88, 0.80, 0.30: yellow | the sulphur seller's wares |
| obsidian | the biome's good | 0.08, 0.08, 0.10: black glass | blades on the knappers' stalls, the blade hung as every sign |

On another ground the same roles are filled from that biome's own stone and plants. Seed 1's Niras stands on ash garden,
so its walls, roofs and footings are travertine terraces (0.88, 0.84, 0.74: warm cream), its frames young ohia and its
panels fire lily: Niras is a paler city than the theme's own, cream and red instead of black and grey (a question for the
owner: [open-questions.md](open-questions.md)).

## How it is worked

(Proposed for the owner, from the materials' own notes.)

- Ropy lava is split along its folds into slabs; it is smooth, so it needs little dressing.
- Clinker is too sharp to walk on and is broken for corners and cheeks, where its roughness grips.
- Pumice floats: it is gathered off the black-sand beach and from pumice rafts at sea, and cut with a saw; light enough
  for an upper storey on a terrace that must not slide.
- Ohia is felled from the fern slopes and is hard enough for beams and chests.
- Pioneer fern is cut and dried on the roof walks for awnings and mattresses.

## What it lacks

Cloth (no fibre plant on the cone), grain for the bakery's bread, and timber long enough for a ship's keel (ohia is 5 to
20 m and crooked). It buys sailcloth, flax and grain from the farming cities (the chalk city's downs first) and long
timber from the forests. Fresh water it has in the crater lake.
