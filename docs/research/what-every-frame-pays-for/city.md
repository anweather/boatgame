<!-- Read from the code and partly timed on 2026-12-24 at fb87bb846, before the mends in README.md: lines are as they were then. -->
# Audit: what City/ pays for every frame that it need not

Read-only, tree at fb87bb846. Paths are under `unity/Assets/Boat/Scripts/`; `G/` = `City/Game/`, `S/` = `City/Scene/`.

**How sure each number is**
- **[measured]**: run here in .NET 8 (optimised, 4 shared cloud cores, median of 100 to 2,000 steps) on the game's own files, in a copy of the repo:
  (a bench not kept) (`dotnet bin/Release/net8.0/aud.dll home|aboard|city|new`). Nothing in the real clone was changed.
- **[read]**: the call chain and counts were read in the code, the time is a guess.
- **[Unity only]**: needs the Editor or a build to time.
- The player is Mono (`WindowsBuild.cs:40`, incremental GC on). Mono was NOT measured. "Mono" figures below are .NET x 3 to 5, a guess.
- There is no FixedUpdate in City/. The home village has 24 people, not 40 (`HomeCast`), at most 10 near bodies; the 40 are the rows of people to pick from.

## A. Every Update / LateUpdate / OnGUI

us = guess at microseconds a frame on Mono, averaged unless "a step" is said. Cost.Of itself: a dictionary look-up, about 0.2 us each.

