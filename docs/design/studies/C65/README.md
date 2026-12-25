# C65: sail to the city — the plan and the estimate

The owner, 2026-11-28: "I'd like to be able to sail to the city and walk streets ... sail all the way there, speed up
time [while] we're sailing ... give me an estimate for when we think that will be ready".

Read at `276c89ae` (`integrate/core-waiting-2026-11-29`), with .NET only. Nothing in the game is changed by this study.
Every line is marked **checked** (read in the code or the kept docs, or printed by the core's tools here) or
**inferred** (my reading of what follows from that, not measured).

## In short

- **There is no bone city on the game's own seed.** The sailing world is seed 1 (`Land/Islands.cs:14`,
  `Sky/SkyFigures.cs:13`, checked). Its five great cities are the giant's Per, the cone's Niras, the chalk city Rik, the
  hulks' Magoth and the birds' cliff city Fan; Mawas, the city of bone the owner has walked, is seed 13's, and on seed 13
  it lies 104 km from home (checked, below).
- **The sailing world has no cities at all unless generated islands are on.** By default the islands in play are the
  islands' plan's own four kinds; the island maker's islands, cities among them, stand only with `-made-islands` or the
  Debug page's "Generated islands" row (I07, `IslandMaker/MadeIslandsSwitch.cs`, checked).
- **The city nearest the start is Rik, the chalk city: 20.9 km in a straight line from the starting island to off its
  quay's end, clear of every other island.** By raft in a fresh wind that is about 2 h 25 min to 3 h of real time
  sailed plainly, and about 45 min to 1 h hurried (inferred from the kept speeds, section 3).
- **Recommendation: lay the city's part in the sailing world** (the city laid when its island is raised, let go when
  the island is dropped), not a change of scene. **Estimate: seven PC rounds** (about 14 to 21 hours of a builder) to
  the first build in which a player sails from the start to Rik with generated islands on, moors at its quay and walks
  its streets, the long frames as it is laid named but not yet held; **ten** to hold them under 16.6 ms and do it with
  two players (inferred, section 4).
- **The first question for the owner:** Rik (chalk, 22 km, drawn today as plain blocks) or a bone city (section 5).

## 1. What stands between the city's scene and the sailing world today

### What the city's scene does that the sailing world does not (checked, from the code)

| What | Where |
|---|---|
| Its own scene, `Scenes/Modules/City.unity`, entered by `-city` or the Debug page's row, left by "Back to the world" (a new start) | `City/Scene/CityStart.cs:7`, `:23-24`, `:27-36`; its parts `Editor/ModuleScenes.cs:31`; `City/Editor/CityPart.cs:8` (`Wanted => false`: never in the sailing test) |
| A fixed seed and theme: the city of bone on seed 13, Mawas; another by `-city-at <theme>:<seed>` | `City/Scene/CityScene.cs:9`, `:12`, `:52-61` |
| Sets the islands' and the sky's seed to the city's | `City/Game/CityFacesFilled.cs:36`, `:39` |
| Installs the island maker's islands if they are not on, and hands the islands' plan **only the city's island** (no home, wreck or forest island) | `CityFacesFilled.cs:37`, `:40-45` (`MadeIslands.Only`, `IslandPlan.SourceAlone`); `Sea/IslandPlan.cs:370` returns before home, the wreck and the forest are added |
| Puts the raft and the player 150 m off the island's reach when the scene is built, and again at 0.5 s | `CityPart.cs:23-29`; `CityScene.cs:90-95` (`OffshoreOff`) |
| Once the plan is made: turns the spare boats off, lays the raft alongside the quay's end (not tied: `MakeFast(null, 0)`) and stands the player on the quay | `CityScene.cs:368-377`, `:379-396`; `City/Game/CityBoats.cs:82-92`, `:94` (`LeaveOut`) |
| Once the island is raised: lays the city from its plan on the main thread, 12 streets a frame, 40 plots a frame, then the meshes of every building from its recipe **in one frame** (`CityHouses.Blocks`), the fronts, signs and furniture each in one frame; the paving, the quay's deck (a box collider), the waterfront's walls and fills | `CityScene.cs:162-232` (`:171`, `:184`, `:206`) |
| Its people: the town made from the plan on a worker (about 8 s in the Editor for Mawas), drawn instanced, nothing sent between machines | `CityScene.cs:228-229`; `City/CLAUDE.md` "Its people" |
| Its doors: openings with a ramp and a walled room's shell of box colliders; nothing opens or shuts, so there is nothing to own | `City/CLAUDE.md` "Made to be entered" (C59) |
| Its bollards: drawn posts or kit pieces, not the village's `Bollard`; a painter cannot be made fast to them | `City/Scene/CityGround.cs:176-177`; `Land/Bollard.cs:17-20` (the village's posts by their place in `All`) |
| Nothing un-lays the city: it stays until the scene ends | `CityScene.cs` (no drop; `OnDestroy` only gives the islands back) |
| One city at a time (`CityScene.Instance`) | `CityScene.cs:14` |

