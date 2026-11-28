# The people of Rik (bone, seed 1) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 1:bone`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 336 people in 223 homes; 242 buildings, 5 play greens, 92 open plots, 1 wall runs with 4 gates, 29 benches, 12 stalls. The walk grid: 3420 x 2750 cells of 0.5 m (a byte each, 9.4 MB), 6814189 free. A game hour is 50 s of play.

Pictures: `bone-seed1-noon.png` (noon, 1 m a pixel) and `bone-seed1-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 12 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 3 | 0 | 0 | 12 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 6 | 2 | 0 | 10 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 9 | 2 | 140 | 0 | 94 | 6 | 0 | 0 | 0 | 51 | 293 | 31 | 12 |
| 12 | 1 | 12 | 0 | 215 | 2 | 26 | 3 | 7 | 51 | 317 | 7 | 12 |
| 15 | 17 | 0 | 0 | 220 | 10 | 10 | 0 | 9 | 51 | 317 | 19 | 0 |
| 18 | 20 | 124 | 99 | 43 | 10 | 0 | 0 | 0 | 0 | 296 | 40 | 0 |
| 21 | 1 | 0 | 11 | 0 | 138 | 0 | 0 | 0 | 0 | 150 | 186 | 0 |

- **At noon:** 317 of 336 out of doors (94%), 268 of them on a street; the most on one street 27, on Popa Lane (lane, 120 m).
- **At midnight:** 12 of 336 out of doors (4%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 8, before Towan Wrack; the next: 8 Towan Wrack, 8 the oil store, 8 the workshops, 8 the workshops, 8 the workshops; 0 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 45 in all, 44 at work there at noon; at the market 7 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 23 at work at noon at 8 of 10, the most 7, at the landing; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 7 of 19 (9), the landing 6 of 20 (16), the landing 1 of 19 (5), the landing 7 of 19 (9), the landing 1 of 18 (1), the landing 2 of 20 (3), spine slip 1 of 18 (9), the fish landing 1 of 15 (5), the try-works 1 of 19 (3), the kelp drying racks 1 of 20 (3).
- **At the other workplaces** (not the market): 192 at work at noon, the most 8, at Towan Wrack.
- **At a home craft before their door** (K35): 51 at noon (31 net, 14 cord, 3 basket, 3 quern); of the working, 45 of 303 work at home (15%).
- **Within 60 m of one point on a street:** the most 47 (at 232, -291).
- **Workplaces:** 31 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 31 with someone working there, nobody at none; shops and the inn 5, kept by their keeper 5; workshop rows 11, the most at one at noon 8, working there in all 8, 8, 7, 8, 7, 5, 8, 8, 8, 8, 8.

## Over the whole day at one-minute steps (1440 moments)

- 227295 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 53 pairs of two standing, sitting or at play; passing as they walk, 450 pairs (two walking 257, one walking past one standing 193: ways crossing, mostly at a workplace's door as its people arrive together), at most 9 pairs at one moment (at 8.82).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.35 m (Mano, carrying to carrying, at 13.54, pace 2.35 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 1194.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.35, the 99th in a hundred 2.35, the most 2.35 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 1 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 2 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 3 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 4 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 5 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 6 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |
| 7 | 0 | 0 | 0 | 11 | 0 | 0 of 5 | 0 |
| 8 | 0 | 0 | 0 | 8 | 0 | 0 of 5 | 0 |
| 9 | 0 | 0 | 2 | 11 | 6 | 1 of 5 | 9 |
| 10 | 10 | 4 | 26 | 11 | 11 | 3 of 5 | 24 |
| 11 | 26 | 18 | 27 | 11 | 11 | 3 of 5 | 24 |
| 12 | 26 | 18 | 27 | 10 | 2 | 3 of 5 | 23 |
| 13 | 0 | 0 | 26 | 0 | 0 | 1 of 5 | 19 |
| 14 | 0 | 0 | 0 | 0 | 0 | 2 of 5 | 19 |
| 15 | 10 | 7 | 27 | 10 | 10 | 5 of 5 | 25 |
| 16 | 27 | 18 | 27 | 10 | 10 | 5 of 5 | 25 |
| 17 | 27 | 18 | 27 | 10 | 10 | 5 of 5 | 21 |
| 18 | 0 | 0 | 25 | 10 | 10 | 0 of 5 | 5 |
| 19 | 0 | 0 | 0 | 16 | 16 | 0 of 5 | 17 |
| 20 | 0 | 0 | 0 | 18 | 16 | 0 of 5 | 17 |
| 21 | 0 | 0 | 0 | 18 | 6 | 0 of 5 | 15 |
| 22 | 0 | 0 | 0 | 18 | 4 | 0 of 5 | 0 |
| 23 | 0 | 0 | 0 | 13 | 1 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 9 to 13, 14 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.172 ms (mean of 600, 6:00 to 21:00); at noon it gives 295, the farthest 364 m off; within 60 m: 0.012 ms; everyone (336) at once: 0.033 ms.
- **Once a game day** (on a worker): the people's days 1928 ms, then the crowd's day (stands, ways, the index) 249 ms (615 stretches of way taken round a building, the wall or the water, 0 with no way round, 44 sittings on a bench; 573 walks given time from the stays either side to keep to a stroll, 0 still hurried). **Once a town:** its land lattice 2762 ms, the walk grid 322 ms; the plan itself 8955 ms.
- **A second making** of the town, its people and its crowd: 0 of 4032 figures differ (twelve moments); the noon call's 300 the same: yes.
