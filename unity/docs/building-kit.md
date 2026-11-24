# The building kit (B223, D18)

Every built thing in the world is put together from one kit: a few **looks** (materials) and a few **parts**
(shapes), with each island's people's **theme** a tint over the looks. A structure is a recipe of parts; it never
makes a material of its own. Glossary: building kit.

## Where it is

- `Scripts/Land/KitPalette.cs` (plain, in the core): `KitLook` (WornPlank, FreshPlank, Log, Pole, Rope, Thatch,
  Mat, Stone, Cloth, Sealed, Opening, Sail, Resin, Flax, Shell, Earth, Tarred: a hull's dark red-brown planks, B302), `KitTheme` (Home, Forest), `KitPalette.Tint` (a theme's tint for a look; Home is the look as
  painted), `KitPalette.Of` (a colour for a look, theme and wetness), `TideLine` (0.35 m: below it wood is wet and
  dark, `WetBy`). `KitTests` (core).
- `Scripts/Land/BuildingKit.cs` (the scene's "Building kit", made by `VillagePart`, R02): `looks`, one painted
  material a look (Dock planks, Dock boards, Village bark, Kit pole, Coir rope, Thatch, Reed wall, Hearth stone,
  Kit cloth (both sides drawn), Sealed wood, Doorway, Kit sail (the cloth's colour and weave on the sail's own
  shader), Kit resin, Kit flax, Kit shell, Trodden earth (the clearing's too)); `For(look, theme, wet)` gives the look's material, a theme's or a wet one made once and kept (`Made`
  lists every material the kit has given).
- `Scripts/Land/DockDeck.cs` (plain, in the core): a plank's box whose faces take one strip of
  `Paint.DockPlanks` (16 planks, each its own tone and grain, worn pale down its middle and green at its ends), and a
  decking of planks with a finger's gap between and ragged ends. `DockDeckTests` (core).

- **A plank takes one strip of its look's painting along its length** (B302): the wooden looks are painted as planks
  side by side, `KitPalette.Strips(look)` of them across the texture (Dock planks and Tarred planks 16, Dock boards 5,
  Kit pole and Sealed wood 3), each plank's grain running along u, with dark seams between them (and, on Tarred
  planks, at its butts: `Paint.HullPlanks`); a part laid as a plank maps v to its own strip and u to its length in
  `KitPalette.PlankLength(look)` (6 m or 3 m), as the dock's deck does (`DockDeck.Plank`) and the ship's planks do
  (`ShipMesh`). Laid by the metre instead (the ship before B302), a face showed every strip once a metre, and from
  tens of metres the stripes averaged to one flat brown.

## The parts (`BuildingKit`, static; world positions, a parent to hang them on)

| Part | What it makes |
|---|---|
| `Post(parent, foot, top, thick, theme, look)` | a round post (Log), with a wet sleeve from its foot to the tide line, `WetSleeve` (1.07) times as thick, laid in the post's own frame so it is scaled once (B304: it was scaled by the post's size twice, a thin dark pole over every post; `KitPostTests`) |
| `Beam(parent, from, to, thick, theme, look, name)` | a round beam or bearer between two points |
| `Lashing(parent, at, along, round, theme)` | a band of coir rope round a piece where another crosses it |
| `Plank(parent, at, turn, length, wide, thick, strip, theme)` | one plank (WornPlank), its strip of the painted planks |
| `Decking(parent, walkWidth, walkLength, headWidth, headDepth, seed, theme)` | a dock's deck: the walk's planks across it, the head's along it |
| `Pitch(parent, at, size, turn, round, theme)` | a thatched roof, round (a hut's) or four-sided (a shelter's): five courses of grass, each course's lower edge uneven, strands of different lengths hanging past it with gaps between (`ThatchShape`, core), the fringe stirring in the wind; every roof drawn at once by the kit with the forest trees' shader (`BuildingKit.LateUpdate`, within 600 m) |
| `Panel(parent, at, size, turn, theme, look)` | a woven wall panel (Mat) |
| `Footing(parent, at, reach, stones, seed, theme, size)` | a ring of stones a post stands in, or a hearth's ring (`size` times a footing's stone) |
| `Floor(parent, at, reach, high, theme, look)` | a round floor (trodden Earth), a hut's, a step up |
| `Tub(parent, at, wide, high, turn, theme, look)` | a tub carved from one piece of wood, hollowed to a floor (`TubShape`, core; `KitTests`) |

