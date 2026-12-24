# A better mix of weather

**Asked (2026-12-23):** less fog, a fair opening on every seed, and what the user needs to choose a day's length. It follows
`../skies-of-an-evening/README.md`, which found the fog and the grey opening. Built: `fogDays` 3 and the fair start
(`FairStart`, `unity/docs/weather-and-storms.md`). Not built: anything about the day's length.

**How:** the study's own program, 1,200 first evenings of three hours on 200 seeds, before and after; the day's lengths on
40 of those seeds (240 evenings each). The crews are the program's guesses. No picture was drawn and Unity was not opened.

## An evening's sky

| Share of a first evening | The study | This branch before | Now |
|---|---|---|---|
| grey, fog or rain | 36.3% | 36.2% | 15.1% |
| the same, of the daylight | 45.2% | 45.2% | 19.5% |
| fog | 13.9% | 13.9% | 6.6% |
| rain | 4.2% | 4.3% | 1.5% |
| broken overcast | 21.6% | 21.6% | 22.3% |
| open sky, day and night | 42.1% | 42.2% | 62.6% |
| day, fair with heaped clouds | 13.5% | 13.5% | 25.4% |
| fog by day | 12.5% | 12.6% | 6.2% |
| day, all grey | 9.8% | 9.6% | 3.0% |
| night | 41.9% | 42.0% | 42.1% |
| a middling or great storm within 30 km | 11.5% | 11.5% | 19.5% |
| the sky changes kind, times an hour | 26.6 | 26.6 | 25.0 |

- **Fog:** 12 minutes an evening, 25 before. Every evening still has some. Three evenings running (the same first evening
  played again on the weather 21 and 42 days on, 240 crews), all met a fog of two played minutes or more, and 98% one of four.
  The village's bell, the talk of fog and the hurried passage's word of a fog coming follow the fog, so they come about half as often.
- **Rain is now scarce:** under 3 minutes an evening, and one first evening in four has none. The old start's low brought most of it.
- After the first half hour the sky is much as it was: grey, fog or rain 16 to 20% of the time, broken overcast 21 to 29%.

## The first hour

Nobody hurrying. All ten seeds begin the same: blue with heaped clouds, one storm 22 to 23 km off, the wind 1.6 from the
north-east, straight for the village.

| Minutes | Before, seeds 1 to 10 | Now, seeds 1 to 10 |
|---|---|---|
| 0 to 5 | a milky veil, some already grey | blue with heaped clouds, all ten |
| 5 to 10 | all grey | the same; the storm begins to rain and flash |
| 10 to 15 | rain | the same; the raft lands at about 14; night |
| 15 to 30 | all grey | the same; sunrise at 19, the storm thinning from 24 |
| 30 to 40 | broken overcast, then fair | fair until 38 on all ten; the storm gone by 36; fog from 39 on three |
| 40 to 60 | mostly fair, fog at 59 on eight | each its own: fair 45%, broken overcast 45%, fog 11% |

After the landing the village has its island's own breeze as before: off the land from the west at night, onto it by day, level
0.5 to 2.7. `first-hour.txt` has every minute of the ten seeds, `first-hour-before.txt` the same before.

## How long should a day be?

"Slowed" is the sun at a third of its pace for the 15 degrees over the horizon, the rest of the day and the night 1.25 times
as quick, the day's length the same. "In the hand" counts the hurried passages, which run the sun 4 to 8 times as fast. A
sunset here is the sun within 8 degrees of the horizon.

| A day of | A sunset in the hand | Not hurried | The sky changes, an hour | Days an evening | Night | Fog | Rain |
|---|---|---|---|---|---|---|---|
| 20 min, as now | 24 s | 57 s | 25 | 21 | 42% | 6.3% | 1.3% |
| 20 min, slowed | 42 s | 97 s | 27 | 21 | 35% | 6.3% | 1.3% |
| 20 min, slowed 7.5 degrees over and 7.5 under | 64 s | 148 s | 28 | 21 | 35% | 6.3% | 1.3% |
| 30 min | 37 s | 81 s | 19 | 13 | 44% | 5.1% | 0.9% |
| 30 min, slowed | 73 s | 160 s | 20 | 13 | 35% | 5.1% | 0.9% |
| 40 min | 49 s | 106 s | 15 | 10 | 43% | 3.7% | 0.9% |
| 40 min, slowed | 95 s | 209 s | 17 | 10 | 34% | 3.7% | 0.9% |

What else runs by days:

| What | With a day of 30 or 40 minutes | With the sun slowed |
|---|---|---|
| Asks, boards, stalls' prices, wages, food | stay on a 20-minute day (`GameDay`), so a board would change twice in one 40-minute day; move `GameDay` with it and tune the pay again | nothing |
| Fresh fish | keeps 90 minutes, whatever the day | nothing |
| The villagers' and townspeople's day | their hours follow the sky by themselves, but how far they walk in an hour is worked out for a 20-minute day (`PeopleSettings`, `TalkSettings`) and would be wrong | follows the sky; work and sleep keep their hours, dawn and dusk longer |
| Fields: the flax, the loom, the canoe being built | go by the day, so each takes 1.5 or 2 times as many minutes; the first canoe comes later | the same if they keep the clock's hours |
| Storms, calms, fogs | come by the day, so 1.5 or 2 times rarer an evening; divide `stormDays`, `calmDays` and `fogDays` to keep them | the same number, but fog's dawn and the calms' noon are reckoned from an even sun and need the slowed one |
| Sea and land breezes | follow the hour, each blowing longer | dawn's and dusk's longer |
| The quiet start | 30 or 40 minutes, for 20 | nothing |
| The moon | an 8-day month, so 1.5 or 2 times longer: 4 or 5.3 hours of play | the moon must be slowed with the sky's hour, or it drifts against the sun |
| Ice melting | on a 20-minute day (`GameDay`) | nothing |
| Tides | the game has none | |

**Recommendation**

1. Slow the sun and keep the 20-minute day: a sunset you can watch, a shorter night, and no price, board or wage to move.
2. Slow it on both sides of the horizon, 7.5 degrees over and 7.5 under: the same cost, and 64 seconds in the hand for 42.
3. If days still fly past after that, go to 30 minutes, not 40, as a task of its own that moves the list above.

What the trial cannot say: whether low light for a quarter of an evening (it is 9% now) is lovely or too much. Look at it first.

## To run it again

```sh
dotnet build -c Release core/Experiments/FirstEvenings
R=core/Experiments/FirstEvenings/bin/Release/net8.0/first-evenings.dll
dotnet $R opening 1 10 60
dotnet $R opening 1 10 60 fairMinutes=0 fogDays=1
dotnet $R skies .cache/slowed 1 200 5 slowSun=7.5,7.5
python3 docs/research/skies-of-an-evening/kinds.py count .cache/slowed out.json 20
```

`dayMinutes=30` after the numbers sets the day, and the last number `kinds.py` takes is that day's minutes. The slowed sun
moves the light only; the program's crews still plan their sailing by the even one.
