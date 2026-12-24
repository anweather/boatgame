# People who speak (D50)

The rules of people speaking, built in plain C# in the core as a new module, `unity/Assets/Boat/Scripts/Talk/` (its
`CLAUDE.md` has its face and every number). This folder holds the proposal for the owner and the walk through seed 1's
chalk city and its giant's city: [walk-seed1.md](walk-seed1.md), written by
`dotnet run --project core/Islands -c Release -- talk 1 docs/design/studies/talk-D50`.

The owner's rule (2026-11-26): city folks and villagers have dialogue and may say where they live; no interface text
("press x to row"); words that fit in the world are fine; show, don't tell; don't overdo the words. And the game's: move,
look, jump and two hands, no new button; the same seed, the same world and the same words; every danger has a warning
sign.

## How talk starts and ends: as the owner answered (2026-11-26, K32)

1. **Wave at them.** A player within 5 m who raises an open, empty hand at a person opens talk with them (several
   waving: the nearest, the lower player number on a tie). A look alone, 3 m and 0.6 s, gets a nod at most, and no
   words. The first time in a game day they greet; after that they nod.
2. **They say what is on their mind**, a line every 3 s while the talk is open: a warning when the weather shows a
   danger (wind rising, a storm, fog), then their ask with its token held out, then what they heard of another place,
   then where they live (once to each player; never said but in talk). Then they fall quiet: nothing is said twice to
   the same player within ten minutes.
3. **An open hand held out asks the way.** Holding out an empty hand while looking toward a place (a roof, a sign, the
   quay) asks the way there; pointing at nothing asks the way to the market.
4. **The token is the ask.** While saying their ask, the giver holds out a small thing of their city (a chalk tally, a
   knotted cord, a chip of red glass). Your hand closing on it takes the ask. Walking off, or waving goodbye, while it is
   still held out refuses it, and they put it away with a word. Bring it back with the ask done and give it to them:
   they thank you, say the pay and pay it from the town's chest into your purse.
5. **They speak first when they want something.** A player walking within 12 m hears a warning called out unasked, or
   the person's ask with the token held out, at most one call every 8 s.
6. **A second wave ends it**, with a leave-taking; so does walking off past 6 m.
7. **Passing by:** now and then (every 90 s at most, a setting) a person says why they are about to the nearest player
   within 8 m: the words read only within 3 m, else the murmur alone; never the same words to one player within ten
   minutes, from anyone.
8. **Words and murmur:** every player within 14 m hears each line as its city's murmur; only the player spoken to reads
   the words, as lettering in the air by the speaker.
9. **Two players:** the host decides who is spoken to and sends what was said (the person, the kind of line, the moment,
   the place asked for); each machine makes the same words and the same murmur from that, as the seed makes the same
   people.

## What they say

Every line is made from a small grammar its city's voice fills, kept in each city's `voice.json` under `talk` (the
compendium first, the code from it: `node tools/work/voices.mjs`): greeting, leave-taking, yes, no, thanks, where I live,
the way in town (by that city's streets and landmarks), the way over the sea (a bearing by the sun, an island on the way
as a seamark, and days in the slowest boat that can reach it), the weather's sign they see, an ask said aloud (what,
where, by when in the world's terms, what it pays), taken, refused, done and paid, and what they heard. At most two
short sentences a turn. Which of a voice's frames is said comes from the seed with the person, the kind and the hour;
never a roll.

A few lines from the walk (the chalk city's first person; the giant's first and second):

| | Rik, the chalk city | Per, the city on the giant's back |
|---|---|---|
| greeting | Dry enough. | Still here? |
| where I live | Up in Sudur Yards, off Vir Street. There it is. | On Fadu Girth, in Halihok Meadow? |
| the way to the market | Up the street to the wool hall, then down Vir Street to the fleeces. You'll have it on your right, there it is. | Toward the brow on the girth to Kegoru's rope shop, then toward the tail on the main street to the well. Would it be on your right, then? |
| an ask | Well. The bronze bell raised off the wreck at Raru, when the weather suits, if you would, and four gold, three silver and nine bronze for it. (holds out a chalk tally) | Would you see four pilot fish caught fresh for the feast, within four days? Would three silver and two bronze sit well? (holds out a knotted cord) |
| paid | Much obliged. Four gold, three silver and nine bronze, as said. | One gold and two silver, as we said? (a touch to the lashing knot worn at the throat) |
| the weather | That's not hay-smoke over the sea. I'd be in before it, myself. | Have you seen the sea out there? Wouldn't you rather be tied light and ashore? |
| the way over the sea | Kepas lies left of the sunset. Five days by ship, in fair weather. | Moseme? Isn't it into the sunset, past Los, four days by canoe? |

## What Unity's half must build

