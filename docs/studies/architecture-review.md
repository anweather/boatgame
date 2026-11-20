# Boat game: architecture review (read-only)

Tree: `C:\Users\Andrew\Development\boatgame`. Note: the checkout is on `task/B164-islands-seen-far`
(not `u1-sailing-test`), with another builder's uncommitted B164 work in it (`FarIslands.cs`,
`IslandFar.cs`, edits to `Islands.cs`, `ForestBeacon.cs`, `ForestFar.cs`, `Sea.shader`). The numbers
below include that work as it stood when I read it. Nothing was edited or run in Unity.

Measuring method: line counts with `wc -l`. A file is "core" if `core/World/World.csproj` compiles it,
"mono" if it declares a `MonoBehaviour`/`NetworkBehaviour`, "unity API" if it uses a Unity type
beyond the maths (Mesh, Texture, Shader, Time, PlayerPrefs, ...), and "plain" otherwise. The
module graph comes from a script that finds every type's home folder and every other folder's
mentions of it (`deps.mjs` in the scratchpad). Nested types with common names ("Top", "Kind") add
some noise to the counts, so read them as rough sizes.

---

## 1. How much depends on Unity, and where

### By kind (unity/Assets/Boat/Scripts, 161 files, 36,434 lines)

| Kind | Files | Lines | Share |
|---|---|---|---|
| Core-built (World.csproj) | 58 | 11,036 | 30% |
| Plain, not core-built | 9 | 1,650 | 5% |
| Unity API, not a MonoBehaviour | 27 | 3,221 | 9% |
| MonoBehaviour / NetworkBehaviour | 67 | 20,527 | 56% |

(The core builds a 59th file, `Editor/WeatherTables.cs`, 696 lines, plus its own 3,307 lines in
`core/`: `CoreBoat`, `CoreBody`, `QuickRun`, and the `SeaLook` and `Weather` tools. The shim
`core/UnityMath/` is 646 lines: Vector2/3/4, Quaternion, Matrix4x4, Mathf, Color, attributes, and a
Netcode stub.)

### By module (lines)

| Module | Core | Plain | Unity API | Mono | Core share |
|---|---|---|---|---|---|
| Sea | 7,292 | 1,084 | 1,316 | 5,024 | 50% |
| Boats | 1,477 | 0 | 265 | 1,320 | 48% |
| Look | 979 | 0 | 652 | 395 | 48% |
| Life | 741 | 0 | 0 | 978 | 43% |
| Land | 301 | 326 | 363 | 4,066 | 6% |
| Play | 169 | 240 | 380 | 4,735 | 3% |
| Sound | 77 | 0 | 245 | 1,031 | 6% |
| Net | 0 | 0 | 0 | 2,978 | 0% |

The rule from `unity/CLAUDE.md` ("the plan in plain C# the core builds, the drawing thin") is
followed well in **Sea, Boats, Look and Life**. It has hardly been applied in **Land, Play and
Sound**, where the game's rules (carrying things, the start, the player's feet and hands, saving)
live inside MonoBehaviours.

### Plain logic that could be core-built but isn't (about 1,000 lines now, 1,500 with small work)

- Ready to add as they are: `Land/SandcastleBook.cs` (243), `Play/BenchViews.cs` (240),
  `Land/Torches.cs` (57), `Land/Moulds.cs` (26). They use only the shim's types.
- `Sea/IslandRocks.cs` (451) is plain except for one call to `Islands.Unit` (a static on the
  `Islands` MonoBehaviour, line 122). Once the hash moves to a shared plain class (refactor 4), it
  can be added too.
- `Sea/ShoreField.cs` (331) and `Sea/Surf.cs` (132) use only `Unity.Mathematics`/`NativeArray`
  (they feed Burst jobs). They would need a small `float2`/`math` shim or rewriting. `SeaSampler.cs`
  and `SeaWavesForJobs.cs` really are Unity (jobs).

### Plain logic buried inside MonoBehaviours

A rough count: of the 17,745 code lines in the 67 MonoBehaviour files, about 2,160 (12%) mention a
Unity API (transform, Mesh, Shader, Physics, Rpc, RenderSettings, input devices, ...). The rest is
logic that only reaches Unity through the lines around it. Examples:

- `Sky.cs`: `Felt`, `Breeze`, `FeltStrength`, `SeaStrength` (the wind and sea a sailor feels, l.
  714-757), the `Summary` weather words (l. 205-231), `ForcedHeart`/`ForcedAt`, and the cloud noise
  tables (`Cells`, `Worley`, `Lattice`, l. 1163-1312, about 150 lines of plain arrays that end up as a
  `Texture3D`).
