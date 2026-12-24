# Architecture review, December 2026: are the modules still apart?

Read and measured on `develop` at `eb28220f` (2026-12-16), with no Unity. Every number below comes from the `.asmdef` files,
the lint (`node tools/work/lint.mjs`), `git` at four points in time, or a count over the code; how each was taken is in
"How it was measured" at the end. The words are the glossary's: a **module** is one system that can be changed and
checked alone (D22), its **face** is what it offers the others, a **reach across the map** is a use the map does not
allow, **handed** means a user is given the sea's or the sky's face at start instead of finding the one in the scene.

Where its list stands since: `inside-2026-12-23.md`, "The architecture review's list, point by point".

## The three answers

**1. Are we still on the right path for a decoupled, modular game? Yes, but the path has started to bend.**
The big things hold. Every file of ours is in an assembly of its own module (67 assemblies, nothing left in
`Assembly-CSharp`); the compiler holds the map, so nothing reaches upward; the four sealed assemblies (the city's look,
scene and faces, and the network: 107 types) are named from outside 0 times; the reaches across the map are still 15
(all shader globals, the same 15 as on 10 December, down from 187 on 22 November). The week's 197 merges spread over
the files: the most-edited file was touched by 14 of them, where in November one builder function was in 31 tasks.
What bends it: new work that had no home went to the bottom of the map, into `Boat.World`, instead of a module of its
own (see 2), and a few faces grew to carry what belongs somewhere else.

**2. Have the recent experiments and fixes raised the coupling between modules? Partly: not on the compiler's
map, yes around it.**
On the map, no: since 10 December, the references between modules grew from 456 to 483, and every new one is a
downward, allowed use. 21 came with the two new kits (the path kit C172 and the building kit C164), 2 with the home
village (C149, the city now using the materials and the paths), and 4 with a new test assembly (`Boat.City.Tests`,
B423). No merge added a reach to `tools/work/modules-known.txt` or an unused reference to `tools/work/references-known.txt`.
Around the map, yes, in four ways:
- **`Boat.World`, the floor every module stands on, grew by 41% in a week** (2,205 to 3,118 lines, 13 new files): the
  fire's look and light (X32 to X40: `FireOption`, `FireHeat`, `FireLights`, `FlameLife`, `FireLight.hlsl`), the world's
  warmth and ice (W09: `Warmth`, `IceBody`, `IceMelt`), the player-harm rule and the host's rules (B299, B492:
  `PlayerHarm`, `HostRules`), the harpoon's throw (B297: `Throwing`), the freak waves (B292), the ground shade (#1145)
  and the meshes' spare copies (X50). Each went there because two modules above needed it and neither could name the
  other. `Warmth` is now read by 10 modules, the fire's types by 5. A thing in World is something every module, and
  every other game that takes a module, carries.
- **Shared state grew by 21%** (391 to 474 static fields that can change), and the files that read the command line
  for a switch went from 20 to 33.
- **Faces widened.** The far view's face doubled (5 to 10 members: the sea's surface, its added water and its height,
  the weather's clock, the ice's breaks), because the ice wall and the drifting ice (W03 to W07, about 4,000 lines) were
  put in the far view and need the sea. The land's face gained 8 members asking the boats to draw a log, a flax
  bundle or a sail roll (C176, B237), because those parts' drawing lives in the boats, above the land. The sky now
  reads the fire at the eye and the world's warmth.
- **Experiments left code in the game.** Three experiments whose answer was "don't" or "not this version" still have
  their code and shader branches in the sea and the land (still foam, the glitter along the wind, the stream parting),
  and the fire's five-way choice (four unused) lives in `Boat.World`. All are off or unused by default, so the game
  runs as before, but each is a field, a static and a shader branch a future change has to step round.

**3. Did we finish decoupling every part of the game? No.** The cut into assemblies is finished (R17 to R24). What is
not: the land is not handed as the sea and the sky are (its four busiest objects and the boats' own rafts are found by
`.Instance` 217 times from other modules); the sea, the sky and the far view still name this game's islands and home, so "free for other
games" (`docs/design/MODULES.md`) is not yet true; `Boat.World` has become a catch-all; 15 shader globals still cross the
map (R34, open); each module's own scene, views and frame-rate line are only partly there (R06, open); 117 of the 483
references between our assemblies are listed but unused. Of the code, 63% builds in the plain-C# core with no Unity,
but the land is at 12%, the player at 19%, the meteor at 18% and the sea at 33%.

