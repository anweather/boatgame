# The people of Taho (stilt, seed 26) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 26:stilt`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 207 people in 133 homes; 156 buildings, 3 play greens, 18 open plots, 0 wall runs with 0 gates, 37 benches, 12 stalls. The walk grid: 1372 x 1518 cells of 0.5 m (a byte each, 2.1 MB), 1158327 free. A game hour is 50 s of play.

Pictures: `stilt-seed26-noon.png` (noon, 1 m a pixel) and `stilt-seed26-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 207 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 207 |
| 6 | 0 | 66 | 0 | 3 | 0 | 0 | 0 | 0 | 0 | 69 | 113 | 25 |
| 9 | 3 | 21 | 0 | 142 | 13 | 16 | 0 | 1 | 3 | 199 | 1 | 7 |
| 12 | 10 | 21 | 11 | 141 | 12 | 1 | 0 | 0 | 0 | 196 | 0 | 11 |
| 15 | 7 | 13 | 0 | 126 | 1 | 0 | 0 | 0 | 3 | 150 | 26 | 31 |
| 18 | 47 | 64 | 37 | 47 | 3 | 1 | 0 | 0 | 0 | 199 | 8 | 0 |
| 21 | 8 | 0 | 15 | 0 | 3 | 0 | 0 | 0 | 0 | 26 | 0 | 181 |

- **At noon:** 196 of 207 out of doors (95%), 156 of them on a street; the most on one street 21, on Tavar Walk (minor, 230 m).
- **At midnight:** 0 of 207 out of doors (0%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 17, before canoe yards; the next: 14 the landing, 14 the landing, 13 the fish landing, 13 the landing, 13 the landing; 7 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 0 in all, 0 at work there at noon; at the market 0 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 104 at work at noon at 9 of 9, the most 17, at canoe yards; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 9 of 15 (26), the landing 20 of 20 (13), the landing 16 of 16 (21), the landing 16 of 16 (9), the landing 18 of 18 (21), the landing 2 of 18 (0), the landing 17 of 17 (3), canoe yards 17 of 17 (8), the fish landing 16 of 16 (6).
- **At the other workplaces** (not the market): 37 at work at noon, the most 5, at the workshops.
- **At a home craft before their door** (K35): 0 at noon (); of the working, 0 of 187 work at home (0%).
- **Within 60 m of one point on a street:** the most 53 (at -228, -108).
- **Workplaces:** 36 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 36 with someone working there, nobody at none; shops and the inn 5, kept by their keeper 5; workshop rows 16, the most at one at noon 5, working there in all 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 5, 1.

## Over the whole day at one-minute steps (1440 moments)

- 143927 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 0 pairs of two standing, sitting or at play; passing as they walk, 394 pairs (two walking 247, one walking past one standing 147: ways crossing, mostly at a workplace's door as its people arrive together), at most 11 pairs at one moment (at 7.45).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.35 m (Lome, carrying to carrying, at 7.44, pace 2.35 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 616.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.24, the 99th in a hundred 2.35, the most 2.35 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 1 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 2 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 4 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 5 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 6 | 0 | 0 | 0 | 4 | 0 | 0 of 5 | 3 |
| 7 | 0 | 0 | 1 | 9 | 0 | 0 of 5 | 7 |
| 8 | 0 | 0 | 6 | 14 | 14 | 4 of 5 | 95 |
| 9 | 16 | 5 | 19 | 14 | 13 | 4 of 5 | 101 |
| 10 | 16 | 6 | 19 | 14 | 13 | 3 of 5 | 105 |
| 11 | 16 | 5 | 19 | 14 | 14 | 3 of 5 | 116 |
| 12 | 1 | 0 | 17 | 14 | 12 | 4 of 5 | 110 |
| 13 | 0 | 0 | 0 | 10 | 7 | 3 of 5 | 99 |
| 14 | 0 | 0 | 0 | 10 | 3 | 3 of 5 | 97 |
| 15 | 0 | 0 | 0 | 8 | 1 | 3 of 5 | 101 |
| 16 | 8 | 2 | 19 | 0 | 0 | 4 of 5 | 71 |
| 17 | 16 | 4 | 19 | 0 | 0 | 4 of 5 | 66 |
| 18 | 1 | 0 | 18 | 14 | 0 | 2 of 5 | 27 |
| 19 | 0 | 0 | 0 | 14 | 6 | 0 of 5 | 25 |
| 20 | 0 | 0 | 0 | 4 | 2 | 0 of 5 | 21 |
| 21 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 1 |
| 22 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 23 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 7.5 to 12, 15 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.048 ms (mean of 600, 6:00 to 21:00); at noon it gives 194, the farthest 373 m off; within 60 m: 0.008 ms; everyone (207) at once: 0.011 ms.
- **Once a game day** (on a worker): the people's days 243 ms, then the crowd's day (stands, ways, the index) 55 ms (440 stretches of way taken round a building, the wall or the water, 0 with no way round, 53 sittings on a bench; 318 walks given time from the stays either side to keep to a stroll, 0 still hurried). **Once a town:** its land lattice 496 ms, the walk grid 37 ms; the plan itself 1476 ms.
- **A second making** of the town, its people and its crowd: 0 of 2484 figures differ (twelve moments); the noon call's 300 the same: yes.
