# No stop when a thing is met for the first time

A shader is compiled by the graphics driver the first time something is drawn with it, and the game stands still while
it is. Seen on the Mac, 2026-12-24, sailing toward a great city: stops of 1.36 and 0.83 s as its skyline came in sight;
the first start ever 95.8 s against 68.6 for the second. This page: what Unity does, what the game does about it
(`-warm-ahead`, **off** until the Mac and the PC have tried it), and what the builder runs.

A **form** is one shader, one pass and the keywords that are on (Unity: a shader variant). A **state** is a form with
the vertex layout, the targets and the blending it is drawn with (Unity: a pipeline state, PSO).

## What Unity 6000.3 does, and where it says so

- **When the stop comes:** at the first draw Unity hands the form to the driver, which makes its own version of it
  ([Shader loading](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-loading)).
  Metal, Direct3D 12 and Vulkan compile as part of making the state
  ([Introduction to PSO tracing](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-pso-introduction)).
- **`GraphicsStateCollection`** (experimental) records forms and states in a run (`BeginTrace`, `EndTrace`), keeps them in a
  `.graphicsstate` file, and makes them ready by `WarmUp` or a number at a time by `WarmUpProgressively`, each answering
  with a job to wait for or not. **It records in a development build only**, one file a graphics API and platform; compute
  shaders are not recorded ([Trace](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-pso-trace),
  [Warm up](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-prewarm)).
- **Windows is not the Mac.** Our Windows build draws under **Direct3D 11** (T116). There Unity records no states
  ([BeginTrace](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/experimental/rendering/graphicsstatecollection/begintrace):
  only where `SystemInfo.supportsParallelPSOCreation`), and warming falls back to `ShaderVariantCollection.WarmUp`: the
  forms alone, which the manual calls fully supported on 11. It does not say whether that holds the frame; the code
  takes it that it does.
- **`ShaderVariantCollection` and `Shader.WarmupAllShaders`** know no vertex layout and no target, so on Metal, Direct3D 12
  and Vulkan they can make the wrong states: work and memory wasted and the stop still there
  ([WarmUp](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/shadervariantcollection/warmup),
  [Other methods](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-prewarm-other)).
  `WarmupAllShaders` also makes every form in memory, met or not: long loads, by its own page. Neither is used.
