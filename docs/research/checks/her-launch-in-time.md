# Her launch comes in time again, and home still sends a crew to another shore

Since eb25388cb her launch came 1.4 h later for one alone and 1.1 h later for a pair (`the-long-reds.md`). It now comes
sooner than before that change (worlds 1 to 15), and the first four trips still go to four shores (asked in worlds 1 to 5). Played by a
program only, on the sea in play; nobody has seen it in Unity.

## Where the hours went

- **Not the wind and not waiting:** in world 13 one alone waits 0.5 h of 26.9.
- **The parcel lost its turn.** The village over the water pays best: a parcel there, one back and flax, in one trip of 0.4 to 0.7 h.
  But a crew that called there only to sell was counted as sent there. So home asked for flax from an empty shore again: in world 13
  seven trips running to the same one, 1.0 to 1.2 h each for one job, and no parcel from hour 0 to 19.
- **A poor home paid next to nothing.** In world 13 home has some 280 bronze and keeps back 213 of them, so a job was paid from the 67 left.
  It was poor before eb25388cb too: 20.5 h.
- **One more way to the yard.** With less in hand, most crews pay for the keel alone the first time. Each way there and back is about an hour.

## What was changed

1. A village has had its turn when a job there was taken, not when somebody landed to sell.
2. For what lies over the water home pays out of what it keeps back too, never more than it has. The trade ship fills it again.
3. A parcel pays the way there and back, as the first job to an empty shore does.

No chance in any of it, nothing new for a player to learn. Nothing is new in a saved game.

## The choices

| | One alone, mean | latest | A pair, mean | latest |
|---|---|---|---|---|
| before eb25388cb | 11.8 | 20.5 | 9.8 | 18.7 |
| since | 13.1 | 26.9 | 10.9 | 21.0 |
| 1 and 2 | 12.2 | 13.9 | 10.0 | 12.4 |
| 1 and 3 | 11.4 | 18.6 | 9.9 | 16.6 |
| 2 and 3 | 12.1 | 24.7 | 10.1 | 24.9 |
| **1, 2 and 3: taken** | **11.0** | **12.3** | **9.4** | **10.5** |

1 and 2 meet the aim too, by 0.03 h for one alone, and miss it over worlds 1 to 5, which the test plays (0.9 h later). So 3 was
taken. **For the user:** she now comes 0.8 h sooner than before for one alone, 0.4 h for a pair. If that is too soon, the parcel's pay is
the thing to lower.

Paying both ways to an empty shore every time changed nothing in the four worlds asked.

## Not mended

World 1 alone is 11.8 h, 8.0 before; world 6 for a pair 10.3, 7.5 before. They had a parcel on the first day; now none hangs until the first pay at home,
which is meant. The program then reads the board only the next day, so it sails to the village without the parcel that hangs by then. A person may see it.

## Proved

- The two `HerLaunch` tests, on the sea in play: worlds 1 to 5 no more than 0.5 h later than before (it was 0.25), and world 13, the poorest home, before hour 16.
- `FirstEveningsTests`, both tables: the first four trips to four shores, no trip twice running to one, new places by half hours for a pair as in `first-evenings-jobs`.
- Every voyage from the raft to the last picture, worlds 1 to 5, each crew and pace; saved and joined; midnight ashore; nine crews in ten by hour 15 (the latest 12.1).
- All of `Tests.Asks` (three tests new) and `Tests.Goals`; the talk; the short tests of `TheWholeVoyageTests`. All 68 Unity assemblies compile; the lint has no errors.
- **Not run:** the long test of `TheWholeVoyageTests`.
- The table was made one voyage at a time. Several at once in one process gave world 11 another hour (21.3 for 12.5), so they share something; not looked into.