| Method | Calls | How often really | Over how many | Asked again though unchanged | Allocates | us (Mono) | Dearest when |
|---|---|---|---|---|---|---|---|
| `G/VillagePeople.cs:432` Update (home; also run by the 5 subclasses below) | Day, Hour, HandOver (1 ms share), sings, Storms (20 s, worker), **Everybody**:516, talk.Step | every frame, **no distance gate**: runs whole with the player km away; off only while `Elsewhere` | 24 people; at most 10 `LiveBody` (11 m), baked to 45 m, plain to 150 m | clock acts of all 24 when nobody is within 150 m; whole skeleton solved 8 to 12 times a body (B1); stools drawn at any distance | `CrowdCost.Levels` 2 lists + array + closure 0.7 KB; `Looks` list 1 to 2 KB; closures (`Says`, talk) | far: 100 to 200. 10 near: 2,000 to 3,500 [CPU part measured: 20 + 350 to 700 .NET] + native writes (C) | dinner or evening at the fire, among ten people |
| - `NearPeople` (`G/NearPeople.cs`) | same + boats 1 s (`FindObjectsByType<Boat>`), `Tells` 1 s | while the near isle is raised | 12 | as above | as above | 60 far, as above near | in the village |
| - `HomesPeople` (`G/HomesPeople.cs`) | same + `Hears` 1 s | per place within 650 m (let go at 900) | 1 to 3 places [read] | as above, to 900 m though nothing is drawn past 150 | as above | 50 a place far | in a hamlet |
| - `SingersShown` | same + Settles, Sound, Speak, Bundles | always, from the start of the game, anywhere | 5 | `Settles` builds a sorted list and a joined string each frame only to compare (`G/SingersAlive.cs:66`); `InOrder` again a person in `Carried`:84 | lists, 2 strings, closures, about 1 KB | 20 to 40 | singers near |
| - `AboardShown` | same + `Before`:84: `alive.Local` for all, MakeRoom, Sound, Hear | once `Told.begun`, to the end of the game | 24 + guests, 6 near bodies | **each person worked out twice a frame** (Local :100, then Now :112); paths joined anew | 7 to 12.6 KB [measured] | 60 to 180 [measured 19 to 36 .NET] | boarding |
| - `NewHomePeople` | same + **Also**:84 `Lies` x24, `RollLies` x4; Stamp text 0.1 s | while the Evening Door isle is raised and somebody landed | 24 | **the whole rising of the village simulated up to 24 times a frame at one moment (B2)** | **about 100 KB a frame [measured]** | **800 to 6,000** [measured 170 to 1,330 .NET] | weeks after the landing, many loads |
| `G/NearVillageShown.cs:120` | LaySolids, Fire, RaftAt, Lines (worker), `TownSeen.Look`, Make (share) | every frame while the isle is raised, even hidden | cells + wide + homes, all levels | `TownSeen.Look` with the same eye | `new[]{flames,licks}` | 10 to 25 | near, at night |
| `G/SmallPlaceShown.cs:123` | LaySolids, Fire, TownSeen.Look, Make | every frame, returns if hidden (after Fire) | every place of raised isles + trails | same | same array | 5 to 15 a place | several places |
| `G/SmallPlaceSmokes.cs:74` | HourAt, Emit; Lean 5 s | every frame an isle within 4.4 km | 1 an isle | hour | curves each 5 s | 2 an isle | many isles |
| `G/HomeVillageLamps.cs:70` LateUpdate | lit(), Nearest, 6 lights | every frame, day too | home, near isle, new home, 3 a small place | by day still writes 6 `enabled` | 0 | 2 to 6 each | night |
| `G/HomeVillageWeatherShown.cs:85` | State, Moved, Bell, Gong; 0.25 s: Said, Changed | every frame while a day has weather; **no distance gate** (`Near = 400f`:8 is not used) | 45 ids a look, 6 boats | Moved: 6 x (At + 2 `Stood`, `was` never changes), int.Parse of a key | closure; Said 0.5 KB a look | 5; storm 100 to 150 [Moved measured 27 .NET] | storm at home, boats hauled |
| `G/HomeStormHands.cs:33` | `HomeStormGrips.Of` | only while a storm is due | 9 boats | asked wherever the player is, though a grip is within arm's reach | list 0.6 KB | 1; storm 30 to 50 [measured 8.5 .NET] | hauling |
| `G/VillageWetShown.cs:56` | VillageWet on a worker | 2 s, within 260 m | 1 | nothing | closure each 2 s | 1 to 2 | rain (roof picture once) |
| `G/HomesInWorld.cs:86` | Made, ShowAll, Boats 1 s, Look 0.5 s | light every frame | isles within 4.4 km | ShowAll compare | `FindObjectsByType<Boat>` 1 s | 3 to 8 | many isles |
| `G/TrailsInWorld.cs:37` | Made, ShowAll; Look 0.5 s | light | raised isles | - | - | 2 | - |
| `G/NearIsleInWorld.cs:73` | ShowAll; look 0.5 s | light | 1 | - | - | 1 | - |
| `G/NewHomeInPlay.cs:114` | Hears, ShowAll; 0.5 s: Take, VillageRising.At once, Drawn, Yards | 2 a second | all loose things (Take) | - | 5 KB a look | 1 (150 a look) | late game |
| `G/NewHomeShown.cs:55` | making on a worker each 2 s, Near, Fire | every frame | pieces standing | `new NewHomeMade` each 2 s though little changes (worker) | arrays | 5 to 15 | whole village |
| `G/HomeStormInPlay.cs:122` | Reads, `HomeStormShown.At` | every frame once the great storm has begun, for the rest of the game | about 30 sets, colliders of broken houses | all states compared though past the last change | 0 | 5 to 15 | after the storm. `Blows`/`SeaOver` are asked by Play/, not here |
| `G/StormAtHomeInPlay.cs:42` | Nearest front, Low | 2 s | all loose things while a storm is due | - | list | under 1 | storm |
| `G/SlipInPlay.cs:87` | Lay, Look 0.4 s, Tallies, GoesOn, Goes, Folk 0.08 s, Speak | returns at once outside a laid city that builds ships | about 8 figures, 14 to 20 props | launch: `Say` and keys "prop k"+double built each frame:450 | hands list 12 a second; launch 2 to 3 KB a frame | 5 to 10; launch 60 | launch |
| `G/ShipAtCities.cs:42` | Lay, Says; 1 s | light | 1 | - | array while said | 1 | - |
| `G/CitiesInWorld.cs:252` | **DrawnAsItsIsland**:67, 2 material floats, Skyline 0.5 s, look 0.5 s | every frame | all renderers of the city **each time hierarchyCount changes** (B4) | every renderer re-read for one new child | list growth, `ToArray` | 3 quiet; 1,000 to 4,000 while a city is laid [Unity only] | sailing in |
| `S/CityScene.cs:130` | `CityHitches.Frame`:19 via Watch:176, FollowTheView, LetCopiesGo (budget) | every frame in a city | all Cost names | a line of text written each frame and thrown away unless it is the slowest (B10) | 1 to 2 KB | 15 to 40 | always in a city |
| `S/CityPeople.cs:172` | crowd.Seen, Figure, Fades, Place x n, Draw | every frame | most nearest (91 to 120) of 265 to 370 people | five seeded numbers a person; ground under those who stand; QuayLine a person | dictionary churn only | 350 to 600 [Seen 26 to 54 + ground 19 to 45 .NET measured] | noon at the market |
| `S/CityLamps.cs:202` | LightPosts 0.25 s, inn lights | every frame | inn lamps (tens) | intensity of lamps far away | closure 4 a second | 2; night 10 to 20 | night |
| `S/CapFolkShown.cs:106`, `S/TownFolkShown.cs:107` | Step: a stroll each, FolkSolid | every frame, whatever the distance | all walkers of the hour | all moved at any distance | 0 | 2 to 4 a walker (100 to 300) | day. **Only with -cap-town / -town**, not the default game |
| `G/CapTownMakeWay.cs:60` | CapFolkWay.Step | same | walkers + standing | - | 0 | 50 to 150 | same |
| `G/CapTownInWorld.cs:235`, `G/TownInWorld.cs:266` | Cooked, Round, Light 0.12 s, Footing 0.25 s | same | rooms sorted by LINQ each Light | rooms ordered with the eye still | 6 arrays + LINQ 8 a second | 10 to 30 | same |
| `...cs:111`, `:182`, `G/SailToTheDoor.cs:119` OnGUI | returns unless dark | twice a frame | - | having OnGUI at all costs Unity's IMGUI pass | IMGUI's own | 5 to 20 each | -town, -cap-town, `SailToTheDoor` |
| `G/SailToTheDoor.cs:111` | returns | every frame | - | - | 0 | under 1 | - |
| `G/TownHandsInWorld.cs:121` | Bodies, Doors (all leaves turned and `solids.enabled` set each frame:158), Mine | every frame in a -town | all doors, walkers x doors | **every still leaf turned again** | 2 lists | 100 to 400 | only -town |
| `G/CityWindowsShown.cs:276` | Wisp; 0.5 s: every door asked | 2 a second, all in one frame | 215 to 289 doors [measured count] | whether a home is awake changes a few times a day | 0 | 5; 250 to 450 a step [50 to 104 .NET]; plus two colour uploads if one window changed | dusk |
| `G/CityIndoorsShown.cs:240` | Hands (raycast), Swing over all; 0.2 s: Near, rooms.Seen, lit.Light, Lamps | every frame / 5 a second | 215 to 289 doorways, rooms within 40 m | B7 | GetComponentsInChildren a piece seen, list | 30 to 50; a step 400 to 1,000 | inside, among houses |
| `G/CityTells.cs:23` | Written; 0.5 s: crowd.Seen an ear | light | - | - | - | 1 | - |
| `G/SongInPlay.cs:50` | Decide 0.2 s: Seen, AtTheQuay | 5 a second | crew x 5 mouths | - | iterators, RuiningStorm check | 2 to 5 | quay |
| `G/AboardInPlay.cs:98` | Ways:163, Decide 0.2 s, Weigh, Rope | every frame | - | `ToTheGangway` built each frame while the plank is down; `Weigh` clears and refills passengers each frame; **`Landing`:264 (B6)** | list + array + LINQ-like loads, about 1 KB | 5 to 10; B6 a step 1,500 to 8,000 | still inside the Evening Door, no beach in reach |
| `G/WaterCallsShown.cs:36` | Look 0.25 s, Draw | returns when alone | crew x boats | - | small | 0 alone, 5 | a mate in the water |
| `G/CrewBookInPlay.cs:46` | 0.5 s | light | - | the whole book written as text each 2 s together, to compare | text | under 1 | together |

