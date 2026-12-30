# The material library (`Boat.Materials`)

Every substance a thing is made of (wood, straw, reed, rope, cloth, stone, shell, earth, resin, leaf, a doorway's dark, skin, bone, hair, fish),
defined once, so a change to wood reaches the boat, the houses and the trees (the user, 2026-12-03; the study
`docs/design/studies/materials/`, round 1 of six built by M01). Words: `docs/design/GLOSSARY.md`, "Substance".
Round 2 (M02) added its Unity half: the kit's materials made once (`MaterialLibrary`) and handed out through its face
(`MaterialFaces`), and the kit's shaders. Round 3 (M03) folded the exact copies in: the palm's leaf is the kit's flax (both
`Substance.Leaf`), the city's doors the kit's doorway, the anchor's stone the kit's stone only (its own grey fallback gone),
the sail its own swatch, people's skin and bone (`Substance.Skin`, `Bone`, read by the ship's hands and the city's people),
and the stand-ins' measured means and palette material (`StandInLooks`). Round 4 (M04) put the cities on it: each city look
(`CityLooks`, in the building kit since C164) is a kit look in its kind or under its city's layer, people's dark is `Substance.Hair`,
the city's people's darker skin `SubstanceKind.DarkSkin`, and the face makes a city's materials (`Averaging`, `Coloured`). Since C109 it holds the one material of a part a city's kit does not have yet (the user, 2026-12-04: "see at a glance
what still needs a material"): `Swatches.Missing` (magenta, no gloss, `PaintRecipe.Checker`), `Paint.Checker` (two checks
a side, white and black, the corner's check white so a mesh without UVs draws magenta), and `MaterialLibrary.Missing`
(through the face, `IMaterials.Missing`): made once from the kit's stone, magenta over the checker, glowing at
`Swatches.MissingGlow` so it reads in shade and from 300 m; the city's skins give it UVs a check every
`Swatches.MissingCheck` (0.5 m) metres (`KitDrawn.Checked`). It is not yet the states over a surface (wet, burnt, zapped: round 5), nor the
patches' burn numbers (`PatchMaterial`).

## As a module (R25)

- **Is:** `Boat.Materials` (M01), a leaf (the user, 2026-12-03: "make sure the material library doesn't create a
  spiderweb of coupling"): it references no assembly of ours, and only an assembly that names a library type references it,
  today the look, the land, the boats, the meteor, the player, the measurers (`Boat.Measure`), the scene's parts (`Boat.Parts`),
  the land's tests, its own, the city (`Boat.City`, `Boat.CityScene`), the island maker (`Boat.IslandMaker`) and the
  building kit (`Boat.Kit`, `Boat.KitDrawn`, C164). Their module rows in `tools/work/modules.txt` list `materials`, no other. A module never
  reaches another through the library. The lint's `reference` rule (`tools/work/rules/references.mjs`) fails a reference to it,
  or to any of ours, that nothing in the assembly uses.
- **Faces:** `Swatches.Of(substance, kind, form, variant)`, `KitPalette.SwatchOf(look)` and `SwatchOf(look, kind)` (M04: a kit look in a kind, by its `RecipeOf`), `SubstanceFamily.Of(substance)`,
  `SubstanceKind`'s kinds; `StandInLooks` (M03: `MeanOf(texture, side)` a texture's mean in linear light, kept a texture and
  side; `Afar(material, side)` the colour it averages to from afar; `Under(wanted, mean)` the colour a material is given to average a wanted one, past one where the painting is darker than the look (B379: chalk's gold straw over the dark bark painting was clamped to olive); `Paletted(from, palette, name)` a stand-in level's one
  material), read by the boats' stand-ins (side 16) and the city's plain and block levels (side 32); and the materials' face (M02, as `WaterFaces` is the hull's water), `MaterialFaces.Materials`
  (`IMaterials`): `For(look, theme, wet)` the material a kit look is drawn with, `Made` every one handed out; since M04 `Averaging(look, average,
  side, name)` a look's material coloured to average a city look's colour over its painting (KitDrawn's) and `Coloured(look,
  colour, bothSides, name)` one in a colour of the city's own (`CityHouses`' walls and roofs), each new for its caller to keep. The library
  fills it (`MaterialLibrary.Fill`, once the assemblies load, after `MaterialFaces.Reset` and before any scene, and as the
  Editor loads); read unfilled it throws naming its filler; a scene with no library answers no material. The face is here,
  not in World, since it names the kit's looks and World names nothing above it. `BuildingKit.For` and `Of` ask it. **May reference:** `Boat.World` and `Boat.Air` by its row (its shaders include the air's; its C# uses neither, so its `.asmdef` names none); the patches only when a round needs them. No DI framework, no shared "Common".
- **Shaders:** `Shaders/Kit.shader` (`Boat/Kit`) and `KitPatches.hlsl` (moved from the land by M02, their GUIDs kept; the
  boats' `Sail.shader` includes it; `KitBent.hlsl` places each lit pass on the screen by the world's bend, F27), with the one writer of the globals they read, `KitPatches` (`Show`, `Hide`, `Holes`;
  moved with them, so the library reaches no module above it; the cells on the graphics card stay the land's, `KitPatchCells`). `KitSunShadow.hlsl` draws the sun's shadow on the kit crisp where it meets its caster and softer the farther that is (a search of the shadow map for the caster's gap, then a filter that wide: `KitSunSpread` metres a metre, `KitSunSharpest` to `KitSunWidest`), handed to the lighting before it lights (`Light/Shaders/LeafShadow.hlsl` `OwnSunShadow`), so URP's own sixteen looks are not taken; a leaf alone still adds it as the difference, and where a dark place lets no sun in neither is asked (brief 582), only where the pipeline has soft shadows (the PC's; C149, the user's wall-shadow pair). `KitLit.hlsl` lights the kit term by term as URP does, but reads no shadow and adds no share of a light that gives a dot none (#1647); its numbers: `tools/ashore-bench`'s `--count kit`. No dot is thrown away but under `KIT_CUT` (`LooksCompiled.Cut`, set while a patch of the ship is nearly burnt or broken through; `KitCutTests`): a shader that may makes an Apple card draw every wall behind a wall. `KitGround.hlsl` stains a built thing's foot where a test ground has handed the kit its heights (`KitGroundStain`), and weathers a renderer marked `KitDrawn.Washed` (rendering layer 11: limewash and cob) with streaks, flakes and grime. **Tests:** `core/Tests.Materials/SwatchTests.cs` (the Editor's too until #1548), run by the core
  (`core/Tests.Materials/`, its row in `core/Tests.props`) and by the Editor (`Boat.Materials.Tests`), the core's own
  `core/Tests.Materials/MaterialRulesTests.cs` (a layer, a ratio, the missing look, the dyes, the tide line), and
  `Tests/MaterialLibraryTests.cs` (the Editor's: the face's lifecycle, a look made once, the scene's looks from their swatches),
  `Tests/StandInLooksTests.cs` (the Editor's: a texture's mean, a look from afar, a stand-in level's material).
  **Scene part:** `Editor/MaterialLibraryPart` (in `Boat.Parts` by `Editor/Boat.Parts.asmref`, order 680, before the
  kit's `BuildingKitPart`): the "Material library" with each look's material from its swatch, put as "materials" for the
  village's, the boats', the castaway's, the robot's and the city's parts. The materials stay in `Assets/Boat/Materials/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`;
  a change to a number the kit draws: `measure/land/kit-shots.mjs` and the golden views before and after.

## How it is built

- **A swatch** (`Swatch`): a colour, a gloss, the recipe its texture is painted by (`PaintRecipe`, one of `Paint`'s), how
  many planks run across its painting (`strips`), how long a painted plank is, whether both faces are drawn.
- **A substance** (`Substance`) is a family (`SubstanceFamily`: whether it floats, whether fire chars it or only soots it,
  what can be made of it: an oar, a plank, a wall ...) with its base swatch (`Swatches.Base`).
- **A layer** (`SwatchLayer`) changes only what it sets: a ratio over the colour (`TintRatio`, never a colour of its own) and
  any of the gloss, the painting, the strips and the plank length. A kind's tint, wood's forms (`SwatchForm`: plank,
  pole, bark) and the variants (`SwatchVariant`: fresh, worn, sealed, tarred, adzed, weathered: a log left bare to sun and rain, silver-grey, the fjord town's lofts, `CityLooks.GreyLog`) are layers, laid in that order by
  `Swatches.Of`, with a kind's bark over the bark form. A form or variant a substance has no layer for leaves it as it is.
- **Kinds** (`SubstanceKind`): wood's oak, ash, pine and palm; stone's flint, chalk and sarsen (the chalk city's); cloth's
  flax and wool; skin's dark (the city's people's darker skin, M04); fish's six, one a family of the fish the Life module's lines take
  (`FishFamily`: forage, reef, hunter, bottom, roamer, night; M10), the reef's warm, the bottom's and the night's dark, the hunter the
  family's own. Oak and ash land the downs' tones (`Natures`) on the wood's plank exactly, palm's bark the palm trunk's
  colour (`IslandsPart`), the stones and wool the chalk city's (`docs/design/cities/chalk/materials.md`); pine and flax are
  the family's own until their numbers are chosen.
- **The materials** (`MaterialLibrary`, M02): the scene's painted material a look (`looks`, laid by the scene part); a look
  in a theme or wet is made once from its painted one with `KitPalette.Of`'s colour (`For`), as `BuildingKit` made them
  before. Only `MaterialLibrary.cs` and the Unity half's files are Unity's: the core compiles the plain half's files by name
  (`core/GameModules.props`).
- **The kit's looks** (`KitPalette`, moved in from the land): each `KitLook` is a substance in a form and variant
  (`SwatchOf`): WornPlank wood plank worn, FreshPlank fresh, Log bark, Pole pole, Sealed pole sealed, Tarred plank
  tarred, Adzed plank adzed (the inside of a dugout's hollow: rows of shallow dished adze cuts, `Paint.Adzed`; C176), Thatch straw, Mat reed, Flax leaf, Sail and Cloth cloth (the sail on its own shader). `Strips` and
  `PlankLength` read the swatch. The themes (`KitPalette.Tint`) and wet (`WetBy`) are as they were: ratios over the
  painted colour.
- **Fish** (M10): `KitLook.Fish` is fish fresh from the sea (the variant `Fresh`, gloss 0.7, its scales catching the sun), drawn on
  the fish a hauled line lands (`LooseThings.MakeFish`, B293); `Worn` is fish dried on deck, duller and darker. Its painting,
  `Paint.Scales`, is laid for a Unity sphere's UVs (v up the fish's height): a silver-white belly and flank, an olive-grey back
  from `BellyTo` to `BackFrom`, a lateral line, and small soft scales in staggered rows. `tools/measure/land/landed-fish.mjs`
  pictures it on the ship's deck in sun and grey.
- **The paintings** (`Paint`, moved in from the look, and `PlankStrips`): planks, the dock's and the hull's planks, grain,
  bark, cloth. The palm's own (its bark darkened to its foot, its fronds) stay the look's, `PalmPaint`, since they read
  the palm's plan.

- **Paving** (#1769): a stone and a way of laying it (`PavingSubstance`, `PavingLaying`), its age and upkeep said place by place (`PavingAt`), every stone worked out once (`PavingLaid`: the
  shader's map, `Numbers` for a material, `Mean` for the mesh's corners, `DropAt` for a foot, `Growths` for the weeds, `Way` for a corner's place among the stones: a street gives its own, across and along it, so its rows bend with it; `PavingWeeds` how near a weed is drawn). Drawn by `Shaders/Paving.shader` over `PavingAged.hlsl`; the city in
  the cave's fixed form is `Paving.hlsl` alone, by the land's `PavedRock.hlsl`. The sums of where a stone lies are written twice, `PavingPattern` and the shader: change both. A new laying's `afar` is
  measured (the road near by against the same road with `_PavingShape`'s width set to next to nothing), or a line shows where its stones end. The report and its pictures: `docs/research/looks/paving-in-the-library/`.

- **The flora palette** (`FloraKind`, `FloraPalette`, F60): each warm-island plant kind's three leaf greens (sunlit warm
  and light, mid, shade cool and deep), underside, new and dead leaf, flowers, fruit, bark, other leaf forms (red ti, a
  turning almond) and its tint range (a hue turn and a brightness spread a plant takes from its seed), linear colours
  written as the sRGB hex a painter reads (`FloraPalette.Hex`). The game's plants take it (`FloraPalette.ShaderTint`, the
  look's flora shapes; the study `docs/design/studies/island-flora/kit/`). Its rules (the three greens step from warm sun to cool shade,
  undersides paler and greyer, dead leaves warm) are `core/Tests.Materials/FloraPaletteTests.cs`.

- **The rain on it** (#1110, off): `WetStuff` (how porous, how smooth when wet, in URP's clear coat slots), `WetWeather` (how wet, from the weather's rain), `TownRain` (the one writer of
  the globals), `Shaders/KitWet.hlsl`, `KitWetField.hlsl`, `WetMirror.shader`. The study: `docs/design/studies/towns-in-the-rain/`.

## Gotchas

- **Bit for bit (M01):** the kit's numbers are what `BuildingKitPart` wrote before, and `SwatchTests` holds each look to
  them by its bits. A layer's sums run in doubles and round to a float once a step (`TintRatio.Over`), so a ratio can
  land exactly on a float; the ratios were found that way (the shortest decimal that lands), and a new one must be too:
  `(float)(from * ratio) == to` for each channel, or the test fails.
- **The rule against a substance outside the library** (`tools/work/rules/materials.mjs`, the lint's `material`): the
  kit's shader found by name, a material made from the kit's or Lit, a colour written to a material, a static colour
  named for a substance, outside this folder, warn while `tools/work/materials-known.txt` lists the file at that count;
  a new file or a grown count fails. The list may only fall, round by round (the sea, the sky, the air, the far view
  and the chart are no substance, and are not counted).
