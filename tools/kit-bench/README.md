# The kit bench: a building's pictures without Unity

One kind of building, made from its recipe by the game's own plain code and drawn by the kit's own shader on a software
Vulkan driver (Mesa's lavapipe), through the sky bench's host (`../sky-bench/host.c`). What it can and cannot judge, held
against Unity: `docs/research/kit-bench/README.md`.

## Use

Set up the machine as `tools/sky-bench/README.md` says (lavapipe, the Vulkan headers, dxc, spirv-cross, .NET 8), then:

```sh
node tools/kit-bench/bench.mjs draw bone "rib house" out/
node tools/kit-bench/bench.mjs draw village:coastal-village house out/ --count 9
node tools/kit-bench/bench.mjs beside out/ours.png kept.jpg side.png --part 0.3,0.1,0.7,0.8 --kept-part 0.3,0.1,0.7,0.8
```

- `draw` writes `<place>-<kind>-street`, `-right`, `-back`, `-left`, `-corner` (from 1.7 m) and `-sheet` (each variation
  from its corner, all from one distance so their sizes compare) and a `.json` of the facts, the light and the seconds.
  A wrong place or kind prints the names there are. The variations are those `measure/city/kit.mjs` lays (seed 13, a
  common type's four blueprints); a village's are its houses in the plan's order.
- `village:<key>` with one of a town's own kinds (`village:fjord-town "wharf store"`, `"town house"`, `church`, `"loft on posts"`,
  `boathouse`) draws buildings of the plan that differ most (`FjordTownKit.Shown`), or `--variants` by their place in the plan.
- `scene <settlement key> <name> <folder> --eye x,up,z --at x,up,z [--figure x,z[,up] ...] [--reach metres]` draws the whole
  settlement on its worked test ground from an eye in it (`Meshes/Scene.cs`; x and z the ground's metres, up from the ground
  or the water): whole within 75 m, 15 to 20 s a picture. E.g. the fjord town's street:
  `node tools/kit-bench/bench.mjs scene fjord-town street out/ --eye 375.6,1.7,739 --at 373.6,2.9,800 --fov 62 --sun 34,150`.
- A scene's air and light: `--zenith r,g,b` (the sky overhead; `--behind` is its horizon), `--haze metres`, `--lamps brightness` (the
  recipes' glows lit, with a soft bloom). An eye's `up` is from the ground, the water or a boardwalk (`SettlementPlan.decks`), whichever is highest.
- A scene's people: `--figure x,z[,up[,turn[,pose]]]`, the pose one of `stand walk sit carry pole give child run swing swim mend`
  (`lib.mjs`, `poses`; a sitter's `up` is the deck's, its seat 0.45 m over it). `--lamp-light strength` lets the 48 lamps nearest the view
  light what stands within 16 m of them, with no shadows of their own: a night street can be judged, not its shadows.
- `node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--size 960x540]` takes a study's whole set again, about 15 s a
  picture: `docs/design/studies/city-from-ground/quarters/stilt/views.json` is a list to copy.
- A scene's light, by itself or with the above: `--lit 1` lights its lamps (each recipe's glows, the forty nearest) and what glows; `--shade 0.22` is the least of the
  sky's light left under a broad cap (`KitRecipe.canopies`); `--haze metres,from`; `--high`, `--low` and `--glow` colour the sky from the
  zenith to the horizon and round the sun; `--whole 75` is how far things are drawn whole; `--fine 1` a quick draft.
- A scene's soft sky: `--skies 48` cuts the sky into that many lights, each with its own shadows (`skylight.hlsl`), so a court or a narrow lane is as
  dark as it is (`--skies 48,gain,metres,share`: the share given to rooms, none without); `--bounce r,g,b,share` is what the ground throws back. For a
  white place. The game has nothing like it: judge shapes and shade by it, and how the game will look without it. About 10 s more a picture.
- Still water that is not the sea (a pan of brine, a cistern) is a skin whose look the place names (`MadePlace.still`): a mirror at the sea's level, the sky's
  reflection above it. A column of smoke (`MadePlace.column`) and the ship on a slip (`MadePlace.ship`) are the place's to say too.
- `--snow 0.8` lays snow where the sun falls (set it overhead, `--sun 86,205`) and lets it fall; not within a room (`--in`). A person dresses as their place says
  (`PersonDress`: light, a long robe, a hooded coat). A place's own `glows` come before another place's of the same look.
- A scene's weather and hour: `--wet 0.8` darkens and shines the ground after rain; `--mist high,metres` lays mist low; `--sea r,g,b,r,g,b,metres` is the
  sea's colour shallow and deep and how far down it clears; `--hour morning|day|evening` picks the home village's people (`HomeVillageFolk`).
  The home village stands on the real grown island (`HomeIslandGround`), with its own palms.
- A scene's soft sky light: `--skies 48` cuts the sky into that many lights, each with its own shadows (`skylight.hlsl`), so a room, a court or a
  narrow lane is as dark as it is; with it `--sky-gain`, `--sky-reach metres`, `--bounce r,g,b` (what the ground throws back) and `--indoors 0.16` (its share
  where no sky is seen). The game has nothing like it: use it to judge shapes and shade, not how the game will look. The salt quarter's
  `views.json` sets them. Its people are drawn from `SaltFolk` by `Meshes/SaltFolkDrawn.cs`, and its brine is a still mirror (`salt.brine*`, `salt.sweetwater`).
- `scenes.mjs --draft` takes the set small and rough; `"whole": 30` on a view is how far that view is drawn whole.
- `--smooth` with `draw`: more shadow bias, for grown (smooth) skins such as `village:cap-landing "stem cap house"`.
- `python3 tools/kit-bench/kind_sheet.py <folder> <picture stem> <out.jpg> "<title>"` puts one kind's pictures on one sheet for
  the user: the corner large, the four sides, the four variations with what each is.
- `--count`, `--variants a,b,c`, `--seed`, `--which 3` (the one the big pictures show), `--furniture` (a piece),
  `--views corner`, `--no-sheet`, `--no-figure`, `--size`, `--fov`, `--eye x,y,z --at x,y,z` (in the plot's metres: x along
  the street, z back from it), `--sunk 1` (the ground's height up the building).
- The light: `--sun high,from` (degrees up, and from north), `--sun-strength`, `--sun-colour`, `--sky`, `--side`, `--ground`,
  `--behind` (colours 0 to 1 as Unity's inspector shows them). `--set _Name=a,b,c` sets any global of the shader.
- `beside` sets a kept picture, ours and ours half laid over it side by side (Python with Pillow).

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the forward and shadow passes | `Materials/Shaders/Kit.shader` with `KitPatches`, `KitSunShadow`, `KitGround`, `KitBent`, `KitIndoors`, `Air` |
| the building | `KitBuildings`, `KitBlueprints`, `BoneWall`, `TestGroundVillages`, `QuarterPieces`, `KitMesh` (core) |
| each look's gloss and painting | `MaterialLibraryPart.cs`, `Materials/*.mat`, `Textures/*.png`; the plait and the checker by `Paint.cs` |
| the sun, sky, camera, pad and figure | `Kit/Editor/WorkbenchPart.cs` |
| the tone curve | `ToneCurve.shader`, `ToneCurve.cs` |

## What stands in

- In a scene, what the game draws by its own shaders: the ground is one colour a face from the core's looks and palette, its
  stones are boxes, its trees a trunk and cards of leaves (a mangrove on its prop roots), its people turned shapes 1.8 m tall. The
  water mirrors the scene drawn upside down, and the sky, the haze and the lamps' bloom are our own sums (`water.hlsl`). The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
