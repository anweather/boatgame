# What one player feels on a first visit (#1771)

Measured on the Mac (an M2 Pro, macOS 15.7), 2026-12-27: one player alone, everything new on, 1920x1080, by
`node tools/measure/play/first-visits.mjs <folder>`. **Empty**: the driver's kept shaders put aside before the run, as on a Mac that never had the
game (whether an update of the game empties them is not known). **Kept**: the same once more with what the last empty run left.

## In short

- **Now** (this branch): one can move **25 s** after the click and not 78, and no stop at home, on the dock or on the way out is over **0.2 s**.
- At a great city one stop is left, of **0.97 and 1.04 s**: the ice wall coming in sight, 3 km off, in no list yet. It is the next stage's.
- With a kept store nothing is slower: starts of 11.8, 11.8, 11.2 s against develop's 11.7, 12.0, 11.8, and the same frame rates to 0.2 a second.

## The recording made again, 29 December (#1816)

One plain build of 737868cfb, twice: with the old recording, and a copy with only the new one and its texts put in. Every run with an empty store, all stops over 100 ms: how many, ms in all, *the longest*.
Each number is one run.

| story | the old recording | the new one |
|---|---|---|
| dock | 7: 3078, *1194*; 9: 3305, *1199*; 8: 3226, *1208*; 10: 3439, *1190* | 3: 334, *117*; 3: 1131, *914*; 1: *100*; 1: *110*; 1: *122*; 2: 235, *135* |
| one can move, s (dock) | 37.2, 35.5, 36.7, 35.2 | 32.7, 30.2, 34.1, 31.5, 31.3, 32.1 |
| trip | 17: 12253, *2850* | 1: *106* |
| Mawas (`bone:13`) | 19: 6172, *1315*; 16: 5842, *1312* | 10: 2239, *764*; 12: 2238, *454* |
| Rik (`bone:1`) | 21: 11496, *2905*; 22: 11620, *2884* | 6: 865, *255*; 7: 1132, *249* |
| `chalk:1`, the eight switches on | 28: 12860, *2852*; 25: 12609, *2861* | 9: 1396, *226*; 11: 1602, *252* |

- With a kept store: moving after 25.7 and 26.3 s, now 26.5 and 25.7; at the dock the longest 136 and 111, now 128 and 114.
- **The bounds** hold but one: a stop of 0.9 s at the start in one run of the dock's six. The dark ended while a worker still had the last of home's chapter in hand, a form of the land, and the
  drawing waited for it: 641 ms in one more run of three with the driver traced. Mended the same day: home's two chapters are made ready side by side and the dark waits for both (`first-met.md`).
  Ten more empty starts, the same build with the two changed parts put in: every stop at most 116 ms, moving after 30.4 to 34.1 s, the dark kept for them once, 0.04 s, and in two more after them 0.3 and 0.4 s, at most 110 ms; three beside them without the mend 32.3 to 33.8 s.
  Three with a kept store: 25.5 to 25.8 s, nothing waited for.
- Mawas is jumped to as soon as one can move, before the ice's chapter is ready: hence its 764 and 454. A player who sails there has it ready long before.

## Since the low haze, 28 and 29 December

develop as of 50c58787b, an empty store, the longest stop, ms. The recording was made before the low haze, which is now on in all the game draws, so home and the way out went back.
**Trial**: a copy of the build whose recording had the haze's word written into its forms by hand. It is no recording; it was made only to see what one will do.

| story | develop, one run each but the cities, two | the trial |
|---|---|---|
| dock | 10 stops, 3108 in all, *1059* | 1 stop, *101* |
| trip | 13 stops, 8429 in all, *2868* | 3 stops, *159* |
| Mawas | *1348*, *1326* | *953*, *937* (two runs) |
| Rik (`bone:1`) | *2872*, *2796* | *1184* (one run) |

