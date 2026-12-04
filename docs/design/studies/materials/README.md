# One material library: wood, stone, bone and cloth each defined once (T146)

The user, 2026-12-03: "I don't want each module to reinvent what bone looks like or what stone is or what wood should
be. And if I would like to change the look of wood in the world, I should be able to change it in one place and the
rest of the game gets that change, including the boat, including the houses, including the trees."

Read from `origin/develop` at 2ff0022. A **substance** is what a thing is made of (proposed in the glossary, under
"Building kit"): "material" already means a Unity material and a patch's burn numbers (`PatchMaterial`).

## 1. Where a substance's look is defined today

Colours are red, green, blue. "Kit" is `BuildingKitPart` (the scene builder's materials); "city" is `KitMesh.ColourOf`.

| Substance | Where it is defined | How the copies differ |
|---|---|---|
| Planks | Kit: worn 0.56 0.49 0.40, fresh 0.50 0.42 0.32, tarred 0.30 0.12 0.06, sealed 0.32 0.17 0.06, each times a `Paint` texture. City: worn 0.60 0.55 0.46, fresh **0.74** 0.60 0.42, tarred 0.30 0.18 0.13. Torn wood: `KitPatches.hlsl` 0.62 0.47 0.30, `PatchesShown` 0.72 0.56 0.36 | The kit's colour multiplies its texture; the city's is the average after `KitDrawn` divides the texture's mean out. Torn wood twice |
| Bark | Kit log 0.42 0.33 0.24 x `Paint.Bark`; palm trunk 0.47 0.40 0.31 x `Paint.PalmBark`; `ForestShapes`' Bark, PineBark, AspenBark, ResinBark in vertex colours; cities' tree fern, date palm, mangrove from `Natures` | Four unrelated places |
| Stone | Kit 0.38 0.37 0.35; city **0.62** 0.60 0.56; the anchor's fallback (`BoatGear`) 0.36 0.35 0.33; the ground's rock (`GroundPalette`) 0.30 0.27 0.24; each biome's stones (`Natures`) | Kit and city differ by half |
| Bone | `Natures` rib arches 0.84 0.82 0.74; people's bone 0.86 0.84 0.76 in `ShipLook` and `CityPeople`; `KitMesh.FineOf`; `BoneCobbles` | No bone in the kit: a rib is painted as shell, a vertebra as stone |
| Cloth, sail | Kit cloth 0.93 0.87 0.74; kit sail its copy on `Boat/Sail`; city cloth 0.86 0.83 0.74, sail 0.88 0.84 0.72; sleeve 0.55 0.50 0.42; the players' dyes (`KitPalette.Dyes`) | The sail is a copy kept by hand |
| Rope | Kit 0.50 0.38 0.24; city 0.62 0.50 0.33 | Two colours |
| Straw | Kit thatch 0.74 0.62 0.36; the roofs as drawn, `ThatchShape.Straw` 0.50 0.39 0.20; cities' straw, fern, kelp, nipa | The roofs never use the kit's thatch |
| Leaf | Kit flax and palm leaf both 0.20 0.38 0.13, gloss 0.25; `ForestShapes`' leaves; `Reef`'s weed | Flax and palm leaf exact copies |
| Earth, sand | Kit earth 0.60 0.50 0.36; heaped sand 0.70 0.62 0.46; the ground's earth 0.43 0.34 0.23 and sand 0.78 0.71 0.54; chemistry's dirt (`materials.json`) | Four earths |
| Opening | Kit 0.07 0.055 0.04; city 0.09 0.08 0.08; `CityHouses`' fallback, a copy of the kit's | Three copies |
| Skin | The sailor's 0.78 0.58 0.44; people's 0.55 0.38 0.26 in `ShipLook` and `CityPeople` | Copied |
| Fire's light | Village fire, glow and global; `PatchesShown`; `KitFlame`; `CityLamps` Flame and Warm; `CityWindows.Warm`; the meteor charm: 1 0.36 0.08 to 1 0.72 0.36 | Eight near-copies |
| Wet | `KitPalette.WetBy` (a wet post's own material); the patch shader (x 0.36, gloss 0.78); `GroundPalette.wet` | Two rules for wet wood |
| Worn, fine | `KitMesh.WornOf`, `FineOf`; the kit's worn and fresh plank as two looks | Variants in the city only |
| Themes | `KitPalette.Tint` (Home, Forest; Forest passed by no game code now); each `CityLook`'s entry colour; `KitMesh`'s own rye, baleen, kelp | A city's colour replaces the kit's |

Shaders that draw substances: `Boat/Kit` (built things, with the patches), `Boat/Sail`, `Boat/Palm`, the forest
trees' (trees and thatch), `Boat/Land`, `Boat/Reef`; the stand-ins and far blocks measure a texture's mean for
themselves (`BoatStandIns`, `KitDrawn`).

## 2. The proposal

**A module `Boat.Materials` (`Scripts/Materials/`) standing on World and Patches only**, so Look, Land, Boats, the
city kits (in the island maker) and the city can all use it.

**Its plain half (tested in the core).** Each substance once, as a **swatch**: colour, gloss, texture recipe
(`Paint` moves here from Look), strips and plank length (from `KitPalette`), the colour it averages to from afar
(read by stand-ins and far blocks), and its patch response: its `PatchMaterial` by name, whether it chars or only
soots (stone, bone), its torn edge's colour. Substances: wood (bark, pole, plank), straw, reed, rope, cloth, stone,
bone, shell, earth, sand, resin, leaf, skin, opening, the fire's light.

**A substance is a family with kinds (the user's answer 1).** Wood is one family; oak, pine, ash, palm, ohia are
its kinds. The family holds what every kind shares, its properties (it floats, an oar or a plank can be made of
it, it burns as wood) and its default look; a kind changes only what makes it itself (a darker, tighter grain, a
paler colour). Change wood and every kind moves; change oak and only oak does. Stone (chalk, flint, basalt, lava)
and cloth (flax, wool) are families the same way.

**A tree's trunk is the same wood (the user's answer 3), and bark is a layer over it.** A kind may have bark: a
living trunk or a log shows its bark, a cut plank or a pole shows the wood under it, so a pine log and a pine plank
are one pine.

**Variants are sums over a swatch, never copies:** fresh, worn, fine, wet, tarred, charred. One function each,
used by the materials made once and by the patch shader alike, so a wet post and a wet deck darken the same.

**Themes are layers on top, the kit's look the default (the user's answer 2).** An island's people (Home, Forest)
and a city kind may each lay their own customising over a substance or kind: a tint, or more (its own gloss, its
own texture, as the bone city's cobbles). Whatever a theme does not set comes from the library's default, so it
still follows a change to wood. A tint is a ratio, never a colour of its own.

**Its Unity half** makes each material once (`MaterialLibrary`, taking `looks` and `For` from `BuildingKit`, which
keeps its parts), owns `Kit.shader` and `KitPatches.hlsl`, and its scene part replaces `BuildingKitPart`'s looks.

**Modules ask through a face, as a hull asks the water (`WaterFaces`).** In Boat.Materials (not World: it names the kit's looks; the user, 2026-12-04), `IMaterials`: `For(substance,
variant, theme)` gives a material, `Of(substance, theme)` a swatch; the library fills it before the first scene,
and read unfilled it throws naming its filler. A recipe (a `KitSolid`, a city kit) only names a substance. A module
with its own shader (palms, trees, thatch, ground, reef) reads the swatch's numbers into its vertex colours or
properties. Nobody else makes a material for a substance or writes its colour.

**The states on a surface live in the library too (the user's answer 5):** wet, burnt, zapped (a lightning strike's
mark and the glow before it, `docs/design/spells/lightning.md`), oily (the chemistry's covers: oil, ash, snow) and
the other surface shaders we have talked of. One state shader (today's `KitPatches.hlsl`, grown) lays each over any
substance, reading the substance's response from properties the library writes on each material (`_WetDarken`,
`_WetGloss`, `_Scorch`, `_Char`, `_Torn`, `_Chars`) in place of the shader's constants; the splinters ask for
wood's torn variant. The patches and the chemistry stay the owners of *when* a surface is wet, burning or oiled
(`patches.json`, the chemistry's rules); the library owns only how it looks.

**Night glows** read the fire's light: the village's fire and torches, burning patches, the city's lamps and lit
windows (F53, F55). A city kind's night (`KitGlow`) is a theme on it; a glowing substance (glow moss, a lantern
cap) has a lit variant the night scales by the hour.

**The kit and the city kits map onto it.** Each `KitLook` becomes a substance and variant (WornPlank plank worn,
Log bark, Sealed plank sealed, Thatch straw, Mat reed, Sail cloth on the sail's shader); `KitLook` stays as a short
name while code moves. `CityLooks.Shared` become those same substances, ending the second colours. Each city look
keeps its entry and its `paint` names its substance; `WornOf` and `FineOf` become variants.

**The lint rule (`tools/work/rules/materials.mjs`).** In game code outside `Scripts/Materials/` and tests it fails
`new Material(` from `Boat/Kit`, Lit or a library material; a colour written to a material's `_BaseColor` or
`.color`; a `static readonly Color` named for a substance (Bark, Straw, Stone, Bone, Skin, Flame); and
`Shader.Find("Boat/Kit")`. Effects that are no substance (sea, sky, fog, smoke, far haze, chart) are named in it.
As with the city ids rule, what is left sits in `tools/work/materials-known.txt`, a count per file that may only
fall.

## 3. The migration, six rounds

Each is proved by the golden views, the horizon set and the kit's check (`kit.mjs`, `kit-shots.mjs` before and
after) unchanged, or by the user approving the pictures of what changed.

1. **The plain half** (built by M01, 2026-12-04: `Scripts/Materials/`, `Boat.Materials`; the themes and wet left as
   `KitPalette`'s ratios, the patch response for round 5): swatches holding today's kit numbers exactly, `KitPalette` and `Paint` moved in, variants
   and themes as sums, wood, stone and cloth as families with their kinds, a core test pinning every colour; the lint rule as a ratchet. *Unchanged.*
2. **The Unity half and the face** (built by M02: `MaterialLibrary` and its scene part make the kit's materials, handed out
   through `MaterialFaces` (`IMaterials`), which sits in `Boat.Materials`, not World, since it names the kit's looks and World
   names nothing above it; `Kit.shader` and `KitPatches.hlsl` in `Scripts/Materials/Shaders/`): the library makes the same materials; the kit's shaders move;
   `BuildingKit.For` asks the face. *Unchanged.*
3. **The exact copies folded** (built by M03: the palm's leaf reads `Substance.Leaf`, as the kit's flax; the city's
   doors are the kit's doorway as painted; the anchor's stone is the kit's stone, its own grey fallback gone; the sail is
   made from its own swatch, no longer the cloth's colour copied; `Substance.Skin` and `Bone` hold people's skin and bone
   for the ship's hands and the city's people; the stand-ins' measured means and their palette material are the library's
   `StandInLooks`, which the city's look and scene now reference): flax and palm leaf, the openings, the anchor's stone,
   the sail's cloth, people's skin and bone, the stand-ins' measured means. *Unchanged.*
4. **The cities on the library** (built by M04: each city look is its kit look in its kind, chalk's flint, chalk, sarsen,
   oak, ash and wool and salt's date palm a palm, or under its city's own layer, a ratio landing on its `Natures` entry
   exactly; the shared looks the kit's under the cities' layer; `KitDrawn` and `CityHouses` get the kit's paints and their
   materials from the face, `Averaging` and `Coloured`, and `KitPaints` is gone; people's dark is `Substance.Hair` and the
   city's darker skin a shade of skin, `SubstanceKind.DarkSkin`; `WornOf` and `FineOf` stay `KitMesh`'s for now):
   `KitMesh`, `KitDrawn`, `CityHouses`, `CityGround`, `CityPeople` ask the face;
   each city look becomes a kind or a theme layer over the kit's default. *Where kit and city disagreed, the city
   keeps its colour as its own layer, so its views stay as they are; the kit's look is the default under it.*
5. **Trees, thatch, ground, states, glows:** trees are their wood's kinds with bark, straw reads straw; the ground
   reads stone, earth and sand (question 4, still open); the patch shader becomes the library's state shader, one
   wet and burnt rule; one fire's light. *The user approves.* Zapped and oily are new looks, each a task of its own
   after this round, built in the state shader.
6. **Closed and proved:** the known list empty, the rule an error, `unity/docs/materials.md` written; a test
   changes wood once and finds it on the boat, a house, a city building, a palm and a forest tree, and
   `kit-shots` pictures it.

## 4. Questions for the user, and the user's answers (2026-12-03)

The answers, in short (`docs/work/RULINGS.md`, "One material library, shared by every module"):

1. **Yes**: when wood changes, a city's oak and a forest's pine change with it. And wood has kinds: oak is one,
   pine another, alike in their properties ("oars can be made out of them and it floats").
2. **The kit's is the default**, and a city may still customise, its colours and its material, mixed in on top.
3. **Yes**, a living trunk is the same wood as a plank cut from it, except that a tree may have bark, which looks
   different.
4. Not answered yet; the recommendation stands.
5. **Yes**, one rule for wet and burnt. And the other states, wet, burn, zap, oily, and the surface shaders we have
   thought about, live in the library too.

The questions as asked:

1. **When you change wood, should a city's oak and a forest's pine follow?** *Recommended:* yes: a theme is a tint
   over its substance, never a colour of its own. The other way keeps each city's colour exact but leaves it behind.
2. **Where the kit and the cities disagree (pale or dark stone, fresh plank, rope), which wins?** *Recommended:*
   the kit's, which the golden views hold; round 4 shows both and you pick per substance.
3. **Is a living trunk the same wood as a plank cut from it?** *Recommended:* yes, wood in bark, pole and plank
   forms with a tree's kind as a tint, so "change wood" reaches the trees; the village's logs take the palm's bark.
4. **Is the island's ground in the library (cliff rock as stone, earth, sand)?** *Recommended:* yes, its colours
   only; the ground's shader keeps its blending. Otherwise stone stays two things.
5. **One rule for wet and charred everywhere, the patch shader's?** *Recommended:* yes. Posts below the tide line
   will look darker and glossier than today, as a wet deck does.
