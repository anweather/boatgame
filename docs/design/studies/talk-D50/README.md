# People who speak (D50)

The rules of people speaking, built in plain C# in the core as a new module, `unity/Assets/Boat/Scripts/Talk/` (its
`CLAUDE.md` has its face and every number). This folder holds the proposal for the owner and the walk through seed 1's
chalk city and its giant's city: [walk-seed1.md](walk-seed1.md), written by
`dotnet run --project core/Islands -c Release -- talk 1 docs/design/studies/talk-D50`.

The owner's rule (2026-11-26): city folks and villagers have dialogue and may say where they live; no interface text
("press x to row"); words that fit in the world are fine; show, don't tell; don't overdo the words. And the game's: move,
look, jump and two hands, no new button; the same seed, the same world and the same words; every danger has a warning
sign.

## How talk starts and ends: the scheme, built

1. **Stand near and look.** A person speaks to a player within 3 m who has looked at them for 0.6 s. Several looking: the
   nearest, the lower player number on a tie. The first time in a game day they greet; after that they nod (a
   gesture, no words).
2. **They say what is on their mind**, a line every 3 s while you keep looking: a warning when the weather shows a danger
   (wind rising, a storm, fog), then their ask with its token held out, then what they heard of another place, then
   where they live (once to each player). Then they fall quiet: nothing is said twice to the same player within ten
   minutes.
3. **An open hand held out asks the way.** Holding out an empty hand while looking toward a place (a roof, a sign, the
   quay) asks the way there; pointing at nothing asks the way to the market.
4. **The token is the ask.** While saying their ask, the asker holds out a small thing of their city (a chalk tally, a
   knotted cord, a chip of red glass). Your hand closing on it takes the ask. Walking off while it is still held out
   refuses it, and they put it away with a word. Bring it back with the ask done and give it to them: they thank you and
   say the pay as they pay it.
5. **They speak first when they want something.** A player walking within 12 m hears a warning called out unasked, or
   the person's ask, at most one call every 8 s.
6. **Walking away ends it**: past 6 m, or looking away for 2 s, and they take their leave.
7. **Two players:** everyone within 14 m hears every line. The host decides who is spoken to and sends what was said
   (the person, the kind of line, the moment, the place asked for); each machine makes the same words from that, as the
   seed makes the same people.

**The alternative: a wave.** A person speaks only when a player within call raises an empty open hand at them; unasked,
only a warning; a second wave or walking off ends it. Fewer words heard by chance and nothing said to a player who only
walks past, but the wave is one more thing to learn, and a crowd stays mute until waved at. Not built.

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
- **People in the world:** a figure for each person met near the player (the module has their place by the hour:
  since K31, `Folk.At` and `Folk.Near`, their day walked by the streets, `docs/design/studies/people-K31/README.md`), turned to whoever they speak to, with the voice's gestures (a nod, a hand held flat, the token held out
  in a hand: the token is a loose thing a hand can take, so taking it is the hands' own closing, no new button).
- **Hearing range:** the `Talker` is stepped for people within about 20 m of a player (`callMetres` 12 plus walking room),
  a few times a second; lines heard within `hearMetres` (14 m). Lines are made where they are heard.
- **The words shown with no panel (proposed):** the words appear as lettering in the air by the speaker's head, in the
  world and not on the screen: drawn at the speaker's place, facing the hearer, sized by distance like anything else
  (unreadable past hearing), rising slowly and fading as the next line comes (about 1 s a short sentence, the lettering
  in the city's own hand: chalk-white capitals in the chalk city, letters knotted in cord on the giant's back), never
  pinned to the screen's edge, never with a name tag or a box. A gesture is never written: the body does it.
- **Spoken aloud? (proposed):** not words. A murmur made from numbers in the sound module, in the city's rhythm (the
  chalk city slow and low with pauses, the giant's hushed and rising at each question, the cliff city's short shouts),
  one syllable for each one written, played from the speaker's mouth as the letters rise. Recorded or synthetic speech
  would cost every line in every voice and fight the seed's words.
- **Over the network:** the host steps the talkers and sends a `TalkSaid` as the person (town, index), the kind, the moment,
  the player spoken to and, for the way, the place; the joiners make the words themselves.
- **The weather's sign:** from the weather here and now, as `TalkTowns.Sign` reads it (a storm within 25 km or overhead,
  fog, wind rising by 0.6 of a level in ten minutes, rain, a calm).
- **The journal and the board:** a taken token is `Journal.Take`; the asks a person holds are the board's
  (`AskBoard.For`) given by `Townsfolk.AskerOf`; done and given back, the game pays from the asker's chest (`Journal.Claim`)
  and the talk says it.

## Questions for the owner (my pick first)

1. **Starting talk:** stand near and look (built), or the wave?
2. **Words in the air:** lettering rising by the speaker (proposed), or something else (a speech scroll held up, words
   only on signs and boards)?
3. **Voices aloud:** a wordless murmur in each city's rhythm (proposed), silence, or spoken words?
4. **Time in their mouths:** a game day is 20 minutes of play, so the 27 km to Kepas is "five days by ship". Keep
   counting the world's days (my pick: it is the world's clock, and the asks' deadlines count the same), or speak of
   sailing time in hours of light ("from dawn to dusk")?
5. **How much they say unasked:** a warning and their ask to anyone within 12 m (built); or only a warning, the ask
   only when looked at?
6. **Where I live:** said once to each player when the talk goes quiet (built), or only when asked (an open hand held
   toward the person themself)?
7. **Directions:** at most two legs then "ask again at ..." (built, to keep two sentences), or three legs and longer
   lines?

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
back and ends with a leave-taking; `CityVoices.cs` says what the nine `voice.json` files say.

Inferred, not checked: how the lines read aloud or in the air, whether 3 m and 0.6 s feel right in play, whether a
crowd of talkers in a market is too much, the frames' fit to each people (they are proposed, like the rest of each
city's voice), and the costs in Unity.