- **The ice wall's stop at Mawas is proved**, 0.9 to 1.0 s: of 916 ms given to the driver 409 were the wall's, 351 its reflection's, 82 the surge's and 51 the mist's; and after a minute at sea
  looking at the ice it was gone in two runs of two, while after a minute looking the other way it was there.
- **Rik's two stops of 1.2 s** are the layered cliffs (`Boat/Broken Cliff`), 1.7 s of the driver's, and the same rock drawn many at once, 1.6 s: by the code its fallen stones. Home has no such rock.
- The haze's own: one form of the sea, 1.9 s, and one of the land, 4.2 s.
- With the store kept no stop at either city was over 0.4 s.

## Every run

All of develop as of dfb23a0da and this branch's tools. **develop**: with the PC's list (the branch built without the Mac's recording, so that the trip can be led the same way; code that is off is all it
has over develop). **No list**: neither the list nor anything made ready (the branch's build, `-not warm-ahead`). **Now**: 0ee9ebbbc.
Stops are all over 100 ms: how many, ms in all, *the longest*. Each number is one run.

| build, store | moving after, s (dock; trip) | dock, 2 minutes | ten minutes at home | trip, 15 minutes | city |
|---|---|---|---|---|---|
| develop, empty | 78.6, 77.6; 77.7 | 8: 3394, *1544*; 9: 3537, *1528* | not run | 10: 5694, *1693*; the second ran aground | 14: 5841, *1577*; 15: 5824, *1466* |
| no list, empty | 41.9, 34.9; 34.4, 34.9 | 11: 5337, *2365*; 14: 5655, *2380* | not run | 25: 10402, *3149*; 24: 11383, *3151* | 20: 9222, *3237*; 19: 8925, *2969* |
| **now, empty** | 25.7, 25.0; 24.9, 24.6 (home 25.2, 24.7) | 1: 129, *129*; 1: 130, *130* | 4: 558, *172*; 4: 474, *135* | 3: 421, *170*; 3: 460, *194* | 8: 2515, *966*; 7: 2450, *1041* |
| develop, kept | 14.3 | 3: 324, *109* | not run | not run | 9: 1503, *453* |
| no list, kept | 12.9; 14.7 | 4: 581, *196* | not run | 4: 3439, *2130* | 11: 1777, *372* |
| **now, kept** | 14.6; 12.9 (home 13.1) | 3: 383, *134* | 3: 381, *150* | 1: 128, *128* | 8: 1780, *515* |

- **Of the stops now** with an empty store one a run is mostly drawing (127 to 172 ms at home, the dock and the trip; the ice wall at the city). The rest are the game's own work and are there with the
  store kept too: at the city `CrewChart.Feed` 305 to 321 ms, `Fog.Plan` 142 to 302, `Islands.Update` 179.
- develop's second trip was stopped by hand: the raft lay on the sand at (594, 873) after the rain began and was not led on. A row of one.
- The two trips of one build are the same: at each turn of the way no more than 2 m and 3 s apart, in the same weathers, the hour within 0.2.
- The game's window was behind another in these runs. An earlier run of the same build with it in front: 25.7 s; 3 stops, 402 ms, *165*.
- One run before these fell over (a kept worker's code jumped to an address that was none, 45 s in). Two gate runs of 24 and 26 December fell over the same way, without this branch's code. Its cause is not known.

**The bounds, empty store:** moving within 35 s: met. No stop over 0.5 s in ten minutes at home and on the dock: met, 0.17 s. None over 1 s on the way out: met on this way, 0.19 s. None over 1 s at a city: not met,
one run of two by 41 ms.

The stories: **dock**, one wakes on the starting island, is put by the village's fire, walks to the dock's head and stands there 40 s looking round. **Home**, `land/tries/home-ten.txt`: the starting island,
the water, two houses, wind, calm, rain, a storm in sight, a torch, the evening and the first of the night. **Trip**, `first-trip.txt`: the raft led by the world's clock from 250 m off the dock, 3.4 km
in fair wind, wind, rain, a storm in sight and the open sea at night, the player seated. **City**, Mawas (`bone:13`): the raft put 3 km off, then 510 m off the quay, sailed in. The city's time until one can move is not a player's.

## A kept store, turn about

This branch, develop, develop, this branch, ...: a start, then the bench's views, both builds with everything new, one store that both had filled before.

| round | start, now | start, develop | fair sea | storm near | the village | the dock |
|---|---|---|---|---|---|---|
| 1 | 11.8 s | 11.7 s | 30.1, 30.0 | 26.0, 25.9 | 20.6, 20.5 | 27.6, 27.5 |
| 2 | 11.8 | 12.0 | 29.9, 30.0 | 26.0, 26.0 | 20.7, 20.6 | 27.6, 27.6 |
| 3 | 11.2 | 11.8 | 30.1, 29.9 | 25.9, 25.9 | 20.6, 20.5 | 27.6, 27.5 |

Frames a second, now then develop. While the weather's forms are still being made ready, the 5 s after one can move, the frame rate was not measured by itself; no stop over 100 ms came of it.
**So `-warm-ahead` is on by default** where a build has its machine's recording and, on the Mac, its texts.

## Forms no list held

The texts the driver was asked for that the build's own pack does not hold, one run each with an empty store (a form is two texts, a compute shader's part one):

| | in no list, of all met | ms of the driver's |
|---|---|---|
| the walk to the dock (what the guard `forms-met` plays) | 9 of 252 | 169 |
| ten minutes at home | 13 of 256 | 234 |
| the trip | 6 of 249 | 240 |
| the city | 21 of 264 | 639 |

By name, from the same stories traced in a development build: footprints on the sand (the dock and home), a coal's shadow as it fades and the plain Lit shader by a lamp's shadow (home), a whale (the trip). The rest
of the counted texts no trace names; compute shaders are in no list, and that they are the rest is a guess. The city was not traced: of the ice's seven shaders none is in a list (`tools/check/first-met.mjs`).

**The guard's limit:** 12 was a guess; 9 was measured, twice (9 of 252 and 9 of 254). Proposed: it stays at 12, which leaves room for one new form and fails at the second.

## Which stop was what, before

Measured on develop 3072302b7, with the PC's list. Its trip was sailed by the tool and not led, so it is another way than the table's.

Times from that finished build; names from **one development build** (its times are not used), which writes what Unity gives the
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

From 2026-12-25 (9e5002916) the project preloaded `Assets/Boat/ShadersMet.shadervariants`, 161 forms gathered on the PC in the Editor. The stack in the 51 s before the first scene is
`WarmupPreloadedShaders`, one form at a time on the main thread. It knows no pipeline states, and Unity says that on Metal it can make the wrong ones. It lacks `SAND_RUNS`, `GROUND_UNDERFOOT`, `KIT_WET`
on instanced houses, the waterfall at home and the ice, so the land, the grass and the sky were compiled again behind the game's own dark screen. A Mac's build leaves it out now; the PC's still has it.

## What was tried on the way

2026-12-27, a trial piece put into the build without the PC's list, an empty store, the walk to the dock, **one run each**. The recording was one
walk's (116 forms, 135 states) by a development build.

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
- **In the finished build** 24 states at a time behind the dark left home's to be made while one played (stops to 0.23 s); every chapter whole held the first step of the bodies 1.4 s; home's two whole and the weather's a few a frame is what stands.
- **A list older than the build**, tried: a copy with `SAND_RUNS` given a name no shader has, the land's shader another id and the waterfall's rock another name, 42 lines in the three files. The game started, said its chapters ready and threw nothing.
- **What could still go wrong:** on a slower Mac the dark may end with home's chapter in a worker's hand, and then the game stands for what is left of it (it was done 1 to 2 s before the dark ended here). Not tried on another Mac.
