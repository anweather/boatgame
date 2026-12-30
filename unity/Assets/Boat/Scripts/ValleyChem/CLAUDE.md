# The valley's chemistry

Code in `Assets/Boat/Scripts/ValleyChem/`: the valley isle as a chemistry world (I26a, D41, D55), plain C# over the
chemistry core (`packages/com.anweather.chemistry-core`), proved without Unity, and its drawing in play (I26b).

- `ValleyCells`: the isle's file (`StreamingAssets/ValleyIsle`, read by `IsleFileGround`) as the core's source
  (`IChunkSource`). Each cell's look made as the core's ground by the user's ruling (RULINGS.md, "The valley isle's
  chemistry", 2026-12-05): Low, Mid and Field grass, High brush, Beach sand, Cliff stone, Road dirt, Lake (`pit`),
  River (`river`) and Sea (`pit`) under 4 of water. **The grass is dry or lush by place** (I33, the user, 2026-12-06:
  "Ragged"): each grass cell's `Wetness` is value noise fixed by the seed and the cell (patches of 15 cells, tufts of 4
  and the cell's own, 2 : 1 : 1, in 65,536ths), Low grass 5,000 wetter and Field grass 5,000 drier; under `DryBelow`
  (25,000) it is the game's `dry-grass` (catch 0.5, alight 7 ticks), from `LushFrom` (41,000) `lush-grass` (catch 0.22,
  alight 10, a damp spell cuts it 0.6), else the 5e game's `grass` (0.35, 8): about 17%, 62% and 22% of the isle's
  grass. Nothing is drawn: the same seed and cell give the same grass (`GrassAt`, `At`), and the core's counted chance
  does the rest, so a fire runs fast through the dry patches, stalls on the lush ones and comes out ragged, not square
  (`AMeadowFireBurnsARaggedFrontLongerDownwind`). Its `Version` is `valley-isle:`, the file's `inputs` and
  `:grass-<seed>`, so a world made from another file or seed is another world. That is the grass of the clear day's mean
  hour; `HourWetness` moves it all at once ("The hour", below).
  With the isle's river or its worn mountains on, `Read` is handed the ground as it stands and takes its heights and looks from that (`OneGround`, #1770), so no flame floats; its `Version` then ends in `:as-it-stands`.
- `ValleyChemistry`: the game's rules (`StreamingAssets/Chemistry`, `ReadRules`) with the valley's own settings
  (`ValleyRules`), a world of 1728 x 1728 cells (27 x 27 chunks) made from `ValleyCells` with every chunk asleep;
  `CellOf` turns world metres into the isle's cells around `IslandPlan.ValleyCentre`, `MetresOf` back; `Step(players)`
  plans with the core's `ChunkPlanner`, applies the switches and steps the world once (six steps a second of play);
  `StepOne(players)` does one part of it (I32): the plan (`Part.Plan`), then each chunk the plan's waking unpacks
  (`Unpack`, the chunk and the eight round each woken one, the core's `World.Unpack`), each switch on or off (`Switch`,
  the core's `SetActiveSome`, with a woken chunk's first catch-up tick), the rest of that chunk's catch-up a tick a part
  (`CatchUp`, the core's `CatchUpSome`, chem-core 0.1.2, I35: before the next switch, the chunk heard as switched when
  it ends), the tick's start (`Begin`) and the core's slices (`Slice`, `World.StepSome`
  a slice at a time); `StepSome(players, over)` runs parts until `over`, `Finish()` the rest of a tick begun (a deed
  first finishes it), `Coming` names the next part. Unpacking ahead of the switch changes memory and time only, and the
  switches go in the plan's order, so the first wake cut into 1 plan, 121 unpacks and 81 switches is the wake whole, and a
  tick a part at a time the tick whole (`TheFirstWakeIsCutAChunkAPartAndIsTheWakeWhole`,
  `WalkedAwayAndBackAPartAtATimeIsTheSameAsWhole`). `SteppedHere(together, hosting)`: only the host or a lone
  player steps it. `DiceSites` counts the chance sites the rules leave to the dice (0: every site is `counted`, D23).