- `LooseThings.cs`: `WhereItGoes`, `TorchPlaceLooked`, `Lies`, `FreeSlot`, `Count` (the rules
  for where a carried thing goes) are mixed with GameObjects and RPCs.
- `Castaway.cs`: `GlassPlace` (static, l. 644) and the skip-to scenarios.
- `Sailor.cs`: `Afoot`, `Settle`, `Deep`, `Dive`, `Hang`. Some of the rules have already been
  moved out (`Rest`, `Footing`, `ViewClear` are core); the moving itself has not.

### Truly Unity (and right to be)

Rendering and meshes (`Islands`, `ForestBeacon`, `FarIslands`, `ForestStand`, `GrassShells`, the
`*Shape.cs` mesh adapters), Rigidbody glue (`Boat.FixedUpdate`, `UnityBody`), input
(`Sailor.Update`, `Helm`, `BoatCamera`, `PauseMenu`), audio (`Voices`, `Noise`, `WorldSound`),
Netcode (all of `Net/`), the reflection probe and render callbacks (`Sky`), the Burst jobs (`SeaSampler`).

---

## 2. Coupling

### How modules find each other

- **Static singletons**: 25 types expose `public static X Instance { get; private set; }`, plus
  `Sailor.Mine`. Count of `X.Instance` reads across the game:

  | Reached | Times |
  |---|---|
  | `Sea.Instance` | 89 |
  | `Sailor.Mine` | 88 |
  | `Sky.Instance` | 71 |
  | `LooseThings.Instance` | 55 |
  | `Castaway.Instance` | 47 |
  | `NetWorld.Instance` | 39 |
  | `Islands.Instance` | 28 |
  | `Village.Instance` | 27 |
  | `VillageMast.Instance` | 16 |

- **Static classes reached from everywhere**: `GameClock` from 62 files, `Cost` from 57, `Sea`
  statics from 41, `Sky` from 29, `Islands` from 20, `Pace` from 12. There are 51 static classes in
  all. Mutable static state is rare (good): `PaceSettings.Settings/Mine`, `GameClock`'s source and
  multiplier, `Torches.RainOutSeconds`, and the cached `IslandPlan` home/wreck/forest.
- **Find-style lookups**: 44, in 25 files, about 25 of them `FindObjectsByType<Boat>` (I did not
  check which of them run every frame), in `Castaway`, `LooseThings`, `WashUp`, `VillageMast`, `SeaSound`, `DeedSound`, `Sailor`,
  `PauseMenu` and `NetSession`. Nobody owns the list of boats. `Boat.cs:487` keeps a `static Islands
  islands` filled by `FindFirstObjectByType<Islands>`, beside `Islands.Instance`.
- **Interfaces**: three (`IBody`, `ISeaSurface`, `ICrew`). Each has two or more real
  implementations, and the boat's physics uses them (see §5). Apart from those three, nothing uses
  an interface, and there are no C# events (6 `Action` uses, all callbacks).
- **Assemblies**: there are no `.asmdef` files, so everything is one `Assembly-CSharp` and nothing
  stops a cycle. Only the .NET core build keeps the core files clean, because a core file that
  reaches a MonoBehaviour does not compile there. That check works: no core file has an `#if
  UNITY` or a singleton read, and time is passed in as an argument.

### Module dependency matrix (files in the row module that mention the column module's types)

```
from\to  Boats  Land  Life  Look   Net  Play   Sea Sound
Boats        .     5     .     1     1     7    17     .
Land        16     .     .     5    13    20    81     1
Life         .     1     .     6     .     4    24     1
Look         .     4     5     .     .     4    15     1
Net         30    58     .     1     .    40    61     2
Play        42    39     3     2     6     .    91     3
Sea         11    18     2    33     .    29     .    12
Sound        5     5     3     .     .     7    18     .
```

### Cycles

Every module is in one strongly connected knot. The cycles that matter:

- **Boats <-> Net**: `Boat.cs:148` `if (TryGetComponent(out NetBoat net)) net.AskMoor(...)`; Net
  references 30 Boats types.
- **Land <-> Net**: `LooseThings` calls `NetWorld.Instance.*Rpc` 14 times (`TakeRpc`, `DropRpc`,
  `HangRpc`, `StampRpc`, `FitRpc`, `PutAboardRpc`, ...), and `VillageMast`, `WashUp`, `Sandcastles`
  and `Castaway` do the same. The "is this machine the keeper" check is copied in three places:
  ```csharp
  // LooseThings.cs:35, VillageMast.cs:27, Castaway.cs:713
  NetWorld.Instance == null || !NetWorld.Instance.IsSpawned || NetWorld.Instance.IsServer
  ```
- **Sea <-> Play**: `Underwater` reads `Sailor.Mine`; `Sea/*` read `Settings` and `Cost`;
  `Pace`/`Sky` are read back by Play.
