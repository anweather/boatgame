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
| the combed cirrus's drawings (`--set _CirrusCombed=1`) | `CirrusWisps`, `CirrusFalls` (core), read with 8 times anisotropy as `CirrusCombed` asks |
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
  That haze is the game's own ring, drawn first by the cloud pass's Line pass, its mean the fog's colour (`--flat-haze`: one
  colour, the horizon's, as the bench did before). With `--set _CloudSea=1` and the eye over the clouds' base, the clouds
  under the horizon are laid over the haze as the Over pass does (`over.hlsl`; the sea itself is still not there).

What only a running game knows is set by hand from the view (`--hour`, `--x`, `--z`, `--eye`, `--seed`, `--world`)
or left at zero, and `draw` names every global left at zero. For a fair day those are right at zero but for
`_WorldShape` (the world's radius: zero draws the earth's), `_Air` (the haze's thickness) and `_RaysFaded`.
A dump from the game closes that gap (below).

**The night** (`_Night`, `_NightGlow`, `_Moon*`, `_Star*`, and the moon as the light once the sun is well down): the sums of
`Sky.NightSky`, worked out again in `Inputs/Program.cs`, with the stars' plan and turn from `NightStars`. Checked against
the kept `night-north` (`docs/research/sky-bench/night-north.jpg`): the sky differs by a mean of 0.68 and a 95th percentile
of 2.6 (the golden limits are 3.5 and 14), every star in its place, **once the stars are turned as the game turned them when
that picture was taken** (2026-12-02, by the day of the year). Since W21 (2026-12-14) they turn by the local hour, so with
today's turn the clouds match and the stars stand elsewhere (1.02 and 3.5): the kept picture is the older one. No kept
picture has the moon in it, so its place, light and glow are the game's sums and are checked against no picture. The
fire's dimming of the eye (`FireDim`) is not in it.

## Setting up a machine (Ubuntu 24.04)

```sh
apt-get install -y mesa-vulkan-drivers libvulkan-dev
mkdir -p /opt/vksdk && curl -sS https://sdk.lunarg.com/sdk/download/1.4.370.0/linux/vulkan-sdk.tar.xz | tar -xJ -C /opt/vksdk \
  --wildcards '*/x86_64/bin/dxc*' '*/x86_64/lib/libdxcompiler*' '*/x86_64/bin/spirv-cross'
# and .NET 8 (dotnet-install.sh --channel 8.0) on the PATH or in /opt/dotnet
```

`bench.mjs` finds dxc and spirv-cross under `/opt/vksdk/<version>/x86_64/bin`, on the PATH, or by `SKY_BENCH_DXC` and
`SKY_BENCH_SPIRV_CROSS`. Everything it makes goes into `build/` beside it (not in git).

## Use

```sh
node tools/sky-bench/bench.mjs draw --out sky.png --hour 11 --x 455.7 --z 372.2 --yaw 81 --pitch 60 --fov 70
node tools/sky-bench/bench.mjs compare sky.png docs/golden/sky-overhead.jpg out/ --name sky-overhead [--horizon 0.5]
```

- `draw`: `--yaw` degrees from north, or `sun` (`sun+60` turned from it); `--pitch` up; `--fov` the vertical field of view; `--size 1280x720`;
  `--frames 48` of the cloud pass; `--direct` marches the clouds in the skybox itself instead (the path the game takes for
  a camera the cloud pass does not run for, step 0.35: grainy); `--set _Name=a,b,c` sets any global, after everything
  else (how a look is tried); `--inputs <folder>` reads a dump instead of making the inputs. Beside the PNG, a `.json`
  says the view, the weather at the eye, the seconds and every global left at zero.
- `--month 0.1` holds the moon's age, 0 a full moon to 1 the next (without it, the clock's own at `--world`): with `--hour`
  it says where the moon stands (`--hour 22 --month 0.1`: 90% lit, 21 degrees up, a little south of east). `--yaw moon`, `--yaw moon+90`,
  `--yaw moon+180` look toward it, across it and away.
- `--weather humidity=0.5,overcast=0.6`: the weather held by hand, as a view gives it (`Sky.ForcedAt`). Its patches come from
  `Inputs/Perlin.cs`, Perlin's noise standing in for Unity's, never set beside Unity's own numbers: a patch may lie elsewhere
  than the game puts it. `SKY_BENCH_BUILD` names another build folder, so two runs can go side by side.
- With `_CloudSea` set and the eye over the clouds' base, the kept clouds are laid over the picture under the horizon too (`over.hlsl`, standing in for
  `CloudPass.shader`'s Over pass, with no depth). `--mask` writes `<out>.mask.png`, how much of each pixel the clouds hide. `--compiled` takes the
  shaders as last compiled and `--run <name>` a run folder of its own, so several can draw at once.
- `--looks cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow,moon-silver`: the looks turned on by the game's own plain code (`CloudGold.Shown` and the
  like, for the sun of the picture), with the ceilings the fluff asks for, in place of a `--set` for each.
- `compare`: the golden views' own sums (`tools/check/golden.py`, CIE76 by region, the horizon from `--horizon`, a
  share of the picture from the top) of ours beside a kept picture, and the three-up picture `<name>-compare.jpg`.
- The golden views' place `sea:<out>,<up>`: `dotnet tools/sky-bench/build/skyinputs/skyinputs.dll sea <out>` prints its x,
  z (`home <off>` the same for a `home:` place) and the village's way's bearing (seed 1, 300 m out: 455.7, 372.2, 81 degrees). That is `IslandPlan.Home`'s dock; the
  build's own (`Village.DockHead`) may differ, which a dump settles.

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
