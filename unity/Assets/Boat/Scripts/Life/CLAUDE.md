# Living things: birds, fish and the reef

## As a module (R25)

- **Is:** `Boat.Life` (R20): birds, fish, the reef, fishing. Not their shapes (`../Look/`).
- **Faces:** `FishingGrounds`; the swimmer found by the crew's face (`Crews.Here`). **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.Chances`, `Boat.Leaves`, `Boat.Climate`, `LandPlan`, `Sky`, `Air`, `Far`, `Sea`, `Look`, `Land`, `Patches`, `BoatPlan` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** `Shaders/Reef.shader` (the birds' and fish's are the look's). **Tests:** `core/Tests.Life/` (`BirdTests`, `CryTests` and `FishTests` among them, the Editor's too until #1548); none in Unity. **Scene part:** `Editor/LifePart.cs`, in `Boat.Parts` by `Editor/Boat.Parts.asmref`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`; the golden views. The rest of this file is its detail and its gotchas.

Code in `Assets/Boat/Scripts/Life/`, shapes in `Scripts/Look/`. The decision:
D14, `docs/design/adr/0014-life-does-what-it-needs.md`. What each thing does comes
from its needs and is fixed by the seed, the hour and the clock.

## Birds

- `BirdKind`: a kind's numbers (tern, booby, frigatebird).
- `Colony`: where a bird of an island's colony should be and what it is doing,
  pure arithmetic (`Colony.At`).
- `Flocks` (core): bodies for the birds near the view: flocking, dives, the
  frigatebird's chase. `Birds` steps them and draws them, many at a time (`Bird.shader`, each with its own
  wing beat). `BirdShape` (`Look/`): a bird as a few faces.