- **What the driver keeps:** states once made are kept on the disk (Unity's Warm up page). Metal has a cache for the whole
  system that serves later runs ([Apple, WWDC 2020](https://developer.apple.com/videos/play/wwdc2020/10615/)). On the PC NVIDIA's is
  `%LOCALAPPDATA%\NVIDIA\DXCache` (#1277). So **a second run proves nothing**: a measure needs the cache cleared. No source
  was found that says when Direct3D 11's is thrown away.
- **Two faults of Unity's.** On Metal the passes of depth alone (shadows, the depth pass) are **not recorded**, open for
  6.3 ([UUM-145635](https://issuetracker.unity.com/issues/22655/graphicsstate-for-depth-only-passes-is-not-recorded-when-using-graphicsstatecollection)).
  In a trial on 6000.3.27f1 (2026-12-27, a walk to the dock) they were: 103 forms and 129 states kept, shadow passes among them, none heard and not kept.
  Listing a collection that had just traced crashed 6000.0.23
  ([IN-87175](https://discussions.unity.com/t/in-87175-graphicsstatecollection-tracing-causes-crash/1540747)), so ours is
  saved and read back before it is listed.

## What the game did before

On 2026-12-24 nothing was made ready: no collection, `m_PreloadedShaders` empty. **Since 2026-12-25** the PC's list `ShadersMet` is preloaded there (161 forms, no
states): on a Mac with no kept shaders it takes 51 s before the first scene (`first-visits.md`, which also has what one player feels on a first visit). `KitDrawn.WarmLooks` still stands and is still called
(`CitiesInWorld.Awake`, `CityScene`), but it reads the paintings' colours and touches no shader. The dark screen
(`StartHold`) waits for the ground alone.

## What is built

| Part | What it does |
|---|---|
| `Measure/FormsRecorded` (`-record-forms <folder>`) | records in a development build: a `.graphicsstate` a chapter and a `.forms.txt` beside it, the forms by name, the ten dearest on top |
| `Measure/FormChapters` | the chapters in the order they are made ready: home, far (a city's skyline), dusk, storm, night, the near village, city, under water, places, ship and spells; the bench's views of each |
| `Play/WarmAhead` (`-warm-ahead`) | reads this machine's files as the game starts, one a frame, then makes them ready chapter by chapter |
| `Play/WarmPace` | how many in a frame |
| `Play/StopsSaid`, `StopLines` | a `STOP` line for each stop over 100 ms, always on in a build |
| `tools/check/first-met.mjs` | which forms a scene can ask for that are in no list, without Unity |

- **The files** go in `Assets/StreamingAssets/FirstMet/<platform>-<api>/` (`WindowsPlayer-Direct3D11`, `OSXPlayer-Metal`) and are
  committed. **None is there yet:** they can only be made in a running build. With none, `-warm-ahead` says so and does
  nothing. Under Direct3D 12, the fallback, there is none either.
- **The pace:** 4 ms a frame while one plays, 8 behind the dark and only for home; at most 4 forms a frame (16 in the
  dark), as many as fit by the dearest of late; time taken over is paid back by frames that make none. On Metal the work is
  on Unity's workers, a quarter of them at most, and no frame waits for it.
- **What it cannot promise:** a form cannot be cut in two. On Direct3D 11 one that takes 40 ms holds a frame 40 ms; it goes
  alone and the log counts it ("N over their time"). Reading the files is not cut either: one a frame, its ms said.
- **Off costs nothing:** the component is not made.

## What cannot be recorded

A recording holds what its views drew. `node tools/check/first-met.mjs` sets every pass of every shader the scene can ask
for, in the keyword sets the game can turn on, against the lists: a pass in no form, a keyword never on, a form drawn but
not kept by Unity (the Mac's shadows), and a listed form its shader has no more (exit 1: record again). `--all` names
each. A shader with many keywords is tried in pairs of them, so its count is not the count of all its forms, and some
listed forms no scene ever draws. Compute shaders are in no list.

**The `STOP` line** tells the rest from a playtest: how long, when, where, the hour, what the frame did (`FramePhases`), and
the shaders with their keywords newly in sight since the last look. In a development build also what Unity gave the driver,
with its ms. What is drawn with no renderer (the sea, the sky, grass drawn by numbers) is not in the list of what is new.
An ordinary frame costs a comparison.

## For the builder, on the Mac and then on the PC

Nothing here has run in Unity yet: it was compiled and its plain half tested on a machine without one. The times are
guesses but for the measured ones above.

1. `node tools/make/build.mjs --development`: a build's usual time.
2. `node tools/measure/play/forms.mjs record`: some 10 to 20 minutes, a window open, hands off. **Right when** each chapter says
   `kept` with more than 0 forms, and on the Mac more than 0 states. On the PC `without pipeline states` is as it should be.
   `heard and not kept` on the Mac is the depth passes. `--played` adds a chapter you play yourself.
3. Commit `unity/Assets/StreamingAssets/FirstMet`, then `node tools/make/build.mjs` (no release takes a development build).
4. `node tools/check/first-met.mjs`: seconds. **Right when** it exits 0. Read what is in no list.
5. `node tools/measure/play/forms.mjs stops --fresh` on the Mac, some 15 minutes: the same way toward a city without and with
   `-warm-ahead`, the driver's cache put aside before each and put back at the end (after a kill: `forms.mjs put-back`). If it says `nothing to put aside`, the cache is elsewhere and the
   run proves nothing. On the PC clear the game's files in the driver's cache by hand before each of the two (they are the
   user's to clear) and compare the logs in `unity/Builds/forms`. **It is proved by** no `STOP` as the skyline comes in sight,
   and `WARM AHEAD done` with the longest batch at most 4 ms.
6. `node tools/measure/play/forms.mjs start --rounds 3`, then with `--fresh` on the Mac: **right when** the two medians differ by
   no more than two rounds of one kind do.
7. Sail to the city by hand with `-warm-ahead`, and look for a worse frame rate while it works: that no tool here measures.

Then it can go on by default. **Record again** when a shader's keywords change (step 4 says so) or a new place is made (add
its view to `FormChapters`).
