# The building kit (B223, D18)

Every built thing in the world is put together from one kit: a few **looks** (materials) and a few **parts**
(shapes), with each island's people's **theme** a tint over the looks. A structure is a recipe of parts; it never
makes a material of its own. Glossary: building kit.

## Where it is

- `Scripts/Land/KitPalette.cs` (plain, in the core): `KitLook` (WornPlank, FreshPlank, Log, Pole, Rope, Thatch,
  Mat, Stone, Cloth, Sealed, Opening), `KitTheme` (Home, Forest), `KitPalette.Tint` (a theme's tint for a look; Home is the look as
  painted), `KitPalette.Of` (a colour for a look, theme and wetness), `TideLine` (0.35 m: below it wood is wet and
  dark, `WetBy`). `KitTests` (core).
- `Scripts/Land/BuildingKit.cs` (the scene's "Building kit", made by `SailingTestBuilder`): `looks`, one painted
  material a look (Dock planks, Dock boards, Village bark, Kit pole, Coir rope, Thatch, Reed wall, Hearth stone,
  Kit cloth, Sealed wood, Doorway); `For(look, theme, wet)` gives the look's material, a theme's or a wet one made once and kept (`Made`
  lists every material the kit has given).
- `Scripts/Land/DockDeck.cs` (plain, in the core): a plank's box whose faces take one strip of
  `Paint.DockPlanks` (16 planks, each its own tone and grain, worn pale down its middle and green at its ends), and a
  decking of planks with a finger's gap between and ragged ends. `DockDeckTests` (core).

## The parts (`BuildingKit`, static; world positions, a parent to hang them on)

| Part | What it makes |
|---|---|
| `Post(parent, foot, top, thick, theme, look)` | a round post (Log), with a wet sleeve from its foot to the tide line |
| `Beam(parent, from, to, thick, theme, look, name)` | a round beam or bearer between two points |
| `Lashing(parent, at, along, round, theme)` | a band of coir rope round a piece where another crosses it |
| `Plank(parent, at, turn, length, wide, thick, strip, theme)` | one plank (WornPlank), its strip of the painted planks |
| `Decking(parent, walkWidth, walkLength, headWidth, headDepth, seed, theme)` | a dock's deck: the walk's planks across it, the head's along it |
| `Pitch(parent, at, size, turn, round, theme)` | a thatched roof, round (a hut's) or four-sided (a shelter's): five courses of grass, each course's lower edge uneven, strands of different lengths hanging past it with gaps between (`ThatchShape`, core), the fringe stirring in the wind; every roof drawn at once by the kit with the forest trees' shader (`BuildingKit.LateUpdate`, within 600 m) |
| `Panel(parent, at, size, turn, theme, look)` | a woven wall panel (Mat) |
| `Footing(parent, at, reach, stones, seed, theme)` | a ring of stones a post stands in |

## A new structure

1. Pick its island's theme (`KitTheme`; a new people's theme is a new case in `KitPalette.Tint`).
2. Put it together from the parts above, in world positions, on one parent `GameObject` named for it.
3. Colliders are the structure's own (a box or capsule where it should be solid); the parts are drawn only.
4. Nothing random (D2): any choice (a plank's strip, a stone's turn) from the island's or village's seed.
5. Check: `node tools/kit.mjs` (Play mode) says every renderer of the village's structures draws with a material the
   kit gave.

## Built from it

- The dock (B222): decking, a bearer under each side of the walk and across the head, piles as posts (wet below the
  tide line) lashed under the deck. Its walk and head are solid by unseen boxes as before.
- The huts (the kit's second structure): their woven walls, dark doorways and frayed thatch; the shelter's posts
  (lashed at the top) and its thatch.
- The canoe yard's trestles (B153): a bar on two pairs of splayed legs, lashed.
- A bench by the fire: two posts in stone footings, lashed, and a plank seat.
- The village's own materials (`Village.thatch`, `wall`, `wood`, `bark`, `stone`) are filled from the kit when it
  builds, so what it hands on (the shrine, the loom, the flax rack, the new mast) draws with the kit's looks.