- **Sea <-> Boats**: `Sea`, `Wake`, `Spray`, `SeaSound` and `Sky` find boats and hulls; Boats reads
  `Sea.Instance`.
- **Sea <-> Land**: `Sky.Footprints()` and `Islands` build land pieces; Land reads the sea.
- **Sea <-> Look/Sound**: Sea builds Look's shapes and plays Sound's voices; both read the sea.

The knot runs through `Sea/`, which holds 57 files and 14.7k lines (40% of the game). It contains
the waves, the weather, the sky, the islands' plans and the island building, so every module has to
depend on it. `unity/CLAUDE.md` already plans to split it (T10).

`Cost` (57 files) and `GameClock` (62 files) are reached from everywhere on purpose and are not a
problem: both are small, and `GameClock` is the one source of time, which the lint enforces.

---

## 3. Structure: the biggest files

| File | Lines | Jobs it does | Split |
|---|---|---|---|
| `Play/Sailor.cs` | 1,502 | reading input (l. 390-470); 12 `Test*` hooks and their `testX` fields woven into the input; walking (`Afoot`, l. 694-856); sitting and lying (`Settle`, `SitAshore`, `LieAboard`, l. 856-928); swimming, diving, hanging on (l. 939-1050); probing the ground and keeping clear of hulls (l. 1050-1131); the hands (`Work`, `Grab`, `LetGo`, `PutSpar`, l. 1131-1362); boarding, leaping, jumping off (l. 252-620); the camera (`LateUpdate`) | `SailorIntent` (input as data, see refactor 5); `SailorFeet` (afoot, settling, jumping); `SailorInWater`; `SailorHands`; `Sailor` keeps the state and the order of the steps |
| `Sea/Sky.cs` | 1,313 (+SkyFog, SkyFigures, SkyForestCap partials) | day and night and the sun; reading the weather where you are; reflection-probe and render callbacks; ~40 shader globals (`Apply`, l. 445-626); **the wind and sea a sailor feels** (`Feel`, `Breeze`, `Felt`, `Gust`, `SayBreeze`, l. 630-757), which drive `Sea.weather`; the weather words; land clouds and cloud shadows; the region weather maps; cloud noise texture making (l. 1163-1312) | `WeatherHere` (plain, core: felt wind, breeze, haze felt, summary); `CloudNoise` (plain arrays, with one adapter that makes the Texture3D); `Air` (see refactor 1); `Sky` keeps the drawing |
| `Boats/Boat.cs` | 1,128 | physics glue to `BoatStep` (good, l. 237-325); lashing and beams (l. 358-489); collisions; mast and sail fitting; sail shaping (`ShapeSail`, l. 685-770); **building the boat's GameObjects** (`BuildLook`, `BuildRig`, `BuildHandles`, `BuildRudder`, `Logs`, l. 778-1117, about 340 lines) | `BoatBuilder` (the construction), `Lashing` (plain: the beams' strain and snapping), `SailShape` (plain: the cloth's curve, which a test can check) |
| `Land/LooseThings.cs` | 1,088 | a registry of loose things; their state machine (take, drop, hang, stand, fit, aboard); the player's hand rules for parts and flax (`PartHands`, `FlaxHands`, `WhereItGoes`, `LetGo`, l. 603-950); network replication (`Shared`, `Follow`, l. 954-1045) and RPC calls; saving; torches burning | `LooseBook` (plain registry and state, core), `CarryRules` (plain "where does it go"), `LooseThings` (the scene), with the sending behind the net port (refactor 6) |
| `Land/Castaway.cs` | 795 | the starting story; the gust and the starting wind; building the raft's parts; save and load; seven `SkipTo*` test scenarios (l. 579-700); forcing a storm | `StartStory` plain; move the `SkipTo*` scenarios beside `Probe` |
| `Play/PauseMenu.cs` | 781 | the menu UI; **the save format** (`Save`, version 10, l. 29-60); gathering and restoring the save | `SaveGame` (plain snapshot) + a file store (refactor 8) |
| `Play/Probe.cs` | 793 | the measuring tool, in the game's code | it is tooling: fine where it is, but see below |

About 3,600 lines of the game's code are test and measuring tools (`Probe`, `PolarProbe`,
`TourRunner`, `FrameMeter`, `BenchViews`, the eight `Net*Test.cs`, `SoundMeter`, `VoiceMeter`,
`Autopilot`). They ship in the build on purpose (the bench and the network tests run builds), but
they explain why `FindObjectsByType<Boat>` and the `Test*` hooks are spread around.

