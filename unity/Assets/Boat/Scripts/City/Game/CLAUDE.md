# The city's game side (`Boat.City`)

The great cities as the game has them (R21): the cities in the sailing world (`CitiesInWorld`: laid when their island is
raised, the sail-in jump), the city's boats (`CityBoats`), its doors and rooms shown (`CityIndoors`, `CityIndoorsShown`), its
lit windows (`CityWindowsShown`), its people's face (`CityPeopleFace`), the talk's towns (`TalkTowns`), where the views stand
in its scene (`CityViews`), the one file where the city's faces are filled (`CityFacesFilled`), and the starting village laid and drawn on the home island (C149:
`HomeVillageLaid`, `HomeVillageDrawn`, `HomeVillageLetGo`; #1556: `TalkTowns.Home`, `TalkTownsHome.cs`, the village as the talk's town with its 24 people;
#149: the 24 alive, `HomeCast` who is who, `HomePosts` a row a place, `HomeVillageAlive` their day joined; #1153: `HomeStormFolk` the 24 through the hour before a storm and the hours after, `HomeStormComes` which storm; `CapCast` the town in the caps; drawn behind `-people` by
`VillagePeople`, `VillagerShown` and `VillageCrowd`, and only where the made village stands: `docs/design/studies/149-villages-alive/README.md`; the home village made again,
behind `-home-village-made`: `HomeVillageMadeShown` draws it from its recipes over the old houses' unseen walls and floors, `HomeVillageLamps` its gourd lamps, `HomeVillageLaid.Made` which plan is laid: `docs/design/studies/home-village-made/README.md`;
#1571: the near isle and its village in play behind `-near-isle`: `NearIsleInWorld`, `NearIsleMade`, `NearVillageShown`, `NearPeople`,
`NearVillageAlive`, `NearCast`, `NearDays`: `unity/docs/islands-and-land.md`, "The near isle in play"; `NearIsleGround` is the kit bench's; and making way for the players behind `-people-make-way`, never compiled either:
`TownWayGround`, `CapTownAlive`, `CapFolkWay`, `WayPlayersNear`, `CapTownMakeWay`: `docs/design/studies/149-make-way/README.md`;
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
- **The crew's book in play:** `CrewBookInPlay` (`-ship-made` or `-trade`) finds, on a worker, the nearest city whose yard builds ships (`ShipCity`) for `CrewBook.Here`, and
  without `-trade` keeps the book itself: saves it, tells friends. Only that city's slip ever holds her.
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
- **How each lies:** `BeastStay.lies` and `AshoreShapes.Lays` (like a sphinx, on a hip with the chin on a paw, flat on a side, curled, on the back; below nought the other
  side round). The dog's is by the hour (`LiesBy`), with a scratch between two; `BeastDay.sleeps` is a kind's own. Look at a change from above, the side and the nose in a second:
  `tools/kit-bench/Bodies` (its first line says how).
- **Perched:** a stay off the ground (`BeastStay.perched`: a hen's own place on the pole, the goat on the old man's bench, the cat's roof) is not pushed aside by a body.
- **A hand on the dog:** `Petted`, one grip a person with how many of their hands; `belly` and `fond` go toward a target like `dogOut`. The holder says it again every 1.2 s,
  so one who joins late sees it. Two hands, one friend's or two friends' one each, and he rolls over.
- **Called from their day:** the loose goat is fetched by Neth when his day has room (`Fetched` lays his stays again), else she walks home at dusk; a fish is taken away by the
  keeper of the loose things when it is eaten (`Eaten`).
- **The signs:** hens under a house (`RainSoon`), goats down by day (`WindSoon`), the dog at the dock's end (`SailsWatched`). They must stay true: nothing else
  may put a hen under a house or a goat down by day (`VillageBeastsTests`).
- **Sent:** a hand's taking and letting go, and how often somebody has visited the dog (`ISharedWorld.AnimalHand` with `BeastsDrawn.Place`, heard by `Shared.AnimalSaid`).
  Visits are kept a player and a world (`GameFolder`, `dog.visits.<seed>`).
- **Drawn:** `BeastsDrawn`, one mesh a place on `LowWork`, `Look/AshoreShapesYard` and the wild animals' shader; the scene part must be laid again once for `VillagePeople.beastLook`.
- **Seen without Unity:** the kit bench's `--beasts`; `docs/design/studies/99-village-animals/`.
- **Heard:** `Crossed` says who is heard and when, `BeastSounds.Heard` how loud and how far, `Sound/BeastTakes` in which recording. Nothing is read before somebody is near, nor asked for beyond its reach. The cat mews once, at a fish.
- **Prove a change:** `core/Tests.Integration.Islands/VillageBeastsTests`, `FarmBeastsTests`, `core/Tests.Sound/BeastVoicesTests`.

## A village in all weathers (`-village-weather`, off; compiled, never seen in Unity)

- **One word for five things:** it turns on `-people-make-way`, `-towns-in-the-rain`, `-town-sound` and `-trodden-ground` too, and is a part of `-all-new`. Study and pictures:
  `docs/design/studies/village-weather/README.md`. Home needs `-home-village-made -people`; the near isle and the ordinary islands' homes take it with their own switches.
- **Plain, on a worker with the day** (`VillageDay.Lay`): `VillageSky` reads the day's showers and fogs ahead (the seed's, so nothing is sent), `VillageRain` and `VillageFog` lay them into
  the people's stays by `VillageLaying`, and last `People/NoneThrough` parts whoever would stand in anybody. What a village has of its own (roofs, who does what, who watches in fog) are `LiveVillage`'s virtuals.
