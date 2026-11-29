# The bone city: its materials

Describes: `bone.own` in `CityThemes.cs` (`CityMaterials`: wall, frame, roof, panel, footing), the bone city's looks
in `City/CityLooks.cs` (each named for a whalefall entry and coloured with that entry's colour from `Natures.cs` and
`Biomes.cs`; the two things the city makes, the split fish and the soot, in `Natures.cs` as the whalefall's made things, the user's 2026-11-27), and `City/BoneKit.cs`. Colours are the entries' own (red, green, blue from 0 to 1, and as hex).

The bone city builds without wood (`BoneKit`'s own line). On the whalefall:

| Material | Its biome entry | Colour | Used for |
|---|---|---|---|
| Rib arches | stone, `rib arches` (bone, low ground) | 0.84, 0.82, 0.74 (#D6D1BD) | the wall and the frame: every roof is a rib arch, every house two or three of them; the rib hall's paired ribs 18 m high; the jaw gate; stands for lamps and stalls |
| Vertebra boulders | stone, `vertebra boulders` (bone, everywhere) | 0.80, 0.78, 0.70 (#CCC7B3) | the footing: every arch stands on a vertebra; stools, plinths, pots, cups, bollards, the stair up the skull hill, the oil store's vault walls |
| Kelp | plant, `kelp forest` (in the water) | 0.36, 0.32, 0.16 (#5C5229) | the roof: dried kelp laid over the ribs to the ground; awnings; hung on the racks to dry |
| Baleen | good, `baleen` | 0.14, 0.13, 0.12 (#24211F) | the panel: screens at a house's ends, shutters, the baleen house's standing plates, chests, bed slats, combs |
| Beach rye | plant, `beach rye` (shore) | 0.73, 0.67, 0.45 (#BAAB73) | mats and mattresses |
| Grey shingle | stone, `grey shingle` (rivers) | 0.60, 0.58, 0.54 (#99948A) | floors, the hearth's ring |
| Bone sand | stone, `bone sand` (beach) | 0.88, 0.86, 0.78 (#E0DBC7) | the paving and floors of beaten white sand |
| Split drying fish | made, `split drying fish` | 0.74, 0.76, 0.76 (#BDC2C2) | the catch hung split on the fishmonger's and the fish landing's rails, pale silver-grey |
| Soot | made, `soot` | 0.05, 0.05, 0.05 (#0D0D0D) | matt black: the try-works' chimney, its top drums and lip |

## Its one dye, and the look of standing (C73, the owner: "Keep red-brown")

- **Red-brown** is the bone city's one dye 0.50, 0.27, 0.15 (#804526), proposed by C69 and kept by the owner on
  2026-11-29: the rye of a well-off household's mats, mattresses and hangings is dyed it. Nothing else is dyed; the
  city's other colours are its stuffs' own.
- **Well-off:** the rye red-brown, the baleen new and black, the bone oiled to honey (`KitMesh.FineOf`).
- **Poor:** the rye, bone and kelp worn and greyed, the baleen weathered grey (`KitMesh.WornOf`).
- **Middling:** each stuff its own colour, as the table above.

The city's colour, which its towns take after: bone white, kelp brown and black (the baleen, and the try-works'
smoke). Its mark: the rib arch.

## How it is worked

Proposed for the owner, following from the entries:

- **Ribs** are not cut from a living thing: they are taken from the hills, the oldest bones first, the newest left
  for the hagfish and the crows to clean. A rib is stood, not bent; it already has the shape of a roof.
- **Vertebrae** are rolled, not carried, and set as they lie; a stool is one vertebra with its spine sawn flat.
- **Kelp** is cut from the kelp forest off the shore, hung on the racks along every lane to dry, and laid over the
  ribs in courses like thatch, renewed each year from the bottom.
- **Baleen** is split into plates and stood edge to edge; light comes through it in strips.
- **Rye** is pulled on the beach and plaited into mats.
- **Shingle** is carried up from the stream beds and raked into floors.

## What it lacks

- **Wood**: the whalefall has no canopy and no understory, only kelp, sea grass, rye and lichen. There is not a
  board in the city. A ship's timber, a mast, a handle, a barrel stave: all bought (proposed: from the pine fells
  and the downs that look to it, on seed 13 the downs farmsteads Sagon, Popas and Vilopas).
- **Grain and fruit**: nothing on the island is a crop.
- **Cloth**: no flax; sailcloth is bought.
- **Iron**: no metal of its own; a try-pot is a vertebra, and a blade is bought.

On another biome (seed 3's Perinen on the ice-bound skerry, seed 9's Woval on organ pipes) the same roles are
filled from that biome's own entries by `CityMaterials.For`: its first slab-like stone for the wall, its canopy plant
for the frame, its ground plant for the roof, its understory for the panel, its boulders for the footing.