The kit knows every part it made (`BuildingKit.IsPart`): `tools/measure/land/kit.mjs` fails a bare cube, cylinder or sphere in
a built thing. A part a structure needs and the kit lacks is added to the kit (and this table), never made beside it.

## A new structure

1. Pick its island's theme (`KitTheme`; a new people's theme is a new case in `KitPalette.Tint`).
2. Put it together from the parts above, in world positions, on one parent `GameObject` named for it.
3. Colliders are the structure's own (a box or capsule where it should be solid); the parts are drawn only.
4. Nothing random (D2): any choice (a plank's strip, a stone's turn) from the island's or village's seed.
5. Check: `node tools/measure/land/kit.mjs` (Play mode: the wreck laid out and one of each loose thing made) says every renderer
   of the village's structures, every boat, the wreck's parts and the carried things draws with a material the kit
   gave; the clearing's earth, the fire's glow, the bilge's water and the hull's mask are listed as left out on purpose.
   `node tools/measure/land/kit-shots.mjs <folder> [boats|wreck|village|huts]` takes a picture of each, for before and after.

## Built from it

- The dock (B222): decking, a bearer under each side of the walk and across the head, piles as posts (wet below the
  tide line) lashed under the deck. Its walk and head are solid by unseen boxes as before.
- The huts (the kit's second structure): their woven walls and frayed thatch; the shelter's posts
  (lashed at the top) and its thatch.
- The canoe yard's trestles (B153): a bar on two pairs of splayed legs, lashed.
- A bench by the fire: two posts in stone footings, lashed, and a plank seat.
- The boats (B232): the raft's logs a Log, the canoes' hulls and floats a Pole, the rig's spars, oars, rudder and
  motor Sealed, every line and coil Rope, the anchor a Stone, the sail the kit's Sail (`BoatsPart` makes no
  boat material of its own; the bilge's water and the hull's mask are not looks of a thing built).
- The wreck (B232): `Castaway.bark`, `cloth` and `wood` are the kit's Log, Cloth and FreshPlank, so what it lends the
  village (the new mast, the torches, the loom) is the kit's too.
- The carried things (B232): timber a Log, the mould's tub a Pole, resin Resin, a bundle of flax Flax, a rolled sail
  Cloth, a torch's stick a Log and its head Sealed (soaked in resin).
- The village's other built things (B233): the flax rack (four posts, two bars lashed across), the loom (two posts,
  a beam and a cloth beam, warp threads and its cloth of the kit's Cloth, a panel) and its hearth (a footing's ring,
  two fire sticks), the new mast (a Log spar, a rolled sail of Cloth), the torches (a Log stick, a Sealed head) and
  their rack by the fire (a bar on two lashed posts), the fire's ring (a footing), its logs and the seats round it,
  the canoe yard's logs and hollow, the mould's tub (a `Tub`), and the hut walls: a ring of woven panels
  (`HutPlan.Panels`: as many as make one panel's width `DoorWide`, 1 m) with a post lashed at every second
  seam, one panel left out for the doorway under a lintel at `DoorHigh` (1.85 m since B234) and a panel over it;
  inside (B234) a floor, rafters, a footing's hearth ring, mats (panels), a net of rope and a bundle of flax. The shrine's meshes
  are its own shapes drawn in the kit's looks of a theme (`Shrine.Make(path, seed, theme)`: Stone, FreshPlank, Log,
  and a Shell look for its shells), so the forest island's old shrine (B154) passes `KitTheme.Forest`.
- The village's own materials (`Village.thatch`, `wall`, `wood`, `bark`, `stone`) are filled from the kit when it
  builds, so what it hands on (the shrine, the loom, the flax rack, the new mast) draws with the kit's looks.
- The ship (B268, listed, not yet drawn): `ShipParts` (core) lists her as kit parts: the hull's strakes, wales, keel,
  stem and flat stern Sealed; decks, stairs, rail posts and frames FreshPlank; bulkheads WornPlank; beams, masts,
  yards and the pole over the bow Pole; furled sails Sail; ladders Rope; flags Cloth; windows and ports Opening. B261
  makes the meshes. New shapes it needs beside the kit's: a turned post, a ring (the wheel, a porthole's frame) and a
  flag's cloth (`ShipParts.Shape`).