- **Before a storm:** `VillageStormWatch` asks each 20 s which storm is due; the day is laid again with it (`HomeStormFolk`). `HomeStormGrips` and `HomeStormHands`: a crew's own hand on a rope or a canoe's side,
  by `Crews.Here` as at the dock's bell. The boats go at their people's pace whether helped or not, so every machine sees the same haul; the help and its thanks are this machine's own.
- **Drawn:** `HomeVillageParts` says which pieces a shower changes (3: they always stand alone) and which only a storm does (30 more: joined in two meshes until one is due). `HomeVillageWeatherShown` makes
  a changed piece again on a worker and stands one a frame. `VillageWet` and `VillageWetShown` wet one village at a time, the one this eye is in.
- **Heard:** `HomeVillageHeard` writes the home village's list of sounds as the caps' is written, for `Sound/TownHearing`.
- **Prove a change:** `VillageWeatherTests`, `HomeVillageHeardTests`, `BeforeTheStormTests` (`core/Tests.Integration.Islands`); `village-weather shower|through|spells|cost` of `core/Islands`; the bench's `--weather`.
- **Gotcha:** `HomeVillageLaid.PlanOf` lays the old houses unless `HomeVillageLaid.Made` is set: a test or a tool of the made village sets it first, and puts it back.

## The village talks (#1567, `-talk` with `-people`; off by default, not compiled by Unity yet)

- **Who decides:** the host, five times a second (`VillageTalk`): `Talk/TalkRound` picks whom a raised hand is meant for and what is said, and
  gives `TalkSent`s: who, to whom, what kind, what about, read or not, when. Only those are sent (`Shared.Send.Talk`, `Net/TalkPacked`).
