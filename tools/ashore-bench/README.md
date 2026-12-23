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
  the island's best view), `back` (from there toward the landing), `wood` (where most stands), `top`, `far` (the far side's shore), `weather` and `lee`
  (the shore to the weather and away from it, looking in), `crown` (from the view toward the island's one great thing),
  `sea` (from a boat), `road` (on a road, looking along it), `by-<Kind>` or `by<metres>-<Kind>` (before the thickest stand of a plant, e.g. `by-Vane`), or `x:z:up>x:z:up` (metres from the island's middle, up from the ground). An eye steps clear of rocks and bushes.
- `dotnet tools/ashore-bench/build/laid/ashorelaid.dll counts 1:536936480 ...`: a line today and a line planted: what stands
  there, then the plants' triangles near (30 m), middle (300 m), far and all, in the dearest of twelve ways looked, the most of
  the first five eyes. `... home <seed>`: the same at six places on the home island as raised today.
- `--plants`: the island with `-island-plants` on. Without it, as the game raises it today.
- `--size`, `--fov`, `--hour`, `--weather` (as the sky bench's), `--wind` (m/s), `--clock` (s), `--set _Name=a,b,c`, `--keep`.
- Beside the pictures a `.json` says what stands on the island, each picture's triangles of plants near (30 m), middle (300 m) and far,
  and every number the shaders read that nothing set.
- The sky of an hour and a weather is drawn once (about a minute) and kept in `build/skies/`.

## The legends filmed (#1633, #1635)

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll legends 1 2 3     # the islands that hold one, by key
node tools/ashore-bench/bench.mjs film 1 538116084 beach out/ --name beach --from -4 --frames 144 --rate 8 --hour 12
```

- Shots of the shadow: `beach`, `hill`, `deck` (800 m off, on its way out), `birds`, `streak`; `--from` is seconds from its first
  touching land, `--passing <n>` picks another day's. Of the tracks: `found`, `near`, `follow`, `water`, `lay` (use `--hour 21`).
- `--fine 2` draws each pixel 2 x 2 (1 by default); a film is 640x360 and takes about a second a frame; `ffmpeg` joins it.
- Standing in: the birds (the game's shapes and places, plain paint), the deck and the mate (boxes), no moon at night.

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
