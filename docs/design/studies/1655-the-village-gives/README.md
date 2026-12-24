# The slowest crews get their ship (#1655)

The village lays a cloth with small coins in it on the ask board, and whoever it gave to the wright trusts. Behind `-trade` and `-somebody-knows`, with
`-home-village-made`. Rules: `VillageGift` and `Shipyard` (`Scripts/Goals/`). In play: `VillageGiftInPlay` (`Scripts/City/Game/`).

![the cloth on the board](board-3m.jpg)
![the cloth close by](cloth-close.jpg)

Both pictures are the game's own shapes on world 1's own board, in flat colours by a plain drawing: not the game's light, and not Unity.

## What held them

Eighteen of 120 crews had no ship after 15 hours. By the fifth evening they had earned as much as the others (2,187 bronze's worth in the middle, the others
2,157). Two things held them.

- **Far from home nobody has coins.** Villages there pay in timber, hides and pearls that a raft cannot carry or nobody buys. One crew earned nearly 9,000 bronze's
  worth in eight evenings and never ended one with more than 301 in hand.
- **Nothing called them back.** Ten of the eighteen held the price of the next piece at the end of the fifth evening. One held 1,800 bronze for nine evenings and
  never sailed for the city.

So coins alone would not mend it. The gift does because it lies **at home**: it brings them back to where work is paid in coins, and from there to the yard.

## The rule

1. No keel after 45 days of the world's clock (about seven hours of play), or no next piece for 12: one evening a cloth hangs on the board, five bronze from each of
   the 24, 120 in all, out of the village's chest. Twice in a game at most, and no second before a piece has been paid for since the first.
2. Wherever the crew lands, people have heard of it and say so in their own way. By the fire somebody says why, in six words, once.
3. Whoever took it is vouched for. When they cannot pay for the next piece, the wright begins it on their word and says what she wants for it. One piece at a
   time. A debt does not hold the launch.

Forty of the 120 crews are given one, eleven of them twice. Of the quickest forty one is, and none of those has her ship any sooner.

## The numbers: 120 crews, 20 worlds, ten evenings

| | Before | The village gives | The wright trusts | **Both** |
|---|---|---|---|---|
| the middle crew's ship, hours | 7.6 | 7.6 | 7.6 | **7.6** |
| the quickest fifth, hours, their mean | 4.35 | 4.35 | 4.35 | **4.35** |
| the slowest tenth come after, hours | 27.5 | 12.3 | 25.6 | **12.2** |
| crews later than 15 hours, or never | 18 | 5 | 18 | **4** |
| evenings worth playing, of 100 | 78 | 81 | 79 | **82** |
| those before the ship | 60 | 66 | 59 | **67** |

The slowest ten, one by one (hours to the ship; "never": not in 30 hours):

| World | Crew | Before | Now | The cloth lay there at hour | Pieces begun on their word |
|---|---|---|---|---|---|
| 1 | careful, alone | never | 8.1 | 6.4 | 2 |
| 1 | wandering, alone | never | 10.2 | 7.2 | 2 |
| 10 | wandering, alone | never | 13.1 | 7.2, 9.9 | 3 |
| 11 | greedy, two | never | 13.1 | 8.2 | 1 |
| 11 | greedy, alone | never | 12.3 | 8.3 | 0 |
| 17 | careful, two | never | 9.7 | 6.7 | 2 |
| 10 | careful, alone | 29.8 | 10.1 | 7.8 | 2 |
| 2 | careful, two | 29.3 | 17.9 | 6.3, 11.0 | 3 |
| 13 | greedy, alone | 28.6 | 12.2 | 7.6 | 0 |
| 1 | careful, two | 28.5 | 10.5 | 8.3, 10.3 | 1 |

**What is not reached:** no crew later than 15 hours. Four are, all in world 2. The city lies 23 km from home there and storms turn a raft back again and again;
one trip home for the cloth cost eight hours. Every setting tried changed which of the four were late, and none brought them all in.

## Tried and not taken

- **What they bring counts**, as a tally: a quarter of the worth of pay left behind, good at the yard. It mends the greedy crews best, but everybody meets it: the middle
  crew's ship comes after 6.7 hours, not 7.6, and ten crews are still late. With a find from each shore told of as well, in an earlier try, 6.1 hours.
- **The wright trusts them, alone.** By itself it helps nobody: 18 are late, as before. They have to come to the yard first, and that was what they did not do.
- **The village gives, alone.** Nearly as good: five late, not four. The wright's trust takes up to two and a half hours more off nineteen crews, and four off one.
- **All three:** no better than the two, on the six worlds it was played on.
- **A gift told of only near home,** or fetched only when home is near: it does not reach those it is for.
- **One gift, not two:** better for two crews of world 2, worse for two others.

## How far to trust it

- **It rests on one guess:** a crew that hears of a cloth goes home for it, and one that owes the wright, or has the village's coins, goes to the yard as soon as it can pay.
- In the study 14 of the 120 never pay the last debt: once the ship is theirs, its crews care for nothing but new shores.
- The village's 120 bronze is a seventh of what its chest begins with. Its own board pays a little less for some days after.

## Running it

```sh
dotnet build -c Release core/Experiments/SecondEvenings
S=core/Experiments/SecondEvenings/bin/Release/net8.0/second-evenings.dll
for k in 1 2 3 4; do DOTNET_PROCESSOR_COUNT=1 dotnet $S keep .cache/second $k 20 4 3,12 & done; wait
dotnet $S kept .cache/second 1 20 3,12
DOTNET_PROCESSOR_COUNT=1 dotnet $S keep .cache/second 1 1 1 gift8_first45_next12_trust1
```

Rule 3 is the game without the gift, 12 with it. A rule can be spelt out as in the last line: `gift` coins from each, `first` and `next` days, `most` gifts, `trust`,
`tally` thousandths, `worth` and `standing` a find.
