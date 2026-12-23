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
- `node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name]` takes a study's whole set again, about 15 s a
  picture: `docs/design/studies/city-from-ground/quarters/stilt/views.json` is a list to copy.
- A scene's light, by itself or with the above: `--lit 1` lights its lamps (each recipe's glows, the forty nearest) and what glows; `--shade 0.22` is the least of the
  sky's light left under a broad cap (`KitRecipe.canopies`); `--haze metres,from`; `--high`, `--low` and `--glow` colour the sky from the
  zenith to the horizon and round the sun; `--whole 75` is how far things are drawn whole; `--fine 1` a quick draft.
- A scene's weather and hour: `--wet 0.8` darkens and shines the ground after rain; `--mist high,metres` lays mist low; `--sea r,g,b,r,g,b,metres` is the
  sea's colour shallow and deep and how far down it clears; `--hour morning|day|evening`, or an hour as 18.6, sets the home village's 24 people (`HomeVillageAlive`), and
  `--film frames,a second,from` draws it that many times over (five frames at a time; `149-villages-alive/film.mjs` joins them). `BENCH_PEOPLE=unity/Assets/Boat/People/Whole` gives the bodies.
  The home village stands on the real grown island (`HomeIslandGround`), with its own palms.
- `--walk <walk.json>` with `scene cap-landing` and `--film` moves the eye along a walk through the caps, its people making way for it (`-<walk.json>`: nobody does);
  the walk is made by `make-way film` of `core/Islands`, the whole film by `docs/design/studies/149-make-way/film.mjs`.
- `--hour dawn|noon|dusk` with `scene cap-landing` puts the town's people where its day has them (`CapTown.Folk`), drawn by `Meshes/Person.cs`.
- `node tools/kit-bench/views.mjs <place> <folder> [--only green,market-dusk] [--fine 1]` takes a place's whole set, four at a time, from
  the eyes and lights in `views/<place>.json`. `town-maps.mjs` draws a town's key map, flow and walks from the facts `cap-town <folder>` writes.
- `rooms <settlement key> <views file> <folder> [--only <pattern>]` draws rooms from within, each view a line of the file (`name | building's
  name | noon, low or night | eye | at | fov | metres cut open at`, in the building's own frame), several buildings joined by `+` side by side from above. E.g.
  `node tools/kit-bench/bench.mjs rooms cap-landing docs/design/studies/city-from-ground/quarters/cap/inside/views.txt out/ --fine 1`: 25 views in about 100 s, four at a time.
- A room is lit by the game's `KitIndoors.hlsl` with its numbers from the recipe's `storeys` (`KitStorey`), so only a kind that fills them is lit so. `--indoors
  fire,lamp,windows,small` is how bright each burns. The bench's own: daylight through the windows, the small lights, and the sun on a room's floor; the game has none of the three.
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
  stones are boxes, its trees a trunk and cards of leaves (a mangrove on its prop roots), its people the forty real ones in the home village and turned shapes 1.8 m tall elsewhere. The
  water mirrors the scene drawn upside down, and the sky, the haze and the lamps' bloom are our own sums (`water.hlsl`). The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
