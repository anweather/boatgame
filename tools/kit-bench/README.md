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
- A scene's light: `--lit 1` lights its lamps (each recipe's glows, the forty nearest) and what glows; `--shade 0.22` is the least of the
  sky's light left under a broad cap (`KitRecipe.canopies`); `--haze metres,from`; `--high`, `--low` and `--glow` colour the sky from the
  zenith to the horizon and round the sun; `--whole 75` is how far things are drawn whole; `--fine 1` a quick draft.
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

## A film

`node tools/kit-bench/film.mjs tools/kit-bench/walks/caps.json out.mp4` films a walk through a town at 1280 x 720 and 24 frames a second, needing
ffmpeg besides what the bench needs. The town is made once (`Meshes/Film.cs`, about a minute, kept in `build/film-<name>/` until the town's code
changes) and stays in memory; only the eye, the light and a boat move, so a frame is 1.8 s on four cores (2.5 s with the mirroring water)
where a picture is 20. A worker a core, each about 2.3 GB: draw nothing big beside it on a machine of 16 GB.

- `--check` finds the way and checks it, drawing nothing: a body 0.3 m wide and 1.7 m tall at every frame, a step under its feet, the head no
  faster than 40 degrees a second. A FAULT names the second, the place and what is touched; `near` is only close to the eye.
- `--size 640x360 --fps 2` is a rough cut to look at (0.5 s a frame); `--stills 3,17.5` pictures at those seconds; `--from`, `--to` a part;
  `--take 2` one take; `--workers 1` beside other work; `--go-on` draws only the frames a stopped run left; `--crf` the size of the file.

A walk file (`walks/`), all places `[x, z]` in the ground's metres:

| Key | What |
|---|---|
| `key`, `hour` | the settlement, and 1 dawn, 2 noon, 3 dusk for the cap landing's own people |
| `about` | rough lines of the way: the ground, grass and stones are fine along them |
| `folk` | people for a town with none of its own: `[x, z, up (0: on the floor there), turn, pose]` |
| `mirror`, `canoe` | water that mirrors the town; a canoe under the eye in a `free` take |
| `lights` | the light at named hours (`lightsOf` in `film.mjs` has what is left out) |
| `takes` | each a walk without a cut, joined to the one before by `dissolve` seconds; `lights` `[[share of the take, name], ...]`, the shadows cast from the first's sun |
| a take's `places` | `at`, `up` metres over the floor (`level`: over the datum), `home` (then `at` is in that building's own frame), `pace`, `stay` seconds |
| a take's `looks` | from place `from` (2.5: half way from the third to the fourth), `after` seconds, the eyes rest on `to`; `null`: ahead, turned `turn` degrees, `down` metres a metre |
| `free`, `rolling`, `standing`, `soft`, `stature` | drawn straight between its places (a boat); does not stop at its end; starts still; how much its corners are cut; the eye's height |

What it cannot do: its people stand still, lamps cast no shadow, and the sun keeps its place within a take.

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
  stones are boxes, its trees a trunk and cards of leaves, the water a glossy face that mirrors nothing, the far air clear;
  there is no haze unless asked for. The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/*.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
