# Talk: people who speak (D50), and their days (K31)

The rules of people speaking, and of their days, in plain C# built in the core (`core/World/World.csproj` takes every file here) and tested
there (`core/Tests/TalkTests.cs` and `PeopleTests.cs`, quick; `core/Tests/TalkCityTests.cs` and `PeopleCityTests.cs`, long,
on seed 1's cities). It
uses only the `world` module (`Seeded`, `GameDay`, the world's syllables in `CityNames`) and the `goals` module (`Ask`,
`Journal`, `Settlement` and its stock, `Market`, `Goods`, `Job`, `Coins`, `AskPace`). Nothing in the game uses it yet.

The owner's rule (2026-11-26, `docs/work/RULINGS.md`): city folks and villagers talk and may say where they live; words
that fit in the world are fine; no interface text ("press X to row"); show, don't tell; not too many words. So: no
button, no prompt, no panel; at most two short sentences a line; the same seed, the same people and the same words.

## Its face

- **`TalkTown`**: what a settlement's people know: its `name`, `voice` (its city theme's id), `people` (the goals
  module's count), `spots` (`TalkSpot`: the market, quay, great building, yard, well, gates, inn, shops by their sign's
  name and keeper, works, stores, sacred ground and quarters, each `at` a point), `streets` (`TalkStreet`: name or word,
  rank 0 major, 1 minor, 2 lane, and the plan's points), `homes` (`TalkHome`: a point, its quarter, its street) and
  `neighbours` (`TalkNeighbour`: another island's name, where it lies in metres east and north, whether people live
  there). The game (or a tool) fills it; the talk knows nothing else of the world. `core/World/TalkTowns.cs` makes one
  from a great city's `CityPlan` and reads the weather here and now as a sign (`TalkTowns.Sign`).
- **`CityVoice`** and **`CityVoices.All`**: each city's voice, the same words as its `voice.json` in the city compendium
  (`docs/design/cities/<id>/`), its `talk` block the grammar's frames. **Never edit `CityVoices.cs`**: change the compendium
  and run `node tools/work/voices.mjs` (`--check` fails when they differ). A village speaks in the voice of the city its
  region looks to.
- **`Townsfolk.Of(town)`**: a `Person` for each of the town's people: a name from the world's syllables (unique in the
  town; a shop's keeper is the person its sign names, never a child), a `Job` by `Settlement.JobsOf`'s shares, an
  `AgeBand` by it (children, the grown, the old: the elders), a household in one of the town's homes (K31: a keeper's in
  the home nearest the shop; the working grown of a household share a job, and the household takes the free home
  nearest its first worker's work), and a trade with its workplace from the city's `days.trades` (below); where they
  are at an hour is `Folk`'s. `Townsfolk.AskerOf(people, ask)` is the grown-up who gives a board's ask.
- **`Speech`**: each kind of line (`TalkKind`): `Greeting`, `Nod`, `LeaveTaking`, `Yes`, `No`, `Thanks`, `WhereILive`,
  `Way` (in the town), `WayFar` (over the sea), `Unknown`, `Weather` (by `TalkSign`: fair, wind rising, storm, fog,
  calm, rain; the first three are dangers), `Ask`, `Taken`, `Refused`, `Done`, `Heard` (`TalkNews`: short of a good, or
  plenty of it, at another place). A `TalkLine` has its `words`, a `gesture` (a voice's entry that begins "a ..." is a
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
  says the morning or evening side, by the sun), or "ask again at" where the second leg ends. Far: `Directions.Sun`
  (eight bearings by the sunrise, the sunset and the noon sun), `Past` (a nearer island within `pastDegrees` 12 of the
  way, the seamark) and `Sail` (days in the slowest boat that can reach it, `AskPace.SlowestThatCan`, a game day being
  20 minutes of play).
- **`SpokenAsk`**: an ask said aloud: what is wanted from its steps (how many, of what, where), by when (`byKey`: the
  latest of today's noon or dusk, the next market, whole days, that is not past the ask's `until`; `soon` when none is;
  `none` with no deadline), and what it pays (`TalkWords.Reward`).
- **`Talker`** and **`Hearer`**: the rules of talk, stepped by the game (below). `TalkSaid` is a line, who it was said to and
  every player who heard it.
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
  the giant's hour, `StillFrom(seed)`, one fixed hour from the seed between `stillEarliest` and `stillLatest`.
- **`Folk`** (`new Folk(town)`): the town's people, and on demand a household at a time (`Household(h)`, the same every
  time in any order) each one's `kin`, one or two `friends` from the `friendHomes` nearest, two or three `cares`, and
  whether a neighbour owes them (`owedBy`, `owed`). `Day(person, day, sky, stock)` is their `PersonDay`, made the first
  time and kept; `At`, `Whereabouts(day, hour)` (everyone, a look-up each), `Near(spot, metres, day, hour)` (who to draw
  near a player), `Asks(day, sky, stock)`, `ReasonOf`. `settled` says which asks are done (an owed debt fetched).
- **`DaySky`**: the weather's sign each hour of the day (`TalkTowns.SignAt` at the city, an hour at a time) and the
  city's creature's sign; `Fair()` for none.
- **`DayPlanner.Make`**: the day in slots of `slotHours` (0.25), painted bottom up: home; asleep from bedtime to waking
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
- **`PeopleSettings`**: every number (`PeopleSettings.Default`): people walk at `walkMetresASecond` 3.2 m/s, the
  player's own pace (`CityPlans.WalkPace`), 160 m a game hour.
- What Unity's half must draw: `docs/design/studies/people-K31/README.md`; seed 1's chalk city's day:
  `docs/design/studies/people-K31/day-seed1.md`.

## How talk starts and ends (the scheme proposed, built)

No button and no prompt: the player's look, place and hands say it all.

- **Addressed:** a person speaks to a player within `addressMetres` (3) who looks at them (within `lookDegrees`, 20)
  for `lookSeconds` (0.6); of several, the nearest, the lower player number on a tie.
- **Greeting:** the first time in a game day, a greeting; after that a nod (a gesture, no words).
- **Then what is on their mind**, a line each `followSeconds` (3) while looked at: a warning if the weather shows a
  danger; their ask, the token held out; what they heard; where they live (once to each player).
- **Asking the way:** an empty hand held out toward a place (the look while the hand is out points; the nearest place
  within `pointDegrees` 15, else the market) asks the way to it; the hand still held out asks once.
- **Taking an ask:** a hand that closes on the held-out token takes the ask (`Journal.Take`); walking off with the token
  still out refuses it (a refusal, the token put away). The token stays out while the person is talked to; called out
  from afar it is put away quietly after `offerSeconds` (20).
- **Paid:** the token given back (`Hearer.givesToken`) with the ask done is thanked and the pay said; not done, a no.
- **Unasked:** to the nearest player within `callMetres` (12), a warning when the weather shows a danger (again after
  `warnAgainSeconds`, 300), and their ask (again after `callAgainSeconds`, 600), at most one call each `callGapSeconds` (8).
- **Ends:** a player beyond `leaveMetres` (6), or looking away for `awaySeconds` (2), ends it with a leave-taking.
- **Not again:** nothing is said again to the same player within `repeatSeconds` (600) but the way, asked again; in one
  moment the same person says the same words.
- **Two players:** every line is heard by every player within `hearMetres` (14). The host steps the talkers and sends
  what was said (the person, the kind, the moment, the player and the place asked for); every machine makes the same
  words from those, as the seed makes the same people.

**The alternative** (not built): a wave. A person speaks only when a player within call raises an empty open hand to
them (a wave), unasked only for a warning; a second wave ends it. Fewer words heard by chance, but a gesture to learn.

## Rules

- Never interface text and never an instruction to press anything (`TalkTests` checks every kind of line of every voice
  for a button's or key's name, a slot not filled, more than two sentences, and the voice's own `never` words).
- The words are the compendium's: a new frame goes in a city's `voice.json` first (`talk`), then `voices.mjs`.
- No randomness: `Seeded` with the town's seed, its place, the person and the moment.
- What play must build is in the study: `docs/design/studies/talk-D50/README.md`.

Checks: `dotnet test core --filter "FullyQualifiedName~TalkTests|FullyQualifiedName~PeopleTests"` (quick);
`dotnet test core --filter "FullyQualifiedName~PeopleCityTests" --settings core/Tests/long.runsettings` (seed 1's five
cities, under a minute); `dotnet run --project core/Islands -c Release -- people 1` (seed 1's chalk city's day, into
`docs/design/studies/people-K31/`);
`dotnet test core --filter "FullyQualifiedName~TalkCityTests" --settings core/Tests/long.runsettings` (about a minute);
`dotnet run --project core/Islands -c Release -- talk 1 docs/design/studies/talk-D50` (the walk through seed 1's chalk
and giant's cities); `node tools/work/voices.mjs --check`.
