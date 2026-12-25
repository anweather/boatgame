# The people of Rik (chalk, seed 1) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 1:chalk`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 339 people in 224 homes; 245 buildings, 5 play greens, 32 open plots, 1 wall runs with 3 gates, 22 benches, 12 stalls. The walk grid: 3496 x 2750 cells of 0.5 m (a byte each, 9.6 MB), 6772461 free. A game hour is 50 s of play.

Pictures: `chalk-seed1-noon.png` (noon, 1 m a pixel) and `chalk-seed1-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 339 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 339 |
| 6 | 1 | 172 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 173 | 166 | 0 |
| 9 | 0 | 9 | 0 | 237 | 24 | 23 | 0 | 0 | 35 | 328 | 11 | 0 |
| 12 | 14 | 69 | 45 | 183 | 16 | 0 | 0 | 0 | 0 | 327 | 12 | 0 |
| 15 | 0 | 0 | 0 | 246 | 0 | 23 | 0 | 0 | 35 | 304 | 35 | 0 |
| 18 | 20 | 128 | 78 | 65 | 0 | 0 | 0 | 0 | 0 | 291 | 48 | 0 |
| 21 | 48 | 0 | 42 | 0 | 4 | 0 | 0 | 0 | 0 | 94 | 0 | 245 |

- **At noon:** 327 of 339 out of doors (96%), 268 of them on a street; the most on one street 15, on Suli Street (minor, 312 m).
- **At midnight:** 0 of 339 out of doors (0%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 17, before the landing; the next: 17 the landing, 12 the landing, 12 the landing, 12 the landing, 7 the workshops; 5 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 31 in all, 0 at work there at noon; at the market 0 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 74 at work at noon at 8 of 8, the most 17, at the landing; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 1 of 19 (1), the landing 20 of 20 (9), the landing 19 of 19 (8), the landing 19 of 19 (4), the landing 15 of 18 (4), the landing 13 of 20 (5), shipyard slip 3 of 18 (4), the fish landing 1 of 19 (1).
- **At the other workplaces** (not the market): 109 at work at noon, the most 7, at the workshops.
- **At a home craft before their door** (K35): 0 at noon (); of the working, 31 of 305 work at home (10%).
- **Within 60 m of one point on a street:** the most 38 (at 652, -291).
- **Workplaces:** 34 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 34 with someone working there, nobody at none; shops and the inn 6, kept by their keeper 6; workshop rows 12, the most at one at noon 7, working there in all 4, 2, 8, 4, 8, 8, 5, 8, 4, 8, 8, 4.

## Over the whole day at one-minute steps (1440 moments)

- 258694 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 0 pairs of two standing, sitting or at play; passing as they walk, 475 pairs (two walking 253, one walking past one standing 222: ways crossing, mostly at a workplace's door as its people arrive together), at most 8 pairs at one moment (at 6.53).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.66 m (Moserith, walking to walking, at 13.00, pace 2.66 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 1040.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.22, the 99th in a hundred 2.35, the most 2.66 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 1 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 2 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 4 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 5 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |
| 6 | 0 | 0 | 1 | 18 | 0 | 0 of 6 | 0 |
| 7 | 0 | 0 | 6 | 24 | 21 | 5 of 6 | 43 |
| 8 | 22 | 11 | 23 | 24 | 23 | 5 of 6 | 82 |
| 9 | 23 | 11 | 23 | 24 | 24 | 4 of 6 | 86 |
| 10 | 23 | 11 | 23 | 24 | 24 | 4 of 6 | 86 |
| 11 | 21 | 9 | 23 | 24 | 24 | 4 of 6 | 84 |
| 12 | 0 | 0 | 23 | 24 | 16 | 4 of 6 | 79 |
| 13 | 0 | 0 | 2 | 14 | 4 | 4 of 6 | 72 |
| 14 | 12 | 4 | 23 | 2 | 0 | 4 of 6 | 85 |
| 15 | 23 | 11 | 23 | 0 | 0 | 4 of 6 | 85 |
| 16 | 23 | 11 | 23 | 0 | 0 | 4 of 6 | 75 |
| 17 | 21 | 9 | 23 | 0 | 0 | 4 of 6 | 65 |
| 18 | 0 | 0 | 22 | 1 | 0 | 0 of 6 | 29 |
| 19 | 0 | 0 | 0 | 7 | 6 | 0 of 6 | 20 |
| 20 | 0 | 0 | 0 | 6 | 6 | 0 of 6 | 22 |
| 21 | 0 | 0 | 0 | 6 | 1 | 0 of 6 | 0 |
| 22 | 0 | 0 | 0 | 1 | 1 | 0 of 6 | 0 |
| 23 | 0 | 0 | 0 | 0 | 0 | 0 of 6 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 6.5 to 12, 13 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.094 ms (mean of 600, 6:00 to 21:00); at noon it gives 300, the farthest 354 m off; within 60 m: 0.003 ms; everyone (339) at once: 0.015 ms.
- **Once a game day** (on a worker): the people's days 1068 ms, then the crowd's day (stands, ways, the index) 70 ms (604 stretches of way taken round a building, the wall or the water, 0 with no way round, 11 sittings on a bench; 406 walks given time from the stays either side to keep to a stroll, 3 still hurried). **Once a town:** its land lattice 3113 ms, the walk grid 220 ms; the plan itself 4132 ms.
- **A second making** of the town, its people and its crowd: 0 of 4068 figures differ (twelve moments); the noon call's 300 the same: yes.
