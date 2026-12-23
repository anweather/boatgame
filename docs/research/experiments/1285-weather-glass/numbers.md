# #1285: the numbers

Made by `dotnet run -c Release --project core/Experiments/E1285 -- docs/research/experiments/1285-weather-glass 240 1,2,3`. The default pace; 16 places of the open sea 25 and 50 km round home, 240 days of the pace (80 hours of play) at each, in each seed's weather; a reading every 30 s. The glass turns 3 degrees to a hPa, and tells when the needle has fallen 2 hPa (6 degrees) in 5 minutes. Minutes are of play.

#1284's nine kept traces read again here: 2349 rows, 28188 numbers, 0 of them different in the last printed digit or more (the pressure at most 0.00 hPa). A low's own pressure, as what goes when it is taken out here, is within 0.006 hPa of #1284's in all 2349 rows that have one.

## Against the bar

The share of passages in which the glass told 5 minutes or more before the crew's first other sign, and the share of its falls with a front behind them within 30 minutes.

| weather | fronts (of lows) | warm, at night | warm, in fog | cold, at night | cold, in fog | both kinds, as it really was | falls | with a front behind |
|---|---|---|---|---|---|---|---|---|
| seed 1, its first 60 days (the first run) | 98 (16) | 53% | 82% | 21% | 21% | 37% | 102 | 45% |
| seed 1 | 495 (74) | 56% | 77% | 15% | 15% | 33% | 471 | 49% |
| seed 2 | 497 (74) | 42% | 64% | 16% | 16% | 25% | 470 | 51% |
| seed 3 | 528 (98) | 49% | 70% | 25% | 25% | 31% | 562 | 47% |
| **all together** | 1520 (246) | 49% | 70% | 19% | 19% | 30% | 1503 | 49% |

At one place: a front in 2.5 hours of play; the glass ahead of the crew's own signs by 5 minutes or more, as it really was, once in 8.5; a fall in 2.6, and a fall with no front behind it in 5.0.

