# The sky, the clouds and the light

Code in `Assets/Boat/Scripts/Sky/` (`Sky`, `CloudFeature`) and `Assets/Boat/Scripts/Air/` (`Atmosphere`),
shaders in each one's `Shaders/`. The day and the night: D15,
`docs/design/adr/0015-the-day-runs-by-the-clock-and-the-night-sky-is-fixed.md`.

## What is where

- `Atmosphere`: Hillaire 2020 transmittance and multiple-scattering tables,
  the sky marched into a small table once a frame (`SkyTable`, X47; the one way since R44, the march per pixel gone), the sun coloured by the air, the view adjusting
  at dusk.
- The weather the clouds read (`Sky.StartRegion`, `Region`): 128 by 128
  texels a kilometre across round the camera, baked every 0.5 s of game time
  (`Sky.RowsAFrame`, 4 rows a frame, since B71: at 16 a frame each bake frame cost 8 ms of the seed's weather at
  the village, so most frames there with the weather in play took 18 to 20 ms; under the scripted clock 16, as before,
  `ScriptedRowsAFrame`; `Sky.Region` in the costs). The weather's systems themselves are gathered on a worker first (`WeatherGathered`, #1647: five to nine ms on the main thread twice a second before) and land a frame or two later, of the moment they were begun for; the bake's worker also works out the damp and the overcast of the clouds' ceilings. A sky a tool holds is baked on the worker too, unless its frames are fixed. A bake is never shown at once (B129, `WeatherMapBlend`,
  plain C#, `WeatherMapBlendTests`): the maps the clouds, the cloud shadows
  and the sea's colour read (`_CloudRegion`, `_CloudRegion2`) go from what
  was shown to the new bake over the next 0.5 s (`BakesBlendOver`), the old
  one moved with the map when the camera crosses a texel; the roof the march
  stops under (`Ceilings`) is the higher of the two. The cirrus, the veils'
  dimming of the sun and the fog's grey follow the weather where the camera is
  over 0.25 s (`HereFollows`). The first bake, a bake out of Play mode, a jump
  of the weather's clock of more than 300 s (`WeatherJumpSnaps`, a tool
  setting the clock) and a change of `force` or `held` show at once. The
  sea's own storm map (`_SeaStorms`, `StormAt`) still takes each bake as it
  comes, so the waves and the boats are as before. Before B129 each bake
  stepped the clouds: at the clock hurried ten times a 0.5 s jump of up to
  20 grey levels in a patch of sky, every bake.
- The day and the night (D15, in `Sky`): the hour from the shared clock, as
  long a day as the pace says (20 minutes by default, `weather-and-storms.md`);
  the moon, its small moon and the stars. `9` and `0` move the day back or on half an hour.
  A tool that wants one hour calls `Sky.SetHour`; `Sky.ShiftHour` moves it on.
