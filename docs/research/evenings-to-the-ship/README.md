# The evenings from the raft to the ship, played in code

> **Built since:** the mends of #1654 to #1658 are the game's own rules, and these crews have played again on them: [built.md](built.md).
> What follows is the way as it was before.

**The question:** with a raft and no canoe, does the way to the ship hold up over the 5 to 9 hours it is meant to take
(D25, D34, K29), and is every evening of it worth playing?

**The answer: no.** The middle crew orders the ship after 12 hours, in the fourth or fifth evening. The first two evenings are good. The
rest is mostly one job: carrying ten logs, two at a time.

**How:** the first study's crews (`docs/research/first-evenings/`) played on in evenings of three hours until the ship was ordered
or ten evenings had passed. There are six crews a seed: careful, greedy and wandering, each as two players and as one. Of seeds 1 to 200 one has
no city within 26 km and is left out, so 1,194 crews played.

- One crew's whole way in plain words: [one-crews-way.md](one-crews-way.md), and its log: [way-seed5-careful-two.md](way-seed5-careful-two.md).
- Every count: [counts.md](counts.md).

## The first study's raft was too slow

It read the boats' speeds from a table made on 28 November (C70). On 30 November every boat was made about twice as fast (B362). I
measured the raft again in the game's own sailing code and used that.

With the old speeds, the middle crew needs 15.1 hours instead of 12.0, and the voyage to the city takes 62 minutes instead of 35. The first
study's passages, 14 minutes in the middle, are therefore too long, and its counts of islands and jobs an evening too low. Its storm fault,
undoable asks and empty village purse do not depend on the speed.

## The way as it is

| Evening | Crews that play it whole | New things | Longest stretch with nothing new | Worth playing | What it is |
|---|---|---|---|---|---|
| 1 | 100% | 15 | 45 min | 97% | the village's waters: five islands, ten jobs |
| 2 | 92% | 5 | 72 min | 69% | the crossing to the city, and good pay there |
| 3 | 76% | 2 | 101 min | 35% | the price in hand; the first logs |
| 4 | 50% | 2 | 122 min | 25% | logs |
| 5 | 29% | 1 | 134 min | 17% | logs |
| 6 to 10 | 18% down to 6% | 1, then 0 | 127 min to all of it | 15% down to 4% | logs, or a crew that is stuck |

"Worth playing" is my own test: at least two different kinds of new thing, and no 90 minutes without any. A new thing is an island
landed on or sighted, a kind of job, a first storm, a thing for the raft, a piece of the ship.

## What was counted

| | |
|---|---|
| Hours to the ship, the middle crew (a tenth to nine tenths) | 12.0 (6.5 to 23.3) |
| The same by seed, each seed's middle crew | 12.0 (7.5 to 18.3) |
| Ordered in 5 to 9 hours / sooner / later or never | 21% / 4% / 76% |
| Never in ten evenings | 6% |
| The last thing missing | timber 80%, coins 9%, standing 7%, sailcloth 2%, resin 2% |
| Hours each was still missing, the middle crew | timber 6.7, standing 6.1, coins 5.8, resin 2.7, sailcloth 0 |
| Hours holding the coins but not the rest | 5.4 (0.1 to 10.5) |
| Longest stretch with nothing new on the whole way | 3.6 hours |

### Why timber

- The ship needs ten logs of 60 kg. The raft's hold is 150 kg, so she carries two.
- The city starts with a week of timber, uses it up and gets no more, as the first study found of the village. It is usually gone by the time a crew arrives.
- The nearest standing timber is 10 km from the city on the middle seed, and up to 22 km.

### The city, and the raft's voyage there

- The city lies 17 km from the village, shore to shore (10 to 22). Every crew sees it in its first half hour, from the hill over the village.
- **By the rules it is out of a raft's reach on 44% of seeds:** no chain of hops of 8 km or less leads there. Those crews dared a longer crossing, 11 km in the middle.
- Crews reach it after 4.1 hours (2.0 to 8.7). 26% do so in the first evening and 76% by the end of the second.
- The voyage takes 35 played minutes (18 to 136), 21 km and six of the game's nights. One voyage in five meets a storm.
- **On 11% of seeds the nearest city builds no ships** (the white grid and the hulks, C37), though D34 says the ship is ordered at the nearest
  city. I let those cities build her. One of the 22 is seed 3.