**Not an Update in City/, but City/'s code called by another module:** `Sound/LivingSound.cs:52` -> `G/LivingCity.cs` (B3). It is the dearest single step found.

## B. The ten worst, dearest first

### B1. The near bodies: a skeleton of 53 bones solved whole again and again
- **Chain:** `VillagePeople.Update`:432 -> `Everybody`:556 -> `VillagerShown.Step` (`G/VillagerShown.cs:87`) -> `LiveBody.Step` (`People/LiveBody.cs:76`) -> `PersonActing.Lay` (`People/PersonActing.cs:44`) -> `PersonPose.Limb`:90 / `Arm`:108 -> `Solve`:20.
- **Depends on:** the act, its second, the seat, the frame of the body. `Limb` changes three bones, but `Solve` walks all 53 (30 are fingers), 8 to 12 times a pose.
- **[measured]** Solve 4 us; one pose 13 to 61 us; one body 53 to 110 us; ten bodies 0.35 to 0.7 ms a frame .NET, so about 2 to 3 ms Mono, plus the writes in C.
- **Mend, same answers:** after `Limb`, solve only the bones below its upper one, and the whole if a `Turn` came since. **Tried in the copy: bit-for-bit the same over 24,192 poses (every body, every act, 12 moments), 21 to 30 % off.** Next: skip the bones' writes for a body no camera sees (its mouth's place must still be kept); `Face` samples the same move again (3 us).
- **In core:** yes (`GameModules.props`, module people; `core/Tests.People`). `VillagerShown` is not.
- **Sure:** that it is dear, yes. That it is waste: partly, most of it is real work.

