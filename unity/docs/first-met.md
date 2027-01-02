# No stop when a thing is met for the first time

A shader is compiled by the graphics driver the first time something is drawn with it, and the game stands still while
it is. Seen on the Mac, 2026-12-24, sailing toward a great city: stops of 1.36 and 0.83 s as its skyline came in sight;
the first start ever 95.8 s against 68.6 for the second. This page: what Unity does, what the game does about it
(`-warm-ahead`, on where the build has this machine's own recording: the Mac since 2026-12-27; the PC has everything for it but the recording, below), and what the builder runs.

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

On 2026-12-24 nothing was made ready: no collection, `m_PreloadedShaders` empty. From 2026-12-25 the PC's list `ShadersMet` was preloaded
(161 forms, no states): on a Mac with no kept shaders it took 51 s before the first scene, and held none of the forms that stop the game
(`first-visits.md`). A build for a machine with a recording of its own leaves that list out (`Editor/ShadersMetLeftOut`); the PC has none, so its
build has the list as before. `KitDrawn.WarmLooks` still stands and is still called (`CitiesInWorld.Awake`, `CityScene`), but it reads the
paintings' colours and touches no shader. The dark screen (`StartHold`) waited for the ground alone, never for the shaders; since 29 December also for home's two chapters, below.

## What is built

| Part | What it does |
|---|---|
| `Measure/FormsRecorded` (`-record-forms <folder>`) | records in a development build: a `.graphicsstate` a chapter and a `.forms.txt` beside it, the forms by name, the ten dearest on top |
| `Measure/FormChapters` | the chapters in the order they are made ready: home's views, a walk at home, home in every weather, then those not recorded yet: far (a city's skyline), dusk, storm, night, the near village, city, under water, places, ship and spells; the bench's views of each |
| `Measure/CitiesTried` (a scripted player's `cities <seconds>`) | every great city of the world stood in, for the recording |
| `Play/WarmAhead` (`-warm-ahead`) | reads this machine's files as the game starts, one a frame, then makes them ready chapter by chapter |
| `Play/WarmPace` | how many in a frame |
| `Play/WarmByName`, `WarmOrder`, `FormList`, `FormsHere` | the same on Direct3D 11, by the forms' names ("The PC", below) |
| `tools/measure/play/forms-tour.mjs`, `Measure/FormsTour` (`-forms-tour`), `tools/lib/forms-where.mjs` | the PC's recording: one command, every place, no hand |
| `Measure/FormsCrossed` | the weather's words (sand that runs, wet, low sun, a flash) turned over all that was drawn at home |
| `tools/make/driver-texts.mjs`, `Play/DriverTextsTaken`, `Play/DriverTextsFed` | on the Mac: the shaders' texts of this very build, put in it after it is made, and given to the driver by threads of our own before Unity asks (below) |
| `tools/check/guards/forms-met.mjs` | how many texts of a first walk to the dock no list held |
| `tools/check/guards/forms-fresh.mjs` (`tools/lib/always-on.mjs`) | red when a recording was made without a word the game has on all the time (below) |
| `Play/StopsSaid`, `StopLines` | a `STOP` line for each stop over 100 ms, always on in a build, the picture that lets one go among them; on Windows with how long the own thread worked in it, what the collector, the disk and the memory did (`PictureHeld`) |
| `tools/check/first-met.mjs` | which forms a scene can ask for that are in no list, without Unity |

- **The files** go in `Assets/StreamingAssets/FirstMet/<platform>-<api>/` (`WindowsPlayer-Direct3D11`, `OSXPlayer-Metal`) and are
  committed: the Mac's holds home, the walk and the weather. The PC's are lists of names alone. With none, `-warm-ahead` says so and does nothing. Under Direct3D 12, the fallback, there is none.
- **The Mac's texts:** the driver compiles a shader from its text, while the frame waits, and keeps it by the text, whoever asked. So 12 threads
  give it the recorded texts from before the first scene (245 of them, 13 to 15 s, 0.1 s with a kept store; two threads are left once one plays), and Unity's own asking is then
  answered at once. A text is as the build made it, so `island-files.mjs` has the fresh build write its own down (`driver-texts.pack`, 5 MB). A build
  without them makes nothing ready, for without them each form holds the game as long as its first drawing would.
- **The pace:** behind the dark home's first two chapters are made ready whole; after them, and while one plays, 3 ms a frame and at most 4 forms, as
  many as fit by the dearest of late; time taken over is paid back by frames that make none. On the Mac the states are made on Unity's workers, a quarter of them
  at most. **The dark waits for home's two chapters** (`StartHold.FormsInHand`, told by `WarmAhead`): once the ground lets the player go it stays until both are ready, five seconds at most, for else
  the first picture stood still for the last of them (0.6 and 0.9 s, 2 of 9 starts). Waiting for the first alone was tried and is not enough: 1.1 s in 1 start of 11. The two are made side by side, for one after the other took 1.6 s longer. With a kept store, or with no recording, there is nothing to wait for. No frame waits for them but one: a step of the bodies waits for whatever a worker is in the middle of. With a third chapter
  whole behind the dark that was 1.4 s, once, so only two are.
- **A list older than the build** does no harm: a form its shader has no more is skipped by Unity, a text no longer asked for is compiled for nothing.
- **What it cannot promise:** a form cannot be cut in two. On the Mac one that takes long goes
  alone and the log counts it ("N over their time"); on the PC it is made in the dark or not at all (below). Reading the files is not cut either: one a frame, its ms said.
- **Off costs nothing:** the component is not made.

## The PC, by names

Direct3D 11 has no pipeline states, so a form is its shader, pass and words and nothing else, and Unity traces nothing to keep: the recording is what a development build
says it handed the driver, with its ms. So the PC's recording is **plain lists**, a file a place (`WindowsPlayer-Direct3D11/NN-<place>.forms.txt`): which kind of drawing, which card, which game, where in
which world one stood, then a form a line with what it took. No `.graphicsstate` is read or written there.

**`node tools/measure/play/forms-tour.mjs`** (the Editor open; the build, then three hours or so, never timed):

- It makes a development build with the mountain if none is there. That build never has `ShadersMet` preloaded, for what is made before the first scene is heard by nobody.
- It starts the game as each start file does (`docs/work/reviews/next-play-build/folder`), one start after another, at high detail (middle and low draw fewer passes): home by day, in every weather and at night, under water;
  the castle town, its hall and both after dark; the castle island; the valley's river from the sea to its spring; the three cities that stand alone; the bench's views of storms, ice, spells and the ship;
  the five great cities of world 1 and the other four in scenes of their own; the nearest island of each of 22 kinds, the moor among them, and the dinosaurs'; the gorge.
  Rocks at sea and the last boat join by themselves once the game has `-sea-on-the-way` and `-last-boat`.
- It prints a table: how many forms each place was the first to draw, their ms, and how many take over 5 ms. A place that adds none is left out, but for the seven a game can begin at.
- Two lists are made with no drawing at all, from the shaders' text (`forms-where.mjs`): the weather's words turned over all that was drawn (running sand, rain on houses, lightning, a low sun, the giant
  bird), and what is met too seldom to wait for (a whale, the unicorn's tracks, streams after rain, letters in the air). **A new shader is given its line in `forms-where.mjs`,** or a test is red.
- `--only cave,valley` takes those again and joins them with the rest; `join` starts nothing.

**What the game does with them** (`WarmByName`; the order is `WarmOrder`, tested without Unity):

| When | What | How much of a frame |
|---|---|---|
| the screen is dark: a new game's islands being made, a town one is brought to, a saved game waking by a city | the nearest place's forms, then every form over 5 ms wherever it belongs, then the rest | 60 ms, each batch timed to the end of the drawing thread's work |
| a start with no dark of its own (the cave, under the sea, a game that goes on) | the same: the screen is kept black for them, five seconds at most | the same |
| one plays | the rest, the nearest place first, told anew every 400 m | 3 ms, four forms at most (`WarmPace`) |

- **No form over 5 ms is made while one plays.** One that is left when the dark ends stays to be met; the log's `WARM AHEAD done` line counts them ("dear ones left to be met").
- The 5 ms are this machine's: what it took behind the dark, timed by itself, against what the list says gives a factor, and a list from a faster card is read by it.
  A batch made while one plays says nothing of it (2027-01-01: a long frame beside one had made 27 cheap forms dear, and they were left to be met).
- **A new version's first start takes half a minute longer** (`StartHold.FormsForTheFirstTime`, `WarmOrder.New`, 2027-01-01): where the driver has kept nothing a form takes some 70 ms
  (15 to 50 times what the list says), five seconds made 90 of 434, and the rest held play for 1 to 2.6 s at the first cliff, town or dark place. The dark then lasts until all are made, 30 s at most, and says why.
- **Each form is made with `DARK_PLACES` too, where its shader knows the word:** it comes on once a dark place is near, and a cliff drawn with it for the
  first time held the game for a second, in the valley twice and at the great fall (2027-01-01).
- **A list that is old, broken, of another card or another game does no harm:** what the build has no more is asked for by name, answered with no and counted; a list of another kind of drawing is empty. `WarmByNameTests` has a test for each.
- Once a list is there the next build leaves `ShadersMet` out.

## What cannot be recorded

A recording holds what its views drew. `node tools/check/first-met.mjs` sets every pass of every shader the scene can ask
for, in the keyword sets the game can turn on, against the lists: a pass in no form, a keyword never on, a form drawn but
not kept by Unity (the Mac's shadows), and a listed form its shader has no more (exit 1: record again). `--all` names
each. A shader with many keywords is tried in pairs of them, so its count is not the count of all its forms, and some
listed forms no scene ever draws. Compute shaders are in no list.

**Two passes, one recording** (`tools/lib/forms-joined.mjs`). A chapter's file holds only the pipeline states no earlier chapter has: of the 546 of 28 December 275 were left. What the
new switches ask for besides lies in files of its own that come last (`21-home-new` and on), and what the four cities in scenes of their own lacked in the very last, `40-scenes`. So a plain game makes its own forms ready first, and with a switch off the others cost
the driver's threads some time and no frame. They are not old for it: the check below asks only for words that are always on. When a switch goes on for everybody, take it out of
`newSwitches` and record again, and its forms move to the front. The rocks of the peak, the stem and the pool islands are in no chapter: those islands are off in both passes.

**A recording grows old in silence** when a new word is on in all the game draws: each form recorded without it is made ready for nothing, and each one drawn is met first
in play. The low haze (`LOW_HAZE`) did that; what it cost is in `first-visits.md`. So `first-met.mjs` and the guard `forms-fresh` (no build, no Editor, seconds) read
from the code which words are always on: some line turns the word on for the whole game under a condition that always holds (a switch `AllNew` has on, a define
`WindowsBuild` gives the plain build), and no line can turn it off again. What the code alone does not settle counts as sometimes on, so a word turned on by a value worked out
in play is not caught. A chapter whose forms could have such a word and never do is old, and the line names it. A machine with no recording has none to be old; the list the
PC's build has instead, `ShadersMet`, is said and not counted.

**The `STOP` line** tells the rest from a playtest: how long, when, where, the hour, what the frame did (`FramePhases`), and
the shaders with their keywords newly in sight since the last look. In a development build also what Unity gave the driver,
with its ms. What is drawn with no renderer (the sea, the sky, grass drawn by numbers) is not in the list of what is new.
An ordinary frame costs a comparison.

## For the builder

**The Mac**, when a shader's keywords change (step 3 says so), a new look is drawn at home or a new place is made (its view goes in `FormChapters`):

1. `node tools/make/build.mjs --development`, then `node tools/measure/play/forms.mjs record --fresh`: two hours (measured 29 December: 41 minutes a pass, 4 more for the gorge, 28 for the scenes), a window open, hands off. It plays
   everything twice, once as everybody has the game and once with the switches that are still off (`newSwitches`, `tools/lib/firstmet.mjs`): home, the walk, the weather, the nearest great city from the
   sea, every great city of the world stood in by day, dusk, night and in rain (`CitiesTried`), and the far places, then the gorge, whose island takes longer to make than a bench view waits; then stilt, bone, salt and the caps in scenes of their own (`sceneCities`), which no new game meets. **Right when** each chapter says `kept`, each city `stood in` and the last line `kept in`.
   `--only home,walk`, `--pass plain` or `new` and `--scenes` take some again and join them with what this machine recorded before; `--played` adds a chapter you play yourself.
2. Commit `unity/Assets/StreamingAssets/FirstMet`, then `node tools/make/build.mjs` and `node tools/make/island-files.mjs`, which says how many texts it put in the build.
3. `node tools/check/first-met.mjs`: seconds. **Right when** it exits 0 (`forms-fresh` asks one part of it, and is among the guards). Read what is in no list.
4. `node tools/check/guards.mjs forms-met`, and `node tools/measure/play/first-visits.mjs <folder>`: with the driver's store put aside and with it kept. The store is put back at the end (after a kill: `forms.mjs put-back`).

**The PC**: one command, `node tools/measure/play/forms-tour.mjs`, and then the two steps it names. See "The PC, by names".

`forms.mjs stops --fresh` sails toward a city without and with `-warm-ahead`; `forms.mjs start --rounds 3` compares the starts.