### Coins, the village and storms

- **What the coins go on:** of about 2,050 earned by the average crew, 560 go to the ship, 270 to food, 90 to goods for jobs and cargo, 60 to the ship's cloth, timber and
  resin, and 35 to the village's works. Until the city there is nothing for the raft to buy.
- **The village does not grow.** One work was raised in 1,194 crews' time. The first, the smokehouse, wants two timber and four salt the
  village has not got. Its people and chest stay as they were. Only the wandering crews try.
- **Storms cost time, hardly ever anything else.** About one an evening, 4,550 in all. 73 harmed the raft, 1.6%. A storm was waited out or run from in about
  a third of evenings, mostly briefly: nine crews in ten wait 16 minutes or less on the whole way. They also ran for shelter
  three times each on average; I did not add up what that cost.
- **22% of the coins jobs pay are for goods the asker's own market sells.** The city pays 110 for cider you buy from it for 8. That is a
  hole in the rules, and it is hiding how slow the honest way is.

## The mends, one at a time

| | Hours to the ship | In 5 to 9 hours (sooner) | Evenings not worth playing, a crew | Worth playing, from the second on |
|---|---|---|---|---|
| as built | 12.0 | 21% (4%) | 1.9 | 37% |
| **the yard sells her timber, resin and cloth at their worth** | **7.2** | **46% (19%)** | **0.9** | 48% |
| **a cargo rack: 420 kg, not 150; 60 bronze** | **9.3** | **42% (5%)** | **1.1** | 49% |
| the first study's mends (storms stop the hurry, no undoable asks) | 10.9 | 26% (8%) | 1.6 | 36% |
| a cargo run to the city, half of it the crew's | 11.4 | 23% (5%) | 1.7 | 39% |
| work at home counts at the city, two jobs for one standing | 11.7 | 23% (5%) | 1.8 | 38% |
| a shelter and a water cask: 14 km hops, not 8; 90 bronze and 6 flax | 11.8 | 23% (3%) | 1.7 | 41% |
| the ship paid for and built in five pieces | 11.9 | 20% (4%) | 1.7 | 44% |
| a leeboard; 40 bronze | 12.0 | 19% (3%) | 1.9 | 37% |
| a steering oar; 30 bronze | 12.3 | 18% (4%) | 1.9 | 38% |
| the loom's woven sail; 12 flax | 12.4 | 19% (3%) | 1.8 | 41% |
| no one asks for what their own market sells | 13.1 | 16% (3%) | 2.3 | 36% |
| a trade ship calls at the village | 15.7 | 14% (2%) | 3.2 | 28% |

I would not read anything into differences of half an hour or less.

- **Sail, steering oar and leeboard do not change how she sails enough to feel.** In a fresh wind the game's woven sail (half as big again) changes her
  speed by -1 to +8%, the leeboard gains up to 8% across the wind and loses as much close to it, and the steering oar gains nothing. A sail worth paying for needs more drive than the game gives it.
- **The rack is nearly free in the water.** With 420 kg aboard she is up to 13% slower in a fresh wind. The 150 kg is a number in `CrewPace`, not something the sea imposes.
- **The shelter does its own job:** crews that must dare open water beyond their reach fall from 44% to 6%, and the voyage from 35 minutes to 26. It does not bring the ship sooner.
- **Building in pieces brings nothing sooner, but halves the longest empty stretch,** from 3.6 hours to 1.9.
- **The trade ship makes it worse here.** I did not trace why. The first study liked it for the village's pay.

## The best together

| | As built | Rack, shelter, five pieces, the crew's own timber | Yard sells, five pieces | The same, with rack and shelter | The same, with the first study's mends and the cargo run |
|---|---|---|---|---|---|
| hours to the ship | 12.0 (6.5 to 23.3) | 9.3 (6.0 to 18.5) | 7.5 (4.4 to 17.8) | 7.8 (4.8 to 17.1) | 6.3 (4.1 to 13.1) |
| in 5 to 9 hours / sooner | 21% / 4% | 42% / 4% | 47% / 16% | 49% / 12% | 51% / 25% |
| evenings not worth playing, a crew | 1.9 | 1.0 | 0.7 | 0.6 | 0.4 |
| evenings worth playing, from the second on | 37% | 54% | 58% | 64% | 62% |
| longest stretch with nothing new, hours | 3.6 | 1.8 | 1.4 | 1.3 | 1.2 |
| last thing missing | timber 80% | timber 74% | coins 63% | coins 59% | standing 65% |

