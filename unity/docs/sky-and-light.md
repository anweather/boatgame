# The sky, the clouds and the light

Code in `Assets/Boat/Scripts/Sea/` (`Sky`, `Atmosphere`, `CloudFeature`),
shaders in `Assets/Boat/Shaders/`. The day and the night: D15,
`docs/adr/0015-the-day-runs-by-the-clock-and-the-night-sky-is-fixed.md`.

## What is where

- `Atmosphere`: Hillaire 2020 transmittance and multiple-scattering tables,
  the sky marched per pixel, the sun coloured by the air, the view adjusting
  at dusk.
- The day and the night (D15, in `Sky`): the hour from the shared clock, as
  long a day as the pace says (20 minutes by default, `weather-and-storms.md`);
  the moon, its small moon and the stars. `9` and `0` move the day on or back.
  A tool that wants one hour calls `Sky.SetHour`; `Sky.ShiftHour` moves it on.
- `Sky`: the sky and its clouds, from the seed, drifting with the wind.
  `Sky.cs` reaches into the engine; `SkyFigures.cs` beside it builds without
  Unity.
- Shaders:
  - `Sky.shader`: the skybox (the air, cirrus, and the clouds composited).
  - `SkyCommon.hlsl`: the shared air and cloud code.
  - `CloudPass.shader`: the clouds traced at half resolution and kept over
    frames by `CloudFeature`, a URP Render Graph feature the builder adds to
    the renderers. Its scale and blend are on the renderer asset; `quarter`
    traces one pixel in four of that picture a frame and keeps the rest.
    Cloud detail and step size scale with distance.
  - `CloudShadow.hlsl`: the clouds' shadows on the sea and the land. `Sky`
    keeps a picture from above of how much sun gets through, traced by
    `CloudPass.shader`'s third pass, and dims the scene's sun by the cloud
    over the view.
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
    than `RaysDarkest` (0.5) of the sky, where `depth` is `RaysDepth` (10)
    near 7 degrees up and above, `RaysDeepestAtHorizon` (1.5) times that at
    the horizon and below. These are chosen, not worked out from the air
    (B68 chose them deeper to look like the user's photograph; B70 took
    them down at the user's word that they were overdone). The shadowed
    air's own faint light and the multiple scattering
    are counted at `UnshadedScattering` (0.01) of the tables' value, so the
    rays fade out smoothly where the earth's shadow takes the air. The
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
    the screen and above the sea; never lighter). So a band darker than
    the sky beside it stays, and the even dimming a field of cloud casts
    over all the air under it (the open sky above a patch went slate-grey
    under B68) does not. A pixel whose rays' picture is 1 (noon, night)
    skips it. A camera with no cloud pass (a reflection probe) draws no
    rays. Measured (`tools/sky-rays-views.txt`): with one patch toward the
    sun the shadowed share of the air is 2 to 6%, about as much as under a
    sky full of cloud (2 to 3%), and the bands as deep, so no strength
    makes the full sky's rays deep and the lone patch's faint.
  - The clouds in a low sun (B68): with the sun under about 15 degrees (the
    rays' span), the light scattered round inside a cloud and the light
    seeping through it are dimmed to `LowSunBody` (0.35), the light
    straight from the sun not: bodies greyer, the edges toward the sun
    bright. Noon draws as before.
  - `Flame.shader` (a fire's specks) and `Smoke.shader` (its smoke, lit by
    the sky as it is).
- The storm's sky and lightning: `weather-and-storms.md`.
- A flash's light in the clouds (B78; `SkyCommon.hlsl`, `Flash`): it
  lights only the cloud round it, falling off as `exp(-d^2 / FlashReach^2)`
  with the distance `d` from the flash (`FlashReach` 1500 m: 37% at 1.5 km,
  2% at 3 km, nothing by 4.5 km), in the cloud march and the rain curtains
  alike. Nothing else of the sky brightens: a far storm's flash is a glow
  on its own towers. (B07 lit the whole cloud deck a little at every flash,
  `_FlashPlace.w`, and its wider fall-off reached 20 km; both are gone, and
  `_FlashPlace.w` is 0.) The sea's flash (`_SeaFlash`) and the lightning's
  lamp on the boat are not the sky's: `weather-and-storms.md`.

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
no frames. `tools/editview.mjs` fails now and then on its first run after a
recompile (blocky clouds, the sea without its sky): run it again.

## Gotchas

- **`Sky.mat` drifts:** the Editor rewrites `_CirrusCover` in `Sky.mat` each
  time it opens. Never commit that change.
- **A shader array keeps its first size:** Unity fixes a global array's
  length the first time it is set, until the Editor restarts (a warning in the
  console, "exceeds previous array size"). After growing one, rename it.
- **A shader that will not compile draws magenta** and says nothing in the
  console: ask `ShaderUtil.GetShaderMessages`.

## Checks

- `node tools/sky.mjs <folder> [views file] [--stop]`: the only way to judge
  clouds. It reimports the sky shaders (printing their errors), starts Play
  mode, fixes `GameClock.Source` and `Sky.hour` for each view of
  `tools/sky-views.txt`, waits 90 frames for the kept clouds to settle and
  captures the Game view. Compare its sheet before and after a change.
  `tools/sky-dawn-views.txt` holds the rays' views (B62): three mornings at
  sunrise and sunset with an altocumulus field, one looking away from the
  sun, the start's cirrus at sunset, and three at noon.
  `tools/sky-rays-views.txt` (B68): the first of those mornings from 10 km
  west, the field between the eye and the sun, at 2 degrees below the
  horizon and 2, 5 and 10 up, the second morning, looking away, under the
  field itself, and two at noon; and (B70) a sky full of cloud (`full-*`:
  the damp air's cumulus all round, the field above and toward the sun, a
  high veil and cirrus) at 2 below, 2, 5 and 10 up. sky.mjs leaves Play
  mode running unless given `--stop`: stop it before a bench, or the bench
  is slowed.
- `node tools/storm.mjs glow <folder> [--hours 15,21]`: how much a flash
  brightens the sky (B78). Lightning off and the clock held, a flash set by
  hand at full light 3 km off in the forced storm, and at the middle of a
  storm held 20 km off over the open sea; for each, looking away from it,
  toward it and up, the mean of the picture's top 45% (the sky) and of its
  lowest band, 3 to 8 degrees up (the far sky), unlit, lit and unlit
  again (the last says the noise), and the pictures.
- `node tools/editview.mjs <folder> [--clock 600]`: opens the scene afresh
  with the clock held, takes the Game view from the scene's camera
  (`edit.png`), then the same camera, clock and hour in Play mode twice, 30
  frames apart (`play-1.png`, `play-2.png`, the boats and the fires' smoke
  hidden), and prints how far the clouds and the sea's colour differ and the
  drawn sea's highest point in view against the waves' highest crest.
