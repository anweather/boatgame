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
- `draw <seed> home <folder>`: the home island with its village (`Laid/HomeScene.cs`); `--plants` is `-home-planted`. Its eyes: `sea<metres>` (over 2.4 km
  the far shape is drawn; `near<metres>` and `far<metres>` draw the island itself or its far shape from the same place), `path<metres>`, `bend1` to `bend5`, `last`, `top`, `topgap`, `rest` (behind the seat), `grove`, `gardens`, `gardens2`, `wood`,
  `midnear<metres>[@<degrees>[@<up>]]`, `midfar...` and `midnone...` (any island too: itself, its far shape, neither) measure from the island's middle, as the game's hand-over does, turned from the
  village's way: judge the hand-over by these with `--plants`, for `near2200` from the dock is 3.1 km off, where the game draws no hill tree (they end at 2.6 km). `woodway`, `onward`, `stream`, `lee`, `weather`, `shore`, `farside`, `farsea`, `dock`, `behind`. At most about nine eyes at a time. `home <seed> [--plants]`: its
  counts at six places; `home-map <seed> <file.ppm>`: where everything is.
- `ashorelaid.dll where <seed> [--at sea,off,beach,down] [-all-new, or any of the game's switches]` (#1647): every triangle the game hands over at four places of the home
  village, part by part: out of view, behind a hill, under two pixels, seen, and what goes into each of the sun's four shadow squares. Half a minute.
- `--count land` (or `grass`, `tree`, any pass drawn; #1647) draws no picture: what that pass does at each dot, its sums and texture reads added up as the branches are truly taken (`counting.mjs`), at the picture's own size.
  It counts work, not time, and only that pass alone, what stands before it left out. `ASHORE_BENCH_SCRIPTS=<another checkout's Scripts> ASHORE_BENCH_BUILD=<its own folder>` does it for another version's shaders.
- `--count kit` (#1647, 397) counts the houses' own shader with URP's own lighting, the fire's, the hearths' and the six nearest lamps' lights, the rooms and the ground's stain (`kit-real.mjs`; Unity's files as
  `tools/check/unity-compile.mjs` fetches them, so run that once). `--alone` draws that pass instead, as raw floats, to lay two versions beside each other; `--shadeless` with no shadow of the sun. A thatch or a cloth is drawn as any wall is: judge no look by it.
- `--turn` with `--count` counts every dot a pass draws and throws away too, as a card does that runs a cut dot to its end, over what stood there before; so eight layers of grass are eight. `--fire-shade 0|1|2` with `--count kit` throws the bonfire's shadows from the village's shapes, whole or lighter;
  `where ... --shade-least <n>` counts them so, and says what the fire's six faces are handed.
- The bench's own two night views are the eyes `village-night` and `dock-night` of `home`, and places of `where`, whose "in turn" is what a card pays that draws the houses as they are handed over and cannot leave out what a later wall hides.
- `--shown`: the ground, rocks and stones in the shapes the game shows the first eye, without what a hill hides (one eye at a time).
- The light through a leaf is on as in the game (`--leaf 0` without it); `--beside` draws each eye without and with it (`_was`, `_now`). `--looks` is `all` of itself: the sky bench's, and `shade-kept` and `evening-light` for the land; `none`, or a few by name. `--month 0.03` holds the moon.
- `--laid <folder>` keeps the island laid between runs, so a round on a shader alone takes seconds; empty it when the C# changes.
- `--gorge`: with `-worn-gorges`, and the eyes `g<along>:<aside>:<up>>...` (docs/design/studies/worn-gorge); `--cliffs`: with `-broken-cliffs`, on any made island (451); `BENCH_CLIFFS_AT=0` draws them no finer than 4 m (1: 2 m), as they stand while the finer are still being made.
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
- `draw <seed> cay <folder>` and `draw <seed> near <folder>` (#1700, `Laid/PlaceScene.cs`): the made starting cay with what lies on it (add `--set _BeachLook=1,0,0,0`), and the near isle
  with its village. Their eyes: `side:ahead:up>side:ahead:up` in the cay's own metres or the village's; `rock<nth biggest>:<metres>:<bearing>`; `by<Plant>:<which>:<metres>:<bearing>`.
  The cay's painted looks (`KitPaintings`) are drawn by cutting their faces fine, so its `Strewn` triangles are the bench's, not the game's. The village is in plain colours.
- `ashorelaid.dll flora <seed> <how many>`: the nearest islands with the flora, their tree heliotropes and stones.
- `--size`, `--fov`, `--hour`, `--weather` (as the sky bench's), `--wind` (m/s), `--clock` (s), `--set _Name=a,b,c`, `--keep`.
- Beside the pictures a `.json` says what stands on the island, each picture's triangles of plants near (30 m), middle (300 m) and far,
  and every number the shaders read that nothing set.
- The sky of an hour and a weather is drawn once (about a minute) and kept in `build/skies/`.

## The far shape against the island

`node tools/ashore-bench/far-near.mjs <folder> [--island <key>] [--sides 0,180] [--judge]` draws both from 2.2 km in three lights and fails when 21 patches' colours or the outline part (`far_near.py`; its limits are home's;
`--judge` measures what is drawn already). The largest made islands cannot be drawn: the game lets their grid go.

## The legends filmed (#1633, #1635)

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll legends 1 2 3     # the islands that hold one, by key
node tools/ashore-bench/bench.mjs film 1 538116080 beach out/ --name beach --from -4 --frames 144 --rate 8 --hour 12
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
- The palms are drawn by the trees' shader in their own bark's and fronds' colours, without `PalmStand.shader`'s gloss; their crown for `--leaf` is measured, where the game's is each palm's own.
- The sky's light is the game's nine numbers a colour, worked out from the bench's own sky; no shade in corners (SSAO).
- One 4096 shadow map round the eye in place of four cascades, ended at 50 m as the game's; no cloud shadows; each pixel drawn 2 x 2 in place of 4x MSAA.
- The levels change at a thing's own distance, not a square's, and do not cross-fade. The far shape past the raised island is not drawn.
