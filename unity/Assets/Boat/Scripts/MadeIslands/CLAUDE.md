# The island maker's islands in play (`Boat.MadeIslands`)

The island maker's game-facing files (R18): the made islands handed to the islands' plan (`MadeIslands`,
`MadeIslandsInPlay`), their growth (`Growth`), the nearest great city (`NearestCity`, handed to `HomeLane` by `HomeLaneFilled` as the game
loads, R35); the valley isle's dress (`ValleyIsleDress`, I23: its biome, nature, looks outside the valley and a site in each of the user's five circles) and its hand-in as the game loads (`ValleyIsleInPlay`, I24); the near isle's hand-in (`NearIsleHanded`) with its village laid on it (`NearIsleLaid`, `NearIslePalms`, #1571, behind `-near-isle`) and the Evening Door's (`EveningDoorHanded`, #1625, `-evening-door-rock`); the ground a settlement's maker is handed from the home island's plan (`PlannedSettlementGround`, an `ISettlementGround`, C162; `core/Tests.Islandmaker/SettlementGroundTests`). It is not the island maker (`../IslandMaker/`, which knows nothing of the game) and counts as the `islandmaker` module.

- **The valley isle's five places** (#1557): `ValleyIslePlaces.Of(dress)` lays each of the dress's places, built (`SitePlaces`):
  `all` (`PlacedSite`: its place, `at`, `yaw`, `level`, `Corner`, `Turn`), `Ground` (the dressed ground with their pads in
  it, to hand in as `IslandWorld.ValleyGround`), `KeepsOff(local)` (no grass, plants, trees or rocks). The mine is set to
  the isle's drawn grid (`GridStep`, 4 m), so its cut is one cell wide. Not in play yet (#1570).

- **What broken cliffs leave alone** (#1660): `CliffsKept.Of` (a made island) and `OfHome`, and `RockOf(biome)`, for `../LandPlan/BrokenCliffs`; `CliffsAnswered` hands them, the rock and the colours over as the game loads.
- **The ordinary islands' homes** (`HomesLand`, behind `-island-homes`): an island's places laid on its own drawn grid as it is made whole
  (`MadeIslands.Make`), their pads worked into its ground, handed to its plan as its `made`, `laid` and `bare`. `HomesLandTests`.
- **The own shape from afar (#1672):** the worker's first step for an island: its recipe's ground on `FarPoints` (96) a
  side, once its top could stand over the horizon (`SeenFrom`), nearest first with the coarse (12 km) and whole (5 km)
  steps. It hangs on the outline (`IslandPlan.own`) and only the far view reads it: to all else the island is still an
  outline. Dropped when the coarse island is there, and past `SeenLetGoTimes` the distance it is seen from. An island
  whose biome has a `dark` look (the white ones) is darkened at its foot and in patches from afar (`Darkened`).
- **Faces:** none of its own; it fills the islands' plan's `IIslandSource` and the world's `INearestCity` (`HomeLaneFilled`).
- **Trade ships** (#1558): `MadeIslands.TradersNear(seed, at, within, time, into)`; the ways are laid as a seed's world is.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Paths`, `Boat.IslandMaker`.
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
  `CutWind` and `CutHeard` (the wind, the swell and the echo between the walls). Handed in by `CutIslesHanded` beside the spires (`IslandWorld.StandCuts`, `RockHanded.AndBeside`), skinned by `CutCliffs` through
  `SolidPiece` (the spires' own piece maker, shared), far off `CutFar`. The sea asks the wind through `WindTurned` (`City/Game/CutWindInPlay`). Its layers dip by 0.09 to the east because `PeakRock.hlsl` paints its beds so.
  Tests `CutIsleTests`, `CutWindTests`, `CutPlacesTests` (`core/Tests.Islandmaker/`), the way up `core/Tests.Measure/CutIsleWalkedTests`. Its page: `../../../../../docs/design/studies/an-island-cut-in-two/README.md`.
- **The ring with one gap** (brief 440, `-ring-isles`, off): `RingIsles/`: `RingIsle` (the numbers by seed and by the side the storms come from: the rim's teeth, shore and lagoon as tables by bearing, the gap's and the way's lines), `RingIsleRock` (`Rock` the solid,
  `Ground` the floors and a core inside the rock), `RingShelter` (the overhang), `RingPlaces` (one a world), `RingLand` (biome and shape), `RingWind` (what is left of the wind, the claws; in metres a second, as the sea asks), `RingSwell` (the gap, the lagoon, the rock in the mouth),
  `RingFalls`, `RingHeard`, `WaitedMark` and `WaitedWall` (the scratched boats; the crews' own in the save's `waited` through `World/WaitedKept`), `RingWallsPacked` (the rim as `Sea/Shaders/SeaWalls.hlsl` mirrors it, under the cut's own keyword `SEA_WALLS`). Handed in by `RingIslesHanded` (`IslandWorld.StandRings`).
  What it shares with the cut is in `SolidCliffs` (the rock as an isle streams it, `SolidChunks`) and `SolidFar` (the far shape); a third such island needs only its solid, its look and where it is fine. Tests `RingIsleTests`, `RingWindTests`, `RingPlacesTests`, `WaitedWallTests` (`core/Tests.Islandmaker/`), the way
  `core/Tests.Measure/RingIsleWalkedTests`. Its page: `../../../../../docs/design/studies/an-island-with-one-gap/README.md`.