- **The valley's settings**, set on its rules and not in `sim.json`: a chunk wakes within 4 chunks of a player (about
  400 m) and stays awake to 6 (about 580 m), twice the core's (the user, 2026-12-05). **Fire keeps chunks awake** (the
  user, 2026-12-06, I26c): past the keep, a chunk still changing stays awake and wakes the neighbour its edge burns into
  (the core's linger), the nearest `FireKeepsChunks` (24) at most, each for sim.json's `lingerTicks` (5 minutes), so a
  fire burns on past the players' area, and burns on in those chunks when they walk away; past the cap, or once a chunk
  has lingered 5 minutes, it freezes until someone comes back (then sim.json's catch-up, at most 720 ticks a chunk).
  Why 24: a fire burning out of the keep needs a chunk a side it crosses (13 to a side of the 13 x 13 keep); 24 is
  about a side and a half, about 30% more than the 81 chunks a player wakes, where a tick costs about 5 ms on .NET (I26b
  saw 12-13 ms in a build); a fire past the keep for 8 minutes held at most 19. The 5e game's own weather (rain,
  storms, meteor showers) never acts (`CalmPeriods` for ever). With nobody given, everything sleeps and the world steps
  with nothing awake.
- **Read on a worker, made where it is stepped** (24 December): the core lets only the thread that made a world pack or unpack its chunks, and the core is
  read only here. So `Ahead.Read` (the files, the slow part: a tenth of a second or more) runs on a worker and `MakeWhereItIsStepped` (under a millisecond) on the
  main thread. A world made whole on a worker is refused at every step (`ValleyMadeAheadTests`).
- **At rest** (`ValleyRest`, brief 363): while nothing in the awake chunks burns, smokes, flows, pools, dries or ages (`ValleyCellLook.Quiet`,
  `ValleyChemistry.Settled`) and for longer than sim.json's `settleTicks` nobody has stirred it or come into another chunk, play does not tick the world:
  only the grass's hour goes on, a chunk at a time (`OnlyTheGrassesHour`), and `world.Tick` waits. A new deed must go through `Touch`, which stirs it.
  `ValleyRestTests` holds the resting world against one ticked all along, cell for cell.
- **The wind** (I33, `ValleyWind`, which owns this and the embers): `Wind` is the wind over the isle (toward east, north, in m/s; `ValleyChemShown` hands in the sea's,
  `WindOverLand`). Before each tick `Blow` gives the core its wind (`world.Wind` for that tick, the core's 4 ways) on
  the wind's share of ticks (`WindyShare`), split between its east-west and north-south ways by how much it blows along
  each, counted (`WindShares`, owed in thousandths: no draw). **Never every tick** (I34, the user, 2026-12-06: "Ragged
  in all winds"): the share rises with the speed, half the ticks at `HalfWind` (4 m/s, rising evenly to it),
  then toward `MostShare` (70%) and never past it: 600 at 8 m/s, 633 at 12, 650 at 16. At every tick (8 m/s and more
  before I34) the downwind front ran a cell a tick and went smooth (out of line 2.2 cells at 8 m/s; 3.5 now, 3.3 at
  16; `AMeadowFireStaysRaggedInEveryWind`). A diagonal wind's two downwind sides measure 2.5 to 2.9 cells out of line
  at any speed, before I34 too (its front faces the corner, not a side). The core
  adds its `downwindBonus` to the catch of the cell downwind, so the front runs longer downwind (a light wind east,
  4 m/s: 72 cells east in a minute to 49 west; still, 45 and 49) and smoke drifts that way. A spell's own wind (more
  than one tick) is left alone.
- **Embers** (I36, the user, 2026-12-08: strong wind must push the fire further too): after I34 the reach downwind no
  longer rose past 8 m/s (72 cells east in a minute at 4 m/s, 75 at 8 and at 16), and a bigger downwind bonus runs the
  front smooth again (1.6 cells out of line at 8 m/s with the bonus doubled), so the wind throws embers instead. Before
  each tick, after `Blow`, `Throw` owes `EmberShare` thousandths (none at `EmberWind`, 4 m/s, or less, so the golden's
  3.6 m/s wind throws none; then `(speed - 4) / 72`: an ember every 18 ticks at 8 m/s, 9 at 12, 6 at 16); when one is
  owed it finds the downwind front (each line across the wind's furthest burning cell, in the awake chunks not
  settled), picks a line by the core's counted chance (`Below` on `FireSpread`: no draw, the dice' stream untouched)
  and lands the ember `EmberCells` (speed / 2 cells) to twice that ahead along the true wind, any direction, and up
  to half that across; it lights the grass or brush it falls on (`Apply`, not direct), a spot of its own that burns
  out and joins the front. A minute on the broad meadow, east: 72, 88, 119, 155 cells at 4, 8, 12, 16 m/s, 20, 38 and
  58 spots lit, 6 to 12 cells ahead of their front; the front out of line 4.1, 5.2, 8.0, 10.6; the diagonal at 12 m/s
  91 north, 98 east (`AStrongerWindDrivesTheFireFurtherDownwind`, `EmberShare`'s numbers in
  `EmbersFlyOnlyInAStrongWindMoreAndFurtherAsItRises`). `EmbersThrown`, `EmbersLit`, `EmbersAheadSum` and
  `EmbersPastTheHead` count them. A spell's own wind throws none.
- **The fire knows the slope** (#1621, experiment #1426; `UphillFire`): each tick, after the plan (so after `Blow` and
  `Throw`), every grass or brush cell above a burning one beside it is owed `Push` (990) thousandths times its rise over
  its run, times how readily it catches against plain grass (dry 1.43, lush 0.63; less while damp, so wet ground still
  holds a fire); at a thousand it is lit. No chance is drawn. Heights are the isle file's own (`cells.ground.HeightOf`,
  held once, no copy). A minute in calm air on a made hill at the mean hour: on the trial's six patches of grass 1.9 cells
  up for each one down at 10 degrees and 3.8 at 20, level on the flat; on two other seeds' grass 1.5 and 3.0 to 3.2 (the
  reach up is the same, 53 to 63 and 120 to 126 cells; their fires go further down). From the foot of the isle's 14 degree
  hill (cells 1232, 156): 66 cells up (39 before). The uphill front's out of line, by the ragged tests' sum: 3.3 to 4.2
  cells at 10 degrees (3.0 to 5.0 on the flat, some hills under 1), 9 to 11 at 20, much of that its pointed shape. Under about 7 degrees nothing changes, a grass cell burning
  too few ticks to owe a thousand, and a fire going down is not slowed (both the user's to rule on).
- **The fire knows the hour** (#1621, experiment #1427; `GrassWater`, `GrassByHour`): `GrassWater` is the water in the
  fine dead grass, in percent, a minute of the world's day at a time: the air's balance at `HomeHour` and `Where`, an hour
  behind, dew and fog (`FogWets`, 0.3 and up) toward 30, rain (`RainSoaks`, 0.1 and up) toward 35 in a quarter of the
  time. Its distance from the clear day's mean (15.2), in whole points of 300, is `ValleyCells.HourWetness`, added to every
  grass cell's `Wetness`: +4,200 at 06:00, 0 about 01:00 and 10:20, -2,100 at 16:00. An hour's rain is back under the mean
  1.4 hours after it stops. **The fog and rain are handed in** as `WeatherAgo`, a function of how many hours ago (0 now)
  giving the fog and the rain over the isle then, 0 to 1 each; none is a clear sky, as in play until #1622 fills it. It is
  asked for the last 8 hours when the valley is made or the hour jumps, so a player arriving after a night's fog finds wet
  grass, and once a minute of the world's day after. When the number moves, the unburnt grass of one awake chunk a tick, in
  turn round the isle, is made again; a waking chunk's before it is switched on. Grass grown back takes its place's kind
  then (the core grows it back plain). The same fire on the broad meadow burns 2.75 times the ground in two minutes at 16:00
  on a dry day as at 06:00 after fog, 1.65 in 4 m/s.
- **Their parts of a tick:** `Part.Climb` (four live chunks read, or 128 cells lit) and `Part.Grass` (one chunk made
  again); in a blaze on .NET 0.45 and 0.12 ms a tick, a part under 0.1 and 0.3 ms 99 times in 100 (a stopwatch round `StepOne`, 2026-12-23, 1,500
  ticks at 8 m/s from 06:00 to 16:00; the dearest single parts, 9.1 and 2.8 ms, are not explained, so measure them in a build). Each chemistry holds its own
  `ValleyCells` (`Own`), so two never share an hour. A test that wants the grass of before sets `HomeHour` to
  `ValleyChemistryTests.MeanHour()`; with none it is noon, a little dry.
- `ValleyChemistry`'s deeds (I26b): `Light(x, y)` (fire on the 3 x 3 round a cell), `Wet(x, y, reach, power)` (water on a
  round of cells), `DouseAll()` (water on every burning cell awake), `MeadowNear(x, y)` (the nearest cell whose 3 x 3 is
  all grass, within 40); a deed acts only on awake cells.
- `ValleyCellLook` (plain, I26b): each cell packed into four bytes (r burning, g wet, b scorched, a smoke) a chunk at a
  time. After each tick `Ticked()` marks the awake chunks live this tick or the last (the core's `LastLive`: something
  burning, smoking, flowing, cooling or growing in it), those a deed touched (`ValleyChemistry.Touched`) and those still
  drying (every 6 ticks); `LookSome(over)` packs the marked a chunk at a time until `over`, and hands on only the ones
  whose bytes moved; `Look()` is both, whole. (Before I32 it asked the core's chunk hashes, `RefreshChunkHashes`, which
  hashes every touched chunk at once, 2 to 5 ms a tick on .NET in a fire and all 729 on the first look, 0.3 s.) Wet is standing water on dry ground
  (128 and up, deeper more) or the damp it leaves (1 to 127, fading as it dries); the sea's, lakes' and rivers' own
  water is never wet ground. Scorched is the ash a burnt cell keeps (`FreshAsh` 200 rising to `Ash` 255 over `AshAfter`, 360 ticks, in six steps, so burnt ground goes from black char to grey ash, X44), or grass or brush burnt to dirt without it
  (170; 80 once green shoots come). It lists the burning and smoking cells by chunk (`PickBurning`, `PickSmoking`: a few
  at a time near the eye, by a stride that turns) and finds the fire's middle (`Middle`).
- `ValleyChemShown` (the Unity part, I26b; not built by the core; it draws its fire by `ValleyFlames`, `ValleyFireParts` and `ValleyFrontLights`): one a scene, made as a scene loads wherever the isle
  is handed in. **Only on the host or a lone player** (`Peers.Net`, I26c): a joiner makes, steps and draws nothing
  (logged once, "VALLEY CHEM a joiner: no world here"), and drops a world it made alone before joining; the host's
  characters are every player's place (`Crews.Shared`). Sending the cells to joiners is I27. It makes the chemistry on a worker when a player first comes within `MakesBeyond` (1,800 m; #1647, about 0.1 s, its
  file and the rules read again from StreamingAssets), its picture and its flames laid a part a frame (`Lay`), and begins it within 600 m of the isle's reach, then steps it 6 times a second of the game clock, a tick a part at a time within `StepBudgetMs` (3 ms) a frame, or `StepShare` (15%) of the last frame's
  time when frames are slow (so it keeps its 6 ticks a second at 10 frames a second; two builds on the Mac at 3 ms alone
  stepped 3 a second), but never more than `StepMostMs` (4 ms, I32: the worst frame inside its budget; at 10 frames a
  second that costs the pace, about 2 to 3 ticks a second on Mono), less `LookLeastMs` (0.5 ms) kept for the look (at most 2 ticks owed, the rest dropped; none while `Held`). A part
  starts only when the dearest of the last 16 of its kind (a slice's kind its stage) fits what is left, or nothing ran yet this frame (I32), so the
  frame's step stays inside its budget but for a part dearer than the budget alone. Its cost lines: `ValleyChemShown.Step`
  (all of it), inside it `.Plan`, `.Climb` (the uphill share), `.Wake` (unpacks and switches), `.Grass` (a chunk's grass made for the hour), `.CatchUp`, `.Begin` (the core's tick start) and
  `.Slice` (`Stages`, 11: the core's tick stages, `TickStageNumber`, a kind each); the
  look's packing, after it in what the step left (at least 0.5 ms), `ValleyChemShown.Look` with the players' places (`Crews.Shared`'s feet, else `Crews.Here`) and a measurer's
  `Watched` place as its characters. After each step the changed chunks are sent (24 a frame at most) into one texture
  of the whole isle, 1728 x 1728 RGBA32 (12 MB on the graphics card), each chunk a 64 x 64 upload copied into its place
  (`Graphics.CopyTexture`); `GroundCells` (`Scripts/World/`) sets it and its place for the drawing, and the ground
  (`Land.shader`) and its grass (`Grass.shader`) read it (`Scripts/Faces/Shaders/ValleyCells.hlsl`): burning ground
  aglow and flickering, scorched charred black with grey ash, wet darker and, where water stands, dark and glossy, the
  grass gone where the ground burnt and darker where wet; nothing changes where the texture is 0, and nothing at all
  until the chemistry is made. A sleeping chunk keeps what it last showed, so a frozen fire still glows. Every 0.1 s up
  to 70 cells on the fire's burning edge within 300 m of the eye get a flame tongue (`ValleyCellLook.PickEdge`, X43),
  the edge within `WallNear` (30 m) a wall of them (X43, X44), smoke rising off the line (`LineSmokes`, 3 a turn) and
  in columns; with no flame on the edge in view, `SmokesAtOnce` (5) smoking cells smoke. Up to `FrontLightsHeld` (3) spots on the front light the ground and grass (`FireLights`' slots, X32) and
  `FireLooks.Far` the sea, and one point light stands 3 m over the fire's middle (brighter and wider the more burns). The flame's and smoke's shaders come from
  `FireLooks` (`Scripts/World/`, filled by the village). **Heights:** the core's cells carry none (I26a gives every cell
  height 0), so its water knows no slope (water poured on a hillside does not run down it; the fire does, `UphillFire`), and the
  drawing stands the flames, smoke and light on the isle file's own heights (`IsleFileGround.HeightOf`); the texture is
  read by x and z, so it needs none.
- **Its Debug rows** (`MenuRows.Debug`, alone only, once the chemistry is made): "Light a fire here (the valley isle)"
  (5 m ahead of the player), "Wet the ground here" (a round of 5 cells, 6 of water each) and "Put the valley isle's
  fires out" (while something burns).
- **Its measurers:** the views take `cells=fire|wet|none@<east>:<north>:<seconds>` (`ViewList`, `ViewTaker`): the
  chemistry made fresh around the view's eye, a fire lit on the meadow nearest that place (metres from the isle's
  middle) or the ground wet there, run that many seconds at once and held still for the picture
  (`tools/views/near/valley-fire-views.txt`); with `front=<metres>` (X43) the eye is then stood that far before the
  fire's nearest burning edge on its unburnt side (one with more of the edge 12 to 16 m off it, so never a small spot fire), facing the way the edge within 6 m faces on the whole, looking at it (`ViewTaker.Front`, `ValleyCellLook.PickEdge`), so a
  view stays on the front however the fire ran (`tools/views/near/x43-fire-views.txt`). The bench's `valley-meadow`, `valley-fire` and `valley-blaze` (the landing's meadow seen
  from 40 m, before it is lit, 60 s and 300 s after, the fire left burning, in the fair wind, 8 m/s over the land),
  (I36: the same blaze in a 16 m/s wind, a `valley-gale` view with `ViewWeather.Fair(3.4286f, ...)` added for the
  measuring and not kept, cost the same a frame, 3.3 ms, its worst one frame 4.2 ms, a core slice), and `valley-wake` (I32: the chemistry made
  fresh and held through the settle, let go as the measuring starts, so the first wake is in the measured frames), only
  when named (`-bench-views`); each says how many times the valley stepped ("BENCH <view>: the valley stepped"). Two
  players: `node tools/make/net.mjs <folder> 90 local valley` (`NetValleyTest`: the host lights the landing's meadow, its
  cell hash must change; the joiner must have no world).
- **Its logs:** every 5 minutes of steps, "VALLEY CHEM step n (tick t): rng r (seed 1), dice sites 0; chunks awake, kept
  by fire (at most 24), cells burning" (the dice' stream must stay the seed); after a run ahead the same with the cell
  hash (the whole isle's, 0.26 s on .NET: not said in play since I32).
- **Warmth** (W22, D57; the study `docs/design/studies/temperature-and-ice.md`, section 5): `CellWarmth` (plain, and
  naming nothing of the game's, so another game may take it) reads one temperature a chunk in degrees from its host
  (`Func<int, int, double>`, the chunk's column and row). **Beside the core, not in it:** the core is the 5e game's, read
  only (its README), so the warmth is a pass of its own between ticks (`BetweenTicks`, in `ValleyChemistry.Plan`) over
  the core's public cells and counted chance, not a change to `World.Weather.cs`. Each awake chunk once in every `freezeEvery` ticks (24)
  of sim.json's snow, on its own turn (`CellWarmth.TurnOf`: about a 24th of them a tick, so the sweep is never one frame's 8.8 ms
  in the blaze, but 1.5 ms at worst), its thin water (1 or 2 of water; not other liquids) freezes below 0 and thaws above
  it, and snow and snowbanks melt above it, at the sim's `freezeChance` or `thawChance` (0.05) for every `PerDegrees`
  (5) off 0, never past 1, through the counted sites `freeze` and `melt`: by the wall before dawn (about -16 on the
  isle) 0.16 a pass, at home in the afternoon (about 32) 0.32. And while the world's own weather would snow and
  its awake chunks are on average `RainAbove` (1) or warmer, the snow's stretch is held as rain (the core's
  `WeatherSet`, as hard as the snow would be; let go when it turns cold or the snow ends; a weather a spell holds is
  left alone). The valley's own weather never acts, so only the freeze and thaw act on the isle today.
  `ValleyChemistry.DegreesOf(cx, cy)` is `Warmth.Air` at the chunk's middle as an island's ground, from `Where` (the
  isle's place, `IslandPlan.ValleyCentre`; a test stands it by the ice wall) and `HomeHour` (`ValleyChemShown` hands in
  `Warmth.HomeHour` each step). At home the isle is about 20 to 32 degrees (an island swings twice the sea's), so nothing freezes there. With no `CellWarmth`
  the core is as it was. Not yet: the core's own night freeze and dry-weather thaw still run where its weather acts
  (not on the valley), and folding the warmth into the core itself waits on a change to the 5e game's chem-core.
  Tests: `core/Tests.Valleychem/ValleyWarmthTests.cs`.
- Not here yet: sending the cells to joiners, torches, meteors, rain (I27), saving a burn (the isle comes back fresh on
  a reload). The core's own cuts came in chem-core 0.1.2 (I35, the
  report's section of 2026-12-07): the counted chance's prune a 64th a tick, the burning cells collected a slice at a
  time (the stage `Collect`), the catch-up a tick a part; the making is a worker's (`MadeAhead`; `ValleyChemShown.Make`, for
  the measurers, still does it all at once).

## As a module (R25)

- **Is:** `Boat.ValleyChem`, the module `valleychem` (`uses world landplan chemistry`): the first game assembly that
  names the chemistry's assemblies (`Chemistry`, `Chem.Land`).
- **Faces:** `ValleyChemShown.Instance` (its `Valley`, `Look`, `Watched`, `Held`, `Make`, `Step`, `RunAhead`, `Deed`,
  `Steps`, `Characters`, `Said`), named by the measurers and the two-player run (`Net/Runs/NetValleyTest`) only. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Light`, `Boat.Fire`, `Boat.Climate`, `Boat.LandPlan`, `Chemistry`, `Chem.Land` and
  `Boat.Analyzers`; it reaches the drawing through the world's faces (`GroundCells`, `FireLooks`) and the wind through `WindOverLand`.
- **Shaders:** none of its own (the cells' include is the world's, `Scripts/Faces/Shaders/ValleyCells.hlsl`, so the land and
  the look may read it). **Tests:** `core/Tests.Valleychem/ValleyChemistryTests.cs`, `ValleyCellLookTests.cs`, `ValleyWarmthTests.cs`, `UphillFireTests.cs` and `GrassWaterTests.cs` (the
  project `Tests.Valleychem`, which references `core/Chemistry`); no Unity tests. `core/World/World.csproj` compiles its
  plain files by name (`ValleyCells`, `ValleyChemistry`, `ValleyWind`, `ValleyCellLook`, `CellWarmth`, `UphillFire`, `GrassWater`, `GrassByHour`; not `ValleyChemShown`) and so references
  `core/Chemistry`.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs`,
  `dotnet test core/Tests.Valleychem` and its long test (`--settings core/Tests/long.runsettings`); a change to the
  drawing: `node tools/views/views.mjs tools/views/near/valley-fire-views.txt <folder>` and the bench's
  `valley-meadow,valley-fire,valley-blaze` (`-bench-views`); the host or joiners: `net.mjs ... valley`.
- **Gotchas:** the core's own world is `Chem.World`; the game's `World` wins a bare name in a file here, so name the
  core's by an alias (`using CellWorld = Chem.World;`). A test's first `Step` wakes 81 chunks and holds about 46 MB more
  (their cells unpacked with the ring round them). The core's `Chem` namespace is hidden by any member named `Chem`, so
  `ValleyChemShown` calls its world `Valley`; a constant named as a game type (`Standing`) makes the core's survey think
  the module uses that type's module.
