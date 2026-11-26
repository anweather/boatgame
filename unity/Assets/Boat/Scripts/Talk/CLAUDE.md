# Talk: people who speak (D50)

The rules of people speaking, in plain C# built in the core (`core/World/World.csproj` takes every file here) and tested
there (`core/Tests/TalkTests.cs`, quick; `core/Tests/TalkCityTests.cs`, long, on seed 1's chalk and giant's cities). It
uses only the `world` module (`Seeded`, `GameDay`, the world's syllables in `CityNames`) and the `goals` module (`Ask`,
`Journal`, `Settlement.JobsOf`, `Job`, `Coins`, `AskPace`). Nothing in the game uses it yet.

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
  town; a shop's keeper is the person its sign names), a `Job` by `Settlement.JobsOf`'s shares said as the voice's trade
  (`talk.jobs`: the chalk city's framers, the giant's girth-keepers), a home among the town's homes, and a work place by
  the job. `Person.At(hour)` is where their hour puts them (home at night, work by day, half of them at the market from
  the market's hour to noon, some at the inn at dusk). `Townsfolk.AskerOf(people, ask)` is the grown-up who gives an ask.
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

Checks: `dotnet test core --filter "FullyQualifiedName~TalkTests"` (quick);
`dotnet test core --filter "FullyQualifiedName~TalkCityTests" --settings core/Tests/long.runsettings` (about a minute);
`dotnet run --project core/Islands -c Release -- talk 1 docs/design/studies/talk-D50` (the walk through seed 1's chalk
and giant's cities); `node tools/work/voices.mjs --check`.
