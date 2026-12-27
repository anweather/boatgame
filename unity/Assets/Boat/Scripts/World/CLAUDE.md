# The world (`Boat.World`)

The floor every other module stands on (T111, R17): the world's size and wrap, the one seeded hash (`Seeded`), the clock
(`GameClock`) and the cost lines (`Cost`), the player's settings and the game's folders, the crew's face (`Crews`,
`Shared`), the sounds asked for by name (`Sounds`), the chance moments, the city names, the menu's rows (`MenuRows`).
It is not the weather, the sea or anything drawn: only what everything may use.

- **Faces:** `Crews` and `Shared` (who is here, who is shared; the player fills them), `Hums` (a person's murmur, answered by the sound), `PlacesTold` (what an island is called, filled by the chart), `Sounds` (a sound by name, the sound
  module answers), `MenuRows` (a module adds its row, the menu reads them), the hull's water contract (`WaterFaces.cs`, R29: `IWaterSurface`,
  `IBreakingWater`, a gale's `BreakingWater`; the sea answers it, `HullWater` asks it), the home lane's city (`LaneFaces.cs`, R35:
  `INearestCity`; the made islands' `NearestCity` answers it, `HomeLane` asks it), the fire's looks (`FireLooks`, I26b: the
  flame's and smoke's shaders, the village hands them in, the valley isle's chemistry asks), the chemistry's cells on the
  ground (`GroundCells`, I26b: the one writer of the cells' texture and its place into the drawing; the valley isle's
  chemistry shows them, the ground and the grass read them), the wind over the land (`WindOverLand`, I33: the sea's wind,
  filled by `SeaFacesFilled`; the valley isle's chemistry asks, its fire running downwind), the rogue waves
  running (`FreakWaves.Running` and `RaiseAgain`, #1582: the meteors' module fills them, the menu saves and loads through them).
- **Whales (#1502):** `GreatBacks` (a harpoon asks whether it struck a great creature; life answers), `WhaleHeard` (their sounds' names, loudness and lateness), `Shared.WhaleTurnedTold` and `WhaleStruckTold` (the network tells, life hears).
- **Shores told of (`-somebody-knows`):** `ShoresKept` (the crew's book as text, for the save), `ViewSeats` (the seats at the views, for the sailor), `Shared.ShoresTold` and `ShoreDone` (the network tells, the crossing hears).
- **Dark places (`-dark-places`):** `DarkPlaces` (a cave, a home, the ship give their box of laid light), `DarkPlacesShown` (hands the nearest to the shaders), `LaidLight`, `EyeOpens`, `HandLamps`, `SunBeam`: `unity/docs/dark-places.md`.
- **May reference:** nothing but `Boat.Analyzers`. Everything references it, so a change to its public face recompiles every
  assembly.
- **Shaders:** `Shaders/KitIndoors.hlsl` (the rooms' light, which the material library's `Kit.shader` and the boats' `Sail.shader` reach by
  a relative include); `Shaders/ValleyCells.hlsl` (I26b: the valley isle's cells as `Land.shader` and `Grass.shader` draw
  them, from what `GroundCells` sets; nothing where they are 0 or none are set); `Shaders/LampHeld.hlsl` (459, `LampHeld`: a fire's or a lamp's light close by rises
  only slowly past a strength, so nothing beside one is burnt to white; every shader that adds a lamp asks it); `Shaders/FireLight.hlsl` (X32, `FireLights`: up
  to `Slots` (8) fires' light on the ground, its grass and the smoke); the ground reads no light of Unity's, so whoever hangs a lamp names it once, `GroundLampsLit.Hang(light)`, and the nearest have the slots no fire near needs, as strong as the paving beside is lit (`GroundLamps`; in a city hung with `GroundLamps.FittedTo`, so a lawn is seen no brighter than a dark paving beside it); `Shaders/GroundShade.hlsl` (X46, `GroundShade`: the
  screen's ambient occlusion on the ground's and the grass's sky light); `Shaders/EffectClock.hlsl` (X49: the effects' clock,
  wrapped before it becomes a float); `Shaders/SkyOpen.hlsl` (#1536: how open the ground is to the sky). **Tests:** `core/Tests.World/` (`SeededTests`, `UnityMathTests`, `CostTests`, `WarmthTests`, `IceMeltTests`, `FireHeatTests`, `HomePlaceTests`, `SharedRolesTests` (who a machine plays as, #1385), the save folder, stand-ins, levels, doors); its Unity tests in `Tests/`, its own test assembly `Boat.World.Tests` (R26): `ClockAsksTests`, `SettingsTests`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run` (a world change picks most projects), the lint, `node
  tools/make/compile.mjs`; the quick scripted run (`node tools/check/tour.mjs quick`) when the clock, the hash or the wrap moves.
- **Everything new is the game (`AllNew`, D66):** a player's build starts as if `-all-new` were typed (`AllNew.Started`, `TheNormalGame`); `-not <part>` leaves one out, `-nothing-new` gives the game of before. The Editor and the core have the game of before unless `-all-new` is typed. A new part: its line in `AllNew.Parts`, its switch in `CommandLine.Switches` ("on (D66); -not ...") and its place in `SameWorld`.
- **Two friends in one world (`SameWorld`):** the one list that sorts every switch: `Same` (the world, its people, what things do or where they stand:
  compared when a friend joins), `TheHosts` (the host's, given to whoever joins: the made islands, the pace), `Picture`, `MyOwn`, `Shorthand`, and the tools' by
  their owner (`measure`, `net`). **A new switch goes into one of them** (without its dash); `SameWorldTests.EverySwitchIsSortedInOnePlace` fails until it does.
  It also says in plain words what differs and makes the command line of a game started again as the host's was.
- **The command line (`CommandLine`, R43):** the one place the game reads it (`CommandLine.Given`, `CommandLine.Has`, a switch's number by `CommandLine.Strength`, a look's by `AllLooks.Strength`, on with no switch since D65), and the
  table of every command-line switch with its owner (a module of the map), its default and its experiment's issue. A new
  switch is a row there; the lint's `switch` rule (`tools/work/rules/switches.mjs`) fails a switch read and not listed, a
  listed one nothing reads, and a read of the command line anywhere else. The weather's settings are one row: each kind of
  weather declares its own (`WeatherSetting`).
- **The chance moments from a bag (experiment #1341, off by default):** `-chance-bag` (`ChanceBag`) raises each kind's odds
  after every sign that passed harmless, from a lower start held to today's strikes; the book counts them
  (`ChanceBook.Harmless`): the bite's in `ChanceShared.bitesHarmless`, sent with the chance message and saved (version 31),
  ready to turn on; the other kinds' are the book's own. Off, every draw is today's (`core/Tests.Save/ChanceBagTests.cs`). The answer:
  `docs/research/experiments/1341-chance-signs/README.md`.
- **The cost lines (`Cost`) count the main thread only** (B469): `Cost.Of` on another thread (a great city's fronts are laid on
  a worker) is a scope that counts nothing and adds no name, so a worker's time is never blamed on a frame and the tables
  are written from one thread; the main thread is the one `CountThisThread` names (Unity's start and the Editor's load).
- **Gotchas:** a number from the seed comes from `Seeded`, never a new hash, and a replaced variant keeps its old copy in
  `SeededTests`; tell the time by `GameClock`, never Unity's `Time` (the lint); nothing here may name a type above it.
- **The settings (`Settings`):** `Sound` and `Voices` 0..1 (the voices on top of the world's sound), `Mouse` and `Pad`
  0.25..3 times `Sailor`'s turning, `Width` and `Height` 0 by 0 for the screen's own size, `Detail` 0 low (drawn at three
  quarters and scaled up), 1 normal, 2 high (the clouds traced whole every frame), `Fov` the view's height in degrees.
  A size given on the command line (`SizeGiven`, the tools') and `-detail` (the benchmark's) are not kept;
  `-settings-window <w> <h>` is kept as the menu would keep it (a test). `Settings.Keys` names every key it keeps, for a
  test that must leave PlayerPrefs as it found them.
- **The world's warmth (`Warmth`, W09, D57):** the air's and the sea's temperature in degrees, a pure sum every module may
  read and nothing stores. `Warmth.At(place, homeHour, ground, cloud, height, declination)` gives both (`Air` and `Sea`
  alone too); `homeHour` is home's hour from the sky's pace (`pace.HourAt(world, 0)`), the place's own hour worked out
  inside (`LocalHour`: an hour later for every 10 km east). `ground` is `Sea`, `Island` (twice the sea's day swing) or
  `Sand` (2.2 times, a degree cooler on average); `cloud` 0..1 halves the swing when whole; `height` in metres, 0.65
  degrees colder a 100 m. `Latitude(y)` and `SunAtNoon(y, declination)` are the sun's (home 15, the wall 60, the sand
  coast 0); `DailyMean(y)` is the biome's share. The rows are the study's table (`docs/design/studies/temperature-and-ice.md`,
  section 3), by km south of the ice wall's line (`WallLine`, the far view's `IceWall.Line`; a test in `Tests.Far` holds
  them together); home's row sits at home's own place, so home reads 29 at 14 h and 23 at 5 h exactly. `declination` is
  0 until there are seasons. Home's hour for a module that does not use the sky: `Warmth.HomeHour` (the game hands it in,
  `HomeHourNow`, from the sky's pace in `Play/SeaFacesFilled`; noon until then). Read by the valley isle's chemistry
  (W22, `ValleyChem/CellWarmth`). Tests: `core/Tests.World/WarmthTests.cs`.
- **The melt rule (`IceMelt`, `IceBody`, W10, D57):** a body of ice (`IceBody`: its size in metres, across, up and along;
  its `Packing`, bare, covered, below deck, straw or sawdust; `Afloat` or lying on something, which keeps its bottom) is
  worn back the same at every open face. `IceMelt.FaceWearAt(place, homeHour, inWater, packing, ground, cloud, shaded,
  height)` is that wear in metres a game day at a moment, from `Warmth`: the air above freezing (20 W a degree), the sea
  where the ice is in it instead (300), the sun under a clear sky while the air is above freezing (100 times the sine of
  the noon sun), divided by the packing (1, 3, 4, 15, 40). `IceMelt.Step(body, place, homeHour, gameDays, ...)` steps a body
  (a game minute is `1.0 / 1440`); `body.After(wear, gameDays)` wears it in one sum while the wear stays the same, and many
  small steps add up to it. `Life(wear)` is the game days left, `Mass` in kg, `Surface` its open faces,
  `MeltwaterLitres(after)` and `MeltwaterPerSecond(wear)` what runs off (a kilogram a litre). The study's worked examples
  are its tests (`core/Tests.World/IceMeltTests.cs`): a bare metre block at home lasts about an hour of play. Read
  by the ice handled as cargo (below).
- **Ice as cargo (W24, D57), its plain half; nothing in play calls it yet:** `IceLump` is ice as it is handled (a block in the
  hands, 0.3 m and 25 kg, `HandSide`; or a stack): the body as laid and its wear as a double, so a frame's wear is never lost
  (keep it so: a float on a 4 m stack drops it). `IceStack` is what one bay holds (`IceBay`: where, its room, below deck or not, whether it
  drains to the bilge): `Add` and `Take` blocks (the mass kept, one stack twice as wide as high), `Pack` and `Unpack` straw (a
  bale 0.2 m³, 10 kg) or sawdust (a sack 0.1 m³, 20 kg), `Cover` with a cloth, `Step(weather, seconds)` the litres melted.
  `Packing` is worked out: straw and sawdust count only with enough of it (`Needs`) under a deck or a cover. `IceWeather` is the
  place, home's hour, cloud, ground and height handed to a step. `IceSigns` reads the signs off the ice: `Rounding` 0..1, `Of` (still, drips,
  trickles, runs), `PuddleRadius`. `IceKeeps` is fish on ice (a quarter of the pace, half the fish's weight of ice). `IceSaved` and
  `IceTakenSaved` are its records in the save. Tests: `core/Tests.World/IceStackTests.cs`. The rest: `../Ice/` (gathering),
  `../BoatPlan/Stowage.cs`, `../Boats/IceAboard.cs`, `../Goals/IceTrade.cs`.
- **The fire's shared sums:** `FireHeat` (X36, X41: a heat 0..1 as a colour and a brightness; `Light` the linear light a
  glow is judged on), `FlameLife` (X34: a flame born whole and only shrinking as it rises), `FireOption` (the
  game's one fire, X40's B, the baked flipbook; the others and `-fire` went with R39), `FireLights` (X32: the slots of `FireLight.hlsl`), `FireLooks`.
- **The ground's shade (`GroundShade`, X46):** on by default, the occlusion radius 0.8 m; `-no-ground-shade` leaves it
  off to measure it.
- **A mesh's main-memory copy (`MeshCopies`, X50, experiment #1278):** `LetGo(root, kept)` lets go (`Mesh.UploadMeshData(true)`) of every mesh on a `MeshFilter` under the root that no `MeshCollider` under it uses, none in `kept` and none marked `Rewritten` (a mesh a script writes again, as the city's window panes); a let-go mesh can be drawn and its counts read, but not its vertices, nor be baked for a collider or combined. Called when an island is raised (`Islands.Later`, its steps' `Solids` kept) and when a great city is laid (`CityScene.Done`, `CopiesLetGo`).
- **Nothing on the frame's thread past 2 ms (#1647):** what a mesh or a picture needs is worked out on `LowWork`; what only the frame may do is cut in steps:
  `TurnsAhead` (named things, a step a call, the wanted one first), `FrameTurn` (a share of a frame for an iterator), `HandedOver` (0.35 ms a megabyte handed to
  the card, by the ice wall's measured hand-over; slices). A new thing handed over gets its bytes a step in a `...HandedOverTests` (people, ice, islands have theirs), which
  fails past 2 ms. The log's last line names the session's longest frame (`Play/LongestFrame`). Each stop over 100 ms has a `STOP` line as it happens
  (`Play/StopsSaid`, `unity/docs/first-met.md`).
- **Work that may wait (`LowWork`, T83):** the island maker's work (`MadeIslands`' maker and its preparing, `Islands.Make`
  and its steps made ahead, the colliders baked, a cliff's rocks, the ground's areas, the home made ahead, the far shapes, the
  reef's looks) runs on `LowWork.Run`, its own threads (the machine's cores less two, at least three), in play below the
  game's priority (`LowWork.Below`, set as play begins by `Islands`; out of play, the core's tests and the Editor's, the usual
  priority: below it, the long tests run side by side starved the island maker past their limits), and its loops on `LowWork.For` (the calling thread and whichever of those threads are free take its pieces in
  turn, and it waits only for pieces already begun, so a loop on the main thread is never held behind queued work; .NET's own
  `Parallel.For` sends its pieces to the shared pool whatever thread calls it, and given another scheduler waits for every
  piece it queued: a build hung so). On the shared pool it took every core at the game's own priority while an
  island was made, and the main thread's physics step and the engine's workers waited for a time slice: single physics steps
  of 15 to 99 ms with our hulls' sums 1 to 3 ms of them, 20 to 28 a round sailing in to the city and the gorge island (T83),
  and the waits on the screen T81 counted (the render thread waiting the same way). A task waited for before it starts runs on
  the waiting thread. New work of the same kind goes there too; `Task.Run` is for work the game waits on at once.
- **`Cost.Report`:** each name's milliseconds a frame since the last report, dearest first; it starts the count again.
- **Doc:** `../../../../docs/game-clock.md`; the assemblies: `../../../../../docs/design/MODULES.md`.
- **The light through a leaf (#1122, on since D65):** `-leaf-light [s]` (`LeafLight.cs`, plain, `core/Tests.World/LeafLightTests.cs`, which also holds the shader's numbers to these;
  `LeafLightShown` writes `_LeafLight` from `Sky`'s true sun). `Shaders/LeafLight.hlsl` is the one file every shader of a leaf includes (`ForestTree`, `Palm` and `PalmStand` by `PalmLeaf.hlsl`,
  `Grass`, `Land` for the meadow past the blades, `Kit` for the flame tree). What it adds is nothing at all looking away from the sun by day. `Shaders/LeafShadow.hlsl` keeps the shadow URP's
  lighting looked up, so a leaf URP lights never reads the shadow map twice: include it before URP's lighting. Why plants were black at dusk: once the sun is down a face turned down gets a tenth of the
  sky's light a face turned up does, and nothing came through; and `_FootLight`, the shade under a wood by day, cut it again. A leaf now takes the sky behind it and `LeafSkyShare`, from the sun 3 degrees up to 2 under.

## Whoever is saved where nothing will be (`FairPlace`)

A place that is not there when the save is opened (a basket on its way, a beam, the bell) says where they stand instead: `FairPlace.Knows`, asked by the save for everybody ashore; `Loaded` says a save was opened.
**What friends see together goes by `GameClock.Now`** (the host's), never `GameClock.Time` (this game's own since it began): alone they are the same number, so only two machines show the fault.