### B2. The new village's rising worked out 24 times a frame, and more each day
- **Chain:** `VillagePeople.Everybody`:581 `Also` -> `NewHomePeople.Also` (`G/NewHomePeople.cs:84`) -> `NewHomeAlive.Lies` (`G/NewHomeAlive.cs:109`) -> `VillageRising.At(world, deeds, null, places).Housed(hut)`. `At` (`IslandMaker/City/NewVillage/VillageRising.cs:138`) builds all things, sorts huts, and replays the building from the first landing to now.
- **Depends on:** deeds and the clock only: one answer for all 24, and "housed" never goes back.
- **[measured, the real landfall on the Evening Door]** 0.17 to 0.27 ms and **92 to 100 KB of garbage a frame** in the first five days; made-up deeds: day 8 with 16 loads 0.72 ms, day 25 with 50 loads 1.33 ms, 136 KB. Mono 1 to 6 ms, and 6 MB a second for the collector.
- Also: `NewHomeAlive.Guest`:83 asks `At(4f)` twice a singer a frame; `Flames`.
- **Mend:** keep the last rising by its `world` in `NewHomeAlive` (one a frame, not 24); better, keep "housed" once true, and ask nothing for that person again (the alive is made anew when the deeds change). `At(4f)`: keep once, it is fixed for the day.
- **In core:** yes, both files (`GameModules.props`; `NewHomeAlive` in `World.csproj`). Test: `NewHomeRisesTests`, same `Lies` before and after.
- **Sure:** yes. The nearest twin of BoatOnSand. Only once the village has been brought ashore and its isle is raised.

