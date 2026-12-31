# The city's game side (`Boat.City`)

The great cities as the game has them (R21): the cities in the sailing world (`CitiesInWorld`: laid when their island is
raised, the sail-in jump), the city's boats (`CityBoats`), its doors and rooms shown (`CityIndoors`, `CityIndoorsShown`; the furniture's shapes made on a worker `CityIndoorShapes`, the rooms `CityRoomsFurnished`, their light `CityRoomsLit`, `CityDoorwaysDark`, `CityDoorLamp`), its
lit windows (`CityWindowsShown`), its people's face (`CityPeopleFace`), the talk's towns (`TalkTowns`), where the views stand
in its scene (`CityViews`), the one file where the city's faces are filled (`CityFacesFilled`), and the starting village laid and drawn on the home island (C149:
`HomeVillageLaid`, `HomeVillageDrawn`, `HomeVillageLetGo`; #1556: `TalkTowns.Home`, `TalkTownsHome.cs`, the village as the talk's town with its 24 people;
#149: the 24 alive, `HomeCast` who is who, `HomePosts` a row a place, `HomeVillageAlive` their day joined; `HomeEvenings` who stays up late, `HomeNights` each one's bed and the way there (`HomeIndoors`), laid last (`LiveVillage.NightLaid`), a sleeper drawn by `CrowdCost.Abed`: `VillageNightTests`; `Nights` is that rule for any place (a bed each, together or not, who stays up and until when), used by the home village, the near village (`NearVillageAlive.NightLaid`) and the ordinary islands (`HomesNights`): `OtherVillagesNightTests`; #1153: `HomeStormFolk` the 24 through the hour before a storm and the hours after, `HomeStormComes` which storm; `CapCast` the town in the caps; drawn behind `-people` by
`VillagePeople`, `VillagerShown` and `VillageCrowd`, and only where the made village stands: `docs/design/studies/149-villages-alive/README.md`; the home village made again,
behind `-home-village-made`: `HomeVillageMadeShown` draws it from its recipes over the old houses' unseen walls and floors, `HomeVillageLamps` its gourd lamps, `HomeVillageLaid.Made` which plan is laid: `docs/design/studies/home-village-made/README.md`;
#1571: the near isle and its village in play behind `-near-isle`: `NearIsleInWorld`, `NearIsleMade`, `NearVillageShown`, `NearPeople`,
`NearVillageAlive`, `NearCast`, `NearDays`: `unity/docs/islands-and-land.md`, "The near isle in play"; `NearIsleGround` is the kit bench's; and making way for the players behind `-people-make-way`, never compiled either:
`TownWayGround`, `CapTownAlive`, `CapFolkWay`, `WayPlayersNear`, `CapTownMakeWay`: `docs/design/studies/149-make-way/README.md`;
the ordinary islands' homes in play behind `-island-homes`: `HomesInWorld`, `SmallPlaceShown` (any small place drawn and stood on), `TownPieces` (which of a place's pieces are drawn to an eye, and made; the near village's too), `SmallPlaceSmokes`,
`HomesPeople` living `HomesAlive` with `HomesCast`, `HomesTalk` what they say: `unity/docs/islands-and-land.md`, "The ordinary islands' homes in play"). Not its look (`../Look/`),
its faces (`../Faces/`), its own scene (`../Scene/`) or its measurers (`../../Measure/`: `CityWalk`, `CityVisit`, `CityChecks`, `PassageHelm`, in `Boat.Measure`).

