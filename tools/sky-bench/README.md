# The sky bench: the sky's pictures without Unity (#1547)

The game's own sky shaders, as they stand, compiled by Microsoft's shader compiler (dxc) to SPIR-V and drawn on a
software Vulkan driver (Mesa's lavapipe), so a look can be tried on any Linux machine with no graphics card, several
side by side. A picture takes about 20 s (1280x720: about 3 s to compile, 12 to 15 s to draw).

What is the game's own, included or read and never copied:

| Part | From |
|---|---|
| the sky's skybox pass | `Sky/Shaders/Sky.shader` (with `SkyCommon.hlsl`, `SkyOver.hlsl`, `StarField.hlsl`, `Air/Shaders/Air.hlsl`) |
| the air's small table | `Sky/Shaders/SkyTable.shader`, drawn first, as `Sky.FillTable` does |
| the clouds | `Sky/Shaders/CloudPass.shader`'s Trace and Resolve, at half size, a quarter of the pixels a frame in `CloudFeature`'s turn, kept over 48 frames (`--frames`), then laid in by the skybox (`_CloudsFromPass` 1) |
| the tone curve | `Sky/Shaders/ToneCurve.shader`, its knee and spread read from `Sky/ToneCurve.cs` |
| the heaps' two wide fields (with `_CloudFluff` on) | `CloudPass.shader`'s Fields and Wander passes, drawn first, as `CloudFields.Make` does |
| the noise volumes and footprints | `CloudNoise` (core), mips made by halving as Unity's `Apply(true)` does |
| the combed cirrus's threads (`--looks cirrus-combed`) | `CirrusWisps` (core), one repeating tile of two channels read with 8 times anisotropy as `CirrusCombed` asks |
| the air's two tables | `Atmosphere` (core), rounded to half floats as `AtmosphereTables` keeps them |
| the weather map, its sheets and ceilings | `WeatherCells.Now` and `At`, `WeatherMapBake` (core) for the seed at the eye, `Sky.MapSize` round it |
| the sun's way, the sky's light on the clouds, the deepening, the drift, the cirrus's grid, the islands' clouds | `Sky.SunDirection`, `Atmosphere.Sky`, `SkyDeep`, `CirrusGrid`, `WeatherCells.Steering`, `IslandsSeen`, `Sky.LandCloudsNearest` (core) |

What stands in, and why:

- `include/Packages/.../Core.hlsl` and `Blit.hlsl`: the few macros and functions of URP the passes use (the texture
  macros, the full-screen triangle, `_WorldSpaceCameraPos`, `unity_FogColor`).
- `camera.hlsl`: the skybox's and the table's vertex shader, one triangle over the picture with each corner's view
  direction (Unity draws the skybox as a mesh).
- `Inputs/Program.cs` works out the few sums `Sky.cs` does in its `Apply` and `Air` and does not hand out (the eye's
  adaptation, the horizon's and the ambient light, the veil, the gloom): each line names the global it sets.
- The resolve's history starts empty and the camera holds still, as a golden view's take does after its 90 frames.
- Render targets are 32-bit floats where the game's are 16.
- No sea, island, boat or glow is drawn: below the horizon is the haze only, and the sun's glow (bloom) is not added.

What only a running game knows is set by hand from the view (`--hour`, `--x`, `--z`, `--eye`, `--seed`, `--world`)
or left at zero, and `draw` names every global left at zero. For a fair day those are right at zero but for
`_Air` (the haze's thickness) and `_RaysFaded`. A dump from the game closes that gap (below).

## Setting up a machine (Ubuntu 24.04)

```sh
apt-get install -y mesa-vulkan-drivers libvulkan-dev
mkdir -p /opt/vksdk && curl -sS https://sdk.lunarg.com/sdk/download/1.4.370.0/linux/vulkan-sdk.tar.xz | tar -xJ -C /opt/vksdk \
  --wildcards '*/x86_64/bin/dxc*' '*/x86_64/lib/libdxcompiler*' '*/x86_64/bin/spirv-*'
# and .NET 8 (dotnet-install.sh --channel 8.0) on the PATH or in /opt/dotnet
```

`bench.mjs` finds dxc and spirv-cross under `/opt/vksdk/<version>/x86_64/bin`, on the PATH, or by `SKY_BENCH_DXC` and
`SKY_BENCH_SPIRV_CROSS`. Everything it makes goes into `tools/sky-bench/build/` (not in git).

## Use

```sh
node tools/sky-bench/bench.mjs draw --out sky.png --hour 11 --x 455.7 --z 372.2 --yaw 81 --pitch 60 --fov 70
node tools/sky-bench/bench.mjs compare sky.png docs/golden/sky-overhead.jpg out/ --name sky-overhead [--horizon 0.5]
```

- `draw`: `--yaw` degrees from north, or `sun`, `moon`, `moon+90`; `--pitch` up; `--fov` the vertical field of view; `--size 1280x720`;
  `--frames 48` of the cloud pass; `--direct` marches the clouds in the skybox itself instead (the path the game takes for
  a camera the cloud pass does not run for, step 0.35: grainy); `--set _Name=a,b,c` sets any global, after everything
  else (how a look is tried); `--inputs <folder>` reads a dump instead of making the inputs. Beside the PNG, a `.json`
  says the view, the weather at the eye, the seconds and every global left at zero.
- `--weather humidity=0.5,overcast=0.6`: the weather held by hand, as a view gives it (`Sky.ForcedAt`). Its patches come from
  `Inputs/Perlin.cs`, Perlin's noise standing in for Unity's, never set beside Unity's own numbers: a patch may lie elsewhere
  than the game puts it. `SKY_BENCH_BUILD` names another build folder.
- With `_CloudSea` set and the eye over the clouds' base, the kept clouds are laid over the picture under the horizon too (`over.hlsl`, standing in for
  `CloudPass.shader`'s Over pass, with no depth). `--mask` writes `<out>.mask.png`, how much of each pixel the clouds hide. Several can draw at once, the
  first time too: what they share (the inputs, the plain code, the shaders by what is in them) is made by one, whole, while the others wait. `--run <name>` keeps the run's folder.
- `--weather storm=14@90:0.7:0.3:1`: a storm's distance, bearing and size, then how hard it rains and how far its towers stand (1 and 1 unsaid): `0:0.4` one building, `0.3:1` one dying. Say a western bearing as 270: -90 is kept under the same name as 90.
- `--looks` is `all` of itself, as the game draws them (D65); `none` is the sky of before (`-not all-looks`), or a few by name: `cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow,moon-silver,fog-drifts` (the sea bench adds its own four): the looks turned on by the game's own plain code (`CloudGold.Shown` and the like, for the true sun of the picture), with the ceilings the fluff asks for, in place of a `--set` for each.
- With `cloud-fluff` on and the eye within 20 km of the home island (within 3 km of the forest island, that one; `skyinputs.dll forest 0` prints where its top is), its peak's cloud is drawn too (`PeakCap.shader`, put on the screen by `cap.hlsl`), over the bare island in one plain colour from the game's own heights, which hides it as the depth test does. `node cap-views.mjs <folder> --sheet a.jpg [--only 5km-sunset,1km-grey]` draws it from the dock, the beach, 1, 5 and 15 km in every light, four at once. After a change to plain code under `unity/`, delete `build/skyinputs` and `build/inputs`.
- `--many-stars` draws the stars and the evening star of `-many-stars` (`sea-bench` takes it too). `SKY_BENCH_STARS=<file>` draws other stars by the same brush, a line each: x y z magnitude r g b phase (a real catalogue, say; never in the repository); `SKY_BENCH_STARS=no-groups` leaves the steering groups out.
- `--month 0.03` (0 a full moon to 1 the next) holds the month; without it the moon is where the world's days put it. The moon and its light, the small moon, the stars and the night's glow are set as `Sky.NightSky` does.
- The camera can move: `--turned <degrees>` and `--tipped <degrees>` are a turn or a tip made in the last frame (what has just come into view has no picture
  before it); `--turns`, `--tips` (degrees a second) and `--flies x,y,z` (metres a second) move it through the last frames at 60 a second, and
  `--film <n>` keeps those n frames as `<out>-000.png` on. The sky's inputs stay the first place's.
- `--count` draws no picture: one frame's trace, and for each of its rays the steps of the march, how many of them looked at the cloud's density, and the texture reads (`countedMarch` and `countedTrace` in `lib.mjs` put the counters into a copy of the shader), as JSON: mean, 99th percentile and worst.
- `--ends` draws why each look's march ended instead of the sky (blue the end of the layer, white full, orange out of looks, red out of turns), beside it `<out>.far.png`, how far it came (white 120 km), and prints the counts as JSON. `far-cloud.test.mjs` holds the march by it.
- The bench's driver filters a texture far more finely than a graphics card: a sample at a texel's middle may bring a hair of the next one. What must be one texel is read by `LOAD_TEXTURE2D` (`no-boxes.test.mjs`, `docs/research/looks/no-boxes-on-the-clouds/README.md`).
- `--traces` with `--run` keeps every frame's trace (`traced<n>.f32`, and `raysTraced<n>.f32` with each dot's distance in km in its second number) in the run's folder: the gathering can then be tried again on them in seconds. `soft-edges.test.mjs` holds the gathering's edges (`docs/research/looks/soft-edges-on-far-clouds/README.md`).
- `level-stripes.mjs [<a view as draw takes it>]` counts the dots in level and upright gaps, the user's view (#1795) with none given; `level-stripes.test.mjs` holds it (`docs/research/looks/no-stripes-in-the-far-cloud/README.md`).
- `rows.mjs [<a view as draw takes it>]` counts the rows of the finished picture that stray from the same sky with the weather map asked every 300 m, as drawn and with `-no-stripes` (`--looks all,no-stripes`): what is really in a cloud is in both and not counted. `rows.test.mjs` holds it (`docs/research/looks/no-stripes/README.md`).
- A picture with no sampler of its own leaves the others' alone, as in Unity (`samplers.test.mjs`): from 27 to 30 December 2026 one held the clouds' noise at its edge, and what the cloud pass drew then was wrong.
- `--mask` is upside down and half the picture's size, as the clouds are kept. `no-scissor.test.mjs` holds by it how wide a shower's rim is (`docs/research/looks/no-scissor-clouds/README.md`).
- `out-of-a-cloud.test.mjs` holds the sky's grain while the eye flies out of a cloud, into one, or is set down in thin mist (`docs/research/looks/out-of-a-cloud/README.md`).
- `deck-holes.test.mjs` holds the holes in a grey deck at first light open and with no pale outline (`docs/research/looks/deck-holes/README.md`).
- `heaps-at-dusk.test.mjs` holds the heaps after sunset without bright lines round their folds; `low-sun-views.mjs <folder> --sheet a.jpg` draws the clouds at a low sun in 200 views, or some of them by `--only` (`docs/research/looks/clouds-at-low-sun/README.md`).
- `--sums` draws no picture: for each pass of the sky (the skybox over the line, the trace, the resolve, a low sun's rays, the clouds' shade, the haze's ring) the sums and texture reads of a dot by the branches truly taken (`tools/ashore-bench/counting.mjs`), the dots it draws for one dot of a 1920x1080 screen, and so what each costs a dot of the screen, as JSON. Give it `--frames 3`, so that there is a picture kept, and a small `--size`.
  The peak's cap (`cap`) is counted since 471; the bench asks every dot of the picture whether the cap's box is there (some 210 sums), the game only those in the box. `fluff-cost.test.mjs` holds the trace's counts near a storm and off home's island.
- `--line` draws no picture: the far haze's ring (`CloudPass.shader`'s Line pass), the colour of its 256 bearings as JSON, their marches averaged as `FarHaze` does. Every picture draws that ring first and hazes by it, as the game does; `--flat-haze` hazes by the air's mean colour alone.
- `--light` draws the clouds as `CloudsLight.cs` asks (`-clouds-light`); give it `--frames 128`, it gathers slower. `light.mjs take <folder> -- --light --frames 128` does so for every view.
- The shaders are read by the language's rules of 2018, as Unity reads them: both sides of `a ? b : f()` are worked out (until 2026-12-23 the bench read them by newer rules, which leave one out).
- `--looks all,high-clouds,clear-evening` draws the two looks of #1814 that are still off; `BENCH_HIGH_CLOUDS=sheet` (or another kind, or the km to a front) holds the kind of high cloud, `BENCH_CLEAR_EVENING=0.5` how clear the evening is (without it the weather says). The sea bench takes both; `cost.mjs table --evenings` counts them.
- `--define NAME` compiles with a keyword on. `draw` takes the looks' own (`SkyLooks.Drawn`) from the inputs; a look given by `--set`, or a dump, is drawn by `SKY_MIXED`, which leaves none out.
- `SKY_BENCH_SHADERS` names another checkout's `Sky/Shaders`, `SKY_BENCH_INPUTS` a folder of inputs several builds share.
- `compare`: the golden views' own sums (`tools/check/golden.py`, CIE76 by region, the horizon from `--horizon`, a
  share of the picture from the top) of ours beside a kept picture, and the three-up picture `<name>-compare.jpg`.
- The golden views' place `sea:<out>,<up>`: `dotnet tools/sky-bench/build/skyinputs/skyinputs.dll sea <out>` prints its x,
  z (`home <off>` the same for a `home:` place) and the village's way's bearing (seed 1, 300 m out: 455.7, 372.2, 81 degrees). That is `IslandPlan.Home`'s dock; the
  build's own (`Village.DockHead`) may differ, which a dump settles.

## The clouds' cost (`light.mjs`, #1647)

`node tools/sky-bench/light.mjs take <folder> [--shaders <another version's Sky/Shaders>] [--only a,b] [--no-pictures]` draws ten views at 1280x720 (all looks on at noon,
sunset, dusk, overcast, from above and in a storm; every look off at noon, sunset, night and in a storm) and counts each one's steps and reads; `against <before> <after> [sheet.jpg]`
prints both side by side, how far each picture moved of 255, and lays before, after and the difference eight times over on a sheet. About 4 minutes for all ten on 4 cores, 1 with
`--no-pictures`. It counts work, not time: a software driver's milliseconds say nothing of a graphics card's.

## How much light the night's sky gives (`night.mjs`, #1632)

`node tools/sky-bench/night.mjs [half full ...]` sums the light over the line (the mean brightness of the upper half of the sky, in the shader's own numbers) of the sky one sees and of the small picture, 128 dots
a side, that the sea mirrors and the light on things is taken from, as it is and with `-dark-nights`, the stars' part apart; at a moonless midnight, under a half and a full moon and at dusk. About a minute each; several can run at once.
`--hours 17.4,19.4,0.2,0.5` (from, to, step, month) says the light on level ground hour by hour, for a step at dusk or at moonrise. The sky one sees is summed at the fineness of a screen 1080 high.
## From above, hour by hour (`above.mjs`)

`node tools/sky-bench/above.mjs take <folder> --set hours|floors|mountain|sea|all [--only a,b] [--size 1600x900] [--count]` draws the sea of cloud from 2,250 m at every hour (`hours`), looking three ways and
over broken floors (`floors`), and against a stand-in mountain with cloud pouring over its saddle (`mountain`; `SKY_BENCH_SADDLE=x,y,z,lee x,lee z,half,runs,falls` places one). `sheet` lays a folder on one picture.
`stand` is a storm at six moments (far at sunset, far by night with a flash, near at noon, over the mountain, under one's feet, gone). `night-film.mjs <folder>` draws twelve seconds of a night over one,
the flashes by the game's own rule; `--each <file>` gives a `--film` its own globals for every frame.
`sea` is six views from the sea: `same <before> <after>` says whether a change for the eye above has touched them. `_BenchSea` 1 stands a plain sea in the floor's holes.

## Where the clouds' trace spends it (`where.mjs`, #1647)

`node tools/sky-bench/where.mjs [--lines] [--top 40] <a view as draw takes it>` prints the sums and texture reads of a mean traced dot by function, or by line, dearest first, by the branches truly taken. It needs `spirv-as` and `spirv-dis` (`apt-get install spirv-tools`), some 10 s a view by function and 30 by line.

## Does it flicker as one turns (`flicker.mjs`, #1518)

`node tools/sky-bench/flicker.mjs <film.png> [--patch 8] [--to 0.68]` after `draw --film 90 --turns 6 --frames 122 --out <film.png>`: each frame laid on the one before and after by the
camera's turning, and how far each patch stands off the mean of the two, by degrees from the sun. 2 is just seen. The answer for a low sun's far clouds: `docs/research/looks/along-the-line/README.md`.

## What a compiled variant holds (`cost.mjs`, #1647)

`node tools/sky-bench/cost.mjs table [--before <another checkout's root>]` compiles what draws today's game and every look at noon, under a low sun and in a storm, and prints each shader's
instructions and texture reads and, from Mesa's own compiler for AMD's cards (`cost.c`; no card needed, `RADV_FORCE_FAMILY` picks which), the registers, spills and cycles. An Apple card's compiler is another:
read them as more or less. `cost.mjs variants` counts how many variants each pass's keyword lines make. About a minute on 4 cores.

The bench compiles every mix of the sky's parts (`SkyParts.hlsl`) and draws with the one the game would (`partsIn`, by `SkyParts.cs`' own numbers); `SKY_BENCH_PARTS=all` draws with rays and lightning in whatever the sky,
and `SEA_BENCH_KEYWORD=SEA_ALL` the sea with every look in, to hold the variants to one picture.

## On Windows, and what one still picture hides (#1647)

`SKY_BENCH_VULKAN=<a Vulkan SDK's folder>` (LunarG's, installed with `copy_only=1`: dxc, spirv-cross, the headers and the loader's library) and `SKY_BENCH_CC="<python>|-m|ziglang|cc"` (any C compiler, its
arguments parted by `|`) are all it takes: it draws on the machine's own graphics card, 240 frames at 2560x1440 in half a minute. Run it from Git Bash.

- `--as-kept` keeps the clouds in 16-bit pictures as the game does; `--watch` says of every frame how many dots, traced and kept, are no number, and the greatest. `flight.test.mjs` flies by them.
- `--film 240 --every 30` keeps one frame in thirty: a film's frames all lie on the card until the end (59 MB each at 2560x1440).
- `--moving <n>` moves the eye through the last n frames, film or no film, and `--holds <n>` lets it stand n frames more where the flight ends: that picture is what the flight's last frame ought to
  have been, so the two set side by side are what a fast eye smears.
- `SKY_BENCH_FAIR=30` begins the world fair, as a player's does (`FairStart`), with its one storm far off; without it the bench draws the golden views' weather, which has none.
- A dot is a light cloud's only with `--light`: a player's game may have gone over to them by itself (`CLOUDS light from now on` in its log).

## The user's photographs' views (`photographs.mjs`, #1814)

`node tools/sky-bench/photographs.mjs take <folder> [--only day,dusk-high-2] [--size 1600x900] [--frames 48] [--at-once 2] [anything draw takes]` draws the sky from the views of five real photographs (an afternoon's
high thin cloud toward the sun, across and away; the sun 1, 2 and 3 degrees under, toward and away, with high cloud and with low heaps) and prints the colours at the places named in `photographs.json` beside theirs;
`colours <folder>` prints them again. The photographs are private and never in the repository. About ten seconds a view.

## What has just come into sight (`motion.mjs`, brief 579)

`draw --at 120` draws as the game does at that many frames a second: over 72 one dot in nine a frame (`CloudsSpread.cs`), else one in four. `--shows 0,7,29` keeps those frames of a `--film` alone, `--moving <n>` with `--holds <n>` turns and then stands,
and `--wall <degrees>,<degrees a second>` stands a wall over the right of the picture whose edge moves (the clouds behind it are left out, as `_CloudOpen` does; the wall itself is not painted).
`node tools/sky-bench/motion.mjs take <folder> [--only broken,fair,low] [--cases quarter,slow,cliff] [--rates 60,120] [-- --define SKY_AT_ONCE]` draws a quarter turn in 0.25 s, a turn of 20 degrees a second and a wall's edge going by, and prints for the frames 1, 2, 4, 8, 16, 30 and 60 after a place came into sight,
at the clouds' edges alone and against the same sky at rest: dots standing alone in a thousand, the share of the fine marks that is there, and how far a dot is off, of 255. All of it takes some ten minutes on 4 cores; one sky and one case about a minute. `motion.test.mjs` holds it.

## Every kind of high cloud (`kinds.mjs`, #1814)

`node tools/sky-bench/kinds.mjs take <folder> [--only sheet,threads-noon] [--size 1920x1080]` draws the five kinds at noon, with a low sun, at sunset and after it, toward the sun and away, and prints the photographs' colours beside ours; `colours <folder>` prints them again; `python3 tools/sky-bench/kinds-sheet.py <folder> <out>` lays the sheets.

## A dump from a running game (`dumper/`)

`node tools/sky-bench/dumper/dump.mjs <folder>`, with the Editor in Play mode and the main camera at the view wanted,
runs `dumper/sky-dump.cs` in the Editor: every global the passes read (`dumper/names.txt`, written by
`node tools/sky-bench/bench.mjs names` after a shader changes) as `Shader.GetGlobal*` gives it, every texture read back
with its mips, and the camera, as `inputs.json` and raw floats, the format `Inputs/` writes. Then
`bench.mjs draw --inputs <folder> --out ours.png` draws that view from it, the camera the dump's. It waits for a
machine with Unity: it has never been run.

## The tests

`node --test tools/sky-bench/lib.test.mjs` (with the tools' tests): the passes taken out of their `.shader` files, the
camera, the globals packed as the compiled block lays them out, the tone curve's numbers, the PNG and the dumper's
code; none needs dxc, Vulkan or Unity.
The bench's weather is the one the golden views were taken in: no fair start (`fairMinutes` 0) and a fog a day (`fogDays` 1), which a new world had until 2026-12-23. Take the two lines out of `Inputs/Program.cs` when the golden views are taken again.

## Half-width numbers (`halves.mjs`, #1647)

`node tools/sky-bench/halves.mjs <folder> [march|light|none]` writes a copy of the sky's shaders with 16-bit numbers in the clouds' march; draw it with `SKY_BENCH_HALF=1 SKY_BENCH_SHADERS=<folder>/Sky/Shaders`.
`SKY_BENCH_HALF=1` makes every `half` of the sky's and the sea's shaders a true 16-bit number, as Unity's Unified precision model would. The answer: `docs/research/looks/look-only-what-is-there/README.md`.
`dotnet tools/sky-bench/build/skyinputs/skyinputs.dll high-clouds 12 [all|threads|...]` counts how often each kind of high cloud stands, over 12 worlds, 3 places and 10 days (40 s), and lists the skies asked for.
`node tools/sky-bench/even-lines.mjs take <folder>` draws every kind of high cloud by day and with a low sun, low, toward the sun and straight up, and counts the patches ruled in evenly spaced lines (`even-lines.py`; 2 to 3 minutes); `count <picture ...>` counts in pictures there are. `even-lines.test.mjs` holds it (#1814).
