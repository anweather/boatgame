# The city's game side (`Boat.City`)

The great cities as the game has them (R21): the cities in the sailing world (`CitiesInWorld`: laid when their island is
raised, the sail-in jump), the city's boats (`CityBoats`), its doors and rooms shown (`CityIndoors`, `CityIndoorsShown`), its
lit windows (`CityWindowsShown`), its people's face (`CityPeopleFace`), the talk's towns (`TalkTowns`), where the views stand
in its scene (`CityViews`), the one file where the city's faces are filled (`CityFacesFilled`), and the starting village laid and drawn on the home island (C149:
`HomeVillageLaid`, `HomeVillageDrawn`, `HomeVillageLetGo`; #1556: `TalkTowns.Home`, `TalkTownsHome.cs`, the village as the talk's town with its 24 people;
#149: the 24 alive, `HomeCast` who is who, `HomePosts` a row a place, `HomeVillageAlive` their day joined; `CapCast` the town in the caps; drawn behind `-people` by
`VillagePeople`, `VillagerShown` and `VillageCrowd`, and only where the made village stands: `docs/design/studies/149-villages-alive/README.md`; the home village made again,
behind `-home-village-made`: `HomeVillageMadeShown` draws it from its recipes over the old houses' unseen walls and floors, `HomeVillageLamps` its gourd lamps, `HomeVillageLaid.Made` which plan is laid: `docs/design/studies/home-village-made/README.md`;
#1571: the near isle and its village in play behind `-near-isle`: `NearIsleInWorld`, `NearIsleMade`, `NearVillageShown`, `NearPeople`,
`NearVillageAlive`, `NearCast`, `NearDays`: `unity/docs/islands-and-land.md`, "The near isle in play"; `NearIsleGround` is the kit bench's;
the ordinary islands' homes in play behind `-island-homes`: `HomesInWorld`, `SmallPlaceShown` (any small place drawn and stood on), `SmallPlaceSmokes`,
`HomesPeople` living `HomesAlive` with `HomesCast`, `HomesTalk` what they say: `unity/docs/islands-and-land.md`, "The ordinary islands' homes in play"). Not its look (`../Look/`),
its faces (`../Faces/`), its own scene (`../Scene/`) or its measurers (`../../Measure/`: `CityWalk`, `CityVisit`, `CityChecks`, `PassageHelm`, in `Boat.Measure`).

- **May reference:** `Boat.World`, `Materials`, `LandPlan`, `Paths`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Look`, `Land`, `IslandMaker`, `Boats`,
  `Talk`, `Goals`, `BoatPlan`, `CityKindFaces`, `CityKinds`, `CityLook`, `CityFaces`, `CityScene`, `MadeIslands`, `Kit`, `KitDrawn`, `People`; no package (its `.asmdef`, held to
  `tools/work/modules.txt` by the lint). It names nothing of the game's assembly (0 upward crossings).
- **Shaders:** `Shaders/`: `DoorwayDark`, `CityWindows`, `FarLights`, `PersonFade`, `CrowdPerson` (#149, the crowd's baked bodies) (the city's scene draws with them too,
  found by name), and the test grounds' `TestGround`, `TestGroundWater` (`TestGroundSurface.hlsl`). **Tests:** the city's core tests are the island maker's (`core/Tests.Islandmaker/`), `CityBlocksTests`
  among them (the look's Unity tests until #1548); its own, `Tests/` (`Boat.City.Tests`): `CityBoatsTests` (B423). **Scene parts:** `../Editor/`: `CitiesPart`,
  `CityPart`, `TestGroundPart`, `VillagePeoplePart`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref` (the workbench's, `WorkbenchPart`, is the kit's, `../../Kit/Editor/`) (`CityPart` stands the player by the land's
  crew face, `ILandCrew`).
