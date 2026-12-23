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

- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
