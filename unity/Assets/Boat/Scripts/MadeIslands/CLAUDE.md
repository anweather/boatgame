# The island maker's islands in play (`Boat.MadeIslands`)

The island maker's game-facing files (R18): the made islands handed to the islands' plan (`MadeIslands`,
`MadeIslandsInPlay`), their growth (`Growth`), the nearest great city (`NearestCity`, handed to `HomeLane` by `HomeLaneFilled` as the game
loads, R35); the valley isle's dress (`ValleyIsleDress`, I23: its biome, nature, looks outside the valley and a site in each of the user's five circles) and its hand-in as the game loads (`ValleyIsleInPlay`, I24); the near isle's hand-in (`NearIsleHanded`) with its village laid on it (`NearIsleLaid`, `NearIslePalms`, #1571, behind `-near-isle`) and the Evening Door's (`EveningDoorHanded`, #1625, `-evening-door-rock`); the ground a settlement's maker is handed from the home island's plan (`PlannedSettlementGround`, an `ISettlementGround`, C162; `core/Tests.Islandmaker/SettlementGroundTests`). It is not the island maker (`../IslandMaker/`, which knows nothing of the game) and counts as the `islandmaker` module.

- **The valley isle's five places** (#1557): `ValleyIslePlaces.Of(dress)` lays each of the dress's places, built (`SitePlaces`):
  `all` (`PlacedSite`: its place, `at`, `yaw`, `level`, `Corner`, `Turn`), `Ground` (the dressed ground with their pads in
  it, to hand in as `IslandWorld.ValleyGround`), `KeepsOff(local)` (no grass, plants, trees or rocks). The mine is set to
  the isle's drawn grid (`GridStep`, 4 m), so its cut is one cell wide. Not in play yet (#1570).

- **What broken cliffs leave alone** (#1660): `CliffsKept.Of` (a made island) and `OfHome`, and `RockOf(biome)`, for `../LandPlan/BrokenCliffs`; `CliffsAnswered` hands them, the rock and the colours over as the game loads.
  A later river's water and a metre beside it are left too (679): the ground under it still tells only the streams the island was made with.
- **The ordinary islands' homes** (`HomesLand`, behind `-island-homes`): an island's places laid on its own drawn grid as it is made whole
  (`MadeIslands.Make`), their pads worked into its ground, handed to its plan as its `made`, `laid` and `bare`. `HomesLandTests`.
- **The own shape from afar (#1672):** the worker's first step for an island: its recipe's ground on `FarPoints` (96) a
  side, once its top could stand over the horizon (`SeenFrom`), nearest first with the coarse (12 km) and whole (5 km)
  steps. It hangs on the outline (`IslandPlan.own`) and only the far view reads it: to all else the island is still an
  outline. Dropped when the coarse island is there, and past `SeenLetGoTimes` the distance it is seen from. An island
  whose biome has a `dark` look (the white ones) is darkened at its foot and in patches from afar (`Darkened`).
- **Faces:** none of its own; it fills the islands' plan's `IIslandSource` and the world's `INearestCity` (`HomeLaneFilled`).
- **Trade ships** (#1558): `MadeIslands.TradersNear(seed, at, within, time, into)`; the ways are laid as a seed's world is.
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Leaves`, `Boat.Fire`, `Boat.Climate`, `Boat.LandPlan`, `Boat.Paths`, `Boat.IslandMaker`.
- **Every outline is worked out ahead (627):** measuring one asks 1,024 heights, so a new square of the sea or a jump held the picture (27 and 122 ms in .NET). Once a world is laid the workers make them all, nearest first (`OutlinesAhead`,
  out of sight's lane); an island let go keeps its own. Asked for before its turn it is measured where it is asked, as before. `core/Tests.Landplan/OutlinesAheadTests`.
- **Shaders:** none. **Tests:** the islands' plan's and the island maker's projects (`core/Tests.Landplan/MadeIslands*Tests`, `core/Tests.Integration.Islands/MadeIslandsOutlineSeenTests`,
  `core/Tests.Islandmaker/`); its Unity tests in `Tests/`, its own test assembly `Boat.MadeIslands.Tests` (R26): `HomeLaneFoundTests`.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs`, the quick scripted run's hash.
- **Gotchas:** a made island's numbers come from the seed through the plan; nothing here may be named by the island maker.
- **Doc:** `../IslandMaker/CLAUDE.md`, `../../../../docs/islands-and-land.md`.

- **Planted islands** (#202, `-island-plants`): `IslandPlantsHanded.Fill` hands an ordinary island its `PlantedIsland` (ways,
  landings, sites, the footpath from `IslandGrowth`'s trail, smoothed and left out within 2.4 m of an own way) and
  `MadeGround` its `covers` and `trodden`. Cities and kinds with no rules get none. `IslandPlan.planted` is a property, not
  a field, so `RaisedTheSameTests`' digests (public fields) stand. Tests `core/Tests.Integration.Islands/IslandPlantsTests`.
- **The islands cut in two** (brief 421, `-cut-isles`, off): `CutIsles/`: `CutIsle` (the shape by seed and the cut's bearing: every opening a void with a wall and a floor; `Rock` the solid they leave,
  `Ground` what the height map holds), `CutIsleWalls` (the numbers to turn: the bend, how wide the cut is at each height, skirts, valleys, the beach), `CutPlaces` (two a world, north and south of home), `CutLand` (biome and shape),
  `CutWind` and `CutHeard` (the wind, the swell and the echo between the walls). Handed in by `CutIslesHanded` beside the spires (`IslandWorld.StandBeside`, `RockHanded.AlsoBeside`), skinned by `CutCliffs` through
  `SolidPiece` (the spires' own piece maker, shared), far off `CutFar`. The sea asks the wind through `WindTurned` (`City/Game/CutWindInPlay`). Its layers dip by 0.09 to the east because `PeakRock.hlsl` paints its beds so.
  Tests `CutIsleTests`, `CutWindTests`, `CutPlacesTests` (`core/Tests.Islandmaker/`), the way up `core/Tests.Measure/CutIsleWalkedTests`. Its page: `../../../../../docs/design/studies/an-island-cut-in-two/README.md`.
- **Two new kinds in one world** (`-sleeping-hill`, `-spire-isles`, `-stem-isles`, `-cut-isles`, `-pool-isles` together): `KindsApart` places them all in one order, 60 km from each other and out of sight of home, first one of each kind; one kind alone keeps its own places. A new kind: a flag in `NewKinds`, its list, a line in the order. Test `KindsApartTests`.
- **What grows on the valley isle** (#1770, with both `-river-to-follow` and `-worn-valley`): `ValleyLife` (in four files: the fields and the kinds of growth, `Stood`, `Tracks`,
  `Cover` the ground's colours), handed over by `ValleyPlanted` as `IslandWorld.ValleyPlanted`. What stands by the river has its own `foot` (`LivingStood.footed`), for the drawn grid of 4 m
  is up to a metre off beside a bank. The river's own plants keep its first metres (`OwnBand`).
- **The valley isle's river** (#1756, `-river-to-follow`, off): `ValleyIsleDress.HandIn(world, folder, river)` wraps the isle's ground in a `RiverGround`; the river itself is `../LandPlan/Rivers/ValleyRiver`.
- **The ordinary islands' rivers** (#1756, the same switch, `MadeIslands.rivered`): `IslandRivers` hands each island's longest streams to `RiverRules`, from below a cliff to the sea, and wraps its ground; ask for the `MadeGround` under it by `HomesLand.Under`, never by a cast. `ashorelaid.dll river-worlds <folder> <seed> ...` says what comes of it in a world.
- **Which island first** (brief 561): `MadeIslands`' worker and `Islands.BeginInTurn` ask the same rule, `../LandPlan/WhoComesFirst` (the nearest shore, ahead before astern, the one stood on before all).
  What is near is `LowWork.First` with all it asks for; a second worker (`HelpTheNear`) takes what is near while the first is in a long job; on a machine with fewer than six low threads what lies farther
  waits until the nearer is made (`IslandWorld.Unmade`, `IslandWorld.ForTwo`). With nothing else to do the nearest city not yet kept is settled into its file (`SettledAhead`): 9 s made, 0.2 s read back.
  How long each stage took is `StagesOf`, in the log by `TookSaid`; measured by `ashorelaid.dll stand-steps`, `stand-play`, `stand-held` (`../../../../../docs/research/speed/stands-sooner/README.md`).