**I would take the fourth: the yard sells, five pieces, rack and shelter.** The fifth has fewer dull evenings, but one crew in four is done before five hours,
which D34 names as a reason to reopen it. It would need a dearer ship.

If the asks for an asker's own goods are closed too, the fourth takes 9.0 hours, with 43% in 5 to 9 and 60% of evenings worth playing. Close that hole
only once the yard sells, and look at the price then.

### What it costs the design

- **The yard selling her goods** takes away what D34 wanted: ten timber brought from home. Keep it as a choice, so a crew that brings its own logs pays less. If you want the voyage
  for timber kept, the second column is the way: two trips, not five.
- **Five pieces** change the price from "whole or not at all" (K17) to parts, with a standing for each, one to five. The slip needs five stages to look at and the save a
  number. With the yard selling, they are laid over about two hours, usually in four visits.
- **Rack and shelter** give the first evening something to save for. They cost about 150 bronze, so the city comes about 20 minutes later. The shelter
  makes "a raft's reach" depend on what she carries, and the asks' own 8 km must follow or stay as it is on purpose.
- **Even so, a tenth of crews need 17 hours or more.** They are nearly all greedy or wandering crews who reach the city after 13 hours, not 4, busy with small jobs elsewhere.
  Nothing tried here calls them there sooner; something that points to the city in the first evening might.

## What I would build

1. **The yard sells the ship's timber, resin and cloth.** One rule and no art. It takes five hours off the way and half the dull evenings.
2. **The ship in five pieces, seen on the slip.** This is what gives evenings two and three something to come back to. It needs art.
3. **The cargo rack, then the shelter, sold at the village.** The rack comes first: it also mends the way if the timber voyages are to stay.

Beside these, decide what happens on the 11% of seeds whose nearest city builds no ships. That one can stop a crew altogether.

## Where a rule was missing, and the reading taken

| No rule for | Read as |
|---|---|
| what a save keeps of the asks, purses and goods (not saved yet) | everything, and the world stands still between evenings |
| whether a raft may sail further than 8 km (an asks' number) | she may, for the city only, once no island on the way is left to try; having done it she can again |
| whether the crew knows of the city and the yard's list | the village tells both; what the city has in stock they learn there |
| when a crew leaves for the city | careful at 300 bronze, greedy 120, wandering 200; or when an hour brings under 60 after the first evening; or after the second |
| where logs lie until there are ten | by the slip, and nobody takes them |
| the ship's sails | cloth from the village, or woven on its loom from flax the crew cuts, 12 a sail |
| what the yard asks for its own goods | their worth, the city's opening stock laid aside |
| prices of the things for the raft, and of each piece | mine (`WayRules.cs`) |

## How far to trust it

- **From the game's own code:** boards, pay, prices, stocks, food, the ship's price, weather, storms and the raft's speeds.
- **Mine:** what a crew chooses. The timber finding is arithmetic and holds for all three kinds of crew. The hours would move with another idea of a sensible player.
- **Some of the 6% that never order are my crews' fault.** On a few seeds they never sight the forest island and do not think to ask for it.
- **Fog is left out,** as planning it took nine tenths of the time. On ten seeds, 12.7 hours without it against 12.9 with.
- Storms are read every 4 minutes of the world's time on a 1 km grid, coarser than the first study's.
- Also left out, as in the first study: lightning, whirlpools, reefs, creatures and hired hands.
- Every crew's play checks that no coin was made or lost.

## Running it

.NET 8, from the repository's root; `.cache/` is not in git.

```sh
dotnet build -c Release core/Experiments/EveningsToTheShip
R=core/Experiments/EveningsToTheShip/bin/Release/net8.0/evenings-to-the-ship.dll
dotnet $R worlds 1 200
dotnet $R way 5 careful 2
for k in 1 2 3 4; do DOTNET_PROCESSOR_COUNT=1 dotnet $R keep .cache/ways $k 200 4 & done; wait
dotnet $R kept .cache/ways 1 200
```

`worlds` takes about 15 minutes on 4 cores and `keep` about 45. `raft` measures the raft's speeds again (`raft-speeds.txt`; delete it first). A number after a
crew picks a rule from `WayRules.Tried`, from 0.
