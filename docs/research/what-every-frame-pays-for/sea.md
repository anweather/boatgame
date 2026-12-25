<!-- Read from the code and partly timed on 2026-12-24 at fb87bb846, before the mends in README.md: lines are as they were then. -->
# Audit: what each frame and physics step pays for in Sea, Sky, Far, Air, Sound, Meteor, World

All paths under `unity/Assets/Boat/Scripts/`. Read at fb87bb846. Nothing in the repository was changed; the benches are in
(a bench not kept) (`B1.cs.txt`, `B3.cs.txt`, `B4.cs.txt`, `B.cs`, `FogMended.cs`), a copy of `core/World` compiled against the game's own files.

**How to read the numbers**
- **[measured]**: the game's own C# timed in plain .NET 8 on this cloud machine, which was loaded (load average 15 on 4 cores), so +-50%.
- **[guess]**: my estimate for the build. A player's build is Mono (`ProjectSettings: scriptingBackend Standalone: 0`), usually 1.5 to 4 times slower than .NET 8 for this code. One check: `WeatherCells.Now` is 4.1 ms here, and `WeatherGathered.cs`' own comment says 5 to 9 ms in a build.
- **[read]**: seen in the code, not timed. Nothing at all was timed in Unity.
- Physics runs at **80 Hz** (`TimeManager.asset`: 1764000/141120000 = 0.0125 s), at most 0.1 s a frame: 1.3 steps a frame at 60 pictures a second, 2.7 at 30, 8 at 10 or fewer. A slow frame buys more steps.

## B. The worst ten, dearest first

### 1. The fog wall looks for fog at 32 places every frame: 6 to 12 ms in .NET, some 870 KB of garbage a frame
**Chain:** `Sky.Update` Sky/Sky.cs:376 -> `FogWall` Sky/SkyFog.cs:111 -> 2 x `Sample` :149 -> for each of 16 `WallSteps`: `FogKnown` Sky.cs:358 -> `Fog.Known` Fog.cs:507 -> `SitesAround` :540; then `Fog.At` -> `Lying` :155 -> `PlanTogether` :561 -> `SitesAround` again, then `Plan` :384 for each site and period (up to 36).

**Why dear:** every `Key` (:353) carries a copy of the whole `PaceSettings` (72 dials, about 300 bytes) and every lookup hashes all 72 (0.9 us) and compares all 72 (1.05 us) [measured]. A place costs up to 36 keys built and looked up three times over, and two lists of 36 keys (13.9 KB each).
- `Fog.Known` 55-105 us, `Fog.At` 170-230 us, the pair x 32 = **5.5 to 12 ms a frame (one outlier 20), 867 KB** [measured, no early-out]. A way that meets the wall stops early, so this is the ceiling, not the mean. In a build I guess 10 to 30 ms.
- **When:** `ownWeather && (BankHere.haze > 0 || fogComing)`, the eye not itself in the fog. Over 9 world days at five places that held **30% of moments at the home dock, 53-77% elsewhere** [measured, 180 moments a place]. In thick fog (`FogHere >= 0.5`) `Sample` returns at once and it is cheap.
- **Why nobody saw it:** `FogWall()` has no `Cost.Of` of its own (it hides in `Sky.Update`), and views with forced weather, or on the first breeze (`breezeUntil` infinite), skip it.

**What the answer depends on:** seed, hour shift, pace (changes only from the menu), clock, place. The plans are fixed for ever.

**Mend, same answers:** hold the pace once, not in every key: a small class made by comparing the pace once a call, its hash kept, the key holding the reference. Tried in `FogMended.cs`: **0.7 to 2.7 ms, 165 KB, 46,080 of 46,080 answers identical, 8,165 of them in fog.** The rest: do not list the sites twice (`FogKnown` then `Fog.At`); reuse the list. `Calm.Key` (Calm.cs) and `Fog.Cell` carry the same pace and want the same mend. Going from 2 ways a frame to a time budget would change how fast the wall follows, so it is a second step.
**Core:** yes (`Sky/Fog.cs`; `core/Tests.Sky/Fog*Tests.cs`). `SkyFog.cs` is not. **Confidence: high** on cause, share of time and mend; the build's milliseconds are a guess.