### B3. The city's voices ask the exact ground under everybody, ten times a second
- **Chain:** `Sound/LivingSound.cs:52` (each `Looks` 0.1 s, :67 and :81) -> `LivingHeard.Between` -> `LivingCity.Near` (`G/LivingCity.cs:70`) -> `Soul`:88 -> `Up`:66 -> `ground`, given in `G/CityPeopleFace.cs:57` as `IslandShape.Height`; again in `Speakers`:149.
- That is the island worked out from its recipe (works, 51 to 55 ways, beds, gorges), **not** the made tiles the feet stand on (`MadeGround.Shape`, which `CityPeople.FootAt` uses).
- **Depends on:** the place only; those who stand, sit or work do not move, and those indoors never do.
- **[measured]** one height 2.6 us (chalk) to 25 to 45 us (bone); tiles 0.15 to 0.45 us. One step: bone 9 h 0.6 ms, **bone 18.5 h 1.8 ms**, chalk 0.45 to 0.6 ms; with a ground that costs nothing 0.05 to 0.1 ms. So 80 to 97 % is the ground. Mono: a hitch of 2 to 9 ms every sixth frame.
- Dear only with people within 90 m of the ear (the souls asked for); farther off the step runs but finds nobody.
- **Mend:** exactly the same: keep the height by person while their place is the same (standing and indoors), which leaves the walkers. Better: hand it the plan's own `Height` (tiles), a few centimetres different and only the height of a sound; say so in the test.
- **In core:** `LivingCity` and `LivingHeard` yes; `CityPeopleFace` and `LivingSound` no.
- **Sure:** yes.

### B4. All of a city's renderers gone through again whenever one child is added
- **Chain:** `CitiesInWorld.Update`:255 -> `DrawnAsItsIsland`:67: `hierarchyCount != drawnCount` -> `GetComponentsInChildren<Renderer>(true)`, then `forceRenderingOff` read or set on each, then `NearestFirst`:98 (bounds of each, sort, `ToArray`).
- **Depends on:** only the new renderers and whether the island is shown. While laying (`CityJobs.MakeSome`, some objects every frame for hundreds of frames) it is quadratic; then `CityIndoorsShown.Start`:114 (12 doorways a frame, 215 to 289 doorways + rooms, some 30 to 45 frames); then each time the slip's tallies, bench or figures change, or a room's flame is first made.
- **[Unity only]** guess 1 to 4 ms a frame while a city is laid, one hitch each later change. Not timed; the renderers were not counted (218 to 292 plots).
- **Mend:** while `Laid.Laid` is false and it is not drawn, hide the city's root by one switch, or keep a list: `KitDrawn` hands each new renderer to it; or look at only the new children of the root.
- **In core:** no.
- **Sure:** the chain yes; the cost no. Time it first: `CitiesInWorld.Update` in a sail-in.

### B5. A crowd of 120 worked out whole each frame in a city
- **Chain:** `CityPeople.Update`:172 -> `CityPeopleFace.Seen`:131 -> `CityCrowd.Seen` (`Talk/CityCrowd.cs:1176`) -> `Figure`; `Place`:254 -> `FootAt`:321 -> `GroundLocal` -> four locks and look-ups of `MadeGround`; `Draw`:365.
- **[measured]** Seen 26 to 54 us, ground 19 to 45 us .NET. Mono 0.35 to 0.6 ms with the matrices and dictionaries [guess].
- **Depends on:** for those who stand: nothing but a slow sway. `Figure` asks 5 seeded numbers and every bench again.
- **Mend:** keep tall, broad, phase, skin, cloth by person; keep the foot's height while `at` is the same.
- **In core:** `CityCrowd`, `MadeGround` yes; the two faces no. **Sure:** yes, but modest.