A great wave and the canoes on the beach: `BoatsLeftAshore` (plain: lifted, turned, carried and left where the water ends, by `Sea/SeaFlood`; then
somebody grown of the canoe's own house, awake, pulls it home step by step, `CanoeHands`), drawn by `BoatsAshoreShown` for the home village and the near one. The boats at the
dock and the ordinary islands' boats are not in it. `BoatsLeftAshoreTests`.

The great storm over home (S10, behind `-storm-over-home`): `StormOverHome` its plain state by the clock (what stands, the fire, the wind on a body, the sea), `HomeStormLife` its
people from the hour of gong and shutters, which is any storm's (`HomeStormFolk`, `HomeStormDue.ruins`) and goes over into the way up the hill, to the evening after, `HomeStormInPlay` the one that joins them to the game (the hooks in `RuinKept`, the Debug rows, the text sent), `HomeStormShown` the
houses in three states. The singers who live at home sit out the storm with the others (`HomeStormLife.Guest`), each household goes up from where it stands and in file (`Behind`), and no game is begun that evening (`NoGame`). `HomeStormTests`, `HomeStormLifeTests` (`core/Tests.Integration.Islands/`); `docs/design/studies/after-the-storm/README.md`.

**What the whole voyage needed** (`core/Islands/Voyage/`, the story played from its first morning to its last lamp; `docs/design/studies/the-whole-voyage.md`;
`dotnet run --project core/Islands -c Release -- voyage <world> <players> [slow]`, `TheWholeVoyageTests`): `YardTold`, who at home says where ships are built (after two jobs, until her keel is
paid); `BoardStands`, where home's board is: at the village, nowhere while it lies in ruin and its people are away (`CrewAsks.still`), at the new home once that stands; the village walks
down from the hill to the beach (`PeopleCarried.GoDown`, `AshoreWay.Down`) and is never put there; and the ship's sails go back aboard from the new home (`RisingDeeds.TakeBack`, `NewHomeInPlay.HandOnASail`): until then her yards are bare.

Ordinary storms over home (#1706, `-storms-at-home`): `HomeStormComes` hands the village the next one, `HomeStormFolk.SailHouse` who sits it out where a crew can sit too, `StormSays` what is asked of
whoever stands by, `StormTakes` what the sea takes off the low sand and where it lies at dawn, `StormAtHomeInPlay` the last two in play. `docs/design/studies/1706-storms-at-home/README.md`.

What a crew brings to the three far towns by hand, with any of `-town peak-hanging`, `-hollow`, `-the-deep` (`FarTowns/`, brief 417): `BroughtInPlay` the one component (the keeper looks five times a second at what lies still in
`BroughtPlaces`, hands it to `BroughtRound`, tells the book whole), `FarStand` a town's own metres in the scene, `BroughtShown` what stands there by the book, `BlueKites` the kites over their reels, `RimPoints` the lamp that points.
Its fires are points in `Land/LidLampsFar.Others`. A flame in the bell burns because `SwumPlace.DryAt` says so. `docs/design/studies/why-one-goes-back/`.

The city in the cave behind `-hollow` (`Hollow/`): `HollowInWorld` the switch, `HollowLaid` what draws and holds it, `HollowKept` its file: `unity/docs/hollow.md`.

**Whoever is saved where nothing will be (`FairPlace`):** a place that is not there when the save is opened (a basket on its way, a beam, the bell) says where they stand instead: `FairPlace.Knows`, asked by the save for everybody ashore;
`Loaded` says a save was opened. **What friends see together goes by `GameClock.Now`** (the host's), never `GameClock.Time` (this game's own since it began): alone they are the same number, so only two machines show the fault.
`ComesAndGoes` says when a far city is made and given back, `ReadWhileNear` reads its file while somebody is near.

- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.Light`, `Boat.Fire`, `Boat.Climate`, `Materials`, `LandPlan`, `Paths`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Look`, `Games`, `Wing`, `Land`, `IslandMaker`, `Boats`,
  `Talk`, `Goals`, `BoatPlan`, `CityKindFaces`, `CityKinds`, `CityLook`, `CityFaces`, `CityScene`, `MadeIslands`, `Kit`, `KitDrawn`, `People`; no package (its `.asmdef`, held to
  `tools/work/modules.txt` by the lint). It names nothing of the game's assembly (0 upward crossings).
- **People ahead (#1647):** a village's worker also packs its crowd (`CrowdPacked`) and near bodies (`VillagerMeshes.Pack`); `VillagePeople.HandOver` hands a piece at a time to the card, 1 ms a frame. Until then its people are the plain figures, or the crowd's; one new near body a frame. A scripted run does it at once.
- **Shaders:** `Shaders/`: `DoorwayDark`, `CityWindows`, `FarLights`, `PersonFade`, `CrowdPerson` (#149, the crowd's baked bodies) (the city's scene draws with them too,
  found by name), and the test grounds' `TestGround`, `TestGroundWater` (`TestGroundSurface.hlsl`). **Tests:** the city's core tests are the island maker's (`core/Tests.Islandmaker/`), `CityBlocksTests`
  among them (the look's Unity tests until #1548); its own, `Tests/` (`Boat.City.Tests`): `CityBoatsTests` (B423). **Scene parts:** `../Editor/`: `CitiesPart`,
  `CityPart`, `TestGroundPart`, `VillagePeoplePart`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref` (the workbench's, `WorkbenchPart`, is the kit's, `../../Kit/Editor/`) (`CityPart` stands the player by the land's
  crew face, `ILandCrew`).
- **The crew's book in play:** `CrewBookInPlay` (`-ship-made` or `-trade`) finds, on a worker, the nearest city whose yard builds ships (`ShipCity`) for `CrewBook.Here`, and
  without `-trade` keeps the book itself: saves it, tells friends. Only that city's slip ever holds her.
- **Put to sea before a place:** `SeaStarts` (plain, a row a place: the Evening Door, an island of spires, of pools, on a stem; its Debug row, its start flag, its berth) and `SailTo`, the one
  component that does it. Another place is another row. `-door-start` with `-evening-door-rock` opens the game 1,500 m west of the Door, the hour `-start-hour` names told there and not at home.
- **The village's gift:** `VillageGiftInPlay` (`VillageGiftSwitch`: `-trade`, `-somebody-knows` and `-home-village-made`): the cloth on the made village's board
  (`ClothOnTheBoard`, `../../Asks/GiftCloth`), the hand that takes it (`Shared.ClothTaken`), and what the talk knows of it (`KnownHere.Cloth`, `WhyUnsaid`).
  Every teller of shores says it first, once a cloth (`Talk/ClothWords`, each people's `cloth` in its `voice.json`).
- **The crew's ship at the cities:** `ShipAtCities` (`-ship-made`): the keepsake of a city she lies still at, and the pieces of her paid for on its yard's
  slip (`../../Boats/CLAUDE.md`, "The ship made as a home").
- **The ship on the slip** (`-ship-on-the-slip`, off): `SlipInPlay` lays the yard in every city that builds ships (the kit's own yard is cleared,
  `KitBuildings.YardCleared`), grows her by the crew's book and the world's clock (`Goals/SlipDays`), shows the coins any player lays on the bench (`CrewAsks.bench`, the trade's deeds), launches her when a hand is raised near her, and
  holds out the wedge (a `WorldSwitch`); `LaunchRing` is the wave in the sea, `SlipWords` what the wright says. Tests: `core/Tests.Integration.Islands/SlipDaysTests`.
- **Prove a change:** the lint, `node tools/make/compile.mjs build`, `node tools/measure/city/visit.mjs <folder> --sail-in
  bone:13`, `node tools/measure/city/city.mjs`.
- **Doc:** `../CLAUDE.md`.

## Whoever is there looks, the host writes (`PlaceWords`, `Faces/PlacesSeen`)

The host decides every big moment, wherever it stands: it knows where all players are, whose hand is up, where every boat and loose thing lies and the hour anywhere. What it lacks
kilometres off is only what the place is like, so the machine a city or shore stands on tells that (`Shared.TellPlace`: under a key with the seed, at once when new, once a second at most,
again every 10 s) and the host keeps it (`Shared.Places`).

- **`QuayTold`:** where a singer sits and by which gangway. `SingersShown` (the host's) picks the quay with somebody there (`Which`) and sees by it (`Seen`). Dusk is the quay's own, not home's.
- **`SlipTold`:** how the ship lies on the slip, and from it her launch, her rest and the bench. `SlipInPlay.FromAfar` is the host's when the city is not laid there. Whoever runs her (`NetDomains`) carries her down and
  makes her fast. Her story is written by the machine that runs her: `BoatSharing.Deed` (the wedge, the last night) goes to it.
- **`LandingTold`:** the shore under the ship and everybody's place on it, for `AboardInPlay`.
- **A new moment at a place:** tell the place, never a verdict; let the host decide with the same code as when it is there. `core/Tests.Integration.Islands/WhoeverIsThereTests` plays all three with two machines.

## A shore told of (`-somebody-knows`, on since D66; `../../Crossing/`)

- `KnownHere` hands the shore; `ShowsTheWay` turns the teller so that the arm of the move lies along the way and sets their eyes on the horizon; `LiveVillage.Telling` does
  it for an island's people (`HomesPeople`, `NearPeople`; `OneSpeaks` hums and writes the line), `TalkShown` for home's. One who sits points only within 45 degrees.
- `CityTells`: a great city's people say it in words alone, once a visit and to a raised hand; its crowd has no bodies to point with yet.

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
- **Thrown to the dog** (`VillageBeastsFetch`): from half past one he is old: only what lies within 14 m, late, at a walk, and not again until he has lain three quarters of a minute (his tail says he saw it). His errand may outlast his stay: it ends where his day has him by then (`TakesUpHisDay`).
- **The signs:** hens under a house (`RainSoon`), goats down by day (`WindSoon`), the dog at the dock's end (`SailsWatched`). They must stay true: nothing else
  may put a hen under a house or a goat down by day (`VillageBeastsTests`).
- **Sent:** what he is to fetch (`Fetching`: the thing, where it lies, who threw it from where; told again by the host every 5 s with the moment it began while he is under way, `FetchNow`), a hand's taking and letting go, and how often somebody has visited the dog (`ISharedWorld.AnimalHand` with `BeastsDrawn.Place`, heard by `Shared.AnimalSaid`).
  Visits are kept a player and a world (`GameFolder`, `dog.visits.<seed>`).
- **In every world** (#1784; `docs/research/every-world-starts/`): the village was drawn on world 1's shore. A place on the dock is `HomePosts.AlongTheDock`, a person's is `HomePosts.At(plan, post)` (up the beach
  when it is under water), a building in the sea is moved (`HomeVillage.Ashore`), and what goes with it asks `HomePosts.MovedBy`: never `site.At(u, v)` alone near the shore. Any animal may be null: what cannot be made is left out alone
  (`World/MadeApart`), said once as `LEFT OUT in world ...`. A house that moves
  (`HomeGoodGround`) moves onto nobody's place: the places are `../../IslandMaker/City/HomeVillage/HomeLived`, held to `HomePosts` by `HomeLivedTests`, so a new post is a row in both. The old couple's bench is
  `HomeLived.Bench(plan)`, never `OldBench` itself. Nobody walks over a terrace's stone face but by its steps (`HomeTerraces`, asked by `HomeVillageAlive.Laid`); on the made islands `HomesWalks` does the same for a raised yard's bank. The animals' two grids are of one ground (`YardGround.OfOneGround`), so the island is asked once a square: what a day costs is `DayCostTests`. In a city `TownGround.stands` says where somebody may stand, and feet are at `CityUnderfoot.Feet`: `CityFolkOverADayTests` (brief 589). A whole day of 300 worlds, counted by kind:
  `VillageOverADayTests` (`WORLDS=1-50`, `PRINTS=<file>` a fingerprint a world, to see which a change touches). Prove with `dotnet test core/Tests.Integration.Starts` (20 worlds; the long tests 200, `WORLDS=1-50` picks).
- **Drawn:** `BeastsDrawn`, one mesh a place on `LowWork`, `Look/AshoreShapesYard` and the wild animals' shader; the scene part must be laid again once for `VillagePeople.beastLook`.
- **Seen without Unity:** the kit bench's `--beasts`; `docs/design/studies/99-village-animals/`.
- **Heard:** `Crossed` says who is heard and when, `BeastSounds.Heard` how loud and how far, `Sound/BeastTakes` in which recording. Nothing is read before somebody is near, nor asked for beyond its reach. The cat mews once, at a fish.
- **The hens out in the dark (`-first-evening`, off; `docs/work/reviews/first-evening-for-two/`):** `HensOut` the plain rule (a hen stands in a lamp held still, goes from whoever comes near in the dark, from before her or running, and minds a
  lamp in the arms), `HensOutSaid` what is told and saved, `VillageBeastsEvening` them among the others (their pole, their owner, how they look and sound), `HensInPlay` the thin half (who carries what light, the telling), `HensKept` the save's.
  While it lasts the boatwrights' three hens are the rule's: their day and `Told` do not have them. Where they may land is `big.Free`: a place under a house can be reached by a hen and by nobody else.
- **Prove a change:** `core/Tests.Integration.Islands/VillageBeastsTests`, `HensOutTests`, `FarmBeastsTests`, `core/Tests.Sound/BeastVoicesTests`; `first-hour <world> hens` (`core/Experiments/FirstHour`) plays seven kinds of crew.
- **The last boat (`-last-boat`, off; `LastBoat/`, `docs/work/reviews/the-last-boat/`):** `LastBoat` the plain rule (what lamps he sees, the line, the reef), `LastBoatWater` the good way in, the reef and what hides a lamp (`BoatPalm`), `EveningWatch` whose evening it is, `LastBoatSaid` what is told and
  saved, `LastBoatSigns` and `LastBoatVoice` his light, paddle and calls, `LastBoatHome` home that evening (Neth away, or at the fire as ever while the evening is another's: `NotTonight`; Zer's lamp and lantern, the walk home, his seat in the canoe), `LastBoatInPlay` the thin half, which also steps the night that waits
  (`Sky/NightWaits`), the hens' too. Prove it: `core/Tests.Integration.Islands/LastBoatTests`, `core/Tests.Islandmaker/NightWaitsTests`, `DaysAfterTests` beside the first; `first-hour <world> boat`, `boats`, `slow`, `boat-seen`, `ways`, `after`; after changing the rule `node tools/last-boat-page/make.mjs`, whose test holds the page to it.

## The crew's wall (`-our-shelf`, off; `docs/work/reviews/the-shelf-at-home/` and `-second/`; compiled, never seen in Unity)

- **Plain:** `Land/WallRests` (where a thing goes and rests, in the wall's own frame), `Land/ShelfBook` (what is told and saved), `Land/ShelfReach` (a hand to the peg and back, second by second), `ShelfAtHome` (where it stands, `LightByDay`, its recipe in steps, its
  solids), `ShelfVisits` (who stops, and the errands, laid into the day over any village's `ShelfWays`), `ShelfRules` (what the keeper decides), `ShelfWords`, `Talk/ShelfTalk`, `ShelfThings` (all of it as one mesh a look), `ShelfWear` (the ground before it).
  Through the great storm and the move: `ShelfStorm` (the wreck, where each thing falls), `ShelfAfterTheStorm`, `ShelfKeeps` (the mats, the new home's wall and its steps). **Thin:** `OurShelfInPlay`, `OurShelfMoves`, `OurShelfShown`, `ShelfFindsInPlay` (stones, the hat,
  `FarFinds`), `Land/LooseThingsOnTheWall`, `Land/Raising/WornMore`. They meet in `Land/ShelfKept`.
- **A thing on it is an ordinary loose thing:** `LooseState.Stood` with `WallRests.Slot`; `Loose.OnTheWall` is where it rests (for each of the three slots below), also while somebody of home has it in the hand, so ask `LooseThings.RestsAt`, never its transform. Two more slots of the same kind say all the rest, so
  that a save and a friend need nothing new: `WallRests.Lies` (as the storm laid it) and `WallRests.Saved` (home's people keep it, and hang it as soon as there is a wall).
- **What stands is worked out, never told:** the wreck from `StormOverHome` and the clock, the new wall from the deeds (`ShelfKeeps.StepOf`). `OurShelfInPlay.Now` is the one wall there is now, or none.
- **The day is laid again when the wall's `Stamp` changes** (an errand, the first thing there, the storm): what is laid must begin later than the moment that changed it, or somebody jumps. Errands of a day stay in the list till the day is over, for the same reason.
- **A hand of home's people:** `VillagePeople.NowOf` asks `ShelfKept.Now.asks` (through `ShelfVisits.Reaches`); `LiveNow.reaches` and `reached` are laid by `People/PersonReach`. Any other rule may use the two.
- **A new `LooseKind`** needs its size and way in `WallRests` (`WallRestsTests` fails without), a name in `ShelfWords`, and its parts in `ShelfThings` if it is to be drawn with the others. A thing of a far shore: a row in `LandPlan/FarFinds`, a shape in `FarFindPieces`, and
  for a great city its name in `CityKind.lying`.
- **Somebody of home back from a voyage:** `ShelfKept.Now.cameHome?.Invoke(<HomeCast index>, <the shore's place in the world>)` and they hang up one thing from there themselves. Nobody calls it yet (`-somebody-comes` is on its own branch).
- **Prove a change:** `core/Tests.Land/WallRestsTests`, `core/Tests.Integration.Islands/ShelfAtHomeTests` and `ShelfInTheStormTests`, `core/Tests.Islandmaker/ShelfTalkTests`; `our-shelf where|map|day|new|words` (`core/Experiments/OurShelf`); pictures: `BENCH_WALL` on the kit bench.

## The village talks (#1567, `-talk` with `-people`; on since D66, not compiled by Unity yet)

- **Who decides:** the host, five times a second (`VillageTalk`): `Talk/TalkRound` picks whom a raised hand is meant for and what is said, and
  gives `TalkSent`s: who, to whom, what kind, what about, read or not, when. Only those are sent (`Shared.Send.Talk`, `Net/TalkPacked`).
- **What each machine shows** from them: `TalkShown` (who stands and turns, `People/LivePause`; what body and face do; the mouth by the murmur's
  beats; the words for this player alone), `WordsLaid`, `WordsRoom` and `WordsShown` (below), `TalkHum` (the line as notes and
  the person's mouth, to `Faces/Hums`, heard by `Sound/HumsHeard`).
- **One talk for both villages (#1724):** `VillageTalking` is the plain half (the round, what is shown, the open talks; tests run it), `VillageTalk` the Unity half, one of each for a `LiveVillage` that has
  a `Folk`. What is told says which village (`LiveVillage.Number`, four bits of `TalkPacked`), and `VillageHands` is one a village. The book is one for the crew; what a village has *seen* of them
  (gone two days, no mast, a storm) is written under its own name (`CrewWatched.At`). A third village: a `Folk`, a number and a voice, and no new class.
- **The near village's people** are the talk's by `TalkTowns.Near`; they live `NearDays`, handed to the talk by `Folk.lived`, a reason a place from `docs/design/cities/near/voice.json` (`days.work`).
  Their island is raised only round this machine's eye, so when a friend is there and the host is not, the host makes the people alone (`NearIsleInWorld.Unseen`).
- **A raft leaves with the two gleaners:** `KeepsTheClock`: they are never held back by a talk, and answer over the shoulder. Nor by a shower: whoever is over the water stays there, and is by the raft when it leaves (`VillageLaying.OverTheWater`).
- **Who raises the first hand:** the nearest grown one with free hands within 6 m of a crew that has never talked (`TalkRound.MeetsFirst`, by the host; `Talker.hails`): their hand goes up, they say
  their own `first-wood` or `first-resin` line (`CrewLacks`, from the canoe yard; a greeting when nothing is lacking) and wait 6 s for a hand in answer. Once in a save: a grown one talked to is in
  the `SpokenBook`. A crew that raises its hand first hears the same line after the greeting. It wants `-talk` as well as `-people`.
- **The first hour (`-first-hour`, off; `Talk/FirstHour`, `docs/work/reviews/first-hour/`):** two stand at the dock as the first raft comes in (`HomeFirstLanding`), the first line is `first-mast` and not the canoe's,
  home tells first of the village over the water (`KnownIsles.villageFirst`), and `first-sea` and `first-night` say, once a game each, that time goes by for who sits or lies down (`TalkRound.saysHowTimePasses`).
- **Put down or not:** `TalkShown.KeepsAt`: a pot, fish on the fire, the loom and anything done sitting go on; the rest waits.
- **Gotchas:** a leave-taking is still being said when the talk has ended, so ask `Speaking`, not `Talks`. A walker's own time is held, never their place.
- **Left open:** asks and tokens (`Talker.ask`, `Hearer.tookToken`; their half in play is #1560), news of other places (`Talker.news`), thanks (said only for an ask done).
- **Prove a change:** `core/Tests.Islandmaker/TalkRoundTests`, `core/Tests.Integration.Islands/HomeVillageTalksTests`, `NearVillageTalksTests`, `core/Tests.People/LivePauseTests`,
  `core/Tests.Sound/HumMadeTests`; `dotnet run --project core/SoundRender -c Release -- murmurs <folder>` for the ear.

## The old song kept by people (behind `-song-in-pieces`, in `-all-new`)

The Debug page: "The old song: line N of 4 comes home", the next line not known yet, its singer living at home at once.
`docs/design/studies/song-kept-by-people.md` says what it is and shows it. `SongInPlay` finds the five cities on a worker, looks at the
crew, lets `SongKeeping` (Goals) decide on the deciding machine and tells the rest. `VillageSings` and `FireSung` are the home
village's people at the fire; `SingersShown` and `SingersAlive` the singers on a quay, by the gangway, aboard and at home;
`SongQuays` where on a quay they sit; `HomeGuests` where each lives and works at home; `GuestThings` and `GuestThingsShown` what
they brought; `SongWay` their words of the way. With the switch off none of it is made. Tests: `FireSungTests`,
`HomeGuestsTests`, `SingersAliveTests` (`core/Tests.Integration.Islands`). A picture without Unity: `BENCH_SONG`
(`tools/kit-bench/README.md`).

## Everybody aboard (behind `-everybody-aboard`, off; with `-people` and the made village)

The village's twenty-four carried to the new home in the ship (#1627, #1631). `docs/design/studies/everybody-aboard/README.md` says what
it is, shows it and says what is not proved.

- **The plan:** `CarryPlan` (who sits where by day, by night and below, in her frame; what each saves; what it weighs), `DeckWays`
  (the ways between, by the player's own walking, round `Lumber`), `AshoreWay` (the beach, the pier, where a ship can land them).
  Move something that lies on her decks in `Boats/ShipMade*.cs` and `CarryPlanTests` says who now sits in it.
- **What is told:** `PeopleCarried`, one text, saved (`SaveGame.carried`, `Faces/KeptText`) and sent (`Shared.Send.AboardText`). One machine decides
  (`AboardInPlay`: raised hands, the gangway, `DeckFelt` for the sea, the land about her); every machine makes the same people of it
  (`AboardAlive`, `CrossingSong`, `CrossingFaces`, the rope `ShoreLine`), and `AboardShown` draws them with `VillagePeople`'s own bodies.
- **A gate** is the moment somebody is at the gangway's foot (or over her side), given when their household is asked, two never the same: change a pace and the
  gates stay apart, but `UpTheGangway` must not be so long that `GangwayApart` puts two on one plank step.
- **How they lean:** `DeckSway`, each machine's own from the ship's turning; only how each body tips differs between machines, never where they are.
- **While it is begun** the village at home is not drawn (`VillagePeople.Elsewhere`).
- **Acts** of the crossing are `People/ActsAboard`, `HandsAboard`, kept out of `PersonActs.All` so a village bakes none of them; this one bakes only `AboardCost.Acts()`.
- **The old song's singers** who live with the village are 24 and up (`CarryPlan.Guest`, `PeopleCarried.Of`): they do what the lore keeper's household does, a few steps after her; `SingersShown` draws them.
- **Tests:** `CarryPlanTests`, `CarryingTests`, `WholeWayTests` (beach to first morning, five worlds, by `core/Islands/WholeWay.cs`), `ShipWithEverybodyTests` (its sailing long), `core/Tests.Integration.Islands`. **Pictures and films without
  Unity:** a ship's key with the word `aboard` and a moment (`tools/kit-bench/Meshes/AboardScene.cs`); `node docs/design/studies/everybody-aboard/film.mjs <folder> [name]`.

## The fire in its pot (#1744, behind `-fire-in-a-pot` with `-everybody-aboard`, off; compiled, never seen in Unity)

- **The rules:** `Land/EmberPot` (what embers do), `Land/TwoSticks`, `Fire/FirstFire` (a fire that takes its time), `PotAboard` (whose hands; `PotTold` is what is told of it and the words). It lives in
  `PeopleCarried.pot`, null without the switch, and goes with its text (`;pot:`), so the save and a friend have it. `fire` is -1 while a player has it: ask `PeopleCarried.Bears`, never `fire ==`.
- **In play:** `PotInPlay` sees the crew (both arms held out are the hands round it; how near the eyes and how still, on her deck), draws the pot, its light and the words. Seconds of the embers are the player's
  own (`PotSeen.seconds`), not the hurried world's.
- **The first fire:** `RisingDeeds.fireAt` and `fireBy` (embers, sticks, or awaited while a player carries it up the beach), set once by `PotAboard.Kindles`; `VillageRising.Fire` is how far it is. No roof waits for it (`FirePlannedAt`).
- **Prove a change:** `core/Tests.Land/EmberPotTests`, `core/Tests.Integration.Islands/PotAboardTests`; `dotnet run --project core/Experiments/E1744 -c Release` (crews of 1, 2 and 4); seen by the ship key's word
  `pot` and by `BENCH_POT=1` with `new-village:landing:...` on the kit bench. `docs/design/studies/fire-in-a-pot/README.md`.

## The new home rising (behind `-new-home` with `-evening-door-rock`, off; #1631)

- **What is kept:** `RisingDeeds` alone (who landed when, the timber brought), one line of text, by the deciding machine (`NewHomeInPlay`): told by
  `Shared.Send.NewHomeText`, saved as `newHome`. All else each machine works out from it and the clock (`VillageRising`).
- **Who lands the people:** the crossing, once, in the step in which the last who came is on the sand (`PeopleCarried.HandsOver`, `AboardInPlay`: `NewHomeKept.Land(second, households)`);
  or the Debug page's rows or `-new-home-day 14` (`-new-home-bare`: no timber). They are `CarriedAt.Home` from then on: the ship and the old home have them no more.
- **From the sand to the camp:** `Landfall`, legs from the second they were handed over, begun where the crossing stood them (`CameAshore`, from the crossing's own text). Two who draw
  them: `AboardShown` until `NewHomePeople.Shows` them, for `CoversFor` at the most, then only the new home. Change a moment of theirs and `VillageRising`'s settings (`fireHours`,
  `shipSailHours`, `stackHours`) must agree: a sail is up, a stack lies and the fire burns by those, never by who has arrived.
- **Her sails:** `VillageRising.fromHer`, `TakenAt`, `YardBare`; `ShipLook.bareYards` hides a furled sail while she lies inside the Evening Door.
- **What stands:** `NewHomeStands` (a list, a key a thing), a home at its step `RisingHome`, solids `NewHomeSolids`, made on a worker `NewHomeMade`, drawn
  `NewHomeShown`; on the island's drawn ground with no earth moved: `MadeIslands/NewHomeLaid`.
- **Who lives there:** `NewHomeAlive` (a day from the deeds and the clock), `NewHomePeople`. `NewHomeKept.Where` is where the village is now, for what follows home.
- **What comes after the last roof** (206): `IslandMaker/City/NewVillage/NewHomeLife` (which, when, where, by whom, how old; `Of(rising)`), its recipes `NewLifeThings`,
  the plants, the trails and the roofs' years beside it; the ground's `NewHomeLaid.Worn`. A new thing is a row in `NewHomeLife.All`, a place in `Lay`, a recipe, and rows in `NewHomePosts`.
- **How they walk:** `NewHomeFeet` (a grid, round what stands or will, rather on the ways), then `NewHomeApart` bends or delays a walk where two would touch. Add a post
  too near another and `NobodyIsInAnybodyOverAWholeDay` says whose.
- **The evening:** `NewHomeEvening` says when each lamp burns, `NewHomePosts.Lighter` who stands there; `HomeVillageLamps.Hang(..., burns)` shows it; the bell is rung with the last.
- **They talk** with `-talk` once every household has come (`TalkTowns.NewHome`, `LiveVillage.Tells`): the lines tagged `ashore`, `roof`, `roofs`, `quiet`.
- **Prove a change:** `core/Tests.Integration.Islands/NewHomeRisesTests`, `NewHomeLivesTests`; seen by `new-village:door:<day>@<hour>` on the kit bench; `docs/design/studies/new-home-rises/`, `new-home-lives/`.

## Words that stand out and are never hidden (D50, 2026-12-23; compiled, never seen in Unity)

- **The sums, plain:** `WordsLaid` (a capital 2.6 to 5 in a hundred of the picture's height, rows, when a word comes, how long a line stays, how dark the glow
  must be), `WordsRoom` (where a line stands: on no face, no other line, inside the picture, kept for the whole line), `WordsCloth` (ten peoples' weaves,
  the unrolling, the wind), `SpecialMoments` (the one place that says which moments are on a cloth: once in ten minutes, never two at once).
- **Drawn over the finished picture:** `WordsShown` lays meshes in the eye's space into `Sky/OverPicture`, a pass after the post-processing that is put in only
  while something is said; it first makes two small pictures of the brightest that is behind, from which `Shaders/WordsInAir.shader` takes the glow.
- **Faces:** whoever draws people that talk says where their faces are (`Faces/FacesNear`); `VillagePeople` does. Friends' come from `Crews.Shared`.
- **Letters:** `Assets/Resources/Lettering/<a voice's id>.ttf`, made by `tools/words/letters.py`; `CREDITS.md` and each licence beside them.
- **The player's settings:** `Settings.WordsSize`, `WordsGlow`, `WordsUnder` (drawn by the menu's `WordsUnderShown`).
- **An arm's length:** `People/SolidFolk` bends the player's step (75 cm from a face with room, 46 from middle to middle with none, through at the last);
  `Scene/FolkSolid` tells it a kept town's people; `VillagerShown` leaves out a head the eye is in. The kept towns' people cannot step back: 16 at most are one mesh (`TownFolkMade.Parted`).
- **Prove a change:** `WordsInAirTests`, `WalkedUpToTests` (`core/Tests.Integration.Islands`), `SolidFolkTests` (`core/Tests.World`).

## Hands held out (#1567)

`VillageHands`, one a village (`Home`, `Near`), is where the talk and the trade meet: the trade fills `Asked`, the talk fills `Folk`, `Stands` and, each frame, the palms held out (`Out`, from the
whole bodies only). `TalkShown.Offers` holds a hand out while its owner asks or pays (`PersonActs` "holding it out"), whatever they were at.

## The chair in the hollow's Light (`-the-chair` beside `-hollow`, off; brief 373)

`Hollow/ChairInPlay` is the thin component: it hands `ChairKeeping` (`../../LandPlan/Hollow/`: whose arm, who carries, the next day) where the crew stands and what hands do, and shows what `ChairFolk` makes of it (`ChairBody` the old one's bones, `ChairShapes` the
chair, the line and the last seat). The host decides and tells a line of numbers (`Shared.Send.ChairText`), a friend asks (`ChairHand`). `Land/CarriedElse` tells the sailor both hands are full. People: `Resources/HollowFolk`, by `tools/make/hollow-folk.py`.
**Gotchas:** a field added to `HollowChair` goes into `ChairKeeping.Text` and `Read`; a change to `HollowChair` is turned for the page again (`tools/hollow-page/make.mjs --chair`). Tests, pictures and the builder's page: `docs/design/studies/373-the-chair-in-the-game/`.

## The people of a kept town speak (`-talk`, on, with the town's own switch; brief 415; never seen in Unity)

- **What a town's talk is:** a `TownTold` (`Peak/PeakTold.cs`): its people by the number they stand under in the kept file, their lines' cast (`PeopleLines`, from `docs/design/cities/<id>/says/`), places, streets, edges, day. `TownTalkInPlay.Told(key)` finds it; a town with none stands silent and costs nothing.
- **Their lines:** each person's own come with their city's `says.txt` (`PeopleLines.AlsoTheirCitys`); a line of the city's is said by whoever comes to it first, by nobody else that evening. A new person's lines: the compendium, then `node tools/work/voices.mjs` and `node tools/words/cities-speak.mjs` (the reading page).
- **Hours** (`TownDay`): parts of the day, each choosing who is out and from which of the file's three places; the kept file need not be made again.
- **A hand first** (`TownTalking.Hands`): whoever keeps an edge holds a hand out to a stranger within 4.6 m; the greeting comes at 1.9 m or for a raised hand; once a day at each edge.
- **Drawn:** `TownFolkShown.Turns` lifts one person out of the hour's one still mesh, turns them, gives them the pose with a hand out, and lays them back. A walker stands still while spoken with.
- **Floors:** a town that hangs has people over each other's heads: `TalkSettings.Apart` puts anybody more than 2.6 m up or down out of reach. Give `high` to every `Hearer` and `TalkStand` of such a town.
- **The mountain's weather** (`PeakTold.OverTheClouds`): rain and fog at sea are fair up there. So its lines for rain and fog are not said until something tells the talk that cloud is in the street.

- **The city in the cave** (`Hollow/HollowTold.cs`): the named twenty-four are whoever stands nearest their place in the kept file; everybody else gets a number and the city's lines. A `stranger:` line of `says.txt` is what is asked at an edge.
- **Under the sea nobody speaks** (`Deep/DeepHands.cs`): a raised hand is answered in signs, an act and a feeling. A new act must be in `Says` of `tools/deep-page/folk.mjs` and the people's file made again; one the file lacks is not done, and nothing breaks.

## Hold the rope in the city above the clouds (`-hold-the-rope` beside `-town peak-hanging`, off; brief 389)

`Games/RopeRound` (the rope, her, the fall) and `Games/RopeKeeping` (who of the crew holds, who is out, the next days) decide; `Peak/RopeInPlay` is the one component. Shown by plain sums: `RopeFolk` (her, three children, on `RopeBody`), `RopeLines` (every rope as
points, drawn a line renderer each like a boat's sheets), `RopeShapes` (the loose gutter, the nets, the kite), `Games/RopeFelt` (one's hands, eyes and sounds). The host tells numbers (`Shared.Send.RopeSaid`), a friend their hands (`RopeHand`). `DeedFolk` draws the few people of a deed, this
one's and the chair's. `Land/CarriedElse` holds the hands, pulls the feet and puts one where no ground is (`Play/SailorOnARope`). People: `Resources/PeakFolk`, by `tools/make/peak-folk.py`.
**Gotchas:** a field added to `RopeRound` goes into `Told` and `Hears`; a change to it is turned for the page (`node tools/walk-code/make.mjs`). Metres are counted from the kerb (`RopeGround.Edge`), the drop is toward -z. Tests, pictures and the builder's page: `docs/design/studies/389-hold-the-rope-in-the-game/`.

## The city under the sea (`-the-deep`, brief 361)

`Deep/`: laid in open water, off by default, on nobody's map. **How to open it, what to look for, what it costs and what is missing:** `docs/design/studies/city-from-ground/quarters/deep/in-the-game.md`.

- **Kept:** `DeepKept` (`Towns/the-deep.town`, written by the core's `deep-keep`) and `DeepFolkKept` (`the-deep.folk`, by `tools/deep-page/folk.mjs`), both made by `node tools/make/deep.mjs file`; opened on workers (`DeepOpened`).
- **Laid:** `DeepInWorld` is the way in, 3 ms a frame: `DeepShown` (rock, houses, cloths), `DeepGrown` (small things, many a draw), `DeepMet` (colliders near), `DeepWaterShown` (what the shaders are told, the veil), `DeepFolkShown` (people).
- **What is drawn from where, and how fine:** `DeepPicked` alone, with the table of sight; the bench and `deep-cost` ask it too.
- **It lies turned half about** (`DeepTurned`), so that its wall looks to the noon sun: go through `Own` and `World`, never add the corner.
- **People:** `DeepFolk` (who is where, plain), `DeepFolkTold` and `DeepHeld` (what the shader is told, what hands hold), `DeepFishes`. Change who they are in the page's `lives.js`.
- **Shaders** `Shaders/Deep*`: everything is lit and seen by `DeepLit.hlsl`. `DeepNumbers.hlsl` and `DeepSkin.hlsl` are written by tools: change `DeepWater.cs` or the page's text.
- **The bell:** one for the crew: `DeepRide` (plain, `LandPlan/Deep`) says where it hangs and what a pull on its cord does; `DeepSwum` steps it and carries the body; `DeepBellShared` has the host decide and tells it; `the-bell-in-the-game.md` beside the study says what is missing.
- **The sun:** `DeepSunReach` (plain, `LandPlan/Deep`) says how deep it reaches, `DeepSunShown` hands it over; rock and houses throw no shade in the game's own shadow picture.
- **See a change** in seconds, no Unity: `node tools/deep-bench/bench.mjs` (its README). **Prove it:** `DeepStandsTests`, `DeepFolkTests` (`core/Tests.Islandmaker`), `DeepBreathTests` (`core/Tests.Landplan`).

### The third note (`-the-third-note` beside `-the-deep`, off; brief 390)

`Deep/ThirdInPlay` is the thin component: one's closed empty hand hums (`ThirdHum`), `ThirdKeeping` (`../../LandPlan/Deep/`) says who is answered, `ThirdSung` what each throat hums by the world's clock, `ThirdFolk` who is seen. The host decides and tells a line of numbers (`Shared.Send.ThirdText`); each says how high they hum (`ThirdHummed`).
**Gotchas:** a turn of one of the three is said `Ahead` of its moment, or a friend hears the chord late; a field added to `ThirdKeeping` goes into `Text` and `Read`; a new move goes into `tools/third-note/page/acts.js` and `folk.mjs`, and the people's file is made again. Builder's page and pictures: `docs/design/studies/390-the-third-note-in-the-game/`.

## The way up to the city above the clouds (`-the-way-up` with `-town peak-hanging`, off; compiled, never seen in Unity)

- **`Peak/WayUpInPlay`** lays the harbour, the two landings and the stair's squares as kept towns of their own (`PeakStops`, `Towns/peak-*.town`) when one comes near, hands the sky the rain and the grey by the eye's height
  (`WayUpAir`), and says to `TownInWorld` where one begins (`Begins`) and that one is not fallen from the town's edge (`Bears`). Of several laid towns the nearest shows its lamps (`TownLaid.Shows`).
- **`Peak/BasketsInPlay`** is Unity's half of `BasketRides`: the hands, the solids, the ropes, the sounds, and the telling (`ISharedWorld.BasketSaid`, `BasketHand`). It steps before the sailor (-60). A friend in a basket is drawn in this
  machine's basket: `Shared.Rides`, asked by `NetSailor`.
- **The mountain is cut for them:** `PeakSeats.Made` is the ground with the shelves and the stair in it, `PeakMountain.Height` the isle's, sunk under every place that has a finer one.
- **Out of the cloud is one moment** (`WayUpAir`: `Opens`, `Light`, `Wind`, `Ghost`): sun, far sight and the wind's sound at `OutAt`, together; it drives `Sky.overTheClouds` and `Sounds.Stillness`, and `Peak/CloudGhostShown` draws one's shadow on the cloud (`CloudGhost`).
- **The lamps burn by the grey** (`WayUpAir.Lamps`, asked by `TownInWorld.Light` through `WayUpInPlay.Burns`), and `Peak/LampsInTheGrey` hangs a soft round about each.
- **`Peak/WayUpHeard`**: the brake hand and the answer, the harbour's bell from below, the goat.
- **The rock beside the stair** (`PeakStairRock`) stands before the ground: after a change to `PeakStair.Cut`, `PeakStairMetTests` says whether the ground has swallowed it.
- **Prove a change:** `BasketRideTests`, `PeakPitchesTests`, `PeakStopsTests`, `PeakStairMetTests`, `WayUpAirTests`. The page: `docs/design/studies/411-the-way-up-in-the-game/README.md`.

## The wings of sailcloth (brief 412, `-town peak-hanging`)

`WingsInPlay` (on the town's object when its place has `MadePlace.wings`): the hands at the rack, the leap, the ground, rock, trees, sea and sky asked for the flight, who has which wing (the keeper's word, told as
text through `Wing/WingHeld`), the nets. `WingsDrawn` draws both wings by how each lies, one's own, a friend's (`IShared.Wing`) and the rack, from `WingMade`. `WingWhite` is the white of the
cloud (`Resources/Wing white.mat`): off outside a cloud; while it hides everything `Sky.eyeInTheWhite` stops the clouds' march.

- **The rules are plain** (`World/`): `ClothWing` and `WingAir` the flight and its air, `WingFlight` one person's way down, `WingDay` the game's day as that air, `WingCarry` the hands, `WingKeeping` who has which, `WingSeen` bar,
  ribbon and drops. The body under it is `Play/SailorWing.cs`.
- **Prove a change:** `core/Tests.World/Wing*Tests`, `ClothWingTests`, `core/Tests.Integration.Islands/PlaceWingsTests`; `wing-reach` (`core/Islands`) says how far one gets; the bench draws one at any eye
  (`BENCH_WING=x,y,z,heading,bank,nose,runs,wet`, scene `peak-whole`). What is to be looked at in Unity: `docs/design/studies/334-a-wing-of-sailcloth/in-the-game/README.md`.

## A far city comes and goes

The three far cities (`TownInWorld` with `TownUpon`, `HollowInWorld` with `WaysInWorld`, `DeepInWorld`) are read on the
workers and laid once somebody is within 3 km, and given back once everybody has been past 4.5 km for 20 s
(`City/Game/ComesAndGoes.cs`; whom it is for: `CityNear`, one's own eye, and on the keeper's machine every friend). So:

- What a city makes hangs under its own transform or is given back in `GivesBack`; `node tools/check/given-back.mjs`
  lists whatever has no line that gives it back, and its test holds the three to none.
- What the rules must remember while nobody is there is kept as the text the host tells (`chairTold`, `ropeKept`, `thirdTold`).
- A hull on the black river waits where she lies while the river is not laid (`CavesHere.Await`, `BoatAfloat.Waits`), on whichever machine runs her, and a load lays her where she lay.
- The way up's towns are read whole within 3 km and kept light (`TownKept.WithoutItsShapes`) once the town is let go (`City/Game/ReadWhileNear.cs`).
- A thing at rest there stays where it lies; whatever asks for the city must bear that it is not laid (`Laid`).
- The log says `HOLLOW let go`, `HOLLOW WAYS let go`, `DEEP let go`, `TOWN let go`, `WAY UP let go`; of the raft, `BOAT ... lies still` and `floats again`.

Who wades too deep in the city in the cave is set back by `Hollow/HollowFooting.cs`, on the last of `HollowPlan.Ways` they stood on. Crowds of clumsy visitors walk the three cities without Unity (`core/Islands/Visitors/`, `VisitorsTests`; `docs/design/studies/a-thousand-visitors/`): run the test after changing what a body meets there.

## Somebody along on the raft (behind `-somebody-comes`, off; compiled, never seen in Unity)

- **The rule** is plain and in `../../Talk/`: `PassengerVoyage` (with `PassengerSpeaks`, `PassengerAsks`, `PassengerInWater`, `PassengerPasses` and `PassengerAshore`, parts of it) from what is seen (`PassengerSeen`) to what is told (`PassengerTold`); `PassengerWords` every line, by name, so an old save still knows it; `PassengerSeats` the free place on her logs; `SeaSight` what may be
  pointed at, filled by `../../Crossing/SightsFromTheRaft`. Who asks, who waits: `PassengersKept` (own, kin, waits, by the two villages' numbers).
- **In play:** `PassengerInPlay` looks five times a second on the deciding machine, tells (`Shared.Send.AlongText`, without the lines already spoken), gives their weight to the raft (`Boat.Passengers`) and works `Boat.steer` as the peg does while the child has the rudder alone, on the machine that moves her.
  `PassengerShown` draws them (`PassengerAlive`) on every machine; whoever is away is drawn and spoken to in neither village (`PassengersKept.Away`).
- **Which boat** (`PassengerBoats`): the crew's raft, a friend's own or the ship, whichever lies at the shore with somebody of the crew nearest her; not the crew's canoe. The boat's name is told and saved.
- **On the ship** they sit on the main deck (`PassengerSeats.OnTheShip`), walk to her rail when it is calm (`AtTheRail`, `told.atTheRail`), come by the gangway or up her side (`PassengerWays`), and neither fall in nor take the wheel. Their ways over her deck are `DeckWays`', handed in by `PassengerDecks` as the game
  loads: a test or a tool calls `PassengerDecks.Fill` first, or they walk straight through her masts. She lies over for hours and hardly moves, so there they hold on and are sick by how she rolls about that (`PassengerVoyage.FeelsTheShip`, `PassengerSeen.leans`); her numbers by `three-hours tilt-ship`.
- **The village's own canoe** (`../../Talk/PassengerCanoe` its seconds, `PassengerByCanoe` the rule, `CanoeFinds` the way, `PassengerInCanoe` the bodies): out to a ship too far off to swim to (she draws too much to lie nearer than 100 m off the near village) and in from her; and home over the water next morning when the crew has come by a boat that takes nobody (`TooSmallAt`), said once.
  One canoe a shore at a time, told with the rest; all three are worked out from when it set out and when it turned. It is one that lies on that beach (`BoatsAshoreShown` lays it by `PassengersKept.rides`), paddled by somebody grown of its own house, drawn by their own village (`PassengersKept.paddles`).
- **A crew that casts off after dark** is called to from the shore (`PassengerAsks.CallsAcross`); what is called can be read from 130 m (`PassengerShown.CalledTo`).
- **Home's weaver** wants to see a shore home has told of (`SightsFromTheRaft.HeardOf` through `SeaSights.told`): every want with its three lines is a row in `../../Talk/PassengerWants`. What a glad fetch brings home goes from hand to hand (`PassengerMeets.Handed`) and from the day after lies by the loom (`FetchedThings`, `FetchedShown`), but for what a wall of the crew's own has taken:
  whoever keeps such a wall answers `PassengersKept.Now.wall` (want, day).
- **Whoever asked the board** for flax (the weaver) or resin (home's boatwright, the fourth who may come) wants to choose it: `AskedOfTheBoard` puts the shore it grows on among those told of while the crew has promised it, walked or not.
- **Where they step ashore** is searched for on the deciding machine by a worker (`PassengerFindsAWay`: `../../Talk/StepsAshore` over `Land/RoomAshore`), told as points (`ShoreWay`: walks, wades, swims, jumps, climbs) and only followed by every other machine. With no way they stay aboard and say why (`ShoreNo`). Try every shore of a world:
  `three-hours ashore /tmp <world> 6`, both villages `three-hours ashore /tmp <world> villages`. Where the deciding machine has no ground raised (its player is far off) nobody goes ashore.
- **When the words are out** (`PassengerPasses`): they look where one of the crew looks, trail a hand, sing the village's line of the old song and hum it, or sleep; nothing twice running, and a longer silence after. Never the other lines of the song: those are for the crew to find.
- **The haul:** whoever holds out both hands bends or kneels to the water by themselves while the other's hands come up (`Land/BentDown`, filled by `PassengerBoats.Bends`; read by `SailorAboard`, `RobotBodyLife` and `NetSailor`), and who is hauled slides over the log (`HaulOver`).
- **A hand raised to whoever asks** is taken out of what the village's talk sees until it is let down (`HandsMeant`, in `VillageTalk.Add`). **A meeting** gives both bodies (`PassengerMeets`); whoever waited is drawn by their own village, which then needs two more moves baked (`VillagePeople.MeetsWhoSails`, only with the switch).
- **Quiet is in the player's seconds,** not the hurried world's; bodies and ways are in the world's.
- **How far she tilts** at each sea is measured (`three-hours tilt`, `core/Experiments/ThreeHours`): calm, sick and holding on are set by it. Measure again if the raft's hull or the sea changes.
- **Tests:** `PassengerVoyageTests`, `PassengerByCanoeTests` (`core/Tests.Islandmaker`), `PassengerAliveTests`, `PassengerOnTheShipTests`, `PassengerCanoeTests` (`core/Tests.Integration.Islands`). The ship at the villages and the islands: `three-hours ashore /tmp <world> ship`, `ship-isles`. Pictures: `node tools/kit-bench/raft.mjs docs/work/reviews/somebody-comes-along/views.json <folder>`. The walk: `three-hours walk <folder> <world> ctp`. Shores: `StepsAshoreTests` (`core/Tests.Islandmaker`), `PassengerOnIslesTests` (`core/Tests.Integration.Islands`).
- **A village's new day (638):** `VillagePeopleLaid` puts it up a part a picture while everybody goes on by the old day, then all go over in one; near bodies are kept (`VillagerShown.Becomes`), the old animals drawn till the new stand. The worker meets everything first (`PeopleReady`, `MetFirst`): what a new talk, song or body needs at its first step belongs there. Marks: `VillagePeople.Beasts`, `.Crowd`, `.Lives`, `.Laid`, `.Leaves`. `core/Tests.Integration.Islands/PeopleReadyTests`.