## The modules at a glance

Health: **clean** (it stands alone on its own face), **a few leaks** (one to three named things to move), **tangled**
(it names much of the game or holds what is not its job). Lines are C# outside tests; "core" is the share that builds with
no Unity.

| Module | Lines, core | Health | What leaks | The fix |
|---|---|---|---|---|
| Air | 467, 81% | clean | its two references (World, the islands' plan) are unused | drop them; it then stands on nothing |
| Paths | 502, 100% | clean | uses only `Seeded` from World | none |
| Strike | 1,134, 100% | clean | none | none |
| Materials | 1,192, 57% | a few leaks | its kit shader includes World's `KitIndoors.hlsl`; holds this game's kit looks | move the include into Materials |
| Kit | 2,605, 100% (drawn part 0%) | a few leaks | its face `IKit` is shaped by the cities (about 22 members) | narrow the face when the next kit user comes |
| Save | 1,047, 94% | a few leaks | names `FreakWaves` and the pace's record from World | the freak waves' record with the sea's |
| Far | 3,276, 57% | tangled | the ice wall and drifting ice (4,000 lines, near things solid to a hull) need the sea through a doubled face; names the islands' plan's trees and palms; `FarIsland.shader` reads the sea's level | the ice a module of its own above the sea |
| Sky | 7,893, 61% | a few leaks | names this game's home (`HomeLane`, `GrownHome`), the fire at the eye (`FireLights`), the warmth, the ice wall; `SkyCommon.hlsl` reads the sea's level; the tone curve and glow put our look on every camera | hand the home and the fire in through its face |
| Sea | 6,180, 33% | a few leaks | needs the sky (16 of its types); its shader reads 7 land globals (sea bed, shore, fire); two dead experiments | R34's owners; take out the experiments |
| LandPlan | 10,121, 100% | clean | its `CLAUDE.md` does not list the paths it now uses | fix the line |
| IslandMaker | 61,910, 100% | clean but big | one assembly of 174 files; `beachesInBays` dormant | split by job when next touched |
| Look | 6,296, 92% | a few leaks | its grass and sway shaders read 6 land globals | R34 |
| BoatPlan | 3,057, 94% | clean | its face `ISharedBoat` grew 3 asks in a week | none yet |
| Land | 15,131, 12% | tangled | not handed: `Islands.Instance` 64 times outside, `Castaway` 44, `LooseThings` 41, `Village` 28; asks the boats to draw its things; 3 dead experiment pieces | hand it as the sea is; parts' drawing down to the kit |
| Boats | 12,043, 50% | a few leaks | draws the land's carried things; `OwnRafts.Instance` 40 times outside; unused references to the air and the look | move the drawing down; hand the rafts |
| Life | 2,687, 59% | clean | one unused reference | trim |
| Player | 6,469, 19% | a few leaks | 4 unused references; its plan mostly not in the core | more of the plan in the core |
| Meteor | 5,093, 18% | a few leaks | 4 unused references; the hurry cannot see a cast iceberg or rogue wave (the meteor is above the player) | a "danger at a place" face in the sea |
| City (4 assemblies) | 10,956, 6% | a few leaks | the game side names 24 assemblies (3 unused) | trim; it is the city's join, so wide is expected |
| Sound | 1,676, 8% | a few leaks | 5 unused references, among them its one extra (`+Boat.Look`) | trim |
| Menu | 1,993, 3% | tangled | `PauseMenu.cs` names 15 modules and was in 10 merges this week; 8 unused references, two of them extras the map gave it (the island maker, the city's sealed scene) | rows register themselves (R03); trim |
| Net | 2,394, 6% | a few leaks | sealed and clean from outside, but names 18 assemblies (6 unused) and its report names the sky, the storms and the start | the report's pieces register (R03) |
| World | 3,118, 45% | tangled | the catch-all: fire, ice, warmth, harm and host rules, throwing, freak waves, the ground shade, mesh copies | empty it of game features, then fence it |

## What to do, worst first

1. **Empty `Boat.World` of game features, then fence it (L).** Fire's five files and shader to a fire module
   between the patches and the land; `Warmth`, `IceBody`, `IceMelt` to the sky or a climate module; `PlayerHarm`,
   `HostRules`, `Throwing` to the boats' plain plans; `GroundShade` to the land; `FreakWaves` to the sea. Then a lint
   list of World's files that may only shrink, so the next one needs the curator's word.
2. **Hand the land as the sea and sky are handed (L).** A face for the islands, the start, the loose things, the
   village and the own rafts, set at start; the lint's `handed` rule widened to them (217 uses by other modules today).
3. **Move the ice out of the far view (M).** `IceWall`, `IceDrift`, `IceWallDrawn` and the `Ice*` shaders into a module
   above the sea; the far view's face back to its 5 members.
4. **Take out what the experiments left (S).** Still foam (#1131), the glitter along the wind (#1173), the stream
   parting (#1152), the fire's unused kinds A, C, D and E (X40), and the tone curve's none, neutral and aces (#1113).
   Each file is listed under "The experiments" below.
5. **Make the sea, sky, far view and air truly free for another game, and prove it (M).** Hand in the home lane, the
   home island, the islands' plan and the fire at the eye through their faces; add a check that builds Air, Far, Sky and
   Sea with only a small base and their faces filled by a stand-in.
6. **Move the carried and wrecked things' drawing below the land (M).** `CarriedParts`, `WreckParts` and
   `PartsDrawn` from the boats to the kit, so the land's face loses its 8 drawing asks.
7. **Trim the unused references (S).** 117 of 483 (41 in the game's own assemblies: the menu 8, the network 6, the sound 5,
   the meteor and the player 4 each); drop the extras the map gave the menu (`+Boat.IslandMaker +Boat.CityScene`) and
   the sound (`+Boat.Look`), and the 11 rows of `tools/work/references-known.txt` already gone from the code.
8. **One list of switches (S).** 33 files read the command line themselves; a switch named once with its owner,
   its default and its experiment's issue, so a concluded one shows up.
9. **Promote what the experiments settled (S).** The sky's table (drop `-sky-march` and the march branch), the green
   flash's two tuning switches to fixed numbers, the ground shade's home; ask the user about the fish flick (#1156);
   turn `beachesInBays` (I40) on or take it out; bring `docs/research/experiments/board.json` up to date.
10. **Give the 15 cross-module shader globals owners (M, R34 #897).** The sea's 7 land globals, the look's 6, and the
    sea's level read by the sky and the far view.
11. **Split the menu's and the land's busiest files (M).** `PauseMenu.cs` (15 modules, 10 merges this week),
    `Village.cs` (12 merges), `LooseThings.cs` (1,904 lines); the debug rows and skip buttons registered (R03 #153,
    its blocker looks stale).
12. **A danger face for the hurry (S).** The sea keeps a list of dangers at a place that anything can add to; the
    meteor adds its iceberg and rogue wave, the hurry reads it (B496 could not see them).
13. **Finish each module's own scene, views and frame-rate line (M, R06 #158).** `tools/views/views.mjs` and
    `tools/measure/bench.mjs` to take a module's scene.
14. **More of the plan in the core where it is thin (M).** The land (12%), the meteor (18%), the player (19%), the sea
    (33%): a share per module the lint keeps from falling.
15. **Tidy the backlog and the docs (S).** Close T10 (#160) and R07 (#159, or cut it to its compile-time number); rewrite
    R11 (#155) as the structure only; R33 (#896) to ready; T144 (#900, now 42 files with no layer row); the epic's lists
    (#151, #152, #157); `docs/design/MODULES.md`'s "Where it stands" (dated 2026-12-03); `unity/Assets/Boat/Scripts/LandPlan/CLAUDE.md`'s
    "May reference" (the paths).

## The detail

### The module map as built

The game's own assemblies (not tests, the Editor, the measurers or the two-player runs), by layer: each stands only on
those in a lower layer (the longest chain of references below it).

| Layer | Assemblies |
|---|---|
| 0 | World, Materials, Strike |
| 1 | CityKindFaces, Games, Goals, Patches, Paths, Save |
| 2 | Kit, LandPlan, Talk |
| 3 | Air, BoatPlan, Chart, IslandMaker, KitDrawn, ValleyChem |
| 4 | CityFaces, CityKinds, CityLook, Far, MadeIslands |
| 5 | CityScene, Sky |
| 6 | Look, Sea |
| 7 | Land |
| 8 | Boats, Life |
| 9 | City, Meteor, Player |
| 10 | Sound |
| 11 | Menu |
| 12 | Net |

The same with every reference implied by another left out (54 of 205 shown):

```mermaid
graph BT
  Air --> LandPlan
  BoatPlan --> LandPlan
  Boats --> Land
  Chart --> Goals
  Chart --> LandPlan
  City --> Boats
  City --> CityKinds
  City --> CityScene
  City --> MadeIslands
  CityFaces --> IslandMaker
  CityKindFaces --> World
  CityKinds --> IslandMaker
  CityKinds --> Talk
  CityLook --> IslandMaker
  CityLook --> KitDrawn
  CityScene --> CityFaces
  CityScene --> CityLook
  Far --> Air
  Games --> World
  Goals --> World
  IslandMaker --> Kit
  IslandMaker --> Paths
  Kit --> CityKindFaces
  Kit --> Materials
  KitDrawn --> Kit
  Land --> BoatPlan
  Land --> Games
  Land --> Look
  Land --> Patches
  Land --> Save
  Land --> Sea
  LandPlan --> Paths
  Life --> Land
  Look --> Materials
  Look --> Sky
  MadeIslands --> IslandMaker
  MadeIslands --> LandPlan
  Menu --> City
  Menu --> Sound
  Meteor --> Boats
  Meteor --> Strike
  Net --> Menu
  Net --> Meteor
  Patches --> World
  Paths --> World
  Player --> Boats
  Player --> Chart
  Player --> Life
  Save --> World
  Sea --> Sky
  Sky --> Far
  Sound --> Player
  Talk --> Goals
  ValleyChem --> LandPlan
```

Most used (references into it): World 33, the islands' plan 18, the air 11, the sky 11, the far view 10, the materials 10.
Most using (references out): the city's game side 24, the menu 19, the network 18, the player 15, the meteor 14, the land
13, the sound 13, the boats 12.

**Against the docs.** The lint holds every `.asmdef` to its row of `tools/work/modules.txt` ("66 cut assemblies, 0 not as
their rows say"), so no reference breaks the map. Each folder's `CLAUDE.md` "May reference" line agrees with its
`.asmdef` but for `unity/Assets/Boat/Scripts/LandPlan/CLAUDE.md`, which leaves out the paths (added by C172). Allowed but unused: 117 of
483 (the lint's own count); the game's own assemblies' 41 are, by assembly: Menu 8 (the air, the chart, the city's
scene, the far view, the island maker, the look, the patches, the sound), Net 6, Sound 5, Meteor 4, Player 4, City 3,
Air 2, Boats 2, and one each in BoatPlan, CityFaces, CityKindFaces, CityKinds, Land, Life, Sea. 11 rows of
`tools/work/references-known.txt` are notes the lint prints as gone and should come out.

**Cycles.** None between assemblies: the compiler refuses one. The near-cycles, where a lower module reaches a higher
one through a face or a shader global, are the designed ones plus two new ones:
- the sea and the land (the sea's faces for surf beds; the sea's shader reading `_SeaBed`, `_SeaShoreWay`, `_FireAt`, `_FireColor`);
- the sky, the far view and the sea (`_SeaLevel` read by `SkyCommon.hlsl` and `FarIsland.shader`; `SkyFaces` for the level);
- the land and the boats (`LandFaces`, filled in `unity/Assets/Boat/Scripts/Boats/LandFacesFilled.cs`);
- the player and the network (`Peers`, `IMate`, `Shared`);
- the menu and the network (the network was put above the menu in R23, the menu reaching it by `Peers.Session`);
- new: the far view and the sea, through `FarFaces.Surface`, `AddedWater` and `SeaHeight` (W03 to W07, the ice);
- new: the land and the boats for drawing, through the 8 drawing asks on `LandFaces` (C176, B237).

**Sealed and handed.** Sealed: `Boat.CityLook`, `Boat.CityScene`, `Boat.CityFaces`, `Boat.Net` (107 types, 0 named
from outside). The menu's `.asmdef` still references the city's sealed scene, unused. Handed: the sea and the sky
(`Sea.Instance` and `Sky.Instance` 13 times in their own roots, 0 outside). Not handed: the land's `Islands`,
`Castaway`, `LooseThings`, `Village` and the boats' `OwnRafts` (64, 44, 41, 28 and 40 uses from other modules).

### How the faces have grown (10 December to the tip)

| Face | Then | Now | What came in, and why |
|---|---|---|---|
| `SeaFaces` | 9 members | 9 | nothing |
| `SkyFaces`, `ISky` | 5, 1 file | 5, `HourAt` at a place added | W21's hour by place |
| `FarFaces` | 5 | 10 | the sea's surface, its added water and height, the weather's clock, the ice's breaks (W03 to W07) |
| `LandFaces` | 6 | 6 members, 8 drawing asks on its boat face | a log, a broken plank, a lashing, a flax bundle, resin, a sail roll, cloth (C176, B237) |
| `MaterialFaces` | 4 | 4 | nothing |
| `Peers` | 5 | 5 | nothing |
| `Shared` | 50 | 55 | the village fire and the chance book shared (X30, B293) |
| `IMate` | | two asks added | a handle in a hand, a crew place by its lasting number (B439, B440) |
| `ISharedBoat` | | two asks added, one changed | moor with a top, batten the hatch, the harpoon (B415, B297, B452) |
| `unity/Assets/Boat/Scripts/Play/SeaFacesFilled.cs` | 53 lines | 64 | the far view's new four, and the home hour for `Warmth` |
| `unity/Assets/Boat/Scripts/Boats/LandFacesFilled.cs` | 18 lines | 26 | the drawing asks |

### Coupling over time

The last commit on `develop` on each day (`git rev-list --first-parent --before`):

| On `develop` | Commit | Assemblies | References between ours | Reaches across the map | Unused references listed | Substances outside the library | City kits reached by type |
|---|---|---|---|---|---|---|---|
| 2026-12-01 | `93238fdd` | 10 | 15 | 113 | (no list yet) | (no list yet) | (no list yet) |
| 2026-12-10 | `539145a6` | 63 | 456 | 15 | 128 | 18 files | 12 files |
| 2026-12-14 | `d21f7db4` | 66 | 479 | 15 | 128 | 18 files | 12 files |
| tip, 2026-12-16 | `eb28220f` | 67 | 483 | 15 | 128 (117 really) | 19 files | 12 files (fewer uses) |

Assemblies counts every `.asmdef` under `unity/Assets/Boat/` but the analyzers'; references are those between our own.

**Merges since 10 December that added a reference between modules or a row to a known list:**
- `e6b16193` C172, the path kit: a new module `Boat.Paths`, used by the islands' plan, the island maker, the land, the
  made islands and the look's tests (7 references, its own to World included).
- `cf2922e7` C164, the building kit: `Boat.Kit` and `Boat.KitDrawn`, used by the island maker, the city's look, scene
  and game side, the measurers, the runs and the city kinds' tests (the city's look let go of the materials: 16
  added, 1 dropped).
- `e96d698b` C149, the home village: the city's game side now uses the materials and the paths.
- `3e46ebf8` the tone curve (#1113, with B420 and X40): the sky's Unity tests take URP (packages, not ours).
- `6f9c6c28` B423: a new test assembly, `Boat.City.Tests` (4 references).
- `1158ba16` B487, the reef on a worker: a row in `tools/work/materials-known.txt` (the reef's colours split into
  `ReefGrowing.cs`, one more substance outside the library).
- (`tools/work/cityids-known.txt` fell: `CityGround.cs` 15 uses to 8.)

**The work of 15 and 16 December, one by one.**
- **The fire (X32 to X49):** added no reference, but put six things in `Boat.World` (`FireOption` 227 lines with
  `ParticleSystem` code, `FireHeat`, `FireLights`, `FlameLife`, `FireLooks`, `Shaders/FireLight.hlsl`), now read by the
  land, the boats, the valley and the sky; the grass, trees, ground, coals and smoke shaders include the World's fire
  light. Health: a module missing.
- **The tone curve (#1113) and the glow (X36, B420):** in the sky, where it is drawn; clean, but it puts our look on
  every camera, so another game taking the sky takes our grading.
- **The sky's table (#1106, X47) and the green flash (#1176, X48):** in the sky alone. Clean.
- **The ground shade (#1145, X46):** a switch in `Boat.World` read by the land's and the look's shaders, which now
  compile twice the fragment variants (`_SCREEN_SPACE_OCCLUSION`); does nothing on Mobile (no SSAO there).
- **The storm discs (W30, `c7c81a58`):** the sky alone, one line each in the sea's swell and the mast's lightning. Clean.
- **The hurry's dangers (B496, `baaa225e`):** in the player, reading the far view's ice and the sea's whirlpools (both
  allowed). The charms' iceberg and rogue wave live in the meteor, above the player, so the hurry cannot see them; it was
  left so rather than reaching. Right call; task 12 gives it a way.
- **The player-harm rule (B492) and the host's rules (B299):** `PlayerHarm` and `HostRules` in `Boat.World`, the
  rule read by the boats' plans and the meteor, the setting by five modules. Small, but World again.
- **The island cache's fingerprint (B468, `e9b1bfc6`):** walks the island maker's references at run time to know when
  its cache is stale. It adds no coupling, but every unused reference the island maker keeps now also throws its cache
  away for nothing: one more reason to trim.
- **Cost (B469) and LoopPitch (B467):** each in its own module (World's cost lines, the sound). Clean.
- **NetWords and MenuWords (`f3952148`):** the words a player sees, each in its own module with core tests. Clean.
- **Beaches in bays (I40, `90ce1fef`):** the island maker alone, behind `beachesInBays`, which nothing in the game turns on.

### The experiments

The rule (`docs/research/experiments/README.md`): an experiment changes nothing the game runs. The console ones did
not: 25 experiments under `core/Experiments/` touched nothing outside their folders, and nothing references them. (Some
compile each other's files: E1117 takes E1116's and E1118's, so deleting one can break another.) The ones merged into
the game behind a switch:

| Experiment | Merge | Answer | Now | What it left in a module | Remove or keep |
|---|---|---|---|---|---|
| #1131 still foam | `aead2d95` | the full pass, not this one | off, `-still-foam` | `Sea/StillFoam.cs`; `StillFoamAt` and the normals texture in `SeaNear.hlsl`; a line in `Sea.shader` | remove |
| #1173 glitter along the wind | `582314aa` | don't | off, `-sea-glitter-along` | `Sea/SeaGlitter.cs`; `_SeaGlitterAlong` and a branch in `Sea.shader` | remove |
| #1152 stream parts | `283e535a` | don't, not on this stream | off, `-stream-parts` | `Land/Raising/StreamParting.cs`; parting code in `WaterfallStep.cs`; three properties in `FallsWater.shader` | remove |
| X40 fire options | `3e46ebf8` | B chosen (X38) | B, `-fire a..e` | `World/FireOption.cs`; `FireVolume`, `FireCards`, `FireHybrid` in `Land/Shaders/FireOptions.hlsl`; old paths in `Torch.cs`, `Village.cs` | remove A, C, D, E; move the rest out of World |
| #1113 tone curve | `3e46ebf8` | take ours | ours, `-tonemap` | `Sky/ToneCurve.cs` keeps none, neutral and aces; `GlowShown.Curve` overrides URP's; a stale header in `Sky/Editor/CloudsPart.cs` | keep ours, remove the rest |
| #1145 ground shade | `26641516`, X46 | take it | on, `-no-ground-shade` | `World/GroundShade.cs`, `World/Shaders/GroundShade.hlsl` | promote, home in the land |
| #1106 sky table | `93c5482e`, X47 | take it | on, `-sky-march` | `Sky/SkyTable.cs`; the march kept in `SkyCommon.hlsl` | promote, drop the march when no longer compared |
| #1176 green flash | `b7b6c4e5`, X48 | take it | on, three switches | `Sky/GreenFlash.cs` | promote, the two tuning switches to fixed numbers |
| #1156 fish flick | `9067dba0` | the user's eye on the films | off, `-fish-flick` | `Life/FishFlick.cs`; `flick[]` in `Fish.cs`; a bend in `Look/Shaders/Fish.shader` | ask the user |
| #1277, #1278 memory | `4e9169f2` | answered | a measurer, `-bench-memory` | `Measure/BenchMemory.cs` | keep (a measurer) |

Every switch above is off by default or is the experiment's chosen answer, so the game runs as the verdicts say. No
experiment added a reference between modules. Two put a switch in `Boat.World` (the fire's options, the ground shade).
`-storm-line` is not in the code. `docs/research/experiments/board.json` stops at #1149, and says #1113, #1131 and #1145 are
still queued.

### What is left to cut

- **Nothing in `Assembly-CSharp`.** Every `.cs` under `unity/Assets/Boat/` is in an assembly of ours.
- **The catch-all.** `Boat.World`: 46 files, 3,118 lines, read by every assembly; 13 of its files came this week, 8 of
  them game features (above).
- **The biggest files, and how many other modules each names** (by the compiler's own references, World left out):

| File | Lines | Modules named | Merges this week |
|---|---|---|---|
| `unity/Assets/Boat/Scripts/Menu/PauseMenu.cs` | 1,034 | 15 | 10 |
| `unity/Assets/Boat/Scripts/Net/NetWorld.cs` | 577 | 12 | 6 |
| `unity/Assets/Boat/Scripts/City/Game/CitiesInWorld.cs` | 554 | 13 | |
| `unity/Assets/Boat/Scripts/Land/Village.cs` | 1,174 | 10 | 12 |
| `unity/Assets/Boat/Scripts/Land/LooseThings.cs` | 1,904 | 9 | |
| `unity/Assets/Boat/Scripts/Land/Castaway.cs` | 997 | 8 | |
| `unity/Assets/Boat/Scripts/Sky/Sky.cs` | 1,135 | 4 | 12 |
| `unity/Assets/Boat/Scripts/IslandMaker/CityLayouts.cs` | 3,469 | 3 | |

  The measurers name more (`ViewTaker.cs` 20, `FrameMeter.cs` 16), as they are meant to. The files edited by most
  merges this week: `ViewTaker.cs`, `Grass.shader`, `Land.shader` (14 each), `Sky.cs`, `Village.cs` (12), `PauseMenu.cs` (10).
- **Shared state.** 474 static fields that can change (World 66, the land 54, the player 41, the sky 39, the meteor 37,
  the sea 36); 61 files hold a static `Instance`.
- **The plain-C# core**, by module (C# outside tests and scene parts; the files `core/World/World.csproj` compiles):

| Module | Lines | In the core |
|---|---|---|
| IslandMaker, LandPlan, Kit, Paths, Patches, Goals, Games, Talk, Chart, Strike, CityKinds | 91,724 | 100% |
| MadeIslands, Save, BoatPlan, Look | 12,610 | 92 to 95% |
| Air | 467 | 81% |
| Sky | 7,893 | 61% |
| Life, Materials, Far, ValleyChem | 8,874 | 55 to 59% |
| Boats | 12,043 | 50% |
| World | 3,118 | 45% |
| Sea | 6,180 | 33% |
| Player, Meteor, City's game side | 15,229 | 18 to 19% |
| Land | 15,131 | 12% |
| Sound, Net, Measure, Menu | 14,485 | 3 to 8% |
| NetRuns, KitDrawn, CityScene, CityLook, CityFaces | 15,976 | 0% |
| All | 203,975 | 63% (47% without the island maker) |

- **The open tasks on modules** (checked against the code):

| Task | Says | Truth |
|---|---|---|
| R07 #159 | an assembly a module | done in fact (R17 to R24), but its compile-time number |
| R06 #158 | each module its scene, views and frame-rate line | partly: 7 module scenes, no views or bench line by scene |
| R03 #153 | the two-player report's pieces and the debug rows register | partly; blocked on "two players stopped agreeing", which the handoff says is fixed |
| R11 #155 | the carried things and the start as modules | the reaches are gone; the files are still in the land |
| R33 #896 | the sea's component split by job | still needed (`Sea.cs` 733 lines); its blocker R32 is closed |
| R34 #897 | the cross-module shader globals owned | still needed (15) |
| T10 #160 | split the sea folder | done in fact (R19, R25) |
| T144 #900 | files missing from the layers | worse: 42 files (26 when written) |

  Missing from the backlog: `Boat.World`'s split; handing the land; the unused references; the faces' growth; a
  "taken alone" check for the modules meant for other games; materials round 5 (no M05) and the city kits' rounds.

### Could another game take a module?

What a second game would have to bring, and what still ties each to this one. Every module also needs `Boat.World`
(today 3,118 lines, fire and ice included) and the game's analyzers, which a second game can drop.

| Module | It needs besides itself | Its scene parts and shaders | Its tests | Ties to this game |
|---|---|---|---|---|
| Air | nothing (its two references are unused) | `Air.hlsl`, `CloudShadow.hlsl`; no scene part | `core/Tests.Air`, `Boat.Air.Tests` (uses the shared test kit) | none: ready today |
| Paths | `Seeded` | none | `core/Tests.Paths` | none |
| Far | World (clock, day, seed, cost, levels), the islands' plan (`IslandPlan`, `ForestTrees`, `PalmGroves`), Air; its face filled with the islands' seed, the sea's surface and level, the weather's clock | its shaders include Air's; `FarIsland.shader` reads `_SeaLevel` | `core/Tests.Far`; `Boat.Far.Tests` names the save, the sky, the look and life | this game's islands, and the ice wall (a game feature in a view module) |
| Sky | Far, Air, the islands' plan (`HomeLane`, `GrownHome`, `WeatherSteering`), World's `Warmth`, `FireLights`, `Sounds`, `GameFolder`, `PaceRecord`; URP | `SkyPart`, `CloudsPart` in `Boat.Parts`; `SkyCommon.hlsl` reads `_SeaLevel` | `core/Tests.Sky`; `Boat.Sky.Tests` names the goals, the save and the sea | the home lane and home island, the fire, our tone curve and glow on every camera |
| Sea | Sky (16 of its types: the pace, the storms, the starting wind), Far, Air, the islands' plan; World's `HurryStretch`, `Shared`, `Settings`; Burst, Collections, Mathematics | `SeaPart`, `UnderSeaPart`; shaders include Air's and the sky's `StarField.hlsl`; read 7 land globals | `core/Tests.Sea`; `Boat.Sea.Tests` names the goals and the island maker | cannot go without the sky; the land's sea bed and the fire in its shader; two dead experiments |
| Materials | nothing compiled; its shader includes World's `KitIndoors.hlsl` | `MaterialLibraryPart`; `Kit.shader` | `core/Tests.Materials` | this game's kit looks in its palette |
| Kit | World (`Seeded`, `IndoorLight`, `Shared`, `StandIns`), Materials, the city kinds' face (`IKit`, about 22 members) | its workbench scene | `core/Tests.Kit` | a face shaped by our cities |
| Save | World (`FreakWaves`, `GameFolder`, `PaceRecord`) | none | `core/Tests.Save` | it is this game's save: another game takes the stores and text, not the records |

So: the air and the paths could go today; the far view, the sky and the sea after task 5 (and 3 for the far view); the
materials and the kit after a small move each; the save is this game's by nature.

### How it was measured

- The assemblies and references: every `.asmdef` under `unity/Assets/Boat/` read at each commit with `git show`, counting
  the references whose name starts `Boat.` (the analyzers left out).
- The known lists: `tools/work/modules-known.txt`, `tools/work/references-known.txt`, `tools/work/materials-known.txt` and
  `tools/work/cityids-known.txt` at each commit, a line a row. The lint at the tip: 15 reaches, 117 of 483 unused,
  66 cut assemblies as their rows say, 107 sealed types named 0 times from outside.
- Lines: `git grep -c ''` over `*.cs`, each file given to the assembly whose folder holds it (the deepest `.asmdef`).
- Static fields that can change: a `static` that is not `readonly`, `const`, a method or a property with only a getter,
  outside tests and the Editor.
- Modules a file names: each identifier matched against the types each assembly declares, kept only where the file's
  own assembly references that assembly, so a word that is also a type name does not count.
- The core's share: the files `core/World/World.csproj` compiles, by module.
- The experiments' and the backlog's findings were read from the merges' diffs and the open issues (381 open, 918 closed).