### B6. Looking for a beach that is not there, five times a second
- **Chain:** `AboardInPlay.Decide`:194 (0.2 s) -> `Landing`:264 -> `AshoreWay.Find` (`G/AshoreWay.cs:10`): 32 ways x 85 m, **2,720 heights** when none is found -> `Islands.HeightAt` (goes over the raised islands).
- **When:** the ship lies still inside the Evening Door with the village aboard, and no beach within 90 m, for as long as she lies there. If found, it is kept and not asked again.
- **[measured]** the Door's own ground: 0.39 ms when found, 1.7 ms when not, .NET; Mono 5 to 8 ms, five times a second; `HeightAt`'s own search not counted.
- **Mend:** remember where she lay when nothing was found; ask again once she has moved a metre or turned a few degrees.
- **In core:** `AshoreWay` yes, `AboardInPlay` no. **Sure:** yes, in a rare state.

### B7. The rooms and doors of a city, all in one frame, five times a second
- **Chain:** `CityIndoorsShown.Near`:275 -> `rooms.Seen` (`G/CityRoomsFurnished.cs:117`) -> `OpenAt`:221 -> `CityIndoors.DoorwayOf` (`G/CityIndoors.cs:207`): **all 215 to 289 doorways gone through for each threshold of each room within 40 m**, again in `CityRoomsLit.Light`:50; and `drawn.GetComponentsInChildren<MeshFilter>(true)` + `GetIndexCount` for every piece seen (:142), only to count triangles for a measurer.
- **Depends on:** the kit and the threshold, fixed when the city is laid; the triangles fixed too.
- **[read]** 5,000 to 20,000 steps and an array a piece: guess 0.4 to 1 ms a step on Mono.
- **Mend:** keep the doorway of each threshold, and each piece's triangles, when furnished. Same answers.
- **In core:** `CityIndoors` yes (`World.csproj`); the shown halves no. **Sure:** the waste yes, the time a guess.

### B8. Everybody aboard, worked out twice a frame
- **Chain:** `AboardShown.Before`:98 (`alive.Local` for all) and `Stands`:112 (`alive.Now` for all) -> `AboardAlive.Boards`:220, `Joined`, `DeckWays.Length`, `Rests(new[]...)`.
- **[measured]** beach 19 us, 7.7 KB; boarding 36 us (p95 59), 12.6 KB; at sea 30 us, 6.9 KB. Mono 60 to 250 us and 0.4 to 0.75 MB a second of garbage.
- **Mend:** keep `Local`'s answers and make `Now` from them (check `MakeRoom`, which stands between the two and moves people: that is why it is asked twice, so keep what comes before the room is made); keep each person's joined way until the gangway moves; the acts' arrays static.
- **In core:** yes, `AboardAlive`. **Sure:** yes, small.

### B9. Villages lived in full where nobody can see them
- **Chain:** `VillagePeople.Update`:432 has no gate: `NowOf` x 24, `CrowdCost.Levels`, `living.Stands`, all levels None past 150 m, `HandFirst` (`G/VillageTalk.cs:109`) another 24 until the first talk; `HomeVillageWeatherShown.Update`:85 and, in a storm, `HomeStormHands`; `SingersShown` builds its string.
- **[measured]** 20 to 27 us .NET a village by day, 4 at night, 2 to 3 KB. Mono 0.1 to 0.2 ms a village, with one to four alive.
- **Mend:** past 200 m (all levels are None past 150) go through `Everybody` every tenth frame. Keep each frame: `Home`, `Says`, `sings.Step`, `talk.Step` (the machine that decides must answer a mate who is there), and the days made. Check `Strikes` (mallets heard) and `Walkers` before choosing the distance.
- **In core:** the sums yes, `VillagePeople` no. **Sure:** yes, small.

