<!-- Read from the code and partly timed on 2026-12-24 at fb87bb846, before the mends in README.md: lines are as they were then. -->
# What each frame pays for: Land, Life, Asks, Crossing, Legend, Ice, ValleyChem

Read-only audit, 2026-12-24. Every switch taken as on. Paths are under `unity/Assets/Boat/Scripts/`.

**How to read the numbers**
- **MEASURED**: the game's own code timed with plain .NET on the *Mono* runtime, in a copy of the repo at
  `audit-land-bench/` (a copy not kept), seed 1, `-all-new`.
  The machine is a shared 4-core cloud box with other work on it: a gaming PC is probably faster. Take ratios as firm, milliseconds as rough.
- **COPIED**: the loop copied out of a Unity-only class into the bench over the island's real data; Unity's own calls are not in it.
- **READ**: chain and counts read from the code, the time a guess.
- Run the bench: `bin/mono/bench -all-new only=<patches,cookie,gull,near,colony,signs,birds,ahead,valley,small,rock> isle=<home|birds|537591792>`.
- Two first-call times in the results (birds' first look 12 to 78 s, weather ahead 67 to 101 s) are **not** the game's:
  the bench makes whole islands on the spot, where the game answers with outlines and makes them on a worker. Ignore them.
- 42 methods were found (grep list in `land-list.txt`), all below. OnGUI: none in these folders.

## A. Every method

us = guess or measure of our own code a frame on Mono; "+U" = Unity calls on top that only the game can time.

### Land

| Method | What it calls; how often | Over how many | Asked again though unchanged | Allocates | us a frame | Dearest state |
|---|---|---|---|---|---|---|
| `Land/BuildingKit.cs:39` LateUpdate | draws thatch, 2 levels x 3 kinds; buffer only when a band changes | 6 draws | blocks set again | no (`Banded` list while fading) | 5 +U | in the home village |
| `Land/Loose.cs:79` OnCollisionStay | `GetComponentInParent<ILandBoat>` each contact, each physics step, for a free one-handed thing | 1 to 5, until they rest 2 s | the collider's boat | Unity's `Collision` | 1 to 5 | several things just dropped |
| `Land/WorldSwitch.cs:31` Update | one look test | about 5 switches | no | no | 1 each | - |
| `Land/GamePost.cs:76` Update | look test, `Present`, `round.Step`; `State()` strings each 2 s | 2 posts | the state text each 2 s | `new[]` a look (only with empty hands afoot), strings/2 s | 2 each | a round on |
| `Land/Islands.cs:80` Update | `Look`, `ShowNearOrFar`, 25 raising steps' `EveryFrame`, `Draw` in 3 rounds | 1 to 5 raised islands x 25 steps | see B2, B3, B6 | 48 B + a delegate a stand; `CliffRockStep.Stream` a new List each frame | **500 to 2500** +U | on or beside a planted island |
| `Land/VillageStandIns.cs:195` LateUpdate | LOD follow, band roofs, early-outs good | 1 | no | no | 2 | - |
| `Land/CoconutsLying.cs:48` Update | each 0.4 s | 40 to 100 nuts x pulls | no | no | 1 | - |
| `Land/Castaway.cs:871` Update | `Blow`, `things.Tick` (always, also after the raft is built) | all loose things, 20 to 40 | `Rests`/`LandedTimber`: 1 to 2 sea heights a moving thing a frame (12 us each); `Looked` walks things, nuts, resin trees, flax | delegate in `Flax.Prune` | 20 to 80 | timber drifting off the village, torch in hand |
| `Land/VillageShade.cs:149` LateUpdate | only when the eye moved 0.5 m | shadow cells (tens) | no | no | 2, 50 when moved | - |
| `Land/SandPatch.cs:236` LateUpdate | `HeightAt` twice, compute, furrows | 1; 5 heights + one `GetComponentsInChildren` a boat inside the 32 m square | boat's keel depth each frame though she lies still (B10) | List growth only | 20 to 150 +U | a boat drawn up beside the player |
| `Land/Footprints.cs:62` Update | ground ray and `IsGround` each frame afoot; sea each 0.2 s | up to 600 prints | mesh built again for every 12.5 cm walked (B10) | small lists | 10 to 60, **340 when rebuilt** +U | walking a beach with a long trail behind |
| `Land/Sandcastles.cs:62` LateUpdate | hands, knocks, `LookUnder` 0.2 s | 40 heaps at most | rebuilt with the sand's `Version`, also with **no heap at all** | 2 closures a rebuild | 5, 20 to 200 on a rebuild | walking by castles |
| `Land/VillagePatches.cs:211` Update | 4 steps/s a building, 10 `Emit`/s, **at any distance, also far at sea** | 6 huts and the dock, 14,443 patches | thatch counted each step (62 us all seven); every patch searched for smoke 10 times a second (110 us) | a closure a step | 25 on average, spikes of 110 to 230 MEASURED | drying after rain (228 us a round), a fire |
| `Land/Loom.cs:226` Update | `Racked()` twice, scales the cloth each frame | loose things x 2 | cloth's transform written though unchanged | no | 3 | flax drying: 3 curves set |
| `Land/WashUp.cs:74` Update | early out; looks each 1 s when swimming | - | no | 1 list a look | 1 | adrift |
| `Land/Flotsam.cs:47` FixedUpdate | 3 to 6 sea samples a floating thing | floating logs | no | no | 40 to 80 a thing a step | several logs in the water |
| `Land/Village.cs:282` Update | carries 1 to 8 smokes, 1 fire, 6 to 12 hearths, glow, nearest torches | see left | smoke curves set each frame though the wind moves slowly; lights' intensity | no | 30 to 60 +U | night, fog. **No distance gate** |
| `Land/Tow.cs:42` FixedUpdate / `:85` LateUpdate | one line, 6 points | towed logs | no | no | 3 / 3 | - |
| `Land/DockBell.cs:35` Update | look test; fog each 6 s | 1 | no | no | 1 | - |
| `Land/Torch.cs:180` Update | light, 4 particle systems' modules, wind | 6 torches, burning ones only | about 20 particle module writes each | no | 8 each +U | night in the village (and anywhere: no distance gate) |
| `Land/VillageMast.cs:242` Update | look test; `Rests` once loosened: 1 sea height a frame | 1 | no | no | 1 to 15 | the mast lying loose |
| `Land/CanoeYard.cs:128` Update | scans things, `SetActive` 4 | loose things | `Show` writes each frame | no | 3, +12 a free resin lump | - |
| `Land/FlaxStand.cs:38` Update | bundles left | up to 12 an island | asked each frame, changes by the day | no | 0.3 each | - |

Inside `Islands.Update` (not Updates of their own, but paid here): `BrokenCliffsStep.EveryFrame` (B6), `LandShownStep.Draw` (B3),
`IslandPlantStand/PlantStand/FloraStand/ForestStand/PalmStand.Draw` (B2), `GrassShells.Draw` (a draw a shell, mesh handed up each 6 m moved),
`CliffRockStep.Stream` (forest island only: every 2 m chunk's distance, a new List and a sort each frame, READ about 20 us),
`GorgeRaisingStep.Hang` (only within reach of the bridge; moves the solid planks each frame), `CayStep.Alive`, `SurfStep.Looked` (5 globals).

### Life

| Method | What; how often | Over how many | Asked again though unchanged | Allocates | us | Dearest state |
|---|---|---|---|---|---|---|
| `Life/Birds.cs:77` Update | `Flocks.Fly` each frame, `Look` each 2 s, draw | home 90 bodies, bird mountain 528 | each bird's own fixed numbers (6 to 12 hashes a bird a frame), see B5 | no (1 to 1.5 KB a look) | **160 to 550** MEASURED + about 50 to 150 drawing | the bird mountain by day |
| `Life/Fish.cs:102` Update | swims every fish of the schools within 70 m | bait 90, reef 36, ... : 100 to 300 | swum at night and seen from the land alike | no | **207 for 250 fish** COPIED | over a reef |
| `Life/Whales/Whales.cs:115` Update | poses every whale of the groups found (within 2.6 km), water, prints, sound | 1 to 4 whales | posed whole though 1.5 to 2.6 km off and not drawn | 0 to 0.5 KB | 16 a whale MEASURED + 3 sea heights (37) each within 1.5 km; 65 to 250 | a cow, calf and three near |
| `Life/Reef.cs:79` Update | `Islands.Ready` (all islands x 25 steps, twice) each frame; up to 36 patches; growing: 64 steps, raycasts waited for | patches in 70 m | `Ready` when nothing is to be made | no when settled | 20 to 40; growing 500 to 2000 (guess) | coming in over a reef |
| `Life/AshoreAnimals.cs:148` Update | hands moment to a worker; puts the last mesh up | planted islands within 520 m | see B8: the weather ahead each 5 s | closure, `FoodOn` list | 30 to 60 +U; **1000 to 2200 each 5 s** MEASURED | thorn scrub, all in sight |

### Asks, Crossing

| Method | What; how often | Over how many | Asked again though unchanged | Allocates | us | Dearest state |
|---|---|---|---|---|---|---|
| `Asks/Drawn/TradeInPlay.cs:126` Update | mats, hands, `Show` 5 times a second; palms, gull, look test each frame | 2 stands, about 10 things for sale, 20 to 40 loose things | `Show`'s key text written 5 times a second within 70 m | 2 iterators a frame; 5 to 20 KB five times a second | 10, 50 to 150 five times a second; **the gull, B7** | the 47 s a day the gull is about |
| `Asks/Drawn/HandsAndPurses.cs:163` LateUpdate | purses, chests, palms, mats | crew 1 to 8, 2 chests, up to 5 held-out hands, jobs x `IndexOf` over the homes | keys written ("purse 3", "chest up 12") each frame | strings and closures, about 1 KB a frame | 10 to 25 | in the village |
| `Crossing/HalfWayShown.cs:37` LateUpdate | everything half way within 2.4 km | 1 to 3 things | cask/canoe: 5 sea heights a frame even 2.4 km off (60 us) | iterators | 10 to 80, **800 to 1000 over the gulls' shoal** (B4) | within 60 m of the shoal |
| `Crossing/ShoreSignsShown.cs:64` LateUpdate | signs of the isles within 17.5 km | 8 isles of 320 (seed 1, from home) | `ShoreSigns.Given` list made again for each isle | 864 B a frame | 7 to 9 MEASURED +U; birds at dusk about 20 | dusk |
| `Crossing/SomebodyKnows.cs:83` Update | each 1 s | 320 isles | - | small | 0; 20 to 60 a second | - |
| `Crossing/SeatsAtViews.cs:39` Update | each 1.5 s | raised islands | - | no | 0 | - |

### Legend

| Method | What; how often | Over how many | Asked again though unchanged | Allocates | us | Dearest state |
|---|---|---|---|---|---|---|
| `Legend/Shown/Legends.cs:102` LateUpdate | sorts raised islands; while the shadow passes fills a 128 x 128 picture and hands it up | 16,384 texels | the picture is the same but for the sun's slow turn while the wings are still | iterators, closures | 5 idle; **3100 to 4700** MEASURED while the shadow passes | the bird mountain, a clear day (B1) |
| `Legend/Drawn/Dinosaurs.cs:177` LateUpdate | crew, hunt, voices on the main thread; bodies on a worker | 4 to 12 long necks asked where they are twice a frame for their steps' sound, 1 island | voices of herds far out of hearing | closure, text none | 30 to 100 (guess) +U | among the herd |

### Ice

| Method | What; how often | Over how many | Asked again | Allocates | us | Dearest state |
|---|---|---|---|---|---|---|
| `Ice/IceWallDrawn.cs:73` Update | globals; far away it ends at once; bites each 2 s, mist each 2 s | 1 strip | wall and brash renderers' `enabled` written | no | 5; hand-over a step a frame | a calving bites the face |
| `Ice/IceBrashDrawn.cs:32` Update | band's points in 140 m set on the swell | 5,543 points (241 x 23), about 300 to 450 ridden | **the whole 5,543-point mesh handed up each frame** for those 450 | no | 100 to 200 +U (66 KB) | under the wall; far south nothing |
| `Ice/IceDriftDrawn.cs:60` Update | up to 512 riders sampled, a 512-texel texture handed up | 50 to 512 pieces | texture handed up with no rider near | no | 50 to 150 +U | among the ice |
| `Ice/IceDriftDrawn.cs:115` FixedUpdate | solids follow; set each 1 s | tens of colliders | **colliders moved every physics step** by a slow drift, though no boat may be near one | - | 5 +U | among the ice |

### ValleyChem

| Method | What; how often | Over how many | Asked again | Allocates | us | Dearest state |
|---|---|---|---|---|---|---|
| `ValleyChem/ValleyChemShown.cs:113` Update | 6 ticks a second, cut in parts to 3 to 4 ms a frame | 81 chunks awake round a player | the whole tick runs with **nothing burning** | not looked at | **1800 to 3000 every frame** MEASURED: 18 to 30 ms a tick | anybody on or near the valley isle; nobody within 580 m: 3 |

## B. The worst eleven, dearest first in the state each is dearest in

B0 to B3 matter most; B0 was found last and is numbered so.

### B0. The valley's chemistry: 1.8 to 3 ms of every frame on the valley isle, nothing burning. MEASURED
- Chain: `ValleyChemShown.Update` :113 -> `Slices` -> `ValleyChemistry.StepOne` (`ValleyChem/ValleyChemistry.cs:219`) -> the core's `Slice`.
  A tick takes 18.4 ms (box quiet) to 29.5 ms (box busy) with 81 chunks awake (Plan 0.5 to 0.8, the rest slices, none over 0.81), six a second: 1.8 to 2.95 ms a frame at 60.
  It is spread on purpose (budget 3 to 4 ms), so no frame looks bad and it hides in plain sight.
- Depends on: the cells, the players' places (read at Plan), wind and hour. No Unity object.
- Once everybody is gone it falls to 0.02 ms a tick: no mend needed there.
- Safest mend: run the same `StepOne` chain on one low worker, one tick a task. Take players, wind and hour at the start as now, let deeds
  (`Finish`), `Look` and `Send` wait for the finished tick. Order of parts unchanged, so the hash (`Valley.Hash()`) must come out the same: a ready test.
  Watch: anything that reads `Valley` between ticks must read the finished state.
- Second question, not answered here: why 81 chunks with nothing afoot cost 18 to 28 ms. A profile of the slices by stage is the next step.
- In core: yes (`ValleyChemistry`, `ValleyCellLook`, the chemistry package). `ValleyChemShown` is not.

### B1. The giant bird's shadow on the sun: 3.1 to 4.7 ms a frame while it passes. MEASURED
- Chain: `Legends.LateUpdate` `Legend/Shown/Legends.cs:102` -> `Shadow` -> `RocCookie.Fill` (:232, `Legend/RocCookie.cs`) -> `RocPassing.Dark` for each of 128 x 128 texels;
  then `cookie.Apply` and the light's cookie set, every frame.
- How long: a pass has 1,000 m of run-in each side at 25 m/s (80 s) plus the island's width, so 2 minutes and more, at most once in 600 s,
  while a bird mountain is raised (built within 3.2 km, dropped past 4.6 km), looked at or not. `docs/work/in-play-list.md` holds this line under 1.5 ms.
- Depends on: `Strength`, `Lift`, the sun's way, the ground's height under the shadow (soft edge), the light's axes. **Not** on where the shadow is.
- Safest mend with the same bytes: (1) an early out for texels past the reach (the sum already returns 0 there, but only after the cross products) and nothing made when
  strength is 0; (2) fill on a worker and hand up the last finished one: exact but a frame late;
  (3) between wing beats (`Lift == 0`, strength 1) keep the picture until the sun turned or the height changed by more than would move a byte. (3) alone takes nearly all of it, but is "the same to a byte", not proved the same.
- In core: yes, with `RocShownTests` holding it. `Legends.cs` is not.

### B2. An island's plants asked square by square, kind by kind, and gathered again as one looks round. COPIED
- Chain: `Islands.Update` :80 -> `Draw` -> `IslandPlantsStep.Draw` -> `IslandPlantStand.Draw` `Land/IslandPlantStand.cs:105` -> loop :119 over slots x their squares, three `TreeLevels.Toward` each;
  then `Gather` :145, `buffer.SetData`, `TreeLevels.AnyFades` (walks every matrix), then 9 block writes a draw.
- Counts (seed 1): home 1,104 squares, 5,148 slot-squares, 21,953 plants; jungle 2,046 / 17,948 / 163,032; bird mountain 924 / 10,110 / 181,177.

| Island | Doing | The loop, ms (95th) | Gathering, ms (95th) | Handed to the card a frame |
|---|---|---|---|---|
| home | standing | 0.18 (0.20) | 0 | 0 |
| home | turning 90 degrees a second | 0.22 | 0.18 (0.34) | 130 KB |
| home | sailing by, 300 m off | 0.45 (0.52) | 0 (0.52) | 21 KB |
| bird mountain | turning | 0.30 (0.42) | 0.81 (1.17) | **999 KB** |
| bird mountain | walking 3 m/s | 0.33 (0.54) | 0.35 (0.99) | 611 KB |
| jungle | standing | 0.83 (1.31) | 0 | 0 |
| jungle | turning | 0.52 (0.70) | 0.71 (1.03) | 674 KB |
| jungle | sailing by | **1.71 (2.82)** | 0.05 (0.31) | 47 KB |

- Why dear: with nothing moving, nothing can change, yet each slot-square is asked again. And one square of a kind coming into view hands up all that kind's seen plants again.
- Safest mend, same drawing:
  1. Work out the three answers per *square and level set* (the kinds share a small set of `Levels`), not per slot-square; skip a square when its seen state, its side of each line and its fades are all as last frame and settled. `PalmStand` already does this with `sides`/`settled`: copy that.
  2. Give each square-and-kind a fixed place in one buffer, written once, and draw by a list of the seen places (or by indirect ranges), so turning hands up 4 bytes a plant and not 64. Bigger job; prove by golden views.
- `PlantStand`, `FloraStand` and `ForestStand` have the same shape over fewer squares (64 m).
- In core: the squares and levels are (`IslandPlantStandShapes.cs`, `TreeLevels`); the drawer is not. Move the decision (which slot is stale, what bands) into a core class to test it.

### B3. What the hills hide, asked for every box again: 0.8 to 5.2 ms in one frame, each metre or so walked. MEASURED
- Chain: `LandShownStep.Draw` -> `HillsSeen.Look` (`LandPlan/HillsSeen.cs`; made again on a worker when the eye has moved about 1.35 m near an island, more far off) raises `Version` ->
  every drawer's `HiddenBoxes.Look` asks `BehindHills.Hides` for **all** its boxes in that frame (`IslandPlantStand` :110, `PlantStand` :117, `FloraStand` :133, `ForestStand` :166, `PalmStand` :182, `BrokenCliffsStep.Hides`, `LandShownStep` :38). A box costs 1 to 1.9 us (5 arctangents and up to 720 slices).
- Boxes: home 1,578 -> 1.2 to 1.5 ms; jungle 2,757 -> 3.8 to 5.2 ms ashore, 2.8 at 1.5 km; bird mountain 1,091 -> 0.8 ms. Walking, that is 1 to 3 such frames a second. Several islands add up.
- Also: `LandShownStep.Made.Look` :43 asks the hills for all its squares again each metre the eye moves **though the hills' answer did not change** (0.23 ms home, 0.58 ms jungle). `HiddenBoxes` keeps exactly that answer and is not used here.
- Depends on: the box and the `BehindHills` made. Nothing else.
- Safest mend: (a) keep the answer in `hidden[k]` in `LandShownStep`, asked only when `again`: exactly the same picture, one line; (b) hand the drawers' boxes to the worker that makes the
  `BehindHills` and swap the whole answer in with it: same answers, no main-thread asking.
- In core: yes, all of `HillsSeen`, `HiddenBoxes`, `BehindHills` (`BehindHillsTests`).

### B4. Sixty fish under the gulls, each asking the sea alone: 0.8 to 1 ms a frame within 60 m. READ, with its unit MEASURED
- Chain: `HalfWayShown.LateUpdate` :37 -> `Birds_` -> `theSea.HeightAt(p)` :279 for 60 fish -> `SeaSampler.One`: packs 64 waves, then 4 rounds and a sum over 64 waves on Mono, no Burst.
  One sample 12.2 us (core's `SeaWaves.Sample`, the same sum, without packing, shore or whirlpools): 60 of them 0.73 ms at least. The fish's own places cost 0.01 ms.
- Safest mend: `SampleMany` once for all sixty (Burst, on workers), as `IceBrashDrawn` does. Both are `SeaSampler.Point`, but one is Burst and the other Mono, so the last bits may differ (`SeaSampleManyTests` holds the core's `OpenSea`, not this). For fish drawn under water that is nothing.
- The same in `Lies` (4 singles) for the cask and the canoe, up to 2.4 km off: take them in one `SampleMany`; past some 300 m the lean is not seen.
- In core: `SeaWaves` yes; `HalfWayShown`, `SeaSampler` no.

### B5. The birds: 0.16 to 0.55 ms each frame, everywhere by day. MEASURED
- Chain: `Birds.Update` `Life/Birds.cs:77` -> `Flocks.Fly` `Life/Flocks.cs:128` -> `Colony.At` -> `Round`/`Out`/`AtHome` for each flying bird, then ground, neighbours, chasers.
  Home 0.16 to 0.23 ms for 43 to 90 birds (2 to 4 us a bird); bird mountain 0.36 to 0.55 ms for 528; night 0.01 to 0.02.
- Asked again: `U(bird, k)`, `Leave`, `Home`, `Depart`, `Cruise`, `Lane` are hashes of (colony, bird, k) that never change, 6 to 12 a bird a frame. `AtHome` (`Life/ColonyCrowd.cs`) asks `island.Height` whole for each bird over its crag each frame, though `GroundBelow` keeps the corners.
- Safest mend, same answers: a kept row of those numbers a bird, made with the colony (or on first ask). Leave the ground alone unless the small change to its height is accepted (kept corners are not the plan's own height).
- **Hitches beside it, MEASURED:** the first look at an island makes its colonies on the main thread (`Birds.Look` -> `Colony.Near` -> `Colony.Of` -> `Make`): 22 ms at home, 32 and 5 ms at two made islands, 0 to 1 elsewhere, once each; and when an island's rock is
  broken every perch is found again (`Colony.Spot`), 7 ms at home, 21 ms at the jungle and the bird mountain, over about 8 frames. In play the plan may still be an outline then, so the first figure is a guess for play. Mend: do both on the worker that makes the island, or `LowWork` as `Fish.cs:102` does with `Shoal.Near`.
- In core: yes (`Flocks`, `Colony*`, `GroundBelow`; `RoostAtNightTests`, `HawkOverTheRoostTests`). `Birds.cs` no.

### B6. The cliffs looked over chunk by chunk every frame, also standing still: 0.05 to 0.6 ms. MEASURED
- Chain: `BrokenCliffsStep.EveryFrame` -> `Work` :425 -> `CliffStream.Look` :516 (`LandPlan/CliffStream.cs`) then `Asks`, `Next`: every chunk held is unmarked and walked again (home 876 held, jungle 1,796, bird mountain 458), each through several dictionaries.
  Home 0.20 to 0.27 ms at the foot, 0.12 at 1.2 to 2.2 km; jungle 0.34 to 0.60, still 0.17 to 0.29 at 2.2 km; bird mountain 0.05 to 0.13. Settled and still, it answers "nothing" each time.
- Depends on: the eye, the chunks' states, the fade.
- Safest mend, exactly the same answers: while the last look gave no job, nothing is being made and no fade runs, keep the *least* distance any chunk was from one of its lines (`Within`, `Till`, `SolidWithin`, `SolidTill`).
  A chunk's distance changes by no more than the eye moves, so no answer can change until the eye has moved that far: skip until then, and look afresh after `Made`, `Baked`, `Did` or `Standing`.
- In core: yes (`CliffStream`, `CliffStreamTests`; `AWalkAlongTheFootAsksOnePieceOfWorkAFrame` would show any difference).

### B7. The gull at the stall made anew each frame, wherever one is. MEASURED in part
- Chain: `TradeInPlay.Update` :126 -> `TheGull` -> `TradeGull.Step` -> `Draw` `Asks/Drawn/TradeGull.cs:58`: destroys the bird's object and mesh, builds a recipe and `KitMesh` (0.19 to 0.29 ms, 70 KB of garbage), and raises new objects, meshes and renderers, each frame for the 47.6 s of its visit, once a day.
  **No distance is asked**: it is paid far at sea too. Unity's share (objects and meshes made and destroyed) is likely as much again or more.
- Depends on: `gull.beat` for the wings, `gull.at` and `turn` for the rest.
- Safest mend: draw nothing past `ShownTo` (70 m, or where a gull is a dot) but keep `Step`'s deciding; near, build body and the four wing pieces once and move transforms.
- In core: `GullTax`, `TradeThings`, `KitMesh` yes; `TradeGull` no.

### B8. The weather ahead asked on the main thread for each island's animals: 1 to 2.2 ms each 5 s. MEASURED
- Chain: `AshoreAnimals.Ask` -> `Weather` `Life/AshoreAnimals.cs:264` -> `WeatherAhead.At` (storms, wind, breeze, fog anew). Middle of 120 calls 1.0 to 1.7 ms, the worst 5.7 ms, 28 KB each, an island each, all on the same turn of the clock. The first at a new place may be longer still.
- Depends on: seed, place, the 5 s turn, the pace, the hour's shift.
- Safest mend: work it out in the `LowWork.Run` that `Ask` starts anyway (it has its own `Systems`): same number, no frame pays. One frame later only if taken after the step.
- In core: `WeatherAhead`, `AshoreLife` yes; `AshoreAnimals` no.

### B9. Fish swum whether or not they can be seen: about 0.2 ms for 250. COPIED
- Chain: `Fish.Update` `Life/Fish.cs:102` -> `Swim` :172, five neighbours, every hunter as a threat, then `Draw` (`LookRotation`, `TRS`). All schools within 70 m, by night, from a deck or a hill. Hunters near add a test each a fish.
- Mend: skip whole schools out of the picture and unseen from above the water. That changes where they are when next seen (they catch up with `middle`), so not strictly the same; or step on a worker, a frame late. The `schools` list is also walked once a kind (6 times) in `Draw`.
- In core: `Shoal`, `FishKind` yes; `Fish.cs` no. Move `Swim` out to test it.

### B10. Small asks round the feet on the shore. READ
- `Islands.IsGround` `Land/Islands.cs:199`: `colliders.Contains` on a **List** of Unity colliders, for every raised island (home: ground tiles, 563 solid rock chunks, the finer ones and each fallen stone near). Asked each frame afoot by `Footprints.Walk` -> `Ground`, more by `Sandcastles` and `Sound/EarsHeard`.
  Not found (a hut's floor, the dock, a deck ashore) walks every list to its end: 700 to 2,000 compares, my guess 30 to 150 us. Mend: a `HashSet<Collider>` beside the list. Same answer, no risk.
- `SandPatch.Version` rises for every 12.5 cm walked (`SandPatch.cs:236`, `spacing * 2`), and both `Footprints.Rebuild` (:88) and `Sandcastles.Rebuild` (:91) build and hand up their mesh again on it: 600 prints 0.25 to 0.34 ms MEASURED at worst (those drawn on the soft sand are skipped), 8 to 25 times a second afoot; `Sandcastles` also with no heap.
  Mend: rebuild only if the set of prints (heaps) that `Shows` differs from the last built.
- `SandPatch.KeelDepth` :487: `GetComponentsInChildren<Collider>` and every collider's world bounds, each frame, for each boat within the square, though she lies still. Mend: keep it until her transform changed. The ground's five heights a boat likewise.
- `VillagePatches`: 110 us searches for smoke 10 times a second, at any distance. Mend: `Patches` counts smoking patches as they change, as it does `BurningCount`; or ask only when the set's step moved (4 a second, one building each).
- In core: `Patches`, `VillagePatchesPlan`, `PrintQuads`, `FootprintBook`, `SandcastleBook` yes; the rest no.

## C. For things only Unity can time (counts a frame)

| Who | Transforms | Colliders moved | Meshes / buffers handed up | Blocks, materials, globals, draws |
|---|---|---|---|---|
| `IslandPlantStand` | - | - | turning: 15 to 18 buffers, 0.13 to 1 MB | 48 to 67 draws ashore, each 9 block writes; 4 to 26 from the sea |
| Palm, flora, plant, forest stands | - | - | on a change of what is seen | palms: parts x levels x shapes draws; flora 9 writes a draw |
| `LandShownStep` | - | - | joined index buffers of the 1,024 m squares that changed | renderer `enabled`, shadow mode, only on change |
| `GrassShells` | - | - | one mesh each 6 m moved | a `RenderMesh` a shell |
| `BrokenCliffsStep` | - | one chunk's solids switched a frame at most | one chunk a frame at most (`FrameShare`) | blocks while a half-second fade runs |
| `GorgeRaisingStep` | solid planks round the feet | **the same box colliders, every frame on the bridge** | - | 5 material vectors |
| `SandPatch` | - | - | compute: up to 4 dispatches settling, wash 4 a second | 4 globals, 1 keyword, 1 mesh of 384 x 384 quads |
| `Footprints`, `Sandcastles` | - | - | a mesh each, 8 to 25 times a second walking a beach | 4 floats |
| `Village` | up to 1 glow | - | glow mesh's 4 colours | 1 fire + 6 to 12 hearth lights, 3 curves a smoke, 2 globals |
| `Torch` | 1 a burning torch | - | - | light 3, particle modules about 20 a torch |
| `Loom`, `CanoeYard` | 2, 0 to 1 | - | - | 4 `SetActive` |
| `Birds` | - | - | - | a draw a kind, 1,023 vectors copied each |
| `Fish` | - | - | - | a draw a kind, 1,023 vectors copied each |
| `Whales` | - | - | - | 3 arrays of 13 a whale, 1 to 5 draws |
| `AshoreAnimals` | - | - | **the whole animals' mesh of each near island when the worker is done, nearly every frame** (4 arrays and the triangles) | 1 draw, with shadow |
| `Dinosaurs` | camera while it shakes | - | a buffer a shape in sight, and one of 2 rows | 1 to 10 draws |
| `TradeGull` | about 12 objects made and destroyed a frame (47 s a day) | - | 1 to 5 new meshes a frame | 1 to 5 new renderers |
| `HandsAndPurses` | 1 to 2 a sailor, 1 a held-out palm, 1 a mat | - | on change only | - |
| `HalfWayShown` | 1 to 6 | - | - | 1 to 3 draws |
| `ShoreSignsShown` | - | - | - | up to 7 draws, 5 vectors each |
| `Legends` | - | - | cookie 16 KB a frame while the shadow passes; tread 128 KB twice a second at night | light's cookie set again |
| `IceBrashDrawn` | - | - | **5,543 points a frame** | - |
| `IceDriftDrawn` | - | **every held piece each physics step** | a sixth of a set a frame while handed over | 512-texel texture each frame |
| `ValleyChemShown` | - | - | up to 24 chunk textures a frame after a tick with changes | - |

Ask Unity's profiler first for: `GraphicsBuffer.SetData` on the bird mountain while turning; `TradeGull` at 9 in the morning; `AshoreAnimals.Put`; `Physics` sync with the drifting ice's convex colliders.

## Verified and not

- **Verified by running the game's code on Mono:** B0, B1, B3, B5, B6, B8, the gull's recipe (B7), one sea sample (B4), the prints (B10), the village's patches, the shore signs, the whales' poses.
- **Verified by a copy of the loop over real island data:** B2, B9. The bench used 90 m for the shadow's reach where the game has 80, and a flat 98 degree view.
- **Read, times guessed:** B10's other lines, all "+U" costs, and every row of table A without a mark.
- **Not looked at:** how many islands with rock and plants stand at once in play (the figures above are for one: two or three add up); draw-thread and card costs; what `Slice` spends its time on.
- **Checked and fine:** `Islands.Look`'s `IslandPlan.Near` is asked each frame while any near island is still an outline, but costs 3 us kept; `Strewn.On` 9 us and kept a metre; `VillagePatches.Step` 4 us asleep; `ShoreSignsShown` 9 us; `WeatherCells.At` 0.6 us; `WhaleWave` nothing far from her.
