# The first evenings, played in code

**Since found:** the boats' speeds here are from before they were made twice as fast (B362), so passages are about twice too long and
crews see too little in an evening. See [the evenings to the ship](../evenings-to-the-ship/README.md).

**The question:** what do a crew's first three hours look like, and where do they go wrong?

**How:** `core/Experiments/FirstEvenings/` plays a careful, a greedy and a wandering crew, each as two players and as
one alone, on seeds 1 to 200: 1,200 evenings. Each starts wrecked on the cay and plays three hours by the player's
clock, on the seed's own islands, people, city and weather.

- One evening, minute by minute: [evening-seed3-careful-two.md](evening-seed3-careful-two.md).
- Every count, by kind of crew: [counts.md](counts.md).

## Mended since (#1640 to #1643, 2026-12-23)

Everything below this section is the game as it was on 2026-12-22. Four of its faults are mended, and the same 1,200
evenings were played again after each, every mend on top of the one before:

| | before | a storm stops the hurry (#1640) | only asks a crew can do (#1641) | not what its stall sells (#1642) |
|---|---|---|---|---|
| storms that did not stop the hurry | 274 of 274 | 75 of 244 | 41 of 158 | 36 of 161 |
| the player's minutes from first sign to rain, the middle storm | 4.0 | 14.0 | 14.0 | 13.8 |
| asks that could not be done when offered | 18% | 18% | 4% | 4% |
| fetches the asker's own stall could meet | 30% | 30% | 33% | none |
| earned, bronze and goods at their worth | 331 | 329 | 394 | 373 |
| spent on goods for asks, an evening | 12.0 | 11.8 | 11.8 | 1.8 |
| coins held at the end | 174 | 174 | 191 | 192 |
| the canoe: evenings (middle minute of those) | 81% (113) | 80% (113) | 84% (115) | 83% (114) |
| the first big buy, the middle of all evenings (minute) | 125 | 125 | 123 | 123 |
| one ask three times or more | 49% | 48% | 59% | 59% |
| an hour or more with the coins for the next thing, not to be bought | 80% | 80% | 94% | 93% |

- The hunts' beasts (#1643) change no evening: hunts are off the boards until there is a way to hunt.
- The canoe's middle minute counts only the evenings it came in, so it rises as slower crews reach it too; the first big
  buy counts every evening, one without a canoe last.
- **Worse than before:** the same ask again (49% to 59%), and coins with nothing to spend them on (80% to 93%). Both were
  expected: there are fewer kinds of ask, and crews reach a canoe's price sooner while the village still has no timber.

## A typical first evening

1. The raft is built, you cross to the village, and read its first board after about 25 minutes.
2. You fish and gather off the village's own shore for about 37 bronze a job, then sail 14 minutes to one island and
   14 back for one errand.
3. After an hour you have the coins for a canoe, but the village has no timber or resin left, so it is another half hour
   to the forest island and back.
4. The canoe comes at about 1:50, in four evenings of five. By then the village pays about 10 bronze a job, or only goods.
5. You end with 174 bronze, seven paid jobs, three islands landed on besides the cay and the village, and no ship.

## How often each thing goes wrong

| What | How often |
|---|---|
| A storm that did not stop the hurried passage before its rain | 276 of 276 storms |
| An hour or more with the coins for the next thing, which could not be bought | 80% of evenings |
| Asks that could not be done when offered | 18% of 33,838; at least one on the first board in 82% of evenings |
| The same ask three times or more | 49% of evenings |
| An hour with no new island sighted or landed on | 68% of evenings |
| An hour with nothing new at all (island, boat, storm, village work, kind of ask) | 14% of evenings |
| Ten minutes or more with nothing worth doing | 4% of evenings; 2% of boards gave nothing to an empty-handed crew |
| The ship in the first hour | never |
| The ship ordered within three hours | never; the middle crew holds 29% of its coins and no standing at the city |
| A storm with under a minute between its first sign and its rain | 4 of 276 |
| A gale with under a minute of strong wind before it | 7 of 12 |

The ship was never meant to come in three hours: K29 asks for it to be ordered at 5 to 9.

## The three worst, and their mends

Each mend was played on the same 1,200 evenings with nothing else changed.

### 1. A storm never stops a hurried passage (a fault in the game)

A storm's first signs are meant to drop the hurry to the common pace (C70, "only real dangers"). They never do.
`HurryWatch.Signs` asks `kind == Storms.Weather`, but `WeatherKinds` makes its own `Overhead` object, so the two are
never the same one. Every storm is told as an ordinary sign and the hurry runs on. `Passage.SignsAt` has the same line,
which is why C70's table shows no storm stops. `CityPassage.Film` has it too.

**Mend:** compare the kinds by name or type, or have `Storms.Weather` return the listed one. It is one line in each place.

| | before | after |
|---|---|---|
| storms that did not stop the hurry | 276 of 276 | 75 of 245 |
| the player's minutes from first sign to rain, the middle storm | 4 | 14 |

Of the 75 left, 50 were due at the boat's own place under two minutes before the rain, or not at all: she sailed under it.
The other 25 had been due there earlier, probably before she set out or on a stretch she had left; I did not trace them.

All 276 were light showers, so no boat was harmed. Further out, the same fault would meet worse storms.

### 2. Coins pile up, while the village runs dry

The village starts with about a week of timber and resin, gets no more, and has too little for a canoe when the crew has
its coins. It pays asks only from what it holds above its reserve (K28), and nothing brings coins in, so its pay falls
from 37 bronze in the first hour to 10 in the third. Only 11% of what a crew earns is spent on boats, repairs and the
village's works.

**Mend A:** the village sets aside the first canoe's 2 timber and 5 resin, and sells them with it at their worth.
**Mend B:** one trade ship sails between the city and the village from the start, not only after the dredged quay.

| | before | A | B | both |
|---|---|---|---|---|
| evenings with an hour of coins and nothing they buy | 80% | 49% | 79% | 54% |
| the village's pay for an ask, third hour | 10 | 4 | 71 | 68 |
| the canoe: evenings (middle minute) | 81% (113) | 75% (90) | 85% (109) | 74% (88) |
| coins held at the end | 174 | 193 | 259 | 313 |

- **A is the mend for the pile-up.** Its price: the canoe costs 54 bronze more, so some crews never reach it. It also takes
  away the first voyage D34 wants (the forest island for its timber).
- **B mends the village's pay, not the pile-up.** Crews then hold more, so it needs something to spend on.
- B was not run against K28's hundred-day targets. Do that before taking it.

### 3. The board asks for what cannot be done, and asks it again

- **Nothing in the game does it yet:** raising from a wreck, driving off a beast. 6% of all asks.
- **Riding out a storm** was read as ship's work, as `PlayedCrew` reads it. 3%.
- **Races:** 59% are lost before they start. Their time is set by a 1.7 m/s raft with 15% to spare, and it runs from the
  start of the day, not from when the race is taken.
- **Too far or too heavy** for the raft: the rest.

**Mend:** leave out those three kinds until they can be done, keep the first three asks within the boat's reach, give a
race twice the fair time, and pass over an ask hung in the last three days.

| | before | after |
|---|---|---|
| asks that could not be done | 18% | 5% |
| evenings one ask came three times | 49% | 22% |
| evenings the canoe came | 81% | 67% |

**The price is real:** with fewer easy jobs repeated, crews earn no more and fewer reach the canoe. Three-day spacing
causes that. Without it, "nothing undoable, nothing out of reach" gives 6% undoable and 85% canoes, but one ask three
times in 59% of evenings. **Take that part first.**

### All three together

The canoe comes in 87% of evenings at 1:26. Asks that cannot be done fall to 4%, and one ask three times to 17%. An hour
of unspendable coins falls to 67% of evenings, not further.

## Not mended: an hour with no new island

This happens in 68% of evenings, and nothing tried moved it far:

| Tried | Evenings |
|---|---|
| The hurry easing for land at half the distance (passages 14 to 11 minutes) | 61% |
| One ask near by, not three | 64% |
| Jobs on the asker's own shore paying half | 66% |
| The first ask always leading somewhere new | 69% |

A raft's errand takes about half an hour of sailing there and back, and it is paid only at home.

## Other things found

- **A village can be sold its own goods.** 30% of fetch asks could be met by buying the thing at the asker's own market.
- **Some hunt asks name a beast its island does not have:** the spore stalker, the glass scorpion and the giant itself are in
  `Biomes` but not among the island's animals in `Natures`, so they have no warning sign.
- **`Goods.Of` is not safe on two threads** as it fills its table. Only a tool that runs crews side by side meets this.

## Rules the loop still lacks, and the reading taken

| No rule for | Read as |
|---|---|
| raising from a wreck, hunting | cannot be done |
| what a storm does to a boat in the loop | as `PlayedCrew`: middling and great ones hole the raft or part a line; showers only wet |
| losing the boat | never happens |
| where a fetched good is found (the ask does not say) | the asker tells you |
| how long charting takes | the loop prototype's: 1.2 times the way round, at the boat's pace |
| whether people take or pay asks while asleep | they do; 17% of calls came in their sleeping hours |
| how much lies on a wild shore to pick and sell | crews gather only for asks and the canoe |
| sighting land at night | not by night |
| which made islands have people who trade | those whose sites hold a city, village, farmstead or hermit |
| building the raft | 8 minutes for two, 14 alone (a guess) |

## How far to trust it

- **From the game's own code:** the boards, pay, prices, stocks, food, boats' costs, weather, storms, hurry and sight.
- **Boats' pace:** C70's measured speeds in the wind of the place and hour, or the oars' if quicker.
- **Minutes ashore:** `CrewPace`'s, with gathering and fishing halved for two players.
- **Mine:** the three kinds of crew and what they choose by (`Temper.cs`). Another idea of a sensible player moves the
  percentages. The storm fault, the village's empty purse and the undoable asks do not depend on it.
- **Left out:** islands past 26 km, lightning, whirlpools, reefs, creatures and hired hands. Wind is read every 4 minutes
  and storms every 2, of the world's time.
- Every evening checks that no coin was made or lost.

## Running it

.NET 8, from the repository's root:

```sh
dotnet build -c Release core/Experiments/FirstEvenings
R=core/Experiments/FirstEvenings/bin/Release/net8.0/first-evenings.dll
dotnet $R worlds 1 200
dotnet $R evening 3 careful 2
for k in 1 2 3 4; do dotnet $R keep .cache/evenings $k 200 4 & done; wait
dotnet $R kept .cache/evenings 1 200
```

`worlds` lays each seed's islands once (about 40 minutes on 4 cores). `keep` plays every set of rules still untried in the game (10; about an
hour on 4 cores), or with a 1 at its end only the game as it is (about 7 minutes).
A stopped run goes on where it was.