### B10. A line of text written every frame in a city, and thrown away
- **Chain:** `CityScene.Update`:133 -> `Watch`:176 -> `CityHitches.Frame` (`S/CityHitches.cs:19`): `Cost.InAFrame` goes over every named part, sorts, builds a string; `string.Format`:33 every frame, used only when it is the slowest frame yet.
- **[read]** 15 to 40 us and 1 to 2 KB a frame on Mono, in every player's build.
- **Mend:** write `said` only inside the two branches that keep it; `parts` only when the frame is long or the slowest. `InAFrame` must still be called each frame (it moves `costSince` and the most in one frame), with `say` false: it has the parameter.
- **In core:** `Cost` yes, `CityHitches` no. **Sure:** yes, small.

**Next after these:** `CityWindowsShown` asks every door at once each 0.5 s (0.05 to 0.1 ms .NET; ask a share a frame, already in `docs/research/every-frame-loops.md`) and uploads the colours of every pane when one changes; `HomeVillageWeatherShown.Moved` (`was` in `Stood` is fixed: keep it, half the cost); `-town` only: every still door leaf turned each frame.

**Looked at and found fine:** `VillageWetShown` (worker, 2 s), `HomesInWorld`, `NearVillageAlive.RaftAt`, `CityLamps`, `SongInPlay`, `WaterCallsShown`, `SlipInPlay` but for its launch, `PeopleMakeWay` (3.5 us .NET), `HomeVillageParts.Said` (1.4 us), `HomeStormInPlay` (its storm read once a frame), `HomeStormGrips` (8.5 us, storm only).

## C. What only Unity can time: counts a frame, from the code

| Where | Transforms | Colliders | Meshes, blocks, materials |
|---|---|---|---|
| `VillagerShown.Step`, a near body | 1 + 53 x 2 separate writes (place, turn); **ten bodies: about 1,070**. `SetLocalPositionAndRotation` halves the calls | 0 | up to 27 blend shapes a body (270), one `GetBlendShapeIndex(string)` a body a frame:104 (keep the number), 3 skinned pieces |
| `VillageCrowd.Draw` | 0 | 0 | at most 13 builds x 2 batches (seen, shadows) x 3 `SetVectorArray` = 78 at most; an instanced draw a batch, a held thing, the stools (2, at any distance), 1 to 4 plain parts |
| `CityPeople.Draw` | 0 | 0 | an instanced draw a (mesh, variant, fade) x part; no blocks |
| `TownFolkShown` / `CapFolkShown` | 2 a walker, and `sharedMesh` set a walker, changed or not | 0 | - |
| `TownHandsInWorld.Doors` | 1 a door leaf, still or not | `enabled` set on every leaf's solid | - |
| `CityIndoorsShown` | only leaves that swing | the leaves are colliders under a hinge: moved only while they swing | 3 to 8 indoor arrays each 0.2 s |
| `CityWindowsShown` | 0 | 0 | when any window changes: both whole colour arrays uploaded (panes + points), at most 2 a second |
| `CitiesInWorld` | 0 | 0 | 2 material floats a frame; at most 48 renderers switched on a frame; all renderers read when the hierarchy changes (B4) |
| `HomeVillageLamps` (each) | at most 6 lights moved, though a lamp never moves | 0 | 6 `enabled` written each frame, day too |
| `HomeVillageWeatherShown.Moved` | 6 boats x 2, storm only | the boats are drawn with no solids | - |
| `SlipInPlay` | about 8 figures x 1, 12 times a second; launch: all props, rollers, cradle a frame | launch: the solids of the yard are not moved | `sharedMesh` a figure |
| `WordsShown` (someone speaks near) | 0 | - | mesh cleared and filled each frame a line said, 5 to 20 raycasts at intervals |

## What this cannot say
Mono's real times; B4's cost; how many small places are within 650 m at once (1 to 3 is a guess); draw costs. Judge on a build: `Cost.Report()` for `VillagePeople.Update`, `LivingSound.Update`, `CitiesInWorld.Update`, `CityIndoorsShown.Update`, in the bone city at 18.5 h, at the home fire at noon, and at the new home a week after the landing.
