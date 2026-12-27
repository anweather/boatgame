# #1744: does the village's fire arrive when a crew takes turns at its pot?

**Answer: yes, nearly always, if somebody looks at it now and then and gives it back when the wind gets up. It is lost by crews who leave it out in the
rain or will not put it down in a squall. One alone loses nothing by it: the villagers keep it while she sails.**

The last crossing (home to the Evening Door) sailed in worlds 1 to 4, begun on eight days each: 32 crossings a row, 37 minutes of play each, every one with a
squall in it. The sea, the wind, the rain and the ship's speed are the whole voyage's own (`core/Islands/Voyage/VoyageSea.cs`), and the pot goes by the game's own rules
(`PotAboard`, `EmberPot`). The program plays only this crossing, not the whole story up to it.

| friends | look at it | in a squall | it arrives | in the crew's hands | breaths | times taken | crossings with a squall | short of a hand in it | min short, where short | crossing, min |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | often | give it back | 32 | 12 % | 1.6 | 2.8 | 32 | 0 | 0.0 | 37 |
| 1 | often | hold on to it | 32 | 36 % | 5.6 | 2.3 | 32 | 32 | 9.1 | 37 |
| 1 | now and then | give it back | 32 | 12 % | 1.2 | 2.8 | 32 | 0 | 0.0 | 37 |
| 1 | now and then | hold on to it | 28 | 35 % | 3.7 | 2.3 | 32 | 32 | 9.0 | 37 |
| 1 | seldom | give it back | 31 | 12 % | 1.1 | 2.8 | 32 | 0 | 0.0 | 37 |
| 1 | seldom | hold on to it | 9 | 28 % | 0.8 | 1.8 | 32 | 32 | 6.8 | 37 |
| 2 | often | give it back | 32 | 31 % | 4.6 | 5.8 | 32 | 0 | 0.0 | 37 |
| 2 | often | hold on to it | 32 | 75 % | 11.6 | 5.2 | 32 | 32 | 16.7 | 37 |
| 2 | now and then | give it back | 32 | 31 % | 3.8 | 5.8 | 32 | 0 | 0.0 | 37 |
| 2 | now and then | hold on to it | 23 | 67 % | 8.1 | 4.5 | 32 | 32 | 14.6 | 37 |
| 2 | seldom | give it back | 29 | 30 % | 2.8 | 5.5 | 32 | 0 | 0.0 | 37 |
| 2 | seldom | hold on to it | 1 | 36 % | 0.7 | 2.2 | 32 | 32 | 7.8 | 37 |
| 4 | often | give it back | 32 | 99 % | 14.8 | 7.0 | 32 | 0 | 0.0 | 37 |
| 4 | often | hold on to it | 32 | 99 % | 14.8 | 7.0 | 32 | 0 | 0.0 | 37 |
| 4 | now and then | give it back | 28 | 99 % | 12.7 | 7.0 | 32 | 0 | 0.0 | 37 |
| 4 | now and then | hold on to it | 28 | 99 % | 12.7 | 7.0 | 32 | 0 | 0.0 | 37 |
| 4 | seldom | give it back | 1 | 99 % | 2.7 | 7.0 | 32 | 0 | 0.0 | 37 |
| 4 | seldom | hold on to it | 1 | 99 % | 2.7 | 7.0 | 32 | 0 | 0.0 | 37 |

- **often, now and then, seldom:** every minute, every two and a half, every seven or so. All but the last go below with it after 20 s of rain.
- **short of a hand:** a strong wind asks for two (wheel, sails), a storm for three (and one to bail). Holding the pot takes both of somebody's hands.
- **times taken** counts each time the pot comes into a player's hands. Turns are four minutes.

## What it says

1. **One alone can do both.** She holds it for some four minutes and a half in fair weather and gives it back. It arrived in 31 or 32 of 32 crossings.
2. **Two are the ones who must choose.** Any squall wants both of them. Giving it back costs nothing. Holding on leaves them a hand short for 8 to 17 minutes, and at worst it arrives once in 32.
3. **Four never have to choose, and so can lose it by not looking.** It is in their hands all the way. Looked at now and then it arrives in 28 of 32, seldom in 1.
4. **It is no chore.** 12 to 15 breaths for four friends in 37 minutes, 4 or 5 for two.

## What changed because of it

In the first round four friends who looked now and then brought it over in only 14 of 32, and those who looked seldom never did. Since then a breath gives 0.4 of its life and not 0.26,
spray takes half as much, and **somebody sitting near says once that it is going grey**, in time to do something about it.

## Not measured

The crews are guesses with fixed habits, not people. Falls into the sea and a sea over the deck are in the rules and their tests, and not in this table.
Whether anybody minds is not in it either: that is the table game and the walking page of #1744, which nobody has played.

`dotnet run --project core/Experiments/E1744 -c Release`, a minute and a half.