- **The sun by place (W21, D57):** the shared clock gives home's hour; the hour where you are is home's and an hour
  more for every 10 km east (`Warmth.LocalHour`, `PaceSettings.HourAt(world, shift, place)`), so night sweeps round
  from east to west and the seam joins. `Sky.hour` is the hour where the eye is (`HourHere`; in play worked out each
  frame from the clock and the eye's x), and a tool's `SetHour` puts the hour seen there, wherever the eye is, so a
  view's hour means the same anywhere. `Sky.HourAt(world)` is home's hour, `HourAt(world, place)` the hour at a place;
  every reader asks with its place: the sun and moon, the breezes and the land's clouds (at the eye), the weather
  ahead and the fog's dawn (at their place), people's days (`TalkSettings.HourAt(now, place)`, `Day(now, place)`: a
  city's by its middle). Counts of days (deadlines, spoiling, saves) stay on home's clock. The sun's height comes from
  the eye's latitude (`Sky.Latitude`, `Warmth.Latitude`: home 15 degrees, the ice wall 60, the sand coast 0). Two
  players far apart each work out their own sky from the shared clock and their own place: nothing is sent.
- `Sky`: the sky and its clouds, from the seed, drifting with the wind.
  `Sky.cs` reaches into the engine; `SkyFigures.cs` beside it builds without
  Unity. The weather a sailor feels is `WeatherHere` (B172, plain, core-built):
  the felt and sea strengths (`Sky.FeltStrength` and the rest forward to it),
  `Felt` (the sea's weather for a wind), `Breeze` (the first breeze and the
  gust, from `Sky.FirstBreezeNow`), `Past` (what the waves remember),
  `Summary` (the readout's words), `ForcedAt` (the weather set by hand; `Sky`
  reads Unity's Perlin noise and passes it in) and the breeze's log line.
  The clouds' noise tables are `CloudNoise` (plain arrays; `Sky` only puts
  them in the textures). Change either in the core, with its tests.
- With `-many-stars` (off) the stars are `ManyStars`' and not the two sheets below (`Assets/Boat/Scripts/Sky/CLAUDE.md`); the pole star's and the groups' places are the same.
- The sky to steer by (H03; `NightStars.cs` and `SkyFigures.cs`, proved by `NightSkyTests` in the core): `NightStars.Plan(seed)`
  gives the pole star (0.4 degrees off the pole, the way off from the seed:
  it drifts 0.8 degrees over a night; 1.25 times the shine of the brightest of
  its ten nearest stars and the pointers) and three pointer stars on one great
  circle through it, 5, 8 and 11 degrees out (3 apart, the pole star one and
  two thirds steps on), its bearing round the pole from the seed.
  `NightStars.Scatter(seed)` is `Sky.shader`'s two sheets of stars worked out
  on the CPU (`StarHash`, `StarSheet`): change one, change the other.
  `NightStars.ToWorld(star, localHour, latitude)` turns a star by the local hour as `Sky.NightSky` does: the same
  way as the sun, rising in the east and setting in the west (B188; before, the sky turned backward), once a day
  and no more (W21: the yearly drift is gone while the world does not go round its sun; it comes back with seasons).
  There is one star sky: the plan is made at home's latitude, and seen from another latitude the whole sphere tips
  about the east (`NightStars.Tipped`) so the pole stands as high as that latitude, high by the ice wall and low
  toward the sand coast; the shader's `_StarTurnX/Y/Z` carry the turn and the tip together.
  **The star compass** (#1598, plain, `StarCompass.cs`, `core/Tests.Sky/StarCompassTests.cs`; not drawn yet, #1599):
  `StarCompass.Groups(seed)` gives sixteen star groups, each a `Kind` (shape and colours, `Name` in words), its middle and
  its `stars` (place, peak and width as the pointers', and a `Hue`, whose colour is `Tint`), on the same sphere as every
  star. One of them rises first in the east and sets last in the west, seven more rise in the east, six more set in the
  west and two skim the south, by the hour, for home's latitude; at home, over 200 seeds, a group is 3 to 20 degrees up in
  the east for at least 84% of the dark, in the west 76%, in the south (and the north, the pole star) all of it, and no
  stretch of horizon wider than 44.2 degrees goes without one rising or setting in the dark. The far north and south are
  not covered. `NightStars.All` does not hold them. The sheet: `dotnet run -c Release --project core/Experiments/E1126 --
  <folder> compass`; seeds 1 to 3 in `docs/research/experiments/1126-stars-to-steer-by/`.
  `NightSkyTests.TheStarsTurnTheSameWayAsTheSun` holds a star set on the sun to it through a day.
  `Sky.SunRiseAndSet(day, latitude, yearDays)` gives the hours and bearings of
  sunrise and sunset (6 h at 90 degrees, 18 h at 270 while `SeasonTilt` is 0),
  `Sky.SunBearingAt(altitude, rising, latitude)` the disc's bearing a few
  degrees up (90.5 at 2, 91.3 at 5, 92.7 at 10). **Drawn** (H03's Unity half): `Sky.Figure()` takes the plan
  for the sky's seed and sets `_PoleStar` and `_StarPointer0` to `2` (each a place on the stars' sphere
  and its peak); `StarField.hlsl`'s `FigureStars` draws them in `Sky.shader` as the sheets' stars are drawn (their
  width `StarFigureWidth`, 1.3, the coarse sheet's), and the glass sea finds all four in its mirror (`Sea.shader`).
  **The sun** (`SunSeen.hlsl`, #466) is drawn by the skybox alone and behind everything: it is added to the sky before
  the high sheets, the deck and the clouds are laid over it, so each takes its share. Never put it back in
  `Atmosphere`: that colour is also the haze in front of the clouds, and the disc in it was painted, flat and pale, on
  the face of any cloud before the sun, however thick. It has no drawn edge: a white-hot middle (`SunHeart`) falling
  off into its own glow (`SunHalo`, to 10 degrees out), gold and orange near the line, dimmer as it touches it
  (`SunHeartOnTheLine`), squashed by the air to `LowSunSquashedMost` at the horizon and round again by
  `LowSunRoundFrom`, and cut off by the sea's horizon (`SeaCutsTheSun`). A thin cloud before it glows round it
  (`GlowsInCloud`, nothing where the cloud is thick or where there is none). From `SunHighFrom` to `SunHighWhole` (17
  to 41 degrees up) it goes over to the plain small disc of the high day. The sea's glitter under a low sun keeps the
  sun's colour instead of going silver (`lowSun` in `Sea.shader`); the glare near it and the sun's light (and so the sea's sun path) take the same warmth (`LowSunWarmth`, in the
  shader and in `Sky.SunWarmth`, `SkyFigures.cs`). Pictures and the check: `node tools/views/sky.mjs <folder> tools/views/sky/sun-pole-views.txt`
  (sunrise, sunset, the north at night, and one night every half hour: stacked, the stars turn round the pole star).
- Shaders:
  - `Sky.shader`: the skybox (the air, cirrus, and the clouds composited).
  - `SkyCommon.hlsl`: the shared air and cloud code; it includes a file for each look and for the clouds' density (`HeapsDensity.hlsl`, `PlainHeaps.hlsl`).
  - `CloudPass.shader`: the clouds traced at half resolution and kept over
    frames by `CloudFeature`, a URP Render Graph feature the builder adds to
    the renderers. Its scale and blend are on the renderer asset; `quarter`
    traces one pixel in four of that picture a frame and keeps the rest. `CloudFeature.Still` holds it: no tracing, the clouds last made handed on unchanged, so two pictures taken frames apart have the same clouds (the game taking its own pictures of a near thing with and without, T61).
    Cloud detail and step size scale with distance.
  - `CloudShadow.hlsl`: the clouds' shadows on the sea and the land. `Sky`
    keeps a picture from above of how much sun gets through, traced by
    `CloudPass.shader`'s third pass, and dims the scene's sun by the cloud
    over the view; it hands the picture to `CloudShadowsShown` (the air's,
    R15), the one writer of `_CloudShadowTex`, `_CloudShadowRect` and
    `_CloudShadowHere`. Its 256 texels across 9 km (35 m each) are read with a
    cubic B-spline (four filtered taps, `CloudShadowRead`; the texels a side
    in `_CloudShadowRect.w`), so from high up a cloud's shadow is a soft blob,
    not a run of blurred squares (F33).
  - **The clouds from inside or above their layer (F33, the user, flying: "horizontal lines through them").**
    `Clouds` marches the layer along the eye's ray by `CloudLayerAlong`: from below the base as before (from the
    base to the top), from inside it from the eye to where the ray leaves it (down through the base, or out the
    top), and from above the top from where the ray enters to where it leaves. Before, the march always began where
    the ray left the base's sphere, which for an eye over the base (1,500 m) lay behind the eye looking up and
    beyond the far side looking down: from 3,000 m the clouds round the horizon were the clouds below drawn again,
    in flat grey slabs and lines. Clouds below the horizon line from height are still not traced (the trace stops
    at `UnderTheHorizon`; F22's).
  - **Flying: the kept clouds follow the eye's moving (F37, the user, flying: "clouds that look kind of like horizontal
    stripes").** The resolve finds each pixel's kept value where its cloud was last frame by the camera's turning and by
    its moving against that cloud: the trace writes the distance it saw the cloud at (`CloudSeenAt`, the march's
    weighted distance, or where the ray enters the layer when it met none) beside the rays (`Rays traced` is two
    channels, the second in km), and `CloudFeature` hands the resolve the camera's move since the last frame
    (`_CloudMoved`; a move over 2 km in a frame, a jump, starts the history afresh). Before, the history was found by the
    turning alone, as if the clouds were at infinity: at the flying top speed (360 m/s) the clouds 1.5 to 5 km off
    moved several pixels a frame from where the history looked, and with one pixel in four traced a frame, the three
    kept ones were the cloud's old place clamped into the new one's neighbourhood: combed, stepped edges and streaks
    across the sky. Sailing or standing it changes nothing.
  - **An island's own cloud comes in with distance (F37: "pop in of like big thunderheads while I'm flying").** The
    four nearest islands within `LandCloudsGather` (24 km; 16 km before) each draw their cloud (`Sky.LandClouds`,
    gathered with each bake; `LandCloudsNow` weighs them every frame from where the camera is), its strength times
    `LandCloudsNearest`'s share (`SkyFigures.cs`, `LandCloudsTests` in the core): it fades in over its last
    `LandCloudsFade` (6 km) to the edge, the edge the fifth nearest island's distance when there is one, so an island
    coming into the four nearest or leaving them has no cloud at that moment. Before, an island's tower (up to 0.75 of
    the cloud layer, about 7 km) appeared whole in one frame when it came within 16 km or into the four nearest, and
    another vanished: flying, about every 20 s. Films: `tools/views/sky/f37-flying-views.txt` (`fly=360`), measured by
    `tools/views/cloud-steps.mjs`. On 2026-11-30 (Mac, seed 1, noon, 20 s each): frames with a cloud stepping over 24 of
    255 in one frame, before against after, 2 against 1 at 100 m (the worst 71 against 33), 2 against 0 at 400 m, 1
    against 0 at 1,000 m, 2 against 0 under the storm 70 km off and 2 against 0 under the one 30 km off (each before's
    worst an island's tower, 64 to 83); the sky's raggedness 3.16 against 2.68 at 400 m and 3.32 against 2.81 at 100 m
    at the film's tenth second, where the same sky still is 1.46 and 1.56 (flying still softens and roughens it some).
  - **Which islands have a cloud, and how big** (`LandCloud`, `LandCloudsTests`): only one over 150 m high or 600 m round (`LandCloud.Stands`; the user, 2026-12-25: a cloud over a small
    island looks weird), sized by its island, no two alike, by its seed; every other has none and takes no place among the four nearest. The cream ovals low
    over small islands were never these: they were the shore signs' cards (`../Assets/Boat/Scripts/Crossing/`), and are gone. Before, every island had one, the least 840 m out and 0.6 of the greatest's height.
  - **No dashes over the horizon, no combed edges (B389, the user, watching T154's zoomed pans: "little wavy guys").**
    Three faults, each seen still and panning 6 degrees a second in a 15-degree view from 10 and 20 m: (1) the trace's
    start offset was Jimenez's interleaved gradient noise moved 5.6 pixels a frame, read on the kept picture's pixels
    though only every other one is traced a frame: along a traced row the offset crept by a ninth a pixel, so a small
    far cloud came out as rows of dashes, and a pan near 6 pixels a frame held the pattern still on the sky, where the
    history could not smooth it (the band of wavy dashes just over the line, the far band's ten long strides the
    noisiest); now a hash of the traced texel (`Scattered`) stepped on by the golden ratio each frame (`JitterStep`).
    (2) With one pixel in four traced, a pixel not traced kept its old value untouched, each of the four averaging its
    own few samples (0.375 of each new one): combed, chequered cloud edges; now every pixel takes some of the new frame
    each frame at `CloudFeature.blend`, a pixel not traced the trace smoothed up to it (clamped as the kept one is).
    (3) The sheets drawn per pixel (the cirrus, the veils' streaks, ripples and the grey veil's lumps) and the middle
    puffs in the march read their noise at full detail however far: near the line a pixel row spans hundreds of metres
    of a sheet, so the noise aliased into fine horizontal lines and speckle. The noise textures have mips now, and each
    read takes the mip of a pixel's footprint across the rows (`SheetLod`: the sheet's height over the eye, the pixel's
    angle `SkyPixelSpread`, `fwidth` of the view in the skybox and a kept pixel's in the trace, over the view's rise
    squared, `SheetTexelsAPixel` (2.5) mips finer; `MarchLod` for the middle puffs, by the march's distance); the
    veils' weather map is read through the cubic filter (`Region2Soft`), so its 1 km texels leave no creases. Films:
    `tools/views/far/b389-horizon-views.txt`, measured by `tools/views/horizon_dashes.py`.
  - **Anti-aliasing (B405, the user, after B404: "I still see the flicker ... on the trees ... in the lower part of
    the sky"):** the picture is drawn with four samples a pixel (MSAA x4) while the menu's **Edge smoothing** is on, as
    it is unless the player turns it off (the user, 2026-12-19, at about 14% of a frame on the bench); off, one sample, the
    picture before B405. `Settings.Smoothing`, kept as `settings.smooth`, set on the pipeline by `SettingsApplied.Apply`
    (`SamplesFor`; the Editor's own count put back when Play mode ends); the PC's pipeline asset holds four too.
    The flicker was the swaying fronds' and branches' thin edges jumping a whole pixel from frame to frame against the
    bright sky (still camera, the sky alone moved 0.3 of 255 a frame on average). The views' own frame
    (`ViewTaker.DrawOffScreen`) takes the same sample count (`QualitySettings.antiAliasing`), so the pictures and
    films are what a player sees. Measured with `python tools/views/region_flicker.py <take> --box name=x0,y0,x1,y1`
    on `tools/views/sky/b405-flicker-views.txt` (lossless films): the noon palms' fronds, still, a 99th percentile of
    69 to 26 of 255, golden hour turning 60 to 34.
  - **No flicker at the cloud edges (B404, the user: "some slight flicker on the clouds", day and golden hour, seen in
    motion only).** With one pixel in four traced, a pixel not traced took `blend` (0.15) of the trace smoothed up to
    it from that frame's traced pixels, which are a different one of the four each frame: at an edge the smoothed value
    swung with the cycle, so the edges shimmered in a two- and four-frame beat (4% and 1.5% of the sky's jumping),
    and the history, read bilinearly, softened on each turn. Now a pixel not traced takes a third as much
    (`UntracedShareOfBlend`) and a traced one takes `blend` of its own trace: none at all, the four pixels each averaged
    their own few samples and B389's combing came back (its still view's measure across the edges 1.20 against 0.70
    before and 0.89 with every pixel traced); a third keeps it at 0.90 and the flicker under the every-pixel one. A
    sharper read of the history (Catmull-Rom) was tried and changed nothing still and little turning: left out. Films: `tools/views/sky/b404-flicker-views.txt` (noon and golden
    hour, still and turning 4 degrees a second, each beside the same with every pixel traced, detail 2), measured by
    `tools/views/cloud_flicker.py` (each frame against the mean of its neighbours in the sky). On 2026-12-11, the PC's
    build, the mean and 99th percentile of that jump (of 255), before, after and every pixel traced: noon still 0.33
    and 3.8, 0.18 and 2.1, 0.21 and 3.1; golden still 0.28 and 4.6, 0.16 and 2.5, 0.18 and 3.0; noon turning 0.45 and
    4.3, 0.33 and 3.0, 0.39 and 4.1; golden turning 0.54 and 6.4, 0.44 and 4.0, 0.49 and 5.3.
  - Rays at sunrise and sunset (B62, B68; `SkyCommon.hlsl`, `RaysShade`):
    the clouds' shadows in the air and on the cirrus, from the sun 6
    degrees below the horizon to 15 up (gone by 20; none by moonlight).
    The cloud pass (and the skybox's own march) marches the view ray
    through the sunlit air below 12 km, beyond the earth's shadow, and asks
    at each step how much sun gets past the clouds toward it
    (`SunPastClouds`: where the sun's ray, on the curved earth, crosses four
    heights: the cumulus at 300 and 1000 m above the cloud base, the
    altocumulus at 5175 m (read alone, `MidLayerAt`, cheaper than the whole
    density) and the towers' middle at 3000 m above the base; each crossing
    one density read times the path through that layer, so a far cloud
    casts as sharp a shadow as a near one). With the sun up no point above
    5.4 km (`ShadowedBelow`) can be in a cloud's shadow, so the 24 shadow
    steps cover the air below it and 4 cheap steps the air above. The
    weights are the air's sunlit scattering (strongest toward the sun, by
    the haze's phase) with a damp haze round the clouds' heights
    (`DampHaze`, 2.8 to 6 km). The shadowed share `d` darkens the sky
    behind the clouds by `RaysDarkest * (1 - exp(-depth * d /
    RaysDarkest))`: about `depth` times `d` for a faint shadow, never more
    than `RaysDarkest` (0.35; 0.5 before B414) of the sky, where `depth` is `RaysDepth` (10)
    near 7 degrees up and above, `RaysDeepestAtHorizon` (1.5) times that at
    the horizon and below. These are chosen, not worked out from the air
    (B68 chose them deeper to look like the user's photograph; B70 took
    them down at the user's word that they were overdone). The shadowed
    air's own faint light and the multiple scattering
    are counted at `UnshadedScattering` (0.01) of the tables' value, so the
    rays fade out smoothly where the earth's shadow takes the air.
    The whole darkening is times how much the air at the eye catches the
    shadows (B414, `Air.RaysCaught`, written as `_RaysFaded`, one less it):
    real rays show only where haze or mist catches the light, and in clear
    air they are faint. It is `RaysInClearAir` (0.2) in dry fair air and
    rises smoothly to 1 as the air's haze (the damp air's reach, the
    weather's thickening in dark and rain, or a fog bank's look) reaches
    `RaysFullFrom` (0.6). The user, by the ice wall's low sun (W21): the
    clouds' shadows "cast themselves on the sky" as dark bars across clear
    blue; at humidity 0.35 they are now about a quarter as deep (0.28). Home's
    own weather (humidity about 0.41) keeps 0.44 of them, its deep rays under
    a sky full of cloud near as before (B70's approved dusk moved a mean 0.4
    to 1 of 255 in `tools/views/sky/b414-rays-views.txt`). The
    cirrus's own sunlight goes where its point is in a cloud's shadow.
    The geometry is real: the rays fan from the sun and meet again at the
    point opposite (anticrepuscular rays). From a field of altocumulus near
    the sun (10 km and more toward it) they fan up from behind it; from
    under the field they lie close under it.
  - The rays have their own picture in the cloud pass (B68): the trace
    writes the rays' darkening to a second target, and the resolve blurs it
    over 3x3 traced pixels and keeps it over more frames
    (`CloudFeature.raysBlend`, 0.03, against the clouds' 0.15), without the
    clouds' clamp to the new frame's neighbourhood; the skybox multiplies
    the clouds' alpha by it (`_CloudRaysTex`). A single march is grainy
    (the shadows of puffs smaller than its steps); kept apart, the rays are
    smooth in a still and steady in motion.
  - Rays against the sky round them (B70): the skybox darkens each point
    only by how much darker its rays' picture is than the mean of the
    picture round it (`RaysAgainstAround` in `Sky.shader`: 12 taps,
    `RaysAround` (0.05 rad, about 3 degrees) and twice that out, held to
    the screen and above the sea; never lighter). Under a deck over the
    sun's way none show at all (B127, below). So a band darker than
    the sky beside it stays, and the even dimming a field of cloud casts
    over all the air under it (the open sky above a patch went slate-grey
    under B68) does not. A pixel whose rays' picture is 1 (noon, night)
    skips it. A camera with no cloud pass (a reflection probe) draws no
    rays. Measured (`tools/views/sky/sky-rays-views.txt`): with one patch toward the
    sun the shadowed share of the air is 2 to 6%, about as much as under a
    sky full of cloud (2 to 3%), and the bands as deep, so no strength
    makes the full sky's rays deep and the lone patch's faint.
  - The clouds in a low sun (B68): with the sun under about 15 degrees (the
    rays' span), the light scattered round inside a cloud and the light
    seeping through it are dimmed to `LowSunBody` (0.35), the light
    straight from the sun not: bodies greyer, the edges toward the sun
    bright. Noon draws as before.
  - By night a see-through thing takes the haze's light, not the sky's light the ground is given (`SkyLightBy` in `Air.hlsl`, asked at the corners, #1689): the smoke, a peak's cap and
    its rain (the night handed by `ForestBeacon` in `_FarCap.w`, `_FarRain.z`), the waterfall's mist; `Spray.shader` has its own. The ice's mist and spray are lit as the wall behind them.
  - `Flame.shader` (a fire's specks) and `Smoke.shader` (its smoke, lit by
    the sky as it is).
- The storm's sky and lightning: `weather-and-storms.md`.
- A flash's light in the clouds (B126, after B78; `SkyCommon.hlsl`, `FlashInCloud`): the light comes from
  a vertical channel from 300 m under the flash's place to 3 km over it (`FlashBelow`, `FlashAbove`, so a
  tower's body lights, not only the deck), falls off as `exp(-d / FlashReach)` with the distance `d` from
  the channel (`FlashReach` 1500 m: 37% at 1.5 km, 14% at 3 km, under 3% at 5.5 km, `FlashFarthest`, past
  which nothing), and is dimmed by the cloud between the point and the channel as light that scatters
  through it, `1 / (1 + FlashThrough * depth)` (`FlashThrough` 0.05, three density samples on the way;
  only while a flash is on), times `FlashGain` (3). So a flash glows softly through its cloud, brighter
  where there is less cloud in the way, following the cloud's lumps, never a flat hard-edged oval (B78's
  `exp(-d^2 / 1500^2)` from one point made one). The rain curtains take `FlashGlow` (no cloud in the way)
  times `RainFlash` (0.35). Under a great storm's rain (`Sky.Murk`) the fog's colour, so the rain round the
  eye, the closed sky and the far sea, brightens with a near flash: the sea's flash (`_SeaFlash`) times
  `Sky.MurkFlash` (0.2) times the murk, added in linear light (`Sky.cs`). A far storm's flash still lights
  nothing of the sky away from it (`measure/weather/storm.mjs glow`: 20 km off, +0.1% looking away). The sea's flash
  (`_SeaFlash`) and the lightning's lamp on the boat are not the sky's: `weather-and-storms.md`.
- `tools/views/sky/sky-flash-views.txt` (B126): a great storm 8 km off from the hilltop with a flash held at its
  middle (night, dusk with a bolt, day; unlit beside each), and under a great storm's heart a flash 2.5 km
  off (night, day, looking up, a bolt, looking away; unlit). A view's weather holds a flash with
  `flash=<km>@<bearing>` (`bolt=` strikes the sea; `flash=off` holds none), `Lightning.Held`.
- **A forked bolt (experiment #1533, off by default):** `-bolt-forked` (`BoltShape`, plain, in the core,
  `Sky/Tests/BoltShapeTests.cs`). A strike's bolt, the storm's and a charm's, is drawn as a main channel of 40 points
  bent in long legs and kinked short (`Bend`, `Kink`), with three to six side branches. The branches leave it in its
  upper two thirds, reach down and aside, stop in the air, are shorter lower down, and are a third to a half as bright
  and as wide. `Lightning` draws them in six more lines beside the bolt's (same material). The branches are lit in
  the first stroke only; a held flash keeps them lit. Off, the bolt is the one line of 18 points wandering sideways,
  as before. Views `tools/views/sky/e1533-forked-bolt-views.txt`, with `--game -bolt-forked`;
  `docs/research/experiments/1533-forked-bolt/`.
- **A cloud's density (`SkyCommon.hlsl`, `Density`),** after Guerrilla's Nubis (2017, 2022): a cloud is an envelope
  that noise only carves the outside of.
  - Where clouds stand is a flat field, the footprints: round cells a few kilometres across (3 km, in groups), cut by
    how damp the air is. Dry air leaves the cells' middles, separate cumulus; damp air joins them into a deck with
    cracks (cells of 750 m, pushed about by small noise so they are ragged). A footprint is 1 in a cloud's middle and
    falls steadily to 0 at its rim, and nothing is cloud outside one (no specks); the thinnest outskirts hold none.
  - How tall they stand is a flat field too, changing slowly, so a tall cloud is as wide as it is high: a mountain,
    not a chimney. A cumulus is never taller than it is wide (a sliver a few tens of metres across once stood a
    hundred metres and more: shards).
  - The envelope is how far inside the cloud a point is, from its rim, its top and its flat base. For low clouds it
    rises all the way across and down from the top, so the noise carves the whole outside into billows; a tall cloud
    takes the depth under its top, over 1.7 km. The 3D noise is taken off the envelope (Nubis 2022's value erosion),
    which billows the outside and leaves the heart whole.
  - Level of detail: `dist` is the distance along the view ray, below 0 for the march toward the sun (no edge detail);
    overhead the edges get a finer octave, far off the edge detail fades out. The march's steps are about 30 m
    overhead and up to 400 m toward the horizon.
  - The light: the phase is Henyey-Greenstein scaled so scattering the same way every way is 1; the light that seeps
    right through, scattered many times, falls off slowly with the cloud above (not exponentially) and takes no phase,
    so a thin sheet glows white from below and a thick mass is grey.
- **What the sky's packed inputs hold:** `_CloudRegionRect` x0, z0, 1 over the size; `_CloudLand4` each near island's
  x, z, 1 over its cloud's reach squared, and how much cloud; `_CloudWind` x and z how far the clouds have drifted (m),
  y how far they have boiled, w the time (s); `_CloudWindDir` the way they drift; `_SunDim` how much sun gets through
  the veils over the camera; `_FlashColor` lightning's light now and `_FlashPlace` where (world, m); `_TrueSun` where
  the sun is, though the light may be the moon's; `_MoonDir` the way to the moon and its radius (radians);
  `_MoonSmall` the same for its small moon, the radius negative when it is behind the moon; `_CloudTexel` the kept
  picture's 1 / width, 1 / height, width, height; `_CloudSparse` which pixel of each block is traced this frame and
  the block's side (1: every pixel); `_CloudShadowRect` corner x, z and 1 over the side. The regional weather's
  textures: r damp, g tops, b storm, a overcast; and the sheets, r the high veil, g the middle veil, b the rain
  sheet, a stratus. The maps follow the eye by whole steps of 8 texels (`WeatherMapBake.Corner`), so their averaged copies keep
  the squares they had and the clouds do not change at once (#1762); `_CloudRegionEye` is the eye's place in the map (x, z of 0 to 1),
  from which the far sky fades to the map's mean.

## A storm's tower (B122)

A storm on the horizon by day stands as a tall anvilled tower with a rain
shaft under it, bright-topped, fair sky round it, darker as it nears
(`SkyCommon.hlsl`, `Density`, `Anvil`, `Clouds`, `Rain`):

- **The tower** follows the regional tops round where the storm is now
  (`Site.at`, a bump about 2.5 km across): its top rises steeply from the
  storm's foot (`StormFoot`, 0.08 of the cloud layer) to its summit
  (`StormSummit`: 0.62 of the layer, about 7.4 km, for a light storm to 0.92,
  about 10.2 km, for a great one, read from the storm's darkness, which
  carries its size). Its sides are a skin (`StormSkin`, narrower for a
  smaller storm) the noise carves into lumps, more of the 1.5 km lumps on a
  great one (`StormLumps`), less deep on a light one (`StormCarveLight`), and
  never through its heart (`StormHeartWhole`). Over the rest of the storm's
  ground only a low dark deck (`StormDeck`, about 2.5 km); before B122 the
  whole ground was one flat-topped mass up to 6 km and more with vertical
  walls (the "grey ceiling"), and the low deck's footprint now stops at the
  deck's own top inside a storm.
- **Which tops are a storm's:** the regional map is also read blurred over 4 km
  (`RegionWide`: the shown map has mipmaps, read at mip 2). The tops a tower
  stands by are read through `StormWobble` (900 m), not the clouds' large
  wobble (up to 4.5 km, from the billowy noise, which has creases): through
  the full wobble a narrow tower is folded into slivers (thin pillars) and
  stands up to 4.5 km off where the storm and its lightning are. Since B89
  that is every tall cloud's field (`towers`, below), and it also tints the
  storm's darkness round a tower. A storm's rain and darkness stay on its own ground while it
  drifts (B105), so the tower is judged a storm's by the blurred map, which
  reaches it; the old building cell's terms (`tower`, `mass`) give way there.
- **The anvil** (`Anvil`): a sheet at the storm's summit, 0.1 of the layer
  under it to 0.03 over, where the blurred tops and darkness 2.5 km upwind
  (`AnvilDownwind`) say a tower stands, so it spreads downwind of the tower.
- **The light:** under a storm the low cloud is shaded by the cloud over it
  (`StormShadeDepth`, 0.75 of the sun, fading out from 2 to 6 km above the
  base, `StormShadeBelow`; the storm's darkness counts in full there,
  `StormBaseShade`), and the sky's light on it dims the same way, so the base
  is dark and the top bright. Far clouds melt into the haze less the higher
  they stand (`HazeLessHigh`, 0.6 less from 2.5 to 9 km up), so a far tower's
  top stays crisp.
- **The rain shaft** (`Rain`): heaviest under the tower (`RainShaft`, 2.5
  times), a darker grey there (`RainShaftGrey`). Far rain melts into the haze (B139): from `RainHazeFrom`
  (12 km) to `RainHazeTo` (50 km, where the rain's march ends) it thins to nothing and takes the colour of
  the air behind it, so a far shaft at the horizon is no grey rectangle with hard sides (before, at 40 km it
  was still half its own dark grey, and it stopped at 50 km with a hard far end).
  Its streaks fall and slant as the rain round the view does (B189, `_RainFall`, `Spray.RainFall`: 11 m/s down
  and the wind where the camera is, 0.55 to all of it from wind level 4 to 5.4), not upright and drifting the
  clouds' steering way: in the forced storm the steering way is 78 degrees off the wind.
- **The march** strides over empty air (2.5 steps at a time after 4 empty
  samples, stepping back on meeting cloud). Before B122 a view 15 degrees up
  had spent about 207 of its 220 steps by 30 km out, so a far tower's upper
  half was never reached ("far ones only low ragged cloud").
  A stride is at most `EmptyStrideMost` (250 m) or one step, whichever is longer (B194): far off, where a
  step is 400 m, a 1 km stride stepped over small far puffs or into them by where each march began, and the
  kept picture held that as horizontal streaks across the far clouds (https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B194/).
- `tools/views/sky/sky-storm-views.txt`: from the home island's hilltop, a great storm
  held exactly 30, 15 and 5 km off, a light and a middling one at 20 km, the
  great one at 40 km, toward the sun, at 11 h and among more cumulus.

## Tall clouds billow (B89)

Every tall cloud (a storm's tower, a building weather cell's heads, an
island's day cloud) is shaped from one field, `towers` in `Density`:

- **Read without folding.** The weather map's tops are read through the
  storms' small wobble (`StormWobble`, 900 m), not the clouds' large one
  (9 km). The large wobble's noise has creases, and 9 km of it folds the
  map over on itself: a tower 3 km across was pressed into a sliver with
  straight sides, which drew as the flat pale blocks with vertical streaks
  near the horizon and the thin pillars (most of those were light storms'
  towers far off). The low clouds still read the map through the large
  wobble, as before.
- **Broad.** The map is read at its mip 1 (2 km) and made 1.6 times stronger
  (`TowersBroad`), so a tower stands about twice as wide as the weather's
  spot, a mountain rather than a chimney. `Sky.Ceilings` allows for the
  1.6 (the march's roof must stay over every top).
- **Billowing sides.** Above 4% of the cloud layer (`TallBulgeFrom`, full by
  15%) the place the field is read at is pushed sideways by up to about
  800 m by 3D noise 3 km across (`TallBulge`, `TallBulgeSize`), the way it
  pushes turning with height (`TallBulgeTurns`): the side bulges in and out
  up the height of the tower, as heaped billows, instead of standing as a
  wall pulled straight up from a flat outline. It is one noise read, paid
  only near towers (the blurred map says tops or a storm's tower, or an
  island's day cloud is within the push); the tops' second read only where
  the blurred map says tops or a storm are near. Two reads (a push each way)
  cost storm-near 8% of its frame rate.
- **Rounded tops.** A tall cloud narrows toward its top (`TallTaper`, by the
  square of how far up it is), so its tops are domes.
- **A softer base.** The base of a tall cloud and of a storm's low deck
  curls up toward its edges (`BaseCurl`, about 500 m) and comes in over
  `BaseSoft`; the deck's outline is broken by the 3 km cells
  (`DeckRagged`), so the deck is lumps under the tower, not a slab with a
  straight front.
- **A feathered anvil:** the anvil's edge is carved by 1.5 km and 600 m
  noise as well as its 8 km (`AnvilFeather`, `AnvilCarve`) and comes in over
  a wider edge (`AnvilEdge`).
- `tools/views/sky/sky-tall-views.txt`: B122's great storm at 30, 15 and 5 km and the
  light one at 20 km, toward the sun, B81's shrine view, the towers east of
  the hilltop, tall clouds at noon from the hilltop, and a tower close up.

## A great storm's heart (B123)

Under a great storm's rain the whole sky closes (`Sky.Murk`, `SkyFigures.cs`; `_StormMurk`): the rain where
the camera is (`Local.Rain`) times how great the storm is (none under size `MurkFromSize`, 0.55, all from
`MurkFullSize`, 0.8, so a light storm's heart is as before and a middling one's barely changes), followed
with the rest of the weather where the camera is (`HereFollows`). A storm's ground is about 8 km across,
so from its heart the low deck ends 15 to 20 degrees up and the fair sky beyond showed under it. Now:

- **No blue:** the clear air behind the clouds goes to the fog's colour (full by murk 0.6,
  `MurkShieldFull` in `SkyCommon.hlsl`): the storm's high shield over all, so gaps in the deck show grey and the
  sun's disc is hidden.
- **No fair clouds:** the sun on every cloud is cut by `MurkSun` (0.9) and the sky's light on them by
  `MurkSkyLight` (0.3) (`SkyCommon.hlsl`, `Clouds`): far cumulus and the towers' sides are dull grey, not
  white. A flash still lights the cloud round it.
- **Rain to the horizon:** the sky is mixed toward the fog's colour by `exp(-(MurkDepth * murk / up)^2)`
  (`MurkDepth` 0.4; `up` the view's height, at least 0.02): about 9% shows through at 15 degrees up, 60%
  at 35, 85% overhead, so the deck overhead keeps its shape and the horizon is rain.
- **Darker:** the scene's fog colour (the far sea and the murk) is taken down to `MurkDarkest` (0.5) of
  its brightness.
- `tools/views/sky/sky-heart-views.txt`: the stormy seas at clock 2000 (a great storm, 0.96) looking north, east,
  south, west and up, a great storm held over the eye looking west and east, and 6 and 12 km out looking
  back (the open sky there as before).

## A storm's own light (B159)

**The frame's passes and the samples (#1647).** Every step that draws somewhere else between two that draw the picture makes the card store and load all samples of colour and depth, which is dear on Apple's. So the clouds' trace, resolve and haze line run before anything solid (`BeforeRenderingPrePasses`: they read nothing of the picture), and the storm grade and the tone curve write one sample a pixel. What is left with four samples: solid things and sky in one, the copy of colour the sea reads, then the sea and all see-through things with the clouds over them.

**At most 720 rows of clouds** (`CloudsChoice.Share`, 2027-01-01): the clouds are worked out at half the picture on each side, which at 2560x1440 is 720 rows.
At 3840x2160 half was 1080 rows, 2.25 times the work for clouds that have no finer part to show; there too they are now 720.

**The clouds over nine frames where frames are quick.** `CloudsSpread`: the full clouds are worked out for one dot in four of their half-size picture a frame while frames take longer than a 72nd of a second, and for one in nine once they are quicker, back to four when they take longer than a 58th. So at 120 frames a second they are made anew about as often a second as at 60, and no machine under 72 frames is touched. The dots between take from the last ones less a frame (`CloudsSpread.Between`), for what they take from is spread wider: at 0.125 the fine dark streaks of a far storm went soft, at 0.05 they are as they were. Held frames (`GameClock.FramesFixed`), the eye over the clouds and the light clouds are as before. Measured on the PC on 29 December 2026 at 2560x1440, the whole of the card's work a frame in the village before a storm: 10.1 ms at four, 7.2 ms at nine.

**No clouds behind land (#1779).** Off Metal and with the full clouds, the trace waits until the solid things are drawn and asks for their depth (`ConfigureInput`, right before the sky) and leaves out every dot with no sky in its tile of 4 by 4 dots or the eight round it (`CloudsBehindLand`, `CloudPass.shader` pass Open). What is kept there is marked, and made afresh when the land moves aside; the ring of tiles sees to it that this is before it is seen. Measured on the PC on 27 December 2026 at 2560x1440, frames a second with all of them worked out and without those behind land: the gorge's pool 90 and 127 to 141, home's stream mouth after rain 80 and 121. `-clouds-everywhere` works them all out. Until 27 December it ran right after URP's first drawing of depth, which only the soft shade in corners asks for: at middle detail there is none, the depth read was the frame before's, and a quick turn of the head showed black steps beside land. The guard `black-sky` turns at 200 degrees a second past an island and counts black dots.

The glow is the game's only URP post-processing (B420), so a storm's grade is a screen pass of its own: `StormGradeFeature` (`Sky/`, on each URP
renderer, laid by `CloudsPart`), its shader `Hidden/Boat/Storm Grade` (`Sky/Shaders/StormGrade.shader`). It runs on the game
camera only, before URP's post step, and is not added at all while `Sky.GradeNow` is under 1/255, so a fair day's picture is
untouched (the views' fair pictures differ between runs no more than two runs of the same code do). How much: `Sky.StormGrade`
(`SkyFigures.cs`), the storm's dark where the camera is (`Local.Dark`) from `GradeFrom` (0.3) to `GradeFull` (0.9), smoothed, and
followed as the rest of the weather here (`HereFollows`; `StormGradeHere`, the global `_StormGrade`): a gale (size 0.5) about
0.75, a great storm's heart 1. The grade: a quarter toward grey, a cold teal (`Teal`), contrast about a dark middle (`Middle`
0.06, `Harder` 0.5, each pixel's light scaled by at most 0.7 to 1.8), so the near crests stand out white against the dark sea,
and the corners darkened (`Corners` 0.32). With it the air clears near the eye: the weather's thicker haze begins only past
`ClearNearest` (100 m) times the grade (`Air.ClearNear`, `nearClear`; `_Air.w` in `Air.hlsl`), the far air as it was (the
gaussian haze takes only about 4% at 100 m in a great storm, so the greying near the boat was the light, which the grade
answers). `tools/views/sky/storm-light-views.txt` (`views/sky.mjs`): a gale and a great storm from the stormy seas and the
hilltop, and two fair views; `StormGradeTests` (core).

## A great storm shows where it ends (W30, in place of B135's wide deck)

B135 spread a great storm's dark deck 30 km and its rain 20 km round its heart, so once storms became discs (W30) a
great one was a deck from edge to edge with nothing to steer for, and 5 km off you were already in it. Now
`Storms.Spreads` (in `Storms.Add`) keeps a great storm's look to its disc (`Storms.Radius`, 4.6 to 5.7 km for a great
one), by how great it is (`Greatness`, none under size 0.72, all from 0.82) and how far through its time it is
(`site.storm`): `spreadDeck` whole to the disc's edge and gone `DeckBeyond` (1.2 km) past it, its overhang;
`spreadRain` ending at the disc's sharp edge (`RainEdge`, 250 m either side); and `spreadAnvil`, its anvil, a thin high
veil lit as the high veil is, centred `AnvilDownwind` (10 km) down the storm's drift and reaching `AnvilBeyond` (14 km)
past a disc's width from there: about 24 km downwind, only about 4 km upwind, as a real anvil streams downwind (a held
storm, which does not drift, has it all round). `WeatherCells.Local.Seen`
folds them in as overcast (`DeckOvercast` 0.85), cloud (`DeckHumidity` 0.9), the raining sheet (`DeckRain` 0.85) and
the high veil (`AnvilVeil` 0.8), and only what is drawn reads `Seen`: the sky's weather map (`Sky.Region`), the gloom,
the sun's light and the air (`Sky`, `WeatherHereNow`), and the rain here (`now.rain`). The weather's own fields stay as
they were (the wind, the seas, the signs, the weather's tables). The rain seen in the air (`RainWithin`,
`SkyCommon.hlsl`) reads the map within `RainRagged` (700 m) of where it falls, no longer 5 km astray, and falls as a
shaft wherever the disc is dark, not only under the towers' middle, so the curtain spans the disc's base and ends where
it ends. From 25 and 15 km a great storm is a tower with a flat dark base and a rain curtain under it, open sky either
side; 8 km off (3 km from its rain) its base overhangs and the curtain's ends stand on the horizon. `StormSpreadTests`;
`tools/views/sky/w30-storm-edge-views.txt`.

## A storm's deck that varies (B137)

A deck (where the low clouds are stratus, `type` under 0.625; all of a storm's low deck) is varied from beneath by
slow noise, not by the weather map, so it varies even when the weather is held the same everywhere (a bench view,
`views/film-weather.mjs`) (`SkyCommon.hlsl`, `Density`, `DeckHeavyAt`, `ScudAt`):

- **Heavy and thin** (`DeckHeavyAt`: noise 15 km across and the 3 km noise that pushes the deck's cells): the deck's density goes from `DeckThin` (0.8) in
  the thin stretches to `DeckDense` (1.2) in the heavy masses, and the lumps are carved less deep where it is
  smooth (`DeckSmooth` 0.75) and deeper where it is rough (`DeckRough` 1.35, by the heavy masses and the broad lumps).
- **Lumps of different sizes in clumps**: the deck's smaller lumps are the 1 km or the 2.4 km noise, chosen by the 24 km
  noise (`coarse`; both only where it changes from one to the other), in place of the one 1.5 km noise every cloud has, and every lump of a deck is read pushed
  about by up to 5 km (`DeckWander`, the 24 km noise) and 500 m (`DeckPush`, the 3 km noise), so the noise's tiles
  (it repeats every 1.5 km) never line up into a grid. Before, the deck's base was one 1.5 km noise everywhere: an
  even grid of the same rounded bumps from overhead to the horizon.
- **Scud**: where the 24 km and 3 km noises say so (`ScudFrom`, `ScudFull`; no reads of their own), the deck's base is lifted up to `DeckLift`
  (0.02 of the layer, about 190 m, never more than 0.4 of the deck) and the gap holds ragged fragments
  (`ScudAt`: 1.5 km and 600 m noise, `ScudCover` 0.55 at most), gone past 30 km. The lifted deck is made denser by
  as much as it is thinner, so it is not paler there.
- **A great storm's heart stays whole:** by the storm's size where its core is (`whole`), the deck goes to heavy
  (`DeckHeartWhole` 0.7) and its carving to the plain depth, so no holes open in it (B123).
- **No island's day cloud under a storm** (`Sky.LandClouds`): an island's own cloud is stilled by the storm where the
  camera is, as the sea breeze is (`LandAndSeaBreeze.Stilled`). Before, it hung under the deck as a smooth dark lens
  with a hard outline (the dark oval in the user's 15:30 frame).
- `tools/views/sky/sky-deck-views.txt`: from the hilltop and the raft under a light storm (B125's film's weather, the user's
  15:30 view among them) and a great one, looking along and up, the deck at noon, and a great storm's heart overhead.
  The user's own frame is `views/film-weather.mjs --at -15,23,357 --yaw 240` (held weather, the islands' clouds on).

## The horizon under a deck (B127)

Under a deck of cloud the low air is lit only by the deck, so the horizon is the dimmest grey of the haze,
not a bright band (`SkyCommon.hlsl`, `DeckAlong`, `DeckGrey`, `HazeUnderDeck`; `Sky.shader`):

- **The deck along a view** (`DeckAlong`): the weather map read at 1.5, 3, 6, 12, 24 and 48 km along the
  view's bearing (`DeckAt`: the same "gloom" as the sky's own, the storm's darkness, the grey sheet, the
  rain sheet and the stratus, full at `DeckFull` 0.3), each weighted by `exp(-t / DeckReach)` (25 km) and
  counted only where the view is still under the cloud base there. It gives the deck over the whole view
  (the sky behind the clouds goes to the grey by it), the deck over the air under the base alone (the haze
  the far clouds melt into, in the cloud pass and the skybox's own march), and the deck over the first
  6 km (`near`).
- **The far deck greys the horizon only under a deck (F32, the user: "a grayish blur that's moving a little bit").** The
  samples past the first three (12, 24 and 48 km) count toward the deck over the view only as much as the eye is under
  the deck itself (`near` before its fade): `shaded` loses their share times `1 - near`. Before, from fair air a patch
  of grey sheet or stratus 24 to 48 km off, which a ray reaches still under the cloud base only within about a degree
  of the line, drew a grey band about 8 pixels high over the horizon (at 720 rows and 60 degrees: 214 of 255 against
  233 over it), mottled along it by the weather map's coarse far texels and shifting as each bake blended in. `beyond`
  (the far deck alone, for the low sun's break) is as it was; under a deck nothing changes. Films and the strips:
  `tools/views/far/f32-film-views.txt` (`film=20`).
- **No sectors along the horizon** (B146): the samples are read from the weather map's mipmaps, coarser the
  farther out (`DeckAcross`: mip 1 out to 12 km, then 2 at 24 km and 3 at 48 km, so a texel is about a sixth
  of the distance, about 9 degrees of bearing), plainly bilinear. Before, every sample read mip 1 through
  `Smooth` (flat over each 2 km texel, then a quick ramp), and `DeckOf`'s gain (`/ DeckFull`) sharpened a
  front in the map into a few hundred metres: at 24 and 48 km that is under a degree, so the horizon's haze
  stood in flat sectors with hard vertical sides, greyer where a far sample fell in a patch of stratus or a
  rain sheet (at noon from the raft a paler sector 10 degrees wide, at sunset grey-pink sectors across the
  orange; https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B146/). Now the deck's grey changes over several degrees.
- **The grey** (`DeckGrey`): the horizon's light (`_HorizonColor`) as a grey times `UnderDeckLight` (0.12),
  never brighter than the air it replaces (so night is untouched).
- **The haze in front** (`HazeUnderDeck`): when the eye is under the deck (`near`), the picture is mixed
  toward the grey by `exp(-(DeckHazeDepth * near / up)^2)` (`DeckHazeDepth` 0.04): all grey at the
  horizon, 37% of the picture left at 2.3 degrees up, 90% at 7 degrees, so the deck overhead keeps its
  shape. A storm seen from fair air (`near` 0) keeps its rain shaft against the lit horizon.
  Since B185 only under rain or a storm (`wet`: the region's storm or the rain sheet over the camera, full at 0.3,
  `WetDeckHazeFull`); under a dry grey sheet the haze in front is `DryDeckHaze` (0.12) of that, so by day the clouds
  carry down toward the horizon instead of ending on an even grey band (https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B185/).
  The thin strip B199 gave clouds is gone since F04 (below).
- **The fog's colour** (the far sea, `Sky.cs`) is dimmed the same way by the gloom where the camera is
  (`SkyFigures.FogDimmed`: `UnderDeck(gloom)` in linear light, or B123's `MurkDarkest` at a great storm's
  heart, whichever is darker; never both).
- **The low sun's rays** (`RaysShade`) are multiplied by `1 - DeckTowardSun`: the deck where the sun's line
  from the eye crosses the cloud base and 1 and 2 km over it (no lower than 0.02 rad, at most 60 km off).
  Under a deck over the sun's way there are none; a field of fair cumulus (no gloom) still casts them
  (B68). A gap in the deck toward the sun lets them through (B138, below).
- **No steps in the grey** (B138): each of `DeckAlong`'s six samples fades out over the last `DeckBaseFade`
  (400 m) under the cloud base instead of dropping out at it, the share under the deck is taken over at
  least `DeckBelowLeast` (0.15) of the view's weight, and the whole fades out from `DeckAlongFadeFrom` (0.25)
  to `DeckAlongTop` (0.4, about 24 degrees up). Before, where a sample crossed the base (about 3.5, 7, 14
  and 27 degrees up) and at 0.4 the sky stepped from the deck's grey to the clear air: hard grey arcs across
  the sky under a patchy deck (`tools/views/sky/sky-break-views.txt`'s pictures before B138).
- **Under the horizon the sky is the far haze (F04, D20).** Every direction under the horizon line (`UnderTheHorizon`,
  `SkyCommon.hlsl`: lower than `HorizonDip` from the eye over the sea) is drawn as `FarHaze` on its bearing ("The far
  haze", below), for every camera, and the cloud pass traces nothing more than 0.02 rad under the line
  (`CloudPass.shader`, `CloudsUnderTheHorizon`), and since brief 687 only the rows within a traced block of the line, which are given the clouds that stand on it (`LineCloudsUnder`): left blank they bled into the last row over the line, a pale thread between rain and sea. The sky's murk, fog and the storm's shield grey toward the far haze on
  the pixel's bearing, not toward one fog colour. The air's own sum (`Atmosphere`, its brightest at level) reaches down to the world's
  horizon, not to level (`OverTheHorizon`: from the line to twice the dip over it, the directions are spread over the
  air's level to twice the dip), so from high up there is no even band of the level sky's colour between level and the
  horizon line; only the air is spread so: `Atmosphere` asks the air at the spread direction and draws the sun's disc
  where the sun is, so from a hill or 500 m a setting sun keeps its shape (F26; the moon and stars were never moved); at the line the sky is the far haze's own colour (`FarHaze` is the air at level). Gone with it: the dark fill under the line that the sea was trusted
  to cover (`_SeaHidesBelow`, `CloudFeature.SeaHidesBelow`, the 0.55 haze since B192, black before), the thin strip
  under the line drawn only for the sea to copy (B139's `UnderSeaHorizon`, its rain to the horizon, B178's order,
  B199's clouds in it) and the directions just below level drawn as the sky over it (`OverSeaSeenAt`). A gap in the
  sea now shows the haze it stands in front of, never a dark or black shape (B178, B192). The pictures with the sea not
  drawn: `tools/views/far/horizon-nosea-views.txt` (`layer=nosea`), https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/F04/.
- **Far clouds reach the horizon (F24).** The clouds are marched down to the horizon the eye sees (`Clouds`: nothing
  under `UnderTheHorizon`, no cut at 60 km or at level), so from the deck and from 500 m alike the cloud layer runs on
  under eye level to the line, and no cloudless strip or pale band stands between the far cloud and the line. Past the
  weather map (128 km across round the camera) the clouds take the map's own mean weather (`RegionBeyond`, over a
  quarter of the map past its edge, the maps' smallest mip), not its edge texels stretched outward into streaks. A
  far cloud melts (12 to 58 km, at most 0.92) into the lit air on its own bearing and height with the night's glow in
  it (`behind + NightGlowAt(d)`; `NightGlowAt` in `StarField.hlsl`, shared by the sky's own night), so at night far
  cloud is the glow's colour, not a black bank. The night's glow reaches the horizon (no fade toward level: under the
  line the sky is the far haze since F04, which holds the full glow too). Before: at midnight the 2 degrees over the
  line read 2 to 7 of 255 against the sky's 28 at 10 degrees up; after, 24 to 29 (https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/F24/).
- **The far cloud band, drawn cheaply (F28).** Marching every pixel of the band from level to the line through cloud
  60 to 370 km off cost 9 to 15% of the frame (F24). Past `FarBandFrom` (60 km, where the far cloud has already
  melted 0.92 into the air) the march takes `FarBandStrides` (10) equal strides to where the ray leaves the cloud
  layer, each jittered as the near march is, and lights each sample by one look toward the sun
  (`FarBandSunSamples`, 1) instead of three: fewer, longer steps, not a coarser picture or one kept over frames,
  because what is left of a far cloud's own light there is 8% of it and the rest is the air behind it on its own
  bearing, which a stride of tens of kilometres does not streak. The near march is as it was before F24, up to
  60 km. At night, under a deck on that bearing (`DeckAlong`), a far cloud melts into its own light, not into the
  glowing air (`FarCloudMeltsInto`: the air and the night's glow where the sky is open, the cloud's own light as the
  deck closes, by night only): the air under a night deck is lit only as the deck is, so an overcast night has
  neither a pale glow band at the line nor a dark one, and by day nothing changes.
- **What the far band costs on the Mac (F29).** Bisected on the Mac (an M2 Pro, 2560x1440, each commit's own build
  and bench, the Editor closed): the tenth F24 and F28 took is F24's (673a6e49), the march carried past 60 km to the
  line. aboard-fair, fair-sea, swell-sea, sunset and the-storm went from 35.0, 29.4, 29.4, 23.0 and 47.1 fps
  (63e5a537) to 26.3, 23.5, 23.6, 18.3 and 41.0 (-25, -20, -20, -20, -13%); F28's strides (6cbe0010) won back
  29.6, 26.0, 26.0, 20.2 and 41.7, and F07 (b971118a, dae5a66e) cost nothing (1f540f27: 29.8, 26.2, 26.3, 20.5,
  42.5). On develop of 2026-12-08 (9f1a3358) the band costs nothing the bench can tell: drawn, 25.8, 23.4, 23.3,
  18.5, 37.5; not drawn at all (the march stopped at 60 km, as before F24), 25.4, 23.1, 23.3, 18.5, 37.9; the
  Region reads' far mean taken only past the weather map's edge (a branch), 23.8 to 37.2, no better. The five views
  stand within the Mac's lines, so the band is kept as F28 left it.
  On 2026-12-09 a GPU trace (Xcode's Metal System Trace) of aboard-fair with each of F24's parts switched off in turn
  (the far band, the far-mean reads, the cloud trace itself) left the frame at 25.6 to 25.7 fps every time: on today's
  develop the clouds are not the cost. Bisected on develop's main line instead (aboard-fair, 27.7 fps the line):
  29.8 at 1f540f27, 29.5 at 05bd87cb, 28.8 from the sea's seam fade (6c9853aa; taking its test out of the wave loop won
  nothing), 27.6 from B301 (a08f50e6, the sea's discard inside the ship), 27.2 by 5b990b53, 25.6 today. B301's cost is
  won back: an Apple GPU loses its hidden-surface removal over a whole draw whose shader can discard, so the sea's
  discard is now its own variant (`SEA_KEPT_OUT`, `SeaKeptOut`), on for a camera within 300 m of the ship, chosen as
  each camera begins to draw: aboard-fair 25.6 to 27.1. The rest, measured again with two rounds each: the seam fade
  cost 0.8 at its own commit (05bd87cb 29.7 and 29.6, 6c9853aa 28.8 and 28.9), all of it its shader half (its seam
  test stubbed out of the waves and the foam kernel, 29.5 and 29.6; its CPU half stubbed, 28.8 and 28.7); on
  develop of 2026-12-09 the same stub wins nothing (27.0 and 27.0 against 26.9 and 27.0), so the cost has gone since,
  most likely with the foam kernel's shares worked once a texel (0b64c183, not measured alone). The 1.6 after
  5b990b53 has no one commit: bisected at 26.4, the steps run 27.2, 26.4 (c41b25c4), 26.2 to 26.4 through
  2026-11-30, 26.2 (7509f97d), 25.7 (8445589e), 25.6, none past one round's noise (0.1 to 0.3).
- `tools/views/sky/sky-horizon-views.txt`: the horizon from the raft's height and the hilltop at noon and sunset;
  under a storm's deck at 15:30 toward the sun (the user's frame), a great storm, looking away, a great
  storm 15 km off in fair sky; the sun 7 degrees up under the deck (no rays) and under fair cumulus
  (rays).

## The setting sun under a storm's edge (B138)

When a deck is overhead but the sun's way is clear, the low sun shines in under the deck's edge
(`SkyCommon.hlsl`, `SunBreaksThrough`): the deck where the camera is (`DeckAt`), times the sun's way clear
(`1 - DeckTowardSun`, B127's three crossings), times a low sun (from 3.4 degrees below the horizon,
`BreakSetFrom`, to 17 up, gone by 24, `BreakHighFrom`, `BreakHighTo`), times no great storm's murk
(`1 - murk / MurkShieldFull`: at a great storm's heart none of it, B123). Fair skies are untouched (no deck
overhead). Where it is on:

- **The slot** (`Sky.shader`): toward the sun (`TowardSunLobe`, `((1 + cos)/2)^3` of the bearing off the sun's:
  0.42 at 45 degrees, 0.13 at 90) and where the deck does not go on far along the view (`beyond`, the
  deck's share in `DeckAlong`'s samples from 6 km out), the sky is not greyed or dimmed under the deck
  (B127's `DeckGrey`, the haze in front, the gloom's dimming): the clear sunset sky and the sun's disc
  show under the deck's edge. The cloud pass's air behind the clouds (`UnderDeck`) opens the same way.
- **The rays**: B127's cut by `DeckTowardSun` lets B68's rays through; nothing new.
- **The deck lit from below** (`Clouds`): the storm's shading from above (`StormShadeDepth`) is lifted by the
  break, so the deck near its edge takes the low sun; and its lower third takes a warm light from beneath
  (`BreakUnderGlow`, 1 times the sun at sea level, fading into the cloud by `exp(-BreakGlowThrough * od)`,
  0.15, with the cloud toward the sun, by half the clouds' phase).
- **The haze in front** (`Sky.shader`): over cloud near the sun, the sun's light scattered by the air in
  front (`BreakHazeInFront` 0.6, a phase of 0.8 scaled to 1 at the sun), times the rays' bands.
- **The sea** (`Sea.shader`, `SunWayLight`): the sun's light on the water and its glitter take the weather
  where the sun's line from the water crosses 700 m over the cloud base (`SunWayAbove`, at most 60 km off),
  with a sun under about 17 degrees and no murk; it only ever brightens (never darker than the weather
  overhead). So the water under the deck catches the path of light from the gap.
- `tools/views/sky/sky-break-views.txt`: a middling storm (0.5) held over the eye in damp air, its edge a few km off,
  from the raft and the hill at sunset and an hour before, looking up, looking away (B127's grey stays);
  under a full great storm (the deck everywhere) and a great storm held over the eye (its heart), none.
  The sea's picture of the sky lags a view in `views/sky.mjs`, so the closed views come first.

## The air (B166)

**Where the air's sums live (R15):** in the air's own module (`air` in `tools/work/modules.txt`, using only the
world; its core tests `core/Tests.Air`): `Air.cs`, `FarHaze.cs`, `Atmosphere.cs` and `AtmosphereTables.cs`,
`AirShown.cs` and `CloudShadowsShown.cs` (the one writer of each of their globals), `Air.hlsl` and `CloudShadow.hlsl`. The
sky makes the air and the far view writes it, each using the air's module; the far view asks the sky for nothing.

One owner of the haze: `Air` (`Scripts/Air/Air.cs`, plain C#, in the core; `AirTests`) is the air between the eye and
what it sees, made once a frame by the sky (`Sky.AirHere`, at the end of `ShowFog`) from the weather where the camera
is: the clear haze (`Air.Clear`, 0.0011, the scene's own), the weather's thickening (`Thickened`: up to 4 times in the
dark and in rain, its added haze halved since B242, `SeeFurther`), a fog bank's look and density (`SkyFog`, below), the storm's murk, the far air's reach (`ReachIn`:
60 km in dry air to 18 km in damp since B242, twice B166's) and the colour the haze greys toward (`Grey`, by the fog's look). Under the water the
water's own colour and density stand in for it (`Air.Under`, from `Underwater.Showing`, `Level`, `Density`).

`AirInPlay` (added to the sky's object at run time, `[DefaultExecutionOrder(1000)]`, late in each frame, in and out of
Play mode) takes the air from its maker (`IAirMaker`, which the sky fills as it is enabled: the far view never names the sky,
R15) and hands it to `AirShown`, the only thing that writes it into the drawing: `_Air` (`Air.hlsl`, below), `RenderSettings.fogColor` (the
colour every shader greys toward) and `fogDensity` (URP's own fog, for the Lit things only), `_FogLook` and `_StormMurk` (the
global and the skybox's). Nothing
else sets them: before B166 three components wrote the fog's density each frame (the sky twice, the fog, the water,
each keeping and putting back the others' value) and the forest island's far drawer set the far air for the whole game.
Out of Play mode the Editor's view now takes the same air as play (the thickened haze too), not only while a camera
draws. `node tools/views/sky.mjs <folder> <views> --air` writes `air.txt`, the air each view was drawn in to the last bit, to
compare two runs; a views line's `fog=<0 to 1>` holds a fog bank over the camera (`Sky.heldFog`).

**One model in every shader (B167).** `Scripts/Air/Shaders/Air.hlsl` (was `FarAir.hlsl`): what is left of a shape at a distance is
`AirSeen(d) = exp(-d / reach) * exp(-(extra * d)^2)` (`_Air` = 1/reach, extra, where far shapes are drawn nearer, `Reach.DrawnAt`); under the water it is the water's own `exp(-(density * d)^2)`. `Aired` and
`AiredBy` draw a colour toward the air's (`unity_FogColor`) by it; `EarthBent` sinks a far shape by the curve of the
world (one radius, the pace's dial, B175: `_WorldShape` from `WorldShapes.Now`, read by `WorldBend` and `WorldShell`, also `SkyCommon`'s `Earth`; `islands-and-land.md`, "The world's radius"). **Everything drawn in the world bends
by it (F27):** the sea, the land and the far view by `WorldBent` and `EarthBent`; since F27 the lit things too (the
building kit and so the boats, the players and the village; the sail; the city's test ground) by `Materials/Shaders/KitBent.hlsl`
(`KIT_BENT`: URP's own vertex for a pass, its clip position made again by `BentClip`), the palms by bending their
object position before URP's vertex, and the bolt, the fog wall, birds, fish, spray, smoke, flames, coals, the chart in
the hand, the hull's mask and the city's windows, doorways and people by `BentClip`. The shadow pass is left flat: its
casters and the places that read it are both where the world is flat, so a shadow falls where it should. The camera
culls where the world is flat: a thing whose flat place is just over the top of the view, by no more than the drop's
angle at its distance (d / 2R: 0.29 degree, about 3 pixels, at 6 km on a 600 km world), is culled while its bent
place would show. Raising the culling frustum by that angle (`Camera.cullingMatrix`) moved URP's shadow cascades
with it, and with them every near shadow (the palm and beach golden views moved, a mean delta E of 3 to 7, F27), so it is
left flat. The lint holds it (`tools/work/rules/far.mjs` `unbentFindings`): a thing placed on the screen by
`TransformWorldToHClip` or `TransformObjectToHClip` unbent, or by URP's own vertex, fails, but the passes over the whole
screen or into a texture (`unbentKept`). Measured by `tools/views/far/f27-bend-views.txt` and `tools/views/pole_bend.py`:
a kit pole's top against a block of the island's ground beside it at 1, 3 and 6 km. Every shader of ours draws by it in place of URP's `MixFog`: bird,
fish, grass, the ground, reef, spray, footprints, smoke, the fog wall, the sea, the far island, its cap, its rain and the
forest's trees. Since F08 the lit things too (the building kit, so the boats and the village; the sail, the palms, the
players' hands and sleeves, the bilge water, heaped sand; the city's doorways and test ground) take the air by
`Air/Shaders/AiredLit.hlsl`'s `AiredOrSceneFog`, and no material of the game is URP's Lit (`tools/check/one-air.test.mjs`);
URP's fog, its density matched to the air at `Air.LitMatchedAt` (1.5 km), is left only where no air is written (`_Air` 0:
the workbenches and the city's test ground, which have no sky). Before, a white pole at 5 km took 2.5 times the haze of
the land beside it (`tools/views/far/f08-pole-views.txt`, `python tools/views/pole_haze.py <take>`: each pole and land block
at 1 and 5 km against its own at 100 m, fair and grey, noon and sunset; delta E 5.7 to 7.0 at 5 km before, 3.1 at most after). Rain and fog hide a
shape as the scene's fog did (within 0.04 of it, `AirTests`); the sky's own murk and fog (`Sky.shader`) are as they were.
`Air.Seen(d)` is the same model in C#. Since B168 every island has a far shape (`FarShapes`, `islands-and-land.md` "How
far things are drawn"), drawn until the air leaves less than 1/255 of it (`Reach.AirSeenTo`); B167's fade-out of the
islands with none is gone.

## The far haze (F02, F25, D20)

**One colour for the far distance on each bearing, and it is the sky's own (F25).** The sky over the line and the
far haze under it are one sum, `SkyOver.hlsl`: the air on a bearing (`Atmosphere`), the cloud deck along it and the
haze under it (`DeckAlong`, `HazeUnderDeck`), the gloom where the eye is, the clouds and the rain laid in, the sun
breaking through, and a fog's and a storm's murk (`SkyAirAt`, `SkySeen`). The skybox (`Sky.shader`) draws every pixel
over the line with it; the cloud pass (`CloudFeature`, `CloudPass.shader`'s `Line` pass) draws it each frame on a ring of
`FarHaze.Ways` (256) bearings `FarHaze.OverTheLine` (0.003 rad) over the line (`JustOverTheLine`), the clouds marched
`FarHaze.CloudLooks` (4) times at fixed starts and averaged, with no sun disc, moon or stars, and the fog and the murk
greying toward the weather's grey (`_HazeGrey`, `Sky.FarHazeNow`: the old fog colour's sum, greyed by the fog's look)
where the skybox greys toward the haze itself. The ring is read back (`AsyncGPUReadback`, a frame or two late) into
`FarHaze` (`Scripts/Air/FarHaze.cs`, plain C#, in the core; `FarHaze.Drawn`, which takes only a whole ring of colours);
until it is first drawn it is the horizon's light all round. So the far clouds that stand on the line (F24) are in the
haze on their bearing, and the sea, the far islands and the fog wall under them meet the sky over them. The gloom and
the wet where the eye is are the sky's (`Sky.Gloom`, handed to the shaders as `_SkyHere`), not worked out again in
the shader.

**The air is held under white (F30).** The sky's exposure (`Sky.Air`'s `adapt`) brightens everything as the horizon
dims after noon, so on its bright bearings the air just over the line went past white (1.2 at 16:00 in fair air): the
clouds and the haze that fade into it burnt out to a flat band (255 with no glow, a flat 208 through the glow's
post-processing), which the horizon set's blank-block rule caught at 6:18, 10:00 and 16:00. `Atmosphere` now holds
the air's own colour under white with a soft shoulder from 0.8 (`UnderWhite`, `AirShoulderFrom`), its largest channel
eased toward 1, so the band keeps its colour and the cloud shapes down to the line; the sun's disc is added after it, and
the low sun's disc takes its brightness from the air before the shoulder (`SinkingSun`'s `glareUnheld`), so it still
glows. The glow round a rising or setting sun in the air is calmer than before.

**The clear sky deepened upward (#1519, on by default since 2026-12-22, the user's choice; `-sky-flat` turns it off, `-sky-deep <s>` sets its strength).** Measured against the reference video, our clear sky had its hue (about 215) but was brighter everywhere and flat from mid sky up (0.62 to 0.70 in sRGB, palest straight up) where the reference deepens and saturates upward. The air's sums are not the cause: at noon the top is about half as bright as the line, as it should be; drawn straight (linear, then sRGB) a fall of 2 to 1 shows only as 0.95 to 0.70. `SkyDeep` gives the sky the contrast an eye or a camera set for the bright line gives it: a colour darker than the mean horizon is taken down by its share of the horizon's brightness to the power `Darkening` and its channels spread apart by `Richening` as it falls, so the band on the line stays and the top goes a deeper, richer blue (fair noon, high in the frame, 0.63 to 0.42 brightness, 0.48 to 0.62 saturation). Since it is done in `Atmosphere()` the reflection probe, and with it the scene's light from the sky, moves with it, and `Sky.Air` deepens the clouds' light from the sky the same way, so the sea and the land darken only by as much as the sky's own light (the sea at noon 0.52 to 0.46). It fades out with the sun below the line. Sheet: `unity/Builds/pictures/1519/round1.jpg`.

**Clouds at a low sun (686):** a heap after sunset is lit as one body (`GlowOnCloud`, `Dusk*` in `Afterglow.hlsl`), never by a light on its thin places alone, which draws a rim round every fold. While the sun is
low every cloud's edge is a wide thin rag (`RagAt`, `Rag*` in `BrokenOvercast.hlsl`), paid for by longer steps; by noon and moon it is nothing. `docs/research/looks/clouds-at-low-sun/`.

**The looks are the game's own (D65, the user, 2026-12-23):** every look below, the sea's four (`-sea-blue`, `-foam-torn`, `-sea-glow`, `-under-clear`), `-afterglow`, `-moon-silver`, `-fog-drifts`, `-evening-light`, `-leaf-light` and `-shade-kept 0` are drawn with no switch,
each at the strength it was judged at; a look's own switch and number still win (`-sea-glow 0`), `-not sea-glow` leaves one out and `-not all-looks` gives the sky and the sea of before. Where two of them meet and what was done there: `../Assets/Boat/Scripts/Sky/CLAUDE.md`, "Where two looks meet".
The sheets: `docs/research/looks/all-looks/` (`sheet.jpg` fourteen views and `most-seen.jpg` eighteen common ones, before and after the common skies were opened; `an-evening.jpg` ten skies as an evening gives them, all off over all on; `views.txt`); drawn again with no Unity by `--looks all` of `tools/sky-bench` and `tools/sea-bench`.

**The reference video's clouds, made as experiments behind switches and on by themselves since D65 (the detail and the constants in `../Assets/Boat/Scripts/Sky/CLAUDE.md`).** Each is judged on a sheet beside the user's reference frames (kept on the PC only, never in the repository) and came in by the user's word. `-cloud-fluff` (#1518): fewer, larger heaps cut into cauliflower lumps, lit on top and grey under; round three took out the blocky steps and the slats on far heaps (the billows faded by the march's step, the empty air strided 1.5 steps, not 2.5) and holds the frame-to-frame jump within 1.3 times of off by keeping more of the last frame. `-cirrus-combed` (#1491, drawn anew in #1518, on since D66): the high thin cloud as fields of fine curved threads in one or two loose bands, none on a fair day, a veil the day before a front. `-cloud-gold` (#1526): the clouds orange-gold in a sun under about 7 degrees, fading out by 20, the lit tops held under white so they stay gold, not cream; storms keep their grey. `-cloud-rim` (#1492): looking toward a low sun, the heaps' thin edges rimmed bright and their bodies dark; gold-white under `-cloud-gold`. `-cloud-sea` (#1490): from above the clouds' base the clouds below the horizon are drawn over the sea, so a flight over a broken deck shows a sea of cloud (golden under `-cloud-gold`); without it they are not drawn below the line at all.

**The clouds take the sky's light as the sky is drawn (B428).** The sky is drawn brightened by `adapt` twice (in
`_SkyExposure` and in `_SunColor`), and the clouds' light from the sky (`_AmbientTop`, `_AmbientBottom`, `Sky.Air`) now
takes it twice too; before it took it once. At noon `adapt` is 1 and nothing moved. Once the sun had set, `adapt` rose
toward 8 and a small low cloud in the Earth's shadow, lit by the sky alone, went nearly black: (67, 50, 61) against the
sky's (206, 141, 158) with the sun 3 degrees down. It now reads near the shadow's band behind it: (159, 125, 150).
Pictures: `tools/views/sky/b428-dusk-cloud-views.txt`.

**The Earth's shadow at dusk (experiment #1177).** Looking away from the set sun, a grey-violet band lies on the line
with the pink belt over it, rising as the sun sinks, from the air's tables alone; the sky table and the march it replaced
(R44) agreed within 1 of 255 there. `hz-1812-east` in the horizon set keeps it.

**How the frame ends** (each in `../Assets/Boat/Scripts/Sky/CLAUDE.md`): the sky's air from its small table (`SkyTable`,
X47, the one way since R44), our tone curve (`ToneCurve`, #1113; the others it was tried against came out in R39) holding
the brightest channel under white before the glow, the glow the only post-processing (`GlowShown`, X36, B420;
`-no-glow`), and the green flash (`GreenFlash`, #1176, on since X48, its hold and brightness fixed numbers since R44;
`-no-green-flash` turns it off).

`AirInPlay` writes the ring with the rest of the air as `_FarHaze` (under the water every bearing is the water's
colour), and the ring's mean is the scene's fog colour (`Air.Hazed`, `RenderSettings.fogColor`, so `unity_FogColor` is
`FarHaze.Mean`): the one colour URP's Lit things haze toward. `Air.hlsl`'s `FarHaze(direction)` reads the ring as
`FarHaze.At` does (`FarHazeShaderTests`, the shaders against the core), `AiredToward(colour, place)` hazes toward it, and
since F25 `Aired` is `AiredToward`: near land (the ground, grass, the reef, the forest's trees, a fading person) greys
toward the haze on its own bearing, not the ring's mean. Since F02 the far islands and their cap, the forest's far rain
and the fog wall (its grey from the haze behind it, `_FogWallBright`) ask it. The sky's rain does not: the ring is drawn
from the sky's rain, so the rain asking it would feed the ring into itself.

The picture check (F25): `node tools/views/views.mjs tools/views/far/sky-haze-views.txt <folder>` (the sea not drawn, so
under the line the sky draws the haze; 8 yaws by 4 hours by 3 weathers from 300 m off the dock), then `python
tools/views/far/sky_haze.py <folder>`: the sky 2 to 4 pixels over the line against the haze 2 to 4 under it at two
bearings a picture, the worst by weather, limit 6 of 255. `FarHazeTests`: the ring taken whole, a half-made or broken
one refused, the curve between bearings, the mean, under the water. Lint (`tools/work/rules/far.mjs`): `unity_FogColor`
is read only in `Air.hlsl`; a number (not a whole count under 1,000) typed in both `FarHaze.cs` and the sky's shaders
fails (`twiceFindings`).

## The clouds before land (brief 346)

Off, and costing nothing, until somebody raises a mountain higher than the clouds' floor (1,500 m) and says so: `sky.Raise(MountainCloud.Of(place in the world, how far its land reaches, height of the ground by metres
from its middle))`. `TownInWorld` does, for a town over the clouds (`-town peak-hanging`), before the sky's first frame. A player's build has the shaders only when made by `tools/make/build.mjs --mountain` (`VariantsMet`; the Editor has them). Then:

- **When** (`CloudsBeforeLand`, plain): within 117 km (the lid's 55 and the 62 a cloud is seen) the keyword `SKY_MOUNTAIN` is on; with the mountain also over the curve and in the picture, or the eye within 9 km of it, the clouds
  before solid things are marched and laid.
- **The order of the picture:** the sky's clouds are traced before anything is drawn, as ever (nothing in them knows of land). Then all that is solid, URP's copy of its depth, the skybox; then `CloudsBeforePass` (before the see-through
  things): Trace, Resolve, Lay. Then the sea and what is see-through, then `CloudPass.shader`'s Over (the sea of cloud from above). So smoke, flames and spray are drawn over the cloud laid on the rock behind them, and get none of their own.
- **Who lays which cloud:** where the solid thing stands inside the clouds' layer, Lay; where it stands beyond all cloud of its look (the sea under a town in the sky), Over with the sky's own clouds, already marched. With the keyword Over's
  depth is where the look leaves the layer, not where it enters.
- **The edge:** a kept place holds, beside its cloud, how far its look went, where the cloud began and ended and how far off it is seen. `CloudUpTo` brings it to another distance by the law the light follows (as much lost in each metre), in the
  Resolve (what was kept, brought to this frame's look) and in the Lay (four places, weighed by how near their distance is). Lay is drawn with `ZTest NotEqual` at the far end, so with four samples a pixel the sky's samples of an edge are left alone.
- **Past 7 km** land is drawn squeezed onto a ball of 7 km (`EarthBent`), so its depth says nothing: there the look is walked over the mountain's own ground (`_MountainGround`, 192 by 192 heights, laid 4 rows a frame).
- **The steps:** from 1.5 m at the eye, a tenth longer each metre, to the march's own; the last one cut at the rock; no blind first stride. Within 25 m of the eye the belt is 13 times as thick, so one sees 10 m in the thick of it; gone by 90 m.
- **The lid** (`CloudLid`): a fair heap's top `h` becomes `0.056 (1 - exp(-h / 0.056))` of the layer, never over 1,950 m; whole within 22 km of the mountain, gone at 55. Storms go through it. The ceilings come down with it.
- **What the mountain wears** (`MountainCloud.Wears`): the belt by the damp there (from 0.2, whole at 0.5) and the wind; a cap in a strong damp wind (10 to 13 m/s, the belt then a quarter), a banner in a strong dry one (8 to 13), as a plume on an ordinary day is taken for smoke; the rain under the belt from a damp of 0.55.
- **The belt is a flat sheet, never a ball** (`MountainCloud.hlsl`, `BeltAt`): its floor level at the clouds' floor, 340 m thick and gently heaped, thicker before the wind, falling away behind, 1.1 km beyond the mountain before the wind and beside it, 3.3 km and torn behind it, up to half as much again when it is damp (`_MountainDay.x`).
  From 25 km a thick cloud on a narrow mountain is a mushroom cloud, and nobody can unsee it (brief 393). Its own daytime cloud (`LandClouds`) is left out.

Pictures and numbers: `docs/design/studies/clouds-before-land/README.md`; `tools/peak-bench/README.md` draws them.

## Fog as it looks (B66)

`SkyFog.cs` (the sky's part), drawn from how far the weather says you see
where the camera is (`Sky.SeeHere`, `Fog.SeeFar`; `weather-and-storms.md`):

- **Since B242 (the user: "way too much fog"):** clear and grey days and a storm's dark see twice as far (a dark
  shape half lost at 41 km on a dry clear day, 12.5 km on a damp grey one, 457 m in a storm's dark and rain, against
  21 km, 6.2 km and 229 m before); a fog's haze and edges are drawn from twice the clear air's distance
  (`Fog.DrawnSee`, `DrawnFurther`): its haze sign half loses a shape at about 1 km, not 400 m; half way in at 353 m,
  not 212; its thickest is still `fogSee`. A fog's edge is thinner (`Fog.Rim` 300 m, was 100), and a fog site
  within the home waters (`homeKm` and half `homeFadeKm`) rests every other period (`Fog.RestsNearHome`: the village
  0.45 of the set rate, was about 0.8). `SeeFarTests` (core) keeps the old model beside the new;
  `tools/views/far/see-far-views.txt` the pictures.
- **How thick:** the fog's share (`Sky.ShareOf`: 0 in clear air, 1 at
  `fogSee`, on B60's log scale) is followed over half a second, and its look
  is the share to the power 1.5 (`LookOf`; the haze's 3 km share of 0.35
  draws 0.2). The distance drawn (`SeenAt`, `FogSeen`) goes from the clear
  air's own (the scene's haze, 1.6 km) to `fogSee` along the same log scale,
  and the scene's fog (exponential squared) is set so a dark shape's
  contrast falls to 5% there (`Told`, 1.73 over the distance). The scene's
  fog is the larger of that and the weather's own haze (rain, dark).
- **Its colour:** the scene's fog colour goes toward a flat grey of the same
  brightness as the look grows; the sun's light is cut by the fog over it,
  `exp(-depth / sin(sun's height))` with `depth` `SkyDepthInFog` (3) times
  the look cubed (`SunThroughFog`), so by day the light is flat and comes
  from the grey sky.
- **The sky** (`Sky.shader`) is mixed toward the fog's colour by the same
  depth along the view (`_FogLook.z`), so the sky closes over in fog, its
  horizon softens in the haze, and the sun shows as a pale disc. In clear air
  the depth is 0 and nothing changes.
- **What is lost as a shape:** the flames' specks (`Flame.shader`), the smoke
  (`Smoke.shader`) and a fire's light on the water (`Sea.shader`) fade with
  the fog's added density (`_FogLook.y`, `FogAdded`: the part above the clear
  air's, so nothing changes out of fog).
- **Lights glow** (`Village`): the fire's glow (`GlowThrough`, `GlowAt`:
  the look times `exp(-distance / (GlowReach * FogSeen))`, `GlowReach` 2.5)
  is drawn round it as a blur `GlowWide` (0.08) of the distance across, and
  so is each burning torch's (half as bright, 0.6 as wide). The glow's
  material (`_FogThrough` 1) is not faded with the shapes.
- **The grey wall** (`FogWall`, `Boat/Fog Wall`): while a haze is up where
  the camera is (`Sky.BankHere.haze`), or from clear water while a fog's bank lies within 4.5 km (B111, `Fog.Coming`,
  asked once a second, `ComingEvery`: the lattice's nine nearest banks, each plan's drift, within `Fog.BankSeenFrom`),
  32 ways round it are each searched out to 4.5 km for fog (`Fog.At`, two ways a frame), and a band 80 m high
  stands on the water where the fog first reaches 0.5, in a grey a little
  darker than the fog's (`WallBright`), hazed by half the scene's fog
  (`WallHazed`), with ragged tops. It fades as the fog closes in round the
  camera (by the look). `Sky.WallAt(way, out far)` reads it. Its sides and top fade (B352: in C72's film at dusk the
  wall stood as a grey slab with a hard vertical edge where one way's wall met the next's at another distance, the
  segment between them running toward the eye): a way's thickness is spread a quarter to each neighbour, a way whose
  neighbour's wall stands at under half its distance fades out (`SideFaded`, `SideSpread`, `SideFarApart`), and the
  band thins over its upper two thirds (`FogWall.shader`). An eye standing in the fog (`FogHere` at 0.5 or more) has the
  wall close round it at its nearest in every way (B356): before, each way looked for the wall from 80 m out, so a way
  leading out of the fog found none, and as the raft sailed in, the sunset sky stood in the grey as a bright upright
  band (28 of 255 over the fog beside it in B352's film's frame 1174; none after).
  Its top is ragged only where it stands well off the eye and over it (F36, `FogWallLook.Ragged`: none within 60 m,
  all of it from 240 m; less as the eye rises from half the wall's height, none at its top or over it; one sine
  of 11 a turn, the 29 and 67 dropped): from 30 m over Mawas's quay, in the bank, the ragged line stood as tall blurred
  vertical columns over the sea, 9 to 14 degrees apart, a column spread of 9.6 of 255 (the user's "blurry vertical
  lines scanning across"); now the wall close round the eye stands WallHigh all round and thins by height alone.
  Seen from kilometres off it stands taller (B111, `FogWallLook.Tall`: as it stood within 800 m, 2.5 times it from 3 km)
  and its foot sits on the curved sea (`IWorldShape.Drop`), so from 3 km a soft-topped grey bank lies along the line
  with the sea and the far isles behind it lost in it; at 1 km and 300 m it fills more of the line, at its edge it is
  a grey wall and inside it the fog's own look (B66). It moves as the fog's edge does: it is drawn where `Fog.At`
  says the fog is. `measure/weather/fog.mjs bank <folder>`: the series, 3 km, 1 km, 300 m off, at the edge and inside.
- **Bench views** (`BenchViews`): `fog-sea`, `fog-island` and `fog-night`
  hold a fog at its thickest (`Sky.heldFog`).
- `node tools/measure/weather/fog.mjs tell`: a fog brought over the raft and held at its
  thickest; a dark post on the sea at 20 to 200 m, its contrast against the
  fog beside it, and where it is told (5%) against the setting.
  `measure/weather/fog.mjs glow`: the raft set 40 to 320 m out from the village's fire, lit,
  and how much brighter the glow is than the fog round it.
  `measure/weather/fog.mjs shots <folder>`: the grey wall coming, the village and the sun in
  it, the fire through it at night.
  `measure/weather/fog.mjs sounds`: steering by sound (B67), the surf 150 m off the home reef on four
  bearings, a crew mate's horn at 100 m and the village's fire at 300 m, each sound's level over the rest
  and its bearing. `reef`: the surf in a held fog at 150, 300 and 700 m in a calm and a 1 m swell.
  `bell`: the dock's bell's stroke at the same, then the raft brought home by ear from 300 m on five
  bearings (moved toward the newest stroke heard over the rest).

## The Editor's view out of Play mode (B58)

It draws as the game does. Out of Play mode nothing ticks but when the scene
changes, so these are set up for each Game or Scene view camera as it is drawn
(`RenderPipelineManager.beginCameraRendering`, edit mode only):

- the sea's mesh and waves follow that camera (`Sea.DrawnFor`), with the wind
  the weather gives there (`Sky.WeatherAsPlayed`) and the remembered sea;
- the nearest island's depths to it (`Islands.DrawnFor`);
- the sun turned, coloured and dimmed and the haze thickened as in play, for
  that draw only and put back after it (`Sky.ShowAsPlayed`, `PutBack`), so
  nothing in the scene file changes;
- the ambient light from `DynamicGI.UpdateEnvironment` and a hidden sky probe
  like play's, redrawn every 5 s of the Editor's clock
  (`Sky.EnvironmentAsPlayed`);
- the cloud shadows, worked out once every 5 s of the Editor's clock (reading
  them back from the graphics card asks the Editor for another update, so
  doing it at every update made an idle Editor draw without end), and the
  clouds traced 32 times a draw as play's history would build them
  (`CloudFeature`).

The sky probe needs the realtime reflection probes on, and turning them on
marks the quality settings changed. `Sky` turns them on once and leaves them
on (Play mode does too) and clears the mark then; `Editor/SkyBeforeBuild`
clears it again before a build, so a build does not rewrite
`ProjectSettings/QualitySettings.asset`. An idle Editor out of Play mode draws
no frames. `tools/views/editview.mjs` fails now and then on its first run after a
recompile (blocky clouds, the sea without its sky): run it again.

In play the probe takes a new picture of the sky every 2 s, and what the water mirrors and the ambient light go over to it in 1.4 s
(`SkyMirrored`, the kernel `GoOver` of `SkyAmbient.compute`; `SkyAmbient.Onward`): taken over at once, the sea grew a sixth darker in one frame
under an eye flying fast through clouds. A second probe does the showing: a texture of ours
handed to the probe that takes the pictures is destroyed under us, and a cube map is written by way of a six-slice array, for a compute shader
cannot write to a cube.

## The sun's shadows near (C150)

- **The PC's pipeline** (`Assets/Settings/PC_RPAsset.asset`): the sun's shadow map 4096 (2048 before), four cascades
  (two) within the same 50 m, split at 4, 12 and 25 m (`m_Cascade4Split` 0.08, 0.24, 0.5; before one split at
  12.5 m), depth bias 0.1, normal bias 0.3 (0.5), soft shadows high. So a part a hand wide (an eave's fringe, a door
  post, a sill) throws a sharp shadow on the wall beside it within a few metres, where it was a soft smear. Game-wide.
- **Seen** (C150, PC, `measure/city/ground.mjs <folder> --biome valley-quarter --only cot-3m,cot-5m,cot-15m,cot-raked
  --game-shadows`: the test ground's cottages with the game's own shadows, not the tool's 300 m; before and after in
  `unity/Builds/pictures/C150-shadows/`, not in git): at noon the eave's shadow at 5 m a crisp band with the thatch's
  fringe in it, the posts' shadows sharp on a raked wall, the thatch's courses deeper at 15 m. Not seen: a sill's own
  shadow in low raking sun (the golden hour's sun is behind the eye there).
- **Cost** (`measure/bench.mjs` at 2560x1440, one round each, before and after): every view within its line; 1 to 9%
  fewer frames, the most under the forest (249 to 226 fps, about 0.4 ms) and the village at night (316 to 292). The
  golden views: 22 as approved, the sea's two flaky ones moved (T136).
- **A sill in raking sun** (`ground.mjs ... --hours raking`: the test grounds' third light, the sun 6 degrees up and
  85 degrees round from behind the eye): the quarter's cottage window and sill throw a sharp shadow on the wall with
  the cascades above, so screen-space contact shadows (C150's step 3) were not added.

## Gotchas

- **`Sky.mat` no longer drifts** (T27): the sky sets `_CirrusCover` on it every frame, and a scene rebuild saved
  that (0.3 in place of 0.85); `Editor/SkyMaterialKept.cs` puts the file's own value back before it is saved.
- **A shader array keeps its first size:** Unity fixes a global array's
  length the first time it is set, until the Editor restarts (a warning in the
  console, "exceeds previous array size"). After growing one, rename it.
- **A shader that will not compile draws magenta** and says nothing in the
  console: ask `ShaderUtil.GetShaderMessages`.

## Checks

- `node tools/views/sky.mjs <folder> [views file] [--keep]` (Play mode stopped when done unless `--keep`, T09; a view with no `world=` drawn at the radius a new game gets, `WorldShapes.NewGameKm`, 2,000 km since F01, T27): the only way to judge
  clouds. It reimports the sky shaders (printing their errors), starts Play
  mode, fixes `GameClock.Source` and `Sky.hour` for each view of
  `tools/views/sky/sky-views.txt`, waits 90 frames for the kept clouds to settle and
  captures the Game view. Compare its sheet before and after a change.
  A view's weather can be a storm held exactly so far off on a bearing from
  the camera, at its height (`storm=<km>@<bearing>:<size>` among the fields,
  `Storms.Hold(..., there: true)`, the storm sites moved with it):
  `tools/views/sky/sky-storm-views.txt` (B122). A flash can be held too
  (`flash=<km>@<bearing>`, `bolt=`, `flash=off`; `tools/views/sky/sky-flash-views.txt`, B126).
  `tools/views/sky/sky-dawn-views.txt` holds the rays' views (B62): three mornings at
  sunrise and sunset with an altocumulus field, one looking away from the
  sun, the start's cirrus at sunset, and three at noon.
  `tools/views/sky/sky-rays-views.txt` (B68): the first of those mornings from 10 km
  west, the field between the eye and the sun, at 2 degrees below the
  horizon and 2, 5 and 10 up, the second morning, looking away, under the
  field itself, and two at noon; and (B70) a sky full of cloud (`full-*`:
  the damp air's cumulus all round, the field above and toward the sun, a
  high veil and cirrus) at 2 below, 2, 5 and 10 up. Play mode left running
  by `--keep` slows a bench: stop it first.
- Clouds that jump (B129): film a still view with the clock stepped one
  physics step a frame, every frame, and measure the change from frame to
  frame over the sky, the worst 24-pixel patch of a 480 by 270 picture
  against its median; a step every 0.5 s of game time means the bakes. A
  bird or the village smoke in the view makes peaks of its own; lightning
  makes the biggest (keep it off: `Lightning` disabled, `_FlashColor` 0).
- `node tools/measure/weather/storm.mjs glow <folder> [--hours 15,21]`: how much a flash
  brightens the sky (B78). Lightning off and the clock held, a flash set by
  hand at full light 3 km off in the forced storm, and at the middle of a
  storm held 20 km off over the open sea; for each, looking away from it,
  toward it and up, the mean of the picture's top 45% (the sky) and of its
  lowest band, 3 to 8 degrees up (the far sky), unlit, lit and unlit
  again (the last says the noise), and the pictures.
- `node tools/views/editview.mjs <folder> [--clock 600]`: opens the scene afresh
  with the clock held, takes the Game view from the scene's camera
  (`edit.png`), then the same camera, clock and hour in Play mode twice, 30
  frames apart (`play-1.png`, `play-2.png`, the boats and the fires' smoke
  hidden), and prints how far the clouds and the sea's colour differ and the
  drawn sea's highest point in view against the waves' highest crest.

## The shade's colour (C149, the user's wall-shadow pair)

Open shade is lit by the ambient light alone, which in play is the sky probe's cube projected into spherical harmonics
(`SkyAmbient`, `SkyAmbient.compute`). The cube's lower half is the far haze, as bright as the horizon, so a wall in
shade took as much light from below as from the sky and read as the lit wall's own colour, only darker. The haze under
the horizon now counts at `SkyAmbient.Below` (0.15) of its light, and the whole is brought back to the brightness it had
(`Kept`, by the first number's luminance), so a room is no darker: open shade is lit by the sky above, blue-grey at noon,
gold at dawn and dusk, beside the sun's warm side. The test grounds' low suns (`TestGroundLight.Golden`, `Raking`) take
a cool horizon fill to match. The Editor out of Play mode still lights by `DynamicGI.UpdateEnvironment`, without it.
Pictures: `unity/Builds/pictures/shade/` (r1-before, r2-after, `for-user.jpg`).

## The ground's shade (X46, experiment #1145)

The island's ground (`Land.shader`) and its grass (`Grass.shader`) take the screen's ambient occlusion on their sky
light, as the kit's walls, the sails and the palms already did (`Light/GroundShade.cs`, `Light/Shaders/GroundShade.hlsl`:
`GroundShadeAt`; the sun's light is untouched, its shadow already darkens there). On by default; `-no-ground-shade`
leaves it off to measure it. The renderer's occlusion radius is 0.8 m (`PC_Renderer.asset`, 0.3 m before), for every
shader that takes it: at 0.3 m the ground's shade was a crease a plank thick, at 0.8 m a soft pool round the foot of
the logs, stones, benches and the wreck's frame, most under an overcast sky, with no dark rims round posts or
silhouettes. Seen: `tools/views/near/x46-shade-views.txt`, `unity/Builds/pictures/X46/` (`r03/off`, `r03/on`, `r08/on`).
Cost (`measure/bench.mjs` at 2560x1440, two rounds): looking-down 304 fps off at 0.3 m against 299 on at 0.8 m, fog-night
209 against 204 (both under their kept lines on develop already); the full bench otherwise within its lines. The golden
views: none moved against develop's own take.

## The ice wall (W03)

The world's northern edge (W02's 120 km north to south) is a towering ice cliff, a limit to read and respect (D5). Plain
sums in `Scripts/Ice/IceWall.cs` (`core/Tests.Ice/IceWallTests.cs`), drawn by `Ice/IceWallDrawn` (laid on the sea by
`SeaPart`) in `Ice/Shaders/IceWall.shader`.

- **Where:** its face runs about `IceWall.Back` (900 m) inside `World.North` (56.1 km north of home's middle), in bays and
  headlands of up to 420 m and a ragged 90 m more, 110 to 210 m high with a jagged top, all fixed by the seed and the same
  each time round the world. The ice sheet runs back from its top.
- **Its signs, as it nears:** the sea greys and cools from 30 km off (`IceWall.Cold`, the sea's shader by `_IceWall`); a
  mist from 12 km off that closes toward its foot (`IceWall.See`, which the sky takes as the nearer of it and a fog bank's
  reach, `Sky.SeeHere`): at the foot 450 m when it lies thick and 9 km when thin, coming and going over quarter hours
  along it (`IceWall.Thick`, from the seed and the world's clock). Drifting ice and calving are W05.
- **Drawn:** a strip 64 km long round the eye's longitude, made again after 4 km along it, while the eye is within 50 km
  (`IceWall.SeenFrom`), a column every 2.5 m (5 before round seven) within 8 km of its middle and every 20 m beyond (`IceWall.ColumnX`). Round two
  (after the Ross Ice Shelf's front and Hubbard Glacier's face): the face is broken into seracs, blocks 7 to 130 m wide
  (`IceWall.PieceAt`) each with its own height, tilt, lean (some overhang), bulk and faceted face, a few peaked; about
  half the joins between them are crevasses 5 to 25 m wide and 20 to 120 m deep that cut the top down too; the top edge
  broken further at 9 m (`IceWall.TopAt`); a sea-cut notch 6 to 14 m deep under a 9 m lip at the waterline. Its paint
  (`IceWall.shader`, by `IceWall.hlsl`): weathered white grained ice, some blocks fresh glassy breaks, some greyer;
  thin dirty layers folded across the old blocks, dirty basal ice by the water, darker fracture columns, meltwater
  streaks; deep blue in the crevasses and the notch (the second texture coordinate: how far set back, and the block's
  own number); bluer in shade; snow on tops and ledges. **Brash** (`IceWall.Brash`): about 2,800 lumps, a few bergy bits
  5 to 13 m, on the water up to 300 m off its foot within 8 km of the strip's middle, drawn with the face, no collider.
  **Mist** (`IceWall.Mist`, `IceMist.shader`): five curtains 40 m to 4 km before the face, as thick and as tall (35 to
  235 m) as `IceWall.Thick` says along it, retinted every 2 s on the weather's clock (`IceFaces.WeatherClock`), the
  outer ones only where it lies thick, so it shows from 10 km off as a white bank at the wall's foot; aired as if a third
  as far so it stays white. Sunk by the world's curve and thinned by the air as the far islands are. **Solid:** its
  collider is on while an eye is within 4 km of it (`IceWallDrawn.NearSolid`), 1.5 km of face either side of each, so no boat passes it; the eyes are the camera's and each boat's this machine runs (`IceSolidNear`, #1380: a friend's boat run by the host far from its camera), and the drifting ice is solid within 320 m of each too.
- **Pictures:** `node tools/views/water.mjs <folder> 2 14 tools/views/far/ice-wall-r2-views.txt` (10 and 2 km off, its
  foot, close along its face and at its notch, from 400 m up, its mist from 10, 4 and 2 km, dawn, night); round one's
  `ice-wall-views.txt` also stands.
- **Not yet:** the colder light (only the sea and the mist cool) and cold water's danger; the falling and the floating ice
  came in with W05 (below).


### The ice wall, round three (W03)

- **The face** is painted and lit in `Ice/Shaders/IceFace.hlsl`, which the wall and its mirror share:
  - fractured facets (two sizes of Voronoi cells, each tilting the light its own way, a few marked by blue cracks);
  - vertical fluting at three widths, wandering as it rises;
  - shadowed hollows.
  All three fade with distance (`fwidth`), so the face does not shimmer from far off. A fifth of the big facets are fresh
  breaks, glassy and deep blue. Six dirty grey-brown strata, wavy and broken, run across it. The shade is bluer.
- **The top:** a snow cornice overhangs the face. In `IceWall.Strip` it is an undercut row under a lip that juts out
  1.8 times the old cornice, then a rounded top (`Rows` 20). The shader paints it snow from `SnowRow`.
- **The brash** is lumpy (`IceWall.Brash`: seven sides on four levels, tipped). Each piece is partly sunk, a third to
  half of its size under the water. About 3.5% are bergy bits 6 to 18 m across. Each rocks and bobs on its own swell in
  the vertex shader (`IceRocked`): the smaller the piece, the more it moves.
- **The surge** (`IceWall.Surge`, `Boat/IceSurge`) runs along the foot. Foam laces out from the notch as each swell
  comes in and drains back. Spray bursts up the face to about 11 m, each stretch of the face in its own time.
- **The mirror** (`Boat/IceReflect`) draws the strip's own mesh upside down under the sea's line. It writes the depth of
  the point where the eye's ray meets the water, so a boat before it hides it. It is strongest in a calm and gone by waves
  of about 1.3 m (`IceFaces.SeaHeight`, the waves' significant height, which the game fills from the sea). Ripples break it along the water,
  and it fades from 5 to 14 km.
- **Frame rate:** the bench view `ice-wall` runs only when named, from the foot at x 0. On 2026-12-13, at 2560x1440 on
  the PC with an Editor open, it ran at 283 fps (`fair-sea` 265).
- **Films:** `tools/views/far/ice-wall-r3-film-views.txt` (`views/views.mjs`) is a 3 km approach in a calm, at x -34000,
  where seed 1's mist is thin at the views' clock.

### The ice wall close up, round four (W03)

- **Near facets:** the big cells' tilt is halved and each bends a little across itself (`slab`), so no flat cell reads
  from 80 m. Two finer fracture levels come in as the eye nears: 1.9 by 2.4 m cells once a pixel is under about a
  quarter metre, 0.55 by 0.7 m under about 6 cm (`near`, `nearest`, from `fwidth`). Each tilts the light and marks its
  seams faintly blue. Both search four cells (`IceCellsFour`, points kept in the middle half of their cell), not nine.
  Upright bumps (1.1 by 2.6 m) and a fine grain add to them up close.
- **The strata** are 2.6 to 7.6 m thick (1.2 to 4.7 before), with sharper edges, and run on along the face for about
  70 m at a strength. The dirt is grainy within a band.
- **Pictures:** `node tools/views/water.mjs <folder> 2 14 tools/views/far/ice-wall-r6-views.txt` (200, 80 and 40 m off, and 80 m along the face toward the sun).
- **Frame rate:** a second named bench view, `ice-close`, stands 80 m off the face looking up. On 2026-12-13, at
  2560x1440 on the PC with an Editor open, the median of three: `ice-wall` 278 fps (281 at round three), `ice-close`
  278 (293).

### The ice wall close up, round five (W03)

- **Why it looked soft:** no texture is stretched over it and no anti-aliasing smears it (MSAA off, no post
  anti-aliasing, render scale 1). The round-four sheets were taken by `views/water.mjs` from the Editor's Game view at
  1280x720, half the screen's size, and the face's finest detail was smooth value noise near 0.35 m, with each facet one
  flat tilt.
- **The face's relief:** the fracture cells stand upright, as a tidewater face breaks (16 by 34 m, 4.5 by 12, 1.3 by
  3.6, 0.4 by 1). About half of each level's cells are bevelled at their edge (`IceBevelTilt`). The bevel is a few
  centimetres to 16 cm wide and never under one and a half pixels, so an edge is crisp near and does not shimmer far.
  Upright edges bevel most. Creased noise fluted upright (`IceCreased`, 25 cm by 1.2 m and 8 by 30 cm) adds relief and
  dark creases (`cavity`) once a pixel is under about 3 cm. The smallest cells' own tilts are a hint only, so they
  draw no net of polygons.
- **Glints:** fresh ice and a few of the smallest facets catch the sun (`IceGlint`, the wall only, not its mirror). They
  show looking along the face toward a low sun.
- **Less blotch:** the hollows' blue and the blotches are a third of round four's.
- **Pictures:** `tools/views/far/ice-wall-r6-crop-views.txt` through `views/views.mjs --game -views-saved --game
  2560x1440`: the build's own frames at 40 and 15 m, for 1:1 crops.
- **Frame rate:** on 2026-12-13, at 2560x1440 with no Editor open (an Editor left in Play mode by a picture tool held
  the graphics card at 86% and cost the bench up to a third), median of three: `ice-wall` 275 fps (round four 271),
  `ice-close` 272 (269).

### The ice wall, round six (W03)

- **Why it read flat** (the user, 2026-12-13: "looks fake and flat"). In black and white beside a Hubbard Glacier photo at
  1:1, the photo runs from 50 to 75 (its darkest 1%) to 245; round five never went below about 120, a narrow pale band.
  The wall cast no shadow at all: `IceWallDrawn` draws it with shadows off, its shaders have no caster pass, and the
  game's shadow distance is 50 m, far short of a 150 m face. Its shade was grey sky light on painted plaster, and the
  detail was painted on a smooth extruded wall.
- **Big shapes:** towers 10 to 40 m across (`IceWall.TowerAt`, 24 m cells with wandering edges) stand out or back up
  to 7 m (`TowerStep`) and rise or fall 14 m (`TowerTop`); two in five step back 5 to 10 m partway up (a tier).
  Crevasses keep their own depth.
- **Its own shadows:** `IceWall.Shelter` gives each vertex of the face how far its neighbours stand out within 45 m to
  either side and how far the face above it overhangs, as slopes (`uv2`). The shader (`IceSheltered`) shades the vertex
  when the sun is lower than that slope on that side. So a tower throws its shadow along the face and a tier or the
  cornice on the face below, as the sun moves, with no shadow map. `IceTucked` darkens the sky light in recesses.
- **Relief across the face** (`IceLumps`, three sizes: 2.4 by 8 m, 0.8 by 2.1 m, 0.26 by 0.62 m): each lump is a
  domed, tilted block standing up or sunk against its neighbours, a third of the edges a sharp V groove with a ragged
  width. The step to a higher neighbour shadows it when the sun is beyond, worked out on the spot from the two blocks'
  heights; grooves and lower blocks lose sky light. A few blocks are deep holes. Ragged upright gashes wander down the
  face. The round-five bevels, creases and straight blue crack lines are gone.
- **Light:** the shade is blue and saturated and ice in shade takes a bluer body; light glows blue from the grooves and
  the lower face in shade (`thin`); sky light follows the relief (up and sun-side facets brighter), so shade keeps its
  shape.
- **By region:** smooth blue wet slabs, shattered white and dirty grey stretches, each tens of metres across; within
  them the big blocks are white, grey, pale blue or blue.

### The ice wall, round seven (W03)

- **Why it read as mud** (the user, 2026-12-13: up close "cracked mud, dried clay or crazed plaster, too dark and
  blue"). An even network of small plates, each with a bright rim, and a shade too dark, too blue and too narrow (spread
  16 at 1:1 against the photo's 37). The face also stands nearly edge-on to the sun at the game's latitude (15 degrees),
  so most of it is lit by the sky; a sunlit crop is a tower side or ledge that faces the sun.
- **Blocks of mixed size, melted round** (`IceLumps`, one level, 3 by 8 m): every block blends with all nine around it
  (`exp` weights by each block's own softness, the slope from the weights' change worked out exactly), so a block is a
  rounded, tilted mound that runs smoothly into some neighbours and meets others in a crease; many look like one bigger
  block, so the sizes mix. Only a tenth to a fifth of the upright edges are deep dark cracks; a few blocks are holes.
  The search is nine cells (four gave the wrong second neighbour and straight seams). The small plates are gone: soft
  melt bumps (`IceBumps`, value noise with its slope worked out exactly, turned off the grid, 1.1 and 0.42 m) and a
  centimetre grain under 2 cm a pixel.
- **Matte, white, granular:** weathered ice is white with a 3 cm grain in its colour and a sparkle of single grains toward
  the sun (`IceSparkle`, the wall only); blue only in fresh breaks, the low face and slabs low down; granular snow on the
  shelves the big blocks make (`shelf`).
- **Light:** the shade lifted and whitened (the sky's light doubled, nearer grey; sunlight wraps a quarter round a
  rough face), so the tones span about 100 to 255 at 1:1.
- **Sharper shade along the face:** columns every 2.5 m within 8 km (`IceWall.FineStep`), so the shelter's shade edge
  falls within a column.
- **The mirror** skips the bumps and grain (`ICE_MIRROR`).
- **Pictures:** `tools/views/far/ice-wall-r7-crop-views.txt` (`views/views.mjs --game -views-saved --game 2560x1440`),
  and `ice-wall-r6-views.txt` as before.

### The ice wall, rounds eight to ten (W03)

- **References and a score:** 21 photos from Wikimedia Commons (tidewater faces in sun and under cloud, ice shelf
  fronts, a calving face, seracs, brash, a face from a boat) in `Builds/pictures/W03/refs/` with `sources.txt`. Each
  round is scored by `tools/views/far/ice-score.py` on `tools/views/far/ice-wall-r8-score-views.txt` (200 and 80 m off,
  in sun and under a grey sky, against the nearest photo): the grey-scale chart's distance, the shade's and light's
  hue and saturation, the contrast at three sizes, the share of clipped white, each a 0 to 10 closeness.
- **Round eight, shape** (the round-seven lumps read as cottage cheese beside the photos' angular blocks):
  `IceBlocks` breaks the face into upright columns 2 to 16 m wide (`ICE_COLUMN` 9 m, edges wandering with height),
  each cut across at slanted, ragged breaks 6 to 26 m apart into flat-faced blocks standing out or back up to 1.7 m,
  each tilted its own way. A block's step to its neighbours throws a sharp shadow toward the sun's side, worked out on
  the spot from the neighbour's plane (left or right, and above), darkens the sky light at its foot, and shows as a
  thin wall facing along the face; a block tilted back a little catches snow. Round seven's melted mounds and their
  cracks are gone from the wall (the mirror keeps them, and skips the blocks), and the 0.16 m bump octave is gone, to
  pay for the blocks.
- **Round nine, light and colour** (under a grey sky it was dull grey where the photos glow pale cyan; in sun the shade
  was grey, not blue, and the brightest patches clipped; up close the blocks read as flat pasted panels):
  - light that the ice scatters comes out blue wherever the sun does not reach (`IceLit`'s `scattered`, by the sky's
    light), and the body of ice in shade is bluer;
  - under cloud the sky's light into the ice is lifted further (`clouded`: the sun's light weak beside the sky's);
  - a soft shoulder (`IceShoulder`) above 0.78 so sunlit ice no longer clips to pure white;
  - each block's edges melt round (0.55 m) and its joints darken on both sides, in place of round eight's thin teal
    walls; tone runs across a block (a fresh blue break covers only part of it), with dirty runs down it;
  - the spray at the foot (`IceSurge`) is three turned octaves with a ragged top, not square puffs.
- **Round ten, contrast and depth** (at 200 m soft and washed, half the photo's contrast; in sun too cyan, sky-blue
  across whole blocks; up close the joints still outlines round flat tiles):
  - about a quarter of the column joints open into deep slots 0.3 to 1.1 m wide, ragged down their length, dark blue
    with little sky light, the gaps that give a face its contrast from 200 m;
  - blocks stand out or back up to 2.3 m and lean up to a third, so they overlap and throw long shadows; the even
    joint line is half as dark and never under a pixel and a half wide;
  - in sun the lit faces whiten (`whiten`: blue drained from ice the sun and open sky reach), the scattered blue kept
    to recesses and to cloud; the lift under cloud is read from the sun's own light (under 0.45 in brightness; a clear 15:30 sun is about 0.77, a grey sky's 0.1).
- **Frame rate** (a build, the Editor shut, a quiet card, median of three at 2560x1440), 2026-12-14: round seven
  `ice-wall` 253 fps, `ice-close` 247; round eight 269, 259; round nine 261, 249; round ten 261, 247.

## Drifting ice and the wall calving (W05, W06)

- **The plan, plain** (`Ice/IceDrift.cs`, `Ice/IceCalving.cs`, tested in `core/Tests.Ice/IceDriftTests.cs`):
  - **Where the ice is:** four kinds, bergs (16 to 44 m across), bergy bits (5 to 14), floes (2 to 22, flat, 0.35 to
    0.7 m proud) and growlers (1 to 4), placed by the seed in slots of a frame that drifts west at `Speed` (0.15 m/s):
    the big ones one in each 60 m slot at most, the small ones one in each 20 m slot, each slot asked by `Seeded`. None
    past `FirstFrom` (12 km) off the face; densities a km2 rise toward it (bergs 0.3 to 4, bergy bits 25, floes 40 and
    180, growlers 480 at the face's foot); each kind is drawn only within its `Reach` of the eye (bergs 9 km, growlers 900 m).
    Pieces never overlap (a fine piece in a big one's room is dropped).
  - **Clear of the face and the land:** a piece whose drift brings it within `Clear` (18 m) of the face or an island's
    reach sinks out of sight over `ClearFade` (40 m) (`Clearance`, `Shown`), so the drift never puts ice through rock. A
    bite's chunks and a shattered piece's fragments break off close to the face, so each starts with `Clear + ClearFade`
    of clearance to spare, fading out as it drifts its first `ClearFade` (about 4.5 minutes, `BornLift`); after that it
    sinks as the seed's ice does (issue 1383).
  - **Its shape:** rings of sides round the piece and a cap (`Shape`); a berg tabular, domed or a pinnacle, with a
    waterline notch where the sea has cut it.
  - **Calving:** the face is cut into 250 m stretches; each calves once every one to two hours (`Every`), when and how
    big from the seed and the clock (`Of`): a slab 12 to 50 m wide, 4 to 14 m thick, from the top or from part way down.
    Its warning (D2): cracks for 90 s before, coming faster (`Cracks`), trickles of ice and spray for the last 25 s
    (`Trickles`), the crack round the slab opening in the face (`CrackOpen`); then it tips (1.6 s) and falls, throwing a
    ring wave 0.6 to 3.2 m high by its volume (`WaveOf`).
- **Drawn** (`Ice/IceDriftDrawn.cs`, `Shaders/IceDrift.shader`, laid by the sea's part): one mesh of every piece within
  reach, made on a worker every 90 s or 300 m moved, the shader moving each piece with the drift and sinking it between
  its sink now and 90 s on. The 512 nearest within 360 m ride the sea's own swell (`IceFaces.Surface`: their heights a
  texture each frame); all rock and bob a little. White in sun with snow on the tops, blue in shade, blue veins and
  cracks on bergs, clear dark growlers, a wet blue-green notch band at the waterline. Behind the sea's curve only past
  1.5 km.
- **Solid:** every piece 2 m or more across within 320 m of the eye has a convex collider moved with it each physics
  step (`IceWallDrawn.Solid`, with the wall's own); `BoatAfloat.Touch` takes ice as hard as a reef: a hull with a hold is
  holed ("Struck the ice"), the raft (awash) stopped. `node tools/measure/boats/ice-strike.mjs [--boat canoe|raft]
  [--pictures <folder>]`: the canoe struck a 15.7 m floe at 4.3 knots, stopped, holed 0.49 L/s. Since W06 a solid's
  sides stand straight from its waterline outline down to its keel and up to 1 m over the sea (`IceDrift.Walled`): the
  drawn shape's skirt and rounded rim made a ramp the canoe rode up onto, slowing without a strike; she is laid 20 m
  short (40 before, from where she often veered past it): struck at 8.3 to 9 knots, holed 4.8 to 5.8 L/s.
- **The calving in play** (`Meteor/IceCalvings.cs`, laid by `IceCalvingsPart`): within 6 km of the eye, the cracks heard
  ("Ice: crack"), the trickles ("Ice: trickle", chips and small splashes down the face), the wall's crack opening
  (`IceWallDrawn.Calving`), the slab tipping and falling ("Ice: roar"), the splash and cloud, the ring wave in the sea
  (`RingInSea`, Play mode) and the fresh blue face left behind for half an hour. `ICE` log lines.
- **The look, round two (W06):**
  - **Frame rate** (2560x1440, a build, the Editor shut, median of 3; W05 256.5 and 243.0): ice-wall 248.3, ice-close
    232.0. What kept it there: the brash rides the swell only within 140 m and only its near columns are looked at
    (`IceBrashDrawn.Ride`); its chips, halo and foam lit once (`IceLit`), its smallest chips only where they are bigger
    than a quarter metre a pixel; the wall's DepthNormals pass (for the brash's depth test) clipped above 2 m over the
    eye (`SV_ClipDistance0`: only what is below the horizon can hide the brash), which was 2.5% of ice-close alone; a
    trickle's ice cloud 160 puffs, not 900.
  - **Shapes:** five kinds now (brash, 0.35 to 1.65 m, packed near the foot, the fifth); each piece's plan is an ellipse
    bent by seeded harmonics and one to three straight cuts (`IceDrift.PlanAt`), its sides lumped per vertex, bergs
    slumped to one side; every profile has a rounded rim, a waterline notch and a lip, and a skirt flaring out under
    the water that the shader draws light turquoise. Far pieces use coarser rings (`CoarseFrom`).
  - **Snow that reads:** the sun's share of a sunlit top's albedo is cut (`IceDrift.shader`) since `IceShoulder` would
    else clip it flat white; snow relief bumps near the eye, melt ponds and a wet rim on floes, flutes on berg sides; the
    pieces take the sun's shadows.
  - **The brash at the foot** (`Ice/IceBrash.cs`, `IceBrashDrawn`, `Shaders/IceBrash.shader`, laid by the sea's part):
    a band of sea 700 m out along the face drawn as angular Voronoi chips of three sizes, packed (75% cover) at the foot
    and thinning over 160 m (`IceBrash.Cover`); within 140 m it rides the swell. It draws after the sea with its own depth
    test against the scene's depth, which in Forward+ comes from the DepthNormals prepass: so `IceDrift` and `IceWall`
    have DepthNormals passes, and anything else that must hide the brash needs one too.
  - **No hitch at the hand-over:** the mesh is made on a worker with its normals, then uploaded a sixth a frame into a
    second set of meshes, swapped in when all are in (`IceDriftDrawn.Stage`).
  - **The calving:** the slab leans out (to 26 degrees over `Tips`) and breaks into 4 to 9 blocks (`IceCalving.Blocks`)
    that fall apart, each with its own push and spin, dive and come up to float and drift off (`IceCalving.PoseOf`,
    plain kinematics); each block's entry throws a white burst (`MeteorLooks.IceBurst`), the first a dome of churned
    water (`Dome`) and a cloud of spray and powder (`IceCloud`), all drawn by `Meteor/Shaders/IceSpray.shader` (dense
    lit puffs that read against the white face); the brash spreads from the spot behind a ring of foam
    (`IceBrashDrawn.Calved`, `_IceCalved`). The crack keeps at least a pixel or two wide at distance and the slab darkens
    as it leans; the trickles throw bigger chips and powder puffs.
- **Views:** `tools/views/far/w05-ice-views.txt` (10 km, 2 km and at the foot, floes, two bergs);
  `tools/views/far/w06-ice-views.txt` (those and close floes in sun and grey, on a floe, a tabular berg at 60 m, a berg
  at 70 m, a bergy bit at 25 m, the brash at the foot);
  `tools/views/far/w05-calving-film-views.txt` (seed 1's slab at x -105952, falling at 2435.6 s, filmed 55 s);
  `tools/views/far/w06-calving-views.txt` (the same calving filmed from 380 m and 600 m).

## Bites in the wall and the broken ice (W07)

- **The plan, plain** (`Ice/IceBreaks.cs`, tested in `core/Tests.Ice/IceBreaksTests.cs`): a meteor landing within
  `StruckBefore` (14 m) before the face or `StruckBehind` (60 m) behind it bites the wall (`BitesWall`): a bite 18 to
  70 m wide and 8 to 30 m deep by the burst's size, which the wall's flow from the north fills back in at `FlowADay`
  (40 m a game day, 1/30 m/s: a 20 m bite in ten minutes, `FillsIn`). The face is pushed back by the bites' sum
  (`Dent`: each bite's depth now times a smooth profile across it), held under `Deepest` (240 m) by a soft cap, so
  however long a crew blasts one spot there is never a way through: the deepest bay stands 150 m or more short of the
  sheet behind (a meteor every 10 s for two hours reaches about nine tenths of the cap; `IceBreaksTests`). A natural
  calving bites the same way (`OfCalving`), and fills back in alike. A bite drops its chunks (a third bergy bits, the
  rest growlers, `Chunks`) into the drifting ice before it. A meteor on a piece of drifting ice that is not brash
  shatters it (`ShattersPiece`): a piece under 2.5 m is gone in the splash, a berg breaks into six fragments, others
  into four or two, each 0.3 to 0.55 of its size, drifting on with the rest (`Fragments`, `Into`).
- **Every peer alike:** a strike's bite or shatter is a sum of its landing point, tick and burst (`IceStrikes.Landed`
  from `Meteors.Show`), so every peer makes the same ones; kept as a list (256 at most) and saved as text
  (`IceBreaks.Text`, `Read`; the save's `ice`, version 26). One who joins later gets them from the host (W27, below).
- **Drawn** (`IceWallDrawn.Bites`): every 2 s the columns whose dent moved more than 0.1 m are placed again, their
  normals and shelter made again; the face rows pushed back, the rows behind kept behind the new face. The fresh face
  of a bite is blue as a calving's (`_IceBites`, `IceWall.hlsl`) and the surge at its foot drawn only where the bite is
  shallow (`IceSurge.shader`). The wall's solid within 1.5 km is made again when a dent moved, baked on a worker
  (`Physics.BakeMesh`) and swapped in when done, so a boat sails into the bite. The drifting ice is made again when the
  broken ice changes (`IceBreaks.Changes`).
- **The look, W27:** the calving's crack is no longer a box painted round the slab: it runs along the face's own joints
  (`IceWall.shader`, `IceCalved`: down the column edges either side of the slab and along each column's block joint
  nearest the slab's foot, the same joints `IceFace.hlsl`'s `IceBlocks` draws), grows from the top of one side round to
  the other as the crack opens, branches up an inner column joint and out along a block joint beside it, broken into
  short runs at first, a hairline that widens to about a metre at the last (as wide as it is, never held to a pixel at
  distance, so from 600 m it is barely there and the trickles, the powder falling from the cracks, `IceCalvings`, and
  the sound carry the warning); its gap dark at the middle and deep blue at its walls, its lip lit on the sunward side
  and shadowed on the other. A bite is a hollow (`IceBreaks.Profile`): its back nearly flat, its walls falling across
  about a column, each column's wall at its own place (`JagAt`), its back face fresh blue in streaks and its walls a
  darker shaded blue (`IceWall.shader`). The calving's blocks are broken at their rims, lumped and flat-faceted, and keep
  the face's paint as they fall and turn (their cut positions in `TEXCOORD3`, its fourth number -1 marking a slab: a material number for it, tried first, reached the wall too and streaked it while a slab fell). The near brash's chips are
  lumps (`IceBrash.shader`: each sloped from its middle to a glassy blue side and a dark wet rim). The calving's spray
  and cloud are torn into wisps and falling streaks (`Meteor/Shaders/IceSpray.shader`), not round puffs.
- **One who joins later** asks the host for the broken ice as the game's world spawns on it (`NetWorld.IceAskRpc`), and
  takes what it does not hold yet (`IceBreaks.Merge`, by id): the bites already made and the bergs already shattered.
- **Checks:** `node tools/measure/meteor/ice-look.mjs <folder> [--only calving|bite|ring]` (W27: the same views each look
  round at 2560x1440: seed 1's calving at its crack's stages from 100, 380 and 600 m, under grey, its fall, cloud and
  blocks; a meteor bite at 100, 380 and 600 m in sun and grey, its chunks and the brash; `ring` films the calving's and a
  bite's ring waves at real speed, the canoe 150 m off riding them, `ring-wave.mp4`); `node tools/make/net.mjs <folder> 120
  local icelate` (the host breaks the wall and a berg alone, a joiner a minute later must hold both);
  `node tools/measure/meteor/ice-bite.mjs [--film <folder>]` (the canoe 100 m before the face, a meteor
  cast at it: the bite, the face's solid moved back, its chunks drawn, saved and loaded, then the clock run on until
  it fills back; then a meteor on the nearest berg); `node tools/make/net.mjs <folder> 120 local ice`.

## What the older compiler refuses (24 December 2026, #1647)

Unity gives every shader to Microsoft's older compiler (`d3dcompiler_47.dll`), for Windows and, on the way to Metal, for the
Mac. It refuses what the newer one, which `unity-compile --shaders` asks everywhere, lets by. Ask it by name, on any
machine: `node tools/check/unity-compile.mjs --shaders CloudPass --older-only --entry Trace --words SKY_ALL`, then `Line`,
then `Sky.shader`'s `Frag`; two to four minutes a form under Wine. After every merge into the sky's shaders, before going on:
twice two branches that each compiled did not together.

- **X8000, "source component 3 in temp r98 not initialized":** a number, or worse a struct, kept in a `static` from call to call
  and written under a `[branch]` inside the march's loop. The compiler loses count of what was written. A first value does not
  help, nor does a uniform in its place. Write it at every step (`RoundIs(CastKnown ? ... : 0.0)`), or work the thing out anew
  each time (`StormBody.hlsl` once kept a storm's measures in a static). A `return` from the middle of a long function called in the
  loop does it too: ask the question before the call (`NothingStands`, before `HeapsDensity`).
- **It comes back with other text:** what passes alone may fail once more is joined to it, so a pass says nothing of the next
  merge. Where it is refused, look first at the statics the loop writes: `FairFound` and `PlainAir`, `BodyAskedAt`, `WildHigh`.
- **X3524:** a `[branch]` inside another with a texture read that finds its own slopes. Read with a level or with slopes given
  (`_LOD`, `_GRAD`), or take the outer `[branch]` off.
- **In a browser's shaders** the same compiler stands behind Windows' drawing: keep what a function gives in a variable before it
  is used, above all one that may discard.
