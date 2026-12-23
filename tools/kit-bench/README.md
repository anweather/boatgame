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
  `boathouse`) draws buildings of the plan that differ most (`SettlementKinds.Shown`), or `--variants` by their place in the plan.
- `scene <settlement key> <name> <folder> --eye x,up,z --at x,up,z [--figure x,z[,up] ...] [--reach metres] [--whole metres] [--plain metres]` draws the whole
  settlement on its worked test ground from an eye in it (`Meshes/Scene.cs`; x and z the ground's metres, up from the ground
  or the water): whole within 75 m, plain to 520 m and its far shapes past that (`--whole 0` pictures the plain shapes close by,
  `--whole 0 --plain 0` the far ones), the turf and the fjord's walls past the ground too, 15 to 20 s a picture. E.g. the fjord town's street:
  `node tools/kit-bench/bench.mjs scene fjord-town street out/ --eye 375.6,1.7,739 --at 373.6,2.9,800 --fov 62 --sun 34,150`.
- A scene's air and light: `--high r,g,b` (the sky overhead; `--behind` is its horizon), `--haze metres`, `--lamps brightness` (the
  recipes' glows lit, with a soft bloom). An eye's `up` is from the ground, the water or a boardwalk (`SettlementPlan.decks`), whichever is highest.
- A scene's people: `--figure x,z[,up[,turn[,pose]]]`, the pose one of `stand walk carry sit floor squat work reach wave play
  pole give child run swing swim mend` (`bench.mjs`, `poses`; a sitter's `up` is the deck's, its seat 0.45 m over it). `--lit 1` lets the 160 lamps nearest the view
  light what stands near them, with no shadows of their own: a night street can be judged, not its shadows.
- `node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--size 960x540]` takes a study's whole set again, about 15 s a
  picture: `docs/design/studies/city-from-ground/quarters/stilt/views.json` is a list to copy.
- A scene's light, by itself or with the above: `--lit 1` lights its lamps (each recipe's glows, the 160 nearest) and what glows; `--shade 0.22` is the least of the
  sky's light left under a broad cap (`KitRecipe.canopies`); `--haze metres,from`; `--high`, `--low` and `--glow` colour the sky from the
  zenith to the horizon and round the sun; `--whole 75` is how far things are drawn whole; `--fine 1` a quick draft.
- A scene's weather and hour: `--wet 0.8` darkens and shines the ground after rain; `--mist high,metres` lays mist low; `--sea r,g,b,r,g,b,metres` is the
  sea's colour shallow and deep and how far down it clears.
- A place's own people: `--hour dawn|noon|dusk` (7.3, 12 and 19 on the clock) or an hour such as 18.6. In the home village they are its 24 real
  ones as they live by the clock (`HomeVillageAlive`, `Meshes/FolkLaid.cs`), near the eye in their near bodies with
  `BENCH_PEOPLE=unity/Assets/Boat/People/Whole`; elsewhere stand-ins at the nearest of the place's three hours (`MadePlace.folk`).
  `--film frames,a second,from` draws the real ones moving, so many pictures from so many seconds after the hour (five at a time;
  `docs/design/studies/149-villages-alive/film.mjs` joins them).
- The home village stands on the real grown island (`HomeIslandGround`), with its own palms.
- `--smooth` with `draw`: more shadow bias, for grown (smooth) skins such as `village:cap-landing "stem cap house"`.
- `python3 tools/kit-bench/kind_sheet.py <folder> <picture stem> <out.jpg> "<title>"` puts one kind's pictures on one sheet for
  the user: the corner large, the four sides, the four variations with what each is.
- `scene new-village:<seed>:<days since the landing>[:<crew>] <name> <folder> --eye x,up,z --at x,up,z [--reach metres]` draws
  the new village on its island (`core/Islands/NewVillageScene.cs`, `Meshes/Scene.cs`), 15 to 40 s a picture; an eye 14 m up or
  more is taken as looking from above. `new-village marks <seed>` (core/Islands) says where things stand. Its huts, palms and
  people are plain stand-ins. `python3 tools/kit-bench/new_village_sheet.py <folder> <out.jpg>` makes the user's sheet.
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

- In a scene, what the game draws by its own shaders: the ground is a painting a ring of the core's looks and palette (the
  fjord's walls past it one colour a face), its stones are boxes, its trees a trunk and cards of leaves (a mangrove on its prop roots), its people turned shapes (`Meshes/People.cs`) but for the home village's, which are the game's own bodies. The
  water mirrors the scene drawn upside down, and the sky, the haze and the lamps' bloom are our own sums (`water.hlsl`). The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building (8192 round a scene) in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
