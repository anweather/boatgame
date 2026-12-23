# The sky's pictures without Unity (#1547)

**The answer: yes for a fair sky by day, part for a low sun.** `SkyCommon.hlsl`, included as it stands with
`Sky.shader`, `SkyTable.shader`, `CloudPass.shader` and `ToneCurve.shader`, compiles with dxc to SPIR-V and draws on
Mesa's software Vulkan driver (lavapipe) on a Linux machine with no graphics card. From the game's own plain code for
its inputs and nothing measured in a running game, it draws the golden views' skies with the same clouds in the same
places, lit the same way, in about 20 seconds a picture. The tool: `tools/sky-bench/` (its README says how).

## The numbers

The golden views' own sums (`tools/check/golden.py`: CIE76 colour difference a pixel on a picture 320 wide, the golden
limits a mean of 3.5 and a 95th percentile of 14), the sky part only, against the PC's kept pictures in `docs/golden/`:

| View | Hour | Mean a pixel | 95th percentile | Seconds a picture |
|---|---|---|---|---|
| `sky-overhead` (60 degrees up) | 11 | 1.37 | 3.2 | 16 to 18 |
| `horizon-noon` (level, sky over the band) | 12 | 1.89 | 5.2 | 18 to 20 |
| `low-sun` (into the sun, sky over the band) | 17.5 | 5.88 | 30 | 22 |
| `sky-overhead`, the clouds marched in the skybox itself (`--direct`) | 11 | 2.61 | 9.4 | 10 |

Each picture is 1280x720, compiled in about 3 s and drawn in 12 to 15 s on 4 cores, and comes out the same byte for byte
each time. The first picture on a fresh machine takes about 25 s more (the inputs' .NET build).

- `sky-overhead.jpg`, `horizon-noon.jpg`, `low-sun.jpg`: the kept picture, ours, and where they differ (red is more).
- `sky-overhead-direct.jpg`: the clouds marched by the skybox at its finer step, as the game does only for cameras the
  cloud pass does not run for: grainy at the edges, twice as far from the kept picture. The game's own path is the
  cloud pass's trace and resolve, kept over frames; the bench draws that (48 frames).

## What it can judge

- A fair or broken sky by day: a cloud's edge, its shape, its light and shade, the sun's disc and the sky's blue, the
  haze toward the line. A person takes `sky-overhead` and `horizon-noon` for the same sky at a glance.
- A storm's tower in a low sun: in `low-sun` the dark storm, its edge and the gold under it are where the kept picture
  has them and lit the same.
- Any change to the sky's shaders or to the plain code under them (`CloudNoise`, `Atmosphere`, `WeatherCells`,
  `WeatherMapBake`, `SkyDeep`, ...), and any global set by hand (`--set _Name=...`): a look tried in 20 s on any machine,
  as many side by side as there are machines.

## What it cannot judge

- Anything that is not the sky: the sea, the islands, boats, people, the glow (bloom). Under the horizon it draws only
  the haze. In `low-sun` most of the difference over the line is the island, which is not drawn.
- **The roll of cloud by the island in `low-sun`:** the kept picture has a long lit roll of cloud standing out from the
  island toward the right; ours has none. It is not the islands' own clouds as the plain plan places them (with the
  dock `IslandPlan.Home` gives, the island's cloud is overhead, out of view). The build's home island (its own
  `Village.DockHead`) may stand farther off, or another input differs; what only a dump can say.
- Night: the moon and the stars' places (`_Night`, `_Moon*`, `_Star*`) are not set.
- Weather held by hand in a view (`humidity=...`, `storm=...`): the game's held weather reads Unity's Perlin noise
  (`Sky.ForcedAt`), which is not in the core, so only the seed's own weather is drawn.
- The world's radius (`_WorldShape`, left at zero: the earth's), the haze's thickness (`_Air`) and the low sun's rays
  (`_RaysFaded`) are not set: they were zero for every number above.

## What a builder with Unity must still do

- Run the dumper once at a golden view: in the Editor's Play mode with the camera at `low-sun` (and `sky-overhead`),
  `node tools/sky-bench/dumper/dump.mjs <folder>`, then `node tools/sky-bench/bench.mjs draw --inputs <folder> --out
  ours.png` and `compare` it against the kept picture. That says whether the roll of cloud is an input the plain code
  does not give (the dump has it) or a difference in drawing (the dump does not close it). The dumper has never run: it
  may need a fix on first use.
- Say whether the golden views' place is `IslandPlan.Home`'s dock (455.7, 372.2 for seed 1) or the build's own.

## Decided here that the issue did not say

- The clouds are drawn by the game's cloud pass (trace and resolve over 48 frames), not the skybox's own march, since
  that is how every golden picture was taken; `--direct` keeps the other way.
- The sky's table and the tone curve are drawn by their own shaders too, so all four of the sky's shaders run as they
  stand; two small stand-ins for URP's include files hold only what they read.
- The sums `Sky.cs` does in `Apply` and `Air` that are not plain functions (the eye's adaptation, the horizon's and the
  ambient light, the veil, the gloom, the islands' clouds' strength) are worked out again in `tools/sky-bench/Inputs/`
  from the plain functions under them, each by the global it sets, since `Sky.cs` is a MonoBehaviour and cannot build in
  the core. Should they change in `Sky.cs`, the bench draws the old ones until a dump is used.
- The golden views' place is worked out from `IslandPlan.Home(1).DockHead` and `villageWay`.
- The kept pictures compared are the PC's (`docs/golden/`), not the Mac's.
