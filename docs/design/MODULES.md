# The modular approach, on one page

**The goal:** every system should move as fast as a new project. A change to the sea shouldn't need you to touch, rebuild or re-test the boats, the network or the menu.

**Why it was slow:** when we measured it, all 15 systems were in one loop, each reaching into the others' code in 187 places. A handful of shared files were edited by almost every task: the scene builder (31 tasks), island raising (22), the network session (19), the sky's update (19).

## The five moves

1. **A map of modules, written down.** One file (`tools/work/modules.txt`) says which module each source file belongs to and which modules it may use. The map runs one way: the world at the bottom (clock, settings, world size), then sea, sky, land, boats, player, sound, network, menu on top.

2. **A ratchet, not a rewrite.** Every existing coupling that breaks the map sits on a list (`tools/work/modules-known.txt`). The lint fails any new one, and the list may only shrink. It was 187 at the start of the night of 2026-11-22 and is 15 now, every one a shader global read across the map.

3. **Modules register themselves instead of being listed in shared files.** This is what removes the files everyone edits:
   - The scene is built from parts each module brings.
   - An island is raised in steps each land feature brings.
   - Sounds are asked for by name.
   - Boats ask for "a crew member", not the player's class.
   - Boats and land talk to the network through one small port.
   - The clock's speed is requested, never set from outside.

4. **Rules and numbers live in plain code with no Unity.** The sailing, weather, ship plan and oars are built and tested in the core in seconds, by a builder with no Editor open. Unity only draws them and wires them in.

5. **Each module gets its own small scene, pictures and frame-rate line** (in progress). The sea and sky alone, or an island alone, can then be opened, checked and timed without the whole game.

**Last step, done (T111, R17 to R24, 2026-11-27 to 2026-12-03):** one compiled assembly per module, so the compiler enforces the map and Unity only recompiles the module you changed. Every file of ours is now in an assembly of its own module's: the game's modules bottom up (`Boat.World` to the network, the measurers and the two-player runs), the Editor's own code (`Boat.Editor`) and its tests (`Boat.Tests`); `Assembly-CSharp` and `Assembly-CSharp-Editor` are empty. The table below says each one; the map they followed, assembly by assembly with its crossings and the rounds in order: `docs/design/studies/T118/README.md` (T118; R07 is the split).

## How a change is checked

- The tools name which layers and modules a change touches, and only those checks run before merging (about 15 minutes on the PC; the Mac is taking 25 to 45).
- The slow checks run after the merge in a separate clone, and a failure is bisected to the task at fault.

## Where it stands (2026-12-17)

From the architecture review of 2026-12-16 (`docs/work/reviews/architecture-2026-12.md`, measured on `develop` at
`eb28220f`; its "What to do, worst first" is the list of what comes next).

