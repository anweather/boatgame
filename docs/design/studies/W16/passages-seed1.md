/home/user/boatgame/core/World/QuickRun.cs(1359,43): warning CS0219: The variable 'deep' is assigned but its value is never used [/home/user/boatgame/core/World/World.csproj]
/home/user/boatgame/unity/Assets/Boat/Scripts/Save/SaveJson.cs(29,22): warning SYSLIB0050: 'FieldInfo.IsNotSerialized' is obsolete: 'Formatter-based serialization is obsolete and should not be used.' (https://aka.ms/dotnet-warnings/SYSLIB0050) [/home/user/boatgame/core/World/World.csproj]
# The passages from the start, seed 1

The starting island's middle (559, 895). The belts: 17412 m wide, the first edge 8822 m north of the line z = 0, its wave 2 times round the world, 3000 m each way; trade belts from 70 at wind level 2.2, return belts from 250 at 1.8, the slack 1500 m each side of an edge at 0.6; the belt takes 65% of the weather's own wind's place; breezes 6 km out (before W16 3). Currents: a stream 0.9 m/s, 1500 m each side of each belt's middle; 74 channels, gaps under 4000 m, 1.2 m/s at 1500 m.

| # | city's island | middle | straight km, bearing | off its shore at | shortest way km, legs | belt there |
|---|---|---|---|---|---|---|
| 1 | Green downs, Large | (-11471, 18858) | 21.62, 326 | (-11293, 18121) | 20.72, 1 | trade |
| 2 | Green downs, Large | (41539, -30087) | 51.37, 127 | (41007, -29879) | 50.71, 2 | return |
| 3 | Ash garden, Large | (-71843, -36229) | 81.36, 243 | (-71993, -35779) | 81.14, 2 | return |
| 4 | Organ pipes, Large | (84196, 29265) | 88.32, 71 | (83807, 29621) | 88.90, 3 | return |

## How often the wind is a headwind on the shortest way (before W16)

The wind from within 45 degrees of the way's heading, at a point every 1 km along each shortest way, at a moment every 617 s of world time over 14 world days (1960 moments; a game day is 20 world minutes, so the moments fall at every game hour). The game has no seasons: the world's day (24 world hours) stands in for them.

| # | all | 07-10 h | 10-13 h | 13-16 h | 16-19 h | 19-22 h | 22-01 h | 01-04 h | 04-07 h | least world day | most world day | wind level, mean |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 8% | 10% | 6% | 7% | 8% | 3% | 11% | 10% | 11% | 6% | 12% | 0.7 |
| 2 | 57% | 54% | 61% | 55% | 59% | 67% | 52% | 53% | 54% | 51% | 61% | 0.9 |
| 3 | 8% | 8% | 9% | 8% | 9% | 6% | 9% | 8% | 10% | 5% | 12% | 0.9 |
| 4 | 22% | 22% | 22% | 25% | 20% | 17% | 24% | 27% | 23% | 17% | 28% | 1.0 |

## How often the wind is a headwind on the shortest way (in play (W16's belts and breezes))

The wind from within 45 degrees of the way's heading, at a point every 1 km along each shortest way, at a moment every 617 s of world time over 14 world days (1960 moments; a game day is 20 world minutes, so the moments fall at every game hour). The game has no seasons: the world's day (24 world hours) stands in for them.

| # | all | 07-10 h | 10-13 h | 13-16 h | 16-19 h | 19-22 h | 22-01 h | 01-04 h | 04-07 h | least world day | most world day | wind level, mean |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 10% | 10% | 6% | 15% | 13% | 1% | 8% | 12% | 14% | 9% | 11% | 1.0 |
| 2 | 37% | 38% | 36% | 35% | 36% | 33% | 38% | 39% | 38% | 34% | 39% | 1.2 |
| 3 | 38% | 38% | 41% | 35% | 35% | 43% | 40% | 36% | 37% | 36% | 41% | 0.9 |
| 4 | 30% | 27% | 31% | 31% | 31% | 35% | 28% | 28% | 26% | 28% | 32% | 1.2 |

## The passages, hurried real minutes, best and worst of the departures

Each leaves at 4 world hours (0, 6, 12, 18 after a new world's 7:00) and at every 3rd game hour of that game day: 32 departures. Hurried: C70's rules (8 times on open sea, 4 near land, stopped by land ahead, 6 s a stop); plain: the world's time. Headwind: the share of the world's time with the wind within 45 degrees of the heading. The game hour's column: the mean over the world hours, of the best and the worst game hour to leave at.

| # | boat | wind and sea | way km | hurried min, best | worst | median | plain world h, median | headwind, median | best game hour (mean min) | worst game hour (mean min) | carried km, median | from 7:00 of a new world, min | arrived |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | the raft | before W16 | 20.7 | 51 | 89 | 85 | 10.6 | 4% | 04:00 (74) | 07:00 (76) | 0.0 | 87 | 32 of 32 |
| 1 | the raft | in play (W16's belts and breezes) | 22.0 | 50 | 69 | 59 | 6.7 | 8% | 19:00 (57) | 01:00 (59) | 0.0 | 59 | 32 of 32 |
| 1 | the ship | before W16 | 20.7 | 35 | 54 | 43 | 5.0 | 3% | 07:00 (42) | 04:00 (45) | 0.0 | 37 | 32 of 32 |
| 1 | the ship | in play (W16's belts and breezes) | 21.3 | 29 | 43 | 36 | 4.0 | 12% | 04:00 (35) | 10:00 (36) | 0.0 | 31 | 32 of 32 |
| 2 | the raft | before W16 | 50.7 | 160 | 192 | 185 | 20.5 | 62% | 07:00 (178) | 01:00 (180) | 0.0 | 188 | 32 of 32 |
| 2 | the raft | in play (W16's belts and breezes) | 52.0 | 128 | 143 | 140 | 16.9 | 25% | 04:00 (136) | 10:00 (139) | 0.0 | 142 | 32 of 32 |
| 2 | the ship | before W16 | 50.7 | 95 | 128 | 102 | 11.3 | 68% | 07:00 (102) | 13:00 (108) | 0.0 | 104 | 32 of 32 |
| 2 | the ship | in play (W16's belts and breezes) | 51.5 | 71 | 89 | 82 | 8.7 | 30% | 04:00 (80) | 13:00 (82) | 0.0 | 89 | 32 of 32 |
| 3 | the raft | before W16 | 81.1 | 167 | 217 | 180 | 23.0 | 9% | 19:00 (181) | 04:00 (185) | 0.0 | 203 | 32 of 32 |
| 3 | the raft | in play (W16's belts and breezes) | 92.0 | 179 | 206 | 196 | 24.4 | 23% | 04:00 (193) | 10:00 (196) | 0.0 | 205 | 32 of 32 |
| 3 | the ship | before W16 | 81.1 | 81 | 116 | 109 | 13.9 | 9% | 04:00 (103) | 10:00 (105) | 0.0 | 115 | 32 of 32 |
| 3 | the ship | in play (W16's belts and breezes) | 99.1 | 109 | 136 | 116 | 14.2 | 12% | 22:00 (117) | 07:00 (119) | 0.0 | 128 | 32 of 32 |
| 4 | the raft | before W16 | 88.9 | 286 | 327 | 305 | 33.6 | 24% | 07:00 (299) | 19:00 (311) | 0.0 | 320 | 32 of 32 |
| 4 | the raft | in play (W16's belts and breezes) | 93.0 | 220 | 259 | 246 | 25.5 | 16% | 04:00 (241) | 10:00 (245) | 0.0 | 259 | 32 of 32 |
| 4 | the ship | before W16 | 88.9 | 149 | 211 | 173 | 17.7 | 24% | 16:00 (170) | 01:00 (177) | 0.0 | 205 | 32 of 32 |
| 4 | the ship | in play (W16's belts and breezes) | 102.7 | 136 | 155 | 148 | 13.3 | 15% | 22:00 (144) | 04:00 (152) | 0.0 | 149 | 32 of 32 |

wrote /tmp/claude-0/-home-user-boatgame/479159a1-7228-524d-bc4c-b9368216c996/scratchpad/w16b/belts-seed1.png (840 by 387 px, 200 m a pixel, north up)
wrote /tmp/claude-0/-home-user-boatgame/479159a1-7228-524d-bc4c-b9368216c996/scratchpad/w16b/belts-seed1-rik.png (397 by 504 px, 50 m a pixel, north up)
