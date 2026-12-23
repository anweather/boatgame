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
- **The crew's book in play:** `CrewBookInPlay` (`-ship-made` or `-raft-made`) opens `CrewBook.Here` on a worker with the nearest city whose yard builds ships, tells friends
  what is in it as the chart is told, and has the Debug page's rows for the rack and the shelter. Only that city's slip ever holds her.
- **The crew's ship at the cities:** `ShipAtCities` (`-ship-made`): the keepsake of a city she lies still at, and the pieces of her paid for on its yard's
  slip (`../../Boats/CLAUDE.md`, "The ship made as a home").
- **The ship on the slip** (`-ship-on-the-slip`, off): `SlipInPlay` lays the yard in every city that builds ships (the kit's own yard is cleared,
  `KitBuildings.YardCleared`), grows her by the crew's book and the world's clock (`Goals/SlipDays`), takes the keeper's coins on the bench (`Asks/SlipPay`), launches her when a hand is raised near her, and
  holds out the wedge (a `WorldSwitch`); `LaunchRing` is the wave in the sea, `SlipWords` what the wright says. Tests: `core/Tests.Integration.Islands/SlipDaysTests`.
- **Prove a change:** the lint, `node tools/make/compile.mjs build`, `node tools/measure/city/visit.mjs <folder> --sail-in
  bone:13`, `node tools/measure/city/city.mjs`.
- **Doc:** `../CLAUDE.md`.

## A shore told of (`-somebody-knows`, `../../Crossing/`)

- `KnownHere` hands the shore; `ShowsTheWay` turns the teller so that the arm of the move lies along the way and sets their eyes on the horizon; `LiveVillage.Telling` does
  it for an island's people (`HomesPeople`, `NearPeople`; `OneSpeaks` hums and writes the line), `TalkShown` for home's. One who sits points only within 45 degrees.
- `CityTells`: a great city's people say it in words alone, once a visit and to a raised hand; its crowd has no bodies to point with yet.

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
