# What one player feels on a first visit after an update (#1771)

Measured on the Mac (an M2 Pro, macOS 15.7), 2026-12-27, on the finished build of develop 3072302b7: one player alone,
everything new on, 1920x1080, by `node tools/measure/play/first-visits.mjs <folder>`. **Fresh**: the driver's kept shaders put
aside before the run. **Kept**: the same story once more with what the last fresh run left. Every run played its story to its
end with the window in front. Nothing is mended yet.

## In short

- One player alone is not stopped for 10 s. The longest stop once one can move is **1.3 s** on the way to the dock, **3.0 s** on
  the first trip out, **1.6 s** on arriving at a great city. The 10 s belong to three copies of the game on one Mac.
- The larger wait is the start: **77 s** from the click until one can move, against **13 to 14 s** with the store kept. 51 s of
  it come before the first scene, with nothing of the game's own on the screen.
- Every stop that is mostly drawing is the driver's. With the store kept there are none at the dock or the city; on the trip those left are
  of forms its store had not met.

| | fresh, runs | kept |
|---|---|---|
| one can move, after the click (dock) | 77.0, 76.7, 77.2, 77.0 s | 14.2, 13.3 s |
| of that, before the first scene | 51 to 52 s | 0.8 s |
| **dock**: stops that are mostly drawing | 7, 7: 2.8, 2.9 s in all, longest 1316, 1335 ms | none |
| other stops (the game's own work) | 4, 2: longest 232, 143 ms | 2: 116 ms |
| **trip**: mostly drawing | 8, 5: 9.0, 7.2 s in all, longest 3033, 3024 ms | 6: 2.4 s, longest 935 ms |
| other stops | 0, 4: longest 160 ms | 4: longest 128 ms |
| **city**: mostly drawing | 9, 10, 9: 4.7, 4.7, 4.9 s in all, longest 1579, 1461, 1461 ms | none |
| other stops | 6, 8, 6: longest 282, 313, 231 ms | 6: longest 378 ms |

The stories: **dock**, one wakes on the starting island, is put by the village's fire, walks to the dock's head and stands there 40 s looking
round. **Trip**, the raft from 250 m off the dock, sailed by the tool toward the nearest great city, 8 minutes, the player seated.
**City**, Mawas (`bone:13`): the raft put 3 km off, then 510 m off the quay, sailed in, the player ashore (in one of the three fresh runs the
tool did not get up onto the quay; the arrival itself was played).
The city's and the trip's times until one can move are not a player's: the tool begins them in its own way.
The weather is the seed's own each time, but the trip is not sailed the same to the metre, so what it meets, and when, differs.
The dock's stops are from its last three runs: in the first three the tool's own screenshots made stops of 105 to 170 ms, and it takes none now.

## Which stop is what

Times from the finished build; names from **one development build** (its times are not used), which writes what Unity gives the
driver, and from its call stacks. "In the list" is `ShadersMet` (below).

| Where | ms, fresh | drawing | kept | What was new |
|---|---|---|---|---|
| starting island, one can move | 203, 203 | 184, 194 | none | no form named: a pipeline state |
| starting island, 2 s on | 1316, 1335 | 1226, 1252 | none | the home's waterfall and its rock, seen from there: Fall Rock (590), Gorge Water, Gorge Falls and Falls Mist with `_HOME_FALL`, Tree Picture. None in the list |
| the village's fire | 158, 232, 131; 202, 124 | 73 to 134 | none | the words in the air (WordsInAir, 68), the rest unnamed |
| the way to the dock | 647, 678 | 635, 662 | none | Kit with `INSTANCING_ON KIT_WET`, the wet house (440), Ashore (344) |
| the same, next frame | 235, 234 | 220, 220 | none | no form named |
| trip, put on the raft | 3033, 3024 | 2920, 2911 | none | Land with `SAND_RUNS`, with and without `LAND_UNDERFOOT` (4600), Sky with `SKY_STORM` (1500), Run Off (1000); part of it was compiled before the stop |
| trip, 700 m east, first run | 187, 555, 445 | 180, 547, 430 | 179, 562, 446 | Grass with `GROUND_UNDERFOOT` (545), then no form named |
| trip, first run | 939 | 923 | 935 | no form named |
| trip, the wind drops | 2409, 1269; 2507, 1302 | 2392, 1228; 2500, 1287 | none | Land with `LAND_UNDERFOOT` and **without** `SAND_RUNS` (2400), then no form named |
| trip, later | 169; 168, 183 | 146 to 172 | none | `_MAIN_LIGHT_SHADOWS` came on at one of them; no form named |
| city, 3 km off | 924, 932, 1205 | 892, 893, 892 | none | the ice wall (IceWall, IceReflect, IceSurge, IceMist: 896) |
| the same | 1579, 1461, 1461 | 1576, 1458, 1453 | none | no form named |
| the same | 722, 725, 717 | 659, 662, 651 | none | Sky with `SKY_STARS_HELD` and no `SKY_STORM` (660) |
| the same | 767, 756, 774 | 743, 734, 754 | none | no form named |
| city, sailing in and ashore | 8 of 107 to 193 | 89 to 188 | none | Tone Curve `NIGHT_EYE` (75), Far Lights, DoorwayDark, City Windows, PersonFade, Unlit with fog |

The city itself is not dear: no drawing stop of over 193 ms from 510 m off to the quay. No mesh was found to be the cause of any stop. The
game's own stops (up to 378 ms) are there with the store kept too: `CrewChart.Feed` 268, `Fog.Plan` 102, `VillagePeople.Where` 137, `Sea.Remember` 122.

**Weather turns shaders over.** `SAND_RUNS` is on for the whole land while a gust could move sand (`LooksCompiled.Sand`). When the wind drops it goes off,
the land asks for another form, and the trip stops for 2.4 and then 1.3 s in open water. A list recorded in one weather would miss that.

## Why each is paid for twice

A stack taken through the trip's stops shows both halves on Unity's drawing thread:

1. **The shader's text is compiled on the player's machine** (`newLibraryWithSource`): 2.6 s of the 50 s watched. Unity names these.
2. **Then its pipeline state** (`newRenderPipelineState`): 2.4 s. Unity names none of these. They are the stops with "no form named".

**What it would take to name the rest:** the states recorded by `-record-forms` hold the shader of each, but not when; a line in
the development build each time the count of states grows would do it. The game's own `STOP` line could not name
either: it looks for new shaders 5 s apart at most, skips a material it has seen though its keywords changed, and leaves out what has no renderer.

## The start: a list made on the PC

Since 2026-12-25 (9e5002916) the project preloads `Assets/Boat/ShadersMet.shadervariants`, 161 forms gathered on the PC in the Editor. The stack
in the 51 s before the first scene is `WarmupPreloadedShaders`, one form at a time on the main thread. It knows no pipeline states, and Unity says
that on Metal it can make the wrong ones. It lacks `SAND_RUNS`, `GROUND_UNDERFOOT`, `KIT_WET` on instanced houses, the waterfall at home and the ice, so
the land, the grass and the sky are compiled again behind the game's own dark screen (17 s by Unity's word). What its 51 s save later: below.

