# The people of Taho (stilt, seed 26) moment by moment (K33, K34)

Written by `dotnet run --project core/Islands -c Release -- crowd 26:stilt`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 207 people in 133 homes; 156 buildings, 3 play greens, 18 open plots, 0 wall runs with 0 gates, 37 benches, 12 stalls. The walk grid: 1372 x 1518 cells of 0.5 m (a byte each, 2.1 MB), 1158327 free. A game hour is 50 s of play.

Pictures: `stilt-seed26-noon.png` (noon, 1 m a pixel) and `stilt-seed26-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | at a home craft | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 207 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 207 |
| 6 | 0 | 8 | 0 | 3 | 0 | 0 | 0 | 0 | 0 | 11 | 172 | 24 |
| 9 | 1 | 2 | 0 | 165 | 14 | 18 | 0 | 1 | 5 | 206 | 1 | 0 |
| 12 | 10 | 28 | 11 | 142 | 11 | 1 | 0 | 0 | 0 | 203 | 0 | 4 |
| 15 | 5 | 13 | 0 | 123 | 1 | 0 | 0 | 0 | 5 | 147 | 28 | 32 |
| 18 | 22 | 89 | 33 | 58 | 0 | 1 | 0 | 0 | 0 | 203 | 4 | 0 |
| 21 | 3 | 0 | 15 | 0 | 3 | 0 | 0 | 0 | 0 | 21 | 0 | 186 |

- **At noon:** 203 of 207 out of doors (98%), 187 of them on a street; the most on one street 18, on Peme Walk (minor, 256 m).
- **At midnight:** 0 of 207 out of doors (0%), 0 of them on a street; the most on one street none.

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 12, before the landing; the next: 10 the landing, 9 the quay, 8 Loth's fish shop, 8 the workshops, 8 the workshops; 3 workplaces with more than 8.
- **At their own door** (their workplace full, K34): 1 in all, 0 at work there at noon; at the market 0 keeping a stall or at work there.
- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): 41 at work at noon at 8 of 9, the most 12, at the landing; their crews (of the most it takes; the people of working age living within 150 m of it by the streets) the quay 10 of 15 (26), the landing 4 of 20 (13), the landing 15 of 16 (21), the landing 3 of 16 (9), the landing 17 of 18 (21), the landing 1 of 18 (0), the landing 2 of 17 (3), canoe yards 5 of 17 (8), the fish landing 1 of 16 (6).
- **At the other workplaces** (not the market): 101 at work at noon, the most 8, at Loth's fish shop.
- **At a home craft before their door** (K35): 0 at noon (); of the working, 1 of 187 work at home (1%).
- **Within 60 m of one point on a street:** the most 38 (at -185, 76).
- **Workplaces:** 36 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 36 with someone working there, nobody at none; shops and the inn 5, kept by their keeper 5; workshop rows 16, the most at one at noon 8, working there in all 1, 1, 3, 1, 2, 4, 8, 8, 1, 8, 2, 1, 1, 1, 8, 8.

## Over the whole day at one-minute steps (1440 moments)

- 140615 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 19 pairs of two standing, sitting or at play; passing as they walk, 219 pairs (two walking 118, one walking past one standing 101: ways crossing, mostly at a workplace's door as its people arrive together), at most 6 pairs at one moment (at 18.00).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 2.35 m (Nitaki, carrying to carrying, at 7.44, pace 2.35 m/s); steps longer than the walker's own pace allows: 1 (the worst 1.49 m over: Zedulor, at work to at work, 1.50 m at 7.54); people appearing at or going in at a door: 622.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.32, the 99th in a hundred 2.35, the most 2.35 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 1 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 2 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 3 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 4 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 5 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 6 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 3 |
| 7 | 0 | 0 | 0 | 7 | 0 | 0 of 5 | 9 |
| 8 | 0 | 0 | 3 | 14 | 14 | 4 of 5 | 53 |
| 9 | 18 | 5 | 19 | 14 | 14 | 4 of 5 | 53 |
| 10 | 18 | 5 | 19 | 14 | 14 | 4 of 5 | 53 |
| 11 | 18 | 5 | 19 | 14 | 14 | 4 of 5 | 53 |
| 12 | 1 | 0 | 17 | 14 | 11 | 4 of 5 | 44 |
| 13 | 0 | 0 | 0 | 7 | 7 | 4 of 5 | 36 |
| 14 | 0 | 0 | 0 | 7 | 3 | 4 of 5 | 34 |
| 15 | 0 | 0 | 0 | 6 | 1 | 4 of 5 | 34 |
| 16 | 10 | 2 | 19 | 0 | 0 | 4 of 5 | 48 |
| 17 | 19 | 5 | 19 | 0 | 0 | 4 of 5 | 45 |
| 18 | 1 | 0 | 18 | 14 | 0 | 0 of 5 | 21 |
| 19 | 0 | 0 | 0 | 14 | 5 | 0 of 5 | 10 |
| 20 | 0 | 0 | 0 | 4 | 2 | 0 of 5 | 8 |
| 21 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 22 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |
| 23 | 0 | 0 | 0 | 0 | 0 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 7.5 to 12, 15 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.043 ms (mean of 600, 6:00 to 21:00); at noon it gives 201, the farthest 373 m off; within 60 m: 0.007 ms; everyone (207) at once: 0.009 ms.
- **Once a game day** (on a worker): the people's days 289 ms, then the crowd's day (stands, ways, the index) 53 ms (425 stretches of way taken round a building, the wall or the water, 0 with no way round, 50 sittings on a bench; 350 walks given time from the stays either side to keep to a stroll, 0 still hurried). **Once a town:** its land lattice 517 ms, the walk grid 60 ms; the plan itself 1500 ms.
- **A second making** of the town, its people and its crowd: 0 of 2484 figures differ (twelve moments); the noon call's 300 the same: yes.