**Where the structure is good**: the `partial class` splits (`SeaWaves` + `SeaWavesForJobs` keep the
plain half core-built and the Burst half Unity-only; the `Surf`, `WeatherAhead` and `Pace` pairs do
the same). There are many small pure "plan" classes with tests (`HullPlan`, `IslandPlan`,
`PalmPlan`, `Colony`, `Shoal`, `GroundLayers`, `GrassPlan`). `BoatStep` is the boat's whole physics
step, with no Unity in it.

---

## 4. Repetition

### 4a. Fading things with distance: seven separate models

| # | What | Where | Model | Inputs |
|---|---|---|---|---|
| 1 | URP fog | `MixFog`/`ComputeFogFactor` in Bird, Fish, FogWall, Footprint, Grass, Land (when the far air is off), Reef, Smoke (at half strength), Spray, Sea (when the far air is off) | exp² with `RenderSettings.fogDensity`, toward `unity_FogColor` | fog density written by **three** components: `Sky` (×1-4 for dark and rain, l. 427 and 640, the same formula twice), `SkyFog` (fog banks, l. 68), `Underwater` (l. 121), each keeping and putting back the others' values (`keptFog`, `airFog`) |
| 2 | The far air | `FarAir.hlsl` `FarHazed`, used by FarIsland, FarCap, ForestTree, Land (`_FarAirOn`), Sea (`HazedByTheAir`) | `exp(-d/reach) · exp(-(extra·d)²)`, with reach 30 km (clear) to 9 km (damp) | set by **`ForestBeacon.Air()`**, the forest island's far-off drawer, for the whole game (`Shader.SetGlobalVector(FarAirId, ...)`) |
| 3 | The sea's horizon haze | `Sea.shader` `IntoHorizonHaze` (l. 415) | **an angle, not a distance**: within `HorizonHaze = 0.012` rad below the horizon's dip, the sea is blended toward the screen pixel just above the horizon (or toward the fog colour) | camera height only |
| 4 | The sky's murk | `Sky.shader` l. 200-215, `SkyCommon.hlsl` `HazeUnderDeck` | `exp(-(MurkDepth·murk/dy)²)`, `exp(-fog/dy)`, and a lerp to the fog colour up to `MurkShieldFull` | `_StormMurk`, `_FogLook` |
| 5 | Fog banks as rules | `SkyFog.ShapeLeft`, `GlowAt` (C#) | `exp(-(Told·far/seen)²)` | used for lights glowing through fog, and for gameplay |
| 6 | The atmosphere | `Atmosphere.cs` and `SkyCommon.hlsl` (Hillaire 2020) | physically based Rayleigh and Mie scattering | used for the sky and the horizon colour only, never for objects |
| 7 | Short fades | Grass (`FadeFrom 12`, `Reach 24`), Spray's `nearby`, CloudFeature's `within` | each its own | - |

There are also **three earth radii** (6371 km in `FarAir.hlsl`, `Sea.shader` and `SkyCommon.hlsl`,
6360 km in `Atmosphere.cs`) and **three ways to bend the world**: far shapes are sunk by `d²/2R`
(`FarBent`); the sea is a flat mesh to `Sea.reach = 6000` m; the near islands are not bent.

### 4b. Level of detail and draw distances: no shared policy

| Thing | Value | Kind |
|---|---|---|
| Forest island, near to far | `ForestBeacon.nearWithin = 1200` m | distance, hard cut (`forceRenderingOff`) |
| Home and wreck islands, near to far | `FarIslands.NearWithin = 2000` m | distance, hard cut |
| Far shapes seen to | 60,000 (forest) / 40,000 (others) | distance |
| Far shapes drawn nearer and smaller past | `drawnAt = 7000` (forest), `FarAir.hlsl` falls back to 7000; `ForestBeacon.Bounds` uses 6500 | distance |
| Islands built / dropped | `buildWithin 3200`, `dropBeyond 4600` | distance |
| Island ground, far ground, palms | `groundNear 800`, `drawnTo 4200`, `palmNear 140`, palms' far `drawnTo·0.6` | Unity `LODGroup`, a share of the screen worked out as `size / (d·1.1547)`, which assumes a 60° view, so the handover moves when the player changes `Settings.Fov` |
| Village, shrine | 0.01, 0.006 of the screen | `LODGroup`, fixed shares |
| Birds | `drawWithin 1500` | distance |
| Lightning | `reach 4000` | distance |
| Fog's clear view | `Fog.Clear 30000`, `HazeSee 3000` | rules |

### 4c. Why far islands look as if they float

From reading the code (worth confirming in a frame): an island at 10 km seen from 2 m above the sea
has its waterline about 0.001 rad below level, only about 0.0002 rad below the horizon's dip. At
that angle `IntoHorizonHaze` gives `share = exp(-(0.0002/0.012)²) ≈ 1`, so **the sea in front of
the island's foot is fully replaced by the sky's colour**. The island itself goes through
`FarHazed` with a 30 km reach, so it keeps about 70% of its own colour. The result is a band of
sky-coloured sea under a clearly drawn island. The two hazes disagree because one is measured in
angle with no inputs from the weather, and the other in distance with a humidity reach. The flat
sea to 6 km, against far shapes that are sunk by the curve of the world and drawn nearer past
7 km, adds a second mismatch at the horizon line.

### 4d. Would one model of the air replace them? Yes, for 1-4 and most of 7.

**The plain C# model** (core-built: `Air.cs`), computed once a frame from the weather where you
are (`WeatherCells.Local`, `Fog`, the storm murk, being underwater):
- extinction for clear air (from humidity: today's reach), plus the weather's extra haze (today's
  `extra`, `FogAdded`, the ×1-4 for dark and rain), plus underwater as its own state;
- the in-scatter colour (today's fog colour, from `Atmosphere`'s horizon colour, greyed in fog);
- `Seen(distance)` and `SeenAlong(height, dy)` for the sky, used by C# rules too (`SkyFog.ShapeLeft`,
  the lights' glow, "can you see the island from here", which is a warning sign the player reads
  under D2).

**One HLSL include** (`Air.hlsl`, replacing `FarAir.hlsl`) with `AirSeen(dist)`, `Aired(color,
worldPos)` and `EarthBent(worldPos)`, fed by one `float4`/`float4` pair of globals. Every shader
calls `Aired` instead of `MixFog`/`FarHazed`, so URP's fog keywords and `RenderSettings.fog*` are
no longer used (keep `unity_FogColor` filled for URP's own Lit shader on the sail, or move `Sail`
to a custom pass). `IntoHorizonHaze` would then **use the same extinction at the distance where the
view ray meets the curved sea** (`d ≈ sqrt(2hR)` at the dip, growing below it) instead of a fixed
angle, so the sea at an island's foot and the island are hazed alike. The sky's murk would use
`AirSeen` along the ray, so the sky and the objects meet at the horizon.

**One distance policy** (core-built: `Reach.cs`): the earth's radius, the sea's reach, where far
shapes are drawn nearer, each island's near-to-far handover (one rule: hand over where the far shape
is under N pixels of error, or one shared distance), what is seen to (tied to `Air.Seen` falling
under 1/255, so nothing is drawn that the air has hidden), and screen shares worked out from the
real field of view.

