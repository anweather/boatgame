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
