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
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Leaves`, `Boat.Fire`, `Boat.Climate`, `Boat.LandPlan`, `Boat.Paths`, `Boat.IslandMaker`.
- **Shaders:** none. **Tests:** the islands' plan's and the island maker's projects (`core/Tests.Landplan/MadeIslands*Tests`, `core/Tests.Integration.Islands/MadeIslandsOutlineSeenTests`,
  `core/Tests.Islandmaker/`); its Unity tests in `Tests/`, its own test assembly `Boat.MadeIslands.Tests` (R26): `HomeLaneFoundTests`.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs`, the quick scripted run's hash.
- **Gotchas:** a made island's numbers come from the seed through the plan; nothing here may be named by the island maker.
- **Doc:** `../IslandMaker/CLAUDE.md`, `../../../../docs/islands-and-land.md`.

- **Planted islands** (#202, `-island-plants`): `IslandPlantsHanded.Fill` hands an ordinary island its `PlantedIsland` (ways,
  landings, sites, the footpath from `IslandGrowth`'s trail, smoothed and left out within 2.4 m of an own way) and
  `MadeGround` its `covers` and `trodden`. Cities and kinds with no rules get none. `IslandPlan.planted` is a property, not
  a field, so `RaisedTheSameTests`' digests (public fields) stand. Tests `core/Tests.Integration.Islands/IslandPlantsTests`.