**What it would touch**: `FarAir.hlsl` (renamed), 12 shaders (Bird, Fish, FogWall, Footprint, Grass,
Land, Reef, Smoke, Spray, Sea, FarIsland, FarCap, ForestTree, Sky), `SkyCommon.hlsl` (`HazeUnderDeck`),
and on the C# side `Sky.ShowAsPlayed/PutBack/Feel/Apply`, `SkyFog.ShowFog`, `SkyForestCap.ClearHaze`,
`Underwater` (l. 119-163), `ForestBeacon.Air`, `FarIslands`, and `Islands.ShowNearOrFar`/the LOD
shares. That is about 15 shader files and 7 C# files, about 300-500 lines changed.

Caveat: the sea bench (`tools/sealook/`, three.js) has its own look by design (`tools/CLAUDE.md`
l. 84). Don't try to share with it, beyond porting the plain C# numbers.

### 4e. Repetition elsewhere in C#

- **The seeded hash, about 25 copies.** These six are the same code word for word:
  `Islands.Unit` (l. 718), `InlandPlants.Unit`, `BeachPlants.Unit`, `PalmPlan.Unit`,
  `GroundLayers.Unit`, `ForestShapes.Unit`:
  ```csharp
  uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
  h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; ...
  ```
  `Sea.Unit` and `WindGusts.Unit` differ only in the offset (`i + 7919`). `HillPath`, `Shrine`,
  `Calm.H`, `Fog.H`, `Storms.H`, `WeatherCells.H`, `Sky.H`, `Lightning.Unit` and others are variants.
  `Castaway.Hash` (l. 436) is a third style, the shader-style `sin(x)·43758`. Under D2 these are
  the world's seed, so any merge has to give the same bits: one `Seeded` class with named variants,
  and kept numbers to prove it.
- **The world's wrap, copied**: `ForestBeacon.Nearest` and `FarIslands.Nearest` (identical) and
  `SkyForestCap` l. 19 all redo `World.Near`, which already exists in `Sea/World.cs` (it uses Floor
  where the copies use Round; they differ only at exactly half the world).
- **FarIslands is a copy of ForestBeacon's island drawing**: the same `Update` shape (made for a
  seed, a `Task`, `Raise`, `Nearest`, `RenderParams`, `Bounds`), the same `Raise` body building a
  Mesh. `Islands.MakeMesh` and `ForestStand.Make` repeat the arrays-to-Mesh step a third and fourth
  time.
