# The people of Mawas (bone, seed 13) moment by moment (K33)

Written by `dotnet run --project core/Islands -c Release -- crowd 13:bone`. Game day 3 under a fair sky (DaySky.Fair), no stock (nobody hungry or short). 1478 people in 296 homes; 325 buildings, 6 play greens, 92 open plots, 1 wall runs with 2 gates, 31 benches, 12 stalls. The walk grid: 2032 x 2102 cells of 0.5 m (a byte each, 4.3 MB), 2092753 free. A game hour is 50 s of play.

Pictures: `bone-seed13-noon.png` (noon, 1 m a pixel) and `bone-seed13-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall; a grey line is each one's last minute of play (60 s, 1.2 game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.

## By pose at each of the eight hours

| hour | walking | carrying | standing | at work | sitting | playing | buying | keeping | out of doors | indoors | asleep |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 52 | 0 | 0 | 0 | 0 | 0 | 52 | 0 | 1426 |
| 3 | 0 | 0 | 52 | 0 | 0 | 0 | 0 | 0 | 52 | 0 | 1426 |
| 6 | 5 | 0 | 47 | 0 | 0 | 0 | 0 | 0 | 52 | 0 | 1426 |
| 9 | 5 | 198 | 0 | 1022 | 41 | 0 | 0 | 17 | 1283 | 143 | 52 |
| 12 | 6 | 30 | 0 | 1199 | 2 | 113 | 1 | 27 | 1378 | 48 | 52 |
| 15 | 0 | 0 | 0 | 1200 | 44 | 116 | 0 | 28 | 1388 | 90 | 0 |
| 18 | 87 | 477 | 0 | 0 | 44 | 0 | 0 | 0 | 608 | 870 | 0 |
| 21 | 0 | 0 | 52 | 0 | 634 | 0 | 0 | 0 | 686 | 792 | 0 |

- **At noon:** 1378 of 1478 out of doors (93%), 1102 of them on a street; the most on one street 100, on Moth Street (minor, 110 m).
- **At midnight:** 52 of 1478 out of doors (4%), 52 of them on a street; the most on one street 52, on Pos Street (major, 244 m).

## Crowding at noon (K34)

- **Before one workplace** (at work by its door): the most 112, before the workshops; the next: 111 Fane Wrack, 70 the workshops, 62 Fane Wrack, 56 Fane Wrack, 55 the oil store; 31 workplaces with more than 8.
- **Within 60 m of one point on a street:** the most 210 (at -152, -9).
- **Workplaces:** 39 (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), 32 with someone working there, nobody at 1 the fish landing, 1 the kelp drying racks, 5 the workshops; shops and the inn 5, kept by their keeper 5; workshop rows 21, the most at one at noon 112, working there in all 44, 18, 5, 0, 30, 47, 0, 0, 47, 5, 18, 0, 38, 12, 0, 8, 120, 17, 78, 47, 5.

## Over the whole day at one-minute steps (1440 moments)

- 937235 sightings of a person out of doors.
- **In the sea:** 0.
- **In the wall** (within its half thickness, not in a gate): 0; in its ditch or bank's outer room: 0.
- **Inside a building's footprint:** 0; **on a roof** (under its eaves, 0.25 m beyond the walls): 0.
- **Two in one place** (nearer than 0.5 m): 0 pairs of two standing, sitting or at play; passing as they walk, 24552 pairs (two walking 20478, one walking past one standing 4074: ways crossing, mostly at a workplace's door as its people arrive together), at most 584 pairs at one moment (at 8.98).

## A second apart (every second of play through the day, 1200 of them)

- **The largest step:** 3.80 m (Nil, walking to walking, at 10.26, pace 3.80 m/s); steps longer than the walker's own pace allows: 0; people appearing at or going in at a door: 5694.
- **Paces walked:** the stroll is 2.13 m/s; along the crowd's ways (round buildings, to the street's side) the median 2.26, the 99th in a hundred 2.35, the most 3.80 m/s.

## Children, the old, the keepers and the works by the water

| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 1 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 2 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 3 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 4 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 5 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 6 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |
| 7 | 0 | 0 | 0 | 45 | 0 | 0 of 5 | 0 |
| 8 | 0 | 0 | 0 | 8 | 0 | 0 of 5 | 0 |
| 9 | 0 | 0 | 4 | 51 | 41 | 5 of 5 | 95 |
| 10 | 104 | 69 | 109 | 51 | 50 | 5 of 5 | 93 |
| 11 | 110 | 76 | 118 | 51 | 45 | 5 of 5 | 92 |
| 12 | 113 | 77 | 119 | 31 | 2 | 5 of 5 | 93 |
| 13 | 0 | 0 | 72 | 0 | 0 | 0 of 5 | 20 |
| 14 | 0 | 0 | 0 | 0 | 0 | 5 of 5 | 94 |
| 15 | 116 | 77 | 116 | 44 | 44 | 5 of 5 | 94 |
| 16 | 116 | 77 | 116 | 44 | 44 | 5 of 5 | 94 |
| 17 | 116 | 77 | 116 | 44 | 44 | 5 of 5 | 94 |
| 18 | 0 | 0 | 71 | 45 | 44 | 0 of 5 | 0 |
| 19 | 0 | 0 | 0 | 69 | 68 | 1 of 5 | 46 |
| 20 | 0 | 0 | 0 | 74 | 69 | 2 of 5 | 48 |
| 21 | 0 | 0 | 0 | 77 | 25 | 2 of 5 | 48 |
| 22 | 0 | 0 | 0 | 61 | 0 | 0 of 5 | 0 |
| 23 | 0 | 0 | 0 | 52 | 0 | 0 of 5 | 0 |

Children out of doors and not walking home from dusk (18.5) to midnight, over every minute: 0. The city's work hours: 9 to 13, 14 to 18; children play from an hour after each span starts to its end.

## Cost

- **A call for the 300 nearest** within 400 m of the market: 0.471 ms (mean of 600, 6:00 to 21:00); at noon it gives 300, the farthest 172 m off; within 60 m: 0.012 ms; everyone (1478) at once: 0.066 ms.
- **Once a game day** (on a worker): the people's days 575 ms, then the crowd's day (stands, ways, the index) 568 ms (2914 stretches of way taken round a building, the wall or the water, 0 with no way round, 61 sittings on a bench; 2473 walks given time from the stays either side to keep to a stroll, 8 still hurried). **Once a town:** its land lattice 810 ms, the walk grid 105 ms; the plan itself 4001 ms.
- **A second making** of the town, its people and its crowd: 0 of 17736 figures differ (twelve moments); the noon call's 300 the same: yes.
