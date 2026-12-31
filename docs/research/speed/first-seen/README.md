# No stops the first time something is seen (brief 591)

**No Unity was here.** Nothing below has run in the game, on Direct3D 11 or on any card. It compiles as Unity would, and the rules are tested without Unity. Every ms is the PC's to say.

## In short

1. **The PC had the whole machinery and nothing to feed it.** The Mac's recording names 383 forms and is used at every start. For the PC the same code looked for a recording, found none, and did nothing.
2. **One command now makes it:** `node tools/measure/play/forms-tour.mjs`. No hand on it. It starts the game as each of the seven start files does, goes to every place on your list, and prints how many forms each added.
3. **What takes long is made while the screen is dark, and only then.** The rest is made a few a frame. While one plays, no form known to take over 5 ms is ever made ahead.
4. **It should be short.** The Mac's 383 names are only 221 different forms once words a pass never reads are taken off. With all places I reckon some 360 for the PC.
5. **A likely cause of the 1.7 s above the clouds was found**, by reading: the frame in which a mountain with clouds first comes near draws every mix of the clouds at once.
6. Few forms could be taken out for certain: 15 of 1,951, and 2 in a build with the mountain.

A **form** is one shader, one pass and the words that are on.

## 1. What the game had, and why it did not help the PC

| Part | On the Mac | On the PC |
|---|---|---|
| A recording with the build | 15 chapters, home to the gorge; no river, castle or cave | none |
| Making ready at the start (`-warm-ahead`, on for everybody) | home behind the dark, the rest a few a frame | logs "nothing: no recording" and stops |
| `ShadersMet`, a list made by hand on 25 December, made ready before the first scene | left out | 161 forms, from before the low haze. Everything drawn has that word now, so for those shaders the list is for nothing |

**Three things would have gone wrong if the Mac's way had simply been run on the PC:**

- The list `ShadersMet` is made ready before anybody listens, so what it holds would have been in no recording. And with a recording, the next build leaves the list out. A development build is now made without it.
- What the Mac's tool joins is pipeline states, and there are none on Direct3D 11.
- A dear form would have been made in the middle of play, as a stop of our own.

**What Unity's pages for 6000.3 say** (read on 30 December):