- **`Application.isPlaying ? Destroy : DestroyImmediate`**: 10 times in 6 files.
- **The keeper check**: 3 copies (above). "Spawned or not": 21 `IsSpawned` checks outside `Net/`.
- **Smaller ones**: luminance three times (`Sky.Luminance`, `SkyFog` l. 57, `GroundPalette.Brightness`);
  `Smooth` helpers five times; the fog density formula twice in `Sky.cs` (l. 427 and 640).

### 4f. Repetition in shaders

- The "is this pixel open sky" depth test with its `UNITY_REVERSED_Z` branch is written three times
  in `Sea.shader` (l. 389, 426, 457) and once each in `ForestTree` and `Land`.
- The fog and haze calls (above).
- The lighting is written in each shader with different hand-tuned constants (`Bird`: `·0.8 + 0.1`,
  `Fish`: `·0.7 + 0.15`, `Reef`: `·0.55 + 0.3`). That is tuning, not duplication. A shared include
  would gain little, so leave it.
- Good: `SeaWaves.hlsl`, `CloudShadow.hlsl`, `GrassWind.hlsl`, `GroundLayers.hlsl`,
  `Underwater.hlsl` and `SkyCommon.hlsl` are shared includes, and `SeaWaves.hlsl` matches the C#
  `SeaWaves` (the GPU and the CPU agree on the waves).

---

## 5. Patterns: where ports and adapters pay off

### Adapters that already exist in effect (and work)

| Port | Adapters | Comment |
|---|---|---|
| `IBody` | `UnityBody` (Rigidbody), `CoreBody` (core), `PlainBody` (tests) | textbook hexagonal; `BoatStep` is the domain |
| `ISeaSurface` | `Sea` (game), `OpenSea` (core) | |
| `ICrew` | `Sailor`, `NetSailor`, `CrewStub`, `QuickRun.Hand` | |
| `BoatStep`'s `Func<>` arguments | `seaHeightAt`, `bedAt`, `windAt` | functions used as ports, which is lighter than interfaces and fine |
| The clock | `GameClock.Source` (`Func<double>`) with Real / Host / Scripted | a port in effect; the core files take the time as an argument |
| The maths | `core/UnityMath/` | an adapter for Unity's own maths types, the base of everything above |
| Plan to Mesh | `HullPlan`→`HullShape`, `PalmPlan`→`PalmShape`, `ForestFar.Shape`→`Raise` | the domain makes arrays, the adapter makes a Mesh |
| The waves on two machines | `SeaWaves` (C#) and `SeaWaves.hlsl` | |

This is why `QuickRun` can sail the raft from the wreck to the village without Unity and compare
its numbers with the Editor's run.

### Where a port would pay off most (two or more real adapters, or a test that needs one)

1. **The air / the weather here** (`IAir` or a plain `Air` value): there are writers in Sky,
   SkyFog, Underwater and ForestBeacon, and readers in every shader and in the fog rules. Adapters:
   the game (from Sky), the core tests, the bench's forced weather (`BenchViews`).
2. **The player's intent** (input): adapters for devices, the scripted run and tests (today's 12
   `Test*` hooks), the menu gate (`PauseMenu.Open`), and later an autopilot. It is the biggest
   readability gain in `Sailor.cs`, and it would let the core test walking and jumping.
3. **The network** (`IShared`: am I the keeper, who am I, send this change): adapters for playing
   alone (always the keeper, sends nothing) and Netcode (`NetWorld`). It breaks the Land→Net and
   Boats→Net cycles and removes the copied keeper checks.
4. **The world's places** (a list of boats, islands and the village): one registry that boats
   join in `OnEnable`, in place of 25 `FindObjectsByType<Boat>` calls. It doesn't need an
   interface, only a plain `Places`/`Boats.All` list.
5. **The save** (`SaveGame` as a plain snapshot, and `ISaveStore` with a file adapter and an
   in-memory one for tests): the format is already versioned (v10). Plain snapshot classes
   (`Castaway.Saved`, `LooseSaved`) already exist; they only need to come out of the MonoBehaviours.

### Where ports would be overkill

- **Rendering, meshes, materials**: there will only ever be one adapter (URP). Keep the
  plan→arrays→Mesh split, but put no interface in front of `Graphics.RenderMesh`.
- **Sound**: `DeedSound`/`SeaSound` pull state from the world, which is deterministic and simple. An
  event bus would make the order of things harder to follow. Swap the `FindObjectsByType` for the
  boat registry and stop there.
- **One interface per singleton** (`ISky`, `IVillage`, ...): the gain is small. Move the rules out
  into plain classes, which then don't need the singleton at all.