- **The day's round fits a day of any length (B51):**
  - no flight out or home longer than `Colony.FlightHours` (2.5 hours of the
    day), so in a short day the fishing lies nearer (`Colony.Furthest`, `Far`:
    1.1 km for a tern at a day of 20 minutes, never nearer than 320 m past the
    island's edge);
  - the fishing and the nest counted in hours (`BirdKind.fishHours`,
    `nestHours`);
  - with the day running, each bird flies out once after its own hour of
    leaving, keeps its round, and flies home once from wherever its round has
    it (`StreamHours`); with the hour held (`Colony.hourStandsStill`, which `Birds` takes from the sky's weather here and now each frame, R04) the
    streams go to and fro;
  - the fishing grounds glide from one day's place to the next, and a
    frigatebird robs the nearest colony whose fishing is in its reach.
- **An island's colonies are kept once worked out (`Colony.Of`):** finding a roost walks the island's ground, and asked
  for every island in reach every two seconds it was an 85 ms hitch; an island's colonies never change.
  Each remembers its whole island, so those more than `Colony.FarBehind` (15 km) away are forgotten as `Near` is asked (649), and no more than 64 are ever known.
- **The look every two seconds is asked on a worker (710):** `BirdsAround.Of` gathers the colonies in sight, the islands under them and whom each robber could rob (`Colony.Robbable`, the nearest
  first); `Flocks.Take` takes it up in one picture, asking there only the storm over each roost. A robber looks further than 15 km from the eye, so what it looked at is named to `Colony.KeepRobbable`:
  before, those islands were forgotten and made again at every look, 26 ms of one picture at the river's mouth. Under the scripted clock it is asked in the picture. `core/Tests.Life/BirdsLookTests.cs` counts.
- `Colony.roost` is in the world, its y the ground's height.
- **A flock's frame is cheap (B489):** the colony's shared sums (its fishing ground and its hunter's alarm) are worked
  out once a flock a frame (`Colony.Now`) and handed to `At`, every bird where it was (`core/Tests.Life/ColonySharedSumsTests.cs`
  holds the sums of before); a flying bird keeps apart from at most five of its colony (`Colony.Neighbour`), not all of
  it; and a bird not drawn is worked out only every 8th frame, staggered by bird (`Flocks.UnseenEvery`), as is one asleep on its perch.
- **The alarm's circles fly over the hill and the trees (#1590):** a hunted roost's rings are 10 to 38 m wide, each at
  least a tree's height over the highest ground within it (`Colony.RingsOverTheTrees`, worked out once with the colony,
  across the cores; `Treetops` by what grows there: palms, the grown home's forest, a made island's canopy), and a bird
  rises faster than it goes out. `core/Tests.Life/RoostCircleTests.cs` holds the ground on 20 seeds and the crowns on 2
  (the other 18 long).
- **The hawk circles where it can come down on the roost (#1589):** round its island's middle, or, where the roost it
  hunts lies more than 100 m from there (the grown home, 427 m), over that roost, half as wide, and by the highest
  ground under its circle, not the island's peak (`Colony.PatrolBy`). `core/Tests.Life/HawkOverTheRoostTests.cs` flies its
  body as `Birds` does: on 20 seeds it comes within 10 m of the grown home's roost at every stoop (407 m off before).
- **A colony frightened:** `Faces/Frights` (a place and a moment on the world's clock, told by a great wave's cast) sends the birds up as a hunter does, the same `alarm`; `FrightsTests`.
- **A colony hushed (K43):** `Colony.Now(..., hush)` with a `ColonyHush` (three moments on the world's clock: silent, flat,
  rises) has every bird that was within reach of its place come down (`BirdDoing.Silent`), lie there (`Flat`) and rise again;
  one far out over the fish goes on. It beats the hunter's alarm, a storm's shelter beats it. Nothing in play hands one in
  yet; when it does, `WorldSound` must let no `Silent` or `Flat` bird cry.
- **At dusk every bird reaches its perch (#1673):** two birds both come home to sit do not push each other, a sleeping
  frigatebird or hawk frightens nobody, and a perch within the two birds' half spans of a bigger bird's is given up for
  a free one (`Colony.Taken`). No body is under the ground: `Flocks` climbs over what lies 1.5 s ahead and never sinks
  below 1.2 m over the ground under it (`GroundBelow`: the island's height at the corners of 4 m squares, each asked once;
  the plan's own height for a bird landing on a steep place). The colony's places (`Colony.At`) still pass through hills;
  only the bodies go over. `core/Tests.Life/RoostAtNightTests.cs` flies seeds 1 to 5 from 17:30 to 6:00; the picture:
  `docs/research/terns-on-their-perches/`.
- Their cries: `../Sound/CLAUDE.md`.
- **As large as they are (#1745, `-true-size`, off):** `TrueSize` (`../Frame/`) has the numbers. No bird grows with distance (`Birds.Scale`, `SeaBirds.Larger`);
  one under 4 dots across is a soft dot as dark as the share of it the bird covers (`BirdDots`, by `Boat/Far Specks`), one under 2% is not drawn. A sign that true size takes
  away comes back by number: the lines going home are longer, and closer together for small birds (`SeaBirds.Home`), 96 gulls work a shoal in place of 38, a colony has five times the
  birds (`Colony.loose`, no murmur). `BirdStartle`: a boat within 130 m, somebody on foot within 26 or a swimmer's call within 160 sends a roost up for a minute.

Check:
`unity command script eval --result-only -- --code 'return BirdTests.Report();'`
prints, at days of 20 and 48 minutes, each kind's share away at 7:00, noon and
17:00 and home at 18:30, and the largest step any bird's place takes.

## The animals ashore (#246, `-animals-ashore`, off; wants `-island-plants`)

Twelve kinds on the ten planted kinds of island (`Ashore/`, plain, in the core; bodies in `../Look/Ashore*.cs`).

- **Which:** `AshoreTable.Of(biome)`: each kind that may live there, its share and the least island it needs; `Tells`: its
  sign, how it is learnt and the sound it is to have. `AshoreLife` settles them round the landing first, then the view and the
  other shores of an island over 200 and 450 m; at least two kinds, three from 100 m. Frogs and fireflies wherever there is
  fresh water and nowhere else.
- **Where:** `AshoreHerd.Place(k, clock, now, gone)`, a sum of the seed, the hour and the clock. `AshoreTrail` is a walking
  herd's line and day (stops in hours, walks between at its own pace, so it fits a day of any length; made again if the pace
  changes); a goat's line is `AshoreGround.Easiest`. Each animal is one closed line: never add a branch that switches lines
  in mid air (`AshoreLifeTests.NoneJumpsInAWholeDay` walks a whole day at 0.1 s).
- **Fleeing:** `gone`, how far along its one line to safety, stepped four times a second of the world's clock from
  `AshoreTrack` (each of the crew's places for 64 s; stillness counts 0.45, a run 1.7). It heads for a target that depends on
  the distance smoothly and forgets how it began, so two machines agree without a message: with the crew 0.2 s late and 0.2 m
  off, 9 in 10 within 0.6 m and 99 in 100 within 2 m (seals and deer 3 m), a taking gull once 9 m
  (`TwoMachinesHoldNearlyTheSameAnimals` prints it a kind).
- **The hush:** `AshoreHush` in `AshoreNow.hushes`; every singer asks it (`Voice`, `Quiet`). Nothing makes one yet: the hunters
  will. `Voice(k, now, alert)` is 0 to 1 for the sound to play; nothing plays it yet.
- **The hand:** `AshoreHeld`, `AshoreLife.Told`: a crab lifted or nipping, the roped goat led, an egg and its goose. Only
  taking and letting go are sent (`ISharedWorld.AnimalHand`), by `../Play/AnimalsAtHand`. Every machine keeps them by the island (`AshoreKept`), the
  island there or not, and an island made here later is told them in their order (`AshoreLife.Anew`), so an egg taken stays taken; a friend who joins
  gets the host's whole (`ISharedWorld.AshoreText`), and opening a save, which has none of it, fills every nest. A fish let lie ashore draws the
  gulls (`AshoreNow.food`).
- **Drawn:** `AshoreAnimals` steps, poses and writes all of an island's animals into one mesh on `LowWork` and draws it the
  frame it is done (one draw and its shadow); the crew, hands and deeds go in on the main thread between two such jobs, never during one. The
  scene part must be built again once for its material (`Materials/Ashore.mat`), or a build has no shader for it.
- **Seen without Unity:** `../../../../../tools/ashore-bench/README.md`, `--animals`; `ashorelaid.dll life <seed>:<key>` counts.

## The sea lion on the oars (#1782, `-sea-lion`, off; wants `-animals-ashore`)

`SeaLion/`, plain but for `SeaLionDrawn`; its body `../Look/AshoreShapesSeaLion.cs`, in play `../Play/SeaLionInPlay.cs`. What a crew meets, and what is not tried: `docs/research/the-sea-lion/`.

- **One machine steps it:** the keeper's `SeaLionRule`, ten times a second of the world's clock; `SeaLionSaid` is what it says, sent, saved and drawn from. Where it is comes from `At(clock)`: never keep a place beside it.
- **The host may sail away from it:** then its ground is not there, but `SeaLionSaid.CentreOf` knows the island's middle from its number and the rule goes on; without that it lay on the oars for good. What lands near it is `SeaLionLandings`, also what `-between-two` threw. It never comes to a raft while the host is far off.
- **The oars are loose things** numbered `SeaLionOars.PortId` and `StarboardId`; while one exists it is off the raft's pins (`BoatRowing.Away`), and `Loose.Pinned` keeps a hand off the one it lies on.
- **Those on the rocks** (`SeaLionRocks`) are a company like the others, added after them, so nothing else on an island changes.
- Pictures: `--animals lion` (the raft's) and `--animals lifelion` with `see8-SeaLion` (the company) in the ashore bench.

## Fish

The same way: `Shoal` (which schools and packs there are and where each one's
middle is, pure arithmetic, with `FishKind`) and `Fish` (bodies near the view:
schooling, bolting from hunters and swimmers; `Fish.shader`, `Look/FishShape`).
`Shoal.home` is in the world, its y the depth the school keeps below the sea's level 0; `range` (how far it wanders) and
`Square` and `SeaSquare` (the open water's squares near an island and past its waters, each of which may hold a school) are metres; `bed` is the ground's world y (far below in
the open sea); a pack's `every` and `strikeFor` are seconds between strikes and a strike's length.

**A school as one body (`Schooling`, `SchoolGrid`, #1603; core, `Fish` calls it with #1604):** one `Schooling` a school
of a kind that `streams` (baitfish, reef fish, parrotfish): `Place` sets the fish swimming one way, `Swim` steps them.
Each finds its six true nearest (the grid looks no further than last step's six are now), keeps apart, matches headings
(`FishKind.align`) and steers toward them, a weak pull to `Shoal.Middle` keeping the school home. A hunter within 12 m of
the school's own middle raises `Alarm`: the fish within 5.5 m flee and pass the fright on, the rest close in and rise. The
surface and the bed are walls (`KeepInWater`). `align` hardly shows: at 0 a school is still 0.99 aligned, since every fish
follows the same pull at the same pace. Damselfish do not stream: they closed into a knot 0.23 m across darting over
their coral, so they keep today's ring, which lets a frightened fish out of the water: hand it to `KeepInWater` too.
Tests: `core/Tests.Life/SchoolingTests.cs`.

**A shark lives beside the bait it hunts (`SharkPlace`, #1617, core):** 25 m from one of its island's bait schools, at the
nearest place whose real ground (`IslandPlan.Height`) is clear by a metre under its waiting circle (14 m round its home, as the
jacks') and along its strikes; where nowhere is, it turns back before the shallows (`Shoal.runsTo`, 11 of 67 sharks). It
knows its school (`Shoal.bait`), so it strikes the same for a player too far off to have the school in `near`.
`Shoal.Up(clock, near)` says when it is at the surface: on each run in, and for up to three tenths of the time between
while its bait is within 3.5 m of the top; #1618 draws it. `PackMiddle` does not rise by it. Tests:
`core/Tests.Life/SharkTests.cs`. Not held to the real ground, as before: the baitfish's own middles (89 of 507 pass
through it) and the jacks' strikes (63 of 247 packs).

**The open sea's fish gather where the currents gather them (`FishGathering`, #1619, core):** thin (0.2) everywhere and up
to one more along a stream's foam line (2 km off the belt's middle, falling off over 250 m), in the slack water past an
island's waters down-current, and past a channel's outflow, times one scale from the world's belt width that keeps the
total. `FishingGrounds.Make` multiplies a kind's share by it (`IFishingWater.Gathering`, 1 in an island's waters, 400 m
out); `Shoal.Near` asks it in squares of 210 m (`SeaSquare`, a quarter of the old square's odds each) past an island's
waters, and keeps the old 420 m squares within them. It gathers its own currents, a tile of 1 km at a time from the islands within 5 km of
the tile's middle (nearer than the boats' 6 km, so it asks for no island they do not), kept behind a lock: any thread may ask, and a place answers the
same from wherever it is looked at. The squares are the world's, not a shifted scene's. Tests:
`core/Tests.Life/FishGatheringTests.cs`; charts and counts:
`dotnet run -c Release --project core/Experiments/E1323 -- <folder> built` (a minute).

**Drawn in a build only through a saved material:** fish and birds are drawn by `Graphics.DrawMeshInstanced`, and a
build strips the instancing variants of a shader no saved material uses (`m_InstancingStripping`), so before
`bugfix/fish-birds-drawn-in-builds` (found by experiment #1156) no build drew a fish or a bird, only the Editor. The
scene part saves `Materials/Fish.mat` and `Bird.mat` with instancing on, and `Fish.material` and `Birds.material`
are copied a kind at a time. A new kind of thing drawn instanced from a run-time material needs the same.

**Which schools are near is found on a worker (B71):** every 2 s `Fish` asks `Shoal.Near` (the island plans' depths
round each island, 4.5 to 8 ms on the PC, which came every 2 s in every bench view and with the sky's probe made
the village's frames 18 to 20 ms) on a worker thread into a second list, and takes it up the frame it is done; under
the scripted clock it asks in the frame, as before. The reef does the same since T94: its look each second for the
islands near the view (`IslandPlan.Near`) is made on a worker and taken up when done (`Reef.looking`); under the
scripted clock in the frame.

## The reef

`Reef`: what grows on the sea bed round an island: coral on rocks, sea fans,
sea grass and weed from the island's seed, a patch of bed at a time, each
thing stood on the bed as drawn (`Look/ReefShape`, `Reef.shader`, swaying);
and the rock roofs of the tunnels under the reef (`IslandPlan.Tunnels`).

- **Every grid step draws all its numbers** (`shape.Next()`) whether or not anything grows there, so a thing's look does
  not hang on its neighbours: a new draw goes with the others, before the step can be skipped.
- `Reef.shader` sways a thing by its uv (x how much, y its own time); the tunnels' roofs are given zero uvs, so they
  stand still.

**An island's schools are worked out once (C174):** `Shoal.Of(plan)` keeps an island's schools and packs (a weak
table by its plan), so `Shoal.Near` only gathers them: on the grown home it walked the island's depths each time, about
370 ms a look under the scripted clock. The reef's roof grid (`Reef.RoofHeights`) works its rows across the cores; under
the scripted clock its parts are named in the cost lines (`Reef.Near`, `Reef.Grow`, `Reef.RoofHeights`, `Reef.Build`).

**A patch's work is spread (T90), its points grown on a worker (B487):** each patch first measures where a tunnel's
roof would be (`Reef.RoofHeights`, two of the island's heights at each point of a 0.7 m grid, about 15 ms on the PC) on a
worker thread. Then its points are grown on a worker (`ReefGrowing.Guess`, core, with `Look/ReefShape`): each point's
draws hang on the bed under the points before it (whether one grows, and how much room it has), and the bed is a ray
cast down onto whatever is drawn there (the ground, a rock, a tunnel's roof), which only the main thread may ask. So a
bed not yet known is guessed from the island's plan, the points so guessed are cast together as one batch of
`RaycastCommand`s on the main thread (`Reef.Cast`, the cost line `Reef.Beds`), and the patch is grown again on the
worker until nothing is guessed: the same coral, kinds, sizes and colours as casting each bed as it comes
(`core/Tests.Life/ReefGrowingTests.cs`). Last its mesh is made a step a frame (`ReefMesh.Building`): its points, colours
and sway; its triangles; its normals; its bounds. Before B487 the points were grown on the main thread, held to 2 ms a
frame but checked only between rows, so a still view near a reef spent 2.5 to 2.7 ms a frame on it (worst frame 17.8
ms). Under the scripted clock (`GameClock.Scripted`) a patch is grown on the main thread, each bed cast as it comes
(`RowsAFrame`, 6 rows a frame, the roof's grid and the mesh in one frame each), so a scripted run's lines are the same; on
the grown home (C174) one row a frame (`GrownRowsAFrame`: its heights cost about 78 us a point against today's 4).

**The roof's grid only where a tunnel reaches (C174):** `IslandPlan.TunnelsMayReach` says, from the bent bearing alone
(a tunnel lowers the reef only within 4.65 m / (0.75 reefAt) of its bearing), whether a tunnel may change the ground
at a point; a patch none of whose points it may reach skips the grid (`Reef.TunnelsMayReach`, on the calling thread),
the same roofs to the bit (`TunnelsReachTests`: every place a tunnel cuts is caught, seeds 1, 6, 13, today's and grown).
Before, the grown home's first patch waited 1.2 s in a scripted frame for the grid's rows on a pool busy making the
island.

## Other shapes from numbers (`Look/`)

- `PalmShape`: a palm grown from numbers; `PalmPlan` (core, B92) its numbers: the lean, where the crown
  stands, the trunk's darker foot, the fronds' darker undersides, and the island's palm shade map; `FrondPlan`
  (core, B143) its fronds: midrib and leaflets, length, droop, age and tears, and the fronds' paint.
- `Paint`: textures painted from numbers (planks, grain, bark, sail cloth);
  the builder saves them to `Textures/`.

## A fishing line (B293)

`FishingLine` (core): a line trailed from the stern. `Water` says how much fish is under its float (each school or
pack whose middle is within 30 m, and 2 more while birds of a colony are fishing over it, `BirdsOver`); `Step` with
that water begins a twitch, a chance moment (`ChanceBook`), on a whole 5 s of the world's clock fixed by the seed and
the line (about every 2 minutes over one school, under 40 s under fishing birds), and after the float has bobbed 6 s it
is drawn once: 1 in 3 a fish on the hook, else the bait taken. `HaulIn` brings the fish (`LineHaul.Fish`) or a bare
hook; `Bait` baits it again. In play (`Play/TrailedLines`): a coil at the stern (on a raft's logs, a canoe's aft thwart, a deck) of each boat a player stands
aboard; an empty hand looking at it and closing throws the baited line out (its float `Trails` 14 m astern on the
sea) or hauls it in: a fish laid on the deck (`LooseKind.Fish`, a made thing every player gets, the kit's shell look
until a fish has a swatch of its own) or a bare hook. The keeper steps each line against the game's one chance book
(`Chances/ChancesInPlay`, shared with the others and saved, `SaveGame.chance`), so every player sees the same float bob;
another player's haul goes to the keeper (`Shared.Send.HaulLine`). The keeper tells each line's state (out, baited) when
it changes and again every 5 s (`ToldAgainEvery`, B442), so a friend who joins with a line out sees it within seconds;
`make/net.mjs <folder> 110 local linelate` (`Net/Runs/NetLineTest`) has the host throw it out alone, the joiner come 40 s
later, see it out (1.1 s after joining) and pull the coil, hauling it in on both. Filmed by
`tools/measure/play/bite.mjs`.

## Fishing on a line (G03)

Core only, nothing in play uses it yet; tests `core/Tests.Life/FishingTests.cs` (`dotnet test core --filter FishingTests`,
its last test prints a day's fishing from a raft as a table).

- `LineFishKind` (`LineFish.cs`): the fish a line takes, by the biomes' names (`Biomes`' `fish`), each of a
  `FishFamily` whose `FishWays` say the bed it wants, whether it keeps to a drop-off, its share of suitable squares,
  its feeding hours (`FeedHours`), its depth feeding and resting, the wait before a take, its pull, run and stamina.
  A name with no kind (giant clam, ghost shrimp) is not taken on a line.
- `FishingGrounds` (`IFishingWater`: the bed's height and the fish names at a place; `PlanWater` is it for the
  islands in play, `IslandPlan`, with the names given): a `LineShoal` in a 50 m square at most (`In`, `Near`),
  cached; `Feeding(hour, day)` and `SwimsAt(hour, day)`, each day's hours shifted by the seed (`Shift`, up to
  0.75 h); `Shade`, `DropOff`.
- `FishSigns`: `Read` lists birds working (by day, over forage fed up within 2 m of the surface, or over hunters
  feeding) and boiling (hunters and tuna feeding, dawn to dusk) in sight, nearest first; `NearestEdge` the nearest
  drop-off seen by day.
- `HandLine`: `Drop(grounds, at, depth)` (on the bed if let out past it, `Touched`), `Step(grounds, now, hour, day,
  hand)`: the knock after `WaitFor(shoal, tick)`; `Haul` within `StrikeWithin` returns a `FishFight`, else the bait
  is stolen (`Baited` false, `Bait()` again).
- `FishFight` (`HookedFish`: kind, kg, the plan of rests and runs from the seed): `Step(dt, LineHand)` gives
  `Tension`, `LineOut`, `Fresh`, `Doing` (resting, turning, running), `Sings` and `End` (landed, parted, threw the
  hook). `HookedFish.FromBite(settled, grounds, floatAt, scratch)` makes the fish of a trailed line's bite (B293):
  the nearest ground under the float, else one of the water's kinds by the moment's own draw (`ChanceSettled.Which`).
- `CaughtFish`: counted in seconds of the world's clock (minutes of play, the owner's ruling of 2026-11-25; `GameDay`);
  fresh, going off at 45 minutes, spoiled at `GameDay.FreshFishMinutes` (90); `Salt(ref saltKg, world)` with a quarter
  of its weight keeps it; `Chill(from, to)` is time on ice, which counts for a quarter (`IceKeeps`, W24).
- The game's half, once it uses these, reports a landed fish as a deed (`Deed(DeedKind.Caught, kind.name, ...)`): life does not use the
  goals module.

- **Hushed and crowded (K43, #1633):** `Hushes.Answer` says whether an island's birds are hushed now (`Flocks` flies them by it,
  `WorldSound` gives no cry of a silent or flat one); `Colony.Crowds` how many times as many birds an island's colonies hold
  (the bird mountains, nine): the extra ones stay by their ledges all day (`ColonyCrowd`). Both null without `-legends`.

## Whales (`-whales`, off, #1502)

`Whales/`, plain but for `Whales` itself: `WhaleRoads` (the roads, who is on them and when), `WhaleGroup`, `WhaleRound` (190 s: four breaths,
the deep dive), `WhaleVisit` (turning aside to a boat, by sightings), `WhalePose` (her backbone at a moment), `WhaleShape` (her body), `WhaleWater`
and `WhaleWave` (what she does to the sea, drawn and felt), `WhaleDrops` (breath and tail water, moved in the shader), `WhaleFollowers`, `WhaleSaid`.
Shaders: `Whale.shader`, `WhaleSkin.hlsl` (hangs `WhaleShape`'s points on the joints), `WhaleSpout.shader`. What it looks like, how often, what it
costs: `docs/design/studies/whale-met/README.md`. Tests: `core/Tests.Life/WhalesTests.cs`; pictures: `tools/sea-bench/whale.mjs`.

- **A whale is a sum of the seed, the clock and the sightings:** never step her. The keeper asks `WhaleVisit.Would` as a round begins and sends each
  sighting (`Shared.Send.WhaleTurned`); a machine that hears them late draws her within half a metre after `Eases`.
- **Gotchas:** her places are the world's, the water she hands over the scene's (`WhaleWater.origin`). `WhaleWater`'s numbers are said again in
  `SeaWhale.hlsl`, `WhaleShape`'s shoulder in `WhaleSkin.hlsl`: change both. `Whales` is laid by `Editor/LifePart.cs`, so the scene must be built again
  before the switch does anything.
