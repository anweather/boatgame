# The people of Rik (bone, seed 1) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 1:bone`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 336 people in 223 homes; 244 buildings, 5 play greens, 90 open plots, 1 wall runs with 4 gates, 29 benches, 12 stalls. The walk grid: 3420 x 2750 cells of 0.5 m (a byte each, 9.4 MB), 6813637 free. A game hour is 50 s of play.

Pictures: `bone-seed1-noon.png` (noon, 1 m a pixel) and `bone-seed1-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 12 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 3 | 0 | 0 | 12 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 6 | 2 | 0 | 10 | 0 | 0 | 0 | 0 | 0 | 0 | 12 | 0 | 324 |
| 9 | 1 | 148 | 0 | 85 | 6 | 0 | 0 | 0 | 52 | 292 | 32 | 12 |
| 12 | 2 | 7 | 1 | 216 | 4 | 26 | 3 | 7 | 52 | 318 | 6 | 12 |
| 15 | 17 | 0 | 0 | 218 | 10 | 10 | 0 | 10 | 52 | 317 | 19 | 0 |
| 18 | 26 | 131 | 95 | 41 | 10 | 0 | 0 | 0 | 0 | 303 | 33 | 0 |
| 21 | 0 | 0 | 12 | 0 | 136 | 0 | 0 | 0 | 0 | 148 | 188 | 0 |

- **At noon:** 318 of 336 out of doors (95%), 270 of them on a street; the most on one street 23, on Popa Lane (lane, 120 m).
- **At midnight:** 12 of 336 out of doors (4%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 8, before Towan Wrack; the next: 8 the landing, 8 the workshops, 8 the workshops, 8 the workshops, 8 the workshops; 0 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 48 in all, 46 at work there at noon; at the market 7 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 27 at work at noon at 8 of 10, the most 8, at the landing; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 7 of 19 (9), the landing 9 of 20 (19), the landing 1 of 19 (4), the landing 5 of 19 (7), the landing 1 of 18 (2), the landing 3 of 20 (4), spine slip 1 of 18 (8), the fish landing 1 of 15 (4), the try-works 1 of 19 (4), the kelp drying racks 1 of 20 (4).
- **At the other workplaces** (not the market): 189 at work at noon, the most 8, at Towan Wrack.
- **At a home craft before their door** (K35): 52 at noon (33 net, 13 cord, 4 quern, 2 basket); of the working, 48 of 303 work at home (16%).
- **Within 60 m of one point on a street:** the most 46 (at 232, -291).
- **Workplaces:** 33 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 33 with someone working there, nobody at none; shops and the inn 5, kept by their keeper 5; workshop rows 13, the most at one at noon 8, working there in all 8, 8, 6, 8, 6, 3, 8, 8, 8, 8, 8, 1, 8.

## Over the whole day at one-minute steps (1440 moments)

- 226273 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 98 pairs of two standing, sitting or at play; passing as they walk, 331 pairs (two walking 157, one walking past one standing 174: ways crossing, mostly at a workplace's door as its people arrive together), at most 9 pairs at one moment (at 9.08).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.44 m (Nepa, walking to walking, at 12.24, pace 2.44 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 1194.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.35, the 99th in a hundred 2.35, the most 2.44 m/s.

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
| 8 | 0 | 0 | 0 | 9 | 0 | 0 of 5 | 0 |
| 9 | 0 | 0 | 1 | 11 | 6 | 2 of 5 | 9 |
| 10 | 10 | 5 | 24 | 11 | 11 | 4 of 5 | 27 |
| 11 | 26 | 18 | 28 | 11 | 11 | 4 of 5 | 27 |
| 12 | 26 | 18 | 28 | 10 | 4 | 4 of 5 | 27 |
| 13 | 0 | 0 | 26 | 0 | 0 | 3 of 5 | 19 |
| 14 | 0 | 0 | 0 | 0 | 0 | 3 of 5 | 21 |
| 15 | 10 | 6 | 27 | 10 | 10 | 5 of 5 | 28 |
| 16 | 27 | 18 | 27 | 10 | 10 | 5 of 5 | 28 |
| 17 | 27 | 18 | 27 | 10 | 10 | 5 of 5 | 24 |
| 18 | 0 | 0 | 25 | 10 | 10 | 1 of 5 | 5 |
| 19 | 0 | 0 | 0 | 14 | 14 | 1 of 5 | 18 |
| 20 | 0 | 0 | 0 | 16 | 14 | 1 of 5 | 19 |
| 21 | 0 | 0 | 0 | 16 | 4 | 1 of 5 | 17 |
| 22 | 0 | 0 | 0 | 16 | 2 | 0 of 5 | 0 |
| 23 | 0 | 0 | 0 | 12 | 0 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 9 to 13, 14 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.152 ms (mean of 600, 6:00 to 21:00); at noon it gives 295, the farthest 384 m off; within 60 m: 0.009 ms; everyone (336) at once: 0.013 ms.
- **Once a game day** (on a worker): the people's days 1553 ms, then the crowd's day (stands, ways, the index) 210 ms (648 stretches of way taken round a building, the wall or the water, 0 with no way round, 42 sittings on a bench; 578 walks given time from the stays either side to keep to a stroll, 1 still hurried). **Once a town:** its land lattice 2549 ms, the walk grid 248 ms; the plan itself 8172 ms.
- **A second making** of the town, its people and its crowd: 0 of 4032 figures differ (twelve moments); the noon call's 300 the same: yes.