- **A DI container**: no. The builder already wires the scene (`SailingTestBuilder`).
- **The clock**: it is already a port in all but name. Leave `GameClock` as it is (the lint guards
  it).
- **`Cost`**: leave it static.

Optional: give the core files their own **asmdef** (`Boat.Core`, referenced by the game's code) so
that Unity enforces the dependency direction the .NET build already enforces. It does not stop
Vector3 use (it lives in CoreModule), but a core file could no longer reach `Sky.Instance`, and
splitting `Net/` into its own asmdef would make the Land→Net cycle a compile error.

---

## 6. Ranked plan

Each step stands alone and can merge on its own. The proofs available are: `dotnet test core` (plus
the kept `editor-numbers.txt`), the EditMode tests (`tools/tests.mjs`), the scripted run's kept hash
(`tools/tour.mjs [quick]`, whose last line is a hash of every line), the views and pictures
(`tools/shots.mjs` with `*-views.txt`, e.g. `far-islands-views.txt`), the frame-rate bench
(`tools/bench.mjs`, within 1%), and the two-player test (`tools/net.mjs`).

### 1. One owner of the air (no change to the look)
- **What**: a plain `Air` value in the core, made once a frame from the weather (clear haze,
  weather haze, fog bank, storm murk, underwater, colour). One component (`AirInPlay`) writes
  `RenderSettings.fog*`, `_FarAir`, `_FogLook` and `_StormMurk`. `ForestBeacon.Air`, Sky's
  `keptFog`/`hazeFelt`, `SkyFog`'s density writes and `Underwater`'s save and restore all go.
- **Gain**: removes the three-writer, order-dependent fog and the global haze owned by the forest
  island's drawer. It is what step 2 needs first.
- **Risk**: low to medium (the order inside a frame, the reflection probe's `ShowAsPlayed`).
- **Size**: S-M, about 250 lines touched in 6 C# files plus a new core file and its tests.
- **Proof**: core tests of `Air` against today's formulas (the ×1-4, `FogAdded`, `extra`); the
  pictures identical pixel for pixel on the far-island, forest-far, fog and storm views; the tour
  hash unchanged; the bench within 1%.

### 2. One model of the air in the shaders (fixes the floating islands)
- **What**: `Air.hlsl` with `Aired(color, worldPos)` and `EarthBent`. Every shader in §4a calls it.
  `IntoHorizonHaze` uses the same extinction at the distance where the ray meets the curved sea.
  The sky's murk uses `AirSeen` along the ray. There is one earth radius.
- **Gain**: fixes the bug the user saw, and four fade models become one. The fog rules in C#
  (`ShapeLeft`, glow, "is the island in sight") then match what is drawn, which D2's "learn to read
  the warning" depends on.
- **Risk**: medium. The look changes on purpose, so it needs pictures before and after, and a call on
  how much horizon haze to keep. URP's Lit sail still reads `unity_FogColor`, so keep it filled.
- **Size**: M, about 15 shader files, 200-350 lines.
- **Proof**: shots before and after on every haze view (fair sea, far islands, forest far, fog bank,
  storm, dusk, underwater); the frame meter on the sea and island views (this removes one screen
  read a sea pixel at most); the tour hash unchanged, since drawing doesn't touch play.

### 3. One distance policy, and one far-shape drawer
- **What**: a core `Reach` class: the near-to-far handover for every island, seen-to (tied to the
  air from step 1), where far shapes are drawn nearer, the sea's reach, and LOD shares from the real
  field of view instead of `1.1547`. Merge `FarIslands` and `ForestBeacon`'s island drawing into one
  `FarShapes` drawer (ForestBeacon keeps the rain and the cloud cap). Use `World.Near` for the wrap.
- **Gain**: the handovers stop drifting with the FOV setting; the 1200/2000/4200/6500/7000 numbers
  live in one place; about 100 copied lines go.
- **Risk**: low-medium (the handover points are visible).
- **Size**: S-M.
- **Proof**: core tests of `Reach` (the handover picked for each island, seen-to against
  `Air.Seen`); `IslandFarTests` and `ForestFarTests`; shots at the handover distances; the bench.

### 4. One seeded hash, with the same bits
- **What**: a core `Seeded` class with `Unit(seed, i)` and named variants for the other constant
  sets. It replaces the ~25 private copies. Keep each caller's exact variant, so no number moves.
  `IslandRocks` then joins the core (it only needed `Islands.Unit`).
- **Gain**: removes about 300 lines; a new hash is no longer copied by hand; `IslandRocks` gets
  tested.
- **Risk**: low if every caller keeps its exact variant. Do not "fix" `Castaway.Hash`'s sin hash in
  this step, since that would move the world.
- **Size**: S.
- **Proof**: a core test that runs each old and new function over 10⁵ inputs for bit-equality
  (then delete the old ones); `editor-numbers.txt` unchanged; the tour hash unchanged;
  `PathEverySeedTests`.

### 5. The player's intent as data (an input port)
- **What**: a `SailorIntent` struct (move, look, hands, jump, rest, run) produced by an
  `IIntentSource`: `Devices` (keyboard, mouse, gamepad, settings, invert-Y), `Scripted` (today's
  `TestTake`/`TestLook`/`TestHands`/`TestMove`/...), and a `MenuGate`. `Sailor.Update` reads one
  intent. Then split `Sailor.cs` into feet, in-the-water and hands parts (§3).
- **Gain**: removes the biggest file's main tangle; the scripted run and tests drive the same path
  as a player; it opens the door to core tests of walking and jumping.
- **Risk**: medium, because `Probe` and `TourRunner` lean on the `Test*` hooks' exact timing within
  a frame.
- **Size**: M, about 400 lines moved.
- **Proof**: the tour hash unchanged (it is scripted through these hooks); `jump.mjs`, `rest.mjs`,
  `footing.mjs`, `landing.mjs`; `net.mjs` with two players.

### 6. A network port, and one list of boats
- **What**: `Shared` (am I the keeper, who am I, and the sends `LooseThings`/`VillageMast`/`WashUp`/
  `Sandcastles` make), with a solo adapter and a `NetWorld` adapter. `Boat` reaches the net through
  it, not through `NetBoat`. A `Boats.All` list replaces the 25 `FindObjectsByType<Boat>`.
- **Gain**: breaks the Land↔Net and Boats↔Net cycles; the three copied keeper checks become one;
  less work a frame.
- **Risk**: medium (the network order). The net tests cover it.
- **Size**: M.
- **Proof**: `net.mjs <folder> 30` and the `Net*Test` set; the tour hash; the bench (one less
  scene search a frame in several Updates).

### 7. Take the weather's rules out of Sky
- **What**: a core `WeatherHere` (`Felt`, `Breeze`, `FeltStrength`, `SeaStrength`, `Past`'s maths,
  the `Summary` words, `ForcedAt`) and `CloudNoise` (the noise tables as arrays). `Sky` keeps the
  drawing and the probes, at about 700 lines.
- **Gain**: the wind a sailor feels gets tested in the core, and `QuickRun` can use the real felt
  wind in place of its own.
- **Risk**: low-medium.
- **Size**: M.
- **Proof**: core tests against `editor-numbers.txt`; `node tools/weather.mjs kept`; the tour
  hash; `sailing.mjs` (the core run against the Unity run).

### 8. The save as a plain snapshot
- **What**: `SaveGame` (today's `PauseMenu.Save`, `Castaway.Saved`, `LooseSaved`) in the core, with
  `ISaveStore` (a file adapter, and a memory adapter for tests). `PauseMenu` keeps the menu.
- **Gain**: saves can be tested (round trips, upgrades from older versions); the menu file halves.
- **Risk**: low.
- **Size**: S-M.
- **Proof**: a core test that loads v1-v10 saves and gives the same snapshot; save and load in the
  Editor; the tour hash.

Lower priority, and do them as the work passes through: `BoatBuilder` out of `Boat.cs`; one
`MeshData`→`Mesh` adapter; a shared `Destroy` helper; asmdefs (`Boat.Core`, `Boat.Net`); splitting
`Sea/` into Waves, Weather, Sky and Islands (T10).

---

## What is good

- About 11k lines (30%) of the game's code really is plain and tested without Unity, and the rest
  follows the rule where it has been applied (Sea, Boats, Look, Life at 43-50%).
- The boat's physics is properly hexagonal (`BoatStep` + `IBody` + `ISeaSurface` + `ICrew`), with
  two real adapters each.
- Determinism is kept by design: seeded hashes, no `UnityEngine.Random`, one clock enforced by the
  lint, and core files that take the time as an argument.
- Proof is strong: a kept-hash scripted run, a frame-rate bench on builds, picture views, two-player
  runs, and `editor-numbers.txt` binding the Editor's numbers to the core's. Every refactor above
  can therefore be shown to change nothing.
- Little mutable static state; singletons are clear and one per thing.

## What is weak

- `Sea/` holds 40% of the game and ties all eight modules into one knot.
- Land, Play and Sound have had almost none of their rules moved out (3-6% core-built).
- The air (fog, far haze, horizon haze, murk) has four writers and seven models. The floating
  islands come from that.
- Nobody owns the list of boats (25 scene searches), and the network reaches straight into the game.
- About 25 copies of a seeded hash, and two copies of the far-island drawer.