| Piece | State |
|---|---|
| Map, lint and ratchet | In: 67 assemblies, every `.asmdef` held to its row of `tools/work/modules.txt` (66 cut, 0 not as their rows say); 15 reaches across the map left, all shader globals, the same since 10 December (R34 gives them owners); 483 references between our assemblies, all downward, 117 of them listed but unused (41 in the game's own: the menu 8, the network 6, the sound 5, the meteor and the player 4 each) |
| Scene from parts, island in steps, player in parts | Merged |
| Sounds, settings, clock, crew, network port | Merged |
| The air's sums in a module of their own | In (R15): `air` (the air, the far haze's ring, the atmosphere's tables, the clouds' shadows, `Air.hlsl`, `CloudShadow.hlsl`); its two references (the world, the islands' plan) are unused, so it stands on nothing and could go to another game today; its tests in `core/Tests.Air` |
| Sky stops pushing weather into everyone | In (R04): the sea, the birds and the thunder read the sky's weather here and now |
| An assembly per module | Done (R17 to R24, and the kits since: `Boat.Paths` C172, `Boat.Kit` and `Boat.KitDrawn` C164): nothing of ours in `Assembly-CSharp` or `Assembly-CSharp-Editor`; the compiler holds the map, 13 layers from `Boat.World`, `Boat.Materials` and `Boat.Strike` up to the network. Four sealed (the city's look, scene and faces, and the network: 107 types, named 0 times from outside) |
| Free for another game | Not yet: the air and the paths could go today; the sky still names this game's home (`HomeLane`, `GrownHome`), the fire at the eye and the warmth; the sea needs the sky (16 of its types) and its shader reads 7 of the land's globals; the far view names the islands' plan's trees (the ice wall a module of its own above the sea since R38); the materials and the kit after a small move each; the save is this game's by nature (review, "Could another game take a module?") |
| `Boat.World`, the floor | Emptied and fenced (#1788, 27 December 2026): 23 files, 2,369 lines, where it had grown to 156 and 8,796. What only joins two modules is `Boat.Faces`; the fire, the lights, the leaves, the climate and its ice, the chance moments and what a frame may do are small modules of their own just above it. `tools/work/bases.txt` lists its files and the lint holds it (`docs/work/reviews/base-2026-12-27.md`) |
| Handed faces | The sea and the sky are handed (`Sea.Instance`, `Sky.Instance` 0 times outside their roots). The land is not: `Islands`, `Castaway`, `LooseThings`, `Village` and the boats' `OwnRafts` are found by `.Instance` 217 times from other modules |
| The faces' size | Grown since 10 December: `FarFaces` 5 to 10 members (the ice wall and drifting ice needed the sea), back to 5 since R38 (the ice's own `IceFaces`, 6, and `SkyFaces.MistSee`); `LandFaces`' boat face 8 drawing asks (C176, B237: the boats draw the land's carried things); `Shared` 50 to 55; `SeaFaces`, `MaterialFaces`, `Peers` unchanged |
| The faces' lifecycle | In (R31): the sea's, the sky's, the far view's and the land's faces reset as each play session begins and filled once the game's assemblies load, before any scene; read unfilled, a face whose emptiness would be a wrong world throws naming its filler, one whose emptiness is real answers empty (each module's `CLAUDE.md`, "Faces' rules"); `Play/Tests/FacesLifecycleTests` |
| Two-player tests register themselves | In part (R23): each two-player run registers itself by its flag (`NetSession.RunWhenAsked`); the report's pieces and the debug rows still wait on R03, whose blocker (the two players stopped agreeing) the handoff says is fixed |
| A scene per module | In part: 7 module scenes in `Scenes/Modules/` (the sea and sky alone, an island, the city, its workbench and test ground, the kit's and the boats' workbenches; `ModuleScenes`); no views or frame-rate line by scene yet (R06) |
| Each module's Unity tests in its folder | In (R26): a cut module's Unity tests in its `Tests/` as an Editor-only test assembly of its own (`Boat.<Module>.Tests`), the shared helpers in `Boat.TestKit` (`Editor/TestKit/`); the lint's `modulefolders` rule holds it; what stays in `Editor/Tests/` names the rest of the game or the Editor (`tools/CLAUDE.md`, "Each module's Unity tests in its folder") |
| Rules in the plain-C# core | 63% of the game's C# builds with no Unity (47% without the island maker); thin in the land (12%), the meteor (18%), the player (19%) and the sea (33%) |
| Shared state | 474 static fields that can change (391 on 10 December); 33 files read the command line for a switch themselves |
| Experiments left in the game | Off or settled, but their code is still there: still foam (#1131), the glitter along the wind (#1173), the stream parting (#1152), the fire's unused kinds A, C, D and E (X40), the tone curve's none, neutral and aces (#1113) (review, "The experiments") |

The decision behind this is ADR 0022 (`docs/design/adr/0022-*.md`); the measurements are in `docs/design/studies/modules-2026-11-22.md`.

## The assemblies cut so far (R17, 2026-11-29; R18, 2026-12-02)

Bottom up; each is a row of `tools/work/modules.txt` (`assembly`), held to it by the lint (`tools/work/rules/assemblies.mjs`)
and checked by the game's analyzers (`Boat.Analyzers`, `tools/CLAUDE.md`, "The analyzers"). Each references only the packages its row lists
(`+Unity.*`, R19). The sea, the sky and the far view reach up only through
their faces, which one file of the game fills (`Play/SeaFacesFilled.cs`, as the city's `City/Game/CityFacesFilled.cs`); the land through its
own, `Boats/LandFacesFilled.cs` (R20).
Since R24 nothing of ours is left in `Assembly-CSharp` or `Assembly-CSharp-Editor`: the Editor's own code is `Boat.Editor` and its tests `Boat.Tests`, the last two rows.

**The loose things and the start stay in the land** (#155, 2026-12-23). They were to be modules of their own because their files
held 46 of the land's forbidden reaches into the boats. Those are gone: since the land became an assembly it reaches the boats only
through its face (`LandFaces`), and `tools/work/modules-known.txt` holds no land>boats line. What is left is the other way round:
the loose things and the start use nineteen and ten of the land's own classes (its islands, flax, torches, village, washing up), and fourteen of the
land's files use them, so a cut would need new faces both ways through one system, for some 3,200 lines, and no builder would touch
less for it.

| Assembly | Folder | What it holds | References | Cut by |
|---|---|---|---|---|
| `Boat.World` | `Scripts/World/` | the world's size and wrap, the seeded hash, the clock, the cost lines, work that may wait, the player's settings and the game's folders, the command line and its lists; nothing else (fenced, `tools/work/bases.txt`) | none | T111, R17, emptied in #1788 |
| `Boat.Faces` | `Scripts/Faces/` | the faces that let two modules speak: who is here and who is shared (`Crews`, `Shared`, `Peers`), the hull's water, sounds by name, the texts a save keeps, the menu's rows; keeps only what is handed in (fenced) | World | #1788 |
| `Boat.Doors` | `Scripts/Doors/` | a city's and a town's doors as friends tell each other of them, kept while nobody holds that city's doors here and forgotten in another world; out of the faces, which were full | World, Faces | brief 603 |
| `Boat.Climate` | `Scripts/Climate/` | the warmth, the slow sun, the wind belts, the great storm's shape, ice and its melting | World | #1788 |
| `Boat.Fire` | `Scripts/Fire/` | a fire's colour, flames, looks and beginning | World | #1788 |
| `Boat.Light` | `Scripts/Light/` | lamps, rooms, great caps, light through leaves and from a low sun, the ground's shade, with their shader includes | World | #1788 |
| `Boat.Leaves` | `Scripts/Leaves/` | leaves with a drawn edge, the drifts plants stand in | World | #1788 |
| `Boat.Chances` | `Scripts/Chances/` | the chance moments, the freak wave | World | #1788 |
| `Boat.Frame` | `Scripts/Frame/` | what one frame may do and draws: the drawing distances, dropped shades, work in steps | World | #1788 |
| `Boat.Games` | `Scripts/Games/` | the games played with friends | World | R17 |
| `Boat.Goals` | `Scripts/Goals/` | deeds, asks, the board, coins, stalls, hirelings | World | R17 |
| `Boat.Patches` | `Scripts/Patches/` | wet, heat and fire in small squares | World | R17 |
| `Boat.Materials` | `Scripts/Materials/` | the material library: every substance once as a swatch, its kinds, wood's forms and the variants as layers, the building kit's looks (`KitPalette`, from the land), the paintings (`Paint`, `PlankStrips`, from the look); its Unity half (M02): the kit's materials made once (`MaterialLibrary`, its scene part `MaterialLibraryPart`), handed out through its face (`MaterialFaces`, `IMaterials`), and the kit's shaders (`Kit.shader`, `KitPatches.hlsl`, from the land); its lint rule `tools/work/rules/materials.mjs` with its known list; a leaf, referenced only by the assemblies that name a library type (the lint's `reference` rule, `tools/work/rules/references.mjs`) | nothing (World by its row) | M01, M02 (rounds 1 and 2 of `docs/design/studies/materials/`) |
| `Boat.Paths` | `Scripts/Paths/` | the path kit: every worn path made from its line, width, wear, ground and seed | World | C172 |
| `Boat.Save` | `Scripts/Save/` | the save as plain values, its stores, the loose things' and the flax's records | World | R17 (3 files in; `FlaxPull` sent by the network wrapped, no longer marked) |
| `Boat.LandPlan` | `Scripts/LandPlan/` | the islands' plan: where the islands, their paths, rocks, trees and plants are, the ground's layers, the palms as numbers, where the ground is sand or grass (`LandLook`), the weather's drift (`WeatherSteering`), the home lane | World, Paths | R18 (10 files in: 8 from `Sea/`, `GroundLayers` and `PalmPlan` from `Look/`; `LandLook` out of `FootprintBook.cs`, `WeatherCells.Steering`'s sum as `WeatherSteering`) |
| `Boat.ValleyChem` | `Scripts/ValleyChem/` | the valley isle as a chemistry world: its cells, chunks woken near the players, its burning and wet cells drawn | World, LandPlan, the chemistry's `Chemistry` and `Chem.Land` | I26a |
| `Boat.Talk` | `Scripts/Talk/` | people who speak, their days | World, Goals | R17 |
| `Boat.IslandMaker` | `Scripts/IslandMaker/` | the island maker | World, Paths, Materials (M04: the cities' looks), CityKindFaces, Kit | T111 |
| `Boat.CityKindFaces` | `Scripts/CityKinds/Faces/` | a city kind's words: the record naming its seven parts by id (`CityKind`); since C103 a kit's face (`IKit`, plain numbers and names) and `BuildingRole`; since C104 `CityZone` and the kit's needs as the one list of a city's buildings | World | C102, C103 (used by the island maker and the city) |
| `Boat.Kit` | `Scripts/Kit/` | the building kit: a building's recipe of parts in looks and its mesh data (`KitPart`, `KitRecipe`, `KitMesh`), plain; the parts the boats, the wreck and the carried things are drawn from (`BuiltParts`, `PartsMesh`, `WreckParts`, `CarriedParts`, R41) | World, Materials, CityKindFaces | C164 |
| `Boat.KitDrawn` | `Scripts/Kit/Drawn/` | the kit drawn by distance (`KitDrawn`, `KitLevels`); built parts drawn under a transform (`PartsDrawn`, R41) | World, Materials, Kit | C164 |
| `Boat.CityKinds` | `Scripts/CityKinds/` | the catalog of city kinds: the nine records and the joins to where each part lives; the one place a city's id is written beside its own kit (the lint's city id rule) | World, CityKindFaces, IslandMaker, Talk, Goals | C102 |
| `Boat.Chart` | `Scripts/Chart/` | the crew's chart | World, LandPlan, Goals | R18 |
| `Boat.Asks` | `Scripts/Asks/` | home's asks in play: the board, the crew's coins, the stall, the tokens, the chart's deeds, their text | World, LandPlan, Goals, Chart, Kit, Materials | #1554, #1561, #1562, #228 |
| `Boat.Air` | `Scripts/Air/` | the air's sums: the air between, the far haze's ring, the atmosphere's tables, the clouds' shadows as the shaders read them | World (R40: no longer LandPlan) | R19 (6 files from `Sea/`) |
| `Boat.Far` | `Scripts/Far/` | the far view: the world's shape and bend, the far islands' shapes, the air written each frame; its faces (`FarFaces`: the islands' seed and which are shown near, filled by the game; the water over the eye, handed in by the sea; `IslandsSeen`, the islands' plan in the far view's words, filled by `Play/PlanFacesFilled`, R40) | World, Air | R19 (10 files from `Sea/`; `PalmGroves` moved down to the islands' plan) |
| `Boat.Sky` | `Scripts/Sky/` | the weather, the storms, the pace, the sky, the clouds, the fog, lightning; its face (`SkyFaces`: the sea's level, filled by the game; `Plan`, the weather's drift and the calm lane's ends, R40); the far swell's sums (`Swells`, out of `SeaWaves`) | World, Air, Far; URP and the render pipelines' core | R19 (31 files from `Sea/`; `PaceSettings` sent by the network wrapped, no longer marked) |
| `Boat.Sea` | `Scripts/Sea/` | the waves, the surface, surf, foam, the wake, spray, under the water, whirlpools; its faces (`SeaFaces`: the hulls, the crew who swim, the islands' seed and surf beds, filled by the game; the islands through the far view's `IslandsSeen`, R40) | World, Air, Far, Sky; Burst, Collections, Mathematics | R19 (the land's four files and the sea's sound out of `Sea/`, its scene parts to `Editor/Parts/` and `Land/Editor/`) |
| `Boat.Ice` | `Scripts/Ice/` | the ice wall in the north, its mist, the drifting ice, the calvings, the brash at its foot and the ice broken (W03 to W07): near things solid to a hull, above the sea; its faces (`IceFaces`: the weather's clock, the sea's height and surface, the ring waves' added water, filled by the game) | World, Far | R38 (8 files and 8 shaders from `Far/`) |
| `Boat.Look` | `Scripts/Look/` | shapes and textures from numbers: palms, grass, plants, the forest's trees, the reef, birds' and fish's shapes and their kinds (`BirdKind`, `FishKind`), the planks' strips (`PlankStrips`) | World, Materials, LandPlan, Sky | R20 (the robot's body to `Play/`; `BirdKind`, `FishKind` from `Life/`) |
| `Boat.BoatPlan` | `Scripts/BoatPlan/` | the boats' plain plans: the design, the hull's shape and sums (`HullPlan`, `HullShape`, `HullWater`, `Fin`, `BoatWeight`), the ship's plan, the lashings, the own rafts' places, the grips, the sail's cloth, the boat's network face (`ISharedBoat`); the hull asks the water contract in World, not the sea (R29) | World, LandPlan | R20 (13 files from `Boats/`, `SailCloth` out of `Sail.cs`; the ship's `Beam` constant is `Breadth`); R29 (Sea dropped) |
| `Boat.Land` | `Scripts/Land/` | the islands raised, the village, the start, loose things, flax, the loom, timber, the canoe's yard, sandcastles, soft sand; its face (`LandFaces`: every boat, each wearing `ILandBoat`, and the dock's bell, filled by the game) | World, Materials, LandPlan, Paths, Air, Far, Sky, Sea, Look, Patches, Save, Games, BoatPlan, Kit, KitDrawn; Input System (`Castaway` reads the keyboard), Collections, Mathematics | R20 (its scene parts to `Editor/Parts/`; `LooseShared`, `HeapShared` sent by the network wrapped, no longer marked) |
| `Boat.Life` | `Scripts/Life/` | birds, fish, the reef | World, LandPlan, Sky, Sea, Look, Land, Patches | R20 (`Fish` finds the swimmer by the crew's face, `Crews.Here`) |
| `Boat.Boats` | `Scripts/Boats/` | the boats in play: `Boat`, the hull, sail, oars, rudder, anchor, bilge, lashing, the own rafts, the ship's parts, walk, climb and look; its scene parts in `Editor/` (`Boat.Parts`) | World, Materials, LandPlan, Save, Sky, Air, Far, Sea, Look, Land, Patches, BoatPlan, Kit, KitDrawn | R21 (its shaders to `Shaders/`, its and the ship's core tests to `core/Tests.Boats/`, `core/Tests.Ship/`) |
| `Boat.MadeIslands` | `Scripts/MadeIslands/` | the island maker's islands handed to the plan, their growth, the nearest great city (handed to `HomeLane` by `HomeLaneFilled` as the game loads, R35) | World, LandPlan, Paths, IslandMaker | R18 |
| `Boat.Legend` | `Scripts/Legend/` | the three creatures of legend that are met: the giant bird's shadow, the one island's dinosaurs, the unicorn's tracks, as plain sums | World, Sky, IslandMaker | K43 to K45 (new) |
| `Boat.CityLook` | `Scripts/City/Look/` | the city's look | World, CityKindFaces, IslandMaker, Kit, KitDrawn | T111; Materials M03; the kit C164 |
| `Boat.CityFaces` | `Scripts/City/Faces/` | the city's faces on the game | World, IslandMaker | T114 |
| `Boat.CityScene` | `Scripts/City/Scene/` | the city's own scene | World, Materials, CityKindFaces, IslandMaker, CityLook, CityFaces, Kit, KitDrawn | T114; Materials M03 |
| `Boat.City` | `Scripts/City/Game/` | the city's game side: the cities in the world, the city's boats, doors and rooms shown, lit windows, the views' places (`CityViews`), the faces filled | World, Materials, CityKindFaces, CityKinds, LandPlan, Paths, Save, Sky, Air, Far, Sea, Look, Land, IslandMaker, Boats, Talk, Goals, BoatPlan, CityLook, CityFaces, CityScene, MadeIslands, Kit, KitDrawn | R21 (`CityViews` moved in; its shaders to `Shaders/`; its scene parts in `City/Editor/`, `Boat.Parts`) |
| `Boat.Player` | `Scripts/Play/` | the sailor, the hands, the feet, the view, the helm, the hurry and passing time, the rest, the robot's body, the chart in the hand; its face for another machine's player (`IMate`) | World, Materials, LandPlan, Save, Sky, Air, Far, Sea, Look, Land, Life, Boats, Patches, Chart, BoatPlan; Input System, the render pipelines' core | R22 (the measurers out to `Scripts/Measure/`, the menu's files to `Scripts/Menu/`; `ChartSheet.shader` to `Shaders/`; the helm's part to the Editor's `Editor/HelmPart.cs`; the session through `Peers` (World), the crew mates through `IMate` in `Crews.Shared`, the menu's flag `MenuRows.Open`) |
| `Boat.Sound` | `Scripts/Sound/` | every sound: the voices, the sea's, the deeds', the world's, under water | World, LandPlan, Sky, Air, Far, Sea, Look, Land, Life, Boats, Player, Patches, BoatPlan; Mathematics | R22 (the ears' meter to `Scripts/Measure/`, putting itself on the listener by `SeaSound.EarFound`) |
| `Boat.Menu` | `Scripts/Menu/` | the menu, the Debug page, the debug panel, the marks, the settings applied | World, LandPlan, Save, Sky, Air, Far, Sea, Look, Land, Life, Boats, Player, Sound, Patches, Chart, IslandMaker, City, CityScene, BoatPlan; Input System, URP | R22 (the session's face `Peers.Session`, filled by `NetSession`; the frame meter's row through `MenuRows.Advanced`) |
| `Boat.People` | `Scripts/People/` | what makes a person's body alive: mouth, eyes, looks, moves, what a body says by itself, people from numbers | World | #149 |
| `Boat.Strike` | `Scripts/Strike/` | a cast's strike as plain sums: where a meteor lands, its ring wave, a bolt, a rogue wave | none | R23 (a leaf, for another game to take with the chemistry's piece) |
| `Boat.Meteor` | `Scripts/Meteor/` | the charms cast in play: the meteor, the rogue wave, the bolt, the iceberg, the charm shelves, the holes they tear | World, Materials, LandPlan, Save, Sky, Air, Far, Sea, Look, Land, Boats, Patches, BoatPlan, Strike; Input System, the render pipelines' core | R23 (above the boats it holes, below the network that sends a cast; `MeteorDev` into `Boat.Parts` by `.asmref`) |
| `Boat.Net` | `Scripts/Net/` | the session, the networked world, sailor and boat, the voices | World, LandPlan, Save, Sky, Air, Far, Sea, Look, Land, Life, Boats, Patches, Chart, BoatPlan, Meteor, Player, Sound, Menu; Netcode, Transport, the Services, Vivox, Collections, Input System | R23 (sealed: only the runs, the measurers, the Editor and its tests name it; the map turned, the network uses the menu; the runs registered by flag; the film to `FrameMeter`, the gust test to the runs; `VoiceMeter` stays, it makes the voice louder; its scene parts to the Editor's `Editor/`) |
| `Boat.Measure` | `Scripts/Measure/` | the measurers: the probe, the scripted run, the bench and frame meter, the views, the survey, the ship's check, the city's measurers | every game assembly; Input System, Collections, the render pipelines' core | R23 (the city's 7 in from `Scripts/City/`, `LooseManyTest` from `Scripts/Net/`; the city's sealed parts allowed to it) |
| `Boat.NetRuns` | `Scripts/Net/Runs/` | the two- and three-player runs, the quit by the menu, the city's doors film | every game assembly, Net, Measure; Netcode, Input System, Collections, the render pipelines' core | R23 (41 in) |
| `Boat.Editor` | `Editor/` | Editor only: the scene's builder, the network's and the helm's scene parts, the module scenes' stand, the boat workbench's window, the Windows build, the sound's checks, the materials kept | the game's assemblies but the material library, the paths, the kit, the city kinds, the valley's chemistry and the two-player runs; Parts; Netcode, URP and the render pipelines' core | R24 (no module to lift out: its parts and checks stay in `Editor/`) |
| `Boat.Tests` | `Editor/Tests/` | Editor only: the tests that name the Editor's own code (`ScenePartTests`, `MaterialColorKeptTests`, `TestGroundSceneTests`) | Editor, Parts, CityScene, IslandMaker; the test runner | R24 (`tools/check/tests.cs` takes it) |

**What a change compiles (R17, the PC, the Editor's `Tundra build success` line, three each, a one-line change that leaves
the assembly's public face as it was):** a change in a game (`Games/Morris.cs`) 2.9 to 3.2 s before the cut, 2.55 to 2.76 s
after; in the save (`Save/SaveGame.cs`) 2.95 to 3.04 s, 2.50 to 2.65 s; in the player (`Play/Footing.cs`, still the game's
assembly) 2.74 to 3.14 s, 2.39 to 2.69 s. The domain reload after any of them is 6.3 to 6.9 s either way, so a change
costs about 9 s in the Editor before and after; the gain is the compiler holding the map, not the wait.
**R18 (the same line, a change and its undo):** in the chart (`Chart/ChartSpan.cs`) 3.41 s before the cut, 2.29 and 1.96 s
after; in the islands' plan (`LandPlan/HillPath.cs`) 2.09 and 1.94 s after; in the player 2.84 to 3.29 s before, 2.50 to 2.61 s
after.
**R19 (the same line, a change and its undo):** in the sky (`Sky/Sky.cs`) 4.96 and 3.14 s before the cut, 2.06 and 1.74 s after;
in the sea (`Sea/Spray.cs`) 2.54 and 2.56 s before, 1.65 and 1.88 s after; in the air (`Air/Atmosphere.cs`) 1.54 and 1.46 s after; in
the far view (`Far/Reach.cs`) 1.61 and 1.73 s after; in the player 2.54 and 2.63 s before, 2.22 and 2.44 s after.
**R20 (the same line, a change and its undo):** in the land (`Land/Village.cs`) 2.55 s before the cut, 1.41 and 1.50 s after; in
the look (`Look/Paint.cs`) 2.10 and 2.05 s before, 1.50 and 1.36 s after; in life (`Life/Fish.cs`) 2.16 and 2.09 s before, 1.43 and
1.36 s after; in the boats' plain plans (`BoatPlan/HullPlan.cs`) 1.34 and 1.86 s after; in the player 2.12 and 2.16 s before, 1.67
and 2.02 s after.

**R21 (the same line, a change and its undo):** in the boats (`Boats/Oars.cs`) 1.62 s before the cut (13.9 s the first, a cold
start), 1.35 and 1.43 s after; in the city's game side (`City/Game/CityBoats.cs`) 1.73 and 1.86 s before, 1.25 and 1.37 s after;
in the player 1.73 and 1.67 s before, 1.52 and 1.43 s after.

**R22 (the same line, a change and its undo):** in the player (`Play/Footing.cs`) 3.44 and 1.94 s before the cut, 1.25 and 1.32 s
after (a restore Unity found unchanged took 0.36 to 0.44 s); in the sound (`Sound/Muffle.cs`) 1.31 and 1.39 s before, 0.96 and
0.91 s after; in the menu (`Menu/PauseMenu.cs`) 1.35 and 1.45 s before, 0.97 and 0.93 s after.

**R23 (the same line, a change and its undo):** in the network (`Net/NetSession.cs`) 1.26, 1.22 and 1.28 s before the cut (in the
game's assembly), 1.22, 1.00, 1.01 and 1.35 s after; in the measurers (`Measure/Probe.cs`) 1.33 and 1.35 s after; in the player
(`Play/Sailor.cs`) 2.21, 1.74 and 2.19 s before, 1.94, 2.01, 1.74 and 1.90 s after (a change there recompiles the sound, the menu,
the network, the measurers and the runs above it).

**R24 (the same line, a change alone; Unity rebuilt nothing on an undo to bytes it had already compiled):** in the Editor's own
code (`Editor/HelmPart.cs`) 1.16 and 0.60 s before the cut (`Assembly-CSharp-Editor`), 1.12 and 0.59 s after (`Boat.Editor`); in its
tests (`Editor/Tests/ScenePartTests.cs`) 0.57 s before, 0.74 s after; in the player (`Play/Helm.cs`) 1.29 and 1.24 s before, 1.10,
1.10 and 1.02 s after. Both Editor assemblies were already leaves nothing stands on, so the times stay the same; what the
round bought is the map held by the compiler for the Editor too, and a code change in a release replacing one assembly
(the updates' stand-in: a change to the player's 0.17 MB `Boat.Player.dll` gives a 0.28 MB delta, 0.4% of the full
package, where the whole 1.7 MB `Assembly-CSharp.dll` gave 0.84 MB, 1.2%).

## Cutting a module into an assembly of its own (T111, T114: how the city was cut; the next follows it)

1. **Find what it stands on.** List every type its files name outside the module (the scan: `node tools/work/modules.mjs
   --reaches <module>`, or the core's own: `tools/lib/picked.mjs`'s `survey`). What is plain and depends on nothing
   (the city's `World`, `Seeded`, `GameClock`, `Cost`, `Every`) moves down into `Scripts/World/` (`Boat.World`); what is
   the module's own and plain goes in its folder.
2. **Bottom up.** An assembly is a folder with an `.asmdef`; it can use only other assemblies, never the game's
   (`Assembly-CSharp`). Cut the lowest first (`Boat.World`, then `Boat.IslandMaker`), each compiling on its own, then the
   module. A file in the folder that faces the game (the island maker's `MadeIslands`, `Growth`, `NearestCity`) moves out
   to a folder beside it, staying the module's in `tools/work/modules.txt`.
3. **A face for each thing the module needs from the game.** A face is a small interface in an assembly the module
   uses (the city's in `Scripts/City/Faces/`, `Boat.CityFaces`), with a static holder (`CityFaces.Sea`, `.Islands`,
   `.Crew`, `.Boats`) the module reads and nothing more: the sea's level, not the `Sea`. The game fills it before the
   first scene loads (`[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]` in a file of the module's own in the game's
   assembly: `City/Game/CityFacesFilled`), and that file is the only place the two meet. Code the module does for the
   game (the city's boats) moves out to the game's side (`City/Game/CityBoats`) rather than becoming a face of its own.
4. **What the game asks of the module** goes through a registered part: a scene part (the builders, `Editor/`) or a
   list in the world the game reads (`MenuRows.Debug`, the city's Debug row), never the game naming the module.
5. **Seal it.** Its row in `tools/work/modules.txt` (`assembly`, R17) holds its `.asmdef` (references, `Boat.Analyzers`, its
   files in its folder); for a module the game may not name, a row in `tools/work/rules/assemblies.mjs` (`Sealed`): the
   assembly, its folder and who may name it; the lint fails anything else that names its types. Show it failing once.
6. **Say what a change runs.** `picked.mjs` (`CityLook` for the city) and how-we-work: a change only inside the module runs
   its own test project, the lint and its own pictures.
7. **Check it once**, since files move: the game builds, the Editor's tests, the quick scripted run's number, the
   module's own walk or pictures, and two players if the module is in the network's scenes; then Unity's compile after a
   change in it, before and after (the Editor's log: `Tundra build success (n seconds)`).