### 2. The sea's memory: once a second the main thread waits on ten weathers of the whole wide sea
**Chain:** `Sea.Update` -> `Publish` -> `Waves` Sea/Sea.cs:110 -> `SeaMemory.Mix` -> `Remember(tick+1)` SeaMemory.cs:37 -> `SeaPastsAtOnce.Fill` Sea/SeaPastsAtOnce.cs:22 `Schedule(...).Complete()` -> 10 x `Sky.PastAt` Sky.cs:817 -> `WeatherHere.Past` WeatherHere.cs:105 -> `WeatherCells.Now` at its default **90 km**. It can equally fall in a physics step.

**Why dear:** `Now` lays about 1,645 storm sites (47 x 35) and their showers, then only one place is read. 4.1 ms each [measured]; managed jobs, not Burst. Ten jobs over the workers and the main thread is one to three rounds: **a hitch of about 5 to 20 ms every second [guess]**, and it holds the worker threads the hulls' sea wants. `unity/docs/sea-and-waves.md:47` still says about 1 ms a lag.

**Mend, same answers:** keep the lows and highs at 90 km but gather storms and showers only near the place (`WeatherAhead.Near`, 1 km, as the forecasts do). [measured] **4.12 -> 0.275 ms; weather identical at 6,000 of 6,000 places and times (930 with storm, gust or shower), wind, stillness and calm at 600 of 600, the whole `Past` at 400 of 400.** Do NOT simply pass 1 km to `WeatherCells.Now`: that drops far highs and the wind moved by up to 0.16 m/s (293 of 300 apart). Not covered by the test: `-storm-line`, a set ruin day, an hour shift. Later, ask for the next second's on a task; that changes the place asked by a second's sailing, so not to the bit.
**Core:** yes (`WeatherHere`, `WeatherCells`, `Storms`, `Showers`, `SeaMemory`); `SeaPastsAtOnce` no. **Confidence: high.**