### What the sailing world does that the city's scene leaves out (checked)

- The village (`VillagePart`), the start (`CastawayPart`: wrecked on the starting island, the raft to build), the sand
  (`SandPart`) and the birds and fish (`LifePart`): the four parts of the sailing test missing from
  `ModuleScenes.cs:31`.
- Every other island: home, the wreck, the forest island and, with generated islands on, the rest of the world.
- The spare boats (`CityBoats.LeaveOut` turns them off) and the village's own work while you sail (D6).
- The save and load of the world (the menu's save holds the village's things, the raft's tie to a village post by its
  number, `Save/SaveGame.cs:31`; nothing in it names a city).

### Where a city lies on the game's seed (checked: `dotnet run --project core/Islands -c Release -- regions 1`, `themes 1 20`, and `route.md`)

| Seed 1's great city | Theme | From home (km) | From the starting island (km) |
|---|---|---|---|
| **Rik** | chalk | 21.8 | **21.6** (its middle; 20.9 to off its quay's end) |
| Magoth | hulks | 51.5 | 51.4 |
| Niras | cone | 80.6 | 81.4 |
| Fan | birds' cliff | 89.0 | 88.3 |
| Per | giant | 102.9 | 103.4 |

- **No bone city on seed 1.** Rik is the nearest, as K29 makes it (the nearest city within the canoe's reach, 24 km).
- Rik's middle is at (-11,471, 18,858); its reach 1,672 m; its quay on a dredged harbour, its quay's end at (-10,885,
  18,478), facing (0.84, -0.54), east-south-east; 339 people, 252 buildings (flint houses 168, lean-to cottages 56),
  24 km of street, 600 m across (`city 1 chalk`).
- **By sea:** the straight line from the starting island's middle to 60 m off the quay's end is **20.92 km**, bearing
  327 degrees (north-north-west), and crosses no island's reach. From the village's dock head it is 21.19 km straight but
  that line crosses the home island; round it, on a 100 m grid keeping 120 m off any ground shoaler than 3 m, **22.70
  km** (a grid's way runs a few percent long). Nothing but home and the wreck lies within 600 m of the way.
- Mawas, the bone city, on seed 13: 102.9 km from the starting island in a straight line, through the reach of two
  islands; 110.5 km round them on the grid; twenty islands within 600 m of the way.
- Among seeds 1 to 20 (`themes 1 20`) a bone city lies within 25 km of home only on seed 18 (Tal, 24.6 km).
- The arrive guard already sails the eye in to Rik's island: `tools/check/guards/arrive.mjs:8`
  (`city@-11471,18858`) is Rik's middle.
- **What Rik would look like (inferred, from the code; C65.2 checks it):** the city's look lays a building from its
  recipe only for the bone city's eighteen kinds (`City/Look/CityBlocks.cs:48`), its paving's own looks and cobbles only
  for bone (`CityGround.cs:40-46`), its wall only for bone (`City/Look/CityFronts.cs:159`), and its smoke only from a
  try-works. Rik would stand as C39's plain blocks with the kit's paving, its signs, its furniture and its people, and
  no wall: as Taho (`stilt:26`) drew in C61.

### What hurrying a passage does today (checked: `Play/Hurry.cs`, `Play/Hurrying.cs`, `Play/CLAUDE.md`, GLOSSARY "Hurrying")

- **How fast:** the whole game, the boat's physics too, eases up to `Hurry.Top` 4 times over 4 s of real time, and down
  over 1 s (`Hurry.cs:9`). A machine that cannot keep up lowers its top by half a step at a time to 2 at the least
  (`:10`; the Mac's Editor fell to 3.6 frames a second at 4 before that rule).
- **When:** every player in the session aboard the host's boat and sitting; the host runs it for everyone.
- **What stops it, and holds it stopped until the crew stands and sits again:** the gust's band, a weather kind's first
  signs within its lead (looked for every 10 s of game time), aground or a strike, a tilt over 20 degrees, 0.02 m3 of
  water aboard, land or a reef (the islands' plan's height over -2 m) within `Hurry.Ahead`, and **6:00 or 18:00
  passing** (`Hurry.cs:11-12`).
- **Near land:** `Hurry.Ahead(speed)` is 150 m plus 60 s at the boat's speed (`Hurry.cs:64`), looked for along its way
  over the islands within that and 600 m (`Hurrying.cs:166-185`): 284 m ahead at the raft's 2.2 m/s, 403 m at the
  ship's 4.2. So the last 300 to 400 m into Rik's harbour are sailed at the plain pace (inferred: its harbour may hold
  land ahead for longer).
- **The day:** a game day is 20 minutes of world time at the plain pace (`GameDay.Minutes` 20, which `Sky/PaceSettings.cs:26` takes),
  so 6:00 and 18:00 are 10 world minutes apart: hurried at 4, the passage stops **every 2.5 real minutes** (inferred
  from the two numbers).

## 2. The ways to do it

The numbers they are judged by (checked, kept in the docs): Mawas's meshes 4,772,974 triangles (C61; "4.8 M"); the PC
at 2560x1440 standing in it, the middle frame 3.5 ms on the main street, 3.7 300 m off, 2.8 in the market, the 99th
percentile 8.7 and 13.3, single worst frames 16 to 57 ms (C61); laying it 21 frames (31 with its buildings), with 40 to
90 ms frames as it is raised and laid, not yet held (C40, the Mac); the city's scene's arrival frame 821 ms when the raft
was moved 100 km, 208 ms after that move was taken out (C40, C43, the Mac); the island maker's whole city island about
5 s and 37 MB on its worker, made within 5 km of its reach (I14); an island raised within 3.2 km of its ground and
dropped past 4.6 km (`Far/Reach.cs:8`); the arrive guard's bar 16.6 ms, which the generated city's ground alone already
misses (28 to 33 ms after T75 on the PC; 64.3 ms with the Editor open in 0.0.13's run, HANDOFF).

### A. The city's part laid in the sailing world, so the island is simply sailed to (recommended)

The city's laying split from the city's scene's start: a part of the city's module in the sailing test that, with
generated islands on, lays a great city when its island is raised and lets it go when its island is dropped. No seed
set, nothing installed, no boat moved or left out, the player never moved. The city's scene keeps its own start (put
offshore, laid alongside, stood on the quay) on top of the same laying, so its tools and numbers stand.

- **Frames on arrival:** what C40 named comes with it, in the world: the island's ground hand-over (28 to 33 ms) and then
  the lay's 40 to 90 ms frames, `CityHouses.Blocks` the dearest, all on the main thread, a few hundred metres to 3 km
  out, while the player sails on (inferred). There is time to spread it: raised at 3.2 km, the raft hurried reaches the
  hurry's stop 300 m off in about 5 real minutes, plainly in about 22 (inferred). Holding it to 16.6 ms means working
  the plan's parts on a worker and uploading a tile a frame, as T79 did for the ground (C65.6). The city's own frames
  once laid are the scene's (3.5 to 3.7 ms on the PC) plus the world's other islands near it (inferred: measured in
  C65.3).
- **Memory:** the whole island 37 MB (checked); the city's meshes are not measured anywhere. The drawer keeps each mesh
  readable (`City/Look/KitDrawn.cs`: no `UploadMeshData`), so its vertices are held twice; at two to three vertices a
  triangle and 24 bytes a vertex (a position and a normal) 4.8 M triangles would be about 0.25 to 0.35 GB on the graphics
  card and as much again in memory (inferred, an estimate only: C65.2 weighs it). Letting the city go with its island
  gives it back; laying it again on each return costs the lay again.
- **Two players:** nothing new is owned. The people are made on each machine from the plan and the world's time and
  nothing is sent (C57, `make/net.mjs ... citywalk` agreed within 0.49 m); the doors have no state; the boats are shared
  as now. The new things: the quay's moorings as posts every machine numbers alike, and the switch itself (the host
  does not send it, I07: a joiner without it sees open sea where Rik stands).
- **Saves:** the save keeps the raft's place and the crew's feet in the world's metres (`SaveGame.cs:19-25`), so a raft at
  Rik's quay is put back there; but its tie is a village post's number (`:31`), the switch is not saved, and the quay's
  deck is a collider laid only when the city is laid, so a crew stood ashore on loading would fall into the harbour
  (inferred from `CityScene.Lay`'s order). A new save version: the tie by the city and its mooring, the switch, and the
  crew kept aboard until the city is laid.
- **The scripted runs and the golden views:** a run a tool drives ignores the kept switch (`MadeIslandsSwitch.cs`), so
  the scripted run and the views never lay a city; the scripted run's hash should not move (inferred: proven by
  `check/tour.mjs` and `quick` in C65.3). No golden picture is approved yet (HANDOFF), so none can move. The arrive
  guard's city view will move: it sails to 0.5 km off Rik's reach, inside the 3.2 km raising, so the city will be laid
  in it; that view is the measure of this work.
- **Cost:** the most code in the world's scene; it touches the city's scene's start. **Risk:** the frames and memory
  above; the world's scene gains a part.

### B. A change of scene at the island's reach

Sailing toward the city, at a few kilometres off its reach the game loads the city's scene and carries the boat, the
crew, the clock and the weather into it; sailing away loads the world again.

- **Frames:** a scene load mid-passage, the islands raised again from nothing and the city laid: the city's scene's own
  start was 208 ms at its worst frame on the Mac with no move (C43), and a whole scene loads in seconds, not a frame
  (inferred). The arrive guard cannot hold it.
- **Memory:** the world's scene is let go, so less is held at once (inferred).
- **Two players:** both must change scene together in one session; nothing does that today (`CityStart.Go` loads the
  scene, "a new start"; C40's two players both started with `-city`), so the session would be left and joined again
  (inferred).
- **Saves:** the city's scene has no village, no start and no loose things; a save made there has nowhere to put the
  village's part, and one loaded in the world has no city (inferred). The village's work while you sail (D6) stops.
- **Scripted runs and golden views:** do not move. **Cost:** a carrier for the world's state across scenes and a net
  hand-off: more than A. **Risk:** a visible hitch and jump at the edge, which reads as a loading screen in a game that
  has none.

### C. Another: the city's part added as its own small scene over the world

A's laying, but kept in a scene of the city's own loaded on top of the world's (Unity's additive loading) when its
island is raised. It keeps the sailing test's scene file untouched, at the cost of a scene load's hitch at 3 km out
(inferred). Worth it only if the curator wants the world's scene to hold no city part; otherwise A is the same work
with one load fewer.

**Recommendation: A**, built so the city's scene keeps working on top of it. It is the only way with no edge the player
sees, the only one two players and the save can follow without a new kind of hand-off, and the arrive guard already
measures the very approach it needs.

## 3. The distance and the sailing time (from `route.md` and the kept speeds)

The distance is checked (the route program, `route.md`); the times are inferred from it and the kept speeds
(`Boats/CLAUDE.md`: in a fresh wind, level 2, the raft 4.0 to 4.7 knots, the canoe 1.8 to 4, the ship 7 to 9.3; in a
strong wind, level 3, the ship 12 to 17). The low time is 20.92 km at the high speed, the high time 22.70 km at the low
speed. "Hurried" is at 4 times with no stop; the kept speeds are not the speeds on this bearing in this wind (section 5).

| Boat (wind) | Plain, real minutes | Hurried, real minutes (no stop) |
|---|---|---|
| **The raft (fresh)** | **144 to 184** | **36 to 46** |
| The village's canoe (fresh) | 169 to 409 | 42 to 102 |
| The ship (fresh) | 73 to 105 | 18 to 26 |
| The ship (strong) | 40 to 61 | 10 to 15 |

- **The raft hurried, with its stops: about 45 to 60 real minutes** (inferred): the first half kilometre off the
  starting island and the last 300 m to 1 km into the harbour at the plain pace (about 3 to 9 minutes more), and a stop
  at every dawn and dusk, every 2.5 real minutes, each costing the fall, the crew standing and sitting, and 4 s of rise
  (about 15 to 18 stops, 2 to 3 minutes).
- **The world's time on the way:** hurrying runs the world's time with it, so the passage is the same 7 to 9 game days
  hurried or not (144 to 184 world minutes at 20 a day; inferred), half of it at night, and storms come to a place
  about every 2.25 days (`weather-and-storms.md`), so three or four storms' turns pass on the way, each a stop.
- **Mawas, for comparison:** 102.9 to 110.5 km, by raft 11.8 to 14.9 hours plain and 3.0 to 3.7 hours hurried.

## 4. The work, in the order a builder takes it

Sizes: S about one PC round, M about two (a PC round is two to three hours). "Unity" means a Unity machine; "core" means
.NET alone (a cloud session can take it).

### C65.1 The passage printed (S, core: no Unity)

`core/Islands passage <seed> <city>`: the route program of `route.md` made a tool with its test; the route from the
starting island and the dock head to off the quay's end, the islands passed, where the hurry would stop for land; the
seed's wind along it each hour from 7:00 and each boat's speed at that angle in the core's own sailing.

Done when:
- seed 1, Rik: 20.9 km from the starting island, 21 to 23 km from the dock head, the bearing, the islands passed;
- the wind's angle to the way and the raft's, canoe's and ship's speed at it, hour by hour, from 7:00;
- real minutes plain and hurried for each boat, the dawn, dusk and land stops counted;
- a test holds the route clear of every island's ground shoaler than 3 m;
- seed 13, Mawas, printed the same.

### C65.2 Rik in the city's scene, and the city weighed (S, Unity: the Mac or the PC)

`-city-at chalk:1` lays Rik in the city's scene as it draws today; a `CITY WEIGHED` line gives the city's meshes'
vertices and MB and the managed heap before and after laying, for Mawas and for Rik.

Done when:
- Rik's streets, plots, buildings and signs laid and printed; the walk from the quay reaches its end dry;
- the triangles and MB of both cities, before and after laying;
- the PC build's middle, 99th percentile and worst frame on Rik's main street and 300 m off, and the slowest frame while
  laying with its part;
- pictures from 1 km and 300 m off, from the quay and down the main street (`unity/Builds/pictures/C65/`).

### C65.3 The city stands in the sailing world (M, Unity: the PC)

The laying split from the city's scene's start (approach A). With generated islands on, a great city is laid when its
island is raised and let go when the island is dropped; nothing seeded, installed, moved or left out. Off without the
switch. The city's scene starts as before on the same laying.

Done when:
- the scripted run's hash and the quick one's as kept, before and after;
- a `-made-islands -aboard` build carried to Rik: `CITY laid` within 10 s of its island raised; the walk from the quay
  reaches its end dry;
- carried 5 km away: the city's objects gone and its MB given back within 5%;
- `city.mjs` on Mawas in its own scene: the same counts and 4,772,974 triangles;
- the arrive guard's city view, our own slowest frame, before and after (expected worse: the lay is in it now).

### C65.4 Moored at the city's quay, and saved there (M, Unity: the PC or the Mac)

The quay's bollards and the waterfront's moorings become posts the painter is made fast to, as at the village (no new
button: D7), numbered after the village's posts by the city and their place in its plan, so every machine and the save
name the same post. A new save version keeps the tie by city and mooring, and the switch; a load at the city keeps the
crew aboard until the city is laid, then stands them where they were.

Done when:
- the raft sailed alongside Rik's quay, made fast and stepped ashore from, 5 of 5;
- saved and loaded: still made fast (its bow within 0.25 m of the rope's length) and the player on the deck, not in
  the water, 5 of 5;
- every older save loads as before (`SaveGameTests`, versions 1 to 23, and 24 new);
- a save made at Rik loaded without the switch says so on the menu's first line and puts the crew at the village.

### C65.5 The passage, sailed and hurried end to end (S, Unity: the PC)

A measurer sails the raft on the autopilot peg from off the starting island to Rik's harbour with the crew seated and
hurried, and the owner's answer on dawn and dusk (question 3) put in.

Done when:
- the raft within 300 m of the quay's end, sailed all the way (no carrying);
- its real minutes against C65.1's for the same wind, within 15%;
- every `HURRY stopped` line with its reason and place, and their count;
- the slowest frames on the way, each kilometre, and arriving;
- pictures of Rik from 1 km off at the end of the passage, and from the quay after mooring.

### First build (after C65.5)

The owner's build: generated islands on by the Debug row, the start as a player starts it, Rik 21 km to the
north-north-west, the passage hurried, moored, its streets walked. The long frames as it is laid are named, not held.

### C65.6 The city laid off the main thread (M, Unity and core: the PC)

The plan's parts (the paving, the buildings, the fronts, the furniture's places) worked on a worker into meshes packed
by tile; the main thread uploads one tile a frame; a mesh with no collider made unreadable once uploaded.

Done when:
- Mawas's triangles and walk as before;
- the arrive guard's city view: our own slowest frame while laying under 16.6 ms (40 to 90 ms today);
- the city's MB before and after (expected about half the meshes' share);
- the PC's frames on the main street and 300 m off within 0.2 ms of C61's.

### C65.7 Two players sail to the city (S, Unity: the PC)

The host sends the switch (or a joiner without it is refused, said in a line); a `make/net.mjs ... citysail` case.

Done when:
- both aboard 3 km off Rik, seated, hurried, both see the city laid;
- made fast at the quay, the boats' copies within 1 m;
- both walk to the same street, each seen by the other within 0.5 m; their `CITY CROWD` lines agree.

### The estimate (inferred)

| Round | Task | Machine |
|---|---|---|
| alongside | C65.1 | a cloud session |
| 1 | C65.2 | the Mac or the PC |
| 2 to 3 | C65.3 | the PC |
| 4 to 5 | C65.4 | the PC (or the Mac) |
| 6 | C65.5 | the PC |
| 7 | the batch merged, its checks, the owner's build | the PC |
| 8 to 9 | C65.6 | the PC |
| 10 | C65.7 | the PC |

**Seven PC rounds to the first build** (about 14 to 21 hours of a builder; at one PC round a day about a week and a
half, at two about four days). **Ten** with the frames held to 16.6 ms and two players. If the owner wants a bone city
on seed 1 (question 1), add two to three rounds (a core task for the rule and a Unity task to lay and check a bone
city nobody has walked: its twelve kinds walked into, its wall, its towers).

## 5. The risks, and how each is measured

| Risk | How it is measured |
|---|---|
| The lay's long frames in the world (40 to 90 ms, `CityHouses.Blocks` in one frame) on top of the ground's 28 to 33 | the arrive guard's city view and `CITY HITCH` lines (C65.3, C65.6) |
| The city's memory: 4.8 M triangles kept twice, never weighed | `CITY WEIGHED` (C65.2), the MB after letting it go (C65.3) |
| The raft cannot make Rik's bearing (327 degrees) in the seed's wind: beating, the minutes double | C65.1's wind angle hour by hour; C65.5's minutes |
| The hurry stopping every 2.5 real minutes at dawn and dusk, and for three or four storms on the way | `HURRY stopped` lines counted (C65.5) |
| A save at the city loading before the city is laid: the crew in the harbour | C65.4's 5 of 5 loads |
| A joiner or a save without generated islands: open sea where the city stands | C65.4's load without the switch; C65.7 |
| An idle city part in the sailing test moving the scripted run | the scripted run's hash and the quick one's (C65.3) |
| Rik reads as plain blocks with no wall: not "the city" the owner has walked | C65.2's pictures, shown to the owner before C65.3 |
| The world's own frame with the city in it is dearer than the city's scene's | C65.3's stand on Rik's main street in the world against C65.2's in its scene |
| Each return to the city lays it again | C65.3: carried away 5 km and back, the lay's frames each time |

## 6. The questions only the owner can answer (each with my recommendation first)

1. **Which city first?** Recommended: **Rik, the chalk city**, the game's own seed's city 21 km from the start, drawn as
   plain blocks with its people and signs until its kinds are made (the `city-kind` skill's next city). The others: a
   bone city made the nearest on seed 1 by a rule (two to three rounds more, a new city nobody has walked, and Rik's
   chalk work moves aside); or Mawas itself, by making seed 13 the game's seed (104 km, 3 to 3.7 hours hurried by raft,
   and every kept number in the game moves).
2. **Generated islands for this build: behind the switch** (the Debug row "Generated islands" or `-made-islands`), not
   on for everyone. Turning them on for everyone is its own task: it moves the scripted run, the bench, the guards and
   the golden takes.
3. **A hurried passage no longer stops at dawn and dusk** (today every 2.5 real minutes at 4 times); every other reason
   stays, and 4 times stays the top (above 4 the springs fall behind, B42).
4. **The first build with the long frames as the city is laid, named but not held;** the 16.6 ms bar held two rounds
   later (C65.6).
5. **Two players after the first build** (C65.7, the round after), not in it.
