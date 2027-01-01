# The island maker: islands from recipes and biomes (D26)

## As a module (R25)

- **Is:** `Boat.IslandMaker` (T111): islands from recipes and biomes, and the great cities' plans (`City/`), knowing nothing of the game. Its game-facing files are `../MadeIslands/` (`Boat.MadeIslands`).
- **Faces:** none: the game takes its islands through `../MadeIslands/`. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.LandPlan`, `Boat.Leaves`, `Boat.Light`, `Boat.Fire`, `Boat.Climate`, `Boat.Paths` (the worn paths it hands), `Boat.Materials` (M04: each city look is the material library's, in its kind or under its city's layer, `CityLooks`), `Boat.CityKindFaces`, `Boat.Kit` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none (the city's are in `../City/Game/Shaders/`). **Tests:** `core/Tests.Islandmaker/` (quick ones on plain made-up ground for what the long ones hold on whole islands: `WaysOnPlainGroundTests`, `CityEarthTests`, `WorldClimateTests`, `CityStreetRulesTests`; `MadeIslandStepsCostTests`, `IslandGrowthTests` and `MadeIslandsAsChartedTests` among them, the Editor's until #1548); none in Unity. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; `dotnet run --project core/Islands -c Release -- <census|sheet|city ...>` (`../../../../../tools/CLAUDE.md`). The rest of this file is its detail and its gotchas.

Plain C# built in the core (`core/World/World.csproj` takes every file here), and in Unity its own assembly,
`Boat.IslandMaker` (T111), which uses `Boat.World` (`../World/`: `World`, `Seeded`) and the assemblies above: the files that face the
game (`MadeIslands`, `MadeGround` in it, `Growth`, `NearestCity`, `MadeIslandsInPlay`, the valley isle's) are in `../MadeIslands/`, still
this module's (`tools/work/modules.txt`), in their own assembly, `Boat.MadeIslands`. Tested in
`core/Tests.Islandmaker/IslandMakerTests.cs`, drawn by `core/Islands`. The game's made islands and cities come only behind the switch (I07, below); otherwise the islands in play are `IslandPlan`'s
kinds, with the starting village laid from `City/HomeVillage/` (`HomeVillageLaid`) in every game.

## Its face

- **Which file a city's step is in** (#1699): `CityLayouts` holds only the order. Roads `CityRoads`, `CityPatterns` (each theme's shape), `CityForks`,
  `CityStreetEnds`, `CityKnits`; the ground they take `CityWork` over `CityCells`; buildings `CityGreatGround`, `CityTrades`, `CitySpots`, `CityHousing`, `CityYardHomes`,
  `CityStandings`, `CityWorkshops`, `CityLandings`; put right again `CityFronting`, `CityRehoused`, `CityPlotRules`, `CityRowFill`, `CityOnTheBeds`; named and
  furnished `CityWords`, `CityFurnishing`; meetings `CityMeetings`, `CityPlaces`, `CitySquares` (`CitySquareFit`, `CitySquareStreets`, `CitySquareFronts`); joins `CityJoins`, `CityMending`,
  `CitySquareEnds`, `CityHooks`, `CityCornersInside`; the wall `CityWalls` (its order), then `CityWall*`, `CityLandGate` and `CityWatchtowers`; the land round it `Hinterland`,
  `HinterlandMaker`, `HinterlandVillages`, `HinterlandFields`, `HinterlandShares`.
- **Where a people's kit is** (#1699): the great city's `<People>Kit` (bone, chalk, hulks, salt, giant) is its catalog and
  names, kind by kind, the `<People>City...` file that makes it (`BoneCityHouses`, `ChalkCityWorks`, `HulkCityHulls`); what
  they share is `...CityParts`. Its landing quarter's `...LandingKit`/`...QuarterKit` and `...Works` call one file a subject
  (`BoneTownQuay`, `ChalkStreets`, `SaltHill`, `GiantLandingShell`), and its things one method a trade (`HulkWorkThings`,
  `GiantWorkThings`, `SaltTradeThings`, `BoneHomeWork`). A town's network of ways is `Grounds/TownNet`, a ground kept by the
  metre `Grounds/MetreGrid`. The one-line forwards in `BoneKit`, `HulkInside`, `SaltParts` and the rest keep names other files use.
- **A household's things** (C146): `City/Things/`, the furniture kit: `ThingKind` (the catalog), `ThingBody` (the one
  rule of sizes), `ThingKit.Make(kind, variation, wall)` (a `ThingRecipe` of `ThingPart`s), `ThingMesh` (its triangles);
  `ThingKitTests`, drawn by `things-kit <folder>`. The detail: `../../../../docs/building-kit.md`, "A household's things".
- **The starting village's new plan** (C149): `City/HomeVillage/`, `HomeVillage.Lay(HomeVillageSite)` on the island's
  ground handed in by the caller with the way the steady wind blows (this module names nothing of the islands' plan or the sky): the game's pieces where play lays
  them, nine homes with households and trades on footings, a cut and filled stone platform or stilts, worn ways, the
  shore's canoes and racks, the bare ground, and every household's things (the kit's island kinds, `HomeThingKit`);
  `HomeVillageTests`, drawn by `home-village <folder> [seed]`. Its ground (`HomeVillageGround`, `HomeVillageGroundTests`): a half-metre map of trodden, worn, damp and drip, the kit stain's heights (none inside a walled hut or over the sea) and the plants tucked at the huts; the game draws it into the island's ground through `IslandPlan.VillageGround` (`LandPlan/VillageGroundMap`), which takes the village's clearing disc and blanket grass clear away; `home-village` also writes `ground.png`. Drawn in play by the city's `HomeVillageDrawn` (the long houses on posts with
  woven walls, rafters, a ridge bundle and horns, a plank floor and mat, a hearth or a lamp; their rooms and beds handed
  to the land through `VillageHomes`); its ways and the trodden ground at its doors handed to the path kit as worn paths (`HomeVillageGround.Paths`, `IslandPlan.WornPaths`, C172); the study's rounds in
  `docs/design/studies/home-village-new/README.md` and `unity/Builds/pictures/home-village/`.
- **The chalk city's houses dressed** (#1785, `-chalk-houses`, on for everybody since the sixth play build, `-not chalk-houses` leaves it out): `ChalkCityDress` gives a recipe its town looks and closes every opening (`KitCity.dress`; another city gives its own), `CityHouses.TilesOf` then lays
  the paintings (`KitBuildings.Grained`) near by, and past the near line on a tile's two widest walls (`CityAfar.WidestWalls`, #1821: two draws a tile at most; roofs stay one tone), `CityDoorSteps` the ways to the doors. A new black opening in a recipe needs nothing: it is closed by its size. `docs/research/looks/chalk-houses/`.
- **The seven cities' houses dressed** (#1785, `-city-houses-whole`, on for everybody in the sixth play build, `-not city-houses-whole` leaves it out): a `CityDress` a city in `SevenCitiesDress` (its looks, its doors and windows, what it adds: `CityDressParts`, `HulkCityRigs`); an opening is read by `KitHole`. A new
  look of theirs is a shared one in `CityLooks` with its painting in `TownStuffPaint`, named in `KitGrain`'s table, or a wall is drawn in one even colour.
- **The chalk city's harbour quarter** (2026-12-23, not yet drawn in the game): `City/ChalkQuarter/`, `ChalkQuarter.Settlement(state)` (ground keys
  `chalk-quarter`, `-1`, `-3`, `-4`, `-5`, the ship's states): ground, plan, kinds, rooms, works, ship, people, walks. `ChalkQuarterTests`,
  `ChalkWalkTests` (a body walks what is drawn); tool `chalk-quarter <folder>`; `docs/design/studies/city-from-ground/quarters/chalk/`.
- **The homes of the ordinary islands** (behind `-island-homes`, in play: `unity/docs/islands-and-land.md`, "The ordinary islands' homes in play"): `City/IslandHomes/`. A house short of beds has sleeping mats laid on its free floor (`HouseMats`, the floor read from the drawn house by `RoomFloor`, about 40 ms a house on the worker, kept). `IslandHomes.On(island)` says
  what the plan puts there, `HomesMaker.Lay` lays it by rule in its people's hand (`CountryBone`, `CountryChalk`, `CountryHulks`; over the yard of `CountryHand`: `CountryGiant`, `CountryCone`, `CountryCliff`, `CountryCaps`, `CountryGrid`, `CountryStilt`, each wrapping its city's kit by `KitRecipe.Shifted`), `HomesFolk`
  is its people by the hour, `HomesWalks` the way one walks, `HomesBrow` the mark a farmstead behind its hill shows the sea, `HomesReason` why to
  stop. Any place's solids for a body are `City/Grounds/PlaceSolids`, all it gives the game `City/Grounds/SmallPlace`. `IslandHomesTests`,
  `HomesLandTests`; tools `island-homes`, `homes-laid`, `home-cost`, `homes-counted <world> <island ...>` (what they cost). The study, and
  what a builder with Unity does next: `docs/design/studies/island-homes/README.md`.
- **What is done on a place's ground** (`-trodden-ground`, off): `City/Trodden/TroddenPlaces.Of(plan)` reads any settlement's plan by its
  pieces' names, its buildings' uses, ways and fences; `HomeVillageTrodden` the starting village's. A new piece's name wants a row there.
  `TroddenPlacesTests` holds the worst sight's triangles; tool `trodden-ground <key>`; `../Paths/CLAUDE.md`.
- **The starting village as made to be looked at** (2026-12-23, not yet drawn in the game): `City/HomeVillage/HomeVillageMade.Settlement(plan)`
  turns that plan into one `SettlementPlan` (ground key `home-village`): the houses `HomeVillageKit` over `HomeThatch` and `HomeInsides`,
  what stands between them `HomeVillageWorks` over `HomeParts`, the tree `HomeFlameTree`, the people by hour `HomeVillageFolk`, the walks
  `HomeVillageWalks`. A building is made by its own plan's `SettlementPlan.Make`; `HomeVillageMade.Plan` is the bench's alone, handed by `HomeIslandGround`, and the game never hands it one. Its ground on the bench is the grown island's own, `../City/Game/HomeIslandGround`. `HomeVillageMadeTests`; tool `home-village-map <folder>`.
  The study, and what a builder with Unity does next: `docs/design/studies/home-village-made/README.md`.
- **The near village as made to be looked at** (2026-12-23, behind `-near-village-made`, not yet drawn in the game): `City/NearVillage/NearVillageMade.Settlement(plan)` on `NearVillage`'s own plan
  (ground key `near-village`): the homes by `HomeVillageKit.House` in another `HomeStyle`, `NearVillageWorks` and `NearIsleFinds` on `VillageLayer` (home's works stand on it too), `NearTern`, `NearVillageFolk`.
  Its ground is `../City/Game/NearIsleGround`. `NearVillageMadeTests`; tool `near-village-map <folder>`; `docs/design/studies/near-village-made/README.md`.

- **The home village before a storm** (#1153): `HomeStorm` its state by the seconds to the first gust, `HomeStormDeeds` the table (a row a deed: who, what, where, when, and who undoes it),
  `HomeStormBoats` the boats' ways to ground over the storm's sea. `HomeVillageMade.Storm` is the state the houses and pieces are made in; `HomeVillageWorks.Moving` the boats and the sail.
  A thing put away needs a row that brings it back, or `BeforeTheStormTests` fails; `docs/design/studies/1153-before-the-storm/README.md`.
- **The starting village ruined** (S06): `HomeVillageRuin.Of(plan, storm, palms, text)`: each building `Whole`, `Torn`, `Bare` or `Down` with
  when it goes, what is `strewn`, the `palms` felled, and each of the 24 people's hours and places (`HomeSheltered.At(since)`, seconds from the storm's
  arrival); `SeaAt(since)`, the sea's reach; `Text`, its line for the save, which wins over the sums. In two halves (#1648):
  `building.At(since)`, `first` as the eye shows it, `racked` (leaning, falls to the second wind), `worseAt`; `palm.second`; people cross to `across` in the
  eye; `late` (`HomeLate`, null on 8 of 60 seeds) is the old one to run for: `run`, `back`, `pace`, `Helped`, `Alone`, `AtFetched(since)`.
  `HomeVillageRuinTests`; tool `home-ruin <folder> [seed]`.
- **What the storm leaves to be seen** (S10): `HomeVillageAfter.Of(plan, ruin, eye, palms)`: `stood` (each house's recipe less what `HomeBroken` took), `lain`
  (each torn thing and its house), `Between` (what stands and lies between), `Way` a walk round it; `HomeFallen` how a thing lies, `HomeClear` where it may, `HomeMorning`
  what each person does. Places `home-village-after`, `home-village-eye`. `HomeVillageAfterTests`.

- **The ground a settlement's maker is handed** (C162, D56's step 2): `ISettlementGround` (`City/Grounds/SettlementGround.cs`:
  the height, the water and its level, where it is wet, its look, a seed, the bounds and the site's marks, `SiteMarks`;
  `SettlementSums` the sums the makers share). Every maker under `City/Villages/` (the six test-ground villages and the
  fishing quarter) takes one and names no ground's type (`SettlementGroundTests` reads the folder); it is filled from a
  test ground (`TestSettlementGround`, one each in `SettlementGrounds`), from the home island's plan
  (`../MadeIslands/PlannedSettlementGround.cs`) and from a made island's shape with a site ground stamped in or not
  (`ShapedSettlementGround`). `TestGroundVillages` holds each test ground's village laid once on its own ground; every
  plan is the one kept before the change, value for value (`SettlementPlansKeptTests`, a digest a village), and the
  fjord village laid on a made island with the fjord ground stamped in at any turn is the same plan.
- **The settlement plan** (C163, D56's step 3): `SettlementPlan` (`City/Grounds/SettlementPlan.cs`) is the one plan
  every maker gives: its `key`, pads, `buildings` (`SettlementBuilding`, each with its `SettlementHousehold`: the
  building's use and name, whether it is lived in, its people's trade and standing), bounds and the gates cut where a way
  crosses one (`Gated`), ways, boats, racks, things and spoil heaps. Each maker under `City/Villages/` gives one
  (`Settlement(ground)`, or `Settlement(working)` from its own plan, now its working data); no adapter a village is
  left. `TestGroundVillages.Plan(key)` is each test ground's settlement plan; the test grounds draw it
  (`VillageGround.Make`, `QuarterPieces.Village`), the interiors (`CottageInteriors`) and the yards (`YardSites`) read
  its buildings' households, and the rule "no way through a wall" is held once on it for every maker
  (`WaysThroughWallsTests`). The quarter's plan holds its houses, road, lanes and fences, but the quarter is still drawn
  from its own `QuarterPlan` (its cottages on their pads' aprons, its landing and green), until the one drawer (D56's
  step 5). Every plan kept value for value (`SettlementPlansKeptTests`: each read back into the old drawing's shape
  gives the digest kept of the old drawing) and every drawn kit, scatter, footing and earthwork the same
  (`SettlementMeshesKeptTests`, long, digests taken on develop's code before the change).
- **The stilt quarter** (2026-12-23): `City/Villages/StiltQuarter` lays the stilt city's landing quarter, 55 buildings on
  boardwalks, on the ground it is handed (its marks: `hub`, `temple pool`), beside the old city's `CityLayouts` and `StiltKit`;
  its ground `City/Grounds/StiltGround`, at two states of the tide by two keys (`stilt-quarter`, `stilt-quarter-low`: what floats
  lies on the water or the mud, `StiltQuarterPlan.Afloat`); its kinds `City/StiltQuarterKit` over `City/StiltParts`, its boardwalks,
  boats and life `City/StiltQuarterWorks`. A plan over water gives its walked boards as `SettlementPlan.decks` (`DeckAt`).
  `SettlementKinds` finds the kit that makes a plan's building, the fjord town's or this one. Its rooms: `City/StiltInside` (where each thing stands), `StiltThings`,
  `StiltTrades`, `StiltHeart` (the temple's middle); `StiltInsideTests`. `StiltQuarterTests`; tool
  `stilt-quarter <plan png> [low]`, `stilt-quarter rooms [name]`. The detail: `../../../../docs/building-kit.md`, "The stilt quarter's kinds".
- **The ways feet wear** (#1616, from the trial #1320): `WornNet.Lay(WayField, doors, WayWalker)` (`City/Villages/WornNet.cs`)
  for any maker. `WayField` is what it is handed: the bounds, the height, how hard a place is to go over (`Closed` or a
  multiple), where the ways lead, the walls and fences none crosses and the retaining walls a flight can climb. It gives
  `stretches` (a line, the doors it `carried`, its `Half` and `Wear`, `AsPath` for the path kit) as a tree, and the doors
  `unreached`. `WornNet.Strides` is the one measure of a way's steepness, a metre at a time. The fishing quarter's hill
  rows take it (`FishingQuarter.HillWays`, `QuarterPlan.hill`; `EasyGrade` is how much its walker minds a slope): 52 of 52
  doors joined, no stretch steeper than 1 in 2 but by a flight. A wall's top is dear to walk along (`OnAWallTop`), or a way
  leaves a terrace round its corner where no flight stands. `WornNetTests`; tool `village-ways <folder>` (1 in 8 beside 1
  in 4, `docs/design/studies/village-maker/`).
- **A fjord village laid by rules** (#1595, from the trial #1120): `VillageMaker.Lay(ISettlementGround)` gives a
  `LaidVillage` (its `FjordVillagePlan`, its landing, heart, ways and cover, `faults` left, what is `leftOut` and why;
  `Settlement()` its `SettlementPlan`, key `laid-fjord-village`). In order: the landing (`VillageLandings`), the heart, the
  cottages, the better houses, what is round them (`VillageRound`), the ways (`WornNet`), the check, and again without the
  place at fault. `VillageWalk` is the walker's ground it keeps, on the ways' own 1 m grid: a building is taken only while
  every door's route to the landing is still there. `FjordInletGround` is a fjord island's second inlet as the ground
  handed; `DrawnSettlementGround` any handed ground as a `WorkedGround`'s, so a laid plan's pads are cut, walled and
  stepped. The rest of a fishing village (#1596, `VillageWorks`), each by a rule and as many as the hand-made one has: the
  fish store, smokehouse, sheds, boats, racks and gut heap by the landing, lean-tos and privies, the byre, barns, hay racks
  and a gate a meadow, the clutter; what the ground will not take goes in `leftOut` with why. `ISettlementGround.Weather` is the way the prevailing weather comes from. Not in play. `VillageMakerTests`; tool
  `village-laid <folder> [quick]` (the hand-made village and four laid, `docs/design/studies/village-maker/`).
- **The cap landing's rooms:** `City/CapHomes` (a home's floors laid and drawn, its stair) over `City/CapRoomPlan` (what stands where, each place still
  reached), `City/CapHousehold` (who lives in each home, by its name in the plan), `City/CapThings` and `City/CapCraft` (the things, and the hand that
  shapes them), `City/CapInside` (the inn, the lantern works), `City/CapQueenHall`. A new building of the plan needs a line in `CapHousehold.All`. `CapInsideTests` walks every
  room on its drawn triangles; tool `cap-landing homes [md]` prints each home and what it wants; pictures by the kit bench's `scene --in` (`tools/kit-bench/README.md`). Study
  `docs/design/studies/city-from-ground/quarters/cap/inside/`.
- **The stilt quarter as a town** (2026-12-23): `City/Villages/StiltTown` reads the quarter's plan as walks: its ways one network (a
  point every half metre, joined where boards meet at one level: a gap of half a metre is no way), who works where (`Works`), `Used(hour)`,
  `Table()`, `Lit`, `Seen`; the plan names its `places` (`StiltPlace`: water, greens, works, marks). `StiltTownTests` holds it to
  `town.md`; tool `stilt-town <folder>`, drawn by `tools/measure/city/town_sheets.py`; study `quarters/stilt/town/`.
- **The hulk landing** (the city of lashed hulks' landing quarter): `City/Villages/HulkLanding` lays 44 hulls and their streets by
  hand on `City/Grounds/HulkLandingGround`; the hulls' lines (`HullForm`) `City/HulkShapes`, the six kinds `City/HulkLandingKit`, the rafts, brows, planks,
  boats and things `City/HulkLandingWorks`. A hull rides as one body (`Stand`); keys `hulk-landing`, `-crest`, `-trough` pose the
  swell. Not in play. Its rooms: who lives where `City/HulkHousehold`, a floor laid out
  `HulkRoomPlan`, furniture `HulkThings`, hulls and ladders `HulkInside`, the flagship `HulkHall`; as a town: `HulkLandingTown`, `Villages/HulkTown`.
  `HulkLandingTests`, `HulkInsideTests`, `HulkTownTests`; tools `hulk-landing <plan png>`, `hulk-landing rooms`, `hulk-town <folder>`; `../../../../../docs/design/studies/city-from-ground/quarters/hulks/`.
- **The salt quarter** (2026-12-23): `City/Villages/SaltQuarter` lays the white salt city's landing quarter, 45 buildings round
  a market and pink pans; its ground `City/Grounds/SaltGround` reads the plan's pans and heights, never the other way; its kinds
  `City/SaltQuarterKit` and `City/SaltStore`, their rooms `City/SaltRooms` over `City/SaltThings`, all over `City/SaltParts`; what
  stands between `City/SaltQuarterWorks`; its people `City/SaltFolk`; its rooms' light `City/SaltLight`. `SaltQuarterTests` walk a body through what is
  drawn; tool `salt-quarter <folder>` (key map, flow map, table of walks). The detail: `../../../../docs/building-kit.md`,
  "The salt quarter's kinds".
- **The bone city's landing quarter**: `City/Quarters/BoneLanding` (key `bone-landing`) on `Grounds/BoneLandingGround`, 61 buildings
  (`BoneHouses`, `BoneGreat` the hall and the skull, `BoneLandingKit` the rest; rooms `BoneHomes`; shapes `BoneSkin`), its ways
  `BoneLandingWays`, all that is no building `BoneTownWorks`, its people `BoneFolk`, how it works as a town `BoneTownSums`; it uses none of the old
  bone city's recipes but the door leaf and the play things. `BoneLandingTests`, `BoneTownTests`, `TownsWalkedTests` (a body walks all of it on what is drawn); `../../../../docs/building-kit.md`, "The bone city's landing quarter".
- **The fjord town** (C152, #1028): `City/Villages/FjordTown` lays 111 buildings beside the fjord village on the ground it is
  handed (its marks: `fan stream`), given as one settlement plan with the village in it (key `fjord-town`); its own kinds of
  building `City/FjordTownKit` and `City/FjordTownSteads` over `City/TimberParts`, its boats, racks, stalls and yard things
  `City/FjordTownThings` laid by the rules of `City/FjordTownLife`, its quay, cranes, bridges and well `City/FjordTownWorks`; drawn on
  `ClearedGround` (the fjord ground to 900 m, its trees off the ways and walls). Its homes: who `City/FjordHousehold`, the rooms
  `FjordHomes`, the things `FjordThings`, who is in by the hour `FjordFolk` (`FjordHomesTests`, tool `fjord-homes [name]`). `FjordTownTests`, `FjordTownKitTests`, `FjordTownLifeTests`; tool
  `fjord-town <plan png> [section png]`; pictures without Unity by the kit bench's `scene`. The detail:
  `../../../../docs/building-kit.md`, "A northern timber town's kinds".
- **A site ground and the fjord island** (C168, D56's step 8): `SiteGround` keeps a hand-shaped ground exact inside its
  kept bounds and blends it into an island's own ground over its blend (`Blended`, `Weight`, `ToSite`, `ToIsland`,
  `Outline`); `FjordIsland` is the fjord test ground kept so inside an island fixed from home in the cold band, its own
  inlets, fells, side valleys (`FjordValley`: cirques, tarns, hanging valleys), strandflat and skerries from the seed. Plain, not in play; `../../../../docs/islands-and-land.md`, "The fjord
  island"; `SiteGroundTests`, `FjordIslandTests`; tool `fjord-island <folder> [seed]` (its hillshade, seam, section, three panoramas, one into the second inlet, and two slant views) and `fjord-island place [seeds]`.
- **The near isle and the near village** (#1571, D61): `NearIsle` (a small palm isle from a fixed recipe, its `shape.site` the
  village's kept ground, `NearVillageGround`), `NearVillage` (`City/Villages/`: the layout `HomeVillage.Lay` lays there, and
  `Settlement`, its one settlement plan). The huts' own shapes (round, on stilts, their posts and steps) are in the
  `HomeVillagePlan`; a `SettlementBuilding` has no round form, so a hut there is its square. `../../../../docs/islands-and-land.md`,
  "The near isle"; `NearIsleTests`, `NearVillageTests`; tools `near-isle`, `near-isle-place`.
- **The near village as made to be looked at** (2026-12-23): `City/NearVillage/NearVillageMade.Settlement(plan)` on `NearVillage`'s own plan
  (ground key `near-village`): the homes by `HomeVillageKit.House` in another `HomeStyle`, `NearVillageWorks` and `NearIsleFinds` on `VillageLayer`
  (home's works stand on it too), `NearTern`, `NearVillageFolk`, and what a body meets (`NearSolids`). Drawn in play behind `-near-isle`.
  `Grounds/TownLight` lays any settlement light by distance (`Kit/KitThin`), `Grounds/TownSeen` says what of it an eye is drawn.
- **`Biome`** and **`Biomes.All`**: 22 biomes. A new biome is a new entry: warmth, wetness, strangeness (0 to 1),
  the reef's and cliffs' shares, peak and radius ranges, the landforms it takes, a `GroundLook` (name and colour)
  for beach, low, mid, high, cliff and lake (only beach and low are needed), and lists of growth, roams, hunts, fish,
  goods, wrecks and signs, and its oddity in a line. `Biome.Fit(warm, wet, strange)` is how well it suits a place.
- **`IslandRecipe`**: `Roll(seed, i, j)` for a square (warm round home: `HomeWarmth`; to 0 at `World.North`, to 1 at
  `World.South`; wetness from a 30 km pattern; strangeness from `HomeCalm`, growing to about 0.8 at `StrangeFarKm`
  from home), `Of(biome, seed)` for one of a biome; `Key(i, j)` a square as one int (`Seeded.Unit(seed, i, j, k)`
  gives (i, j) and (-i, -j) the same number; don't use it for squares). `Reach` is how far its ground goes.
- **`IslandShape`**: `Height(p)` (metres; below 0 under the sea), `GroundAt(p)` (`IslandGround`), `BeachAt`,
  `CliffAt`, `ReefAt`, `beachBearings`, all round the island's middle at (0, 0). `Edge(a, b, x)` is a smooth step
  between edges: Unity's `Mathf.SmoothStep(from, to, t)` is not one (it interpolates from and to by t).
- **Old land** (#1770, behind `-old-land`, off): `OldLand/`. `WorldSites.Make`, last, calls `IslandRecipe.Aged()` on each ordinary island's recipe: its `Years` (`OldLandKind.YearsOf`: none for a city's, the dinosaurs', craters, spires, shelves and the kinds with no line) and its `coast` (coves and headlands
  in `IslandShape.Inland`). `OldShore` puts its beaches in the bays and cliffs on the points; `IslandShape` adds what water took (`recipe.Old()`, let go once the island is whole) to its own height; on a great island (`Landform.Valleys`) the worn ground is the whole ground (`GreatHills`) and `IslandValleys` is never asked. In order: `YoungGullies`, `LongAges`, `ValleyFloors`,
  `OldLakes`, `TurfHolds` (a low green island has no rock inland), `OldInlets` (the way that brings a lake its water), `OldOutlets` (no other hollow may hold water), `OldTors`. A kind that looks wrong: its line in `OldLandKind`, seen in seconds by `dotnet run --project core/Experiments/E1770Old -c Release -- sheet <folder> <world:key> [soft=90000 ...]`.
  On green kinds (`IslandShape.Clothed`) ground is cliff only over `GreenSlope`, and trees and plants cling as far. `YoungLand.Know` (called by `IslandMaker.Fitted`; an old recipe's shape asked without it throws) first plans the never-worn island for its great and major places and its gorge; `OldStreams` lays the valleys' water, up to a lake where one lies in its way: on a great island always, on the others only with `IslandWorld.RiversToFollow` (`-river-to-follow`, #1756), and then those into its lakes too (`OldInlets`).
  **Gotchas:** `PlainHills` tells `IslandShape`'s hills again in plain sums, for the machine's own sine differs and the land must be one to the bit: change a landform, the coast or the headlands in both (`OldLandTests`). `Copied()` must let the kept answers go. A new number of the recipe or of `PlantedIsland` is a property, not a field, or every kept print of today's islands changes (`RaisedTheSameTests`). Home is `GrownHome` and is not worn.
- **Beaches in the bays, cliffs on the points** (I40, after experiment #1207; off by default): with the recipe's
  `beachesInBays` (`IslandRecipe.WithBeachesInBays()`; `Fitted` carries it to a recipe rolled again) an island of
  `IslandShore.SmallestRadius` (60 m) or more reads its shore once, in `IslandShape`'s constructor: `IslandShore` traces
  every loop of the waterline off `Inland` (a twin's two lobes, a loop of fewer than `SmallestLoop` points or with the
  sea inside left out), walks each with the land on its left and gives each place its **stand**: how far it stands out
  of the chord across its neighbours (`ScaleOf`: 0.45 of the radius, 30 to 150 m, each way) past its loop's mean, a
  **point** over `PointFrom` (0.06), a **bay** as far in (`ShorePlace`, `PlaceAt`, `PlaceOnBearing`; the outermost
  shore on each whole bearing, `ShoreOnBearing`, `LoopOnBearing`). `FindBays(beaches)`: the runs of bay on every loop,
  the biggest first, each widened to the highest stand within two chords either side, one a beach (`ShoreBay`: its
  bearing and half arc, at least `LeastHalfArc` 6 degrees), never overlapping nor over a third of its loop; more beaches
  than bays go to the most hollow stretch left; the reef's gap follows the first. The beach on a bearing is then
  `1 - Edge(BeachFrom 0.6, 1, off)` of each bay's half arc. The cliffs: the share of bearings the recipe's noisy cliffs
  would take (`NoisyCliffShare`) on the bearings that stand out most (`CliffOnBearing`, soft over `CliffSoft`). The sea
  floor's slope takes the beach and cliff of the shore nearest it, not of its bearing (`LayShore`, `SeaBeach`,
  `SeaCliff`: a grid of twice the reading's step, each cell the nearest shore place's, smoothed lightly near the shore
  and over half a shelf by `ShoreShelf` out), so no rays fan from the middle. No chance: every number is the shape's
  own. Off (and on smaller islands) nothing is read and nothing changes: the kept seeds hold (`IslandSeedsTests`). On the
  experiment's 87 islands (`BaysTool.Islands()`) the beaches' middles on points fall from 38% to 6% and the cliff shore in
  bays from 39% to 19%, no beach lost, every island keeps a landing, and an island costs less to make than today (0.76
  times: the cliff by bearing is a lookup, not noise), the reading paid once (`IslandShoreTests`, long). Pictures:
  `bays <folder>` (core/Islands; six islands, the shore read, today, in bays: `docs/backlog/pictures/I40/`). The
  half-heart bend of each bay is not taken (the experiment: it cut the land and left jagged cuts).
- **`IslandDraft`**: a grid of heights and grounds; land area, highest, land at the edge.
- **`IslandCheck`**: `Landings(shape)`, or `Landings(height, ground, from)` over any ground (I21: the valley isle's file), (a ray every 3 degrees from the open sea: nothing shoaler than `Draft` until
  the last `LastStretch` metres, the ground `InlandLook` in under `HighestBeach`, beach at the shore; `Landable` one ray), `Faults`,
  `Fit`. A landing is a run of landable rays, a lone unlandable ray bridged when the next two are landable; a shore
  landable all round but for lone unlandable rays (no two together) is one landing round the island, arc 360, at its first
  landable ray (B486: it was none, so such an island had no landing and was rolled again; `IslandCheckLandingsTests`). A
  run begins at a landable ray past an unlandable one unless the run before bridges it, so a lone landable ray just past
  a lone unlandable one the run before could not bridge is a landing of its own (it was dropped). Both moved islands:
  about 2% of placed islands are now their first roll, and seeds 4, 9 and 17 were retaken (`IslandSeedsTests`).
  `Landings(shape)` keeps the last shape's answer a thread until its works, rivers or ways change (`LandingsHeld`), and
  is not kept once streets are laid (`IslandShape.StreetsLaid`); `Fit` counts the land by the heights alone, `Faults`
  still by a draft.
- **What a height reads** (chore/faster-raising): `IslandShape.OwnNatural` asks the beach and the cliffs only where their
  share of the height is over 0, and the sea floor's slope only where the gentlest (`GentlestSlope`) has not reached
  `recipe.deep`; `BeachIsRead` says where the ground's kinds and sand read the beach at all. A change to `LandAt`, `Sand`
  or the sea's slope moves these bounds with it. `OnACliff(p)` is `GroundAt(p) == Cliff` for less; `LineBox` and
  `CrossingRuns` leave out streets that surely lie too far off or do not cross. Held by
  `core/Tests.Integration.Islands/RaisedTheSameTests` (long).
- **`IslandMaker`**: `For(seed, i, j)`, `Fitted(recipe)` (shape, check, next seed up to `Tries`, then cliffs and reef
  taken away and four beaches), `Sheet(seed, n)` (one of each biome in turn).
- **Sites** (D28): `SiteTypes.All` (`SiteType`: tier, kind, the ground it needs as `SiteNeed`, footprint radius,
  rooms and levels with the word for them, parts always and maybe, biomes, strangeness range, smallest island size,
  weight, `lure`: whether it can be an island's reason to go); `SiteTypes.Points(tier)` (1, 4, 12).
  `SitePlanner.Plan(shape)` gives `IslandSites`: size, profile, the sites (`IslandSite`: type, where, rooms, levels,
  parts) and the draw. `SiteRules`: the size bands, majors and minors allowed by size and profile, and
  `Faults(sites)`. A new site is an entry in `SiteTypes.All`; a biome-only one names its biome ids.
- **Sites built** (#1557): `Places/`: `SitePlaces.Make(id, ground, poleUp)` gives a `SitePlace` by its site's id
  (`windmill`, `mine`, `ruins`, `observatory`, `keep`), in a square frame twice its kind's radius a side, its middle on the
  site, its front to -z, its level ground at y 0. `whole` (with its block) and `plain` are `KitRecipe`s; `solids` the boxes a
  body meets (`PlaceSolid`: a middle, a size, a turn; a stair is a ramp up the middle of its treads); `rooms` by name;
  `moving` the parts that turn (the mill's cap, and its sails on the cap, `PlaceMoving.Placed`); `pads` the ground it wants
  (`Ground(fromMiddle, natural)`). One maker a place, told once and laid whole or plain by `PlaceMason` (walls and rings
  of single stones or of boxes, floors with holes, stairs, columns). `MillSails` is how the cap and sails stand at a moment, a
  plain sum of the clock and the wind. Three rules a new place keeps, for the sailor's feet look down from 3 m over them
  (4 m at the top of a jump) and take the highest top: a floor over a floor is 4.2 m up; a stair's hole is as long as the stair;
  what stands over a way in has its top more than 4 m over it. Tested on the valley isle's ground:
  `core/Tests.Landplan/ValleyIslePlacesTests`, `PlaceWalk`.

- **The world's great sites** (D29): `WorldSites.Make(seed, holdsIsland)` (the caller says which squares hold an
  island; the maker doesn't know the islands' plan) gives `grants` (`SiteGrant`: `City`, `Great`, `None`; `Own` is an
  island deciding alone, for sheets), the five `cities`, the `lanes` (`SeaLane`) and, once `LayWays(handMade)`
  has laid the lanes' ways, `TraderAt(lane, n, time)`.
- **The trade ships' ways and timetable** (#1558): `LayWays(handMade)` (the hand-made islands as `IslandWorld.HandMade`
  gives them; `MadeIslands`, the passage tool and the atlas call it) gives each `SeaLane` its `way` (`SeaWay`: straight
  legs and arcs, `At(metres, out heading)`, `Points(every)` for drawing), the shortest one 400 m off every island's
  `Reach`, found among circles alone (`SeaWays`), from 400 m off one city's reach to 400 m off the other's; the straight
  `a`, `b`, `km` stay for the regions and the fjord island. The harbour is not known without making the island, so the
  stretch from a way's end to the quay is the drawing's. A ship leaves each end every two game days at `BoatPace.Ship`,
  each lane having the ships that takes, in port at least six hours of the game's day (what is left of the round is
  shared between the two ports: 5 to 25 minutes of play). `TraderAt` and `TradersNear(at, within, time, into)` (world
  places, `GameClock.World`) give `TraderPlace`s: where, heading, `docked`, the ends she sails `from` and `to`, when she
  `sailed`; the game asks `MadeIslands.TradersNear(seed, ...)`. What she carries is `../Goals/`'s `TradeCargo.Of(seed,
  economy or null, p.from, p.to, p.SailedOnDay, p.GoodsFrom)`. Seeds 1 to 20: no way over 1.25 times its line;
  at the city nearest home, when no lane's ships lie within 2 km of the way from home, one lane comes round the island
  to lie there (`CallOnHomesSide`; D63's islands hid every ship on 4 of 20 seeds);
  `SeaLanesTests`, `core/Tests.Measure/LaneMeetingsTests` (how often a raft meets one), drawn by `lanes <folder> [seed]`.
- **Settling an island with its grant:**
  `IslandMaker.Settle(shape, grant)` plans the sites and shapes the ground for them (`Shape`). The nearest city to home
  lies within `HomeCityWithinKm` (24, the canoe's reach) of it (K29): when none does, the one nearest home moves to the
  island within reach nearest where it stood, one `HomeCityBeyondKm` (12) or more from home first; `Make(seed, placed,
  float.PositiveInfinity)` is the world before (`WorldSitesTests.TheNearestCityLiesWithinTheCanoesReachOfHome`).
- **The island of dinosaurs** (K44): `DinosaurIsland.Choose` (called last in `WorldSites.Make`) gives one island a world the
  grant `SiteGrant.Wild` and `WorldSites.dinosaurKey`: a large jungle, strange 0.5 or more, 6 ha of gentle wooded ground in
  one piece, an anchorage; else the large strange island whose climate suits the jungle best is made one (its land kept, its
  recipe before in `asPlaced`). `Wild` plans no site with people (`SiteType.peopled`). What lives there is `../Legend/`'s.
- **The new home** (S05, D8): `NewHome.Of(seed, avoid)` or `Of(seed, placed, world)`: the island the old song leads to, with its
  shape, sites, landing, anchorage, `ground` (the village's fire and as much again), water and the rules that `gaveWay`.
  The rules' numbers are `NewHomeRules`, their order `NewHomeRule` (the first gives way first; water and the landing never).
  Seconds a world: once, on a worker. `KeptLand` (`IslandShape.kept`, set before `Settle`) keeps its ground free of sites, sights and
  fields and lets nobody settle on its island; `IslandsKept.SettledIn(..., land)` and `MadeIslands.KeepFree(seed, key, land)` hand it on.
  Nobody names it: `Untold` (`../Goals/`) for boards and tales, `TalkTowns.Neighbours(..., untold)` for people.
  `NewHomeTests`; tool `new-home <from seed> <to seed> [folder]`; `../../../../../docs/design/studies/new-home/README.md`.
- **The islands of spires** (brief 406, `-spire-isles`, off): `Spires/`: `SpireIsle` (the shape by seed and size: `Land`, `Rock` the needles as a solid, `Height` the land with cores that nowhere show), `SpireBlade`,
  `SpireSizes`, `SpirePlaces` (where: `Great` and `Others` are the lines to change), `SpireLand` (its biome and `IslandShape`). The great one's land and spires are `PeakMountain`'s, never copied. Handed in by
  `../MadeIslands/SpireIslesHanded`, skinned by `SpireCliffs`, seen from afar by `SpireFar`. `SpireWay` cuts the way up into `Land` (found by `SpireSearch`, walked by `core/Tests.Measure/SpireWalkTests`), `SpireRope` finds the two needles for the rope, `SpireFinds` lays what one finds (drawn by `City/Game/SpireFindsInWorld`) and the great one's lamp. Its page: `../../../../../docs/design/studies/an-island-of-spires/README.md`.
- **The islands cut in two** (brief 421, `-cut-isles`, off): not here but in `../MadeIslands/CutIsles/`, for their walls are laid in `../LandPlan/StoneLayers`: `../MadeIslands/CLAUDE.md`.
- **The islands of pools** (brief 419, `-pool-isles`, off): `Pools/`: `PoolIsle` (the shape by seed: `Land` the hill, `Cloth` the stone's slope, `Crag` the rock round the cleft as a solid, `Top` what one stands on,
  `Water`), `PoolBasin` (one basin: its edge, rim, wall and the apron one climbs), `PoolStone` (their shapes in four finenesses), `PoolPlaces` (where: `Asked` is the line to change), `PoolLand`. Handed in by
  `../MadeIslands/PoolIslesHanded`, cut by `PoolCliffs`, from afar `PoolFar`; the water `../Land/Raising/PoolWaterStep`, the paint `PoolRock.hlsl` (`_ROCK_POOLS`). `PoolIsleTests`, `PoolIsleWalkedTests`; `../../../../../docs/design/studies/an-island-of-pools/README.md`.
- **The islands on a stem** (brief 420, `-stem-isles`, off): `Stem/`: `StemIsle` (the shape by seed: `Land` the sea's bed, `Rock` everything over it as a solid, `Top` the land in the air), `StemShaft` (the crack, the shaft,
  the hole, the line one goes), `StemPlaces` (where: `Asked` is the line to change), `StemLand` (two grounds: the sea's bed, and `Above` for the wood alone). Handed in by `../MadeIslands/StemIslesHanded`, skinned by `StemCliffs`,
  its falls and birds by `StemAir`. **Gotcha:** what `Rock` says must not grow faster than the way to the next surface up or down, or the skin steps over a ledge (`GorgeSkin.Made` skips along y): `Plain` holds it down near a bed's edge.
  Its page: `../../../../../docs/design/studies/an-island-on-a-stem/README.md`.
- **The Evening Door** (#1625, D64): `EveningDoor/`: `EveningDoorIsle` (the island the story ends on, its ground handed in from its file),
  `DoorArch` (its arch as data and shells), `../LandPlan/DoorRock` (#1660: the ring's broken rock read from the kept file, its finenesses, curtains and stones;
  nothing in the game calls it yet), `DoorWind`. `../../../../docs/islands-and-land.md`, "The Evening Door"; `NewHome.Of` is the
  fallback. `WorldSites.Quiet(p)`: no city, great site, settler or lane within `EveningDoorPlace.Quiet`.
- **The new village** (S09, D8): `City/NewVillage/`. `NewVillage.Lay(ground, paidWorks)` lays `HomeVillageData`'s households on any
  `ISettlementGround` with the marks `NearVillage.Fire` and `NearVillage.Landing` (and `SpotFinder.Taken`, how far a place is from what
  is taken; `NewVillage.Ground(NewHome)` fills all three): `village` (a `HomeVillagePlan` from a layout found by `SpotFinder`, laid again up to 60
  times without the place at fault), `camp` (`NewCamp`: sails, sleepers, stacks), a place for each work, `leftOut`, `faults`
  (read them: an island with no beach or a steep one can have some). A layout with a `trail` is a `handed` one: woven houses on stilts, ways off others' pads.
  `NewHome.On(shape, sites, seed)` finds the landing and fire on a shape handed, for an island made by hand. `VillageRising.At(now, deeds, settings,
  plan.places)` is what stands then (`Home(hut)`'s `RisingStage`, `SailUp`, the smokes); only `RisingDeeds.Text` is saved.
  `NewVillageTests`, `VillageRisingTests`; tool `new-village table|trial|rising|marks`; `../../../../../docs/design/studies/new-village/README.md`
  (its settings, and what reads home's place).
- **`Earthwork`** (`Level` with terraces, `Crag`, `Harbour`, `Channel`): `IslandShape.works`, applied in `Height` after
  `Natural` (the island's own ground); a city street's `Embankment` (C41) is kept in `IslandShape.banks` (`Banks`, over a
  grid of 16 m cells) and applied after the rivers and before the ways.
  A site kind's `work` (`SiteWork`) says which it makes.
- **`CaveMouth.Cut(height, origin, step, at, into, width, depth)`**: on the ground mesh's own grid (its origin and
  step), the `cut` cells, the `collarCorners` loop and the `collar` and `throat` rings. The ground mesh leaves out
  the cut cells; the cave mesh joins `collar[k]` to `throat[k]`. A site's planned mouths are `IslandSite.mouths`
  (`MouthPlace`); the cut is made at raising, on the grid the ground is drawn on.

- **Ways and farmland** (D30): `WayFinder.Find(height, from, to, kind)` gives a `Way` (`WayKind`: `MainStreet`,
  `Street`, `Ramp`, `Path`; its graded `points`, `steps`, `Apply`, `On`); `IslandShape.ways` are applied after the
  earthworks; `Way.Apply` reads only the segments its point's cell lists (`WaySegments`, a 16 m grid of each way's
  segments within its half width, its widest bank and a metre: `NearestWithin`), the same height as a look at all of them
  (`WaySegmentsTests`; T123: Mawas's settling 21.0 to 16.3 s in the Editor's Mono, 3.35 to 2.84 s in .NET, the plan the same
  bit for bit in both). `FieldPatch` (`Holds`, `Plot`: crop and hedge); `IslandShape.fields`, `FieldAt`. `IslandMaker.Shape`
  lays earthworks, then farmland (`Farmland`: a farmed biome is one with its own `fields` crops), then the way
  network (`Ways`), dropping harbours or ways that would take the island's last landing.
- **Sizes:** `IslandScale` and `IslandRecipe.Radii(scale)`; `IslandRecipe.Of(biome, seed, scale)` makes one of a
  size; `EstimatedLand` is what the world pass and the site rules size an island by.

- **The biome draw** (D31): `BiomeChoice.Draw(seed, warm, wet, strange, roll)`; `Balance(seed)` is computed once a
  world from every square's `IslandRecipe.ClimateOf`, so each biome holds about its `Biome.share`.

- **Where islands go** (D33): `IslandLayout.All(seed, avoid)` gives `PlacedIsland`s (key, square, index in the
  square, centre, `Seascape`, recipe); `SeaOf(seed, i, j)`; `IslandRecipe.Roll(seed, i, j, k, scale, biomeRoll)`
  for the k-th island of a square. `WorldSites.Make(seed, placed)` grants great sites by distance.
- **How big they are** (D63): `IslandLayout.All` ends with `IslandSizes.Given`: the cities are chosen on the sea as first
  laid (`WorldSites.CitiesOf`), then a `Seascape.BigLands` square keeps one island, large to vast, and a lone island takes
  a new class from the roll it already had (`Lone`, `InBigLands`); a changed island is `PlacedIsland.resized` and never a
  city's, so `WorldSites.Make` finds the same five cities on the islands it is handed. **Gotcha:** the choice of cities must
  not change between the two: the island first picked and then passed over for one nearer home (`WorldSites.passedOver`) is
  left as laid too. A resized island keeps inside its square, `Apart` from the hand-made ones, `CityRoom` from a city and
  `WayClear` off the straight way from home to the nearest city, or takes the next class down.
  **Home's waters** (`HomeWaters`, 12 km) are left as laid, and a crowded square within the canoe's 24 km stays an
  archipelago: small islands there are the crews' stepping stones (`PlayedCrewTests`, long, falls when they go).
- **A big island's ground** (D63, `IslandRecipe.Big`: broad and vast): `Landform.Valleys`, whose heights are
  `IslandValleys`: hills of a hill's own size (`HillEvery` one to so much land), the rain led to the sea by a priority
  flood, valleys cut where `StreamFrom` or more runs, streams that join, on a 25 m grid read as a smooth sheet, worked out
  once a shape when first asked. `IslandMaker.Streams` lays the streams as `RiverWork`s that look only `StreamReach` round
  them. A city's grown land takes the same ground from `GrownValleysFrom` up, its bays held to `GrownBays`, and only the
  streams that run to the sea clear of the city. Beaches there end `BeachesReach` inland and cliffs are `LowCliff` high.
  Drawn and measured by `core/Islands -- sizes` (`survey`, `cost`, `sound`, `ways`, `chart`, `sheet`, `one`);
  `IslandSizesTests`; pictures and numbers in `docs/design/studies/935-mix-of-sizes/`.
- **A mark to know an island by** (#1274, an experiment, off): `IslandShape.mark` is null and nothing in the game fills it.
  `IslandMarks.Give` shares the kinds out over a laid world from the recipes (rock, age, seed; none twice within 15 km),
  `IslandMarks.Lay` finds clear ground for one on a settled island and sets `mark`, which `IslandShape.Height` applies
  last. The arch's span, the great tree and the wood are `IslandMark.Span`'s triangles, drawn by nothing yet. Proved by
  `IslandMarksTests`; what it does from the sea: `docs/research/experiments/1274-outlines/`.

- **The ship** (D34): `ShipAccess.All(shape)` and `Best(shape)` (`Anchorage`: where she lies, the landing, the
  depth, the row, `close` for a deep landing, `quay` for a city's); `Deep` (4.5 m), `Swing` (58 m). On a grown island a floating quay
  or a dredged channel (`EarthworkKind.Channel`) with no landing within `QuayWithin` of it is come in to as a landing of
  its own (C95: on a grown island the grown land's beaches can run on into the harbour's, and `IslandCheck.Landings`
  then gives one landing at the middle of the long arc, far from the quay; Per's and Niras's quays were lost so). A city's
  harbour and its channel are `IslandMaker.Port`'s.

- **Into the game** (K02): `MadeIslands.Use()` installs the made islands as `IslandPlan.Source`
  (`Scripts/LandPlan/IslandSource.cs`, the landplan module's two hooks: `IIslandSource` for a square's islands and
  `IMadeGround` for an island's ground); `IslandPlan.Near` then finds made islands (and home, the wreck and the
  forest island, the plan's own), each an `IslandPlan` whose `made` is a `MadeGround` over its `IslandShape`, so
  every system that asks the plan (raising, reef, fish, birds, sky, swell, the far view) gets the made island.
  A `MadeGround` is worked out once on the ground mesh's own grid (`IslandPlan.GridPoints`), in tiles of 32 x 32
  points as they are first asked for, and read between them by the mesh's own triangles; `Exactly` reads the shape.
  `SitesOf(seed, key)` is its sites. **Its look (K16):** `IMadeGround.Look(MadeLook)` is the biome's colour of each
  of its grounds (beach, low, mid, high, cliff, road, lake, river, field), `LookAt(local)` the biome's colour of the
  ground at a point (`IslandShape.GroundAt`, exact and slow: a worker's), `Peak` its recipe's peak; the landplan's
  enum `MadeLook` stands for the maker's `IslandGround` (`MadeLookTests`). `GroundAt(local)` is the ground at the nearest point of
  the mesh's grid, kept in the tiles beside the heights (`IslandShape.LandAt` with the tile's own heights for the
  slope: the maker's own `GroundAt` at every grid point, `TheGroundOnTheMeshsGridIsTheMakersGround`), `MadeLook.Sea`
  under the sea; `MadeLooks.Drawn` and `Far` are what the raising and the far view draw (below, I08). `MadeIslands.Stop()` gives the plan's own squares back.
- **Its look in play (I08):** a generated island's ground mesh carries its biome's look at each point (`GroundStep`:
  the mesh's second coordinates, linear colour, a = on land; a river or lake point has the vertex colour's a at 0) and
  `GroundLookStep` sets `_MadeLook` on its ground's two renderers and the biome's palette (`GroundPalette.Of`, for the
  grass) on the island; `Boat/Land` draws the look over its own sand and turf, keeping its grain, wet sand, worn ways and
  coral, and draws rivers and lakes as still water (flat, glossy). **Sand and ways between the grid's points (F41):** the
  look a point carries is the ground under its beach or way (`IMadeGround.UnderAt`, `IslandShape.Under`), and the mesh's
  third coordinates (`MadeLooks.Drawn`'s `over`) carry the offset to the nearest way's middle and its half width
  (`IMadeGround.WayAt`, within `MadeGround.WayDrawnWithin` points of its edge, kept `MadeLooks.WayShown` over 0 so a point with none, or a rock's mesh with no third coordinates, draws no way) and the beach rule as a signed field
  (`IslandShape.Sand`, kept `MadeLooks.SandShown` over 0); the shader's `MadeOver` draws sand where the field is over 0
  and the way where the offset is within the half width, so the sand's edge follows the maker's rule between points and a
  2.4 m path on a 2 m grid is a line, not dots, and the grass's shells keep off both (`GrassPlan.Clear`). Before, the
  biome's colour of each point was blended across the triangles: a stair-stepped sand edge, ways as dotted squares
  (`MadeLookTests.SussWaysAreDrawnWholeNotDotted`, `SussSandBorderFollowsTheMakersGroundBetweenTheGridsPoints`: Sus's
  way middles 70% drawn before, 100% after; its sand edge 17.5% on the wrong side before, 1.6% after). The far shape takes the same looks
  (`IslandFar`, `MadeLooks.Far`: 0.9 of the chart's colour in linear light, mottled; before I16 the chart's sRGB colour was
  taken as linear and the far shape stood a third brighter than the raised ground where one hands over to the other, 2 km
  from the island's middle: `views/views.mjs tools/views/far/made-island-handover.txt <folder> --game -made-islands`, then
  `python tools/views/handover.py <folder>` sets the land's colour either side against each other). Pictures: `views.mjs tools/views/far/made-island-looks.txt
  <folder> --game -made-islands`; https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/I08/.
- **Toned to the hand-made islands (F42, the user's look 3):** a land look is drawn at half its light and three quarters
  of its colour (`MadeLooks.Toned`), in the ground's mesh (`Drawn`, its a at 2 for a toned look), the far shape (`Far`)
  and the blades (`GrassPlan`'s patch carries `Drawn` in its second coordinates; the palette's grass is toned too), and
  grained by the island's layer map as the home island's turf is (`GroundLayers.hlsl`'s `MadeTurf`: lush hollows, dry
  ridges, worn earth, its tone, a quarter of the wind's pale bands) in `Boat/Land` and `Boat/Grass` alike. The beach,
  the water and a white look (`MadeLooks.Pale`: chalk, snow, salt, bone) are kept as they are, and so are the rocks.
  `MadeLookTests.TheDownsGrassIsTonedAndItsChalkKeptWhite`, `TheBladesTakeTheGroundsLook`; pictures in
  `docs/design/studies/F42/`.
- **Its rocks and its worked banks (F39):** a made island's rocks are each drawn in a stone of its biome
  (`IMadeGround.Stone(kind)`, `MadeGround.RockOf` over `Nature.StoneLike`: an outcrop the stone of its high ground, a
  boulder its boulders, scree its scree, a beach stone its shingle, a column or block its cliff's stone; never sand, mud
  or earth; dark boulders, slabs and scree greyed by the weather, `MadeGround.Weathered`), carried in the rock mesh's second coordinates with `_MadeLook` on both rock renderers, as the ground's
  looks are. Before F39 they took the palette's rock, the biome's cliff colour, so the downs' boulders stood chalk white.
  Ground made steep only by the island's works (a city's terrace bank, a cut for a way) is drawn as the land it is, not
  as cliff (`MadeGround`'s tiles, `IslandShape.UnworkedSlope`: the slope before the works but with the rivers, so a
  gorge's walls stay cliff); the maker's own `GroundAt` still calls it cliff, so nothing is planned on it (Rik's terrace
  bank was a white chalk patch). `MadeLookTests.NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook` (long) counts
  both over seed 1's first ten crossings and first four cities: 6998 rocks and 1385 grid points before, none after.
- **In play, behind a switch** (I07): `MadeIslandsSwitch.On(args, kept)` (plain, `MadeIslandsSwitchTests`): on with
  `-made-islands` on the command line, or with the menu's Debug page's Advanced row "Generated islands" (`Settings.MadeIslandsKept`,
  from the next start); a run a tool drives (`-tour`, `-bench`, `-views`) ignores the kept choice. `../MadeIslands/MadeIslandsInPlay`
  installs it before the scene loads (`ISLANDS made by the island maker` in the log); off, nothing changes. A crew machine
  started without it takes the host's switch and seed (C77, `../City/CLAUDE.md`). Arrivals: `bench.mjs ... -made-islands -bench-arrive
  "<name>@<x>,<z>;..."` (from 5.2 km to 1.4 km off the island's reach); pictures: `views.mjs tools/views/far/made-island-views.txt
  <folder> --game -made-islands`.
  **Cliffs drawn on their faces (F39):** a point whose ground is `Cliff` (steep across both its sides, what play and
  the cities go by) is drawn in the cliff look only where it falls on both sides, steeper than
  `MadeGround.CliffDrawnFrom` (1.4, about 54 degrees; `MadeGround.FaceSlope`); a rim, a foot or a 45 degree bank is
  drawn as the land it is (`IslandShape.LandAt` at its gentler slope), so the downs' white chalk (`white chalk`,
  0.92, pale and so never toned) no longer paints the flat top above a cliff or a turfed bank white. `Boat/Land`
  grains steep made ground in a look that is not turf as rock (`CliffGrain`: streaks down the face, bands across),
  the cliff rocks too, so chalk is not drawn flat. Over seed 1's ten crossings and first four cities, pale cliff look
  on ground under 54 degrees went from 4231 points at 2 m to 96 (each within 2 m of a sheer face, where the look's
  4 m cells meet); `CliffLookTests`; `unity/Builds/pictures/F39/before-after.jpg`.

- **Made off the main thread in play** (I12): `MadeIslands.Use(true)` (what `MadeIslandsInPlay` installs) never makes an
  island on the asker's thread: an island asked for and not yet made is given at once as its recipe's **outline**
  (`MadeIslands.Outline`: an `IslandPlan` with the recipe's radius, stretch, peak and reef and `outline` set, its ground
  the plan's own sums, on `OutlineHills` hills along its turn so it stands about as high as the made island will: before I15
  it had none and stood 2.5 m high, under the horizon from 5 km; `MadeIslandsOutlineSeenTests`; since I16 its peak is
  `OutlinePeak`, the highest of its recipe's own shape on a 32 x 32 grid, about 1 ms, so it stands no more than a tenth over
  its made island and never shrinks as it comes in; under `OutlineLowest` (5 m) it is a dune, and it draws no palm crowns), and queued; `Workers` (1) makes the queued islands whose reach is within `MakeWithin` (12 km)
  of `IslandPlan.Focus` (the eye, set by `Islands` each frame), nearest first, each with its ground's tiles worked
  out before it is handed over (`MadeGround.Warm`), and say so by `IslandPlan.Changes`. Who asks and what each needs:
  the far view (`Reach.Wanted`) the outline and height, until made (`FarShapes` remakes a shape when its island is
  made and swaps it in when ready); the clouds over land, whirlpools, the swell's bend and the birds the place and
  outline; the raising (`Islands`) only made islands: an outline within reach is not raised and `Islands.Ready` is
  false until it is made. A made or outline island's far shape is laid on at most `IslandFar.MadeMostPoints` (160)
  points a side. `MadeIslands.Use()` (no argument, the core's tests and tools) makes on the asker's thread as before. The worker makes only the islands of
  the seed the view is on (`IslandPlan.FocusSeed`, set by `Islands` with `Focus`; `AnySeed` when no islands are in play, the
  core's tests): an island asked on another seed stays an outline (T123: after a load at a city the old seed 1's islands at
  the city's place were made whole, 2.8 s of the worker's).
  `MadeIslandsBackgroundTests` (long). A made island whose reach is over `LetGoPast` (15 km) from the focus is let go
  again at the worker's next turn (`LetGoFarFrom`; `Held`, `LetGo`), and given as its outline and made again if asked
  for (I13, `MadeIslandsLetGoTests`); `IslandPlan.Making` counts the islands being made or raised on a worker.

- **The island cache (T124, `IslandsKept`, `KeptGraph`):** `IslandsKept.SettledIn(folder, fingerprint, worldSeed, key, recipe,
  grant, order, out kept)` is `Fitted` and `Settle` read from a file when one of the same key (`KeyOf`: the world's seed,
  the island's key, its grant, every field of its recipe and the city's order) is kept under the fingerprint, else made and
  kept (written to a `.part` and moved in). `KeptGraph` writes every field of every object (floats bit for bit, shared
  objects shared, lists, arrays, dictionaries and sets rebuilt with their comparer, a delegate by its target and method)
  and an object of a catalog (`KeptGraph.Catalogs`: `Biomes`, `SiteTypes`, `SightTypes`, `CityThemes`, `CityPlanRules`) by its place there,
  read back as that very object and checked by its own fields; what it cannot keep it refuses and the island is made. A
  file carries its fingerprint and a hash of its body; one that differs, will not read or is spoilt is made again
  (`IslandsKept.Refused`, `LastRefusal`); a new fingerprint's folder lets the others' go. The game's fingerprint is its
  assemblies' (`OfAssemblies`: `Boat.IslandMaker`, every `Boat.*` assembly it references followed through theirs
  (`IslandsKept.Reached`, B468: the building kit, the path kit, the material library and the city kinds' words too, whose
  changed method bodies leave the island maker's own bytes alone) and Unity's core module, each compiled deterministically,
  so the same code is the same id), its folder `MadeIslandsInPlay.CacheFolder` (the build's `IslandCache` beside
  `Boat_Data`; the Editor's `unity/Builds/island-cache`; a Mac's `Application.temporaryCachePath`), off with
  `-no-island-cache`; `ISLANDS kept in` in the log, and `SAVE at a city` says whether the city's island was read. The
  core's (`core/World/IslandsKeptInTheCore`): `.cache/islands` in the repository, its fingerprint the hash of the files of the same
  assemblies' folders, read from `Boat.IslandMaker.asmdef` and the `.asmdef`s it names (`IslandsKeptInTheCore.Sources`, a
  sub-folder with an assembly of its own left out), and `core/UnityMath`; `IslandsKeptTests` fails when the island maker
  references an assembly the fingerprint misses; `CityPlanTests.Settle`, `CityTool.Settled` and (T128) the core's
  tests and tools that made an island each time read through it (`IslandsKeptInTheCore.For`, `Of`, `Settled`), but three
  about the making itself (`../../../../../tools/CLAUDE.md`, T128). Mono and .NET lay different cities (Mawas 329 plots in Mono, 331 in .NET), so the two never share a folder: Unity's Mono
  sums floats in double and .NET in single, so squares, streets and their names part (B382, `docs/design/studies/B382/`).
  `IslandsKeptTests`: a cached Mawas the made one byte for byte and its ground bit for bit, nothing a static holds copied,
  a changed fingerprint or a spoilt file made again. Mawas in the Editor: made 13.0 s, read 0.05 s, 629 KB.
- **Steps of detail (I14):** a generated island in play comes in three steps, each made on the one worker, nearest first,
  and each drawn by the far view (`FarShapes` remakes its shape when the plan's `Detail` rises, and keeps its shape but
  takes the lighter plan when it falls, so the made ground is let go): the **stand-in** (`outline`, `Detail` 0, the
  recipe alone, at once, at any distance); the **coarse** island (`coarse`, `Detail` 1, `MadeIslands.CoarseOf`: the
  maker's own shape, `Fitted`, without its sites, on `CoarsePoints` (160) points a side, worked at once: about 0.1 to
  0.16 s and 3 MB for the city on the PC's core build), within `MakeWithin` (12 km) off its reach; the **whole**
  island (`Detail` 2: shaped again, its sites and earthworks settled, its ground's tiles on the mesh's grid: about 5 s
  and 37 MB for the city), within `WholeWithin` (5 km), which the raising alone waits for (`Islands` raises no
  outline or coarse plan) and which is let back down to its coarse step past `WholeLetGoPast` (6.5 km), and all of it past
  `LetGoPast` (15 km). Each step's cost: `MadeIslandStepsCostTests` (the Editor's file, built by the core; long). The
  coarse shape is the whole one's but for the sites' earthworks: its far shape stands within a fifth of the whole's height.
- **What a long sail holds (I16):** `MadeIslands.Holding()` says what the maker holds (whole, coarse, stand-ins, ground tiles
  and their MB, waiting) and `Busy(focus)` how much is left to make near the eye; the bench's sails print them with the far
  view's and the birds' at each end, and `-bench-weigh` lets each holder go in turn at the end of the last sail and weighs
  the managed heap after each. Measured (I16, the gorge's sail): the raised islands held most of it (89 MB in five), as
  managed copies of their meshes; a raised island now keeps only its grid's heights and colours once its meshes are made
  (the grass is laid from the heights, `GrassPlan.Near`), and the surf's field only in its native array and textures.
  `MadeIslandsMemoryTests` (long, the core) sails the maker alone past the gorge island and back and weighs it at each end,
  both ends come to over the same last 10 km: an island made whole within 5 km is kept to 6.5 km, so a maker new at the
  start holds less than one that sailed there (#1799). `MadeIslandsLetGoTests` holds the 6.5 km.

- **Rivers and gorges** (D35): `Gorge.River(shape, gorge)` gives a `GorgePlan` (the river's points with ground,
  bed, half width and wall; the falls and the bridge; the rim walk's start and the lookout); `RiverWork` carves it
  (`IslandShape.rivers`; `IslandGround.River` where the water is); `Gorge.Sees`, `Eye`, `Lip`, `Pool` for the
  views. `WayFinder.Span` is a rope bridge (`WayKind.Bridge`, never touching the ground), `WayFinder.Along` a way
  along a given line (the rim walk).

- **Hill lakes and springs** (#1593): `SitePlanner.Plan` first calls `HillWater.Lay(shape, full)`, so every island planned has
  `IslandShape.Water`. On a wet, high island (`HillWater.Wants`, as its river; not one of inner valleys, which its own streams drain) that is no city's it runs the `Flood` on the
  island's own ground: the hollows over 1 m deep, 2,000 m2 and a five-hundredth of the island, the five largest at most and none by a landing, are `lakes`
  (`HillLake`, read again at 2 m), and every other hollow is ground filled to its lip (`Raised`, in `IslandShape.Natural`).
  In a lake `Height` is the flat water, `LakeBed(p)` the ground under it, `LakeOn(p)` the lake; works, rivers and ways never
  cut the water nor the 4 m of bank round it (`Banked`). `HillWater.Springs(shape)` is where springs rise, best first (the
  lakes' outlets, then the stream heads, none on a crest), but on a great city's island, whose plan is laid round its
  sites, they stay on the ground they had; on an island with no lakes its flood runs only when a spring is
  first asked for. The river runs through a lake and leaves over its lip; a lake it misses has `Gorge.Stream`, to the sea or
  into the water it meets. Ways go round (`WayFinder.Find`'s `water`), and one that would end in a lake ends on its shore.
  `Water` is a property so the seeds' prints (`IslandSeedsTests`) move only where the ground, a site or a sight does.
  `HillWaterTests`; `dotnet run --project core/Islands -c Release -- water <folder> [trial|springs]` draws the twenty
  islands of #1119 and #1316 from above.

- **Views** (D36): `SightTypes.All` (`SightType`: where it stands as `SightPlace`, its size, how far it is seen, its
  `tell`, when it `shows`, the `VantageKind`s it is seen from, its biomes; `flat` ones seen only from above); a biome's
  `canopy` hides what lies beyond the forest. `Views.Plan(shape, sites, lay)` (run by `IslandMaker.Shape` after the
  ways) gives `IslandViews` (`plan.views`): each `Sight` with its `Vantage`, its `ApproachKind` (`Trail` to its vantage,
  `Track` to the sight, `Wild`), whether a way `reached` it, how it is `found`, and its `reveal`; `Faults(shape)`.
  `Views.AcrossTheSea` and `SeenMetres` for what a summit sees on other islands.

- **Life** (D37): `Natures.Of(biomeId)` is a biome's `Nature`: its `Plant`s (a `PlantLayer`, a `PlantHabit`, heights, the
  grounds they grow on, the plants they grow `with`, what they give), its `Stone` (`StoneKind`, `StoneShape`,
  `StonePlace`, colour, sharp) and its `Animal`s (a `LifeRole`, a `BodySize`, when `ActiveAt`, ways, what it `eats`, its `tell`,
  `strangeFrom` for myths, and `met`: five of the 17 creatures of myth are met, each by a rule of its own, twelve only told
  of). `IslandNature.For(recipe, size)` is an island's own share: by its size (`Nature.RoomFor`)
  and seed, hunters only with their prey, and of the myths only the sleeping giant (K43). A new plant, stone or animal is an entry in `Natures.cs`.

- **What grows and what is laid (I09):** `IslandGrowth.For(shape, sites, worldSeed, weatherFrom, ground)` (`Growth.cs`; the
  game is to pass `GroundLayers.WeatherFrom(worldSeed)` and the plan's own `MadeGround`, so it reads the drawn ground; without
  one it makes its own) plans an island's plants in 64 m tiles (`Tile(i, j)`, `Near(local, within)`, `Every()`; each tile
  from the seed and its place alone, so any order lays the same tile; thread-safe, a worker's). `Growths.For(biome)` gives
  each of the biome's `growth` names a `GrowthRole` (canopy, lone tree, undergrowth, ground plant, shore plant, hedge,
  grass) and the `ForestTrees.Kind` it is drawn as (a palm when `palm`; `placeholder` where the kind only stands in);
  a name not in `Growths` fails `EveryBiomesGrowthIsDrawnAsAKindTheGameDraws`. A tile holds `trees` (`ForestTrees.Tree`,
  the island's frame as the forest island's, with `treeGrowth`), `palms` (`GrownPalm`: foot, height, lean in metres and
  which way, how coastal), `grass` (16 x 16 cells of 4 m, 0 to 255) and `ways` (`WayPiece`: the stretch of each of
  `shape.ways` in the tile). The forest stands on low and mid ground no steeper than `Views.SteepestWood` (the views'
  canopy), its cell from the canopy (0.3 of it, 3.5 to 8 m), its height the biome's `canopy` times 0.8 to 1.15, lower
  to the weather (`weatherFrom`, within 160 m of the shore), high up (from 0.6 of the peak), on steep ground and within
  40 m of the sea (palms not); a biome with no canopy has lone trees on a 16 m grid. Nothing stands on cliffs, beaches
  (but shore plants), ways (`WayClear` past their half width), rivers, lakes, fields (but hedges, on `FieldPatch.Plot`'s
  hedge lines), within 0.9 of a site's radius, `LandingClear` of the trail's landing, `TrailClear` of the trail or
  `ViewClearing` of its view. **The trail** (`trail`, `GrowthTrail`): from every landing (`Landings()`: the anchorage's
  first, then `IslandCheck.Landings`, each walked inland to 1.2 m up) over the drawn ground's own grid, each step no
  steeper than `HillPath.Walkable` (0.6), off rivers and lakes and over `WayFinder.Lowest`, cheaper on the ways; the view
  is the highest place so reached with open sea in sight over the bare ground on at least `LeastSeaBearings` of 72
  bearings; the line is pulled straight where the ground allows (`Straightened`) and walked at 0.5 m (`steepest` on the
  drawn ground, `steepestExact` on the maker's own). Where the forest would hide the sea from it, a lane is cut toward
  the sea (`Lane`: no canopy tree whose top stands over the line from the eye to the sea, 12 to 30 degrees either side).
  `IslandGrowthTests` (the Editor's file, built by the core): the six islands' table, the forest's heights, nothing on
  the wrong ground, the trail, any order the same, one island drawn in characters.

- **The great cities' themes, regions and plans (C30, the cities' design):** `CityThemes.All` (nine `CityTheme`s), drawn
  five a world by `WorldSites.Make` (`themes`, `ThemeOf`, `giantKey`; `CityThemes.Assign`: the giant city always the
  giant's, then the city of hulks on the city whose ground fits it best at `HulksFitLeast` (0.5) or more, then the rest by
  greatest fit, nearer home first, no theme twice; the city nearest home is never given a kind that builds no ships (#1657: the
  crew's ship is ordered there, so the white grid and the hulks go to a farther city, where they fit; it moved the kinds of
  22 of seeds 1 to 200, seed 1 as it was); then, on the game's own seed `WorldSites.GameSeed` (1) only,
  `CityThemes.NearestTakes` makes the city nearest home, not the giant's or the hulks', `WorldSites.GameSeedsNearestCity`
  (bone), trading kinds with any city that held it: C67, the owner's answer "Put a bone city near the start", so seed 1's
  Rik, 21.8 km from home, is a bone city on its downs and seed 1 has no chalk city; every other seed keeps what the fit gives,
  `GameSeedCityTests`). Before `Houses` leaves its spare plots open (C67), `CityRehoused.OffCliffs` takes out a house whose ground a street
  laid after it (an infill round's back lane) has banked into a cliff, the houses are filled in again (`Infill`, up to `InfillRounds` times) and a last sweep follows, and once more last in `Lay`. A street the last sweep took a house from and left with over a third of its houses of one form (C74) has one of that form's houses laid wider for another form that keeps the rule (`FormsAgain`, `Widen`: into the room beside it, standing as any plot, off a cliff, the water, the furniture, its doorway and the wall), the outermost first; only where none can is it given to the open plots (`CityOpen.Open`), and the city builds as many again on open plots by the form rule (since the sweep moved into the house rounds the last sweep takes no house from the four bone cities, so none is laid wider). A theme's fit is its biome's weight times its landform's (and, for
  the hulks, its reef's). `WorldSites.names` names every island of a world in the loop prototype's way (`CityNames.For`,
  the port of `tools/loop/rules.js` `nameFor` on `Seeded.Loop`, its hash; cities first, then the rest by key, a
  `NameBook` keeping each unique); `OrderOf(p)` is what `IslandMaker.Settle(shape, grant, order)` takes to lay a city
  (its theme, name and the weather's side, `GroundLayers.WeatherFrom`); without it a city is laid in its own biome's
  best theme. `CityRegions.Make(ws, placed)` gives every island its `Region` (its city, d, D, the share, by lane or with
  its archipelago, at the edge) and its `CityTraits`. `CityLayouts.Lay` makes `IslandSites.city` (`CityPlan`) at the end of
  `IslandMaker.Shape`; `CityMaterials.For(theme, biome)` is always the island's own biome's.
- **A city's size:** `CityPlans.Across` 600 m (the site's radius 300 m, `Sites.cs` reads it). The code's walking pace on
  land is `Sailor.landSpeed` 3.2 m/s (`CityPlans.WalkPace`): 600 m is 3.1 minutes at it, and 8 minutes at it would be
  1.5 km, more than most cities' islands hold (the owner's ruling and the code disagree: a question for the owner). Its
  houses are as many as 600 to 1,500 people at five a house would need (`CityPlans.HousesOf`, the city's size,
  `SizeFrom`, `SizeTo`, `SizeAHouse`: the houses of before K34, kept), a quarter of them poor; its people are each
  house's household (`CityPlot.dwellers`, `CityPlans.HouseholdOf`: one to three by the seed, `HouseholdShares` 60, 30
  and 10 in a hundred, about 1.5 a home; K34, the owner's choice), summed into `plan.people` at the end of `Lay`
  (`CityPlans.Households`), so the bone city of seed 13, Mawas, has 454 people in 296 homes (1,478 before). K35 (the
  owner's answer: "more people per home, but larger houses like apartments"): where a city lays fewer homes than
  `CityPlans.LeastHouseholds` (120), its homes hold several households each, as many as make the floor
  (`HouseholdsAHome`: the bigger buildings first), each household one to three as before (`CityPlot.households`, their
  sizes; `dwellers` their sum), and `CityPlot.storeys` a storey for every `HouseholdsAStorey` (2) households, at least the
  type's floors (`StoreysOf`); every city 175 to 459 people (the cone's Magoth 37 to 175 in its 28 homes, the hulks'
  Mahogo 20 to 178 in 13). What such a home looks like is each kind's guide's (`docs/design/cities/<kind>/architecture.md`,
  "The many-household house", proposed); no kit recipe draws it yet. A town
  lays its houses the same way (`TownPlans.HousesOf`, 150 to 400 at five a house as its ground holds). An island whose land is under
  `HoldsAt` (0.4) of the city's disc cannot hold it whole: the city stays on its island and runs along its shore (no city
  moves, so no chart's city moves). A city's ground: the `Level` earthwork grows with the site (0.85 of 300 m, its rim 0.45)
  but now keeps the shore (`Earthwork.shore`: nothing below 1 m is lifted, a 2.5 m ramp above), so the city's landing
  survives; the giant's, the stilt city's, the caps' and the hulks' themes lay none (`CityTheme.levels`), the giant's and
  the hulks' have a floating quay (`IslandShape.floats`, `FloatingQuay`: a pontoon from the landing out to the ship's
  depth, which `ShipAccess` counts as a quay), and nothing is cut into the giant (`CityTheme.uncut`: every way on it is
  `Way.laid`, which follows the ground without cutting it).
- **A city's island is about ten times the city, grown outward round it as one island (C95, the user, 2026-11-30: "City
  should be like 10% of the island area in most cases ... Only exception would be a city that subsists entirely on
  trade"; on the first try, which grew the whole island and broke 19 of the city tests: "the city's own ground stays
  exactly as it was"; on the second, whose far-side lobe read as a second island on a thin neck: "the island grows
  outward around the city"; and "the giant's island grows as a bigger giant"):** `WorldSites.Make(seed, placed)` ends by
  `CityIslands.Grow`, which gives each city's island in `placed` (but a kind in `CityIslands.TradeAlone`, the hulks) its
  **grown land**: its recipe is the island as fitted (`IslandMaker.Fitted` of the recipe as placed, kept in
  `PlacedIsland.asPlaced`) and the `grown*` fields, a broad island of its biome (`IslandRecipe.GrownLand()`: Valleys, Rolling when low or little, or
  Shelf on a shelf; on the giant the giant's own form and lie, `turn` and `stretch`, so it is a bigger giant; no reef;
  its `grownStretch` at most `MostStretch` 1.3 and its long axis across the harbour's facing, its `grownRough` at most
  `MostRough` 0.22; its peak by `PeakForRadius`, never over the island's). Where: `CityIslands.Harbour` finds the
  harbour (the landing nearest the city's site, `SitePlanner.Plan`'s city on the fitted island, as `Port` takes it:
  its shore and seaward bearing); the grown land's shore runs `RimInside` (40 m) inside the harbour's shore and round
  both flanks of the city, its middle inland of the harbour (straight in, or turned up to 40 degrees, `Turns`, where
  that gives 15% more land). Its size: as large as brings the island's land (`LandOf`, a 36 m grid of `IsLand`) to
  `LandWanted` (360 ha since D63, 195 before; a city is 5 to 7% of it, and none of seeds 1 to 20 is under `LandLeast`,
  300 ha), found by halving (`Halvings`); smaller where its land would come within `IslandLayout.Apart` of another
  island, over `PastSquare` past its square's edge (as far as the game's `Near` looks) or within `HomeKeep` 4 km of home. `EstimatedLand` of a grown island is that measured
  land (`grownLand`). Made once a process for an island and its neighbours (a dictionary).
  **How it keeps the city's ground and harbour:** `IslandShape.Natural` is the higher of the island's own and the grown
  land's, and the grown land is held down (`KeepDrop` under it) seaward of a line square to the harbour's facing
  `CutPast` (20 m) past its shore (`keepFrom` along `Away`, the harbour's facing reversed; bent by `CutBend`, faded over
  `CutFade`), so a bay the city's harbour lies in stays open sea, and, once the city is laid, under
  `IslandShape.keep` (`CityKeep`, an 8 m grid: the city's built extent, its waterfront, wall, towers, slip and the water
  its ship swings in, 1 within `Pad` and faded over `KeepFade`). `Settle` on a grown island settles the island as
  fitted (`IslandRecipe.Bare()`), so its sites, ways, city and all its earthworks are those of before, takes them over
  (`TakeWorks`) and sets `keep`; `Fitted` of a grown recipe is that recipe. `BeachAt`, `CliffAt`, `ReefAt` and
  `LandAt`'s heights answer for whichever ground stands higher (`GrownWins`). `Reach` and `LandReach` take in the grown
  land; `OwnReach`, `OwnLandReach` and `OwnEstimatedLand` are the island's own. The island's own ways that the grown land
  now stands over keep their cut and fill limits (`Way.Apply`), so a way of the old island may run in a cutting there.
  The coarse step has the grown land without `keep` (it has no city); the stand-in (`MadeIslands.Outline`) is the
  island's own outline at the grown reach. The city's ground on the grown island is its ground before, cell for cell,
  and its quay, anchorage and plots are where they were (`CityIslandsTests.TheCitysOwnGroundStaysAsItWasOnTheGrownIsland`,
  long; the `hinterland` tool's "city's ground" line). **One island, no neck:** `IslandNeck.Of(shape, step)` (or of a
  picture's land) cuts the land into `Strip` (32 m) strips across 36 bearings and gives the narrowest strip with a fifth
  of the land or more on each side against the mean width that way, the worst bearing's: a round island about 1.0 to
  1.1, the second try's lobes 0.45 (Nelo) to 0.76; `CityIslandsTests.TheGrownLandRingsTheCityAsOneIslandWithNoNeckAndItsHarbourOpen`
  holds every grown city of five seeds at `NeckLeast` 0.85 or more, its harbour's water open and the giant's of its own
  form. Measured by `CityExtent.Of(shape, plan)` (the city's built extent: land within `Pad` 12 m of a plot, a green, a
  square or a city street, the closes between filled; on the water too for a city that floats) over the island's land;
  tools `hinterland [seed:which ...] [--png <folder>]` (with each island's neck before and after) and `neck <png> ...`
  (core/Islands), study `docs/design/studies/C95/`. Before and after: Rik 0.14 to 0.13, Mawas 0.32 to 0.12, Perinen
  0.14 to 0.13, Woval 0.67 to 0.11, Nelo 0.15 to 0.09; seed 1's giant (Per) 0.17 to 0.07 (7.5%), cone (Niras) 0.35 to
  0.12, birds (Fan) 0.15 to 0.08; the hulks (Magoth) 0.19, not grown.
- **The hinterland (C95):** `Hinterland.Plan(shape, sites)` plans a city island's land outside the city on an 8 m grid
  (`HinterlandUse` a cell, `areas` by use, `places`: `HinterlandPlace` villages, farmsteads and fishing hamlets, each
  with its `road`, a `Way` from the nearest gate or village, `WayFinder.Find`). Since C96 `Settle` lays it on a city's
  island (`Hinterland.Lay`: `IslandShape.hinterland`, so the island cache keeps it) and play draws its land: D30's field
  patches on its farmland only (`FieldPatch.only`), each plot its crop; gardens as holdings of beds, pasture the biome's
  grass or rye pasture where the biome's ground is not green (`Hinterland.Looks`, through `IMadeGround.Look(look,
  local)`); woods grown with trees (the biome's lone tree where it has no forest) and no tree in the farmland, gardens or
  pasture (`IslandGrowth`). `CityIslandsTests.TheBoneCitiesHinterlandsAreLaidOnTheirGround`,
  `RiksWoodsAreGrownAndItsOpenGroundKeptClearOfTrees` (long).
  **Whole fields and holdings (C96, the user: "Smooth them first"):** the hinterland's field patches lay whole plots
  in straight rows, kept in `Hinterland.plots` (`FieldPlot`, none over another, a half plot where a whole one will not
  go, found by `PlotAt` on a 16 m grid; one `FieldPatch` with `plotted` stands for them all in `IslandShape.fields`) (`FieldPatch.Whole`, `HinterlandFields.Lays`: its middle inside the patch and its middle and four corners on the
  farmland, so a field's edges are the plot's own straight lines, never the 8 m cells; no bend along its rows), its
  hedge round all four sides, and the slope is not asked point by point (the farmland is already gentle); a garden is
  drawn as beds only where its whole holding lies on the gardens (`Hinterland.WholeGarden`, holdings staggered row by
  row, `HoldingCorner`). What a plot or holding does not fill is the biome's own ground, a grass margin.
  **Its roads and villages:** `Hinterland.Lay` draws the roads to its places as the island's ways (`Way.laid`, nothing
  cut; `Way.hinterland`, which the plan's own ground leaves out, `GroundAt(p, step, false)`, so planning again gives the
  same plan), stopping `FarmsteadShort` short of a farmstead and `HamletShort` of a hamlet so their pieces stand off
  them; and on a bone city's island a village at each of its village places (`Hinterland.villages`, `VillageLaid`):
  `City/BoneVillage`'s plan turned to its road's last bearing (or the next of ten turns that puts more of it on firm
  ground, `VillageLowest`, `VillageSteepest`), its spine and rib lanes laid as ways, its pieces dropped where the ground
  is not firm, and no field, garden bed or tree inside it (`InAVillage`). `BoneVillageTests`.
  The open land's edge (pasture, gardens, fields' margins and the villages, rye pasture where the biome is not green)
  is the hinterland's cells smoothed over `OpenReach` cells (`OpenNear`), not their 8 m steps; the ground's 4 m grid still
  draws any colour edge as small teeth, so a field's edge is drawn as a wall in play (`City/Look/CityFieldWalls`).
  The land is
  filled outward from the city by the walk over land, ragged by a broad noise: a quarry and a mine first on the highest
  rough ground 150 m or more out, then the kind's own ground (bird cliffs on cliffs, salt pans on low flat ground, kelp
  wrack within 60 m of the sea), then gardens and fields (no steeper than 3 in 10), cap fields and pasture (1 in 2),
  woods; the rest is wild (beaches, cliffs, high ground). Villages one to every 80 ha of hinterland, 450 m or more from
  the city, 500 m apart, on flat settled ground; farmsteads one to every 15 ha of gardens, fields and pasture, 160 m
  apart; fishing hamlets one to every 60 ha, on a beach 400 m or more from the city, 500 m apart; spread farthest first.
  The shares by kind (`Hinterland.Kinds`, from each guide's goods and materials, accepted by the user 2026-11-30), of the
  hinterland's land: fields only where the biome is farmed (else they are gardens), woods only where it grows trees
  (else pasture), no quarry or mine on an uncut city (the giant):

  | Kind | Gardens | Fields | Pasture | Woods | Quarry | Mine | Its own |
  |---|---|---|---|---|---|---|---|
  | chalk | | 40% | 30% | 12% | 2% | | |
  | bone | 12% | 22% | 15% | 10% | 3% | | kelp wrack 10% |
  | cone | 20% | | 10% | 20% | 5% | 3% | |
  | giant | 10% | | 40% | 8% | | | |
  | hulks | | 35% | 20% | 15% | 3% | | |
  | birds (cliff) | 15% | | 20% | | 2% | | bird cliffs 15% |
  | salt (grid) | 10% | | 10% | | | | salt pans 30% |
  | stilt | 15% | | | 35% | | | |
  | caps | 10% | | | 20% | | | cap fields 30% |

  D30's own field patches (`IslandMaker.Farmland`) are laid by `Shape` as before and replaced on a city's island by
  `Hinterland.Lay`'s, which follow the hinterland's farmland (C96).
- **The plan's rules and the one list of buildings (C104; the study `docs/design/studies/city-kind/`, round 3):**
  `CityPlanRules.All`, one a `CityLayout` (`Of(layout)`, a theme's `Rules`, a plan's and a `CityWork`'s `Rules`): the
  streets' half widths by rank (`majorHalf`, `minorHalf`, `laneHalf`: 4, 3 and 1.5 for every shape, as C94 ruled), the
  places (`wellShrine`, `gateYards`, `innFire`), the `wall`, the `terrace` (the chalk city's 10 m, C107, the user's "taller
  terraces": 4.35 m on Tonos before, a twentieth of the peak, where a plan names none) and the roles it `lays`; before, constants in
  `CityLayouts` and fields of the theme. A town's theme takes `ForTown` (the widths and terrace, no places or wall, as
  before). Held by its own catalog so the island cache keeps them by place, never copied (`IslandsKeptTests`); a plan
  stores no rules of its own. A theme's `buildings` are its kit's laid needs in the kit's order (`CityThemes.Built` over
  `KitBuildings.Of(kit).Needs`): the zone (by role, `CityZones.ByRole`, unless the kit says), floors, a shop's sign and
  word, trade, smoky, noisy, water, wades, floating and a hulk's berth are each `KitType`'s; a type the plan does not lay
  (a market, a street piece, the giant's scale smith, the caps' cap tower, the hulks' small hull) says so (`laid`).
  Before, each theme listed its buildings again by name and size, and four name tables gave the smoke, noise, water and
  trades. The kits of the grid, the giant, the stilt city, the caps, the cliff and the hulks were put in the plan's order
  so every plan is the same.
- **Roads in ranks** (`RoadRank`, the plan rules' `HalfOf`, `CityLayouts.GradeOf`): major roads 8 m wide at 1 in 12 (`WayKind.MainStreet`'s
  grade), minor streets 6 m at 1 in 8, lanes 3 m at 1 in 5 (C94, the user: "Narrow to 8/6/3"; 12, 8 and 4 m before; every
  kind of city the same, no kind's guide naming a width); where the ground is steeper a way climbs as steps
  (`Way.steps`). Laid in that order: the main street from the quay to the market and on to the great building, the
  theme's own major shape, the road out; then the minor streets; then lanes, the joins at dead ends (`JoinEnds`, within
  90 m) and a footpath to any plot that fronts none. Only the main street from the landing is cut into the island's ground
  (as before); the plan's other streets are `laid`, at the heights of their graded line. Every plot fronts a street
  (within 10 m), lies within 260 m of a major road and 600 m of the market; no dead end is over 120 m but by design (a
  rib, a girth, a gallery or a boardwalk ending at the water or the cliff).
- **Tonos on 10 m terraces (C107, the user: "taller terraces"):** chalk's plan rules cut its ground in 10 m terraces,
  their banks cliffs the plan crosses by stairs; Tonos houses 239 homes of 239 (190 at 4.35 m). With them: the chalk cross
  street leaves the market at least `CrossOffGreat` (60 degrees) off the road to the great building where one of its
  bearings allows (`Chalk`; at 30 degrees the two ran side by side and forked); a workshop with none beside it takes the
  plot of the house next to it for its row mate, the house laid again on an open plot (`RowOnAHouse`, only where no two
  workshops stand in a row); a street is cut back at a terrace's edge only where its end falls (`AtTheTerraceEdge`: a
  steep climb at a lane's end made a stair whose head was below its foot); and after the road joins and the wall, a plot
  left with no street (`CityJoins.Mend` cut it back) gets a footpath from its front square onto a street within
  `FrontingMost` (20 m) or onto a street's end along it, near no other street (`Fronting`, `FrontingTries`), else a home is
  laid again on an open plot and another building moves to a street within `MoveMost` (`Moved`); a building other than a
  home on the wall's line moves inside or outside it (on the wall's list) or is left out and said why (Fapa's windmill,
  seed 15). Round 3: a street's hook is not taken out where that leaves a building other than a home fronting nothing
  (Tonos's burial ground), the drawn grid is carried down past a street's end as far as its triangles reach (Nerarin
  Lane), a land gate is laid where no land-side gate's way leads 20 m out (Malok), a cliff-top tower stands where its
  drum's ground falls under 1 m, and the street beds' banks keep off the wall's towers and turrets (Lor's and Peloth's
  towers stood 0.34 and 0.37 m lower than their `overSea` said; both are `CliffTopped` samples again). The bone cities lay as before (`city 13 bone`, `city 1 bone`, `city 15 bone`).
- **One main street, gates on the main roads, the terrace's lanes to their ends (C123, C128, C135):** a theme whose plan
  rules give a street order (`CityPlanRules.mainStreet`, `street`, `lane`, `CityStreetOrder`: chalk's only) lays its main
  street from the landing to the market and on to the great building at the order's width (`MainHalf`, 10 m; `MainStreet`),
  marks the walker's way from the quay to the great building's door the main street before the wall (`CityMainStreet.Mark`,
  `MainMarked`: by `CityNetwork.RouteNodes`, the narrower ranks dearer), widened where no plot stands; then fills its gaps
  with workshops (`MainFilled`, `TownCore.Rows` and `Gaps` outside the core) and trades its homes for workshops
  (`MainShops`), and last gives each street its order's floor (`CityStreet.floor`, `CityMainStreet.Floors`), which play
  draws (`CityPaving.SurfaceOf`). The wall leads a lane's crossing on no major road round outside it to a major road's gate
  within `FoldGates` (`CityWallRoads.ToTheMainRoads`; `GatesOffTheMainRoads`, `MainRoadsUngated`). The rows' measure leaves out a
  lane's metres beside the market's stalls and troughs and the small squares (`CityRows.Unhoused`), and the row filler first
  draws a row house standing back off a gap to the building line (`TownCore.Closer`), then fills each gap (`Gaps`). Tonos:
  the main street 326 m, 94% on it, 10 m, fronted 32% (11% before) and 71% of that by shops and works; 6 gates, all on major
  roads (a seventh on Mon Lane before); the terrace's lanes 80.4% fronted. Bone's plans byte for byte. Tool `mainstreet
  [seed:which] [--pieces] [--street <name>] [--near x,y]`; `rows ... --main`. Tests `CityMainStreetTests`,
  `CityWallTests.TonosGatesStandOnItsMainRoadsAndEachMainRoadAtTheWallHasAGate`, `TownCoreTests`.
- **Roads leave by one gate each (C138, the user, 2026-12-07: Tonos's 6 gates stood on 3 major roads that each went out
  through one gate and came back in by another):** in `CityWalls.Lay`, once the line is laid and its outlying plots
  settled, `OutAndBackIn` reads the city's streets outside the line (a point every 2 m, joined where an end comes within
  their half widths and `JoinWithin` of another street, or onto a square or place outside), takes off every branch that
  ends outside (a leaf at a time), and keeps each network left that reaches the line at two crossings or more
  (`LoopGatesApart` 20 m apart), one of them on a run; one over `CityCornersInside.OutsideMost` (60 m, longer than C98's corner,
  which `CityCornersInside.InsideTheWall` still cuts) is taken in: the line laid again with its streets as built ground and the
  outlying things within `LoopTakeClose` (30 m) of it, or of one so taken, taken back in (`TakeIn`), kept only where the
  streets (the island's paths too) then cross the line fewer times (`Crossings`), else put back as it was; up to
  `LoopPasses` (3). `CityWall.loopsIn` counts them, `CityWallLoops.RoadsOutAndBackIn` counts what is left. Tonos: Riru
  Street's loop south-west (out at one gate and in by two, with Hamu Street's end, through a square outside) and Nilonen
  Street's north-east (through the lean-to cottages outside) taken in; 6 gates to 1 (Hamu Street's, to the summit's mill
  and the island's path west), the bank 1,829 to 1,673 m, homes outside 23 to 1; the main street as before. Seed 24's
  chalk city (Fari and Zelith Streets) is left as it was: its line laid round them crossed the island's lanes three
  times more. The other chalk cities of the wall tests and the bone cities byte for byte. Tool `mainstreet` prints it;
  test `CityWallTests.TonosRoadsLeaveByOneGateEachAndItHasThreeGatesAtMost`.
- **Each quarter looks its own (C125, from C121's eye-height read: every quarter showed the same grey flint house):** a
  plan's rules may give each quarter kind a look (`CityPlanRules.quarters`, `CityQuarterLook`: chalk's only, so bone's
  plans are byte for byte): its flint houses' `floors` (`CityPlans.Tall` takes it over the standing rule: the hill's 3
  where the plot holds the house and is `tallDepth` deep, the poor quarter's 2 at most), how far `apart` its homes stand
  and the `gap` use between, its lanes' `laneHalf` and its `dressing` every `dressEvery` metres within `dressWithin` of a
  plot of its `dressBy` zone. A point's quarter is its nearest quarter's middle (`CityPlans.QuarterAt`, `LookAt`).
  `CityQuarterLooks.Pack` (before the street beds) slides a home of a quarter with no gap use along its street's side
  toward the last, up to `PackMost`, so the buildings stand `apart` (each plot narrowed to its building; never onto a
  cliff, a street, a square, the wall's room, the furniture, a sign, another plot or below the shore's line);
  `Lanes` narrows a lane to its quarter's half width where no other street ends on it and no home leaves the building
  line; once the households are sized `Gardens` leaves open (the `gap` use) every home of a quarter with a gap use that
  stands nearer than `apart` to the last kept along its side, while two households a home still house them; `Dress` stands
  the dressing by `CityClear`. Play draws the dressing magenta (`KitBuildings.MissingSize`) until chalk draws its
  pieces. Tonos: the poor quarter 1.53 to 1.34 floors, 7.9 to 3.6 m apart at the middle (23 homes packed), its lanes
  2.4 to 2.2 m on average (20 narrowed); the hill 2.24 to 2.56 floors (9 to 19 of three), 6.5 to 11.0 m apart (4
  gardens); the works 74 pieces (sheds, woodpiles, handcarts), the quay 19 (fish racks, net racks, boats drawn up), the
  poor quarter 107 (water butts, washing lines); 239 households in 235 homes. Tool `quarters [seed:which ...]`; tests
  `CityQuartersTests`.
- **Edges between the quarters (C126, from C121's eye-height read: crossing from one quarter to the next nothing said
  so):** a quarter's look may name its `edge` piece and `edgeRank`, the plan rules an `edgeStep` (chalk's only, so
  bone's plans are byte for byte); `CityPlanRules.EdgeBetween(a, b)` is the higher-ranked quarter's piece. Last in `Lay`,
  `CityQuarterEdges.Lay` walks each pair's divide (the line where both quarters' middles are nearest, `QuarterAt`'s own) a
  `Step` (1 m) at a time within `RadiusShare` of the radius, and where it lies among the houses (`Among` 20 m of a building),
  off every street (`StreetRoom` past its edge), square, doorway, mooring, building, the wall and the furniture, on dry
  ground (`Above` the shore's line) that is no cliff, stands a piece every `Piece` (2 m), its facing across the divide;
  where the ground steps `StepRise` (1 m) or more across 4 m the piece is `edgeStep`, facing down, and over `StepMost`
  (2.5 m) the terrace's bank is the edge and none is laid (`plan.edgeBank` metres). Runs of one piece of `LeastPieces` (2)
  or more are kept, each a `CityQuarterEdge` (`plan.quarterEdges`), each piece a `CityThing` in the furniture. Then
  `Mouths`: a street that crosses a divide with no piece within `CrossReach` (8 m) of its side gets a stub of two pieces
  square to it at its mouth, on each side that has room, slid up to `MouthSlide` (6 m) along it. `Crossings` reads each
  street's crossing of a divide and its nearest piece. Play draws the pieces magenta (`KitBuildings.MissingSize`) until
  chalk draws them. Tonos: 348 pieces, 696 m in 72 runs (10 stubs), 71 m of divide on a bank,
  33 of 34 crossings edged (every major road's). Tool `quarters [seed:which ...] [--png <folder>]`; tests
  `CityQuarterEdgesTests`.
- **What a crew can steer by (C122, #940; `docs/design/studies/C122/`):** `CitySights.Of(shape, plan)` reads from the quay,
  just inside each gate, the market and every 25 m of the streets, 1.6 m up, whether the great building shows (2 m of it
  and half a degree, past the ground as laid, the other buildings' far blocks and the wall) and, if not, another landmark
  (`CityPlanRules.landmarks`, the guide's); trees and the giant caps are left out. `CityLandmarks.Lay`, in `Lay` after
  `Gardens`: a city whose rules name a `second` (cone, salt, stilt, caps, cliff) and where over `BlindMost` (15%) of the
  streets, or the quay, the market or a gate, see none, gets that building where the most of the blind places see it, up to
  `Most` (4), on an open plot that holds it, else free ground beside a street (`CityPlotRules.StandsClear`): no street or house
  moves. Every kit's great building stands `GreatLeast` (15 m; afloat 12). `Lay` lays a city again, its great building
  on other ground (`GreatElsewhere` 60 m off, `GreatLays` 3 times, till a major road
  reaches it), where the plan dropped it (Kath, Nelor and Nir had
  none). Bone's, chalk's, the giant's and the hulks' plans as before. Tool `sights [seed:which ...] [--png <folder>]
  [--table <file>]`; tests `CityLandmarksTests`.
- **The slip is served last (C94):** `Ensure` gives the works it must keep a major road in the order they were laid but
  the shipyard last, so works no road can reach (Rik's bone store and drying racks beside its slip) give their ground
  first and the slip's spur then finds a way through it (`Served`); at 8 m major roads Rik's spine slip was otherwise let
  go ("no ground in the city fits it"), the shore search finding none. Its place is where `Waterfront` laid it.
- **The plan's rules at 8, 6 and 3 m (C94, the user: "Fix the 11 at 8/6/3"):** narrowing the streets broke eleven of the
  long tests; each is mended in the plan at those widths (two tests held an old plan's number and were restated, below):
  the main road that reaches the great building keeps its end there through `CityJoins.Mend` (`ReachesTheGreat`: Mawas's
  San Street was cut back 10 m to mitre with Ril Street and its rib hall fronted no street); a dead end the mend stretched
  past `DeadEndMost` is cut back to it at its free end (`DeadEndsHeld`, after `Mend`: Mawas's Toki Lane, 120.15 m); a row of
  homes the wall leaves outside, apart from its line and from the main ground, is a **suburb** (C99, the user: "Mawas's west row
  STAYS OUTSIDE the wall as a suburb and keeps its play green"): `CityWallOutside.Suburbs`, first in `OffTheWall`, counts as outlying
  (`wall.outside`, `outsideAreas`) every plot outside the wall and more than its room and `BeyondReach` off its
  line, in a group (within `Close` of each other) of `SuburbHomes` (4) homes or more, and every area within `Close` of one,
  so its homes stay where the plan laid them and its green is kept (`plan.suburbs`; Mawas's west row: greens 5 to 6, homes
  outside 7 to 30); last in `Lay`, a street front with open plots and no building gets one built on again inside the
  wall or loses its open plots outside it (`NoFrontWhollyOpen`, Mawas's Manor Lane);
  a wall's end carried to the shore takes no way whose last stretch runs along the water (`CityWallShore.AlongTheShore`, the
  test's own measure: within `ShoreClear` of the water a metre must close on it by `ShoreFall`), trying the next cheapest,
  then the terraces, then a cliff top ("every way runs along the shore": Rik's south-west end, which went 62 m down four
  terraces along the shore, now ends in a cliff-top tower as it did at 12 m); a street whose very last piece drops off a
  terrace ends at the terrace's edge with a stair as C88's waterfront ribs do (`AtTheTerraceEdge`: Woval's Zen and Vita
  Ribs, whose ends fell 11 and 6 m in 2 m onto the street below); and a quay landing on a rib so cut moves to the stair's
  head (`StreetBeds` keeps where it was for `Undo`; its bollards stay at the water), unless it lies on another street
  (Rik's landing and Woval's Perus Rib). The crowd's half is the talk's (`../Talk/CLAUDE.md`, a stand on its place's side
  of the wall).
- **Zoning** (`CityZone` on every plot, `Standing` on every house): what needs the water touches it (`BuildingType.water`:
  the slips, the fish landing, the salting house, the try-works, within 8 m of the sea; a slip may stand into the shallows
  to 2 m); what smokes or stinks (`smoky`) is placed downwind (`plan.wind`, the weather's side) and no house of high
  standing lies downwind of any of it (or, for the cone and the giant, `ZoneBy.Height`: none lies below it); the noisy
  (`noisy`) and the smoky are 40 m or more from the high houses; the market where the major roads meet, 30 to 250 m from
  the quay (`MarketFromQuayMost`; a site further out has its market drawn back toward the quay, C32); the stores between
  the quay and the market (within 80 m of the way between them); the smith by water, the miller on the summit, the weaver
  facing north; the great building on the best ground in sight of the sea (it sees open sea on 2 or more of 16 bearings);
  sacred ground 25 m clear of any house; the inn within 160 m of the quay; the poorest quarter of the houses low and
  downwind, a fifth high, dry and upwind.
- **Names and signs:** the city's name is on its quay (and over the gate of each major road through its wall, C52), with its mark; a named
  main or side street's name at its two ends (C37, the user's answer: a lane keeps its name, said in directions, with no
  sign; `CityWords.Signed`); each open shop's sign carries its picture and its name ("Kalinol's chandlery", a sail);
  the great building carries the mark only; quarters are named but carry no sign (people say them). The street furniture
  is `plan.furniture` by kind: a well-head in the market, its stalls, troughs, bollards along the quay, lamp posts every
  25 m and benches every 60 m along the major roads, and the theme's own (rope lifts, lanterns, mooring piles, ladders).
  **It stands clear (C46):** `Furnish` runs last in `Lay` (after the yard, the waterfront's moorings and the doors' quays;
  the signs are laid before, `Sign`), and every piece is stood by `CityClear.Stand`: never within a street's width and
  `StreetClear` (the market's square is open ground), a doorway's step (`DoorHalf`, `DoorClear`, play's rule), a quay's
  mooring (`MooringClear`), a walled building (`Open`: one that holds water, or the market's hall, is not walled) or
  `Apart` of another piece; slid along its line up to 8 m first, then stepped off. A lamp or bench is tried on its side,
  the other side, then a metre further out each time up to `KerbPast` (8 m), and left out where none is clear (81 to 100%
  of their places laid; a hulk's ladder beside its door). **By each inn (K36, the owner's answer "Yes, tables outside"):** `CityFurnishing.InnYard`, last in
  `Furnish` (so nothing else moves): up to `InnTables` (3) tables (`inn table`, each with an `inn bench` either side,
  `InnBenchOff` 0.75 m, facing it) before the inn's door in two rows (`InnFromWall` 2.2 m and 2.4 m on), `InnAlong` 3 to
  10.5 m either side of the doorway, else along its sides; each table and bench clear by `CityClear.Free` and of the
  pieces already stood; and its light beside the door (`InnLightOf`: an `inn fire` for the chalk city (its cresset), the
  stilt city (its mud box) and the cliff city of birds, an `inn lamp` for the rest). The talk reads them into
  `TownGround.tables`, `tableBenches` and `innLights`. Every city of `CityPlanTests` lays three tables and a light. `furnishing [seed:which ...]` (core/Islands) prints each
  city's pieces and what stands in a way, door, mooring or building (`docs/design/studies/C46/`); test:
  `CityPlanTests.StreetFurnitureStandsClearOfEveryWayDoorMooringAndWalledBuildingAndKeepsItsCounts`.
- **Tools:** `dotnet run --project core/Islands -c Release -- regions <seed>` (the five cities and every settlement's
  region), `city <seed> <1..5 or a theme's id>` (one city's counts, zones, roads by rank, what gave, the works absent, furniture,
  signs, cost and its picture in characters), `citytable [seed:which ...]` (the table of houses, works, roads and zones;
  seed 1's five and one of each other theme by default), `towns <seed> <1..5 or a theme>` (a town of each trait level after
  one city, with its picture), `themes <from> <to>`, `households [seed:which ...]` (K34: the 36 cities' people, homes,
  people a home, homes by size, and from their townsfolk the workplaces nobody works at and the most at one;
  `docs/design/studies/K34/`; K35: households and the homes holding more than one, who works at the big works, at the
  other workplaces and at home, `docs/design/studies/K35/`), `villages [seed] [count]` (K35: the home village and the
  first villages and farmsteads, people a hut before and after), `passage [seed] [kind] [--hours] [--speeds <file>]` (C67:
  the way by sea from the starting island and the dock head to off a city's quay's end, each boat's speed off the wind,
  the raft, the canoe and the ship sailed in the world's wind with their minutes plain and hurried and the stops;
  `core/World/Passage.cs`, `PassageTests`; `docs/design/studies/C67/`; since C70 hurried by C70's rules and C67's side by
  side, the stops by cause and the minutes at each top), `nearer [seed] [--grown] [--sail] [--png <folder>] [--speeds <file>]` (C70: the
  islands 4 to 10 km from the starting island, each laid as a bone city with the world unchanged, the best of those
  whose quay lies 6 to 8 km out, the least change (grown, or Rik's island in its place) and the passages;
  `docs/design/studies/C70/`). Tests: `CityThemesTests`, `CityPlanTests` (long).

- **Filled out (C32):** every city lays its houses (its size at five a house, a quarter poor, the shops and the inn taken
  from houses on top): the theme's own rows first, then, while short, `Infill`: narrower plots (`CityTheme.leastFront`)
  on both sides of every street and lane (but the cone's and the cliff's, backed against the face), a second row on back
  lanes behind the streets, new minor side streets (`SideStreets`, every 30 m of free land, 110 m long at most) with
  their joins, and shallower plots, up to three rounds; the white grid instead splits its whole cells into two houses back
  to back and builds on half cells, and keeps its pans to the lowest cells the houses leave (`GridHouses`); each step that
  gave is said in `plan.gave`. Every works, yard, store and sacred ground of the theme is laid (`Ensure`, `Spot`: beside
  any street, or on the shore for what needs the water, from three points along every 3 degrees, stepped inland), joined
  by a **works spur** (a major road from the major roads, kept only if the majors stay one) where it lies off them, or
  stated in `plan.absent` with why; the fish landing may stand wholly on the beach (`BuildingType.wades`). Every theme
  has a yard (the grid's mending slip, the caps' root slip and the cliff's cave slip added), the giant's its floating
  pontoon since C37 (`CityThemes.Pontoon`, `BuildingType.floating`: laid by `CityTrades.Pontoon` on the floating quay's
  line, its head 2 m out from the landing, not on the ground grid; `yardInstead` is left for towns). Every building type names its kit recipe (`BuildingType.kit`, `kitCity`;
  `CityThemes.HasRecipe`); since C36 a recipe of its own name (`CityThemes.OwnRecipe`), or one it is merged into where two
  types are one building (`==` in the kit line, `CityThemes.SameAs`). A yard is 16 x 40 (`YardWide`, `YardDeep`) and
  its recipe keeps the **ship's room** (`KitRecipe.ShipOn`). Towns after their city: `TownPlans.Lay` lays a town of 220 m
  across by the city's layout rule, its plan, house and roof from the city or its own island's best theme by the fading
  rule, its colour and mark the city's, its materials its own biome's, its people as many as its ground holds.
  Tests: `CityPlanTests` (houses, works, the market's walk, recipes),
  `CityBuildingsTests.EveryThemesBuildingTypeIsRaisedFromARecipeOfItsOwnCitysKit`,
  `...EveryThemesTypeNamesARecipeOfItsOwnNameThatNoOtherTypeUsesButTheMergedNames`,
  `...EveryYardHoldsTheShipByHerLengthAndBeamWithNothingInHerRoom`, `...NoTwoBuildingTypesOfACityAreAlikeInShape`.
- **One network of named streets (C35):** `CityNetwork(plan)` is a plan's streets as a person walks them (a point every
  2 m, streets joined where they meet within their half widths and `JoinWithin`, every street at the market joined across
  it; the island's own paths count where they come within `ReachShare` 1.5 of the radius): its `PiecesApart`, `Gap`,
  `HomesApart`, `Walk` and `DoorRatios` (3,000 pairs of dwelling doors 30 m or more apart, by the streets over the
  straight line; `Middle`, `Share`). `CityKnits.Rungs` lays **cross lanes** where the walk round from a street to the
  next beside it is over `RungDetour` (1.6) times the line across (plus `RungSlack`), each `RungApart` (35 m since C37, 45 before) or more
  from the last between the same two streets: on open ground after `JoinEnds` and in each round of `Infill` (only from
  that round's new streets), then through the house rows at the end of `Houses` (`Through`: a lane may move up to
  `RungMostHouses` houses, laid again along it, kept only if as many are laid again or the city has houses to spare;
  `CityWork.Take` lifts a street that is not kept). `Knit` joins any piece left apart, along the straight line to the
  nearest points (within `KnitReach` 160 m) or round the plots on the work grid (`Around`, `CityWork.Route`); it runs
  after the first lanes, after the houses and after `Fronting`, the last dropping a city street no plot fronts that
  stays apart. Houses front an island path only where it lies within `OwnShare` of the city or is joined to it
  (`CityNetwork.Serves`). `NameAll` names every street from the world's syllables with its kind's word (`Word`), longest
  first; a join under `NameLeast` (20 m) takes the name of the longest street it meets (`CityStreet.borrowed`, no sign of
  its own). The inn is taken from a house, never a poor house (C35: two cities laid one poor house fewer than they
  wanted). Tests: `CityPlanTests.EveryPlanIsOneJoinedNetwork`, `AWalkBetweenTwoDoorsIsAtMostAboutHalfAgainTheStraightLine`,
  `EveryStreetAHomeFrontsHasAName`. Tool: `streets [seed:which ...]` (core/Islands), the table in
  `docs/design/studies/cities-C30/streets.md`; the `city` tool prints the network's line. `TownPlans.PlanOf` and
  `HouseOf` say whose plan and house a town lays (the giant's and the hulks' are laid only on their own ground), and the
  `towns` tool says it.
- **More workplaces (C37, the user's answer):** a **long quay** of **quay landings** (`QuayLandings`: every street point
  by the water within `LandingFromQuayMost` 420 m of the quay, `LandingApart` 70 m from it and from each other, at most
  `LandingsMost` 8; `plan.quayLandings`, two bollards each, a quay spot of the talk's town named "the landing") and
  **workshop rows** among the houses (`Workshops`, after the shops: one `workshop` for every `HousesAWorkshop` 8 houses
  wanted, `WorkshopsWanted`; every theme's own `workshop` type, its house's size, `BuildingType.workshop`, not `Needed`,
  zone Craft; laid on free frontage of a street that serves homes, where the nearest workplace (the market, the quay, a
  landing, a works, shop, store, yard or the great building) is farthest and 45 m or more off, a house within
  `WorkshopAmong` 40 m, in rows of two first (`Row`, a neighbour within `RowSlack` 4 m on a curved street) and singly
  after; never taken from a house, so the homes and the walks between doors stay). The hulks' pack and the caps' rings
  leave room for singles only. Tests: `CityPlanTests.EveryCityHasALongQuayOfQuayLandingsAndRowsOfWorkshopsAmongItsHouses`,
  `NameSignsStandOnMainAndSideStreetsOnlyAndALaneIsNamedWithoutOne`, `TheGiantsPontoonIsLaidByThePlanOnItsFloatingQuay`;
  the table before and after: `docs/design/studies/cities-C37/README.md`, `workplaces [seed:which ...]` (core/Islands).
  Which yard orders, mends, refits, buys and salvages is the goals module's (`YardOffers`); the plan's half is
  `CityTheme.buildsShips` (false for the grid and the hulks), which `YardOffersTests` holds to it.
- **No street washed by the sea (C41, the curator's ruling of 2026-11-26):** `CityShore` reckons how high the sea reaches
  on a city's shore (no tide; the surf's highest run-up, `Surf.RunUpPerHeight` 0.4 of `Surf.HighestSea` 4 m to
  `HighestRunUp` 1.2 m, the swell from any side; inside a reef the lagoon's share, `ShoreField.LagoonShare`, fading back
  within `GapFade` of the dredged channel; `plan.reach`) and keeps every street, the market and every door at its line
  (the reach and `Margin` 0.3 m) or over it: at the end of `CityLayouts.Lay`, `CityShore.Raise` lifts each stretch under
  the line (`Wet`: every 2 m at the middle and both edges, as play paves) to the quay's height (`CityPlans.Freeboard`),
  ramped at its street's grade, as a `CityEdge` in `plan.waterfront`: an `Embankment` (an `Embankment` in `IslandShape.banks` along
  its line of heights, banked to the sea), a `Quay` (walled, where 1.2 m of water lies alongside, its `moorings` every
  12 m), or on the giant's back and the stilt city's mud a `Boardwalk` (the street's way at the deck's heights, no
  earth). The fills' tops and banks are `IslandGround.Road`; `Lay` takes a former laying's fills off first
  (`CityShore.Undo`). Nothing is moved. Tests: `CityShoreTests` (long, four seeds of each theme); tool: `shore [seed:which
  ... | all] [--before] [--wet] [--png <folder> <tag>]` (core/Islands); the table and pictures:
  `docs/design/studies/C41/README.md`.
- **The yard reaches the water, the squares, the doors (C42, the Mac's finding on the bone city in play):** `CityYard`.
  A yard (not the giant's pontoon or the hulks' breaking yard, which float) is placed with its back to the sea
  (`CityYard.Slips`: its head on land no higher than `HeadMost`, the middle of its plot on land (`OnLand`), and the run of
  its ways and `Beyond` past them all sea and free; `KeepRun` keeps that water clear of later plots), first by the old
  places, then anywhere along the city's shore (`CitySpots.YardOnShore`: from three points every 3 degrees, turned up to
  40 degrees); a yard's plot is exempt from `Fits`' wet and rise rules, as its slip grades it. At the end of the laying
  (before `CityShore.Raise`) `CityYard.Lay` makes `plan.slip` (`CitySlip`) and lays its ground as an `EarthworkKind.Slip`:
  the head at the quay's height or over it, the bed along the plot at `BedGrade` (1 in 24; to `BedSteepest` 1 in 9 where
  the head stands high, so the bed comes down to the quay's height), the ways at `WaysGrade` (1 in 8) to the foot at
  `FootDepth` (her draught and `FootBelow`), and a pocket of that depth `Beyond` it; then `WayOut` (a search of the water of
  her draught on a 4 m grid from the foot to the line from the city's anchorage, `plan.anchorage`, to the open sea), and
  where there is none `Dredge` cuts the water's shortest way to it (`EarthworkKind.Dredge`, never under a plot or on
  land). `CitySlip` says where the ship lies (`shipFrom`, `shipTo`, from the kit recipe's ship's room) and her keel's
  heights there. The streets' beds leave the slip's own ground alone (`StreetBeds.HoldSlip`, `OnTheSlip`: from its head
  to its foot, half the yard's width round): no square's level or bank reaches over it (seed 4's chalk city Ran, rolled
  again by B486's landings, had a square 2.4 m off its yard banking its head 2 m over the slip). `CityYard.Undo` takes a laying's slip and dredges off again. Every city's market is laid as a **square**
  (`CityYard.Squares`, a `CityArea` of kind `market`; the market's circle is kept before the great building is placed and
  again when a street is lifted, so nothing stands in it but the hulks' flagship, whose deck it is); each city's
  `plan.md` says how many squares it promises (`Squares promised`, `CityYard.PromisedSquares`). After the raising,
  `CityYard.DoorQuays` lays a quay before every door whose step (`DoorStep` 1 m out) lies under the sea's reach and on no
  quay or boardwalk (`OverWater`): heaped earth from the door to its street at the quay's height (a `CityEdge` with
  `door`, walled with moorings where a boat floats alongside; a boardwalk on the giant and in the stilt city). Tests:
  `CityYardTests` (long, the 36 cities of `CityShoreTests`); tool: `yards [seed:which ... | all] [--png <folder> <tag>]`;
  the study: `docs/design/studies/C42/README.md`.
- **The ground as drawn carries the fills (C43, the Mac's finding in play):** the ground mesh's grid (`MadeGround`, 4 m
  cells on a city's island) sagged a fill narrower than its cells between its points, so 410 m of the bone city's raised
  streets had their middle under the line as drawn (0.57 m under Mora Lane). `Banks.Drawn(p, h, grid)` gives a grid point
  within `Embankment.DrawnReach` (1.42) cells of a banked fill's line the fill's top (its flat top is widened by up to a
  cell either side; its banks are then steeper by as much), and `MadeGround` takes it at every grid point, so every
  triangle under a street's middle lies at the fill's height. A walled face is carried only to its edge, so its wall
  stands at the water; `Banks.Masonry(p)` is a walled fill's top within its width, which play builds solid in stone
  (`City/Scene/CityGround.Waterfront`). `CityShoreTests.TheGroundAsDrawnOrAWalledQuaysMasonryCarriesEveryStreetsMiddleOverTheLine`
  (long, the 36 cities but those that float or board): every street's middle every 2 m on the drawn ground, or on the
  masonry, within `GridSlack` (5 cm, where a fill's ramp meets its flat top between the grid's points) of the line less
  play's 5 cm; before, 0 to 247 m of street a city under it (Mawas 75 m by this count, up to 1.71 m deep in the cliff
  city of seed 8), after none (2 cm at most, Perinen).
- **Plots by house form, major roads apart (C47):** a house type may carry its **house forms** (`BuildingType.forms`,
  `HouseForm`: name, width, depth; the bone city's rib house has four, `HouseForms.Bone`: low end-on 5 x 9, loft 5 x 9,
  side-on 9 x 5, double 7.6 x 9); `CityWork.FrontAlong` then lays each house plot for a form and a **hand** (`CityPlot.form`,
  `mirrored`, and the `street` it was laid along) exactly its form's width, in the seed's order of the eight
  (`HouseForms.Order`), never beside a plot of the same form and hand (`SideBySide`) nor over a third of a street's houses
  of one form (`MostOfOne`); `BuildingWidth` and `BuildingDepth` are the form's. A cross lane through such rows may move
  three houses and lay them on any near street (`HouseForms.Elsewhere`, `Spared`), and `HouseForms.Balance` narrows a plot
  to another form where a street lost houses since. A theme without forms lays its plots as before. Kit recipes read the
  plot's form and hand (not a pick of their own). `CityMajors` says where a major road's middle lies on another's paving
  but where they meet (crossing at 20 degrees or more, one ending on the other, the market and 24 m round it);
  `CityMajors.Apart` (after `JoinMajors`, after `Ensure`, after the last `Knit`) lifts the later of two such roads there
  and lays its pieces outside again. Tool: `plots [seed:which ...] [--png <folder> <tag>]` (core/Islands); study
  `docs/design/studies/C47/`; tests `CityHouseFormsTests`, `CityMajorsTests` (long but the small ones).
- **Where streets meet, one surface (C84, the user: "the roads just all kind of overlap and clip and they're too
  wide"):** `CityJoins.Mend`, once the streets are named (before the signs), so the plan's streets read as streets from
  above as play draws them: a lower-rank street taken off where it runs inside another or within `AlongBeside` (3 m) of
  its edge (`Alongside`; two major roads alongside are `CityMajors.Apart`'s); a street cut in two where it crosses
  another, each half on the other's edge (`Split`; two major roads crossing get a small square); every end on another
  street, or up to `CityStreetSurface.GapReach` (10 m) short of it, laid again square onto its edge (`Stub`, `Across`) or
  mitred with a street it meets end to end (`Mitre`), in passes; where none fits, a **small square** (`CityArea` of kind
  `CityJoins.Joint` or `LaneJoint`, play's `CityPaving.Joint`); a quay landing left off its street moved onto it; a
  demoted major road narrowed to its new rank (`JoinMajors`). `plan.joins` (`CityJoins.Said`) says what was done and
  why each square was laid. **No street doubles back (C90):** after the ends' passes, and again once the wall and the
  last houses are laid (before the street beds), a street corner within `CityHooks.HookReach` (20 m) of an end, or its
  first or last corner, that turns back over `HookBack` (120 degrees; `GateHookBack` 90 within `GateWithin` 40 m of a gate) is
  taken out (`CityHooks.Unhook`, `said.unhooked`), but not on a major road (its end may be what reaches the great
  building) nor where the piece left would climb over `HookSteepest` (2) times the street's grade (it would run down a
  terrace's face), and where taking it out would leave a building other than a home fronting no street, the street ends at
  that corner instead (`LeavesAFrontless`, `EndsAtTheCorner`; C107: Tonos's burial ground so lost Nes Street's end, 15 m
  off); the `level` tool counts both on the bone cities (the island's own paths apart): ends doubling back 47
  to 9, turning back by a gate 1 to 0. A lane by a gate that comes back to where it began and serves no building or other
  street is taken off (`LoopsByAGate`, `ServesNothing`: seed 25's Rith Lane, #832); every walled city is held to it by
  `CityWallTests.NoStreetTurnsBackByAGate` (`docs/design/studies/C90/`). **No road goes out of one gate and back in by another (C98):** where the wall's
  line cuts across a street's corner (one street's bend, or two streets meeting end to end) so that it leaves by one gate
  and comes back within `CityCornersInside.OutsideMost` (60 m) by another (Mawas's Nene and Rahok Streets: a V outside the wall,
  the run carried on to the shore across their corner), the corner is cut by a straight piece inside the wall
  (`CityCornersInside.InsideTheWall`, right after the wall is laid): each side cut back `CutBackLeast` to `CutBackMost` (8 to
  40 m) past its crossing, the bends rounded (`RoundMost`, 8 m) and two streets joined in the middle of the new piece, in
  line; taken only where it keeps `WallRoom` (1 m) past the wall's face, touches no plot, leaves every plot of those
  streets within `FrontLoss` (3 m) of its old frontage, and every street that ended on the old corner ends on the new one
  (cut back where it now crosses it, or carried on up to `MeetReach`, 15 m), a small square laid where one now meets it
  at under 60 degrees; then the gates are laid again (`CityWallGates.Regate`). `said.cornersIn` and `cornersLeft`. The `level`
  tool counts the corners left outside (`CityCornersInside.CornersOutside`) and the major roads bending back over 90 degrees
  (15 m either side) within 100 m of a gate, inside or outside the wall: Mawas's corner 1 to 0, the other four bone
  cities' plans unchanged (Perinen's Ril Road bends 96 degrees among its houses inside the wall). `CityStreetSurface` measures a plan as play draws it (each street's ribbon on a 0.5 m grid):
  street on street, slivers, gaps and the widths by rank as laid and as seen. Tool: `above [seed:which ...] [--png
  <folder> <tag>] [--at x,y ...]` (core/Islands); study `docs/design/studies/C84/`; tests `CityJoinsTests` (long).
- **Main roads meet at a place (C97, the user: "how do main roads join together and why ... the places where they join
  should probably be places of commerce or markets"; seeing the first pictures: "fix the cause"):** the rule. A main road
  joins two places the city needs joined (the quay and the market, the market and the great building, a gate and the
  market, a works and the roads, the theme's own shape); main roads meet only at a place (the market, a square, a well,
  a shrine, a gate's yard, the great building's yard); no two fork under about `CityMeetings.SquareLeast` (60) degrees; a
  meeting is a place sized to the roads; minor streets and lanes branch off main roads as C84 joins them; not a grid and
  not greedy. **Where a road joins (`CityForks.Joiner`):** `From(p)` gives the joins for a road from `p`, cheapest
  first: the market's edge or a meeting already made (its distance times `PlaceLean`, 0.8) where the new arm leaves
  `SquareLeast` or more from every arm there (at the market, or where the two part inside its radius); the dead end of a
  major road (a works road run on, `p` ahead of its end); or a point of a major road where the line from `p` meets it at
  60 degrees or more, `JoinEndClear` (30 m) from its ends, `JoinApart` (45 m) past every meeting and clear of the market's
  reach; each only where the straight line crosses no major road and keeps `2 * half + JoinWithin` off every one but
  within `Gather + ArmsOut` of the join. The works spurs (`Served`), the great building's link and the quay road (`Link`,
  each failed try taken back: before, Mawas kept all twelve of the rib hall's failed tries as a fan of main roads), the
  joins of pieces of main road (`JoinMajors`, from a point of the piece that leaves it square or from its end), the bone
  city's road to the great building where it would leave the market at a slant (`ToTheGreat`) and the road out where it
  would (`RoadOut`) are laid to them by `CityRoads.Spur`: `SpurLead` (24 m) straight from the join, then by the way
  finder, the whole taken back where it runs beside another major road away from its two ends (`Beside`). A plot no
  join serves tries the joins without that test, and only then, after every spot is tried, a major road's nearest point
  as before (`CityWork.nearestSpur`, counted in `plan.nearestSpurs`: Rik's spine slip by the market, 1; Mawas none).
  `CityForks.Unfork` (after `JoinMajors`, and after `Ensure`) lays again, from its far end to another join, any spur or
  join (`CityWork.joining`, kept through `CityMajors.Apart`) that ends at a meeting where two arms part under 60 degrees,
  kept only if the forks fall (`plan.unforked`). `CityMeetings.Find` reads every **meeting** (three or more arms of major
  road leaving one spot: the ends and crossings gathered within `Gather` 24 m, the arms where the roads cross a circle
  `ArmsOut` 14 m past them; its angle the narrowest between two neighbouring arms). `CityPlaces.Reserve` keeps each
  meeting's circle from the houses once the majors are laid (after the first `CityMajors.Apart`); `CityPlaces.Lay`, once
  the streets are named (before `CityJoins.Mend`, and again after it, growing a place whose meeting the ends' passes
  narrowed), lays each meeting off the market as a **place** (`CityArea` of kind `CityPlaces.Kind`, with `name` and
  `use`): at least twice the widest road's half round, out to where two arms under 60 degrees part (`RadiusFor`, to
  `MostRadius` 30 m), shrunk for a plot that is not a house or a green, the houses and open plots in it taken off; its use
  from the guide (`UseOf`: `Stalls` within `QuayWithin` 60 m of the quay, `Yard` within `GreatWithin` 45 m of the great
  building, else `Well`); at the market, a square of stalls at its mouth where two arms part past its edge. In the bone
  city (its guide, `docs/design/cities/bone/plan.md`) `Hallow` makes the well nearest the sacred ground (the great
  building where there is none) a shrine (use `Shrined`) when the city has two wells or more, and `GateYards`, after the wall, lays a
  `Gate` place inside each gate (`GateYard` 12 m round, down to `GateLeast` 8 m for the plots and places near it, else
  none). Then `HousedAgain` builds on open plots again while the homes are short of those wanted and makes the poorest
  homes poor again to the poor wanted, as after a cliff (the places take houses after `Rank`). `plan.places`
  (`CityPlaces.Said`) says what was laid. A place is open ground as the market is (`CityJoins.Mend` leaves its ends,
  `CityClear.InTheSquare`) and a square to the surface (`CityJoins.IsJoint` takes it, so play paves it as a small
  square); `Furnish` stands its things in the widest gap between its roads (`FurnitureOf`: a well-head and a trough; a
  censer with a bench either side, play's ambergris censer; a trough and a bench at a gate; stalls; benches). Tool `meets
  [seed:which ...] [--png <folder> <tag>] [--at x,y ...] [--across m] [--whole]` (core/Islands): each meeting, its arms
  and angle, its place, the road left in its wedges under 60 degrees, every place and its size, the gates, the houses
  and poor houses, the spurs and those to a nearest point. Mawas (seed 13): 7 meetings to 6 (angles 18 to 93 before, 61
  to 102 after), its major roads 1,864 to 1,642 m; Rik: 2 to 3 (the market's 31 to 42, parting inside it). Study `docs/design/studies/C97/`;
  tests `CityPlacesTests` (long). **Its mends (C97's round 3):** once the places are laid again after `CityJoins.Mend`,
  every street is held to the form rule (`FormsAgain`, the poor houses counted as houses: the joins give a street's
  plots to its joined pieces, so Nelo's Nino Cross and Perinen's Nilis Rib came over a third of one form), a house
  given to the open plots never the last of its street's front; after the wall, a house it crosses or comes within its
  room of (`CityWallOutside.Crowds`, the room less `CrowdSlack`), not an outlying one, is taken off and an open plot inside
  built on again (`OffTheWall`, `plan.offTheWall`: Nelo 1, Zel 1, the rest none); after the last `Unhook`, a house a
  street runs across (`Across`, `CityPlanTests`' rule; a hairpin `Unhook` keeps where taking it out would climb a
  terrace, Rik's Favapar Rib) is taken off the same way (`OffTheStreets`, `plan.offTheStreets`); and the land gate's
  lane leaves its street square from its edge (`SquareOff`, `GateLeg` 4 m), not from its middle at a slant (Perinen's
  0.75 m2 of street on street).
- **Squares where a city's streets meet (C112, the user on Tonos's market: the roads all collide in the middle, "pretty
  terrible"; lay it as European city maps do; chalk's only, by its plan rules):** `CitySquares`, for a city whose
  `CityPlanRules` ask for them (`squareArms` 3, `squareRank` Minor, `squareArm` 3 m: chalk's; every other kind 0, so
  nothing of it runs). `Find` is `CityMeetings.Find` over the streets of `squareRank` or above, kept where `squareArms` or
  more arms meet. `Reserve` (before `Houses`) keeps each meeting's circle from the houses; `Lay` (after `Hallow`) lays
  each meeting off the market as a **sarsen square**, a place of use `CityPlaces.Sarsen` named "... Stone"
  (`CityPlaces.Put`, so its houses and open plots are taken off as a place's are; a place already there is turned into
  one and keeps its name's stem), its radius `RadiusFor`: `squareArm` an arm, at least `CityMeetings.RadiusFor`, at most
  `Most` (`GreatestShare` 0.8 of the market's, under `CityMeetings.MostRadius`), so the market is the greatest. `Front`
  (after `HousedAgain`) trades a home on a square's edge (`Fronting`: within `FrontReach` 6 m of it) with the nearest
  workshop off every square whose plot fits each (`Swap`: the plots' ground swapped, the buildings kept). `CityRehoused.Squared`,
  after `Sign` (before the waterfront is raised) and again last before `StreetBedLaying.Lay`, `Cut`s every street (not a
  bridge, the island's own way, nor a street the waterfront is raised along) that runs into a square or the market,
  at its edge (`Outside`; pieces under `LeastPiece` dropped, and of two pieces of one street that would
  lie on one another the shorter, `Apart`; the plots, stairs, gates, `CityWork.joining` and the street's corner signs
  moved to the pieces), then lays a square at any meeting the cut left (`MostPasses` 4) and houses again what it took
  (`HousedAgain`, now kept off the wall's room as `HousedElsewhere` is); after the last, `CityJoins.Sweep` (the small
  squares' sweep, taken out of `Mend` unchanged) lays its small squares where a cut left a gap. A square joins its streets as the market does: `CityNetwork` links
  every street within its radius to a node at its middle, `MajorGroups` joins two majors that reach one square,
  `Joined` takes an end on its edge, and `FrontsRank` takes a plot whose front is on a square a street of that rank
  reaches (`CitySquares.Fronts`). A house built on an open plot late (`HousedElsewhere`, `OffCliffsAtTheEnd`) keeps
  clear of a thing of the street's furniture at its door (`AtItsDoor`), as of one in its plot. After the street beds,
  a cliff-top tower whose foot a bed's cut face made unsafe is searched for again from its end
  (`CityWallCliffTops.OnTheGroundAsLaid`; Lor's, seed 24, beside Keho Lane). `Furnish` stands a sarsen (`CitySquares.Stone`) at the middle of each square and of
  the market, its well-head then `WellOut` 0.4 of the market's radius off the middle (`FurnitureOf`: the sarsen, and
  benches facing it in the gaps of 60 degrees or more); play draws it as a magenta block of `KitBuildings.MissingSize`
  until chalk's round draws it. The same rules data narrows chalk's lanes (`laneHalf` 1.2, 2.4 m; bone's 1.5) and gives a
  flint house `tallFloors` 3 floors where its plot holds the whole house (`CityPlans.Holds`, `StoreysOf(plan, p)`).
  Tonos: 20 squares (8.7 to 24 m round), every meeting of three or more streets one, no street through a square, 240
  homes of 239 wanted, 7 of its 19 plots on a square's edge workshops (its 9 but a pair in a row), its plan 9.6 s to lay (5.5
  before); the island's own main street ran through Towa Stone and the market until C115 (C112's question 2); bone's plans byte
  for byte the same. Tests
  `CitySquaresTests` (long). Pictures `docs/design/studies/chalk-city/` (C112).
- **Open places lie level, in every kind (brief 489, #1769):** `LevelPlaces`: the market, each square, well and yard and each small
  square at a crossing has one height, `CityArea.top` (`Found`: what asks least of the ground and of the streets that reach it;
  `Joined`: a small square takes its greatest street's). `StreetBeds.Level` cuts and fills the disc to it (the sea too, but
  where a city boards its streets) and banks the hill at 0.6, steeper past 12 m, never under a street, a wall's tower or the slip. The
  streets come to it (`StreetBedLaying.Meet`): level to 6 m past the edge, then ramped; a street's end comes to the street it
  runs into by up to 16 m. Chalk's stairs to a square (`SquareStairs`) are no longer laid (brief 491). A bone-like city's market on ground spanning over 12 m is levelled over its most level 18 m alone (`Floored`). It
  replaces the steps of C114 and C119 below ("stepped `squareStep`", "else it stays stepped"). The city of hulks floats: none.
  **Gotcha:** where a lower street runs within a grid cell (4 m) of a square's edge the drawn ground dips under the square's rim (about
  one part in twenty), for ground never stands over a street; the paving is laid at the top regardless. `CitySquaresLevelTests`.
- **Squares dug in and built out (brief 491, #1783):** each open place stands on a **shelf** (`SquareShelf`, `CityArea.shelf`): 96 bearings
  round it, each 4.5 to 11 m past its edge, drawn in where the hill is steep; its height the one whose cut and fill weigh about even. Down the
  hill the ground steps in terraces `WallHigh` high and `TerraceWide` deep where a wall stands, up the hill in one face where a cut does; `Hill(p)`
  (`IslandShape`) is the ground before any of it. `StreetGrades` eases the streets, and none is left steeper than about 1 in 1 but for a few metres:
  `StreetTurns` leads one that would be aside along the hill, and brings each street's end to the height of what it meets. Rim houses stand on
  pads at the shelf's height (`CityOnTheBeds`).
- **Fewer walls, and longer (brief 495):** a bank of turf (`TurfBank`, 1 in 1.5) meets the hill everywhere but on an **earth run** (`EarthRuns`, `EarthRun`:
  one line of wall or cut): round a shelf and along a main or side street, where the drop is over `Drop` (1.2 m) and a bank has no room; never by a lane,
  never under `Shortest` (6 m), never within `Apart` (4 m) of another, never across the way onto the quay (`OnTheQuay`). `EarthRuns.Round` comes last in
  `StreetBedLaying.Lay`, `Along` last in `CityOnTheBeds`; the ground (`StreetBedShaped`), the fine ground's cells (`StreetBeds.Works`) and what is drawn
  (`../City/Look/EarthworksLaid`, kit recipes "retaining wall" and "cut face") all read the same runs. `SquareShelfTests`; `SquareShelfCityTests` (long).
  **Gotcha:** the ground is `../MadeIslands/MadeGroundWorked`'s half-metre grid only in the cells a run goes through; where they meet the 4 m grid both take
  the lower height at the seam (`OnASeam`), or splinters of the old ground stand up beside a cut.
- **Squares that read as squares, lanes as corridors (C114, the user after C112's stills; chalk's, by its plan
  rules, so bone's plans are unchanged to the byte):** `CitySquareFronts.Trade` (after `Front`, and again after the last
  `Squared`) makes every home still on a square's edge (`Fronting`) the kit's workshop (`edgeTrades`); the homes lost are
  made up by `CityPlans.Households`, which gives a home up to `mostHouseholds` (2) households until the plan's
  `housesWanted` are housed (`HouseholdsWanted`, `HouseholdsAHome(homes, wanted, first)`: the tall houses first). A house
  is `Tall` (`tallFloors` 3) only on a plot at least `tallDepth` (16 m) deep and, with `tallMiddleOnly`, of middle
  standing, so the high quarter's and shallow plots' flint houses stand two. Every home's front (`CityPlotRules.Face`) stands
  within `buildingLine` (2 m) of a street's or a square's edge (`FrontOff`): after the last `Squared` a home beyond it is
  housed elsewhere (`OffTheLine`, `plan.offTheLine`), and no open plot off the line is built on again (`OnTheLine` in
  `HousedAgain`, `HousedElsewhere`, `OffCliffsAtTheEnd`, `FrontsBuiltAgain`, `NoFrontWhollyOpen`). In `OnTheBeds` a home
  whose ground stands more than `doorStep` (0.5 m) over the street at its door (`DoorHeight`: the nearest bed or levelled
  square) is set down to it on a plot bed (`OverItsDoor`, `plan.doorsSetDown`), and one whose street stands more than that
  over its floor has its floor raised to it (`plan.doorsRaised`; play carries it down to the ground). A square is laid no
  wider than keeps its ground within `squareRise` (2 m) (`CitySquareFit.Fitted`, `Spread`, down to its roads' ask), and
  `StreetBedLaying.Lay` levels it at its `top` (`StreetBedLaying.Top`: of the heights of the streets ending on its edge and of
  `CitySquareFit.Level`, the middle of the most of its ground within `squareRise` of one height, the one most ends lie within
  `MeetMost` of, then most ground within `squareRise` of; never under the shore's line, `CityShore.Line`;
  `StreetBeds.Level`, `Stepped`): over its disc the ground within `squareRise` of the top is cut or filled to it and the
  rest stepped `squareStep` (0.5 m) a step (no ground over the line stepped under it), banked beyond its edge at `Bank`,
  no plot bed cutting into it, only a lower street's bank; `Meet` brings a street ending on its edge within `MeetMost` to
  its top as to another street's, and `AtTheTerraceEdge` cuts no street back to a stair at a square's edge. The homes
  `Trade` takes are made up by `PoorAgain`'s poor houses as well. Tonos: 239 households in 220 homes (19 of two),
  82 flint houses of two floors and 78 of three, 60 lean-to cottages; all 18 plots on its squares' edges workshops (20 in
  all); every home's front 0.5 to 1.7 m off its street, its floor -0.28 to 0.50 m off it at its door (27 housed again
  off the line, 129 set down, 34 raised); 6 of its 20 squares level whole, the rest 6% (Sanek Stone) to 90% level and stepped or banked over the rest; the island's own main street
  ends on the squares' edges since C115. Tests `CityCorridorsTests` (long). Pictures
  `docs/design/studies/chalk-city/` (C114).
- **The main street from the landing ends at the squares' edges (C115):** `CitySquareStreets.Cut` cuts the island's own main
  street as the others (never dropping a piece of it by `Apart`: its switchbacks lie by one another), its pieces mapped to
  the island's way (`CityWork.islandWays`); after `CityShore.Raise`, `CitySquareStreets.Raised` raises that way (which stays
  whole in the ground) with its pieces, and to the shore's line within a square, held by `StreetBeds.Hold` until `Undo`.
  `CitySquares.Crossed` (in `Squared`'s passes) squares any crossing of two streets the cut leaves outside a square, and
  `Covered` (after `Squared` and after `CityJoins.Sweep`) takes up a small square a square covers or that stands on no
  street. `CityPlanTests`' "a major road at the quay" accepts a square at the quay that a major road reaches. Tonos:
  Kerul Street in two pieces between the squares, 21 squares (Fapath Stone at the landing), 239 households in 219 homes;
  bone byte for byte. Pictures `docs/design/studies/chalk-city/` (C115).
- **The town core, laid in blocks (C118, the user after C114's stills: in the core houses join wall to wall along the
  lane; and "Lay blocks first"; chalk's, by its plan rules):** `CityPlanRules.rowCore` (chalk's 80 m, every other kind 0)
  names a city's **town core**, the ground within it of the market's edge (`CityRows.Core`, `TownCore.InCore`), and its
  core streets, its own minor streets and lanes with a point there (`CoreStreets`). `TownCore.Lay` (after
  `CityPlaces.Reserve`, before `JoinEnds`) lays lanes square to the hill's fall (`TownCore.Fall`: the plane fitted to the
  island's own ground over the core, so they run along the terraces' contour; round 3, the user: "lanes on its contour")
  `blockEvery` (35 m) apart, kept to the market's own terrace (`OnTheMarketsTerrace`: within `TerraceSlack` 2 m of the
  market's height and flat, `Tread`), and cross lanes down the fall line `blockLong` (110 m) apart, clipped to the core and
  off the market, through the banks by their own steps, and closes the market's terrace in the core (`CityWork.blocked`: `CityWork.Street` and `Lay` lay no minor street or lane there but
  within `WorkReach` of a building that is not a home, `ByAWork`; `Fronting`'s footpaths are let through); `Chalk` lays
  no cross street or back lane inside the core. `TownCore.Rows` (round 3, the user: "the core's rows go before the works"; after
  `CitySquares.Reserve`, before `Works`, never on the quay's ground, `QuaysGround`: within `QuayKeep` 40 m of the quay or
  `ShoreKeep` 16 m of the sea, so the quay's fish landing and inn keep theirs by rule) lays the house along both sides of each core lane and major road, each plot exactly the
  house's width (`CityPlot.row`; `CityWork.Fits` lets a row's plot share a cell with its neighbour's, `Overlaps` keeps
  them off each other), its front at the building line, half a block deep (`DepthFor`), sliding `Slide` past a crossing.
  `Houses` counts the rows as laid; a row's plot is never opened, made a green or moved by a cross lane (`CityOpen`,
  `Through`), is swapped with its row flag (`CitySquareFronts.Swap`), and `Rank` takes the poor from the other homes first
  (`RowsLast`). A building moved to a street (`Moved`) is not stood with its door over the water. `CityRows.Fronted(plan,
  street, reach)` walks a street's two sides within the core a metre at a time (`Every`): a metre is measured unless
  another street, the market or a square meets it (`Met`), and fronted where a building's footprint stands within the
  building line of its edge; it gives the share fronted and the widest gap, against a lane's mouth (`Mouth`, 6.4 m). Tool
  `rows [seed:which ...] [--core m] [--all] [--terrace] [--gaps]` (core/Islands). Tonos (round 3): 54 buildings in rows, 6 of its 41 core lanes over 80%
  fronted, 25% of 1,519 m of their sides (round 2, along the cross street: 17% of 1,942 m; develop: 6% of 1,146 m within
  10 m of the market's or a square's edge); 239 households in 239 homes, 5 plots open; the market's terrace holds 4 lanes,
  the rest of the core stands on other terraces. A cross lane is cut at each bank into a piece on each terrace, with a
  terrace stair between (`CityPlan.bankStairs`, put in `plan.stairs` by `StreetBedLaying.Lay` and fitted as C100's; Tonos's one,
  Falol Lane's, does not fit and is cut back). The inn is never taken from a row house; chalk's works are served again
  after `CityForks.Unfork` (`Ensure`); a city with blocks that would leave no plot open leaves `KeptOpenLeast` (4) of its
  outskirts' homes open and sizes its households to the homes left (`HouseholdsSized`, `CityOpen.KeptOpen`).
  **Round 4 (the user, 2026-12-05: the 80% is the market's terrace's lanes' only; the other terraces keep detached
  houses):** `TownCore.Lay` keeps the lines of the lanes it laid on the market's terrace (`CityPlan.terraceLanes`: the
  contour lanes and the cross lanes' pieces there), and `CityRows.TerraceLanes` finds the plan's lanes lying along them
  at the end (`OnALine` 1.5 m, more than half their points: a laid lane is cut into pieces and renamed later). Last before
  `StreetBedLaying.Lay`, `CityRowFill.RowsFilled` fills their gaps: `TownCore.Rows` again on each with a late check (off a
  cliff, a street, the building line, the wall, the furniture, the signs and the squares and places), from the house's
  width down to `RowFillNarrowest` (4.5 m) a metre at a time and down to `CornerShare` of its depth twice, an end row
  house's yard (all of its plot behind its building but `YardKept`) given up where that lets a house face the lane
  beside it (`Yard`, `Trimmed`), never a home on a square's edge (`CitySquareFronts.FrontReach`); then as many outskirts homes
  left open as houses laid (`CityOpen.KeptOpen`, the houses first, then the lean-to cottages, the poor ranked again), those
  past it made the kit's workshops up to the workshops wanted (`WorkshopsWanted`), and the rest taken up again, each time
  the one whose loss leaves the terrace's lanes most fronted (`TerraceFronted`), so the households stay 239. A home built
  again on an open plot after the plots are set down on their beds (`FrontsBuiltAgain`) is set down to its door too (a
  flint house 382 m west of the market stood 1.3 m over its street so). Tool `rows ... --terrace [--gaps]` (the terrace's
  lanes, and every gap over a lane's mouth with the buildings by it). Tonos: 9 lanes on the market's terrace (640 m of
  sides), 49% fronted before the fill, 78% after (4 lanes over 80%, 3 with no gap over 6.4 m); 26 row buildings laid (23
  houses, 23 outskirts homes opened, 3 workshops; 6 more fitted, taken up again), 239 homes. The gaps left: the market's
  stalls and small squares beside Talin Lane, lane ends where a plot would lie across the next street (Talin's and
  Falol's short pieces), and on Pol Lane two blocks' end houses 3 and 5 m off the lane where it bends (a 17 m gap).
  Tests `CityRowsTests` (a made lane), `TownCoreTests` (long). Study `docs/design/studies/chalk-city/` (C118).
- **Squares whole (C119, the user after C115's stills: Towa, Fapath and Pegok ran together into one torn paved field at
  the landing; chalk's, by its plan rules, so bone's plans are unchanged to the byte):** `CitySquares.Square` lays every
  square of `Lay` and `Crossed`. Its disc (`Disc`) holds its meeting `MeetInside` (3 m) inside its edge, and every other
  meeting of the first `Find` within its wanted radius (`CityWork.meets` keeps them by square); where its ground at its
  meeting is not flat within `squareRise` at any radius down to its roads' ask, it is moved, its meetings kept inside, to
  the nearest flat disc (`Flat`, rings `MoveStep` 2 m apart) on the terrace most of its streets reach (`ArmsLevel`: the
  height the most arms' streets lie within `squareRise` of, `Level` of its ground within it), else on any terrace, else
  left where it was. A square whose disc would overlap another is **merged** into it: one disc holding both squares'
  meetings (`Need`), the older's name, at most `Most` (the harbour's `HarbourMost`, 0.95 of the market's), counted in
  `places.merged`; where that is too great it is laid **beside** it (`Beside`: as wide as the room between, else its
  least radius just outside, its meeting inside), else not at all. The first square laid within `CityPlaces.QuayWithin`
  of the quay is the **harbour square** (`CityWork.harbour`): its disc holds the quay on its edge (`Nearest`: moved from
  its meeting toward the quay only as far as that asks, `Smallest` where no such move holds it), and a merge into it is
  taken only where the merged square holds the quay clear of every building's room (`Opens`, `CityPlaces.Room`, Put's
  shrinking). A merge also keeps inside it the street ends already cut on the edge of the square it takes in (`EndsOn`,
  `CityWork.rims`), as a square grown in `Lay` or `Crossed` keeps the old one's, so no street is left short of it. A small
  square (`CityJoins.Sweep`'s) is taken up by `Covered` only where a square covers it whole (its middle before C119),
  so a sliver at a square's edge keeps its small square. Tonos: 21 squares, none overlapping another or the market
  (Towa and Fapath, Towa and Pegok overlapped by 17 and 1 m); Towa Stone moved 12 m to hold the quay on its edge (11.6 m
  off before); Pegok Stone (the meeting of Maru, Los and Kerul Streets, 16.6 m) and Fapath Stone (the crossing at the
  landing, 3 m) stand beside it, as merged with it they would be too great or lose the quay (Pegok's to the fish
  landing's room); none merges on Tonos; 7 of 21 squares level whole (6 before): most of the rest have their meeting on
  a terrace's 10 m bank, so no flat disc holds it (C119's question). Since C118's blocks the streets that met at the
  landing are gone; where no meeting lays a square within `CityPlaces.QuayWithin` of the quay, `AtTheQuay` lays one
  through `Square` at the point of the street nearest the quay (Tonos: Haho Stone, the quay 0.2 m inside its edge; 15
  squares, 5 level whole). Tests `CitySquaresWholeTests` (long).
  Pictures `docs/design/studies/chalk-city/` (C119).
  **Round 3 (the user, 2026-12-05: "a street from another terrace stops at its own terrace's edge and runs along it to
  where a stair fits; a square is levelled whole only where every such street has its stair, otherwise it stays
  stepped"):** `SquareStairs.Lay`, in `StreetBedLaying.Lay` once a square's top is known: the square is first levelled whole
  (`StreetBeds.Level(..., whole)`: its whole disc at its top); a street ending on its edge whose height `OwnBack` (20 m)
  back along it stands more than `StreetBedLaying.MeetMost` over the top is cut back to where it leaves its terrace and given a
  terrace stair down to the edge, fitted on the levelled ground (`TerraceStairFit`), else carried along its terrace's edge
  (`TerraceAlong`); never where another street ends on the piece cut away (`Met`). A street from a lower terrace has none
  (a terrace stair is laid down from its street). Only where every such street has its stair is the square kept whole and
  its stairs kept (`CityArea.whole`, `SquareStairs.Said`, `plan.squareStairs`; `Meet` does not move a street so cut,
  `Holds`); else its streets are put back and it is stepped (`KeepStepped`). Where a kept stair is lost on the ground as
  laid (`StairsOnTheGroundAsLaid`), the square is refused and the beds laid once more (`SquareStairs.Lost`, the island's
  main street raised again by `CitySquareStreets.Raised`). Tonos: 29 streets reach a square from another terrace, 14 from a
  lower one, 12 with no stair that fits or a lane ending on the piece a cut would take, 3 whose stair fits on a square
  another street keeps stepped; so no square with such a street is whole: 1 of 15 levelled whole by the rule (it has none),
  4 of 15 level whole on the ground. `CitySquaresWholeTests.ASquareIsLevelledWholeOnlyWhereEveryStreetFromAnotherTerraceHasItsStair`.
  **Round 4 (the user, 2026-12-05: "a square gets its own stair from its edge down to a lower street's end; a lane ending
  on ground the cut removes is cut back to the stair's head"):** a street from more than `MeetMost` lower is cut back
  where it leaves its own terrace going up, and the square's own stair (`CityStair.square`) runs from the square's edge
  at its top down to the street's new end (its foot; `StairsOnTheGroundAsLaid` takes the foot's height from the street's
  end, never carries it along a terrace, and moves no quay landing for it). For either kind the cut is tried a point
  further back at a time up to `OwnBack` until the stair fits (`StairAt`). A lane ending on the piece the cut takes
  (`CutBack`) is cut back to the stair's head (`ToTheHead`: its points on the piece dropped, the head its new end), put
  back with the rest where its square stays stepped, and a small square (`CityJoins.LaneJoint`, `HeadPad` past the
  street's half width) laid at the head for them to end on (`said.joints`, taken up by `TakeUp` with the beds); where a
  street that is not a lane ends there the cut is not made.
  `TerraceStairFitCityTests` takes a square's stair as starting on its square's edge with its street ending at its foot.
  Tonos (on C118's round 4): 3 of 15 squares levelled whole (1 before), 4 stairs on them (Sulith Stone's Wogor Street
  and Niruk Lane, Zeliwar Stone's Ragos and Vik Streets) and 4 lanes cut back to a stair's head; of the 14 streets from a
  lower terrace only Riru Street's stair onto Towa Stone fits (Towa stays stepped: Ravath Street's does not), most
  burying their first treads in the square's bank (0.3 to 3.9 m) or standing 6 to 9 m over a falling bank (Nera, Perak).
  **Round 5 (on develop's two windmills, C129):** a square's own stair from below moves its street's corner sign to the
  street's new end, the stair's foot (it went to the stair's head on the square, so the street kept 1 sign of 2: Tonos's
  Riru Street, whose stair onto Karun Stone the far mill's works road first made); `MajorGroups` takes a street a square's
  stair serves (`SquareStairs.Serves`) as reaching that square, so a major road cut back to such a stair stays joined
  through it; and `Link` (the great building's link and the quay road) keeps a try only where the major roads stay as
  joined as before it, as a works spur does (Sagorith's great-building link, laid after the core's rows, was cut by
  them into a loose piece, and every works spur after it was refused, its far mill with them). Tonos: 239 homes, 5 of 17
  squares level whole with 5 stairs (Karun Stone's new one, and round 4's four, on the squares now named Haho and Wolo:
  the two mills' squares come first in the naming), the market's terrace 76% fronted (3 lanes over 80%, as the merge
  laid it); Sagorith both mills, its wall's ends at the water; bone's plans byte for byte.
- **Stairs cut into the bank (C137, the user: "Draw real flights"):** last in `CityLayouts.Lay`, `StairBeds.Lay` lays each
  plan stair of a kit whose stair is cut (`KitStair.Cuts`: chalk's; not bone's, laid on the ground as drawn) by
  `TerraceFlights` on the plan's ground and keeps it (`CityStair.laid`, so play draws the very flights cut for), each of its
  flights and landings a `StairBed` in the beds (`StreetBeds.Stairs`): the drawn grid (`StreetBeds.Drawn`) at a point
  within a grid step of one (`Reaches`, so every triangle reaching it) is cut to `CutUnder` (0.25 m) under its lowest drawn
  tread there (the pitch line less half a drawn riser) but no more than `FootUnder` (3 cm) under its foot, or `FloorUnder`
  (4 cm) under a landing's floor (a 0.1 m ledge at the ramp's foot or the landing's edge stopped the walker); the plan's own ground is left as it is,
  so the plan (and bone's, byte for byte) does not move. `KitStairTests.TheDrawnGroundIsCutUnderEveryTread` (7 of 74
  treads under the ground without it). The stair rules (C91, C100, C119) are unchanged.
- **Streets level across, set into the hill (C85, the user at Mawas: "the roads don't lay out sideways on the hills ...
  the road should run on flat ground when they're running horizontally"; "the hills kinda cut through the grass"):**
  `StreetBedLaying.Lay`, last in `CityLayouts.Lay` (taken off first by `StreetBedLaying.Undo`, which gives the heights and steps
  back). Each street on land but bridges and walkways (no afloat city) gets a **street bed** (`StreetBed`, in
  `IslandShape.beds`, applied last in `Height`). Its line first: smoothed along it (`Smooth`, `SmoothPasses` 8; its ends,
  its stretches on the waterfront's fills, `Kept`, and the island's own ways as they are), so a stair where the old
  grading could not keep its grade is a steeper stretch; brought to the height of the streets before it wherever it meets
  or crosses one (`Meet`: the waterfront's first, then by rank and length; a point within `MeetWithin` 2 m of another's
  edge and `MeetMost` 3 m of its height), ramped back at half its grade; then none left under the sea's line where it or
  the ground at its middle or edges stood at it, and a stretch steeper than its grade counted with its steps (`Dry`).
  **The plan's ground** is cut down level across its width at its line's height and `Shoulder` (0.5 m) beside it, banked
  `Bank` (0.6) up into the hill, never heaped (a heap's edge read as a cliff to the plots beside it), and no bank within
  `PlotRoom` (2.5 m) of a plot's building or a wall's tower or turret (`Keep`); the lower wins where beds overlap. **The drawn grid** (`MadeGround`,
  `StreetBeds.Drawn`): a grid point any of whose six triangles reaches under a street (`FromAround`, the hexagon they
  make) takes that street's height carried along each piece of its line that reaches it (at most `CarriedSlope` 1 a
  metre; up only `CarriedPast` 2 m past the piece's end, down as far as its triangles reach: C107, Nerarin Lane's low end
  stood 2.2 mm under a triangle whose far point, 2.5 m past it, was held 2 m down), less `DrawnUnder` (5 cm), the lowest under several, never more than
  `LineUnder` under the sea's line where its ground stood at it; a point in the sea too, but beside a walled quay
  (`Banks.ByAWall`). A street falling into its end so steeply that a cell carried on past it would go under that floor
  (its foot on the quay's flat ground at the sea's line) cannot have the grid carried down there, so a point whose triangles
  reach that end takes no more than the end's height (`HeldAtItsFoot`, B402: Tonos's Virul Street, falling 1 in 1.4 into its
  end 0.5 m over the line, and Kerul Street's piece onto Pones Stone, 1 in 0.75, had triangles from points held at their
  steep stretch over the flat foot, 0.35 and 0.39 m above them; 3 to 30 points of a city lowered, no plan moved). So no triangle stands above a street; where the grid falls away from a street's edge (its low side,
  or an upper terrace beside a lower street) play draws the edge down to the ground (`CityPaving.Side`, the low wall).
  `CityStreet.level` says play lays the street level across at its line's height (`CityPaving.Street`). `CityStreetLevel`
  measures a plan as play lays it on the ground as drawn: the side-to-side tilt, the points where the ground stands
  above a street, where a street stands over its ground and its edges on no other street. Tool: `level [seed:which ...]
  [--png <folder>] [--at x,y]` (core/Islands); study `docs/design/studies/C85/`; tests `StreetBedsTests` (a made
  hillside) and `StreetBedsCityTests` (long, the four bone cities). Mawas: the most tilt 54.4 to 0 degrees, the ground
  above a street 9,673 points of 637,854 to 3 (3 cm, Sudur Lane onto its quay fill).
  **A rib off a terrace (C88):** before a street's line is smoothed, one whose waterfront stretch drops off a terrace to
  the quay steeper than `StairSteepest` (0.55, the guide's vertebra stair, 5.4 m up over 9.9 m) with no more than
  `PastTheFoot` (16 m) of it past the drop's foot ends at the terrace's edge (`AtTheTerraceEdge`): its line is cut back to
  the drop's top, its waterfront pieces past that taken off, its corner sign moved to its new end, and a **terrace stair**
  (`CityStair`, `CityPlan.stairs`: the street, the top and the foot) put in the plan for play to lay; `Undo(shape, plan)`
  gives all of it back. Play draws it (C91, C137, `../City/CLAUDE.md`, "Its terrace stairs"). Woval's ground above a street 363 points to 44, Perinen's 81 to 0.
  **Only where it comes down to land (C100, the user: "Fix the plan"):** once the plots are on their beds
  (`StairsOnTheGroundAsLaid`, after `OnTheBeds`) a stair stays in `plan.stairs` only where it fits the ground as laid by
  C91's rules (`TerraceStairFit`: its drop in flights of at most `MostSteps` 18 steps of `Riser` 0.3 m over `Tread` 0.55 m,
  `Wide` 3 m, each a `Lane` 3.2 m farther out, as a switchback along the face either way or off the edge, a flight in the
  nearest lane out to `OutMost` 30 m where no tread is more than `Buried` 0.15 m under the ground or `ProudMost` 6 m over it
  and none stands on a building or another street; its foot `PastTheFoot` 1.5 m on from the last flight on land within
  `FootOffMost` 1 m of its height; these are play's, read from `TerraceFlights` and `BoneKit` so the two cannot part). A rib
  with no such place is cut back at its terrace's edge as before and has no stair (`plan.cutBack`, `TerraceStairFit.Why`
  says why). `TerraceStairFitTests`: every plan stair of the five bone cities fits. Stairs that fit of all the plan laid,
  before and after: Rik 1 of 4 to 1 of 1 (Kame Rib; Totaner, Nith and Ralis Ribs stand 8 to 13 m over their faces),
  Perinen 0 of 1 to 0 of 0 (Zenepal Rib, 6.0x m over its face, just past `ProudMost`), Woval 0 of 8 to 0 of 0 (all on sea
  cliffs), Mawas and Nelo none; the homes the same (224, 292, 191, 296, 139). A stair's head is taken at its street's end
  as laid (the street's last point after `StreetBeds`' smoothing and meeting; before, the height its line had when it was
  cut: Zenepal's 8.5 m for 7.8, Woval's Zen Rib 23.5 for 22.5).
  **Carried along the terrace (C100, the user: "Yes, search the edge"):** a stair that does not fit is first searched for
  along its terrace's edge (`TerraceAlong.Search`): the edge followed a `Step` (2 m) at a time either way to `AlongMost`
  (60 m), the street's line its half width and `Clear` (0.5 m) in from it, at the terrace's height but for its
  grade a step and no more than `OnTheTerrace` (1 m) under or `CutMost` (2 m, its bed's cut) over the ground, never within
  `Clear` of a building, a place, the wall or another street; where the ground out from the edge falls at least `Drop`
  (1.5 m) to a foot no higher than the cut stair's foot and `Drop`, lying flatter than `StairSteepest`, and a stair fits
  there, the street is carried on to that edge (`StreetBeds.Carry`, a bed of its own on the new line; `Uncarry` if the stair
  then does not fit the ground with it), its corner sign and any landing on its end moved to the new head, and the stair is
  kept (`CityStair.carriedFrom`). On the five bone cities none is: every cut end's edge runs into a rib house, another
  street (Rik's Han Street, Perinen's Fagok Rib, Woval's Nel Rib) or a terrace 2.3 to 3.5 m higher within 28 m, and Woval's
  Zen Rib's edge is lost at once (`edges` tool). `TerraceAlongTests` (a made cliff: carried along onto land; never across a house).
  **A quay landing left on a cliff top (C100, the user: "Move to nearest quay"):** a quay landing that C94 moved to the end
  of a rib then cut back with no stair (`LandingToTheQuay`) goes to the nearest point of the quay: the nearest street point
  a landing may stand on by `QuayLandings`' own rule (by the water, within `LandingFromQuayMost` of the city's quay) and at
  the quay's height (no more than `AtTheWater`, 1 m, over `CityPlans.Freeboard`), its two bollards moved with it
  (`plan.landingBollards`, laid by `Furnish`; `StreetBeds` keeps where they were for `Undo`; `plan.toTheQuay`); where that
  point lies within `LandingApart` of the city's quay or another landing, a landing already stands there and this one is
  taken off with its bollards (`plan.landingsOff`, with the point). On the five bone cities all three are taken off:
  Rik's Nith Rib's (the nearest point 197 m off, 23 m from the city's quay), Perinen's Zenepal Rib's (57 m off, 13 m from a
  landing) and Woval's Perus Rib's (67 m off, 11 m from a landing). The `edges [seed:which ...] [--png <folder>]` tool
  (core/Islands) prints each city's stairs, cut ends, the search along each edge and the landings, and draws them; study
  `docs/design/studies/C100/` (Rik and Perinen). The `level` tool says the ribs cut back and the landings moved or taken off.
  **Plots on the beds (C89):** last in `CityLayouts.Lay` (`OnTheBeds`), a plot left on a cliff by a bed's cut is set down
  to its street's height: a **plot bed** (`StreetBeds.SetDown`), the ground under its building and `PlotRoom` round it cut
  level at the height of its street's bed before its door (no more than `Deepest` down, never up), banked at `Bank` beyond
  but not into another plot's room, in up to `SetDownRounds` (4) rounds as a neighbour's cut leaves the next on a face; its
  floor is the ground's under it. A house still on a cliff is taken off as `OffCliffsAtTheEnd` takes one (an open plot built
  on again in its place), then any other plot; a street front so left with no house gets an open plot built on again, or
  loses its open plots on a cliff (`FrontsBuiltAgain`); every floor is kept over the sea's line. `CityPlan.setDown`,
  `offTheBeds`; the `level` tool prints both and the stairs. Rik 33 plots on a cliff to 0 (32 set down, 4 taken off).
- **Open space (C50, the owner: "we shouldn't try to fill every single plot of land"):** `CityOpen`. `Houses` lays
  `CityOpen.Spare` more house plots than the city needs (`SpareShare` a sixth, and four a quarter for the greens), then
  `CityOpen.Leave`: (1) a **play green** (`CityArea` of kind `CityOpen.Green`, its `plots`, `quarter` and `things`) in each
  residential quarter, the homes taken in turn round the market, about `HomesAQuarter` (60) to a quarter, at most
  `MostGreens` (6): the run of three or four house plots side by side along a street (`Run`: fronts within
  `RowAligned`, gaps up to `RowAlong` 6 m) nearest the quarter's middle, off the major roads, its rectangle clear of any
  other plot, street or the market and leaving no house form over a third of its street (`HouseForms.Spared`); else two
  back to back (the white grid's cells), two side by side or one plot of `SingleLeast` (150 m2) or more; the whole
  rectangle is kept (marked a plot) and the theme's play things laid in it in rows from the back (`PlayOf`: the bone
  city's `City/BonePlay.cs`, none for the rest); (2) **open plots** (`CityPlan.open`, each a `CityPlot` with its `use`,
  `UsesOf(theme)`, by `OpenWhere`: by the water, at the edge, downwind or anywhere), the house plots taken in the seed's
  order weighted by `Share` (from `InnerShare` at the market to `OuterShare` at the radius, half on a major road, a fifth
  on the main street) until the city has its houses again, never more than half a street front (`MostOfAFront`) nor a
  front of under `LeastFront` plots; (3) `Across`: cross lanes laid again through the open plots (`AcrossDetour` 1.4), a
  plot a lane crosses dropped from the open. A rib house plot laid for side-on only because a deeper form was refused
  (`CityPlot.fallback`, `HouseForms.FrontAlong`) is left open where it is laid (`CityOpen.Keep`), so the plan lays the
  house elsewhere; and the seed's order leans to side-on at `HouseForm.lean` (`SideOnLean` 0.08): side-on is 25% of the
  four bone cities' rib houses (29% before). A city short of houses keeps its greens and leaves no plot open by the seed.
  Tool: `open [seed:which ...] [--png <folder> <tag>] [--things]` (core/Islands); study `docs/design/studies/C50/`; tests
  `CityOpenTests` (long but the small ones).
- **The landward edge (C52, the owner: "walls that can go around the land part of the city"):** `CityWalls.Lay`, the
  last thing the plan lays before its furniture (after `CityYard.DoorQuays`), makes `plan.wall` (`CityWall`). The
  **built ground** is every plot, open plot and area (`clear`, 4 m, and the wall's half thickness round each) and every
  street among the houses (within `AmongHouses` 14 m) or of the city's own (not an island way; a major road only within
  the radius), its half width and `StreetPad` round it; a stretch of street outside it is taken in unless it has an end
  over `LeaveReach` (30 m) from it (a road that **leaves**). On a 2 m grid the built ground is closed by `Close` (30 m),
  its holes filled, and its outline (`bounds`, each component over `AreaShare` of the largest) smoothed, moved out to a
  ridge's crest or a cliff within `FollowMost` (20 m) and pushed off anything nearer than its room; the **runs** are the
  stretches of it `Dry` (nothing within `ShoreClear` 10 m under the sea's reach line, a lake or a stream) and `Landward`
  (no water within 60 m outward, on three rays), each `RunLeast` (60 m) or more; under `LengthLeast` (200 m) in all, or
  for a town (radius under `TownShare` of a city's), a city of under `HousesLeast` (60) homes, a theme whose kind is open
  or the hulks, none (`none` says why). A **gate** (`CityGate`: `at`, `along`, `outward`, `width` along the wall, its
  streets) wherever a street crosses a run, crossings near one another one gate; a **pier** either side and at a run's
  ends. The kind is the plan rules' `wall` (`WallStyle`: `CityWallStyles.Bone` the rib wall, `CityWallStyles.Chalk` the bank and
  ditch, the rest `Open`); `CityClear.AtTheWall` keeps the furniture off it; a major road's gate carries the city's name
  sign (it was the chalk city's `plan.bank`, a circle, before); the bone city's jaw gate leaves the market's way in for
  the gates when it has any (`CityWalls.GatesAtTheWall`). The bone wall's and gate's recipes: `City/BoneWall.cs`. Tool:
  `walls [seed:which ...] [--before] [--png <folder> <tag>] [--parts] [--kinds]` (core/Islands); study
  `docs/design/studies/C52/`; tests `CityWallTests` (long but the small ones).
  **To the water (C55, the owner: "run to the water and end in a coastal tower"):** the samples also keep
  `WaterfrontClear` (15 m) off the waterfront's lines, the quay and the yard (`NearTheWaterfront`); then each open
  run's end goes `ToTheShore`: the shortest way within `ShoreTurnMost` (90 degrees) of its line, in `ShoreStep` steps,
  to the sea's reach line (a turn costs up to `ShoreTurnCost` times the length, an oblique last approach
  `ObliqueCost` a metre), crossing no built ground, waterfront, lake, stream or other run, down a sea cliff of up to
  `RockMost` (8 m) whose foot is the sea within `CliffAcross`; its last metres turned straight to the nearest water
  from where it comes within `ApproachBack` of it. The points go on the run's `line` (`shoreStart`, `shoreEnd` count
  them; `Landward()`, `Shoreward()`, `ToTheShore(segment)`), and a `CityWallTower` (`at`, `facing`, `high`, `wide`,
  `foot` the lowest ground under its drum, `ground`, `stands`, `fromWater`, `carried`) stands at the end, in place of
  its pier; the style names its tower (`WallStyle.tower`, `towerHigh`, `towerWide`; `CityWalls.Coastal`). An end that
  cannot is kept with its reason in `wall.inland`, or joined to a run within `JoinReach` by a dry, clear way. The bone
  tower's recipe: `BoneWall`'s "coastal tower" (`DrumCourses(seed)`); the kind tool draws its four seeds. Study
  `docs/design/studies/C55/`.
  **A simple line (C56, the owner: houses a road leads out to stay outside, and every walled city has a gate inland):**
  the first line is laid as before; then the **main built ground** is its grid's built cover closed by `MainClose`
  (10 m) and opened by `MainReach` (30 m: every part under 60 m across taken off), its parts of `MainShare` or more of
  the largest. A plot, open plot or area more than `BeyondReach` (20 m) from it, in a group (plots within `Close` of
  each other) half or more of which (`HugShare`) lies within the wall's room, `PushMost` and `HugSlack` of the first
  line, is **outlying** (`wall.outside`, `outsideAreas`), as is any plot further out within the wall's room of one;
  one that would stand nearer a kept plot or a kept street than their rooms and `OutsideRoom` (the wall's outer face
  and `OutsideClear`) and `CutSlack` comes back in. The line is laid again without them: a street among them, or a
  city street more than `BeyondReach` off the main ground, is a road that leaves (a gate where it crosses); the grid
  keeps the line where a kept and an outlying plot leave each its room (`Fill`'s weighted divide), and a point that
  still meets one is moved up to `FitMost` to fit; an outlying plot the line still crosses comes back in (up to
  `RootPasses`). The way to the shore keeps off them too. **Towers** (`Flanks`): over two, only the two outermost by
  their bearing from the market against the inland way keep theirs; the rest end at the water with a pier
  (`wall.seaEnds`). **A land gate** (`LandGate`, when no gate on a run's land part, `OnTheLandSide`, has a way leading
  `LeadsOutLeast` (20 m) out from the wall, `LeadsOut`; C107: Malok's one gate's Mowal Lane ran on beside the wall, never 12 m out): every
  `GateEvery`th point of a land part `GateFromEnd` from its ends, a lane from a street point inside within
  `GateInReach`, straight through the wall, to the nearest island path within `GatePathReach` (or `GateOut` out),
  dry, off cliffs, streams and the waterfront and a lane's room off every plot, crossing no other run; the cheapest
  by its length, `GateTurnCost` for facing away from the island's middle and `GateSteepCost` a unit of its steepest
  grade, laid by the plan's own street layer (`CityLayouts` passes `CityWork.Lay`) as `wall.landGate`; the gates are
  then laid again. A merged gate is set back onto the wall's line. Study `docs/design/studies/C56/`.
  **Both flanks and turrets (C58, the owner: "carry it to the water", "small turrets"):** an end `ToTheShore` cannot
  carry straight, with an outlying plot within `PastNear` (60 m), is carried on by `PastTheOutlying`: a search on a
  `Step` grid `PastReach` (150 m) round the end, up to `PastLongest` (400) of cost, to the sea's reach line, blocked by
  the built ground and the outlying plots' room (the line's own hash), the waterfront, the quay and the yard, a lake, a
  stream, a cliff and every run but its own end (`PastRunClear`, `PastFromEnd`), a metre within `ShoreClear` of the
  water costing `PastShoreCost`; pulled straight, its last metres turned square onto the water as `ToTheShore`'s. An
  outlying plot the way would wrap in (inside the way and the chord back to its end) is taken back in at its root with a
  kept plot's room and the search run again, up to `PastTakeMost` (4) of them (`wall.backIn`, the way's ring added to
  `bounds`); more, and the end stays inland. Its tower is `past`. The road it crosses gets its gate as any. **Turrets**
  (`Flanks`): each end at the water between the two outermost ends gets its kind's turret (`wall.turrets`, a
  `CityWallTower` of `WallStyle.turret`, `turretHigh`, `turretWide`) in place of its pier; ends within
  `TurretShare` turret widths share one (`AtATurret`). `wall.seaEnds` still lists the inner ends. The bone turret's
  recipe: `BoneWall`'s "turret" (`TurretCourses(seed)`); the kind tool draws its four seeds. Study
  `docs/design/studies/C58/`. On C97's plans no bone city of seeds 1 to 400 carries a flank tower past outlying houses, so
  `CityWallTests.AnEndStoppedByOutlyingHousesIsCarriedBesideThemToTheWaterAndItsTowerAndTheyStayOutside` holds the rule
  on a made case (`MadeCityWithOutlyingHousesByItsQuay`: a flat shore, a walled grid of houses, a quay before it and a row
  of houses along an island path beside the quay; the curator's answer), not a seeded city.
  **Watchtowers (C87, the user: "more towers watch towers on the wall itself"):** laid last (`Watchtowers`), for a
  kind with a `WallStyle.watchtower` (the bone city's only). Along each run's landward side, between its strong points
  (a gate with its piers, a coastal tower, a turret, an open run's end), each stretch clear of them by `WatchClear`
  (40 m) from their side gets one about every `WatchEvery` (150 m), counting the strong points, spaced evenly. One that
  would stand within `WatchStreetClear` of a street, off the landward side, where the line bends more than `WatchBend`
  (10 degrees) within `WatchStraight` (6 m) either way, or on ground falling more than `WatchFallMost` (2 m) across it
  is moved along the run to the nearest clear place within `WatchSearch` (30 m), else left out. Each is a
  `CityWallTower` in `wall.watchtowers` on the line, `facing` outward (its ladder on the inner side), `foot` the lowest
  ground round it. Mawas 6 on 1,377 m of landward wall in the plan tool, 6 in play. `walls` prints them and rings them in cyan.
  **A cliff-top tower (C60, the owner: "a tower on the cliff top"):** an end still left inland (and joining no run) is
  looked out from on `ToTheShore`'s bearings by `OnTheCliffTop`: `SeaCliffEdge` walks up to `ShoreReach`, up a cliff and
  across the top beyond (no stream, lake, built ground or outlying room, waterfront or other run), to where the last
  cliff ground meets the water within `CliffAcross` with its top over `RockMost` above the sea. The full coastal tower
  stands on that way back from the edge, its drum's side `CliffBack` (2 m: the ground's kinds are known on a 2 m step)
  or up to `CliffBackMost` back, where its drum's ground falls under `DrumFallMost` (1 m; C107: Lor's fell 1.4 m) and `SafeFoot` finds no cliff, road, stream or water 2 m round the drum, a street's
  room and 2 m off every plot; the nearest wins. It goes in `wall.towers` with `cliffTop`, `overSea`, `fromEdge` (the
  drum's side to the edge), `fromEnd`, `carried` 0; the end keeps its pier and its `inland` reason, and the wall is not
  carried up (the cliff stands for it). Study `docs/design/studies/C60/`.
  **Down the terraces (K37, the owner: "carry it down to the water"):** an end C55's straight ways stop at a cliff whose
  foot is land, with no outlying plot near and no run within `JoinReach` to join (`JoinsRun`), is looked for again on
  the same bearings by `Down(..., terraces)`: a cliff may be crossed when its foot is a terrace lower than the ground
  before it and the cliff is `RockMost` (8 m) or less, the last one to the water as C55's; the way keeps C55's other
  stops (the built ground, the waterfront and `WaterfrontClear`, a stream, a lake, another run). Its coastal tower
  stands at the water as C55's, `terraces` the cliffs it stepped down. Only Tonos (chalk, seed 6) of the 24 has such an
  end: carried 27 m down 2 terraces. Study `docs/design/studies/K37/`. Since chalk's 10 m terraces (C107) Tonos's ends no
  longer step down; Sagorith (chalk, seed 5) carries one down 2 terraces and is the test's example.
- **Homes by the yard (K39, the owner: "shipwrights' houses by the slips"):** `CityYardHomes.YardRow`, after the house rounds in `Houses`:
  up to `YardHomes` (12) house plots along the streets within `YardRowReach` (60 m) of the yard's middle, `YardRowAlong`
  (50 m) either way of the point nearest it (`CityWork.FrontAlong`'s and `HouseForms.FrontAlong`'s `to`), marked
  `CityPlot.byYard` (laid first, it moved more of a city: Rik's homes by its great building went); then within `YardRowFar` (100 m), and where that lays none a lane on dry ground (`YardLaneLowest`, kept only if homes front it)
  across the yard's head (`YardLane`); short still, the nearest houses within `YardNearest` (150 m) of its head are kept
  for it (`NearestToTheYard`). A yard home is never a green or an open plot, nor moved by a cross lane (the inn and the shops may still be taken from one, as from any house, so the inn keeps its place and its tables).
  The rest of the houses are as many as before (`CityOpen.Leave` opens the spare). Since C67's `OffCliffs` can leave a
  city a house short at the very end, an open plot with nothing on it is built on again while it is (Rik). The talk
  reads `byYard` into `TalkHome.byYard`. Tool: `yards [seed:which ...] --by-yard <folder> <tag>` (the 260 m round the
  yard, its homes yellow); `crews` counts them. Study `docs/design/studies/K39/`.
- **The great cities' buildings** (C31): `City/` holds each city's building types and furniture as building kit
  recipes, their looks from the biomes' entries, its door leaves (C62, `KitLeaf`, the bone city's `BoneDoors`), and a whole city's cost; `unity/docs/building-kit.md` has the detail,
  `CityBuildingsTests` the rules, `buildings <city|all> [folder]` the sheets.
- **Rooms furnished (C63, the owner: "variety in interior layout and choice furniture"):** `City/KitRoomPlan.cs` (the
  laying, any city), `City/BoneRooms.cs` (the bone city's layouts and what a household wants), `City/BoneFurniture.cs`
  (its 30 pieces indoors, three forms each). `BoneRooms.Furnish(recipe, household)` gives a `KitFurnished`; the household
  is filled by the caller from the people (talk is not this module's: `core/Islands/RoomsTool.cs`'s `HouseholdOf`).
  `KitShell` and `BoneKit` are untouched. Tool `rooms [pieces|kinds|mawas|all] <folder>` (core/Islands); study
  `docs/design/studies/C63/`; tests `KitFurnishTests` (one long).
- **Each city's furniture is its own (C33, the owner: "not just reskin the same shape of furniture for each city").**
  A piece's shape comes from how its people live, not only its look; `KitLikeness` measures two recipes' likeness with
  the looks taken away and no two cities' pieces of a kind reach `KitLikeness.Bound`; each city has three or more pieces
  of a kind no other city has, each saying where it stands and what a visitor's hands do at it (`KitType.stands`,
  `use`); `KitFurnitureFade` says what a city's region's towns take. `furniture` (core/Islands) prints the audit;
  `buildings all` also draws `furniture-by-kind.svg`, every city's pieces of a kind in grey. How each people lives,
  which its furniture follows:
  - **The chalk city:** sheep and apple farmers of cold, wet downs who live indoors round one hearth through long damp
    winters, so their furniture is joined oak, heavy and high-backed against the draught, raised off the damp floor;
    they sleep shut in box beds in the wall and press wool and cider (own: the cider screw, the wool press, the hurdle
    fold; the loom, the cheese shelves and the mounting block too).
  - **The terraced cone:** a people of hot terraces on a live cone, where the ground is warm and ash falls but the
    plume shows it first; they sit on steps cut in the terrace, sleep on warm rock over a flue, eat standing at
    counters, sink their stores in cool lava, light by sulphur torches and cook in the cone's steam (own: the ash rake,
    the plume vane, the steam cooker; the forge's anvil and quench tub, the ohia trough).
  - **The white grid:** people of the salt pans' glare, where wood is dear and shade is everything; they live on the
    floor of shaded courts on mats and cushions round tray tables, sleep on string cots on the roofs in the night's
    cool, keep food in salt, light through gypsum and tell the hours by the brine (own: the brine clock, the salt-cone
    rack, the brine trough).
  - **The bone city:** whalers in a treeless place who build with the whale itself: every frame a rib, every footing a
    vertebra, every screen baleen; they sit astride ribs and in vertebra chairs, sleep in rib cradles, burn oil and
    ambergris and keep their harpoons racked at the shore (own: the ambergris censer, the harpoon rack, the jaw gate).
  - **The city on the giant's back:** riders on a living back that breathes, turns once a day in the giant's hour and
    must never be cut; nothing is fixed: every frame stands on padded baskets and every joint is lashed, beds, seats,
    tables and lamps hang so the roll passes under them, and every loose thing is tied down before the hour a drum
    calls (own: the lashing frame, the turning drum, the girth post).
  - **The stilt city:** a people of the tide whose floor is a deck over water and whose street is a channel; they sit
    on root stools, sleep on mats under nets against the flies, hang their stores from the roof away from damp and
    crabs, keep the fire off the deck on a legged mud box, trade from canoes and go down to the water by stairs that
    read the tide (own: the tide stair, the crab pots under the house, the hive log).
  - **The town in the caps:** dwellers in a fungus wood where everything soft grows and the walls are flesh that
    burns; they sit and sleep on what they grow (puffballs, shelf fungus, a cap's hollow), keep fire in stone under a
    hood well away from the flesh, and light the dark by glow moss they must feed (own: the moss lamp, the spore
    sieve, the quern).
  - **The cliff city of the birds:** fowlers on a cliff of a million birds whose every floor has a drop below; their
    furniture is cut from the cliff, not stood on it: seats and beds are ledges and shelves, tables slabs out of the
    rock, stores dry-stone cleits the wind dries birds in; they lower baskets on ropes and keep ledges for the birds
    (own: the egg basket, the nest ledge, the windlass, the ledge rail).
  - **The city of lashed hulks:** salvors living in dead ships lashed together and always working, with the sea in
    the bilge every day; everything is what a ship had: they sleep in berths with lee boards, sit on coils and
    thwarts, eat at a capstan, keep sea chests that will not tip, swing lanterns from yards and pump (own: the bilge
    pump, the fender bitts, the net rack).

### The nine themes, in plain words

Each theme's materials are named from its home biome's entries in `Natures.cs` and `Biomes.cs`; on another biome the same
roles (wall, frame, roof, panel, footing) are filled from that biome's own stones and plants.

1. **The chalk city** (green downs; moor, pine fells): one street and its plots. Narrow plots square to the main street and
   the cross street, back lanes behind, side streets every 90 m, a bank with gates. Flint nodules with chalk, oak frames,
   wheat-straw thatch. Steep thatch, gable to the street. Windmills on the skyline, the yard's sheer legs over the harbour.
   Only here: the ship's frames rise on the slip. Majors: a cross.
2. **The terraced cone** (smoking cone; ash garden, geode, lodestone): every terrace a contour street with one row of houses
   backed against the next face, one stair straight up the fall line. Ropy lava, pumice, ohia, tree-fern rafters. Flat roof
   walks. Rings of lamplight climbing the black mountain. Only here: read tomorrow's wind from the plume at dawn. Majors: a stair.
3. **The white grid** (salt pans; thorn scrub, glass dunes, risen reef): square dikes 30 m apart set square to the quay,
   courtyard houses on the higher cells, pans in the low ones, every street straight. Salt crust, gypsum, date palm.
   Flat roofs with windcatchers. Only here: salt the catch. Majors: a square.
4. **The bone city** (whalefall; ice, risen reef): a spine street on the island's long axis, rib lanes every 24 m bending
   back toward the tail, houses between. Rib arches, vertebra footings, baleen screens, kelp thatch. Arched roofs to the
   ground. Only here: the ghost whale sings over the rib hall. Majors: a spine.
5. **The city on the giant's back** (sleeping giant only; the bizarre one): girths, great ropes across the back every 20 m,
   houses lashed along them, a spine walk from brow to tail; nothing cut, a floating quay. Back thicket poles, weed panels,
   giant's-scale shingle, barnacle-basket footings. Only here: the city turns under your feet at the giant's hour. Majors: a T.
6. **The stilt city** (mangrove maze; palm isle, cloud jungle, singing bamboo): rings of boardwalk round the quay with the
   channels between, spokes out from it, houses on stilts over the mud. Red mangrove poles and stilts, nipa thatch and
   panels, black mangrove footings. High-peaked thatch. Lamps doubled in still channels. Only here: the tide makes the
   streets (canoe lanes at high water, mud at low). Majors: a fan.
7. **The town in the caps** (mushroom wood; lantern moss, bamboo, jungle): houses ring the stems of the giant caps under
   them, rope bridges from cap to cap, the low roots below, a ring road round the queen cap. Cap flesh, puffball skins, soft
   tuff. The cap itself is the roof. The town glows at dusk. Only here: walk the bridges at dusk and find the rings of caps
   that were not there yesterday. Majors: a ring.
8. **The cliff city of the birds** (bird mountain; organ pipes, wind moor): galleries cut level along the steep face one
   above another every 8 m, houses' fronts on the ledge and their rooms cut 8 m back into the rock, a zigzag stair and rope
   lifts. Guano-white rock, basalt lintels, tussock turf lips, woven scrub screens. Rows of dark doorways on a white cliff.
   Only here: ride the rope lift up the face at dusk when every bird comes home. Majors: a zigzag.
9. **The city of lashed hulks** (the second bizarre one; a mangrove lagoon, a palm isle's or a risen reef's barrier lagoon,
   a sheltered crescent bay; a ship graveyard's shore): wrecked hulls lashed into a raft round a moored flagship, bows to
   the prevailing swell; the gangway from the landing and a ring of plank round the flagship are its majors, the planks
   between the rows of hulls its minors, ladders down into the hulls. It floats: no earthwork, its quay its own outer hulls
   (a floating quay out to the ship's depth), every berth riding the sea's own height (`CityPlans.DeckAt`: the sea's height
   at the berth plus its freeboard, so neighbours work against each other on a timetable of the sea, never a surprise).
   The tar boilers and smokehouses downwind on the outermost hulls (half the radius out or more) where a burning hull can
   be cut loose; the market on the flagship's deck; the rich in the high sterns upwind, the poor in half-sunk hulls. The
   breaking yard at the edge where new wrecks are warped in. Materials: the hulls of its own biome's wrecks (`Biome.wrecks`),
   worn plank, tarred plank, rope and sailcloth (the kit's WornPlank, Tarred, Rope, Sail). Berths: flagship 14 x 50, great
   hull 12 x 36, middling hull 8 x 26, half-sunk hull 7 x 20, the shops 6 x 16, the works 6 x 10, each hull lying along its
   plot from its stern at the street, each type raised from its own recipe (C36); boardwalk spans are its streets, mooring
   piles its furniture. From the sea: a thicket of masts with no ship under way, lanterns swinging in rows at night, the
   sound of hulls grinding and rigging. Only here: bring a wreck in and watch it become a street.

### What Unity's half draws (built, `../City/CLAUDE.md`, but for the hulks' berths riding the sea)

The plan is all plain data. Unity raises, for a city within its whole step: each plot's building by `BuildingType.name`
and size at `plot.Building` (its front along `plot.front`, at `plot.floor`), open ones with insides; each street as a
paved band at its points' heights (only the main street is cut into the ground; the giant's are laid on the hide; the
hulks' are deck planks at the sea's height; a `Boardwalk` stretch of `plan.waterfront` a deck at its heights on posts,
a `Quay` stretch's wall along its `edge` and its moorings, C41; a door's quay, `CityEdge.door`, the same, C42); the yard's slip on its ground, the yard's building laid down its bed and the ship's cradle at `plan.slip`'s `shipFrom` to `shipTo` at her keel's heights (C42); the market's square (`CityArea` of kind `market`; a pan or a cap is not a square); the floating quays, the bank, the pans, the caps; the
furniture by kind; the signs with their words and pictures; and, for the hulks, every berth set on the sea's height each frame (`DeckAt`). Each
building type is raised from its kit recipe (`BuildingType.kit` in `KitBuildings.City(kitCity)`), sized to the plot.

## Rules

- Plain arithmetic, any thread; the same recipe makes the same ground.
- **The game makes the core's islands (I11):** the Editor and the build (Mono) work a float sum at double precision,
  the core (.NET) at single; a float turned into an int (a recipe's seed, `(int)(U(3) * 1e9f)`) is cast to `float`
  first, so both round alike, or the game lays another island than the chart's at the same place (seed 1's green
  downs at square -2,3: 614 m against the chart's 1,672 m). `MadeIslandsAsChartedTests` (the Editor's until #1548, now the core's) holds it.
- Every island it gives has a landing: a change that makes `EveryBiomesIslandsHaveALanding` fail is a broken maker.
- Every island keeps the site rules (`SiteTests.EveryIslandKeepsTheSiteRules`; the census prints how many break one,
  and must print 0).
- Five cities, five themes, the giant's on the giant, the hulks' where the ground fits; every island in one region
  (`CityThemesTests`). Every city keeps its landing, the site rules and a quay; the giant's ground untouched; every
  street within its rank's grade but its steps; no plot in the sea (but the hulks'), on a cliff or across a street; every
  plot fronting a street and a short walk from a major road and the market; the majors joined to the quay, the market
  and the great building; the waterfront on the water; the smoke downwind of the rich (`CityPlanTests`, long).
  No street, market or door of a city under the sea's reach and its margin, every low stretch raised to the quay's
  height (`CityShoreTests`, long).
- No great sites in neighbouring squares, five cities, every lane joined, no gap round a cave mouth, a large island
  holding a city before a medium one up to 30 km nearer its mark (`WorldSites.Mark`) and not past it (`WorldSitesTests`).
- A ramp up a steep hill winds and is mostly ramp, not steps; no way fills the sea or cuts past its cap; a
  settled island keeps its landing and the site rules (`WaysTests`).
- Every biome within half and twice its share; home's neighbours ordinary (`BiomeBalanceTests`).
- Seascapes hold their shares, no land touches, great sites keep 9 km apart (`IslandLayoutTests`); `horizon`
  for what a crew sees.
- Every great city has a quay, every island an anchorage (`ShipAccessTests`).
- From every gorge's bridge the lip and the pool are in sight, the lip about 20 m up and the river about twice as
  far down; rivers run downhill; the trail reaches the rim and the bridge (`GorgeTests`).
- An island's first sight has a way; every sight is in sight from its vantage and big enough in the eye; nothing is
  found by luck alone; at most one island in ten has no vantage showing something out of reach; the bridge looks down
  on a cave (`ViewsTests`).
- Every biome has ground cover (and a canopy and understory where it is wooded), partners that grow in it, stone on
  its beach and inland, birds and prey; every hunter has prey and a sign; of the myths no island's share but the giant; an islet has no
  large land animals; the same island has the same life (`NatureTests`).
- Every biome's growth is drawn as a kind the game draws; the forest stands about its canopy and lower to the weather;
  no plant on a cliff, way, river, lake or field but a hedge, none on a beach but a shore plant; every island's trail is
  walkable on the drawn ground and its view sees the sea; the same seed lays the same tiles in any order
  (`IslandGrowthTests`).
- No two cities' pieces of furniture of a kind as alike as `KitLikeness.Bound`; every city three pieces of its own;
  towns take furniture by the fading rule (`CityBuildingsTests`).
- Judge a change on the sheets: `dotnet run --project core/Islands -c Release -- sheet 1 biomes.png 20` and
  `... sheet 1 near.png 20 world`; `census 1` for the counts, `faults 1` for why recipes fail; `closeup 1 c.png` for streets, ramps, terraces and
  fields at 1 to 1.5 m a pixel; `lineup 1 l.png` for sizes at one scale; `biome 1 downs d.png` for ten of a biome.

## Not yet

The source is installed in play (I07) and its grounds, colours, ways, fields and cities drawn (above); still to come as
raising steps (I01): the other sites and the anchorage; the cave mouth needs one hook
in the ground step to leave its cut cells out.

**What grows, in play, has a first answer (#202, `-island-plants`, off): not from `IslandGrowth`'s trees but by rules a kind,
`PlantRules`, laid on the raised grid; `IslandGrowth` gives it only its trail and landings. `IslandGroundCovers` here (and `IslandGroundCoversStrange`) holds the
ground's patches and `IslandPlantsSwitch` the switch; `../../../../docs/islands-and-land.md`, "Ordinary islands planted".** All
twenty-two kinds have rules; the great cities' islands still wait for this (I09's Unity half): a raising step that asks `IslandGrowth.For` on the island's worker (with the
plan's `MadeGround`) and hands each tile's `trees` to `ForestStand` (drawn by `ForestShapes.Of(kind)`, scaled by height
as the forest island's), its `palms` to `PalmsStep` (made `PalmGroves.Palm`s there: `Drawn` for the shape, size and turn,
`PalmPlan.CrownReach` for the crown, in place of `PalmGroves.Place` for a made island), its `grass` to `GrassPlan.Near`'s
clear and its `ways` to the hill path's worn look; the trunks to `SolidTrunks`. Not built.


Known faults: faint radial
creases at summits, coarse grids for big islands, landings counted generously on low islands.
