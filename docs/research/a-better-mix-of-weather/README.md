# A better mix of weather

**Asked (2026-12-23):** less fog, a fair opening on every seed, and what the user needs to choose a day's length. It follows
`../skies-of-an-evening/README.md`, which found the fog and the grey opening. Built: `fogDays` 3 and the fair start
(`FairStart`, `unity/docs/weather-and-storms.md`). Not built: anything about the day's length.

**How:** the study's own program, 1,200 first evenings of three hours on 200 seeds, before and after; the day's lengths on
40 of those seeds (240 evenings each). The crews are the program's guesses. No picture was drawn and Unity was not opened.

## A hundred days, before and after (all of it together, 2026-12-23)

33.3 hours of the world's clock, seeds 1 to 5, before (develop) and after (this branch). Hours, in brackets the longest spell in minutes.
A minute has one name, the first that holds: stormy (a storm's rain or its wind), in fog, wet (rain on you), showery (dry, a shower raining within 8 km),
grey, fair. The seeds one by one: `hundred-days-before.md`, `hundred-days-after.md`.

| Where | | stormy | in fog | wet | showery | grey | fair |
|---|---|---|---|---|---|---|---|
| the village | before | 0.0 (0) | 5.0 (11) | 0.7 (9) | 0.0 (0) | 4.4 (50) | 23.2 (75) |
| the village | after | 0.0 (0) | 2.0 (11) | 1.3 (9) | 6.9 (9) | 4.1 (50) | 19.1 (59) |
| 12 km off | before | 0.0 (1) | 16.8 (102) | 0.7 (9) | 0.0 (0) | 4.3 (41) | 11.6 (50) |
| 12 km off | after | 0.1 (3) | 7.9 (44) | 1.2 (9) | 5.2 (9) | 4.2 (52) | 14.7 (40) |
| 40 km off | before | 2.0 (14) | 6.0 (13) | 0.7 (9) | 0.0 (0) | 11.1 (60) | 13.7 (66) |
| 40 km off | after | 2.8 (17) | 3.0 (12) | 1.3 (9) | 5.7 (8) | 8.8 (48) | 11.7 (53) |
| everywhere | before | 0.7 (14) | 9.3 (102) | 0.7 (9) | 0.0 (0) | 6.6 (60) | 16.2 (75) |
| everywhere | after | 1.0 (17) | 4.3 (44) | 1.3 (9) | 6.0 (9) | 5.7 (52) | 15.2 (59) |

- "12 km off" is north of home, where fogs lie longer the nearer the ice (`Fog.Deep`): half the time in fog before, a quarter now.
- **Fog in the first 600 minutes:** standing at those three places 165.7 minutes before and 80.9 now; along the voyages of 30 played crews 95 and 46; of the
  180 minutes they play, 25 and 11. Every count halves, so where this week's count says 73, the old rule would give about 150.

**The first three evenings of a new world** (12 worlds, 12 km off home; an evening is 420 minutes of the clock, as the hurried passages make it):

| | | stormy | in fog | wet | showery | grey | fair | worlds with a storm |
|---|---|---|---|---|---|---|---|---|
| the first half hour | before | 0.0% | 0.0% | 16.7% | 0.0% | 54.2% | 29.2% | 0 |
| the first half hour | after | 0.0% | 0.0% | 0.0% | 0.0% | 0.0% | 100.0% | 0 |
| the first evening | before | 0.0% | 50.4% | 2.3% | 0.0% | 15.6% | 31.7% | 2 |
| the first evening | after | 0.5% | 26.1% | 2.7% | 14.0% | 12.0% | 44.8% | 4 |
| the second | before | 0.1% | 51.4% | 1.2% | 0.0% | 12.6% | 34.6% | 2 |
| the second | after | 0.6% | 24.3% | 2.7% | 14.8% | 13.7% | 44.0% | 3 |
| the third | before | 0.1% | 51.5% | 2.0% | 0.0% | 11.3% | 35.0% | 2 |
| the third | after | 0.6% | 23.2% | 4.3% | 16.0% | 13.4% | 42.6% | 4 |

To count again: `dotnet run --project core/Experiments/WeatherDays -c Release -- 100 5` (`evenings 12`; settings by name, `fogDays=1`).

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

## Showers (`Showers`, on; `-showers 0` takes them away)

240 first evenings of three hours, on 40 worlds, by the study's own meter (`shares-*.json`):

| | Before | With showers |
|---|---|---|
| rain | 1.3% | 3.2% |
| evenings with no rain | 29.6% | 0.8% |
| all grey, without rain or fog | 6.3% | 6.2% |
| grey, fog or rain together | 13.8% | 15.6% |
| fog | 6.3% | 6.3% |
| night | 42.2% | 42.2% |
| the sun within 8 degrees of the horizon | 9.3% | 9.3% |
| a sunset in the hand | 24 s | 24 s |
| the same, not hurried | 57 s | 57 s |

- "Grey, fog or rain" goes up by the rain itself. The sky all grey without rain does not.
- Each shower: 2 to 5 minutes, 80 s of it coming on and 80 s going off, 1.8 to 3 km wide, drifting 8 m/s. Its cloud stands
  tall a minute or more before the first drop.
- **How long one sees it come:** a shower drifts only 1 to 2.4 km while it rains, so a crew under its path sees the rain itself coming
  for anything from no time to about four minutes, after a minute or two of its cloud growing. From the side one sees all of it.
- **How thick they stand:** for 3% of an evening, about a tenth of the sea has rain on it in the middle of a showery afternoon, so
  one often sees several. Fewer is `-showers 0.4`, at about half the rain.
- A day is 20 minutes, so a long shower that begins at 14 h ends in the evening light.

### Found by looking

- The sky's shader reads a front's rain up to 7 km off its true place (a wide front hides it). A small shower drawn that way had its
  cloud in one place and its rain in another. The cloud map now carries it as a small dark cloud with rain under it
  (`WeatherMapBake.Drawn`); the sea's waves read the map without it, so it raises no storm sea.
- Its veil is still thin near noon. A heavier one is a number in the shader (`RainShaft`), to be judged in Unity.

### A rainbow

There is one in the game, in the waterfall's mist (`FallsMist.shader`), and none at sea. What it takes: in `RainWithin`
(`SkyCommon.hlsl`), where the ray goes through rain the sun reaches, add a band 40 to 42.5 degrees from the point straight away from
the sun, red outside, times the sun's share through the cloud there and how low it is (none over 42 degrees up). Two dot products a
step; no texture. Issues #1528 and #1529 ask for it.

## To run it again

```sh
dotnet build -c Release core/Experiments/FirstEvenings
R=core/Experiments/FirstEvenings/bin/Release/net8.0/first-evenings.dll
dotnet $R opening 1 10 60
dotnet $R opening 1 10 60 fairMinutes=0 fogDays=1
python3 docs/research/skies-of-an-evening/kinds.py count .cache/slowed out.json 20
```

`dayMinutes=30` after the numbers sets the day, and the last number `kinds.py` takes is that day's minutes. The slowed sun
moves the light only; the program's crews still plan their sailing by the even one.
