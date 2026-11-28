# The people of Rik (chalk, seed 1) moment by moment (K33)

Written by `dotnet run --project core/Islands -c Release -- crowd 1:chalk`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 1117 people in 224 homes; 245 buildings, 5 play greens, 32 open plots, 1 wall runs with 4 gates, 22 benches, 12 stalls. The walk grid: 3496 x 2750 cells of 0.5 m (a byte each, 9.6 MB), 6736183 free. A game hour is 50 s of play.

Pictures: `chalk-seed1-noon.png` (noon, 1 m a pixel) and `chalk-seed1-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1117 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1117 |
| 6 | 2 | 552 | 0 | 0 | 0 | 0 | 0 | 0 | 554 | 563 | 0 |
| 9 | 0 | 1 | 0 | 927 | 77 | 93 | 0 | 0 | 1098 | 19 | 0 |
| 12 | 54 | 244 | 0 | 372 | 32 | 0 | 0 | 0 | 702 | 415 | 0 |
| 15 | 0 | 0 | 0 | 927 | 0 | 93 | 0 | 0 | 1020 | 97 | 0 |
| 18 | 60 | 350 | 0 | 0 | 0 | 0 | 0 | 0 | 410 | 707 | 0 |
| 21 | 147 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 147 | 0 | 970 |

- **At noon:** 702 of 1117 out of doors (63%), 510 of them on a street; the most on one street 35, on Math Street (minor, 416 m).
- **At midnight:** 0 of 1117 out of doors (0%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 30, before the workshops; the next: 30 the workshops, 22 the workshops, 20 Towan Fields, 16 the workshops, 16 the workshops; 18 workplaces with more than 8.
- **Within 60 m of one point on a street:** the most 81 (at 497, -93).
- **Workplaces:** 34 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 32 with someone working there, nobody at 1 the quay, 1 the fish landing; shops and the inn 6, kept by their keeper 6; workshop rows 12, the most at one at noon 30, working there in all 12, 27, 51, 17, 37, 42, 30, 44, 20, 48, 55, 17.

## Over the whole day at one-minute steps (1440 moments)

- 786159 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 0 pairs of two standing, sitting or at play; passing as they walk, 12290 pairs (two walking 9757, one walking past one standing 2533: ways crossing, mostly at a workplace's door as its people arrive together), at most 391 pairs at one moment (at 6.48).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.62 m (Ril, walking to walking, at 18.24, pace 2.68 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 4154.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.27, the 99th in a hundred 2.35, the most 2.68 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 1 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 2 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 4 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 5 | 0 | 0 | 1 | 0 | 0 | 0 of 6 | 0 |
| 6 | 0 | 0 | 2 | 40 | 0 | 0 of 6 | 0 |
| 7 | 0 | 0 | 4 | 78 | 78 | 6 of 6 | 75 |
| 8 | 91 | 35 | 93 | 78 | 78 | 6 of 6 | 75 |
| 9 | 93 | 36 | 93 | 78 | 77 | 6 of 6 | 75 |
| 10 | 93 | 36 | 93 | 78 | 77 | 6 of 6 | 75 |
| 11 | 93 | 36 | 93 | 78 | 77 | 6 of 6 | 75 |
| 12 | 0 | 0 | 54 | 52 | 31 | 2 of 6 | 30 |
| 13 | 0 | 0 | 0 | 18 | 0 | 6 of 6 | 70 |
| 14 | 93 | 36 | 93 | 0 | 0 | 6 of 6 | 70 |
| 15 | 93 | 36 | 93 | 0 | 0 | 6 of 6 | 70 |
| 16 | 93 | 36 | 93 | 0 | 0 | 6 of 6 | 70 |
| 17 | 93 | 36 | 93 | 0 | 0 | 5 of 6 | 65 |
| 18 | 0 | 0 | 54 | 0 | 0 | 0 of 6 | 0 |
| 19 | 0 | 0 | 0 | 21 | 21 | 0 of 6 | 23 |
| 20 | 0 | 0 | 0 | 21 | 21 | 0 of 6 | 23 |
| 21 | 0 | 0 | 0 | 12 | 0 | 0 of 6 | 0 |
| 22 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 23 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 6.5 to 12, 13 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.182 ms (mean of 600, 6:00 to 21:00); at noon it gives 300, the farthest 215 m off; within 60 m: 0.005 ms; everyone (1117) at once: 0.037 ms.
- **Once a game day** (on a worker): the people's days 1214 ms, then the crowd's day (stands, ways, the index) 271 ms (2408 stretches of way taken round a building, the wall or the water, 0 with no way round, 28 sittings on a bench; 1754 walks given time from the stays either side to keep to a stroll, 3 still hurried). **Once a town:** its land lattice 2205 ms, the walk grid 168 ms; the plan itself 2595 ms.
- **A second making** of the town, its people and its crowd: 0 of 13404 figures differ (twelve moments); the noon call's 300 the same: yes.
