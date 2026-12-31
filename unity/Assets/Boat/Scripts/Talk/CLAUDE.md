# Talk: people who speak (D50), and their days (K31)

## As a module (R25)

- **Is:** `Boat.Talk` (R17): people who speak and their days, as plain C#. Not the people drawn in the city (`City/Scene/CityPeople.cs`).
- **Faces:** none. **May reference:** `Boat.World`, `Boat.CityKindFaces`, `Boat.Climate`, `Boat.Goals` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none. **Tests:** in the island maker's project (`core/Tests.Islandmaker/`: `TalkTests`, `PeopleTests`, `CrowdTests`, ...), as they run beside the cities' plans. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; `dotnet run --project core/Islands -c Release -- talk|people <seed>`. The rest of this file is its detail and its gotchas.

The rules of people speaking, and of their days, in plain C# built in the core (`core/World/World.csproj` takes every file here) and tested
there (`core/Tests.Islandmaker/TalkTests.cs` and `PeopleTests.cs`, quick; `core/Tests.Islandmaker/TalkCityTests.cs` and `PeopleCityTests.cs`, long,
on seed 1's cities; `core/Tests.Islandmaker/CrowdTests.cs`, quick on a little town with its ground, long on seed 13's bone city, seed 1's bone city Rik and seed 6's chalk city Tonos, chalk's worked example since C67 made Rik bone). It
uses only the `world` module (`Seeded`, `GameDay`, the world's syllables in `CityNames`) and the `goals` module (`Ask`,
`Journal`, `Settlement` and its stock, `Market`, `Goods`, `Job`, `Coins`, `AskPace`). In the game the great city draws its crowd (`CityCrowd`, `City/Game/CityPeopleFace.cs`) and its doors' state
(`CityDoors`, `City/Game/CityIndoors.cs`) from it; the talk itself is in play for the home village and the near one behind `-talk` (#1567: `TalkRound` over a `Talker` each, `TalkSettings.InPlay`; `../City/Game/CLAUDE.md`).

The owner's rule (2026-11-26, `docs/work/RULINGS.md`): city folks and villagers talk and may say where they live; words
that fit in the world are fine; no interface text ("press X to row"); show, don't tell; not too many words. So: no
button, no prompt, no panel; at most two short sentences a line; the same seed, the same people and the same words.

## Its face

- **`TalkTown`**: what a settlement's people know: its `name`, `voice` (its city theme's id), `people` (the goals
  module's count), `spots` (`TalkSpot`: the market, quay, great building, yard, well, gates, inn, shops by their sign's
  name and keeper, works, stores, sacred ground and quarters, each `at` a point), `streets` (`TalkStreet`: name or word,
  rank 0 major, 1 minor, 2 lane, and the plan's points), `homes` (`TalkHome`: a point, its quarter, its street) and
  `neighbours` (`TalkNeighbour`: another island's name, where it lies in metres east and north, whether people live
  there). The game (or a tool) fills it; the talk knows nothing else of the world. `City/Game/TalkTowns.cs` (built in the core too) makes one
  from a great city's `CityPlan` and reads the weather here and now as a sign (`TalkTowns.Sign`).
- **`WayCalls`**: what somebody with a load calls to a player in the way, by the town's voice (#149, `PeopleMakeWay`); nothing says it aloud yet.
- **`CityVoice`** and **`CityVoices.All`**: each city's voice, the same words as its `voice.json` in the city compendium
  (`docs/design/cities/<id>/`), its `talk` block the grammar's frames, its `murmur` block the rhythm's numbers (K32). **Never edit `CityVoices.cs`**: change the compendium
  and run `node tools/work/voices.mjs` (`--check` fails when they differ). A village speaks in the voice of the city its
  region looks to.
- **`Townsfolk.Of(town)`**: a `Person` for each of the town's people: a name from the world's syllables (unique in the
  town; a shop's keeper is the person its sign names, never a child), a `Job` by `Settlement.JobsOf`'s shares, an
  `AgeBand` by it (children, the grown, the old: the elders), a household in one of the town's homes (K31: a keeper's in
  the home nearest the shop; the working grown of a household share a job), and a trade with its workplace from the
  city's `days.trades` (below); where they are at an hour is `Folk`'s. K32: the jobs (the town's shares kept) go to the
  households that live nearest their work by the streets (`Townsfolk.Jobs`, `TownWays`: the job with the fewest places
  first, so the fishers live by the quay and the shepherds by the fields), and a trade's own place farther than
  `tradeFarMetres` (80) gives way to a nearer one its job's zone fits.
  K34 (the owner's choice: one or two a home): where the town's homes carry their household's size (`TalkHome.dwellers`,
  from the plan's `CityPlot.dwellers`, one to three by the seed) and those sum to its people, each home holds that many
  (`Townsfolk.Sized`, `Sizes`): a grown one first in every home (so no child lives without one; an old keeper is not
  counted as that grown one), the rest of the grown spread over the other seats, and a household goes to the nearest
  free home of its own size; a town without sizes (a village) is split evenly as before. Then in a city (`Spread`):
  every workplace (`Townsfolk.Workplaces`: the quay and its landings, the great building, the yard, the inn, sacred
  ground, shops, works, stores) that nobody works at takes the nearest-housed person whose job may work there
  (`WorkAs`: a trade of theirs names the place, or the job fits its zone) from a place with two or more; then no place
  but the market (`Capped`) holds more than `PeopleSettings.mostAtAWorkplace` (8): those living farthest move to the
  nearest place with room their job may work at within `spreadMetres` (150) by the streets, else work at their own door
  (`Person.atDoor`: `DayPlanner` paints their work at home, as `DoorWork`'s thrift does; the crowd shows them at work
  at their door). The keepers never move.
  K35 (the owner's answers: "a mix of home crafts and bigger crews"): the **big works by the water** (`Townsfolk.BigWorks`:
  the quay and its landings, the yard, a works in the waterfront zone, such as the fish landing and the try-works) take a
  crew of `crewFrom` to `crewTo` (15 to 20) by the seed (`Townsfolk.CrewOf`), any other workplace `mostAtAWorkplace`
  (8). After the empty workplaces are given someone, each big works draws the nearest people whose job may work there
  within `spreadMetres` or their own walk; then the full places shed their farthest as before; then each one left at home
  is seated by a chain of moves (`Seat`: a place with room within their reach, else one whose sitter can move on to
  another within theirs); then, past `homeShareMost` (a fifth) of the working at home, the nearest are sent to any place
  with room. A city's home of several households (K35, the plan's) is a `TalkHome` a household, at the one door
  (`TalkHome.flat` 1, 2 ...). Who works at home has a **home craft** by their job (`PeopleSettings.homeCrafts`,
  `HomeCraft`: its words, the `thing` in hand, the crowd's pose `CrowdPose.Crafting`; `Townsfolk.HomeCraftOf`).
  Seed 13's Mawas: 150 of 409 working at home before, 81 after (20%); the big works' crews are only as large as the homes
  within a walk give (its slip 1 of 18: two people of working age live within 150 m of it by the streets);
  `docs/design/studies/K35/`.
  K37 (the owner: "let them walk farther"): a big works draws its crew within `crewWalkMetres` (350 m by the streets, the
  street graph's weighted metres; 150 m before), the big works with the fewest people of working age within that walk
  drawing first, each taking the nearest whose job fits its zone from any place of two or more but another big works
  not over its crew; a crew's day may walk `farWalkShare` (2) times `mostWalkHours` (below). The 36 cities' big works
  hold 1,478 of their 4,457 full crews before, 3,344 after; `docs/design/studies/K37/`.
  K39 (the owner: "fill every works evenly", "shipwrights' houses by the slips"): the yard first takes the working people
  who live in the homes the plan lays by it (`TalkHome.byYard`, from `CityPlot.byYard`; its boatwrights first, as
  `Jobs` gives the boatwright's trade to those households first), and nothing later moves them off it; last, `Even`:
  while a big works has a lower share of its crew (`ShareOf`) than another could spare one to and still have more, the
  one with the lowest share takes the nearest who fits its zone within the walk (`crewWalkMetres`, or their walk now if
  longer), from a workplace of two or more or from their door. The 37 cities' crews 3,429 to 3,608 of 4,641; the middle
  city's lowest share 25% to 71%; `docs/design/studies/K39/`.
  K40 (the owner: "a work still short-handed after the 350 m walk hires from up to about 600 m, nearest first"): `Even`
  runs twice, at `crewWalkMetres` and then at `hireWalkMetres` (600), and a crew's day may walk twice its way to work
  and `crewWalkSpareHours` (1) when that is more than `farWalkShare` times `mostWalkHours` (`DayPlanner.MostWalkHours`),
  so the hired reach the works rather than work at their door. The 37 cities' big works short 169 to 109, by 1,033 to
  547 hands; at their door on day 0 117 to 11; `docs/design/studies/K40/`.
  **Lodgers** (K40, the owner: "regulars and travellers fill the inns"): where the city's evening is at the great
  building and it has an inn, `Townsfolk.LodgersAt` (`lodgersFrom` 2 to `lodgersTo` 4 by the seed) travellers are added
  after the town's own people (`Person.lodger`, no household, no work, a `TalkHome` at the inn's door not in
  `town.homes`, a grown job and a name from the town's book), so `folk.people` holds the town's count and them.
- **`AskGivers`** (K32, the owner's answer: every job comes from a person): `Board(folk, board, day, sky, stock)`
  is the board as the town's tokens: the people's own needs' asks (`Needs.Board`) and every `AskBoard` ask, each with its
  giver (`AskGiver`: the person, why), `Ask.by` set to their name. `GiverOf(people, ask)` picks by the ask's kind
  (`ByKind`): a fetch by one whose trade uses the good (the cook for food), a gathering by the cook or the weaver, a
  parcel or a passage by one with kin over there, the roost by an elder, a chart, race or sounding by a boatwright, a
  feast's catch by the cook, **the bell or anchor off a wreck by the household whose old one lost that boat** (its grown
  grandchild, else the old one), **a beast driven off by the fishers or gatherers whose ground (the waterfront, the
  fields) it troubles**, the hermit's jars by a cook or an elder, a storm ridden out by an elder; never a child, nobody
  twice on a board when another fits. The giver offers it face to face (their `Talker.ask`) and thanks and pays.
  `Townsfolk.AskerOf` is `GiverOf`.
- **`Speech`**: each kind of line (`TalkKind`): `Greeting`, `Nod`, `LeaveTaking`, `Yes`, `No`, `Thanks`, `WhereILive`,
  `Way` (in the town), `WayFar` (over the sea), `Unknown`, `Weather` (by `TalkSign`: fair, wind rising, storm, fog,
  calm, rain; the first three are dangers), `Ask`, `Taken`, `Refused`, `Done`, `Heard` (`TalkNews`: short of a good, or
  plenty of it, at another place), `Reason` (K32: a person's reason, said in passing). A `TalkLine` has its `words`, a `gesture` (a voice's entry that begins "a ..." is a
  gesture, not words; an ask's line holds out the voice's token), and for the way its `route`, for an ask its `ask`.
  Which frame is said is `Seeded` by the person, the kind and the moment (`TalkSettings.momentSeconds`, 50 s: an hour of
  the 20-minute day), never a roll.
- **`Directions`**: `StreetGraph` (a node every `nodeEvery` 4 m along each street, streets joined where nodes come within
  `joinMetres` 9, a street's loose end to the nearest other street within `endJoinMetres` 30, and a piece of the plan's
  streets that meets no other joined across to the rest at its nearest point within `apartJoinMetres` 100); `Way` walks
  the cheapest way (majors cost 1 a metre, minors 1.3, lanes 1.8), stops within `reachMetres` 35 of the place, cuts it
  into legs a street each (a leg under `shortLegMetres` 20 joins the one before; legs run straight on under
  `straightDegrees` 30 are one), names each leg by the street most of it runs on, tells its end by the nearest place
  within `markMetres` 45 (the place asked for when the leg ends near it), and says up, down or along by the great
  building. `Speech.Way` says at most `mostLegs` 2 legs, then the side the place is on (`left`, `right`; the bone city
  says the morning or evening side, by the sun), or a longer way "ask again at" the landmark (`Speech.Landmark`: no works,
  store or quarter) where the second leg ends. Far: `Directions.Sun`
  (eight bearings by the sunrise, the sunset and the noon sun), `Past` (a nearer island within `pastDegrees` 12 of the
  way, the seamark) and `Sail` (days in the slowest boat that can reach it, `AskPace.SlowestThatCan`, a game day being
  20 minutes of play).
- **`CityHeardWords.Say(sign, turn)`** (`-hear-of-the-cities`): somebody's own wrong opinion of a far city's first sign; it reaches the talk through `KnownHere.Whose`.
- **`Tales.Next(places, boat, reachKm, hour, settings)`** (`-somebody-knows`; `../Crossing/`, `docs/research/second-evenings/`): the nearest shore the
  crew has not walked, outside the stormy seas, with the sign it shows at that hour. `TaleWords.Say` puts it in a people's own words (`shore`, `shoreWaits`
  and `shoreEcho` in each city's `voice.json`; two sentences at most): the way in hands, a fist at arm's length, from where the sun comes up, stands or goes
  down. `KnownHere` is the face that hands it to whoever speaks: a raised hand (`TalkKind.Shore`), and two at the fire, once an evening, when a player is
  near enough to overhear (`TalkRound.ByTheFire`; after the crew's first pay at home the first grown one near says it with nobody asking, `VillageHands.TellTheShore`; the one spoken to is `KnownHere.Neighbour` + their number). Never the Evening Door's.
- **`SpokenAsk`**: an ask said aloud: what is wanted from its steps (how many, of what, where), by when (`byKey`: the
  latest of today's noon or dusk, the next market, whole days, that is not past the ask's `until`; `soon` when none is;
  `none` with no deadline), and what it pays (`TalkWords.Reward`).
- **`Talker`** and **`Hearer`**: the rules of talk, stepped by the game (below). `TalkSaid` is a line, who it was said to,
  every player who heard it, who reads its words (`words`: the player spoken to) and who hears only its murmur
  (`murmur`), and its `Beats`. `TalkMemory` (one the game shares among every talker) keeps the words each player was
  told, so no person repeats a reason to them within `repeatSeconds`.
- **`Murmur`** (K32, the owner's answer: a wordless murmur per city): `Murmur.Of(line)` is the line as beats
  (`MurmurBeat`: `at` and `seconds` from the line's start, `pitch` in semitones, `loud` 0 to 1, `stressed`), a syllable
  each (`Syllables`), timed by the city's `CityMurmur` (its `voice.json`'s `murmur` block: `syllable`, `spread`,
  `wordGap`, `sentenceGap`, `before`, `pitch`, `fall` (negative falls, positive lifts at a sentence's end), `question`,
  `loud`, `second` (the second half of a sentence's loudness), `lead` and `leadGap` (the bone city's soft echo first),
  `afterNumber` (the salt city's pause), `stress` first, last or even) and the speaker's pitch (`PitchOf`: children
  +5, the old -2, each ±1.5 their own). A gesture is silent. Seeded by the person and the moment.
- **The first line** (`first-wood:`, `first-resin:` in `says/`; `TalkKind.First`, `OwnWords.First`): what a grown one of home says to a crew that has never talked, said at no other time; it names the logs or the resin and the cloud that stays over the forest island.
- **Somebody along** (`-somebody-comes`): `Passenger*.cs`, `StepsAshore`, `ShoreWay`; what they are and how to prove a change: `../City/Game/CLAUDE.md`, "Somebody along on the raft".
- **`TalkRound`** (#1567): a whole place's talks: whom a raised hand is meant for (`Meant`: within 5 m and 40 degrees of the look, asked again while the hand stays up), who hails back from up to 12 m or only nods (`Greets`), a `Talker` each, one voice at a time calling out, and
  `TalkSent`, from which any machine makes the same line (`Said`). `Murmur.Said` is how a line is played: `Of`'s beats leaned (stress longer, small words
  shorter, a sentence's last drawn out) in the same time.
- **Own words** (#1567): what people say of themselves, each other, the hour, the weather and what the crew has done. The text is the compendium's:
  `docs/design/cities/home/says/` (home's 24 in `people-1.txt` and `people-2.txt`, the first landfall's 12 in `near.txt`) and each city's `says.txt`; `node tools/work/voices.mjs`
  writes `PeopleLines.cs` and `CityVoice.says` from them. A line is `tags: words` (`SpokenLine`): `dawn work noon evening night day`, `dry calm wind storm fog rain after`, `hello bye`,
  `often` (the three everybody knows), `once` (ever), `+hut` (only when the crew has, within 3 evenings; `since`, for good), `>blue-mat` (gives the crew a word to carry), and in a
  city `child old` or a job. A name is `{Nel}`, by the person's place in the village, since the seed names them. `OwnWords.Pick` chooses (its head says how), a talk has at most
  `TalkSettings.ownLines` (2), and `TalkKind.Own` sends the line's number. `SpokenBook` remembers (in the save, `SaveGame.spoken`, by `Faces/KeptText.Words`); `CrewWatched` turns what
  is seen of the crew into deeds. `TalkTown.cast` says whose lines a town's people have. A new deed goes in `CrewWatched.Deeds` first; one a village must have seen for itself also in `seenThere`. Tests: `OwnWordsTests`; to read them all:
  `dotnet run --project core/Islands -c Release -- spoken-book` (`docs/design/studies/their-own-words/book.html`).
- **`TalkWords`**: numbers and coins as words, a frame's `{slots}` filled, sentences begun with a capital and counted.
- **`TalkSettings`**: every number (`TalkSettings.Default`).

## Their days (K31)

The owner (2026-11-26): "People in cities should also have jobs and places to go and reasons for doing things." A
person's place is a function of the clock, their day and the seed: nothing is stepped, nothing is rolled.

- **`TalkTown`** carries what the days need: each spot's `zone` (`TalkZone`, the plan's `CityZone`) and `building` (its
  type's name), the `Field` spots (the fields quarter and every street's end out at the city's edge that the market's streets reach, `TalkTowns.EdgeEnds`)
  and each home's `poor` and `zone`.
- **The compendium's `days` block** (each city's `voice.json`, written into `CityVoice` by `voices.mjs`): `cares` (what
  they care about), `trades` (each job's trades as `"word@where|where"`: a building's name or a place, `market`, `quay`,
  `great`, `yard`, `well`, `gate`, `inn`, `sacred`, `fields`, `store`, `works`, `shop`, in the order tried), `reasons`
  (a line for each reason: `asleep`, `home`, `work`, `market`, `well`, `great`, `gather`, `fire`, `rest`, `watch`,
  `shelter`, `storm`, `play`, `errand`, `hold`, `visit`, `hungry`, `short`, `owed`, `worried`, and the city's own
  customs'), `work` (a trade's own line at work). A person's trade is the fitting one whose place is nearest home
  (`tradeChoiceMetres` of seeded give); its workplace that place; one with none in the town takes the nearest spot in a
  zone its job fits (`PeopleSettings.jobZones`).
- **`CityDays`** (`CityDay`, one a city, the numbers of its `days.md`): `wake`, `sleep` (past 24 runs past midnight),
  `work` and `market` spans, the noon `rest` (`restSleeps` where they sleep then), who goes out at dusk (`duskShare`,
  `duskWhere`: the inn, or the great building), `customs` (`DayCustom`: a reason, a place, the hours, a share, by job or
  age band), `watches` (`NightWatch`: a job's share keeps watch all night and sleeps by day), and for the giant `still`:
  the giant's hour, `StillFrom(seed)`, one fixed hour from the seed between `stillEarliest` and `stillLatest`. Since C111
  its night's hours too: `lit` (its windows and lamps lit, 17.6 to 6.4 for every city until its own night) and `lightsOut`
  (its far homes going dark, 21 to 23.6), read through the catalog (`CityKinds.NightOf`); and a span may cross midnight
  (`DaySpan.Crosses`, `End`): a city that sleeps by day (`SleepsByDay`: `sleep` before `wake`) works from 19 to 3.
- **`Folk`** (`new Folk(town)`): the town's people, and on demand a household at a time (`Household(h)`, the same every
  time in any order) each one's `kin`, one or two `friends` from the `friendHomes` nearest, two or three `cares`, and
  whether a neighbour owes them (`owedBy`, `owed`). `Day(person, day, sky, stock)` is their `PersonDay`, made the first
  time and kept; `At`, `Whereabouts(day, hour)` (everyone, a look-up each), `Near(spot, metres, day, hour)` (who to draw
  near a player), `Asks(day, sky, stock)`, `ReasonOf`. `settled` says which asks are done (an owed debt fetched).
- **`DaySky`**: the weather's sign each hour of the day (`TalkTowns.SignAt` at the city, an hour at a time) and the
  city's creature's sign; `Fair()` for none.
- **A walk takes its seconds (`WalkedTime`, #1518):** a day is told by the sky's hours, and with the slow sun an hour at dusk is three times as long; `DayPlanner.Make` hands the made day to `WalkedTime.Walked`, the one place where a walk becomes a time, so people set out by the hour and walk at their own pace. `DayPart.from` and `to` stay the sky's hours; `CityCrowd`'s pieces and `CrowdStay`'s are hours of the even clock (`WalkedTime.Clock`), so seconds go by them. With the even sun nothing changes.
- **`DayPlanner.Make`** (C111: a span crossing midnight is painted on both sides of it, `PaintAround`; a day's own errand
  there, the market, the well, a short need, kept off midnight on the side holding more of it, `PaintApart`, so each day
  begins where the last ended; a city that sleeps by day keeps its inn's company no later than its bedtime, `InnUntil`;
  `PeopleTests.ANocturnalTownWorksAcrossMidnightAndSleepsByDay`, a test town by `new Folk(town, day: ...)`): the day in slots of `slotHours` (0.25), painted bottom up: home; asleep from bedtime to waking
  and through a sleeping noon; at work in the city's spans (the old to `oldWorkTo`; between spans at home, or resting at
  work when home is past `noonWalkMostHours`; children playing in the street by the house); the household's shopper at
  the market every `shopEveryDays` for `marketHours`, a child to the well every `wellEveryDays`, the old at the market;
  at dusk the inn or the great building when it is within `duskWalkMostHours` by the streets, else the fire in the street;
  the city's customs; the needs (the short to the market at its opening when it is within `duskWalkMostHours` of their work, the owed to the debtor's door at dusk); the night
  watch; the weather (rain: the market, play, errands and a fire in the street go home; a storm: those and visits; a
  storm's first sign, wind rising or a storm: the waterfront's fishers go home at once); the giant's hour (the market kept
  `packHours` clear of it); the last quarter hour where midnight finds them. Then the stays are joined by walks
  (`TownRoutes`): a walk to a set hour leaves early to arrive on it, but never out of bed early; a walk the weather started
  leaves at once in the hour its sign shows and is always walked; a stay too short to reach, or from which they could not
  be home within `lateBedHours` of bedtime, is not gone to; nobody walks through the giant's hour (they hold still).
- **`TownRoutes`**: walks on D50's `StreetGraph` (majors first): the cheapest ways to one place from every point,
  worked out the first time someone walks there and kept (thread-safe); a walk is door, street points, door.
- **`Needs`**: `Of(folk, person, day, sky, stock)` (`stock` is the economy's `Settlement`): hungry (the town's food under
  `foodDays` of eating: the poor first, all under half), short (a good of `jobUses` under `shortMilli` of a week's need),
  owed, worried (a creature's sign). `Board` gives at most `asksADay` asks from them (hungry, short, owed, the first
  person of each in a seeded order of the day): an `Ask` of the goals module (`Gave` the good here; for a debt `Got` and
  `Gave` it), paid at the good's worth and a half (the economy's `Offer` cuts it to the chest's means).
- **`Reasons.Line(person, part, day)`**: the part's reason in their voice: a trade's own line at work, else the reason's;
  a walk gives its destination's. Seeded by the person, the day and the part.
- **`PeopleSettings`**: every number (`PeopleSettings.Default`): people stroll at `WalkMetresASecond`, `strollShare`
  (2/3) of the player's `playerMetresASecond` 3.2 (`CityPlans.WalkPace`): 2.13 m/s, 107 m a game hour (K32, the
  owner's answer: a slower stroll). A day walks at most about `mostWalkHours` (3), or `farWalkShare` (2) times it for
  one who walks farther by the owner's K37 answers (`DayPlanner.MostWalkHours`, `WalksFar`: a crew at a big works by the
  water, one whose evening is at the inn, `InnOfAnEvening`, a child given a play green): `DayPlanner.Make` makes a day that
  walks more again, a `thrift` step at a time (`NoNoonHome`, `NoOutings`, `NoErrands`, `DoorWork`: the work done at
  their own door), and keeps the first that fits. **On time (K39, the owner: "far walkers rise earlier"):**
  `DayPlanner.RiseForWork` turns the sleep before a stay at work (or at the market or the well first) into time at home
  from when its walk must leave (`apartHours` early), so everyone who works away from home reaches it on time; the night's
  sleep keeps `leastSleepHours` (counting a noon sleep, from a bedtime and its `lateBedHours`, or `innLateHours` for one
  at the inn), and one who cannot so rise goes to bed early enough the night before (`EarlyToBed`, over an evening out;
  `BedOf`), and lingers into no sleep they need (`SleepToSpare`); what the city has them do before work in that time (the
  cone's climb) is left out. A hop under `straightWalkMetres` (25) is walked straight if both ends lie on one ledge (`StreetGraph.OnOneLedge`: a town that says its floors' heights, brief 630; a seat or a stand is looked for on that ledge too, and where many stand the next keeps an arm's length); play and the
  street's fire are within `outsideMetres` (12) of the door. The night watch (`Folk.Watches`) is kept by its job's
  share who live nearest the post (at least `watchLeast`, 2); one too far to walk home and back, or whose day walks too far even with the work done at their door (C37), sleeps at
  the post.
  Seed 1's cities, before (3.2 m/s, the old homes and jobs) and after: the mean game hours walked a day 3.50 to 1.54
  (the giant), 4.90 to 1.04 (the cone), 4.51 to 1.03 (chalk), 4.58 to 1.18 (the hulks), 3.53 to 1.34 (the cliff); the
  most 9.7 to 15.0 hours before, 3.0 after; working at their door 14%, 34%, 40%, 35%, 18% (`PeopleCityTests`). With C37's quay landings and workshops (the
  integration of 2026-11-29): 5%, 1%, 0%, 0%, 0% at their door (at most a tenth, `PeopleCityTests.MostAtTheirDoor`), the
  mean 1.34 to 1.48 game hours, the most 3.00; quay spots named "the landing" and the workshops' "the workshops" are
  spots of the town (`TalkTowns.From`).
- What Unity's half must draw: `docs/design/studies/people-K31/README.md`; seed 1's chalk city's day:
  `docs/design/studies/people-K31/day-seed1.md`.

## The crowd: the people moment by moment (K33)

The owner, walking the bone city's build: "Where do people with jobs and places to be land? City is empty." The core's
half of drawing them: what a scene needs each moment, from their days.

- **`TownGround`** (`TalkTown.ground`, filled by `TalkTowns.From` from the plan and `TalkTowns.Land(town, shape)` from
  the island's heights): each building's footprint (`TalkBox`: `at`, `front`, `width`, `depth`, its `Door` on its front;
  `Holds`, `Outside`), the play greens and open plots (C50), the wall's lines (`TalkWall`: `inner`, the wall's half
  thickness, `outer` its ditch or bank's room) and gates (`TalkGate`, C52), the benches, the market's stalls and
  well-heads (`TalkThing`), and a lattice of `LatticeMetres` (1) of dry land (`Dry`: the sea and lakes wet, a street, a
  quay or a bridge dry). `TalkHome` and `TalkSpot` carry their `door` and `front`, `TalkStreet` its `half` width.
- **Children play on the greens** (K33, `DayPlanner`): a child's play is on the nearest play green or open plot within
  `PeopleSettings.playMetres` (150) of home and within `playWalkMostHours` (0.5, 53 m) by the streets, somewhere in it
  (`playMarginMetres` from its edge); else, or on a day made thriftily from `NoOutings` on, in the street by the house as
  before.
- **K36: the inn's evening out of doors, the greens first, the day's end spread, workmates apart** (the owner's answer
  "Yes, tables outside", and the faults the PC's pictures of Mawas showed; `docs/design/studies/K36/`):
  - **Drawn (C61, the Unity half):** the bone city's inn table, bench and lamp are its kit's shoulder-blade table, jawbone
    bench and oil lamp (`CityFurniture.PieceOf`), a city whose kit has none draws plain ones in its footing look
    (`CityFurniture.Plain`); the lamp or fire is lit from dusk (`City/Scene/CityLamps`); a figure sitting within 1.2 m of
    an inn bench sits as on a bench facing the table, one standing with a cup holds it out (`PeopleShapes.Thing.Cup`).
    Mawas's inn has no company (question 1 below); Taho's (stilt city, seed 26) is pictured with `evening-film.mjs --city
    stilt:26 --at inn`.
  - **The inn's evening:** where the city's dusk is at the inn, `PeopleSettings.innOutShare` (two in five) of its company
    sit and stand out of doors by its door (`DayPlanner.OutAtTheInn`, `DayPart.outside`; under rain or a storm's sign they
    go in, the same place, no walk). The crowd seats `innSitShare` of them at the inn's tables (`TownGround.tables`, two
    `tableBenches` a table, `CrowdSettings.tableSeats` 3 a bench, within `innMetres` of its door) while a seat is free, the
    rest stand with a cup (`CityCrowd.Cup`) round its light (`TownGround.innLights`, `cupFromMetres` to
    `cupFromMetres + cupSpreadMetres`). K37 (the owner: "people come from farther"): the inn's evening walk from home is
    `innWalkMostHours` (1.5 game hours, 160 m; the great building keeps `duskWalkMostHours`, 0.75); its company stays to
    the evening's end, or until they must leave to be home within `innLateHours` (1.25) of bedtime, and is not gone to
    without a quarter hour there (`DayPlanner.Schedule`); a linger after it ends by bedtime and `lingerMostHours`. K39
    (the owner: "later bedtimes for inn-goers"): the inn's company stays to `DayPlanner.InnUntil`: `innUntilHour` (23:00)
    where the city's dusk ends sooner, but no later than leaves `leastSleepHours` and `innLateHours` before the city wakes
    (the cone's and the cliff's 22:15, the hulks' and stilt city's 22:45, the white grid's own 22:30, the caps' midnight); the inn's own people (C69) work in it to the evening's end only as late as leaves them `leastSleepHours` and their walks home and back before the next day's work (`WorkHomeHours`: K39's walks joined at the place made the salt city's innkeeper Ker's walk home 1.26 game hours, and he slept 4.2);
    and a walk to or from a place joins the streets at the place itself, not where the spot a person stands at in it
    lies nearest (`TownRoutes.Walk` with the places' points: K37 found the inn's spot joined to a far node). The inn also draws, straight from work, those who work within
    `innWorkWalkMostHours` (0.5) of it and live within `innHomeMostHours` (1.5) of it (`DayPlanner.Make`). The plan lays
    the tables, benches and light (`CityLayouts.InnYard`; below). The bone city's dusk is at its great building (five at it at 19:00 and 21:00 in Mawas, K36). K40 (the owner: "most
    gather at the great building, but regulars and travellers fill the inns"): `DayPlanner.Regular` is a lodger, or one
    of a household (`innRegularShare`, a quarter, by the seed on the household) living within the inn's evening walk and
    beyond the great building's; `EveningOf` is the inn for them, the city's own place for the rest; they go out as the
    others do (the lodgers always), stay to `InnUntil` (now the same for every inn) and sit out of doors as at any inn.
    The great building's evening walk is `greatWalkMostHours` (1.5, as the inn's; 0.75 before), and one whose evening is
    there walks farther (`GreatOfAnEvening`, `WalksFar`).
  - **The greens first:** a child who plays (`DayPlanner.Plays`) is given a play place once a town (`Folk.PlayPlace`, in
    the people's order): the green within `greenMetres` (200; 150 before K37) whose walk is shortest and at most
    `greenWalkMostHours` (1.25, 133 m by the streets; 0.75 and 80 m before K37, the owner: "children walk farther") while it has room (`Folk.Holds`: its area over `playSquareMetres`, 20 m2 a child), else
    the nearest open plot within `playMetres` and `playWalkMostHours` (0.5) as before, else the street by the house.
  - **The day's end spread:** a walk home from out of doors (work, the inn or the great building, a fire, the market,
    play, a watch, an errand) ends in a **linger** (`Doing.Linger`, its reason the voice's `rest`;
    `DayPlanner.Linger`): at their own door (standing, the old sitting), on a bench within `lingerBenchMetres` (30) of home
    (`lingerBenchShare`, a walk there and a walk home), or at their work by the water before they leave it
    (`lingerQuayShare` of those at the quay, a landing or a waterfront works); a stay at their own door that ends the day
    (a home craft, play by the house) lingers there too. How long is the room the home stay leaves (to
    `lingerMostHours`, 1.25, in the evening; `lingerNoonHours`, 0.25, before it) times `DayPlanner.Spread` (the person's
    number in the town times the golden ratio from a seeded start a day: an even spread, never a clump); a home stay
    of `shortHomeHours` (0.5) or less between two outings is spent at the door. Never in rain or a storm's sign, never
    for a child past dusk, never on a walk shorter than `shortWalkHours` (they linger where they were instead). No game
    minute sees more than `goInMostShare` (0.15) of those out of doors go in, counted against at least `goInLeast` (40);
    Mawas 12.5% at most (69% before), the largest fall in ten minutes 99 of 419 (391 of 425 before).
  - **Workmates apart:** each workplace's people are put in an order by the seed each day (`Folk.WorkRank`) and arrive
    and leave evenly spread over `apartHours` either side of the hour (0.1 game hours, 6 game minutes, 5 s of play;
    `DayPlanner.Apart`); others' walks by their own seeded share. Leaving work for home is at the work's end (when home
    can still be reached; else, as before, in time to be home on the hour). No spread where rain or a storm's sign
    falls on the walk.
- **At a home craft** (K35): a person at work at their own door is `CrowdPose.Crafting`, their `thing` their job's home
  craft's (a net, a basket, cord, treenails, a band loom, a quern, a carving).
- **`CityCrowd`** (`new CityCrowd(folk)`): `Seen(day, hour, eye, reach, into, sky, stock, most)` (or `Seen(world, ...)`
  from the game time) fills `into` with the shown people within `reach` of the eye, nearest first (the person's number
  on a tie), at most `CrowdSettings.nearest` (300); `Of(person, day, hour)` one; `Everyone(day, hour)` all, the hidden
  too. A `CrowdFigure` has `who`, `at` (on the ground, east and north), `heading` (a unit vector), `pace` (m/s of play,
  0 standing), `pose` (`CrowdPose`) and `thing` (what is carried: their trade's word, or the good or "market" from the
  market). Poses: `Walking`, `Carrying` (to or from work with their trade's thing, home from the market), `Standing`
  (the well, a watch, a neighbour's door, the giant's hour), `AtWork` (by their workplace's door, out front, spread
  along it; a keeper at their shop), `Sitting` (the old out of doors, a noon rest at work, the evening at the great
  building or a street's fire; on a bench within `benchMetres` when a seat is free), `Playing` (a child on a green, its
  heading swaying), `Buying` and `Keeping` (at a market stall, facing it or out from it); `Indoors` (at home, sheltering,
  the inn) and `Asleep` are not shown (`Shown`).
- **A day is prepared once** (`Day(day, sky, stock)`, `CrowdDay`, kept; about half a second for 1,500 people beside
  their days' own second) for the whole town in the people's order, so every machine makes the same from the seed and
  the time and a late joiner lacks nothing: each stay a **stand** (a cell of the walk grid, `cellMetres` 0.5, no two
  people's in one over the same hours; the stays after it at the same place keep it; a bench seat holds every cell whose
  middle lies within `cellMetres` of it, `Around`, C119: on Tonos a sitter and a stand in the next cell were 0.49 m apart); each walk its way from stand to
  stand (or a door's step, `doorStepMetres` out of a door, for a stay indoors) along Folk's street points, each moved to
  the right of the way by the person's own share of the street's half width (`sideShare` ± `sideGive`), and any stretch
  that would cross a building, the wall or the water taken round it on the grid; a walk eased forward or back by up to
  `shiftMetres` so those who leave together do not walk as one; and a walk longer than a stroll allows takes its time
  from the stays either side (an indoor one first), so the pace stays within `strollGive` of the stroll.
- **The walk grid**: a cell is free when its middle is dry, `bodyMetres` and half a cell's diagonal off every
  building's footprint and the wall's `outer` room (but in a gate's opening), and joined to the streets (a courtyard
  shut in by buildings is not stood in).
  **A stand stays on its place's side of the wall (C94):** a person's place spread round a spot (`spotSpreadMetres`) that
  falls across the wall from the spot is taken at the spot itself, and a stand is never claimed across the wall from where
  it is wanted (`CityCrowd.AcrossTheWall`, but through a gate; looked at only where the wall is within the stand search):
  at 8 m streets Mawas's Kath Street ends 4.5 m inside its wall, and a field hand's place 5 m past that end, outside, had
  no way round within the search (4 walks stuck).
- **Who is near** is found from an index of `indexMetres` (32) squares a `bucketHours` (a quarter hour) slot.
- What the Unity half must call and draw, and the bone and chalk cities' day strips: `docs/design/studies/K33/`; the same
  with fewer people (K34): `docs/design/studies/K34/`.
  Tool: `dotnet run --project core/Islands -c Release -- crowd [seed:which ...] [--out <folder>]` (by default seed 13's
  bone city, Mawas, seed 1's bone city, Rik (chalk before C67), and seed 6's chalk city, Tonos; with K34's crowding at noon: the most before one workplace, at their
  own door, and within 60 m of one point on a street; K35's: at the big works by the water and each one's crew, at the
  other workplaces, at a home craft). K36's: `dotnet run --project core/Islands -c Release -- evening [seed:which ...]
  [--out <folder>]` (by default Mawas, Rik, Tonos (seed 6) and seed 26's stilt city, Taho: out of doors every ten minutes from 16:00 to
  22:00, the largest fall in ten minutes, the most going in within a minute, the great building's and the inn's evening,
  the children on each green, workmates leaving and arriving; and the evening strip, `<theme>-seed<seed>-evening.png`;
  K37: the inn's company at 19:00, 20:00 and 21:00 and who could come and why not). K37's crews: `dotnet run --project
  core/Islands -c Release -- crews [seed:which ...]` (each big works by the water's crew of its full crew, at their door,
  and the people of working age within 150, 250 and 350 m of it, the 36 cities by default; K39: then a city a row, those
  late to work of all who work away from home and of the crews, each big works' share of its crew lowest and middle and
  how many are full, the crews' longest and middle walk, and the yard's crew and how many of it live by the yard). K39's
  inns: `dotnet run --project core/Islands -c Release -- inns [seed:which ...]` (every city's evening, and its inn's company
  at 19:00, 21:00 and 22:30 from the people's days; the 36 and Rik by default).

## The starting village's people (#1556)

`TalkTowns.Home(island)` (`City/Game/TalkTownsHome.cs`, plain, in the core) is the starting village as a `TalkTown`; then
`new Folk(town)` and `new CityCrowd(folk)` as for a city. What a village adds, all of it off for a city:

- **Its people are handed over:** where every `TalkHome` has a `household` (`TalkMember`: age, job, trade), `Townsfolk.Of`
  takes them as they are (`HandedOver`, `Employ`): the trade's workplace by the voice's `days.trades`, `@home` at their own
  door, by the thing at `TalkHome.craft` when there is one. An old one may keep a grown one's job (the cook, the net-mender).
- **Its own posts** (#149): `CrowdSettings.posted` gives a person's stay a set place and way to face (`CrowdPost`) in place of the ground's stand, and walks are led to it;
  `CityCrowd.Stays(person, day)` hands the whole day out as stays and ways (`CrowdStay`). Unset, nothing changes. The home village's fill it (`HomeVillageAlive`).
- **Its own numbers travel with it:** `TalkTown.habits` (`PeopleSettings`), `standing` (`CrowdSettings`) and
  `waysMeetWithin` (the street graph's joins); `Folk`, `CityCrowd` and `StreetGraph` take them when given none.
- **Its voice and day** are `CityVoices.Villages` and `CityDays.Villages` (id `home`), from `docs/design/cities/home/`, whose
  `voice.json` says `"village": true`; `CityVoices.All` and `CityDays.All` hold the nine cities only. `outOfDoors`: rain empties
  the fire's round, a storm sends every worker home. The fire is the town's `Great` place; it has no market.
- **Its ground** (`TownGround`): `TalkBox.round` footprints, `things` (walked round), `clear` (crossed, never stood on:
  before a door, a mat laid out), `mats` (where the round sits; the log seats are `things`, so nobody takes them).

Checks: `HomePeopleTests` (quick, seeds 1 to 5); `dotnet run --project core/Islands -c Release -- people home [seed] [folder]`
(the day's table, the strip from above and every line: `docs/design/studies/home-people/`).

## Their doors (C62)

The owner: "We need doors on the houses that opens if you interact and it's unlocked." **`CityDoors`** (`new
CityDoors(folk, hasLeaf, store)`): every home door (the households at one door together), and every shop, inn, works and
store spot whose building hangs a leaf (`hasLeaf`, the caller's, from the city's kit; a building the caller says is a
store is kept as one, as the bone city's oil store is laid as a works). `At(door, day, hour, sky)` is a `DoorNow`: its
`DoorState` (open, shut, locked) and its `LockSign` (`CordOut` unlocked, `CordIn` locked by its sleepers, `Bar` locked
with nobody in), read from its people's days, never stepped: a store always locked and barred; a shop, the inn or a
works open while one who works there is at work (or resting) in it (`AtWorkIn`), else barred; a home unlocked while one
of its people is in and awake (`AwakeIn`: at home, sheltering or resting at home, at a craft at their own door), else
locked, and open for `PassHours` (a game minute) either side of each of its people's walks leaving or reaching it
(`Passing`). Tested by `core/Tests.Islandmaker/CityDoorsTests.cs`; tool: `dotnet run --project core/Islands -c Release -- doors
[seed:which ...] [--out <folder>]` (by default Mawas: its doors unlocked by hour and kind); the leaves themselves are the
building kit's (`Kit/KitLeaf.cs`, `unity/docs/building-kit.md`); `docs/design/studies/C62/`.

## How talk starts and ends (the owner's answers of 2026-11-26, K32)

No button and no prompt: the player's look, place and hands say it all.

- **A wave opens it:** a player within `waveMetres` (5) who raises an open, empty hand at them (`Hearer.waving`, aimed
  within `lookDegrees` 20) is addressed; of several, the nearest, the lower player number on a tie. A held hand is
  one wave.
- **A look gets a nod at most:** a player within `addressMetres` (3) looking at them for `lookSeconds` (0.6) gets a
  nod (a gesture, no words), once in `repeatSeconds`; no talk.
- **Greeting:** the first time in a game day, a greeting; after that a nod.
- **Then what is on their mind**, a line each `followSeconds` (3) while talking: a warning if the weather shows a
  danger; their ask, the token held out; what they heard; where they live (once to each player, and only talked to).
- **Asking the way:** an empty hand held out toward a place (the look while the hand is out points; the nearest place
  within `pointDegrees` 15, else the market) asks the way to it; the hand still held out asks once.
- **Taking an ask:** a hand that closes on the held-out token takes the ask (`Journal.Take`); walking off with the token
  still out, or waving it away, refuses it (a refusal, the token put away). The token stays out while the person is
  talked to; called out from afar it is put away quietly after `offerSeconds` (20).
- **Paid:** the token given back (`Hearer.givesToken`) with the ask done is thanked, the pay said and paid from the
  town's chest (`Talker.chest`) into the player's purse (`Hearer.purse`, `Journal.Claim`); not done, a no. The thanks
  name what the chest paid, less than the reward when it is short (#1364). A delivery paid where it is delivered
  (`Ask.PaysAt`): its giver points the way there (a `WayFar` line), and anyone in that town takes the token from the
  journal and pays it. A token already paid is thanked without the pay.
- **Ends:** a second wave, with a leave-taking; or the player beyond `leaveMetres` (6) (a leave-taking unless one was
  said within `repeatSeconds`).
- **Unasked:** to the nearest player within `callMetres` (12), a warning when the weather shows a danger (again after
  `warnAgainSeconds`, 300), and their ask (again after `callAgainSeconds`, 600), at most one call each `callGapSeconds`
  (8). And now and then (`reasonEverySeconds`, 90) to the nearest player within `passMetres` (8), their reason
  (`Talker.reason`, from `Folk.ReasonOf` as their day moves): its words read only within `passWordsMetres` (3), else
  the murmur alone; never the same words to one player within `repeatSeconds` (`TalkMemory`).
- **Words and murmur:** every line is heard by every player within `hearMetres` (14) as its murmur; only the player
  spoken to reads its words (lettering in the air by the speaker).
- **Not again:** nothing is said again to the same player within `repeatSeconds` (600) but the way, asked again; in one
  moment the same person says the same words.
- **Two players:** the host steps the talkers and sends what was said (the person, the kind, the moment, the player and
  the place asked for); every machine makes the same words and the same murmur from those, as the seed makes the same
  people.

## Rules

- Never interface text and never an instruction to press anything (`TalkTests` checks every kind of line of every voice
  for a button's or key's name, a slot not filled, more than two sentences, and the voice's own `never` words).
- The words are the compendium's: a new frame goes in a city's `voice.json` first (`talk`), then `voices.mjs`.
- No randomness: `Seeded` with the town's seed, its place, the person and the moment.
- What play must build is in the study: `docs/design/studies/talk-D50/README.md`.

Checks: `dotnet test core --filter "FullyQualifiedName~TalkTests|FullyQualifiedName~PeopleTests"` (quick); K36's in
`CrowdTests` (`TheInnsEveningSpillsOutOfDoors...`, `AChildPlaysOnAGreenWithinTheirWalkFirst...`,
`TheDaysEndSpreadsOverAnHour...`, `WorkmatesLeaveAndArriveALittleApart`, quick; long on Mawas, Rik and Tonos (seed 6):
`InTheBoneAndChalkCitiesTheDayEndsSpread...`; K37's, quick: `TheInnDrawsItsEveningFromFartherAndItsCompanyStaysToTheEveningsEnd`,
`AChildWalksFartherToAGreenAndStillTakesTheNearerOne`; long: `PeopleCityTests.TheBigWorksByTheWaterDrawTheirCrewsFromFartherAndTheCrewsDaysFitTheWalk`;
K39's, long: `PeopleCityTests.FarWalkersRiseForWorkTheBigWorksShareTheirCrewsAndTheShipwrightsLiveByTheYard`, and the inn's
company to `InnUntil` in the quick inn test);
`dotnet test core --filter "FullyQualifiedName~PeopleCityTests" --settings core/Tests/long.runsettings` (seed 1's five
cities, under a minute; K35's crews and home share, `TheBigWorksTakeCrewsTheRestEightAndAFifthAtMostWorkAtHome`); `dotnet run --project core/Islands -c Release -- people 1` (seed 1's chalk city's day, into
`docs/design/studies/people-K31/`);
`dotnet test core --filter "FullyQualifiedName~TalkCityTests" --settings core/Tests/long.runsettings` (about a minute);
`dotnet run --project core/Islands -c Release -- talk 1 docs/design/studies/talk-D50` (the walk through seed 1's chalk
and giant's cities); `dotnet test core --filter "FullyQualifiedName~CrowdTests" --settings core/Tests/long.runsettings`
(the crowd, about four minutes with the two cities); `dotnet run --project core/Islands -c Release -- crowd` (K33's study); `node tools/work/voices.mjs --check`; `node tools/work/cities.mjs` (every voice's `murmur` block).
## What they ask from their own hands (#1567)

`Errands.Of(folk, day, ...)`: two or three asks a day, each from a line of the asker's own tagged `?good` or `?good*2` (`SpokenLine.lacks`), never of a good the
board asks for. They pay with their line tagged `paid` (`Speech.Paid`). Both tags are written in `docs/design/cities/home/says/` and read by `tools/work/voices.mjs`;
no such line is said in a common talk. `TalkRound.asked` hands each `Talker` its ask; `Tells(person, to, kind)` says what a hand's deed came to. A token or a pay
held out keeps the talk open `offerSeconds` after the raised hand is lowered, or nobody could reach for it.

