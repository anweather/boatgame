# T118: the assembly split's map

**Status (2026-12-03): done.** All eight rounds are in (R17 to R24): every file of ours is in an assembly, the Editor's
own code in `Boat.Editor` and its tests in `Boat.Tests` (R24), and `Assembly-CSharp` and `Assembly-CSharp-Editor` are empty.
What each assembly holds and references: `docs/design/MODULES.md`. Making any piece a package waits for a second game.

What R07 (#159, the split itself) follows: the game's code cut into assemblies bottom up, the way 5e cut its own, so
that the compiler holds the module map and a change recompiles only what stands on it. Nothing in the game changes in
this task: no file moves, no `.asmdef` is added. Measured on `origin/integrate/core-waiting-2026-11-29` (c8390feb, 2026-11-28).

**Every number here comes from one command** (a new mode of the module report, `tools/work/rules/assembly-plan.mjs`,
its test `assembly-plan.test.mjs`):

```
node tools/work/modules.mjs --assemblies docs/design/studies/T118/plan.txt                    # the table (table.txt is its output)
node tools/work/modules.mjs --assemblies docs/design/studies/T118/plan.txt --crossings <asm>  # every upward crossing out of one, file:lines and type
node tools/work/modules.mjs --assemblies docs/design/studies/T118/plan.txt --crossings moves  # every file that changes folder
node tools/work/modules.mjs --assemblies docs/design/studies/T118/plan.txt --into <asm>       # every type named in one from the others
node tools/work/modules.mjs --assemblies docs/design/studies/T118/plan-apart.txt              # the same with far, sky and sea apart
```

`plan.txt` is the proposal: an `assembly` row a layer, bottom up, holding modules of `tools/work/modules.txt`, its folder,
and `+`/`-` references beyond the map's `uses`; a `place` row for a folder held by another assembly than its module's.
An assembly may reference the assemblies of what its modules may use; a C# type it names in any other is an **upward
crossing**, which the compiler would refuse. Only C# counts: a shader's include or global crosses no assembly.

## Where it stands

**Since R17 (round 1, 2026-11-29)** the plan's `assembly` and `place` rows are in `tools/work/modules.txt` itself and
`node tools/work/modules.mjs --assemblies` reads them there; `plan.txt` is kept as the study measured it.
**Since R18 (round 2, 2026-12-02)** `Boat.LandPlan`, `Boat.Chart` and `Boat.MadeIslands` are cut: the five pairs moved down
(`LandLook`, `GroundLayers`, `PalmPlan` and `WeatherCells.Steering`'s sum as `WeatherSteering` in `Scripts/LandPlan/`), the
false `Reach` gone (`BeachPlants`' own is `ReachOf`), and `HomeLane`'s finder registered: `NearestCity` hands itself to
`HomeLane.FoundBy` (`[RuntimeInitializeOnLoadMethod]`, `[InitializeOnLoadMethod]` in the Editor; the core runs the same
attribute as each assembly loads, `core/UnityMath/RuntimeInitialize.cs`), and the module scanner reads a type that
registers itself as a use of what it implements (`tools/lib/picked.mjs`, `registersItself`). `Boat.MadeIslands` needs no
`Boat.SeaSky`: its row's `+Boat.SeaSky` is gone.
**Since R20 (round 4, 2026-12-02)** `Boat.Look`, `Boat.BoatPlan`, `Boat.Land` and `Boat.Life` are cut. The boats' plain plans are
a module and assembly of their own below the land (`boatplan`, `Scripts/BoatPlan/`): the six the table names drew in seven
more they stand on (`Grip`, `Fin`, `IBody`, `ShipPlan`, `HullWater`, `BoatWeight`, `LashPlan`) and `ISharedBoat`, with
`SailCloth` out of `Sail.cs`; `ShipPlan.Beam` is `Breadth` (the scanner read it as the lashing's `Beam`). The land reaches the
boats through `LandFaces` (`ILandBoat`, which `Boat` wears, and the bell), filled by `Play/LandFacesFilled.cs`; `BirdKind`,
`FishKind` and the planks' strips (`PlankStrips`) are the look's (`BirdDoing` stays with life); `Fish` reads `Crews.Here`;
`LooseShared`, `HeapShared` lose Netcode's marker and the core's stand-in for it is gone.
**Since R21 (round 5, 2026-12-02)** `Boat.Boats` (`Scripts/Boats/`, the ship's files with it) and `Boat.City` (`Scripts/City/Game/`,
`CityViews` moved in) are cut, with no crossing to undo. Their scene parts join `Boat.Parts` by `.asmref` (`CityPart` stands
the player by `ILandCrew`, not `Sailor`); `BoatPhysicsPart` sets the physics step through `GameClock.PhysicsStep` (the
analyzers refuse Unity's `Time`); `CityBlocksTests` moved to `Editor/Tests/`, allowed to name the city's look by its `Sealed`
row; the boats' and the city's shaders are in their folders, the boats' and the ship's core tests in `core/Tests.Boats/` and
`core/Tests.Ship/`.
**Since R22 (round 6, 2026-12-02)** `Boat.Player` (`Scripts/Play/`), `Boat.Sound` (`Scripts/Sound/`) and `Boat.Menu` (`Scripts/Menu/`)
are cut. The measurers left `Play/` and `Sound/` for `Scripts/Measure/` (15 files, still the game's assembly until R23) and the
menu's five files went to `Scripts/Menu/`; the helm's scene part, which adds the measurers, is the Editor's (`Editor/HelmPart.cs`).
The 13 pairs undone: the session is a face in World (`Peers`: `Peers.Net`, together, hosting and how many, filled by
`Net/NetPeers`; `Peers.Session`, the menu's status, voice line, host, join and leave, filled by `NetSession`); another machine's
player is `IMate` (`Play/IMate.cs`, worn by `NetSailor`, found in `Crews.Shared`); the menu's flag is `MenuRows.Open`; the ears'
meter puts itself on the listener (`SeaSound.EarFound`) and the frame meter adds its row to the Debug page's Advanced page
(`MenuRows.Advanced`); the raft's jump on load goes through `Boat.Shared` (`ISharedBoat`). The menu and `FramePhases` read real
time through `GameClock` (`RealFrameTime`, `WaitReal`, `WallNow`, `Ticks`), the analyzers refusing Unity's `Time` there. Sixteen
Unity tests moved into `Play/Tests/`, `Sound/Tests/`, `Menu/Tests/` and (`InlandPlantTests`) `LandPlan/Tests/`; the player's
seven core tests into `core/Tests.Player/`; `ChartSheet.shader` into `Play/Shaders/`. Left for R23: `NetSession` still names
`HelmHud` and `FrameMeter` (net>menu, net>measure), and `Boat.Menu`'s row keeps `-Boat.Net` with nothing naming it.
**Since R23 (round 7, 2026-12-02)** `Boat.Strike` (`Scripts/Strike/`, a leaf), `Boat.Meteor` (`Scripts/Meteor/`), `Boat.Net`
(`Scripts/Net/`, sealed by `assemblies.mjs`), `Boat.Measure` (`Scripts/Measure/`, the city's seven measurers and `LooseManyTest` in)
and `Boat.NetRuns` (`Scripts/Net/Runs/`, the 40 runs, `QuitByMenuTest`, `CityDoorsFilm` and the gust test out of `NetSession`) are
cut, and no game code is left in `Assembly-CSharp`. The map turned at the network: the menu no longer uses it, it uses the menu.
The 24 pairs undone: the runs register by flag (`NetSession.RunWhenAsked`), the film is the frame meter's (`-net-film`), the gust
test a run of its own (its `Probe`), `VoiceMeter` stays in Net (it makes the voice louder: the scanner's mistake). The Meteor and
Strike rows were not in the table: the strike is a leaf for another game, the meteor stands above the boats it holes and below the
network that sends a cast. `SeaFacesFilled` stays in `Boat.Player` (the lowest that sees the crew, the hulls and the islands);
`LandFacesFilled` went down to `Boat.Boats` (it names only the boats). The measurers and the runs may name the city's sealed
assemblies. `NetPart` and `NetBoatsPart` are the Editor's (`Editor/`: Netcode stays out of `Boat.Parts`); `MeteorDev` joins
`Boat.Parts`. Left for R24: `Editor/` and `Editor/Tests/` (`ScenePartTests`, `MaterialColorKeptTests`) as `Boat.Editor` and
`Boat.Tests`, the updates' stand-in.

- 661 C# files under `unity/Assets/Boat/Scripts` and `Editor` (`git ls-files unity/Assets/Boat/Scripts unity/Assets/Boat/Editor | grep -c '\.cs$'`); 555 of them under `Scripts/`, of which 92 are in the five assemblies
  T111 and T114 cut (`Boat.World`, `Boat.IslandMaker`, `Boat.CityLook`, `Boat.CityFaces`, `Boat.CityScene`) and 463
  outside them: 440 in `Assembly-CSharp` and the modules' 23 scene parts (`Scripts/*/Editor/`) in `Assembly-CSharp-Editor`.
- The module map: 112 reaches the map does not allow, 228 uses (`node tools/work/modules.mjs`, its first line), the same
  set as `modules-known.txt` holds (113 listed).
- No Roslyn analyzers in the boat game (no `.dll` under `unity/Assets`; 5e's are in `Assets/Prototype/Analyzers/`).

## The table

The proposal (`plan.txt`): 28 assemblies, `Assembly-CSharp` left empty, no loop in the references. **83 upward crossings
(file and type pairs), 194 uses**; with far, sky and sea apart (`plan-apart.txt`) 99 and 225. Two of the 83 are the
scanner's mistakes (below), so **81 to undo**. 106 files change folder (`--crossings moves`, "takes in").

| # | Assembly | Folder | Files | Move in | Upward crossings (pairs, uses) | Into | How each is undone | Packages it must reference | Recompiled with it |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `Boat.World` | `Scripts/World/` | 20 | 12 | 0 | | `ChanceMoment`, `ChanceShared` lose Netcode's marker (below) | none | 26 |
| 2 | `Boat.Games` | `Scripts/Games/` | 16 | 0 | 0 | | a leaf | none | 12 |
| 3 | `Boat.Goals` | `Scripts/Goals/` | 21 | 0 | 0 | | a leaf | none | 11 |
| 4 | `Boat.Patches` | `Scripts/Patches/` | 10 | 0 | 0 | | a leaf | none | 12 |
| 5 | `Boat.Save` | `Scripts/Save/` | 11 | 3 | 0 | | `FlaxPull` loses Netcode's marker | none | 12 |
| 6 | `Boat.LandPlan` | `Scripts/LandPlan/` | 8 | 8 | 6 (16) | Land 2, SeaSky 2, Look 2 | moved down: `LandLook` (out of `FootprintBook.cs`), `GroundLayers`, `PalmPlan`, `WeatherCells.Steering`'s seeded sum; `Reach` is a false crossing | none | 16 |
| 7 | `Boat.Talk` | `Scripts/Talk/` | 23 | 0 | 0 | | a leaf on Goals | none | 7 |
| 8 | `Boat.IslandMaker` | `Scripts/IslandMaker/` | 66 | 0 | 0 | | exists (T111); `CityNames.cs` in its folder is the world's, moves to `World/` | none | 11 |
| 9 | `Boat.Chart` | `Scripts/Chart/` | 6 | 0 | 0 | | a leaf on LandPlan, Goals | none | 8 |
| 10 | `Boat.SeaSky` | `Scripts/Sea/` | 66 | 0 | 16 (32) | Player 5, Land 5, Boats 3, Look 1, Sound 1, Life 1 | faces: the crew's (`Sailor.Mine`, `ThirdPersonView.Draws`: 3 pairs), the islands' (`Islands.Instance` and its finds: 5), the hulls' for spray and wake (`Hull`, `Boat`: 3); moved down: `Hurry.Stretch` (a sum of the clock's, 2), `PalmGroves.Place` (1); asked by name: `Voices.Play("Thunder")` through `Sounds` (1); turned round: `Colony.hourStandsStill` read by the birds from the sky (1); `PaceSettings` loses Netcode's marker | `Unity.Mathematics`, `Unity.Collections`, `Unity.Burst`, `Unity.RenderPipelines.Core.Runtime`, `.Universal.Runtime` (`CloudFeature`) | 13 |
| 11 | `Boat.MadeIslands` | `Scripts/MadeIslands/` | 4 | 0 | 0 | | `HomeLane` must find `NearestCity` by registration, not by its own assembly (below) | none | 7 |
| 12 | `Boat.Look` | `Scripts/Look/` | 16 | 0 | 3 (9) | Life 2, Land 1 | moved down: `BirdKind`, `FishKind` (the life's kinds, plain), `DockDeck.Strips` (a number) | none | 12 |
| 13 | `Boat.Land` | `Scripts/Land/` | 62 | 3 | 19 (82) | Boats 19 | moved down into a plain boats' plan below Land (`BoatDesign`, `HullPlan`, `OwnRaftPlan`, `SailCloth`, `Grips`, `HullShape`: 9 pairs); a boat face that `Boat` fills, found by a registry (`Boat` in 8 files, `OwnRafts`, `LashedAtStart`: 10 pairs) | `Unity.Mathematics`, `Unity.Collections` (`SurfStep`); `Unity.InputSystem` only while `Castaway` reads the keyboard itself (it should ask the player's intent); `LooseShared`, `HeapShared` lose Netcode's marker | 11 |
| 14 | `Boat.Life` | `Scripts/Life/` | 13 | 0 | 1 (1) | Player 1 | the crew's face (`Sailor.Mine` in `Fish`) | none | 7 |
| 15 | `Boat.Boats` (with the ship's module) | `Scripts/Boats/` | 52 | 0 | 0 | | none once Land's are undone | none | 9 |
| 16 | `Boat.CityLook` | `Scripts/City/Look/` | 9 | 0 | 1 (2) | Land 1 | a false crossing (`PathStep`, a constant of its own) | none | 8 |
| 17 | `Boat.CityFaces` | `Scripts/City/Faces/` | 1 | 0 | 0 | | exists (T114) | none | 8 |
| 18 | `Boat.CityScene` | `Scripts/City/Scene/` | 7 | 0 | 0 | | exists (T114) | none | 7 |
| 19 | `Boat.City` | `Scripts/City/Game/` | 7 | 0 | 0 | | the city's game side, today in `Assembly-CSharp`; `CityChecks.cs` (a measurer, `doors.mjs --checks`) goes to Measure | none | 6 |
| 20 | `Boat.Player` | `Scripts/Play/` | 44 | 2 | 5 (8) | Net 3, Menu 2 | the crew's face for `NetSailor` (3: "is this a crew member of another machine"); a "menu open" flag in World for `PauseMenu.Open` (2); `Hurrying` asks the session face, not `NetworkManager` | `Unity.InputSystem` | 7 |
| 21 | `Boat.Sound` | `Scripts/Sound/` | 9 | 1 | 1 (2) | Measure 1 | registered part: the measurer adds its `SoundMeter` itself (1) | `Unity.Mathematics` | 5 |
| 22 | `Boat.Menu` | `Scripts/Menu/` | 5 | 5 | 7 (16) | Net 6, Measure 1 | the session face, 5e's `IPeers` (`NetSession` 2, `NetVoice` 2, `NetSailor`, `NetBoat`: 6 pairs, and `PauseMenu`'s four `NetworkManager.Singleton`); registered part: the frame meter's Debug row through `MenuRows` (1) | `Unity.InputSystem`, `Unity.RenderPipelines.Universal.Runtime` (`SettingsApplied`) | 5 |
| 23 | `Boat.Net` | `Scripts/Net/` | 7 | 0 | 24 (26) | NetRuns 22, Measure 2 | registered parts: each two-player run registers itself by name (21, `NetSession.cs:120-141`) and so does the voice meter (`NetVoice`, 1), the measurer adds `FrameMeter` and `Probe` itself (2); it references Menu now (the map turned round, below) | `Unity.Netcode.Runtime`, `Unity.Networking.Transport`, `Unity.Services.Core`, `.Authentication`, `.Multiplayer`, `Unity.Services.Vivox`, `Unity.Collections`, `Unity.Mathematics`, `Unity.InputSystem` (push to talk) | 4 |
| 24 | `Boat.Measure` | `Scripts/Measure/` | 15 | 15 | 0 | | references everything, nothing references it | `Unity.InputSystem`, `Unity.Collections`; `QuitByMenuTest`'s Netcode goes with it to NetRuns | 2 |
| 25 | `Boat.NetRuns` | `Scripts/Net/Runs/` | 34 | 34 | 0 | | the two-player runs (`Net*Test`, `VoiceMeter`) | `Unity.Netcode.Runtime` | 2 |
| 26 | `Assembly-CSharp` | | 0 | | 0 | | empty | | 0 |
| 27 | `Boat.Editor` | `Editor/` | 37 | 23 | 0 | | Editor only; the modules' parts stay in `Scripts/*/Editor/` by `.asmref` | `UnityEditor`, the test runner, Netcode, Transport, Vivox, URP | 1 |
| 28 | `Boat.Tests` | `Editor/Tests/` | 92 | 0 | 0 | | Editor only, `UNITY_INCLUDE_TESTS` | NUnit, the test runner | 0 |

Columns: Files and Move in are `table.txt`'s "files" and "files to move in"; the crossings, their uses and "into" are
its "upward crossings" and "into"; each "how" is from `--crossings <asm>`'s lines (the pairs it names add up to the
count); "Recompiled with it" is how many assemblies stand on it over the references its files need (not the most the
map lets it have). "Packages" is the round's `.asmdef` list, from the table's "packages" column (a file naming the
package's namespace) read file by file: `UnityEngine.Rendering` alone is the engine's own and needs no package (only
`CloudFeature` and `SettingsApplied` name URP's types), `Unity.Jobs` and `Unity.Profiling` are the engine's.

## The rule for packages (5e's weak spot avoided)

In 5e every view assembly references every package: `Prototype.Kit`, its lowest, lists Netcode, Transport, the three
Services, Whisper, Cinemachine and both render pipelines (its `.asmdef`s, 2026-11-29, main a3ae7cc). Here an assembly
lists only what its files name, and the round adds a package only when the compile asks for it:

- **Netcode only in `Boat.Net`, `Boat.NetRuns` and `Boat.Editor`.** Outside Net today it is in eight files (`grep -lE 'Unity\.Netcode' Scripts` but `Net/`): six
  structs carry Netcode's marker `INetworkSerializeByMemcpy` (`ChanceMoment`, `ChanceShared`, `PaceSettings`,
  `HeapShared`, `LooseShared`, `FlaxPull`), and `Hurrying`, `PauseMenu` read `NetworkManager.Singleton` (the eighth, `QuitByMenuTest`, is a measurer and goes to NetRuns). The structs
  lose the marker and Net sends them wrapped (`ForceNetworkSerializeByMemcpy<T>`: the same bytes, so the round's two
  players prove nothing changed on the wire); the two readers ask the session face. The core's stand-in for the
  marker (`core/UnityMath/Netcode.cs`) then goes.
- **Services and Vivox only in Net** (and `Boat.Editor` for `SoundCheck`, `NetPart`).
- **The lowest nine assemblies reference no package at all.**

## The stack, and what a change recompiles

The view is still one tall stack, 5e's other weak spot: a change in `Boat.World` recompiles all 26 above it, in
`Boat.SeaSky` 13, in `Boat.Land` 11. The leaves are where the gain is: Talk 7, Chart 8, the city's look and scene 7 to
8, Player 7, Menu 5, Net 4. Two more cuts would make low leaves real leaves: Land names `Games` (the game post, 5
uses), so a game's change recompiles 12; a registered post would drop it to the measurers, the Editor and the tests.

**What the Unity compile gains is small; the gain is the compiler holding the map and the checks a change picks.** On the
PC (T114, `unity/Assets/Boat/Scripts/City/CLAUDE.md`): a change in `Boat.CityScene` compiles in 1.8 to 2.1 s against 2.7
to 2.8 s in the game's assembly, and the domain reload after either is 6.5 s; `make/compile.mjs` takes 25 s with nothing
changed. Each round measures the same lines (the Editor's log, `Tundra build success (n seconds)`) for a change in its
own assembly and in `Boat.Player`, before and after.

## What the scanner cannot see, found by reading

1. **Three finders look only in their own assembly** (`typeof(X).Assembly.GetTypes()`):
   - `HomeLane.Finder` (`Scripts/Sea/HomeLane.cs:67`) finds `INearestCity`'s maker, `NearestCity`, in
     `Scripts/MadeIslands/`. Today both are in `Assembly-CSharp`; cut either (round 2) and the home lane is silently
     gone, with nothing failing. `NearestCity` must register itself (`[RuntimeInitializeOnLoadMethod]`), with a test that
     seed 1 has its lane.
   - `WeatherKind.Arranged` (`WeatherKind.cs:137`): the kinds (`Calm`, `Fog`, `Storms`, `LandAndSeaBreeze`) are all
     sky's, so all in `Boat.SeaSky`: safe while a new kind is put there.
   - `RaisingStep` (`Land/Raising/RaisingStep.cs:30`): its twelve steps are all in `Land/Raising/`: safe while a
     step from another assembly (the city's, the made islands') registers instead.
   - The scene builder finds its parts by `TypeCache` over every assembly (`Editor/SailingTestBuilder.cs:27`): safe.
2. **A folder named `Editor` inside an `.asmdef`'s folder is compiled into that assembly**, not the Editor's. The 23
   scene parts in `Scripts/{Boats,City,Land,Life,Look,Net,Play,Sea,Sound}/Editor/` each get an `.asmref` to
   `Boat.Editor` in the round that cuts their folder (R02 keeps them beside their module), or the player build breaks.
3. **Partial classes** (8 groups) are each one module's, so one assembly's; but `Islands` is split over
   `Land/Islands.cs` and `Land/Raising/{Forest,Rocks,Surf}Step.cs`: `Islands.cs` moves to `Land/` in Land's round.
4. **`tools/check/tests.cs` finds the tests only in `Assembly-CSharp-Editor`** (its lines 7 to 9): it must also take
   `Boat.Tests` in the round that cuts the tests.
5. **The core compiles the game's files by path**: 370 `$(Game)` paths in `core/World/World.csproj`,
   `core/Tests/Tests.csproj`, `core/GameModules.props` and `core/Tests.props` (`grep -rhoE 'Include="\$\(Game\)[^"]*"'
   core | sort -u | wc -l`). A round that moves files moves them there too: `node tools/check/test-projects.mjs --write`,
   then `--check` and `dotnet build core`.
6. **The updates' stand-in** says a code change replaces `Assembly-CSharp.dll` (`tools/lib/updates.mjs:57`,
   `tools/update/game-shape.txt`); after the split it replaces one or a few `Boat.*.dll`, smaller: the stand-in follows
   in the last round, and the delta measured again (`make/updates.mjs prove`).
7. **The scanner's two false crossings**: `BeachPlants.cs:271` calls a method of its own named `Reach` and
   `CityPaving.cs:179` declares a constant `PathStep` in a list (`PathFrom = 0.6f, PathStep = 0.5f`), each read as the
   type of that name. `CityLook` compiles today without Land, which proves the second; the first is also in
   `modules-known.txt` (`landplan>far`), so the ratchet counts one reach that is not there.
8. Not in the code: no `[SerializeReference]`, no assembly-qualified names, no extension methods, no
   `InternalsVisibleTo`; `internal` in eight files (`grep -rlw internal unity/Assets/Boat/Scripts`), the two read (`CityCrowd`, `WeatherKind`) inside their own module; the round's compile shows any other. Scenes and prefabs hold scripts by
   GUID, which a `git mv` with the `.meta` keeps.

## Turning the map round at Net

The map lets the menu use the network (`module menu uses ... net`), so the network cannot be fenced while the menu
names it. The plan turns it: `Boat.Menu -Boat.Net`, `Boat.Net +Boat.Menu`. The menu's 6 pairs into Net then cross,
and Net's 2 into the menu (`PauseMenu`, `HelmHud`) become allowed. Who names `Boat.Net` then (`--into Boat.Net`): the
menu and the player (to be undone), the two-player runs, the measurers, the Editor and the tests: the game never does.
The face is 5e's `IPeers` (am I alone, host or a crew member, who am I, voice levels, the other sailors), in World
beside `ISharedWorld` (`Play/Shared.cs`, already the port the land and boats talk through), filled by Net before the
first scene (as `CityFacesFilled` fills the city's). `modules.txt` turns the same way in that round.

## The far field, the sky and the sea as one assembly

`plan-apart.txt` keeps them three: far's 13 pairs (23 uses) are mostly into the sky (`WeatherCells`, `PaceSettings`,
`Atmosphere`, `Sky`: 9), the sky's 9 (18) mostly into the sea (`Sea`, `Spray`, `SeaWaves`: 6). Together (`plan.txt`) the
16 left all point up out of the three, and all 66 files are already in `Scripts/Sea/`: the 21 others there go (the
islands' plan, the world's four, three of the land's, the sea's sound, its scene parts), and the sea's folder needs no
split first (T10 can come later inside the assembly). The cost: a change in the sea recompiles the sky's 26 files and
the far field's 13 with it, which change together in 53 commits of 777 anyway (`node tools/work/modules.mjs`, "sea+sky").

## The rounds, in order

Each round is one or two layers on the PC, compiling alone, bottom up: an `.asmdef` cannot reference
`Assembly-CSharp`, so everything an assembly stands on is cut before it. Every round proves itself by:

- **The base, every round:** `node tools/make/compile.mjs` (no errors), `node tools/make/build.mjs` (the game builds),
  `node tools/check/tests.mjs` (the Editor's tests), `node tools/check/tour.mjs quick` (the quick scripted run's lines and
  its hash the same as before), `node tools/check/test-projects.mjs --check` and `dotnet build core -c Release` when files
  moved, `node tools/work/lint.mjs`, and the compile time: the `Tundra build success` line for a change in the round's
  assembly and in `Boat.Player`, before and after.
- **Plus, by round:**

| Round | Cuts | Undoes | Plus |
|---|---|---|---|
| 1 (cheap) | `Boat.World` whole (12 files in), `Boat.Games`, `Boat.Goals`, `Boat.Patches`, `Boat.Talk`, `Boat.Save` (3 in); the analyzers if the user wants them (a question) | 0 crossings; the markers off `ChanceMoment`, `ChanceShared`, `FlaxPull` | two players (`make/net.mjs <folder> 30`, then its `flax` and `games` modes: the chance moment and the pulled flax go on the wire); `measure/land/game-post.mjs` |
| 2 | `Boat.LandPlan` (8 in from `Sea/`), `Boat.Chart`, `Boat.MadeIslands` | 5 pairs moved down (the sixth is false); `HomeLane`'s finder registered | `check/picked.mjs --run`; the golden views (`check/golden.mjs take`, `compare`: the islands' plants); a test of the home lane |
| 3 | `Boat.SeaSky` (the 21 others out of `Sea/` first, its parts by `.asmref`) | 16 pairs: the crew's, islands' and hulls' faces | the full scripted run, the golden views and the `horizon-*` guards, `measure/bench.mjs --rounds 3` (the sea's Burst jobs now in their own assembly), two players (the pace on the wire; `make/net.mjs <folder> 40 local breeze`) |
| 4 | `Boat.Look`, `Boat.Land` (`Islands.cs` and two stands in), `Boat.Life`, the boats' plain plan below Land | 3 + 19 + 1 pairs: the boat face and its registry | the guards (`check/guards.mjs`), two players with hands and heaps (`make/net.mjs <folder> 100 local ashore`, `castles`), `measure/land/landing.mjs save` |
| 5 | `Boat.Boats`, `Boat.City` | 0 | `check/sailing.mjs`, the dock guard (three players), `measure/city/visit.mjs --sail-in bone:13`, `measure/city/kit.mjs` once |
| 6 | `Boat.Player`, `Boat.Sound`, `Boat.Menu` | 5 + 1 + 7 pairs: the session face, the menu flag, the meters registered | two players plain and hands; `measure/play/debug-menu.mjs`; `measure/sound/sound.mjs` |
| 7 | `Boat.Net` fenced, `Boat.NetRuns` (34 in), `Boat.Measure` (15 in) | 24 pairs: the runs registered by name | every two-player mode a guard names, three players; a row in `assemblies.mjs` sealing `Boat.Net` (shown failing once) |
| 8 | `Boat.Editor`, `Boat.Tests`; `Assembly-CSharp` empty | `tests.cs` takes `Boat.Tests`; the updates' stand-in | `check/tests.mjs --all`; `make/nightly.mjs --after-batch` |

Round 1 is cheap because every assembly in it is a leaf: 0 upward crossings, 15 files to move and three markers.

## What the tools and how-we-work must follow

- **`tools/work/modules.txt`:** the plan's `assembly` rows join it in round 1 (one file says each file's module and
  assembly), so `plan.txt` stops being a study; in round 7 `menu` stops using `net` and `net` uses `menu`; a module for
  the boats' plain plan (round 4); `City/CityChecks.cs` becomes `measure`.
- **`tools/work/rules/assemblies.mjs`:** today it seals three of the city's assemblies by folder. With the rows in
  `modules.txt` it can check what the compiler cannot: each cut assembly's `.asmdef` references no more than its row
  lets it (the packages too: Netcode outside Net fails), every file of the assembly lies in its folder (the `moves`
  list empty for it), no `Editor` folder inside one without its `.asmref`, and `Boat.Net` named only by the runs, the
  measurers, the Editor and the tests.
- **`tools/check/picked.mjs`:** `CityLook` is the one rule today (a change only in the city's look runs the island
  maker's project). Generalised: a change only inside one assembly runs the test projects of it and of the assemblies
  recompiled with it (this table's last column), the lint and its own pictures; a leaf's (Talk, Chart, the city's look)
  then skips the scripted runs and the two players as the city's look does.
- **`docs/work/how-we-work.md`:** a split round is a Unity task with the base proof above; a file moves with its
  `.meta` by `git mv`; `test-projects.mjs --write` in the same commit; after a round, the "checks, in layers" name the
  assembly a change is in.
- **`tools/check/tests.cs`, `tools/lib/updates.mjs`:** as above (4, 6).

## Questions for the user

1. **The Roslyn analyzers:** the boat game has none. 5e scopes Microsoft's, Unity's and Sonar's to its own assemblies by
   an analyzer `.asmdef` the others reference. Add them in round 1 (each new assembly references them, so they cover
   only cut code), or leave them out?
2. **Far, sky and sea as one assembly** (`Boat.SeaSky`, 16 crossings, no folder split) or three (`plan-apart.txt`, 32
   crossings to undo and the sea's folder split first)? The plan says one.
3. **The boats' plain plan under Land:** a new module and assembly for `BoatDesign`, `HullPlan`, `OwnRaftPlan`,
   `SailCloth`, `Grips`, `HullShape`, or the land's code that handles boats moved up into Boats instead?