### 3. One height of the sea is 64 waves summed five times in plain Mono, asked dozens of times a frame
**Chain:** `Sea.HeightAt`/`Sample` -> `SeaSampler.One` Sea/SeaSampler.cs:130 -> `Pack` (64 waves) + `Point` :29 (4 rounds of cos + 1 of sincos = 320 waves' sums; near a shore 5 `OpenSeaHere` more) + `BedAt` (every raised island) + whirlpools, currents and rings. `Point` is Burst only inside the job; called here it is managed code, with `float4` structs Mono handles badly.

**Cost:** the same sum in `SeaWaves.Sample` is 9 to 24 us [measured]; **about 25 to 60 us a call in a build [guess]**. No cache by place or time.

**Who asks each frame [read]:** `Spray.Step` bow :351 (hulls within 200 m) and deck :400 (within 60 m), every hull there is, moored ones too; `Underwater` :192 and `Waterline` :111 both work out `LineFor` for the same camera (1 each, 6 each within 1 m of the surface, plus `UndrawnHeight` and `OpenShare`); `SeaByEarSound` :147 two; `DeedSound.Logs` :375 one for every free loose part; the anchor stone :340; `IcebergBody` 9 a physics step a berg and one a growler; and the sailor, fires, tow and boats outside my folders. At a dock with ten hulls that is 25 to 50 calls, **1 to 2.5 ms [guess]**.

**Mends, same answers:** (a) keep `LineFor`'s answer for the frame (camera, clock), so the second asker pays nothing; (b) in `Spray` gather bows and decks into one `SampleMany`; (c) give `One` a last-few-places cache keyed on (place, clock, origin, level). (b) moves from Mono to Burst sums, so it can differ in the last bit: harmless for spray, not to be done for anything the scripted run's hash rides on. **Core:** `SeaSampler` no; the sums (`SeaWaves`, `Surf`) yes. **Confidence: high** on cause, medium on the call count.

### 4. The wave set is chosen anew at every physics step: 560 waves mixed and fully sorted
**Chain:** any first ask at a new clock -> `Sea.Waves` Sea.cs:110 -> `Mix` (560 lerps) -> `SeaWaves.Set` SeaWaves.cs:239 -> `Array.Sort(sortKey, sortIndex)` :274 over all 560 -> `Advance`. `GameClock.Now` differs in every step and again in `Update`: 2.3 times a frame at 60 pictures, 3.7 at 30, 9 at 10.

**Cost:** `Set` 8 to 28 us warm (up to 69 cold), the sort 87% of it [measured]; Mono's sort of keys with items is likely 3 to 5 times that. **0.1 to 0.5 ms a frame, near 1 ms on slow ones [guess].**

**What it depends on:** the two ticks' energies, which change **once a second**, and how far between them we are.

**Mend, same answers:** once a tick, drop every wave whose larger energy of the two ticks is below the room-th largest of the smaller ones: it can never be drawn in that second. Sort only the 70 to 100 left. `drawCut` and `floatCut` read `sortKey[room]`, so keep room+1. **Mind equal energies:** `Array.Sort` is not stable, so a tie could swap two waves of one energy; a test should compare the drawn set over many seconds. Not tried. **Core:** yes (`SeaWaves`, `SeaMemory`; `Tests.Sea/SeaMemoryTests`). **Confidence: high** on cause, medium on size.

### 5. `Pack` asks the wind shadow once for every wave
**Chain:** `SeaSampler.One` and `Schedule` -> `SeaWaves.Pack` Sea/SeaWavesForJobs.cs:16 -> `Share(i, world)` -> `Share(tag, world)` SeaWaves.cs:440 -> `Sheltered` -> `WindShadow.Waves` -> `At`, a loop over the hills, for each of some 55 wind waves at **one and the same place**. `Shares` (`low`) and `BreakersForJobs` already ask it once; `Pack` was missed.

**Cost [measured]:** at the home dock, 2 hills, 14.7 us as it is, 3.7 asked once; 25 us at another place with 2 hills. It runs on **every** height (no. 3) and for **every active hull every physics step** (`HullsAhead.ScheduleAll` Boats/HullsAhead.cs:65): 30 to 80 Packs a frame at the dock, **0.3 to 1.5 ms [guess]**. With no hill near `windShadow` is null and it is nothing: of 400 places within 30 km one in ten had a hill, the most 2. Home is one of them.

**Mend, same answers:** `float low = Sheltered(world);` before the loop, used where `tag < 0.5f`. One line, the same call with the same argument, so the same to the bit. **Core:** `SeaWavesForJobs.cs` no; `WindShadow`, `SeaWaves` yes. **Confidence: very high** on cause and mend.

### 6. Every boat with a mast gathers 20 km of storms for itself, all in one frame, once a second
**Chain:** `MastLightningInPlay.Update` -> `Gather` Meteor/MastLightningInPlay.cs:65 -> for each boat not stowed with a `Step`: `MastLightning.FlashOver` :78 -> `WeatherCells.Now(..., 20000)`. It has its own `Cost` line, but its mean over a second's frames looks small.

**Cost:** 1.9 ms a boat [measured], fair sky or not: **three boats some 6 to 15 ms in one frame, every second [guess]**.

**Mend, same answers:** gather within `WeatherAhead.Near`: `FlashNear` counts only what stands within its own radius. [measured] **1.88 -> 0.44 ms, 4,000 of 4,000 identical, 593 of them with a flash near.** Then a boat a frame, and none when the sky's own systems hold no flash. **Core:** `MastLightning` yes. **Confidence: high**; the number of boats is not known to me.

### 7. The clouds' weather maps: 32,768 texels mixed in Mono and two textures uploaded with their mips, nearly every frame
**Chain:** `Sky.Apply` Sky.cs:559 -> `ShowWeatherMaps` :1219 -> `WeatherMapBlend.Show` -> `Mixed` x 2 WeatherMapBlend.cs:77 -> `Shown`: `CopyFrom` + `Apply(true)` x 2. A blend lasts 0.5 s and a new bake begins every 0.5 s, so it is hardly ever settled.

**Cost:** the mixing 0.13 ms [measured], **0.25 to 0.5 ms in a build, and two uploads with mips on top [guess]**.

**Mends, same answers:** the mix is whole-number arithmetic, so a `[BurstCompile]` job `.Run()` over native arrays gives the same bytes; or skip when `t` (0 to 256) has not changed. On frames where a bake lands add `Ceilings` Sky.cs:1076 (0.95 ms [measured], cold) and three `WeatherCells.Wind` at 0.16 to 0.29 ms, nearly all of it no. 1's keys. **Core:** `WeatherMapBlend`, `WeatherMapBake` yes. **Confidence: high** on cause, medium on size.

### 8. The ears ask the ground's shape some 20 times a frame ashore
**Chain:** `EarsHeard.LateUpdate` -> `Look` -> `LandRound.Horizon` Sound/EarsHeard.cs:84, 7 x `Islands.HeightAt` (22 on frames each half second); `Voiced` -> `Between` -> `Farness.Longer` :181, 9 more and a `Linecast`; `SeaSound` and `SeaByEarSound.Ashore`, one each at the same place. `HeightAt` finds the island among those raised, then runs `IslandPlan.Shape`; nothing is kept.

**Cost:** 7 to 9 us at home, 1.6 to 2.2 on an ordinary island [measured]: **0.15 to 0.5 ms a frame on the home island [guess]**, plus 3 rays. At sea it is nearly nothing. Broken cliffs' `brokenTop` was not timed.

**Mend:** same answers: keep the last place's ground for the two `Ashore`s, and skip `Between` when neither the ear nor the voice has moved. Near enough: the raised ground's grid instead of the plan. **Core:** `LandRound`, `Farness`, `IslandPlan` yes. **Confidence: medium.**

### 9. The whole weather at a point, for things that change twice a second
`WeatherCells.At` is 4 to 24 us [measured] (130 storm sites round the place, every low, cell, shower and some 700 gust fronts); the sky's systems change every 0.5 s, yet nothing is kept.
- `ScarWatch.Step` Meteor/ScarWatch.cs:76 -> `Stirred`: whole weather and wind for **every fresh scar within 420 m, every frame**, used only for the odds of pebbles.
- `FarShapes.Update` Far/FarShapes.cs:262-263 -> `FarSightsDrawn.Draw` :52: the storm at each far smoke and bird sight, every frame, **before** the test whether it is in reach at all, though `Hand` runs only ten times a second.

**Cost:** 10 to 40 us an ask **[guess]**; 0.1 to 0.8 ms beneath broken cliffs or among villages. I could not count the scars or sights: the core's plan listed none among 35 far shapes.
**Mend, same answers:** ask the storm after the reach test; keep each place's answer until the sky lands new systems (a version number bumped in `Apply`). `Sky.StormAt`, the byte map, is 100 times cheaper but not the same number. **Core:** `ScarWatch`, `FarSights`, `WeatherCells` yes. **Confidence: high** on cause, low on size.

### 10. Small sums done afresh for nothing, together some 0.2 to 0.5 ms [guess]
- `FarHaze.DrawnSideBySide` Air/FarHaze.cs, from `CloudFeature.Read` :462 each frame: 1,024 colours through `IReadOnlyList`, three interface calls each: 15 to 63 us [measured], perhaps 100 to 200 on Mono. Mend: take the array. Same answers. Core: yes.
- `SeaPublished.Waves` + `FarWaves.Pick` in `Sea.Publish`: 5 to 17 us [measured]. `Pick` could follow the set of no. 4.
- `LivingSound.Ease`: `Key.StartsWith("cricket")` for every voice every frame is a culture-aware comparison. Mend: a flag on the voice.
- `WindLines.Step`: 30 `Gradient.SetKeys` and `SetPositions` a frame, and a job waited on for 30 places, dead lines too.
- `Spray.Systems` builds an array at each ask, but only on still frames. Not a cost in play.

## Shared queries: what a call costs

| Query | Cost | Kept by place or time? |
|---|---|---|
| `sea.HeightAt` / `Sample` | 9-24 us .NET; 25-60 Mono [guess] | No |
| `sea.SampleMany` | Pack, a job, a wait; about 1 us a place on the main thread before and after [guess] | Only a hull's own ask ahead (`SeaAhead`) |
| `sea.Waves`, first at a new clock | 10-30 us .NET | By clock, origin, weather: good, but each physics step is a new clock |
| `sea.WindAt`, `Gust` | 5 sines, and 0.05-0.4 us of wind shadow [measured] | Gusts by clock. Fine |
| `sea.SteadyFlow` | 0.3 us [measured] | Currents by place, 1.5 km. Fine |
| `sky.StormAt` | A byte map, bilinear | Yes. Fine |
| `sky.WeatherAt` | 4-24 us [measured] | No |
| `WeatherCells.Wind` | 160-290 us, 14.6 KB [measured]; nearly all `Fog.Eased` | No |
| `sky.FogAt`, `Fog.At` | 170-230 us, 13.9 KB [measured] | Plans kept, but the keys are the cost |
| `WeatherCells.Now` | 4.1 ms at 90 km, 0.28 for one place [measured] | No |
| `Calm.Regional` | 2-7 us [measured] | Plans kept |
| `islands.HeightAt` | 1.6-9 us [measured] | No |
| `IslandsSeen.Near`, 9 km | 5-8 us, 5 KB [measured] | Tiles kept by the plan |

## A. Every callback

us a frame are for a build and are guesses unless a measured part is named in B. "Same again" is what is asked though nothing changed.

### Sea
| Where | Calls | How often really | Over | Same again | Garbage | us | Dearest when |
|---|---|---|---|---|---|---|---|
| Sea.cs:379 `Update` | FindBend, FollowStorms, Follow, Publish | Every frame; bend and wind shadow each 2 s or 250 m; storms' swell each 5 s, gathered on a task | 64 waves, 36 globals | 560 sorted (no. 4); lace, detail, look numbers and tables never change | None but bend's lists (5-10 KB each 2 s) | 150-600; **5,000-20,000 once a second** (no. 2) | Each whole second |
| Sea.cs:312 `DrawnFor` | Follow, Publish | Editor only; not hooked in play | - | - | - | 0 | - |
| SeaFoam.cs:131 `LateUpdate` | One compute step | Every frame | 1024 x 1024 on the card | Constants set again | None | 20-40 | - |
| WetSand.cs:70 `LateUpdate` | One compute step | Every frame, even far from any land | 512 x 512 on the card | All of it when no shore is within 77 m | None | 10-25 | - |
| SmallWaves.cs:94 `Update` | 20 dispatches, 3 mips | Every frame | 256 x 256 x 3 | Bands, sizes, logs | None | 60-120 | - |
| Wake.cs:117 `LateUpdate` | Command buffer: bodies, 1-3 steps | At 60 Hz of game time; hulls looked for each 1 s, `GetComponentsInChildren` each 10 s | Hulls, blades, crew | Hulls outside the 128 m square drawn too | None | 40-150 | Many hulls; the 10 s look |
| Waterline.cs:76 `LateUpdate` | `Underwater.LineFor` | Every frame | 1 height; 6 near the line | The same line `Underwater` just made | Closure near the line | 30-60; 400+ near the line | Swimming |
| Underwater.cs:122 `LateUpdate` | `Clear`: LineFor, bed, surge | Every frame | 1 or 6 heights, 9 bed looks | As above | 2 closures under water | 30-60; 500+ | Eye at the surface |
| SprayClouds.cs:127 `Update` | Crests, Cliffs | Every frame; crests only in a gale (from strength 3.5); cliffs from 1.2 m seas | 80 crests, 320 feet | - | `Watch` each 2 s | 5; 200-600 | A gale by cliffs: 2-3 jobs waited on |
| Spray.cs:236 `Update` | Flecks, each hull's bow and deck, rain | Every frame | Every hull; to 270 crests; to 400 drops | Moored hulls (no. 3) | None in play | 100-1,500 | A dock full of boats; a great storm |
| WindLines.cs:67 `Update` | One SampleMany, WindAt each line | Every frame with wind | 30 lines | Dead lines sampled at the eye | None | 60-200 | A gale |
| SeaKeptOut.cs:30 `Begins` | One keyword | Each camera | - | - | None | 1 | - |
| SeaSampler.cs:24, BreakersForJobs.cs:19 `Execute` | Burst jobs | Each ask | n places x 64 waves | - | - | Worker threads | - |
| SeaPastsAtOnce.cs:12 `Execute` | `Sky.PastAt` | Once a second x 10 | 1,645 sites | No. 2 | Lists | In `Sea.Update` | - |

### Sky
| Where | Calls | How often really | Over | Same again | Garbage | us | Dearest when |
|---|---|---|---|---|---|---|---|
| Sky.cs:367 `Update` | Apply, table, Gust, FogWall, probe | Every frame; weather bake each 0.5 s on workers; `Air` (33 marches of 32 steps, 17 us each [measured]) each 0.5 s; probe each 2 s | About 40 values, most written to the material and as a global | No. 1, no. 7; constants (coverage, density, base, top, looks); `DuskSteady` worked out 8 times | **To 870 KB with fog about**; about 45 KB each 0.5 s | 400-900; **+10,000-30,000 with fog about** | A bank within 4.5 km |
| Sky.cs:291-292 flash out of the probe | One global | Each camera, reflections only | - | - | None | 1 | - |
| Sky.cs:297-298 `ShowAsPlayed`, `PutBack` | - | Editor only | - | - | - | 0 | - |
| ForestBeacon.cs:123 `Update` | Rain and cap meshes | Every frame; the forest within 70 km | 2-4 draws; 2 rows of 64 heights a frame at first (~0.5-1 ms) | - | None | 10-40 | First 32 frames near home or the forest |
| Lightning.cs:161 `Update` | Gather, flashes | Every frame, all sites even in fair sky | 1,645 sites x 2 | The list changes only each 0.5 s | None | 20-60 | A storm in sight |
| CloudsWatched.cs:19 `Update` | Frame timings | Every frame, only on a full-cloud card | - | - | None | 1-5 | - |
| CloudFeature.cs:208 `RecordRenderGraph` | 4-6 passes, one read back a frame | Every frame | 1,024 texels read back | No. 10 | None seen | 100-300 | Low sun |
| CloudFeature.cs:510, 537 | One pass each | Reflection cameras; every frame with the sea of clouds | - | - | None | 10-20 | - |
| ToneCurveFeature.cs:43, StormGradeFeature.cs:40 | One blit each | Every frame; only near a storm | - | - | None | 10-20 each | - |
| OverPicture.cs:31, 69 | Words' meshes | Only while words are shown | - | - | None | 1; 30 | A talk |

### Far, World
| Where | Calls | How often really | Over | Same again | Garbage | us | Dearest when |
|---|---|---|---|---|---|---|---|
| FarShapes.cs:226 `Update` | Make, a draw an island, sights | Every frame; who is wanted: each 250 m, on a worker | 30-35 islands [measured] | Reach, bounds; no. 9 | `things.RemoveAll` | 60-300; one mesh raised a frame 500-3,000 | Coming to new islands |
| AirInPlay.cs:12 `LateUpdate` | `AirShown.Write` | Every frame | 256-long array, 7 globals | - | None | 10-15 | - |
| SmallStandIns.cs:111 `LateUpdate` | `fading.RemoveAll` | Every frame; all LODs set anew when the view's angle moves 0.5 degrees or more | Every small thing (one Unity null test each) | The whole list walked each frame to find the dead | On a zoom: arrays for each | 10-100; **thousands while the view zooms** | A spyglass or a zoom in a town |
| EffectClockShown.cs:21 `Set` | 2 globals | Each frame | - | Loop never changes | None | 1 | - |

### Sound
| Where | Calls | How often really | Over | Same again | Garbage | us | Dearest when |
|---|---|---|---|---|---|---|---|
| EarsHeard.cs:50 `LateUpdate` | 3 rays, a bearing, one line, a want a voice | Every frame; lee and over each 0.5 s; room each 0.3 s | Every playing voice | No. 8 | A delegate or two | 150-700 | Ashore at home |
| SeaByEarSound.cs:44 `Update` | 2 heights, a hull's points in one job, 3 gusts | At most 61 a second | 13 loops | Ground at the eye | Small arrays in `Step` | 120-300 | Aboard |
| SeaSound.cs:74 `Update` | Gust, ground, whirlpools | Every frame | Boats | Ground at the eye again | None | 20-50 | - |
| PlacesSound.cs:45 `Update` | Surf, woods, rain | Every frame; surf looked for each `LookEvery`, stands each 0.5 s | 5 surf points, stands, 93 rays' hits | Rain walks 93 hits when dry | A closure a frame | 30-100 | A wooded shore in rain |
| WorldSound.cs:106 `Update` | Fires, falls, birds, rookery | Every frame; birds each 0.25 s, colonies each 5 s | Village fires | Fires' places and size | None | 20-60 | Village |
| DeedSound.cs:120 `Update` | Feet, boat, loose parts | Every frame | **Every loose part, a height each** | A part at rest | None | 20-100; +25-60 a free part | A wreck's logs about |
| LivingSound.cs:52 `Update` | Strokes, beds | Due and Ease every frame; the rest 10 a second | Souls within 90 m | No. 10 | Rows and closures at 10 Hz | 10-30; 200-600 at 10 Hz | A busy town |
| TownSound.cs:42 `Update` | Ease; Hear | Hear 10 a second, only within 420 m | Every sound's spots x rooms | - | **Heavy at 10 Hz**: LINQ, arrays of doubles, string keys | 10; 300-1,500 at 10 Hz | A town with the older town sounds |
| HumsHeard.cs:53 `Update` | Each murmur | Every frame | Those speaking | - | None | 2-20 | A crowd talking |
| BankReader.cs:42 `Update` | 65,536 samples copied | Only while banks are read | - | - | None after the first | 1; 500-1,000 while reading | The first minute, a new town |
| UnderEar.cs:20 `Update` | One ease | Every frame | - | - | None | 1 | - |
| RoomPlayed.cs:25, EarCeiling.cs:13, EarPathPlayed.cs:37, UnderEar.cs:28 `OnAudioFilterRead` | Sample loops | Each audio buffer, on the **audio thread** | Each playing voice x the buffer | - | None after the first | Not the main thread; 40+ `EarPath`s could crowd the audio thread | Many voices |

### Meteor
| Where | Calls | How often really | Over | Same again | Garbage | us | Dearest when |
|---|---|---|---|---|---|---|---|
| MastLightningInPlay.cs:46 `Update` | Gather, Look | Once a second; places the glow each frame | Each masted boat | No. 6 | Lists reused | 1; **3,000-5,000 a boat once a second** | Any time |
| StormRoguesComing.cs:30 `Update` | Freaks, rogues | Once a second, the keeper only | `FindObjectsByType<Boat>`; crews | `Every<Boat>.All` is at hand | An array | 1; 100-500; far crews a whole `WeatherAhead.At` each | Crews far apart |
| ScarsInPlay.cs:27 `Update` | ScarWatch.Step | Every frame; who is near each 1 s | Scars within 420 m | No. 9 | None | 5; 20-60 a scar | Beneath broken cliffs |
| IceCalvings.cs:34 `Update` | Calvings near | Returns at once unless within 15 km of the ice | Blocks while one falls | - | When a slab breaks | 1; 50-200 | The ice wall |
| Icebergs.cs:222 `Update` | Each berg | Returns at once with none | - | - | A closure | 1; 20-50 a berg | - |
| IcebergBody.cs:143 `FixedUpdate` | 9 heights | Each physics step | - | The same 9 places nearly | None | 0; 300-1,500 a berg | A berg cast and few pictures a second |
| IcebergBody.cs:155 `LateUpdate` | A height a growler | Every frame | Growlers | - | None | 0; 100-400 a berg | - |
| Meteors.cs:239 `Update` | Flights, waves | Only once one was cast or a storm's rogue came | - | - | None | 0; 5-20 | A wave under way |
| Lightnings.cs:108, 298 `Update`, `OnGUI` | Gathering bolts | Returns at once with none | - | `OnGUI` runs for each event once the object exists | IMGUI's own | 0; 10-30 | A cast |
| SpellCharm.cs:93, 341 `LateUpdate`, `OnGUI` | Aim, stone, icon | Only with a charm in the world | - | - | IMGUI's own | 0; 50-150 | A charm held |
| CharmHands.cs:139 `LateUpdate` | Looked-at pegs | Every frame | Shelves x kinds | Far shelves too | None | 5-15 | - |
| CharmShelf.cs:109, CharmGlow.cs:82 `LateUpdate` | A flag; a glow | Every frame while there | - | - | None | 1 each | - |

## C. What only Unity can time

Counts read from the code, a frame in play with everything on:
- **Global shader properties:** `Sea.Publish` 36 directly (some 10 of them arrays, to 64 vectors) and about 9 more in `SetRough`, `CalmWater`, `PublishWhirlpools` and `PublishWindShadow`; `Sky.Apply` and `NightSky` 39 `SetF`/`SetV`, each written twice (the skybox material **and** a global), and some 25 more globals. In all about 150 to 180 a frame. About 25 never change in play.
- **Compute dispatches:** 22: small waves 20 (1 + 16 + 3), foam 1, wet sand 1; the clouds' trace 1 to 2 more where computed. Three `GenerateMips`.
- **Blits:** sky table each frame; cloud shadows and the sun's disc every second frame.
- **Read backs:** the far haze each frame; cloud shadow at most one at a time; ambient light each 2 s.
- **Textures uploaded by the processor:** the two weather maps nearly every frame, with mips made on the main thread (no. 7); region and ceilings each 0.5 s.
- **Meshes uploaded:** the fog wall every frame it shows (66 corners, bounds worked out anew); each far sight 10 a second; one far island a frame at most as they are raised.
- **Transforms written:** sea surface, sun, the camera's sheet or ball, about one a placed voice (tens), whirlpool and rain sources, bergs.
- **Property blocks:** a hull in the wake each, far islands handing over, caps 2 to 4.
- **`Graphics.RenderMesh`:** 30 to 40 far islands, their towns and lights.
- **Jobs the main thread waits for:** `HullsAhead.Wait` each physics step; `SeaPastsAtOnce` once a second; then each `SampleMany` scheduled and waited on at once: wind lines, spray's crests, spray clouds' crests (2) and cliffs, the ears' hull, the ears' crests. 1 to 7 short waits a frame. Worth a marker: how long `Hull.SeaWait` is in the second `Sea.Remember` falls.
- **Native calls in loops:** `ParticleSystem.Emit` once a drop, to 400 in heavy rain.

**First to time in a build:** put `Cost.Of("Sky.FogWall")` round `FogWall()` and stand at sea with a bank coming, own weather, past the first breeze; read `Sea.Remember` and `MastLightningInPlay.Update` as the **most in one frame**, not the mean.

## Verified and not
- **Verified by running the game's code:** the cost and the share of time of no. 1 and its mend's same answers; no. 2's and no. 6's mends' same answers; the sums' costs marked [measured].
- **Verified by reading only:** every call chain, early-out and count of globals and dispatches.
- **Not verified:** anything in Unity or on Mono; how many hulls, loose parts, scars, sights and masted boats a real scene has; whether the bench's places are typical. Mends 3, 4, 5, 7, 8, 9 and 10 were not tried in code (for 5 the two ways of summing were timed, not a changed `Pack`).
- **Not opened line by line:** some helpers behind the callbacks (`CalvingSlab`, `Voices.Rested`, `RoomPlayed`, `EarCeiling`, `CharmAim`, `CharmIcon`, parts of `HandsAndFeetHeard`); their rows are the weakest guesses.