- **A start near the Evening Door:** `SailToTheDoor` (`-door-start` with `-evening-door-rock`, and the Debug page's row "Sail to the Evening Door"): the ship 1,500 m west of the
  Door's middle under sail, a fair afternoon and its wind held, the hour `-start-hour` names told there and not at home.
- **The crew's ship at the cities:** `ShipAtCities` (`-ship-made`): the keepsake of a city she lies still at, and the pieces of her paid for on its yard's
  slip (`../../Boats/CLAUDE.md`, "The ship made as a home").
- **Prove a change:** the lint, `node tools/make/compile.mjs build`, `node tools/measure/city/visit.mjs <folder> --sail-in
  bone:13`, `node tools/measure/city/city.mjs`.
- **Doc:** `../CLAUDE.md`.

## The village's animals (#99, `-village-animals`, off; wants `-people -home-village-made`, the farms `-island-homes`)

- **Who:** `Animals/VillageBeasts`: Rar and Niloth's old yellow dog; Moralik and Sano's four hens and the cock; Sukir and Loth's three hens; Neth and Zer's
  two goats; Nel and Kas's pig; nobody's cat. `Animals/FarmBeasts`: one kind a people, where `HomesLaid.spots` has its beasts (`HomesLaying.BeastsGoAbout`
  leaves the building kit's still ones out, on every machine alike, so it is set by the switch in `HomeVillageLaid.Fill`).
- **Where each is:** `BeastDay`, laid once a day on the people's worker from their own day and `DaySky`, on `YardGround` (a 0.25 m grid of what is shut). Never add
  a branch that puts one elsewhere at once: send it (`Beasts.Send`, an errand that begins where it stands and ends where its day has it).
- **What is learnt, four times a second of the world's clock:** the step out of a body's way, how far the dog has got up (`dogOut`, seconds into getting up, walking and
  sitting, run backward to lie down again). Both go toward a target and forget how they began, so two machines agree and a late joiner starts at the target.
- **The signs:** hens under a house (`RainSoon`), goats down by day (`WindSoon`), the dog at the dock's end (`SailsWatched`). They must stay true: nothing else
  may put a hen under a house or a goat down by day (`VillageBeastsTests`).
- **Sent:** a hand's taking and letting go, and how often somebody has visited the dog (`ISharedWorld.AnimalHand` with `BeastsDrawn.Place`, heard by `Shared.AnimalSaid`).
  Visits are kept a player and a world (`GameFolder`, `dog.visits.<seed>`).
- **Drawn:** `BeastsDrawn`, one mesh a place on `LowWork`, `Look/AshoreShapesYard` and the wild animals' shader; the scene part must be laid again once for `VillagePeople.beastLook`.
- **Seen without Unity:** the kit bench's `--beasts`; `docs/design/studies/99-village-animals/`.
- **Prove a change:** `core/Tests.Integration.Islands/VillageBeastsTests`, `FarmBeastsTests`, `core/Tests.Sound/BeastVoicesTests`.

## The village talks (#1567, `-talk` with `-people`; off by default, not compiled by Unity yet)

- **Who decides:** the host, five times a second (`VillageTalk`): `Talk/TalkRound` picks whom a raised hand is meant for and what is said, and
  gives `TalkSent`s: who, to whom, what kind, what about, read or not, when. Only those are sent (`Shared.Send.Talk`, `Net/TalkPacked`).
- **What each machine shows** from them: `TalkShown` (who stands and turns, `People/LivePause`; what body and face do; the mouth by the murmur's
  beats; the words for this player alone), `WordsLaid` and `WordsShown` (the letters, `Shaders/WordsInAir.shader`), `TalkHum` (the line as notes and
  the person's mouth, to `World/Hums`, heard by `Sound/HumsHeard`).
- **Put down or not:** `TalkShown.KeepsAt`: a pot, fish on the fire, the loom and anything done sitting go on; the rest waits.
- **Gotchas:** a leave-taking is still being said when the talk has ended, so ask `Speaking`, not `Talks`. A walker's own time is held, never their place.
- **Left open:** asks and tokens (`Talker.ask`, `Hearer.tookToken`; their half in play is #1560), news of other places (`Talker.news`), thanks (said only for an ask done).
- **Prove a change:** `core/Tests.Islandmaker/TalkRoundTests`, `core/Tests.Integration.Islands/HomeVillageTalksTests`, `core/Tests.People/LivePauseTests`,
  `core/Tests.Sound/HumMadeTests`; `dotnet run --project core/SoundRender -c Release -- murmurs <folder>` for the ear.
