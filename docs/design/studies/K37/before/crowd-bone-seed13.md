# The people of Mawas (bone, seed 13) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 13:bone`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 454 people in 296 homes; 325 buildings, 6 play greens, 92 open plots, 1 wall runs with 4 gates, 31 benches, 12 stalls. The walk grid: 2012 x 2102 cells of 0.5 m (a byte each, 4.2 MB), 2071120 free. A game hour is 50 s of play.

Pictures: `bone-seed13-noon.png` (noon, 1 m a pixel) and `bone-seed13-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 16 | 0 | 0 | 0 | 0 | 0 | 0 | 16 | 0 | 438 |
| 3 | 0 | 0 | 16 | 0 | 0 | 0 | 0 | 0 | 0 | 16 | 0 | 438 |
| 6 | 1 | 0 | 15 | 0 | 0 | 0 | 0 | 0 | 0 | 16 | 0 | 438 |
| 9 | 0 | 167 | 0 | 111 | 8 | 0 | 0 | 3 | 104 | 393 | 45 | 16 |
| 12 | 2 | 12 | 0 | 263 | 6 | 34 | 3 | 4 | 104 | 428 | 10 | 16 |
| 15 | 17 | 0 | 0 | 268 | 14 | 16 | 0 | 5 | 104 | 424 | 30 | 0 |
| 18 | 28 | 148 | 157 | 59 | 14 | 0 | 0 | 0 | 0 | 406 | 48 | 0 |
| 21 | 1 | 0 | 15 | 0 | 217 | 0 | 0 | 0 | 0 | 233 | 221 | 0 |

- **At noon:** 428 of 454 out of doors (94%), 358 of them on a street; the most on one street 28, on Hata Road (major, 484 m).
- **At midnight:** 16 of 454 out of doors (4%), 16 of them on a street; the most on one street 16, on Pos Street (major, 244 m).

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 13, before the landing; the next: 11 the landing, 11 the quay, 8 Fane Wrack, 8 Fane Wrack, 8 Fane Wrack; 3 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 81 in all, 80 at work there at noon; at the market 4 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 49 at work at noon at 8 of 8, the most 13, at the landing; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 11 of 16 (17), the landing 15 of 20 (26), the landing 5 of 16 (23), the landing 19 of 19 (19), spine slip 1 of 18 (2), the fish landing 1 of 18 (12), the try-works 7 of 18 (6), the kelp drying racks 1 of 18 (0).
- **At the other workplaces** (not the market): 214 at work at noon, the most 8, at Fane Wrack.
- **At a home craft before their door** (K35): 104 at noon (39 cord, 34 basket, 23 net, 6 quern, 2 band loom); of the working, 81 of 409 work at home (20%).
- **Within 60 m of one point on a street:** the most 53 (at -288, 79).
- **Workplaces:** 39 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 39 with someone working there, nobody at none; shops and the inn 5, kept by their keeper 5; workshop rows 21, the most at one at noon 8, working there in all 8, 4, 3, 6, 8, 8, 4, 1, 8, 8, 8, 3, 8, 8, 1, 7, 8, 1, 8, 8, 8.

## Over the whole day at one-minute steps (1440 moments)

- 311789 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 16 pairs of two standing, sitting or at play; passing as they walk, 616 pairs (two walking 344, one walking past one standing 272: ways crossing, mostly at a workplace's door as its people arrive together), at most 11 pairs at one moment (at 8.83).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.35 m (Maru, carrying to carrying, at 13.04, pace 2.35 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 1650.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.28, the 99th in a hundred 2.35, the most 2.35 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 1 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 2 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 3 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 4 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 5 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 6 | 0 | 0 | 0 | 16 | 0 | 0 of 5 | 0 |
| 7 | 0 | 0 | 0 | 16 | 1 | 0 of 5 | 0 |
| 8 | 0 | 0 | 0 | 13 | 0 | 0 of 5 | 0 |
| 9 | 0 | 0 | 0 | 16 | 8 | 4 of 5 | 22 |
| 10 | 14 | 9 | 34 | 16 | 16 | 5 of 5 | 50 |
| 11 | 33 | 24 | 35 | 16 | 16 | 5 of 5 | 49 |
| 12 | 34 | 24 | 36 | 16 | 6 | 4 of 5 | 50 |
| 13 | 0 | 0 | 31 | 4 | 3 | 4 of 5 | 42 |
| 14 | 0 | 0 | 0 | 0 | 0 | 3 of 5 | 37 |
| 15 | 16 | 11 | 33 | 14 | 14 | 4 of 5 | 51 |
| 16 | 34 | 24 | 34 | 14 | 14 | 4 of 5 | 51 |
| 17 | 34 | 24 | 34 | 14 | 14 | 4 of 5 | 46 |
| 18 | 0 | 0 | 31 | 14 | 14 | 2 of 5 | 10 |
| 19 | 0 | 0 | 0 | 20 | 20 | 1 of 5 | 35 |
| 20 | 0 | 0 | 0 | 21 | 20 | 1 of 5 | 35 |
| 21 | 0 | 0 | 0 | 22 | 6 | 1 of 5 | 34 |
| 22 | 0 | 0 | 0 | 22 | 1 | 0 of 5 | 3 |
| 23 | 0 | 0 | 0 | 19 | 3 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 9 to 13, 14 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.280 ms (mean of 600, 6:00 to 21:00); at noon it gives 300, the farthest 377 m off; within 60 m: 0.015 ms; everyone (454) at once: 0.027 ms.
- **Once a game day** (on a worker): the people's days 579 ms, then the crowd's day (stands, ways, the index) 314 ms (734 stretches of way taken round a building, the wall or the water, 0 with no way round, 61 sittings on a bench; 643 walks given time from the stays either side to keep to a stroll, 0 still hurried). **Once a town:** its land lattice 1306 ms, the walk grid 124 ms; the plan itself 6799 ms.
- **A second making** of the town, its people and its crowd: 0 of 5448 figures differ (twelve moments); the noon call's 300 the same: yes.
