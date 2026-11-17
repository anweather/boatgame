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
  - Rays at sunrise and sunset (B62, `SkyCommon.hlsl`, `RaysShade`): the
    clouds' shadows in the air and on the cirrus, from the sun 6 degrees
    below the horizon to 15 up (gone by 20; none by moonlight). The cloud
    pass (and the skybox's own march) marches the view ray through the
    sunlit air below 12 km (16 steps, jittered like the clouds, over the
    stretch beyond the earth's shadow) and asks at each step how much sun
    gets past the clouds toward it (`SunPastClouds`: where the sun's ray,
    on the curved earth, crosses four heights: the cumulus at 300 and 1000
    m above the cloud base, the altocumulus at 5175 m and the towers' middle
    at 3000 m above the base; each crossing one density read times the
    path through that layer, so a far cloud casts as sharp a shadow as a
    near one). The share of the air's sunlit scattering that is shadowed
    darkens the sky behind the clouds (the cloud pass's alpha is multiplied
    by it); the shadowed air's own faint light and the multiple scattering
    are counted at `UnshadedScattering` (0.01) of the tables' value, so the
    rays fade out smoothly where the earth's shadow takes the air. The
    cirrus's own sunlight goes where its point is in a cloud's shadow.
    The geometry is real: the rays meet at the sun below the horizon and
    again at the point opposite (anticrepuscular rays). With the clouds at
    5 km, they show from about 2 to 4 degrees below the horizon (the
    altocumulus is in the earth's shadow itself by then); at 2 degrees
    below they are faint, and with the sun up they lie close under the
    clouds. Nothing above 20 degrees: noon draws as before.
  - `Flame.shader` (a fire's specks) and `Smoke.shader` (its smoke, lit by
    the sky as it is).
- The storm's sky and lightning: `weather-and-storms.md`.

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
  sun, the start's cirrus at sunset, and three at noon. sky.mjs leaves Play
  mode running unless given `--stop`: stop it before a bench, or the bench
  is slowed.
- `node tools/editview.mjs <folder> [--clock 600]`: opens the scene afresh
  with the clock held, takes the Game view from the scene's camera
  (`edit.png`), then the same camera, clock and hour in Play mode twice, 30
  frames apart (`play-1.png`, `play-2.png`, the boats and the fires' smoke
  hidden), and prints how far the clouds and the sea's colour differ and the
  drawn sea's highest point in view against the waves' highest crest.