### The same without that list

A trial build (`number/without-the-pcs-list`, one line of GraphicsSettings, never to merge), 2026-12-27, measured the same way. Stops that are mostly drawing:

| empty store | with the PC's list | without |
|---|---|---|
| one can move, after the click (dock) | 77 s | **34.4, 33.8 s** |
| of that, before the first scene | 51 to 52 s | 1.6, 0.6 s |
| dock | 2.8, 2.9 s in all, longest 1.3 s | 4.8, 5.0 s, longest 2.1 s |
| trip | 9.0, 7.2 s, longest 3.0 s | **24.4**, 11.7 s, longest **9.0**, 2.9 s |
| city | 4.7, 4.7, 4.9 s, longest 1.6 s | 8.4, 7.4 s, longest 3.2 s |

With the store kept: 12.9 s to moving; no drawing stop at the dock or the city; 4 on the trip (3.3 s, longest 1.7), of forms its store had not met.

So the list does save something: some 2 s at the dock, 3 to 4 at the city, 3 to 17 on the trip. It costs 43 s before that. The two trips differ because they are not
sailed the same and meet other weather. The city runs' time to moving (66 s) is not a player's: the tool begins them its own way.

## What was tried to end it: trials only, the finished build not yet measured

2026-12-27, a trial piece put into the build without the PC's list, an empty store, the walk to the dock, **one run each**. The recording was one
walk's (116 forms, 135 states) by a development build. These are trials of the way, not the result: the game's own code for it is written and has not run.

| | one can move | stops over 100 ms |
|---|---|---|
| nothing made ready (no list) | 33.6, 33.8, 33.9 s | 11 to 14, 5.2 to 5.3 s in all, longest 2.1 to 2.2 s |
| the recorded forms made ready one at a time while one plays, as `-warm-ahead` was | 34.6 s | 24, 9.3 s in all, longest 2.1 s: **worse** |
| all of them at once before the scene, or just after it | 43.5, 44.6 s | 5 and 6; longest 1.2 s |
| the shaders' texts given to the driver first by 12 threads of our own, then all at once before the scene | 25.0, 28.0 s | 4; 1.1 to 1.2 s in all, longest 0.5 and 0.6 s |
| the same, with their functions too, the threads beside the scene's loading, all at once after it | **20.0 s** | 3; 0.8 s in all, longest 0.36 s |

- **Why one at a time made it worse:** Unity makes the pipeline states on its workers, but the shader's text is compiled while the frame waits, up to 1.4 s for one form.
- **Why the threads help:** the driver keeps what it compiled by the text and its settings, whoever asked. 188 texts took 20.7 s one after another as Unity asks
  for them, and 3.2 to 5.0 s on 12 threads with the driver told to compile many at once. When Unity then asks for a text it is answered at once.
- Each text's functions are made a second time with numbers set in them: another 4.7 s held in one run, the most for one 0.5 s. They can be given ahead too.
- With a kept store all the texts Unity asked for took 49 ms.
- **Not known yet:** the finished build's numbers, ten minutes at home, the trip by its fixed way, the frame rate and the start with a kept store, how many forms no list held.