- **What each machine shows** from them: `TalkShown` (who stands and turns, `People/LivePause`; what body and face do; the mouth by the murmur's
  beats; the words for this player alone), `WordsLaid` and `WordsShown` (the letters, `Shaders/WordsInAir.shader`), `TalkHum` (the line as notes and
  the person's mouth, to `World/Hums`, heard by `Sound/HumsHeard`).
- **Who raises the first hand:** the nearest grown one with free hands within 6 m of a crew that has never talked (`TalkRound.MeetsFirst`, by the host; `Talker.hails`): their hand goes up, they say
  their own `first-wood` or `first-resin` line (`CrewLacks`, from the canoe yard; a greeting when nothing is lacking) and wait 6 s for a hand in answer. Once in a save: a grown one talked to is in
  the `SpokenBook`. A crew that raises its hand first hears the same line after the greeting. It wants `-talk` as well as `-people`.
- **Put down or not:** `TalkShown.KeepsAt`: a pot, fish on the fire, the loom and anything done sitting go on; the rest waits.
- **Gotchas:** a leave-taking is still being said when the talk has ended, so ask `Speaking`, not `Talks`. A walker's own time is held, never their place.
- **Left open:** asks and tokens (`Talker.ask`, `Hearer.tookToken`; their half in play is #1560), news of other places (`Talker.news`), thanks (said only for an ask done).
- **Prove a change:** `core/Tests.Islandmaker/TalkRoundTests`, `core/Tests.Integration.Islands/HomeVillageTalksTests`, `core/Tests.People/LivePauseTests`,
  `core/Tests.Sound/HumMadeTests`; `dotnet run --project core/SoundRender -c Release -- murmurs <folder>` for the ear.

## The old song kept by people (behind `-song-in-pieces`, in `-all-new`)

`docs/design/studies/song-kept-by-people.md` says what it is and shows it. `SongInPlay` finds the five cities on a worker, looks at the
crew, lets `SongKeeping` (Goals) decide on the deciding machine and tells the rest. `VillageSings` and `FireSung` are the home
village's people at the fire; `SingersShown` and `SingersAlive` the singers on a quay, by the gangway, aboard and at home;
`SongQuays` where on a quay they sit; `HomeGuests` where each lives and works at home; `GuestThings` and `GuestThingsShown` what
they brought; `SongWay` their words of the way. With the switch off none of it is made. Tests: `FireSungTests`,
`HomeGuestsTests`, `SingersAliveTests` (`core/Tests.Integration.Islands`). A picture without Unity: `BENCH_SONG`
(`tools/kit-bench/README.md`).

## The new home rising (behind `-new-home` with `-evening-door-rock`, off; #1631)

- **What is kept:** `RisingDeeds` alone (who landed when, the timber brought), one line of text, by the deciding machine (`NewHomeInPlay`): told by
  `Shared.Send.NewHomeText`, saved as `newHome`. All else each machine works out from it and the clock (`VillageRising`).
- **Who lands the people:** whoever carries them calls `NewHomeKept.Land(second, households)`. Until then the Debug page's rows or `-new-home-day 14` (`-new-home-bare`: no timber).
- **What stands:** `NewHomeStands` (a list, a key a thing), a home at its step `RisingHome`, solids `NewHomeSolids`, made on a worker `NewHomeMade`, drawn
  `NewHomeShown`; on the island's drawn ground with no earth moved: `MadeIslands/NewHomeLaid`.
- **Who lives there:** `NewHomeAlive` (a day from the deeds and the clock), `NewHomePeople`. `NewHomeKept.Where` is where the village is now, for what follows home.
- **Prove a change:** `core/Tests.Integration.Islands/NewHomeRisesTests`; seen by `new-village:door:<day>@<hour>` on the kit bench; `docs/design/studies/new-home-rises/`.

## Everybody aboard (behind `-everybody-aboard`, off; with `-people` and the made village)

The village's twenty-four carried to the new home in the ship (#1627, #1631). `docs/design/studies/everybody-aboard/README.md` says what
it is, shows it and says what is not proved.

- **The plan:** `CarryPlan` (who sits where by day, by night and below, in her frame; what each saves; what it weighs), `DeckWays`
  (the ways between, by the player's own walking, round `Lumber`), `AshoreWay` (the beach, the pier, where a ship can land them).
  Move something that lies on her decks in `Boats/ShipMade*.cs` and `CarryPlanTests` says who now sits in it.
- **What is told:** `PeopleCarried`, one text, saved (`SaveGame.carried`, `World/AboardKept`) and sent (`Shared.Send.AboardText`). One machine decides
  (`AboardInPlay`: raised hands, the gangway, `DeckFelt` for the sea, the land about her); every machine makes the same people of it
  (`AboardAlive`, `CrossingSong`), and `AboardShown` draws them with `VillagePeople`'s own bodies.
- **A gate** is the moment somebody is at the gangway's foot (or over her side), given when their household is asked, two never the same: change a pace and the
  gates stay apart, but `UpTheGangway` must not be so long that `GangwayApart` puts two on one plank step.
- **How they lean:** `DeckSway`, each machine's own from the ship's turning; only how each body tips differs between machines, never where they are.
- **While it is begun** the village at home is not drawn (`VillagePeople.Elsewhere`).
- **Acts** of the crossing are `People/ActsAboard`, `HandsAboard`, kept out of `PersonActs.All` so a village bakes none of them; this one bakes only `AboardCost.Acts()`.
- **Tests:** `CarryPlanTests`, `CarryingTests`, `ShipWithEverybodyTests` (its sailing long), `core/Tests.Integration.Islands`. **Pictures and films without
  Unity:** a ship's key with the word `aboard` and a moment (`tools/kit-bench/Meshes/AboardScene.cs`); `node docs/design/studies/everybody-aboard/film.mjs <folder> [name]`.