Were the storms' cloud kept out of a front's sky (#1284's first finding), the share for both kinds as it really was would be 23%, not 30%.

## The warning each gives

Minutes before the front's line crosses; a front nothing told of counts as 0. Each row but the glass's is the crew's first other sign: the sky's in that light or what is felt, whichever came first.

### Warm fronts (804)

| | told of | median warning | the middle half | the glass sooner by, median | sooner by 5 minutes or more | later by 5 or more |
|---|---|---|---|---|---|---|
| **the glass** | 86% | 15.4 | 5.2 to 25.9 | | | |
| by day, the storms' cloud taken away | 99% | 23.5 | 9.0 to 33.7 | -2.5 | 20% | 42% |
| by day, the cloud as it was | 96% | 15.3 | 3.0 to 23.4 | +1.0 | 35% | 26% |
| at night, no moon | 96% | 11.0 | 2.6 to 17.0 | +4.5 | 49% | 13% |
| in fog: only what is felt | 95% | 2.4 | 1.9 to 3.2 | +12.5 | 70% | 0% |
| as it really was | 96% | 10.8 | 2.5 to 18.6 | +3.5 | 44% | 18% |
| as it really was, the storms' cloud taken away | 99% | 17.1 | 5.6 to 25.8 | -0.5 | 31% | 31% |
| as it really was, a sign that must last 3 minutes | 96% | 7.6 | 2.3 to 17.1 | +4.5 | 47% | 14% |

### Cold fronts (716)

| | told of | median warning | the middle half | the glass sooner by, median | sooner by 5 minutes or more | later by 5 or more |
|---|---|---|---|---|---|---|
| **the glass** | 29% | 0.0 | 0.0 to 1.7 | | | |
| by day, the storms' cloud taken away | 81% | 13.7 | 2.9 to 20.3 | -7.6 | 12% | 55% |
| by day, the cloud as it was | 79% | 11.7 | 1.6 to 19.3 | -5.5 | 13% | 51% |
| at night, no moon | 55% | 0.5 | 0.0 to 3.1 | 0.0 | 19% | 7% |
| in fog: only what is felt | 54% | 0.4 | 0.0 to 2.9 | 0.0 | 19% | 6% |
| as it really was | 76% | 9.1 | 0.3 to 18.0 | -4.0 | 14% | 47% |
| as it really was, the storms' cloud taken away | 80% | 10.6 | 1.8 to 18.9 | -5.3 | 13% | 51% |
| as it really was, a sign that must last 3 minutes | 74% | 7.1 | 0.0 to 16.1 | -2.9 | 15% | 44% |

### Warm fronts, by how far out along the front the crew stands

| from the low's middle | fronts | the glass, median | by day | at night, no moon | the glass sooner by 5 minutes or more than in fog | than as it really was |
|---|---|---|---|---|---|---|
| 0 to 15 km | 199 | 27.9 | 20.1 | 14.1 | 93% | 71% |
| 15 to 30 km | 195 | 20.7 | 19.0 | 13.5 | 92% | 62% |
| 30 to 45 km | 193 | 12.4 | 17.8 | 13.9 | 70% | 31% |
| 45 to 60 km | 217 | 3.2 | 2.9 | 2.8 | 30% | 15% |

Of the 41 minutes looked at before a front, 13 were dark with no moon, 9 had fog that hid the sky, and in 24 a deck of low cloud lay overhead.

## The glass's falls, and what was behind them

1503 falls; the needle fell 12.5 hPa in all at the median, over 23 minutes.

| behind it, within 30 minutes | falls | share |
|---|---|---|
| a warm front | 565 | 38% |
| a cold front | 167 | 11% |
| **no front** | 771 | 51% |
| no front, but one within the hour | 200 | 13% |
| no front, but a low passing within 60 km | 768 | 51% |
| no front and no low so near | 3 | 0% |

What came in the half hour after a fall, and after an ordinary moment (one every 2 hours at each place, the glass not falling and no front within the half hour):

| | the wind up a level or more | a low's or a front's rain | a storm of its own | none of the three |
|---|---|---|---|---|
| a fall with a front behind it (732) | 76% | 81% | 34% | 3% |
| a fall with no front (771) | 45% | 18% | 35% | 32% |
| an ordinary moment (1453) | 30% | 4% | 36% | 44% |

## The jump behind the cold front, and the wait for it

The needle rose 2 hPa in 5 minutes within a quarter of an hour behind 89% of the 716 cold fronts, 3.2 minutes after the line at the median. It rose so 1426 times in all, and 40% of those had a cold front just gone by.
After a warm front its own cold front followed at that place within an hour and a half 71% of the time, 22 minutes later at the median (the middle half 11.5 to 37.3).
80% of the cold fronts had their own warm front go by first; 23% of all cold fronts came so soon behind the front before them that no sign could be told apart. Of the other 550, 50% gave under a minute's notice of their own on a night with no moon, 51% in fog and 7% by day; with the glass in hand it was 32%, 33% and 2%.

## Storms

2358 storms came overhead, one in 1.6 hours of play at a place. The glass had been falling in the half hour before 31% of them; it had at 31% of all moments, storm or none.

## Had the fall a crew sees been another

| the needle must fall | warm fronts told of | median warning | sooner by 5 than at night | than in fog | cold fronts told of | sooner by 5 than at night | than in fog | both kinds, as it really was | falls | with a front behind |
|---|---|---|---|---|---|---|---|---|---|---|
| 2 hPa (6 degrees) in 5 minutes **(the bar's)** | 86% | 15.4 | 49% | 70% | 29% | 19% | 19% | 30% | 1503 | 49% |
| 1 hPa (3 degrees) in 5 minutes | 94% | 23.5 | 74% | 86% | 45% | 29% | 29% | 47% | 2192 | 32% |
| 3 hPa (9 degrees) in 5 minutes | 67% | 6.2 | 27% | 47% | 18% | 11% | 12% | 17% | 1003 | 61% |
| 2 hPa (6 degrees) in 3 minutes | 62% | 4.1 | 23% | 41% | 16% | 10% | 10% | 16% | 885 | 65% |
| 2 hPa (6 degrees) in 10 minutes | 92% | 21.2 | 67% | 82% | 34% | 22% | 22% | 42% | 2042 | 33% |

## The nine passages #1284 traced

Its three lone, deep lows, 15, 30 and 45 km to the right of their tracks; minutes of warning.

| passage | front | the glass | by day, the storms' cloud taken away | by day | at night, no moon | in fog | as it really was |
|---|---|---|---|---|---|---|---|
| low 1, 15 km | warm | 28.4 | 27.9 | 1.9 | 1.9 | 1.9 | 1.9 |
| low 1, 15 km | cold | 0.0 | 9.7 | 9.7 | 4.2 | 4.2 | 9.7 |
| low 1, 30 km | warm | 17.7 | 34.7 | 29.7 | 0.0 | 0.0 | 29.7 |
| low 1, 30 km | cold | 4.8 | 22.8 | 18.3 | 4.8 | 4.8 | 18.3 |
| low 1, 45 km | warm | 9.8 | 10.3 | 0.0 | 0.0 | 0.0 | 0.0 |
| low 1, 45 km | cold | 17.2 | 20.7 | 14.7 | 0.0 | 0.0 | 14.7 |
| low 2, 15 km | warm | 28.0 | 29.5 | 22.5 | 22.5 | 2.0 | 22.5 |
| low 2, 15 km | cold | 0.0 | 7.7 | 4.7 | 0.0 | 0.0 | 4.7 |
| low 2, 30 km | warm | 13.6 | 26.1 | 2.1 | 2.1 | 2.1 | 2.1 |
| low 2, 30 km | cold | 0.0 | 17.4 | 17.4 | 2.9 | 2.9 | 17.4 |
| low 2, 45 km | warm | 8.2 | 3.2 | 3.2 | 3.2 | 3.2 | 3.2 |
| low 2, 45 km | cold | 0.0 | 23.6 | 23.6 | 3.6 | 3.6 | 14.6 |
| low 3, 15 km | warm | 32.2 | 28.2 | 19.7 | 2.7 | 2.7 | 2.7 |
| low 3, 15 km | cold | 0.0 | 7.9 | 7.9 | 0.9 | 0.9 | 7.9 |
| low 3, 30 km | warm | 21.1 | 33.1 | 18.1 | 12.1 | 2.6 | 8.6 |
| low 3, 30 km | cold | 0.0 | 24.3 | 24.3 | 2.8 | 2.8 | 24.3 |
| low 3, 45 km | warm | 9.0 | 8.5 | 2.5 | 2.5 | 2.5 | 2.5 |
| low 3, 45 km | cold | 0.0 | 25.3 | 25.3 | 8.8 | 8.8 | 25.3 |