| Page | It says |
|---|---|
| [BeginTrace](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.Rendering.GraphicsStateCollection.BeginTrace.html) | states are traced only where `SystemInfo.supportsParallelPSOCreation` is true |
| [WarmUp](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.Rendering.GraphicsStateCollection.WarmUp.html), [WarmUpProgressively](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Experimental.Rendering.GraphicsStateCollection.WarmUpProgressively.html) | elsewhere they fall back to `ShaderVariantCollection.WarmUp`, and the count is then of forms |
| [ShaderVariantCollection.WarmUp](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/ShaderVariantCollection.WarmUp.html) | "fully supported on DX11" |
| [Other methods to warm up shaders](https://docs.unity3d.com/6000.3/Documentation/Manual/shader-prewarm-other.html) | `GraphicsStateCollection` is the way it recommends on DirectX 11 too |
| [Trace and manage PSO data](https://docs.unity3d.com/6000.3/Documentation/Manual/shader-pso-trace.html) | tracing works in a development build alone |
| [Shader loading](https://docs.unity3d.com/6000.3/Documentation/Manual/shader-loading.html) | the stop comes when the driver makes its own version, at the first draw |

No page says that Direct3D 11 is a machine without parallel states, nor whether its warming holds the frame. The code asks the first and measures the second.

## 2. The tour

Three hours or so, never timed. Each line is one start of the game or more.

| Your list | How it goes there |
|---|---|
| home by day, rain, storm, night, under water | a scripted player, as on the Mac |
| both castles, inside and out | start files 2 and 3; the hall by day and after dark; every place of the island's plan |
| the river, mouth to source | start file 4; seven places by the course itself, by day, in a low sun and at night |
| the nine cities | a world has five. In world 1: chalk, cone, giant, cliff, hulks. Stilt, bone, salt and caps each in a scene of its own |
| the cave, above the clouds, under the sea | start files 5 to 7, at the eyes they were judged from |
| the moor | with it the nearest island of each of the 22 kinds, and the dinosaurs' |
| each kind of high cloud | **one form for all five:** they differ by numbers and share one word, so no kind is visited by itself |
| the last boat, the rocks at sea | **not in this branch.** Both join by themselves once the game has their switches. The rocks' way (`first-trip.txt`, 3.4 km) is a guess: nobody has checked that it passes one |

It ends with a table: a place, the forms it was first to draw, their ms, how many take over 5 ms. A place that adds none is left out.

## 3. When they are used

| When | What | At most |
|---|---|---|
| the screen is dark | the nearest place's, then every form over 5 ms wherever it belongs, then the rest | the dark is kept five seconds longer at most |
| a start that had no dark (the cave, under the sea, a game that goes on) | the same, behind a black screen of ours | five seconds |
| one plays | the rest, the nearest place first | 3 ms a frame |

**How long:** 360 forms at one a frame and one frame in eight left free are 7 s of play at 60 frames a second. In a test 1,000 forms of 2 ms are done within a minute. What the dark costs is the sum of the dear ones; the tour's table says it for each start.

**If the dark is too short for all dear ones, the rest stay to be met,** and those stops remain. The log counts them.

## 4. What would still be missed

Every shader of the game has a line in `tools/lib/forms-where.mjs`: where the tour draws it, or why not. A test is red for a new one without a line. It rests on reading the code that makes each material.

| Not drawn on the tour | What was done |
|---|---|
| a whale and its spout; one's shadow on the cloud; the unicorn's tracks; brown streams after rain; letters in the air; pools | their forms are put on the lists by name, from the shaders' text |
| running sand, rain on houses, a storm at sea, a low sun, lightning, turned over every place | worked out over all that was drawn |
| the giant bird overhead (its shadow gives eight shaders another form) | the same |

**Not covered:**

- **Shaders that compute** (foam, wet sand, the small waves; on the Mac the clouds' trace): no list of Unity's can hold them.
- **Middle and low detail:** the tour is at high detail, which draws the most. Low detail has a form of rock of its own (`_ROCK_PLAIN`) that is on no list.
- **A switch in no start file** (`-dirt-stays`, the islands of spires, stems and cut tables).
- **The dear ones' own time:** the ms come from the tour. If the PC's driver has kept forms from an earlier run of that very build, they are too low.

## 5. A bad recording does no harm

`core/Tests.Player/WarmByNameTests.cs`, all green:

| The list is | What happens |
|---|---|
| old: shaders, passes or words are gone | those are skipped and counted, the rest made |
| of another game altogether | nothing is made, and it ends |
| of another card, slower or faster | the pace is measured in the dark; what would take over 5 ms here is left alone |
| of another kind of drawing (the Mac's) | read as empty |
| broken, cut short, with Windows' line ends | read as far as it is whole |

## 6. Fewer forms

Every form of every shader was compiled for Direct3D 11 with each word on and off, by Unity's newer compiler: 2,756 programs, of which **513 are the same to the byte as another.** Most of those are left out of a build already, or are Unity's own words.

| Taken out | Before | After |
|---|---|---|
| leaves: the shade and the depth passes ask only for the palm's word at a dot | 40 | 34 |
| broken rock: the pools' word at a corner | 452 | 446 |
| spray: mist at a corner, falling at a dot | 10 | 8 |
| the rock by a fall: its bed at a corner | 10 | 9 |
| **all shaders, by `shader-forms.mjs`** | **1,951** | **1,936** |
| the clouds before a mountain: two words never on together (a build with the mountain; the count above does not know this rule) | 8 | 6 |

The leaves, spray and fall rock that are left were compiled again: byte for byte as before. This saves the build a little and **the player's stops next to nothing**.

**Looked at and left, for it is not certain:**

- The forms without the low haze, 541 of the 2,756. No player meets them, but `-not low-haze` and the tools that compare do.
- The pass of depth alone. By URP's code it is never drawn here, but two cameras of ours draw into depth.
- The sea from high up beside a hull. It looked impossible and is not: one can stand in the nest on the mast.

## What is right, what is not, what comes next

**Right:** all 87 assemblies compile; the changed shaders pass the newer compiler for Windows and the Mac; the lint ends "no errors"; the tests of what was touched pass, not the whole set. The older compiler was not run: each form left was there before. The joining was tried once on the Mac's lists dressed up as the PC's, and those were thrown away.

**Not right, worst first**

1. **Nothing has run in Unity.** The tour's scripts may stand in a hill or a wall; that costs a form or two, not the run.
2. **Whether warming on Direct3D 11 truly spares the first draw is Unity's word, not ours.** NVIDIA's driver may do part of its work only when something is drawn.
3. The cave's 3.3 s and the river's 2.8 s are not proved to be the driver's.
4. The stop above the clouds (`CloudFeature.cs`, `everyMix`): on this tour those forms are recorded and made in the dark. The drawing of them all in one frame is still there.
5. The black screen at a start that had none is new to the eye.

**Next, for the PC**

| | Do | Look at |
|---|---|---|
| 1 | Clear NVIDIA's `DXCache` by hand (the user's to do), the Editor open | |
| 2 | `node tools/measure/play/forms-tour.mjs --only home,cave` first, then without `--only` | each start says `recorded`. After the first of the two it ends `NOT kept`, for the others are still to come; after the second it must not |
| 3 | Read the table; commit `unity/Assets/StreamingAssets/FirstMet/WindowsPlayer-Direct3D11` | a start's seconds behind the dark: over 5 and some stops stay |
| 4 | Build for play; `DXCache` cleared again; start files 4, 5 and 6 | `STOP` lines; `WARM AHEAD done ...`: how many over their time, how many dear ones left |
| 5 | The same with `-not warm-ahead` added, `DXCache` cleared | the stops without it |

**If 4 is no better than 5,** the driver waits for the drawing: then each form must be drawn once behind the dark, one dot large, as the clouds already do.
