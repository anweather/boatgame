# The sea bench: the sea's pictures without Unity

The game's own sea, `Sea.shader` with its includes, `SmallWaves.compute` and `SeaFoam.compute` as they stand, compiled by
dxc to SPIR-V and run on a software Vulkan driver (Mesa's lavapipe) through the sky bench's host (`../sky-bench/host.c`),
over the sky the sky bench draws and mirroring it. What it can and cannot judge, held against Unity:
`docs/research/sea-bench/README.md`.

## Use

Set up the machine as `tools/sky-bench/README.md` says (lavapipe, the Vulkan headers, dxc, spirv-cross, .NET 8), then:

```sh
node tools/sea-bench/bench.mjs draw --look noon --out sea.png
node tools/sea-bench/bench.mjs compare sea.png docs/golden/whitecaps.jpg beside.jpg --from 0.45
```

- `--look noon|low|overcast|gale` gives an hour and a weather; `--hour`, `--weather`, `--yaw <degrees>|sun`, `--pitch`,
  `--fov`, `--eye <m up>`, `--x`, `--z`, `--seed`, `--world <seconds>`, `--size` say them one by one and win over the look.
- `--weather` is written as the golden views' file writes it: `wind=4`, `humidity=0.8,overcast=0.8,mid=0.6`,
  `humidity=0.3,storm=6.4@35:0.8`. With `wind=` the sea is `SeaWeather.OfWind`'s; without it the seed's own weather and the
  waves' memory of it drive the sea. Nothing written is the seed's own sky.
- `--count` (#1647) says beside the picture what the sea does at a dot, its sums and texture reads as the branches are truly taken (`../ashore-bench/counting.mjs`); with `SEA_BENCH_SHADERS` and `SEA_BENCH_BUILD`, of another version. This driver reads a texture
  given its slopes (`_GRAD`) a little softer than one that finds them itself, so foam moved from the one to the other differs here at its lace where a card draws both alike.
- `--at wreck-beach|surf` stands where the Mac's bench does (`BenchPlaces`, `BenchViews`): the made cay at 10:00 under the first morning's veil, everything new on; `--hour` and `--weather` win over it. `--count-of ground|soft` counts the land's pass there instead of the sea's.
  `--lines`, with either count, also writes into the `.json` which line of which file the sums and reads lie on (`counts.lines`, `../ashore-bench/lines.mjs`), the sum of them the count itself. **The bench's shadow is softer than the game's:** the sea in the game reads its shadow once, the bench 32 times (some 870 sums): take
  the lines of `Lighting.hlsl` out. Two runs that both compile the sea afresh spoil each other: one alone first.
  It also says what a step of laying the foam costs a texel of its square, a million texels a frame whatever is in the picture.
- `--set _Name=a,b,c` sets any number the sea's or the sky's shaders read, after everything else: how a look is tried.
  A change to a shader or to the plain code under it is picked up by itself.
- `--foam played` (the default) lays the foam through the `--foam-seconds` (20) before the moment, a step each
  `--foam-step` (0.1 s), the waves running. `--foam held` lays it as the golden views do: 90 steps on a sea standing still,
  then `--still` frames in which it only spreads (1000 fits the kept pictures). For a quick look at colour and shine: `--foam held`, or fewer seconds.
- `--far <east>,<north>` draws the same scene with it and the eye carried so many metres off (`docs/research/far-from-the-middle/`); the bench's own raft and land stay at home.
- `--fog <0 to 1>` holds the fog's look (`Sky.FogLook`) whatever the weather: up to 0.15 it hides nothing the clear air does not, 0.2 hides an island past 2 to 3 km, 0.4 past 550 m, 1 past 40 m.
- `--fans x,z,seaward x,seaward z,reach,strength,drift x,drift z/...` stains the sea before up to four mouths (#1748). `--run-off <folder>` (written by `e1748 laid`) with `--run-off-at x,z` and `--since <minutes>` draws an island's falls.
- `--isles home+forest+wreck+<key>` lays true islands, as their far shapes, where they stand. `--gust <seconds>` (with `--breeze 1`) is the first trip's squall, so long after it strikes (less than nought: before).
- `BENCH_AS_PLAYED=1` gives the weather a new world has: its fair start, and its fogs as often as in the game. The sky and ashore benches take it too. So they do `BENCH_MOON_START=6.5` (a new game's moon; without it the moon of before, `MoonStart`), `BENCH_CLOUD_GLOW=0`
  (a covered night as black as it was) and `BENCH_USED_TO_THE_DARK=0` (an eye fresh from the light; without it half a minute in the dark, `NightClouds`).
- `--breeze 1` is the first trip's steady breeze; `--wind-to` the way the wind blows; `--drifted <seconds>` how long the small
  ripples have drifted.
- `--storm-sea` is `-storm-on-the-sea` (the films take `SEA_BENCH_STORM_SEA=1`). `--weather ruin=30@90` stands the storm that ruins the village so far off on that bearing.
  A key or a frame of a film may say its own `weather`, so a held storm comes nearer.
- `--land <folder>` draws an island in the same picture (`land.hlsl`), solid under and over the water: the folder is what
  `core/Experiments/E1625`'s `e1625 land` writes (one mesh, its colours and covers, the sea's bed by the game's `ShoreField`,
  and where the eye stands, which wins over `--x`, `--z`, `--eye`, `--yaw` and `--pitch`). `--fine 2` draws the sea and the land twice as
  fine each way and halves the picture.
- `--over-dirt` is the form of the sea that takes the colour of what lies on its floor (in `SEA_MET`, #1819), over a `--land` written by `core/Experiments/E1770`'s `e1770 dirt-sea <folder> jungle|chalk <name>=<eye> ...`; without it the same land under the sea as it was.
- `--looks` is `all` of itself, every look of the sky and the sea as the game draws them (D65); `none` draws them as they were before (`-not all-looks`), or those named with commas: `cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow,moon-silver,fog-drifts` and `sea-blue,foam-torn,sea-glow,under-clear` (the last only with `--depth`); the sea mirrors the sky so drawn.
- `SEA_BENCH_SHADERS` names another checkout's `Sea/Shaders` and `SEA_BENCH_BUILD` another build folder, to set two versions beside each other. `--yaw sun+150` and `moon-90` turn from the sun's or the moon's bearing.
- With `sea-blue` and an eye over 9 m the sea is drawn by its `SEA_FROM_HIGH` variant, as in the game. `python3 corduroy.py a.png b.png` says how striped each picture's water is: the share of its pattern in one wave, and in one way (0.11 is no way at all).
- `whale.mjs <views.json> <folder> [--only a,b] [--fine 1] [--part 0/4]` draws the whales (#1502) by the game's own shaders, stills and films' frames, many moments in one run (one process alone first after a shader changes: two compiling at once spoil each other); `Inputs/WhaleLaid.cs` says the `whale-` words. `whale-film.py` joins a film's frames with the game's sounds. No foam of the waves is laid.
- `crossing.mjs <views.json> <folder> [--only a,b] [--fine 1] [--part 0/4]` draws a shore's sign over its far island (`Crossing/Shaders/ShoreSign.shader` as it stands) or one of the six things half way, from a raft's deck; `Inputs/CrossingLaid.cs` says the `crossing-` words. The islands are the plan's far outlines, the shapes stand in their looks' plain colours and the birds are plain wings.
- The foam laid is kept in `build/foam/` by what laid it, so a change to `Sea.shader` alone draws again in 5 s.
- **At night:** `--hour 0 --month 0.5` (0 a full moon, 0.5 none); `--yaw moon`. The moon is the light then, and the sky's stars are
  kept out of the probe by how little moon there is, so a moonless sea is as dark as its sky (#1632).
- `--dark-nights 0` is the night as the game has it, `1` with `-dark-nights`: the small picture of the sky with its stars as the game draws them, the evening's light on the shade, and with 1 the share `DarkNights.Kept` keeps.
  `--torch 0.35,-0.1,0.6` holds a village torch so far right, up and ahead of the eye: its light on the ground by the game's own `FireLight.hlsl`, and the eye's giving way to it (`Sky.FireDims`); its flame is not drawn.
  `night-views.mjs <folder> [--only deck,beach] [--lights dark,half,full,noon] [--which 0,1,third]` draws `night-views.txt` and prints each picture's mean; `third` is the sheet of #1539's third column, the sky's light alone at 0.09. Three at a time, about 25 s a picture.
- `--boat x,z,heading,speed` lays a raft (boxes, a stand-in) on the sea and her wake by `Wake.shader`'s own Step over the
  `--wake-steps` (480) before; `--aboard 1` puts the eye on her, x and z then the eye's place across and along her; `--oar 1` rows her.
- `wake-views.mjs <folder> [--only deck,low] [--size 1280x720] [--count]` draws the raft's wake (#473) from her deck, 10 m and 100 m up, at noon, under a low sun and in a fresh wind; `wake-film.mjs <folder> [--frames 16] [--rate 6]` sails her on under a held sky.
- `foam-views.mjs <folder> [--only surf,wave,caps] [--light noon,low,fresh] [--count] [--film 24]` draws the surf from 30 to 300 m off and from 10 and 100 m up, the great wave (rising, at its peak and broken; its numbers by the game's own rules, `great-wave.json`) and the whitecaps from a deck, a mast and 100 m; `--light noon1` to `noon5` and `low1` to `low5` are the winds, `--also "--set ..."` goes to every picture (#475, #478).
- `--craft <views.json>#<name>` puts the crew's own raft or ship on this sea by the kit's shader (`../kit-bench/craft.mjs`), her eye, hour and weather from the view; the sea is kept out of the ship's hull. Her sails and people are the kit bench's stand-ins.
- **The lamp and the lights far off** (`lights.mjs`, `docs/design/studies/a-night-at-sea/`): a craft's view with `"lamp": 1` (and `"raft": { "lamp": 1 }`) lights her by the lamp on her pole, by `LampLight.cs`'s own numbers: one cone, one shadow, the
  water round her (with `--many-stars`, `SEA_ALL_STARS_LAMP`), what it takes from the eye; `"swing": [across, along]` in degrees. `"lights": [{ "at": [x, z] or "bearing" and "metres", "high", "kind": "lamp"|"fire" }]`, or `--lights '<the same>'`
  with no craft, are points afar, which the seas hide; a lamp's `"candles"` and its air's `"seen"` in metres are the game's own when left out. `BENCH_NIGHT_EYE=1` is the eye used to the dark under a clear sky as in the game with `-dark-nights` (`NightEye`), here and on the ashore bench.
- **The camp's lamp on the first island** (`-first-lamp`): `--beach cay --stage woken+stick`, `building+frame` (a friend holds it) or `afloat+raft` (on her pole); `--lamp-in-hand 1` carries it in one's own hand, by `FoundLampLight.cs`'s numbers.
- `--bed home` lays the home island's ground, reef and surf (`ShoreField`, `SeaWaves`' surf); no palms, no village.
- `--lee 1` is `-wind-shadow` (`WindShadow`), the hills found round the eye. The lee is in every sea and asked by its number, as in the game.
- `--spray 1` lays the spray off the crests: the game's own `SprayFlecks` thrown through the 3 s before, its specks moved as Unity's particle systems
  move them (`Inputs/SprayLaid.cs`) and drawn by `Spray.shader`; torn when the foam is (`-foam-torn`), `--spray 2` the round specks whatever the foam. No boat's spray, rain or `SprayClouds`.
- `--puffs smoke|cap|both` lays the village fire's smoke (its particle system said again in `Inputs/PuffsLaid.cs`, its noise a slow sway) and the home island's cloud cap
  (`ForestCap`'s own heaps) over the picture by `Smoke.shader` and `FarCap.shader` as they stand; no island stands under them and nothing solid hides them. `SEA_BENCH_PUFFS` names
  another checkout's `Scripts`, for a before and after. `--ambient 3.4` makes the sky's light on things as strong at a moonless midnight as the game's was measured (0.056, #1632).
- `--shade-kept <0 to 1>` is `-shade-kept`: 0 with every look, as the game has it, else 1. The films (`looks: "all"` in the plan, or `shadeKept`) and `steady.mjs --looks all` take it the same way.
- `--glow 1 --thick 1` is `-sea-glow` and how thick the plankton are; `--torn 1` is `-foam-torn`.
- `--beach home|coral|black` draws a beach of the game's own islands (the home island's, the wreck's cay, the forest island's cove) as the game makes them in the core:
  the ground, rocks and soft sand by `Land.shader` as it stands, the prints by `Footprint.shader`, 90 s of waves through `WetSand.compute`, palms,
  beach plants and a raft in plain colours, two shadow maps, the sea seen through to it all. The eye stands by the beach: `--inland` metres from the
  still water's line, `--along` it, `--up` over the ground or sea, `--face` degrees from inland. `--set _BeachLook=1` is `-beach`; `--dry` leaves the
  sea out; `--fine 2` draws twice as fine and halves. `beach-views.mjs <folder>` draws `beach-views.txt`'s views before and after in each light;
  `--beach mouth` (brief 650) is the Valley Island's river where it meets the sea, with the game's own sea, sand and river water in one picture: `--inland` runs up the river, `--along` across it; `--weather humidity=0.45` for a fair day;
  `--beach cay` is the made starting cay (`-cay-made`; `Inputs/CayLand.cs`): `--along` and `--inland` are then its own side and ahead, `--stage woken|building|afloat|halfway|gone`
  how far the raft is; `cay-views.mjs <folder> [--dusk] [--sheet a.jpg]` draws its storyboard, `cay-views.txt`, 30 s to a minute a picture.
  `reads.mjs <a.spv>` counts a compiled shader's texture reads and sums. The reef's coral is `ReefGrowing`'s, drawn by `Reef.shader`. Not drawn: the shell grass, the forest's trees.
- `--sand <m/s>` with `--beach` runs the dry sand in that wind (`-running-sand`, #1731): `--gusts` (0.286), `--wind-to`, and `--frames-filmed 120 --rate 10` for a film's frames
  beside the picture (a folder of its name, `wind.json` the wind at the eye), a third of a second a frame at 640x360; `--sand-still` the same film with the sand as it was. Add `--dry` and `--foam-seconds 0.1`: a film draws no sea, and nothing sways in it.
- **Under water:** `--depth <metres>` puts the eye that far under the surface where it stands (below nothing: over it; 0 is the line itself), with the water, the line's sheet, the reef's own meshes (near
  `--inland -14` and `-84` on `--beach home`; its lip is at `-90`) and the hull. `--clear 1` is `-under-clear`, `--teal 1` `-under-teal`, `--since-up <s>` how long ago the eye came up, `--sky-still <world>` holds the sky at one moment while `--world` runs.
  `under-views.mjs <folder> [--only up-2,raft] [--which before,after]` draws `under-views.txt`'s views on one sheet; `under-film.mjs <folder>` films three seconds of going under and coming up. A view of a few seconds once its sky is kept.
  Not drawn: the bubbles, the specks adrift, the splash's thrown drops, fish.
- Pixel shaders are compiled with `-fvk-use-dx-position-w`: Vulkan gives them 1/w where Direct3D gives w, and the sea took a metre of shallow
  water for several before (the open sea, with nothing behind it, looked the same).
- Beside the PNG a `.json` says the view, the weather, the light, the foam's shares (as `tools/measure/sea/foam.cs` counts
  them), the seconds, and every number the sea reads that nothing set.
- The sky behind and its reflection are kept in `build/behind/` by what made them, so trying the sea alone skips them.
- `compare` sets the sea part of a picture beside a kept one by the golden views' sums (`tools/check/golden.py`): from the
  row `--from` down, without the boxes `--without left,top,right,bottom` (an island, a person).

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the sea's pass | `Sea.shader` with `SeaWaves`, `SeaNear`, `SeaFar`, `SeaRingWaves`, `SeaWhirlpools`, `FoamStreaks`, `Underwater`, `CloudShadow`, `Air`, `StarField` |
| the small waves, the foam | `SmallWaves.compute` and `SeaFoam.compute`, every stage |
| the sea's own numbers | `Materials/Sea.mat` |
| the waves, their memory of the wind, the swell and its bend round the islands, the storms' swell | `SeaWaves`, `WeatherHere.Past`, `Swells`, `SwellBend`, `StormSwell`, packed by `SeaPublished` |
| the mesh, the ripples' and the lace's textures, the drift, the far waves, the gusts, the folds, the whirlpools, the breeze's ruffled water | `SeaRings`, `SeaTextures`, `SeaDrift`, `FarWaves`, `WindGusts`, `Breakers`, `WhirlpoolWaters`, `LandAndSeaBreeze` |
| the sky behind, the far haze, the clouds' shadows, the storm's grade, the tone curve | the sky's own shaders, through the sky bench |

## What stands in

- `include/`: the parts of URP the pass calls, written small: the matrices, the sun with no shadow cast on the water, the
  sky's light, the reflection probe.
- `behind.hlsl`: the probe. The sky's shader draws the six ways round the eye at the probe's own 128 a side; each roughness is
  gathered through a GGX lobe. Unity's own gathering is not published.
- `Inputs/Program.cs` says again the few sums that sit in `Sea.cs`, `SeaFoam.cs`, `SmallWaves.cs`, `CalmWater.cs`, `Sky.cs` and
  `SkyFog.cs` (scripts of Unity's that cannot build here). The tests hold their numbers to the game's; a changed sum must be
  changed in both.
- `../sky-bench/Inputs/HeldWeather.cs`: a held sky's patches use Perlin's noise in place of Unity's.
- `land.hlsl`: the ground, stone, plants and falling water of a `--land`, not the game's `Land.shader`; two shadow maps round the
  eye and over the island; no shadow of the land on the sea.
- One sample a pixel (four with `--fine 2`) in place of 4x MSAA; 32-bit targets in place of 16, but for the foam's.

## How steady a dusk is (`steady.mjs`, #1518)

`node tools/sea-bench/steady.mjs <folder> <sky> dusk|dawn [--looks all] [--pictures] [--from 17.5 --to 18.5 --every 0.05]` holds one of the skies of `skies.json` (as the seed
gives them) still, moves only the hour, and finds the quickest any of the picture's ten bands changes in half a second of the even sun (0.01 hours; the slow sun takes three times as long).
With no `--looks` it holds the evening of the slow sun alone (`slow-sun`, a name every bench takes: a dusk's mends come with it or with any look); `--looks ''` is every switch off, the evening as it always was, which jumps.
Dusk runs from noon to 20:30 and dawn from 3:30 to noon, so together they hold the ten minutes before each. It halves the hours until nothing over the limit can hide between two of them.
A run is 2 to 5 minutes, three or four at once on 4 cores with `LP_NUM_THREADS=1`. The game also eases the shade at the eye over 0.4 s, which is not in it. `skyinputs.dll evenings <seeds> <x> <z>`
lists the skies a seed gives at its first dusks and dawns, to choose others. `film.mjs` draws a film from a plan (`docs/research/a-sunset-one-can-watch/plans.mjs`); both draw through `moments.mjs`.

## The guards' own sums on our pictures (`line.mjs`, #1712)

`--views sea-line-views.txt` draws the line from 1.6 to 1,000 m in every light (brief 687), and `python3 tools/sea-bench/line-steps.py <folder> [another]` says how even each is: how far its columns stray from the bent world's line and its largest jump, in dots. `--views climb-views.txt` draws the evening as one climbs, 9 to 500 m (brief 678). `--views aloft-views.txt` draws five lights from five heights, away from the light and toward it, instead (brief 673).
`node tools/sea-bench/line.mjs <folder> [--only sunset,own-] [--set-of evening,night]` draws `line-views.txt` (sunset, dusk, dawn, nights and grey hours from a deck, the crow's nest,
60, 250 and 500 m) and judges each picture by `tools/check/guards/horizon_rules.py` and `horizon-rules.mjs` as they stand: the square degrees of flat sea, how much brighter the sea is than the sky at
the line, a block on it. `--judge` measures what is drawn already. The first run is 30 to 40 minutes (each sky and its foam, then kept), the next 5. On the sea the Mac measured it gave 10.5 and 11.2 levels at night where the
Mac read 9 to 12, and the same views flat at sunset. It draws the many stars, as the game has them, and at night with `--probe-stars 1`: the game's reflection is 128 a side and holds the stars far too large (#1632), which this bench else leaves out.
The block on the line in the sky's own part at noon and at 18:12, and black specks under a low sun, are the bench's before and after alike.

The tests: `node --test tools/sea-bench/lib.test.mjs tools/sea-bench/steadiness.test.mjs tools/sea-bench/under.test.mjs tools/sea-bench/line.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