- **The bridge from the plan:** a module that may use both the island maker and the talk makes a city's `TalkTown` from
  its `CityPlan` (as `core/World/TalkTowns.cs` does for the core) when the city is raised, and one for each village from
  its island's sites (a village has no plan yet: its huts as homes, its paths as streets, its dock as the quay). The
  street graph is built once a town (23 ms for seed 1's chalk city, 3,240 points), a way found in under a millisecond.
- **People in the world:** a figure for each person met near the player (`Folk.At` and `Folk.Near`, their day walked by
  the streets at a stroll, `docs/design/studies/people-K31/README.md`), turned to whoever they speak to, with the voice's
  gestures (a nod, a hand held flat, the token held out in a hand: the token is a loose thing a hand can take, so
  taking it is the hands' own closing, no new button).
- **The wave (D7, no new button):** a hand that is empty and raised open above the shoulder, aimed at a person within
  5 m (the look within 20 degrees of them), is `Hearer.waving` for as long as it is held; an empty hand held out level
  toward a place is `handOut` (the way). The two poses must read differently on the body, to the other player too.
- **Hearing range:** the `Talker` is stepped for people within about 20 m of a player (`callMetres` 12 plus walking
  room), a few times a second, with `Talker.reason` set from `Folk.ReasonOf` for the part of their day they are in, and
  one `TalkMemory` shared by every talker in the game.
- **The words, with no panel:** lettering in the air by the speaker's head, drawn only for the player in
  `TalkSaid.words` (the one spoken to): in the world and not on the screen, facing that player, sized by distance like
  anything else, rising slowly and fading as the next line comes (the lettering in the city's own hand: chalk-white
  capitals in the chalk city, letters knotted in cord on the giant's back), never pinned to the screen's edge, never
  with a name tag or a box. A gesture is never written: the body does it. The players in `TalkSaid.murmur` see no words.
- **The murmur:** `TalkSaid.Beats` (`Murmur.Of`): for each beat a short voiced syllable from the sound module, made from
  numbers (a hum through a mouth-like filter, its pitch the beat's semitones from a middle voice, its loudness the
  beat's), played from the speaker's mouth `at` seconds into the line for `seconds`; heard by everyone within 14 m,
  fainter with distance. The lettering rises with the beats.
- **Over the network:** the host steps the talkers and sends a `TalkSaid` as the person (town, index), the kind, the
  moment, the player spoken to and, for the way, the place; the joiners make the words and the murmur themselves.
- **The weather's sign:** from the weather here and now, as `TalkTowns.Sign` reads it (a storm overhead, fog, the wind
  rising by 0.6 of a level or a storm overhead in ten minutes, rain, a calm). It was a storm within 25 km until
  2026-12-23: one stands somewhere within 25 km for over half of all daylight, so the village kept indoors in sunshine.
- **The board, the journal and the pay:** the board is where the people's tokens hang (`AskGivers.Board`: every ask with
  its giver, `Ask.by`); a token taken off the board or from the giver's hand is `Journal.Take`; the giver offers their
  ask face to face (their `Talker.ask`); done and given back to the giver, `Talker` pays from the town's chest
  (`Talker.chest`) into the player's purse (`Hearer.purse`, `Journal.Claim`) and says it.

## Each city's murmur (the compendium's `murmur` blocks)

The same line ("The wind is getting up by noon. Twelve jars, then home?") said by a grown person of each city
(`TalkTests.EachCitysMurmurHasItsOwnRhythm`): the hagglers of the lashed hulks fastest (0.16 s a beat), the bone city's
echo slowest (0.50 s, with two soft beats of echo first), the cliff city loudest (0.88), the giant's back the most
hushed (0.24) and lifting at every sentence's end, the salt city pausing after each number, the stilt city's second
half of each sentence softer.

| City | Beats | Seconds | A beat | Pitch | Loud |
|---|---:|---:|---:|---:|---:|
| bone | 14 | 7.06 | 0.504 | -5.3 | 0.41 |
| cap | 12 | 3.66 | 0.305 | +0.6 | 0.32 |
| chalk | 12 | 5.13 | 0.428 | -2.2 | 0.39 |
| cone | 12 | 4.69 | 0.391 | +0.3 | 0.59 |
| giant | 12 | 3.43 | 0.286 | +2.9 | 0.24 |
| hulks | 12 | 1.90 | 0.158 | +1.1 | 0.69 |
| rookery | 12 | 4.79 | 0.399 | +2.8 | 0.88 |
| salt | 12 | 3.99 | 0.332 | +0.1 | 0.50 |
| stilt | 12 | 3.77 | 0.314 | 0.0 | 0.34 |

## The owner's answers (2026-11-26) and what was made of them

1. **Starting talk:** "Wave at them": built, above; a look alone gets a nod.
2. **Words in the air:** "Lettering plus a murmur only when far": the lettering only for the player spoken to
   (`TalkSaid.words`), the murmur alone for the rest (`TalkSaid.murmur`).
3. **Voices aloud:** "A wordless murmur per city": `Murmur`, each city's numbers in its `voice.json`.
4. **Time in their mouths:** "The world's own days": as built ("five days by ship").
5. **Unasked:** "Warnings and their job offer": as built, with the wave.
6. **Directions:** two legs, then "ask again at" a landmark: as built; `TalkCityTests` checks that every way longer than
   two legs (877 in the chalk city, 273 on the giant's back) ends so, at the landmark nearest the second leg's end (82 m
   and 36 m from it at the middle, 175 m and 206 m at the most).
7. **Where I live:** only when talked to; a reason now and then as they pass (above).

## Found on the way

- Seed 1's chalk city has 13 lanes (2 homes on them) in a piece no street joins to the rest, 89 m off at the nearest,
  and the giant's 7 (21 homes), 46 m off; a third piece in each (437 and 417 points of street, no home or place) lies
  farther. The talk joins a piece across to the rest at its nearest point within 100 m so every home has a way; the
  plan's own joins (`CityLayouts.JoinEnds`) should join them. Mended by C35: every plan is now one network
  (`docs/design/studies/cities-C30/streets.md`); the talk's own join across stays, and on seed 1's chalk and giant cities it now joins nothing (TalkCityTests:
  the plan's streets in one piece; the giant's 417 points of street farther off are the island's own path to another site,
  beyond the city).
- Most of a city's minor streets and lanes have no name, so the way is often "up the street", "the lane". Naming more of
  them in the plan (C30's names) would make the way read better; the talk already prefers a named street and a landmark.
  Mended by C35: every street and lane is named, and `walk-seed1.md` (made again) gives the way by names.
- A person's name could be a quarter's or a street's (seed 1's chalk city had a Towan and Towan Fields): the talk now
  keeps every name unique in its own town and clear of its places', streets' and neighbours' names.

## What was checked, and what is inferred

Checked by the tests (`TalkTests`, quick; `TalkCityTests`, long) and the tool: the same seed and moment give the same
people and lines; no line of any kind in any of the nine voices is over two sentences, names a button or key, leaves a
slot unfilled or says its voice's `never` words (35,640 lines); every voice says every kind of line; on a town laid by
hand the way is the expected one, and on seed 1's chalk and giant cities every way from two dozen homes to every place
(768 ways) follows the plan's streets, each leg named by the street most of it runs on and joined to the next, and ends
at the place; the far way is the sun's bearing with its seamark and the boat's days; an ask said aloud names every place
and count of the board's ask, its pay, and a time never past its deadline, for thirteen kinds; the talk starts on a
look, is heard by both players near, takes the ask by the token, refuses it by walking off, pays it by the token given
back and ends with a leave-taking; `CityVoices.cs` says what the nine `voice.json` files say. Since K32: a look gets a
nod and no talk, a wave opens and a second ends it, only the player spoken to reads the words, a reason in passing is
a murmur unless close and never repeats to a player within ten minutes, every board ask has a giver of a fitting job
who offers it face to face and pays from the town's chest, and every city's murmur differs from the others.

Inferred, not checked: how the lines read aloud or in the air, how the murmur sounds (only its timing is checked),
whether a 5 m wave and a 90 s reason feel right in play, whether a
crowd of talkers in a market is too much, the frames' fit to each people (they are proposed, like the rest of each
city's voice), and the costs in Unity.

## In play since (#1567, 2026-12-23)

Built for the home village behind `-talk`, from the list above: the hand, the hearing, the words in the air, the murmur, two players, the weather's
sign and the names of islands on the chart. Since #1563 and #1567's second half: two or three people a day ask from their own hand (`docs/design/studies/1563-coins-and-a-hand/`). Not yet: a city's people, barter. One thing differs from the
answer of 2026-11-26: the talk lasts **while the hand is up** and ends when it is lowered, in place of a second wave (`TalkSettings.handHolds`).
Where it is: `unity/Assets/Boat/Scripts/City/Game/CLAUDE.md`. Voices and pictures: branch `films/voices`.

### What a builder with Unity looks at and hears, in order

1. **Compile, and build the scene** (`node tools/make/compile.mjs build`): `Village people` must hold `Talk letters` on `Boat/WordsInAir`; without it nobody talks.
2. **Play with `-people` alone:** nothing may differ from before.
3. **`-people -talk`, alone, by day:** raise an empty hand to somebody standing within 5 m. They turn, greet, say a line or two. Lower it: a farewell.
   *Letters black, or squares:* the font's picture is not reaching the shader. *Letters mirrored or upside down:* `WordsLaid.Stand`.
4. **Stop somebody walking,** and somebody with a basket. Do the feet slide, does anybody jump, do they end where they were going?
5. **The voice:** from their mouth, and in step with it? Walk to 14 m, go behind a hut. Is it too loud beside the fire and the surf (`HumsHeard.Volume`)?
6. **The words** at 2 and 5 m, at noon, at dusk, against the sky, in rain; then with three talking near.
7. **Hold a hand out** toward the dock, then toward an island: is its name on the chart after?
8. **Rain** (or wait for it): nobody running home answers. This is the first time the village knows the weather, so watch that they do go in and come out.
9. **Two players 4 m apart:** both see the same person turn; the second hears and reads nothing; one joining in the middle of a talk sees them standing.
10. **The cost:** `VillagePeople.Update` with 24 near, talking and not; the sums are small but were never timed in the game.
