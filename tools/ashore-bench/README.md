# The ashore bench: an ordinary island's pictures from where a player stands, without Unity (#202)

A made island raised by the game's own raising steps (their made halves, in the core) and drawn by the game's own shaders
on a software Vulkan driver (Mesa's lavapipe), through the sky bench's host (`../sky-bench/host.c`).

## Use

Set up the machine as `tools/sky-bench/README.md` says (lavapipe, the Vulkan headers, dxc, spirv-cross, .NET 8), then:

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll find 1 2 3        # seed, key, kind, form, radius, peak, km from home
node tools/ashore-bench/bench.mjs draw 1 536936480 out/ --name downs   # five eyes, about 10 s
node tools/ashore-bench/bench.mjs draw 1 536936480 out/ --eyes in40,in200 --size 1600x900 --plants
node tools/ashore-bench/bench.mjs sheet out.jpg "Title" 5 560 out/downs-landing.png="Green downs|the landing" ...
```

- `--eyes`: `landing` (the shore of the landing, looking in), `in<metres>` (so far along the trail from the landing to
  the island's best view), `back` (from there toward the landing), `wood` (where most stands), `top`, `far` (the far side's shore),
  `sea` (from a boat), `road` (on a road, looking along it), `by-<Kind>` or `by<metres>-<Kind>` (before the thickest stand of a plant, e.g. `by-Vane`), or `x:z:up>x:z:up` (metres from the island's middle, up from the ground). An eye steps clear of rocks and bushes.
- `dotnet tools/ashore-bench/build/laid/ashorelaid.dll counts 1:536936480 ...`: a line today and a line planted: what stands
  there, then the plants' triangles near (30 m), middle (300 m), far and all, in the dearest of twelve ways looked, the most of
  the first five eyes. `... home <seed>`: the same at six places on the home island as raised today.
- `--plants`: the island with `-island-plants` on. Without it, as the game raises it today.
- `--animals life` (#246): the island's animals too, stepped by the clock with the eye for its crew; add `fish`, `hush`, `coming` (weather),
  `egg`, `lead` or `crabheld` to the word (`lifefish`, `lead`) for what the hand and the sky do. The eye `see<metres>-<Kind>[-<which>]` stands so far from a
  company and looks at it; `--film <frames>` takes ten a second, `--crew walk|run|creep` walks the eye in after 1.5 s.
  `--animals parade:Goat:6:1.4+Deer:10:2.4` lines up a kind's poses (metres off, metres apart), one kind a frame of `--film`.
  `ashorelaid.dll life <seed>:<key> ...`: who lives there, who is met at the landing, and what a frame costs.
- `--beasts` (K44, #1634): dinosaurs. `--beasts walk:26:90+raptor-look:2:150` parades one body an eye (what, metres off, degrees turned; `walk`, `browse`,
  `drink`, `lie`, `walkcalf`, `raptor-stand`, `-walk`, `-rush`, `-low`, `-lie`, `-look`; the eye `stage` is open ground), `--look ahead:aside:up` where
  each eye looks. `--beasts life --plants` on their island (seed 1: 537722720): `--look` places each eye: `beast:<herd>:<member, -1 the
  calf>:<metres>:<degrees>:<look up>`, `pack:<which>:<metres>:<degrees>:<up>`, `print|dung|nest|camp:...`, `dawn:<herd>:<member>:<from m>:<to m>:<eye up>:0:<up>`,
  `rush:<x>:<z>:<Clicking|Silent|Rushing>:<seconds in>`; `--day`, `--hour`, `--film <frames>`, `--rate <a second>`; `--shade <m>` the shadow's reach.
- `--size`, `--fov`, `--hour`, `--weather` (as the sky bench's), `--wind` (m/s), `--clock` (s), `--set _Name=a,b,c`, `--keep`.
- Beside the pictures a `.json` says what stands on the island, each picture's triangles of plants near (30 m), middle (300 m) and far,
  and every number the shaders read that nothing set.
- The sky of an hour and a weather is drawn once (about a minute) and kept in `build/skies/`.

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the ground, rocks and path stones | `Land.shader`, its corners, maps and colours from `GroundStep`, `RocksStep`, `PathStonesStep`, `GroundLookStep` and `GroundPalette` |
| the grass | `Grass.shader`, its eight shells on `GrassPlan`'s patch round the eye |
| the plants and trees | `ForestTree.shader`, the shapes and places as `PlantStand` and `FloraStand` lay them, at the levels their distances show |
| the sky and the light | the sky bench's, at the hour and weather asked |
| the tone curve | `ToneCurve.shader` |

## What stands in

- The sea is a plain stand-in (`around.hlsl`): judge nothing of it.
- The palms are drawn by the trees' shader in their own bark's and fronds' colours, without `PalmStand.shader`'s gloss.
- The sky's light is three colours (above, level, below), not the nine numbers a colour Unity gathers from its sky; no shade in corners (SSAO).
- One 4096 shadow map round the eye in place of four cascades, ended at 50 m as the game's; no cloud shadows; each pixel drawn 2 x 2 in place of 4x MSAA.
- The levels change at a thing's own distance, not a square's, and do not cross-fade. The far shape past the raised island is not drawn.
