# #1284: the numbers

Made by `dotnet run -c Release --project core/Experiments/E1284 -- docs/research/experiments/1284-front-sequence`. Seed 1, the default pace, a row every 30 s of the weather's time from 70 minutes before the low's deepest to 60 after. Minutes are of the weather's time, which at the default pace is play's.

- **Pressure** is `WeatherCells.Pressure` times 0.0001 plus 1013, so a full-depth low's well is 28 hPa deep. "Felt" is the whole map's (every low and high in reach); "own" is the passing low's alone (the same sum with only that low in it).
- **Wind:** "felt" is `WeatherCells.Wind` (the wind belts, the calms, the fog's stillness, the storms); "broad" is `WeatherCells.Unbelted`; "own" is the passing low's own pressure turned into wind as `Wind` turns it (across the gradient, 0.35 of it inward), without the steady 3 m/s and the squall. Its way is where it blows from, in compass degrees; a veer is a turn clockwise (+), a back anticlockwise (-). "Spread" is the most the felt wind differs 1.5 km away, the nearest thing to a gust the weather's sums hold.
- **Cloud and rain** are `WeatherCells.At` (seen, as the sky draws it); "storm" is a storm cell's or disc's strength, "rain rows" the rows with `Local.Rain` over 0.
- **Seeing:** "sees" is `Fog.SeeFar` (fog and its haze only); "air sees" is the distance at which the drawn air (`Air.Of` from the weather here, as `WeatherHereNow` makes it, with no fog) leaves 5% of a shape.
- **Stages** go by the passing low's own fronts (`Geometry`), each counted only along its length as `WeatherCells.Fronts` counts it: far ahead is more than 30 km before the warm front or beyond its end; ahead 30 to 2 km; at the warm front 2 km either side; the warm sector between; at the cold front 3 km either side; behind it 3 to 30 km; well behind past that.

Seed 1's lows move toward 293 degrees at 20 m/s; the places lie to the right of their tracks, on the warm sector's side.

- Low 1: depth 0.91, at its full depth from 6000 to 9150 s of the weather (the traces' minute 0 is the middle, 7560 s), then at (-211 km, 84 km), 89 km from home; 0 other lows of depth 0.3 or more within 100 km of it then.
- Low 2: depth 0.95, at its full depth from 9600 to 14400 s of the weather (the traces' minute 0 is the middle, 12000 s), then at (-205 km, 174 km), 177 km from home; 0 other lows of depth 0.3 or more within 100 km of it then.
- Low 3: depth 0.85, at its full depth from 25350 to 30000 s of the weather (the traces' minute 0 is the middle, 27660 s), then at (-225 km, 42 km), 44 km from home; 0 other lows of depth 0.3 or more within 100 km of it then.

## Every passage, stage by stage

The mean over the passages that had the stage (of 9). Pressure change per 10 minutes, first row to last; the veer over the whole stage.

| stage | passages | minutes | own hPa per 10 min | felt hPa per 10 min | own veer | felt veer | own speed | felt speed | felt spread | cirrus | high | mid | rain sheet | stratus | storm 0.35+ (rows) | sees, median | air sees, median |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 9 | 31 | -1.24 | +0.49 | +17 | +18 | 1.2 | 3.9 | 3.3 | 0.92 | 0.87 | 0.77 | 0.00 | 0.00 | 71 of 549 | 30.0 km | 53.9 km |
| ahead of the warm front (30 to 2 km) | 9 | 21 | -5.85 | -5.67 | -3 | +15 | 5.6 | 5.3 | 3.6 | 0.90 | 0.83 | 0.72 | 0.02 | 0.00 | 79 of 380 | 30.0 km | 53.9 km |
| at the warm front (2 km either side) | 9 | 4 | -3.97 | -3.52 | +72 | +38 | 7.0 | 11.2 | 9.2 | 0.67 | 0.83 | 0.84 | 0.70 | 0.20 | 16 of 74 | 30.0 km | 1.2 km |
| warm sector | 9 | 31 | -0.60 | -0.81 | -16 | +24 | 6.7 | 6.6 | 4.1 | 0.69 | 0.72 | 0.60 | 0.00 | 0.62 | 52 of 561 | 30.0 km | 53.9 km |
| at the cold front (3 km either side) | 9 | 6 | +4.28 | +3.46 | +89 | +76 | 8.7 | 11.6 | 8.3 | 0.38 | 0.46 | 0.36 | 0.00 | 0.03 | 0 of 102 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 9 | 29 | +5.07 | +4.39 | -8 | -97 | 4.5 | 3.7 | 2.2 | 0.44 | 0.41 | 0.25 | 0.01 | 0.01 | 1 of 513 | 30.0 km | 118.2 km |
| well behind (30 km+) | 7 | 12 | +1.50 | -0.19 | +1 | +28 | 1.3 | 3.7 | 4.1 | 0.90 | 0.86 | 0.80 | 0.03 | 0.02 | 31 of 170 | 30.0 km | 54.1 km |

The passing low alone (its own bands, the background's damp air, no other low, high or storm), with the felt wind's way against the broad wind's (the belts' share):

| stage | own cirrus | own high | own mid | own rain sheet | own stratus | own tops | own humidity | own air sees, median | broad wind veer | felt wind from, median | broad wind from, median | felt within 30 degrees of broad | fog or haze rows (sees under 10 km) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 0.03 | 0.02 | 0.00 | 0.00 | 0.00 | 0.00 | 0.75 | 59.1 km | -70 | 14 | 130 | 19% | 220 of 549 |
| ahead of the warm front (30 to 2 km) | 0.53 | 0.33 | 0.20 | 0.02 | 0.00 | 0.00 | 0.72 | 85.5 km | -29 | 16 | 56 | 46% | 133 of 380 |
| at the warm front (2 km either side) | 0.07 | 0.59 | 0.70 | 0.70 | 0.20 | 0.00 | 0.81 | 1.2 km | +61 | 68 | 86 | 92% | 0 of 74 |
| warm sector | 0.00 | 0.00 | 0.00 | 0.00 | 0.62 | 0.01 | 0.88 | 54.6 km | -16 | 36 | 107 | 16% | 9 of 561 |
| at the cold front (3 km either side) | 0.00 | 0.00 | 0.00 | 0.00 | 0.03 | 0.17 | 0.84 | 53.9 km | +71 | 131 | 138 | 100% | 0 of 102 |
| behind the cold front (3 to 30 km) | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 | 0.57 | 132.5 km | -29 | 16 | 158 | 5% | 103 of 513 |
| well behind (30 km+) | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 | 0.71 | 58.5 km | -19 | 17 | 132 | 26% | 47 of 170 |

Round each front, from the passing low's own pressure and wind (10 minutes before the front, at it, and 10 after; the lowest own pressure within those 20 minutes and how many minutes from the front it fell):

| passage | warm front | own hPa before, at, after | own wind from before, after | lowest, minutes off | cold front | own hPa before, at, after | own wind from before, after | lowest, minutes off | warm sector, minutes |
|---|---|---|---|---|---|---|---|---|---|
| low 1, 15 km | minute -9 | 994.0, 984.8, 983.6 | 22, 76 | 983.6, +10.0 | minute 9 | 984.0, 982.3, 992.8 | 81, 182 | 982.0, -1.0 | 18 |
| low 1, 30 km | minute -17 | 1002.6, 995.8, 995.2 | 31, 83 | 995.2, +10.0 | minute 20 | 995.0, 993.6, 1003.0 | 91, 166 | 993.5, -1.0 | 37 |
| low 1, 45 km | minute -24 | 1009.1, 1003.5, 1004.0 | 36, 108 | 1003.5, +0.5 | minute 29 | 1002.9, 1002.9, 1010.4 | 93, 143 | 1002.4, -2.0 | 53 |
| low 2, 15 km | minute -8 | 991.5, 982.6, 981.9 | 22, 81 | 981.9, +10.0 | minute 9 | 982.5, 980.7, 990.1 | 88, 172 | 980.5, -1.0 | 16 |
| low 2, 30 km | minute -18 | 1003.0, 995.5, 994.6 | 23, 89 | 994.6, +10.0 | minute 18 | 993.5, 992.0, 1000.4 | 88, 207 | 991.9, -0.5 | 36 |
| low 2, 45 km | minute -25 | 1009.1, 1003.3, 1003.9 | 42, 102 | 1002.9, +3.0 | minute 30 | 1003.0, 1003.1, 1010.4 | 79, 145 | 1002.7, -1.0 | 54 |
| low 3, 15 km | minute -8 | 993.9, 986.0, 985.8 | 21, 91 | 985.6, +4.5 | minute 9 | 985.6, 984.1, 993.1 | 97, 183 | 984.1, -0.5 | 16 |
| low 3, 30 km | minute -17 | 1003.4, 996.8, 996.6 | 32, 83 | 996.6, +10.0 | minute 21 | 995.9, 995.5, 1003.6 | 99, 183 | 995.3, -0.5 | 38 |
| low 3, 45 km | minute -26 | 1009.8, 1004.6, 1004.5 | 43, 91 | 1004.5, +0.5 | minute 34 | 1003.7, 1006.4, 1011.5 | 100, 140 | 1003.7, -10.0 | 59 |

## Low 1, a place 15 km to the right of its track (`trace-low1-15km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 30 | 3 | 1012.8 to 1007.5 | 1011.9 to 1012.1 (1011.6, 1013.5) | 15 to 16, +1, 1.6 | 0 to 16, +16, 3.8 (8.1) | 2.5 | 0.90 | 0.88 | 0.83 | 0.00 | 0.00 | 0.05 | 0.03 | 0 | 0.92 | 0.0 km | 8.0 km |
| ahead of the warm front (30 to 2 km) | 29 | 0 | 1007.3 to 986.9 | 1011.9 to 990.0 (990.0, 1011.9) | 15 to 28, +12, 6.6 | 15 to 48, +33, 6.3 (14.6) | 3.3 | 1.00 | 1.00 | 1.00 | 0.01 | 0.00 | 0.17 | 1.00 | 16 | 0.89 | 0.0 km | 1.0 km |
| at the warm front (2 km either side) | 5 | 0 | 986.4 to 984.5 | 989.5 to 987.4 (987.4, 989.5) | 27 to 90, +63, 8.4 | 45 to 68, +23, 12.8 (16.0) | 9.2 | 0.40 | 0.74 | 0.71 | 0.70 | 0.22 | 0.13 | 0.25 | 0 | 0.93 | 30.0 km | 1.1 km |
| warm sector | 12 | 0 | 984.5 to 982.6 | 987.3 to 984.6 (984.6, 987.3) | 90 to 82, -8, 7.5 | 52 to 91, +39, 5.7 (10.7) | 2.8 | 0.03 | 0.67 | 0.03 | 0.00 | 0.60 | 0.01 | 0.00 | 0 | 0.91 | 30.0 km | 53.9 km |
| at the cold front (3 km either side) | 6 | 1 | 982.5 to 984.5 | 984.5 to 985.7 (983.6, 985.7) | 83 to 171, +89, 9.5 | 92 to 164, +71, 14.3 (17.5) | 8.4 | 0.01 | 0.61 | 0.00 | 0.00 | 0.03 | 0.21 | 0.00 | 0 | 0.90 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 30 | 3 | 985.1 to 1008.8 | 986.2 to 1007.6 (986.2, 1007.6) | 170 to 173, +4, 6.6 | 163 to 11, -151, 2.9 (12.1) | 2.6 | 0.32 | 0.27 | 0.21 | 0.00 | 0.00 | 0.01 | 0.00 | 0 | 0.61 | 3.0 km | 53.9 km |
| well behind (30 km+) | 19 | 2 | 1009.1 to 1012.9 | 1007.8 to 1007.3 (1007.3, 1009.7) | 173 to 175, +2, 1.0 | 11 to 49, +39, 4.5 (9.3) | 2.7 | 0.63 | 0.48 | 0.38 | 0.00 | 0.00 | 0.01 | 0.00 | 0 | 0.85 | 0.0 km | 53.9 km |

## Low 1, a place 30 km to the right of its track (`trace-low1-30km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 25 | 3 | 1012.9 to 1010.4 | 1008.1 to 1014.9 (1007.6, 1014.9) | 24 to 28, +4, 1.0 | 357 to 13, +16, 4.8 (8.2) | 2.8 | 1.00 | 0.97 | 0.79 | 0.00 | 0.00 | 0.01 | 0.80 | 4 | 0.79 | 0.0 km | 1.6 km |
| ahead of the warm front (30 to 2 km) | 26 | 1 | 1010.2 to 997.7 | 1015.0 to 1001.9 (1001.9, 1015.2) | 28 to 9, -19, 4.8 | 15 to 37, +23, 5.0 (8.7) | 4.1 | 1.00 | 1.00 | 0.89 | 0.03 | 0.00 | 0.14 | 1.00 | 13 | 0.84 | 0.0 km | 1.0 km |
| at the warm front (2 km either side) | 5 | 0 | 997.3 to 995.7 | 1001.5 to 999.6 (999.6, 1001.5) | 10 to 96, +86, 6.4 | 37 to 106, +69, 11.0 (14.9) | 9.3 | 1.00 | 1.00 | 1.00 | 0.76 | 0.17 | 0.67 | 1.00 | 9 | 1.00 | 30.0 km | 1.0 km |
| warm sector | 31 | 3 | 995.7 to 994.0 | 999.6 to 993.8 (993.8, 999.6) | 96 to 81, -15, 8.0 | 107 to 89, -18, 7.9 (10.3) | 5.0 | 0.98 | 0.95 | 0.95 | 0.00 | 0.63 | 0.18 | 1.00 | 15 | 0.98 | 30.0 km | 1.0 km |
| at the cold front (3 km either side) | 7 | 3 | 993.9 to 996.4 | 993.5 to 994.8 (992.1, 994.8) | 82 to 179, +97, 8.3 | 90 to 176, +86, 12.0 (15.7) | 8.3 | 0.02 | 0.00 | 0.00 | 0.00 | 0.03 | 0.19 | 0.00 | 0 | 0.86 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 30 | 3 | 996.9 to 1012.4 | 995.3 to 1009.2 (995.3, 1009.5) | 176 to 161, -15, 4.0 | 173 to 20, -153, 4.2 (9.3) | 2.7 | 0.46 | 0.34 | 0.21 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.60 | 0.0 km | 53.9 km |
| well behind (30 km+) | 8 | 2 | 1012.5 to 1012.9 | 1009.1 to 1008.4 (1007.5, 1009.1) | 160 to 156, -4, 0.3 | 27 to 30, +2, 3.9 (5.3) | 5.0 | 0.97 | 0.94 | 0.90 | 0.28 | 0.17 | 0.00 | 0.00 | 0 | 0.99 | 25.8 km | 1.4 km |

## Low 1, a place 45 km to the right of its track (`trace-low1-45km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 37 | 3 | 1013.0 to 1009.1 | 1003.4 to 1015.0 (1002.5, 1017.5) | 32 to 36, +4, 1.2 | 359 to 9, +11, 5.0 (9.4) | 3.8 | 0.77 | 0.79 | 0.69 | 0.00 | 0.00 | 0.11 | 0.00 | 0 | 0.83 | 0.0 km | 52.1 km |
| ahead of the warm front (30 to 2 km) | 8 | 0 | 1008.9 to 1004.8 | 1014.8 to 1009.9 (1009.9, 1014.8) | 36 to 31, -5, 5.5 | 10 to 48, +38, 8.7 (12.0) | 4.2 | 1.00 | 1.00 | 1.00 | 0.06 | 0.00 | 0.46 | 1.00 | 4 | 1.00 | 30.0 km | 1.1 km |
| at the warm front (2 km either side) | 4 | 1 | 1004.5 to 1003.5 | 1009.5 to 1008.2 (1008.2, 1009.5) | 30 to 98, +68, 6.6 | 47 to 105, +58, 11.4 (12.9) | 8.5 | 1.00 | 1.00 | 1.00 | 0.66 | 0.22 | 0.50 | 1.00 | 7 | 1.00 | 30.0 km | 1.1 km |
| warm sector | 48 | 3 | 1003.5 to 1002.5 | 1008.2 to 997.2 (997.2, 1008.2) | 97 to 88, -9, 5.6 | 105 to 68, -37, 5.4 (8.7) | 5.1 | 0.99 | 0.97 | 0.90 | 0.00 | 0.63 | 0.05 | 1.00 | 14 | 0.97 | 3.0 km | 1.1 km |
| at the cold front (3 km either side) | 8 | 3 | 1002.5 to 1006.5 | 997.0 to 999.7 (996.5, 999.7) | 89 to 162, +73, 8.2 | 68 to 214, +146, 5.3 (10.6) | 5.8 | 0.96 | 0.96 | 0.96 | 0.00 | 0.02 | 0.13 | 0.00 | 0 | 0.91 | 15.3 km | 53.9 km |
| behind the cold front (3 to 30 km) | 26 | 2 | 1006.8 to 1013.0 | 1000.0 to 1007.6 (1000.0, 1007.6) | 160 to 152, -8, 2.1 | 207 to 353, +146, 2.7 (6.0) | 1.4 | 0.40 | 0.36 | 0.36 | 0.01 | 0.06 | 0.01 | 0.39 | 1 | 0.96 | 0.0 km | 2.4 km |
| well behind (30 km+) | 2 | 2 | 1013.0 to 1013.0 | 1007.8 to 1008.0 (1007.8, 1008.0) | 152 to 153, +1, 0.0 | 354 to 355, +1, 3.3 (3.4) | 0.6 | 0.00 | 0.00 | 0.00 | 0.00 | 0.46 | 0.00 | 0.00 | 0 | 0.93 | 30.0 km | 53.9 km |

## Low 2, a place 15 km to the right of its track (`trace-low2-15km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 32 | 4 | 1013.0 to 1006.6 | 1010.4 to 1007.8 (1007.8, 1011.2) | 16 to 20, +3, 1.5 | 358 to 15, +17, 3.3 (8.4) | 2.4 | 1.00 | 1.00 | 1.00 | 0.00 | 0.00 | 0.11 | 1.00 | 11 | 0.90 | 0.0 km | 1.0 km |
| ahead of the warm front (30 to 2 km) | 30 | 2 | 1006.4 to 984.2 | 1007.6 to 988.3 (988.3, 1007.6) | 20 to 27, +7, 6.9 | 16 to 46, +30, 4.8 (16.4) | 3.9 | 0.99 | 0.89 | 0.72 | 0.02 | 0.00 | 0.03 | 1.00 | 12 | 0.89 | 0.0 km | 1.3 km |
| at the warm front (2 km either side) | 3 | 0 | 983.6 to 982.6 | 987.7 to 986.8 (986.7, 987.7) | 28 to 104, +75, 7.7 | 47 to 81, +34, 13.3 (17.3) | 12.2 | 1.00 | 1.00 | 0.97 | 0.78 | 0.21 | 0.00 | 0.00 | 0 | 1.00 | 30.0 km | 1.1 km |
| warm sector | 12 | 0 | 982.6 to 981.2 | 986.9 to 985.5 (985.5, 987.0) | 102 to 76, -26, 8.3 | 32 to 90, +58, 8.9 (12.3) | 4.7 | 1.00 | 1.00 | 1.00 | 0.00 | 0.63 | 0.05 | 1.00 | 6 | 1.00 | 30.0 km | 1.4 km |
| at the cold front (3 km either side) | 8 | 0 | 981.0 to 984.6 | 985.4 to 988.7 (984.8, 988.7) | 76 to 207, +131, 8.2 | 90 to 186, +95, 12.9 (18.1) | 11.0 | 0.96 | 0.83 | 0.83 | 0.00 | 0.02 | 0.16 | 0.00 | 0 | 0.88 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 25 | 0 | 985.0 to 1005.9 | 989.1 to 1008.3 (989.1, 1008.3) | 205 to 172, -33, 7.7 | 184 to 12, -172, 3.9 (8.8) | 2.2 | 0.66 | 0.50 | 0.33 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.43 | 30.0 km | 140.6 km |
| well behind (30 km+) | 22 | 3 | 1006.1 to 1012.4 | 1008.4 to 1004.7 (1004.7, 1009.9) | 173 to 177, +4, 2.2 | 13 to 17, +3, 2.9 (6.8) | 2.0 | 1.00 | 1.00 | 0.88 | 0.00 | 0.00 | 0.02 | 0.68 | 2 | 0.44 | 0.0 km | 1.6 km |

## Low 2, a place 30 km to the right of its track (`trace-low2-30km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 22 | 3 | 1013.0 to 1011.1 | 1007.8 to 1011.8 (1007.8, 1011.9) | 24 to 29, +5, 0.6 | 2 to 9, +7, 2.2 (5.5) | 2.1 | 0.92 | 0.73 | 0.51 | 0.00 | 0.00 | 0.01 | 0.00 | 0 | 0.92 | 0.0 km | 53.9 km |
| ahead of the warm front (30 to 2 km) | 29 | 2 | 1011.0 to 997.0 | 1011.8 to 1001.9 (1001.9, 1011.8) | 28 to 31, +3, 4.7 | 9 to 55, +46, 5.7 (16.4) | 4.4 | 0.98 | 0.99 | 0.92 | 0.01 | 0.00 | 0.11 | 1.00 | 11 | 0.96 | 0.0 km | 1.0 km |
| at the warm front (2 km either side) | 3 | 2 | 996.5 to 995.6 | 1001.5 to 1000.9 (1000.6, 1001.5) | 32 to 104, +72, 7.3 | 55 to 94, +39, 13.1 (16.9) | 11.6 | 0.08 | 0.60 | 0.72 | 0.72 | 0.25 | 0.00 | 0.00 | 0 | 0.91 | 30.0 km | 1.1 km |
| warm sector | 32 | 1 | 995.7 to 992.9 | 1001.0 to 998.8 (998.8, 1001.2) | 100 to 78, -22, 8.2 | 66 to 87, +21, 7.0 (10.9) | 1.4 | 0.00 | 0.04 | 0.00 | 0.00 | 0.65 | 0.02 | 0.00 | 0 | 0.93 | 30.0 km | 53.9 km |
| at the cold front (3 km either side) | 5 | 0 | 992.7 to 994.3 | 998.6 to 1000.0 (997.8, 1000.0) | 74 to 171, +97, 8.9 | 87 to 157, +69, 14.6 (20.1) | 9.2 | 0.00 | 0.28 | 0.00 | 0.00 | 0.04 | 0.20 | 0.00 | 0 | 0.88 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 30 | 2 | 994.9 to 1011.1 | 1000.5 to 1012.0 (1000.5, 1012.0) | 172 to 156, -16, 4.9 | 157 to 13, -144, 2.9 (11.9) | 2.2 | 0.32 | 0.63 | 0.03 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.50 | 0.0 km | 75.8 km |
| well behind (30 km+) | 11 | 3 | 1011.2 to 1012.7 | 1012.0 to 1007.8 (1007.8, 1012.0) | 156 to 157, +1, 1.0 | 12 to 73, +61, 3.5 (5.5) | 4.3 | 1.00 | 1.00 | 1.00 | 0.00 | 0.00 | 0.20 | 0.67 | 1 | 0.77 | 0.0 km | 1.4 km |

## Low 2, a place 45 km to the right of its track (`trace-low2-45km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 37 | 3 | 1013.0 to 1008.8 | 1008.3 to 1012.1 (1008.3, 1014.9) | 32 to 42, +10, 1.2 | 10 to 72, +62, 4.5 (8.6) | 4.7 | 0.99 | 0.86 | 0.73 | 0.00 | 0.00 | 0.12 | 1.00 | 15 | 0.97 | 0.0 km | 1.0 km |
| ahead of the warm front (30 to 2 km) | 6 | 2 | 1008.6 to 1005.5 | 1011.8 to 1009.5 (1009.5, 1011.8) | 41 to 27, -15, 6.3 | 70 to 55, -14, 8.7 (10.4) | 3.9 | 1.00 | 1.00 | 1.00 | 0.09 | 0.00 | 0.42 | 1.00 | 11 | 1.00 | 30.0 km | 1.0 km |
| at the warm front (2 km either side) | 7 | 2 | 1005.2 to 1002.9 | 1009.3 to 1009.4 (1008.6, 1009.4) | 24 to 96, +71, 6.9 | 41 to 81, +40, 11.8 (17.7) | 9.3 | 1.00 | 1.00 | 1.00 | 0.69 | 0.19 | 0.07 | 0.20 | 0 | 0.98 | 30.0 km | 1.2 km |
| warm sector | 48 | 2 | 1002.9 to 1002.7 | 1009.6 to 1010.0 (1009.6, 1013.1) | 99 to 94, -5, 5.8 | 68 to 94, +26, 6.3 (11.2) | 2.0 | 0.68 | 0.80 | 0.54 | 0.00 | 0.65 | 0.01 | 0.00 | 0 | 0.88 | 30.0 km | 53.9 km |
| at the cold front (3 km either side) | 5 | 0 | 1002.7 to 1004.9 | 1010.0 to 1011.3 (1009.6, 1011.3) | 93 to 151, +58, 10.4 | 93 to 128, +36, 12.4 (15.7) | 7.8 | 0.90 | 0.90 | 0.90 | 0.00 | 0.03 | 0.16 | 0.17 | 0 | 0.88 | 30.0 km | 4.2 km |
| behind the cold front (3 to 30 km) | 29 | 3 | 1005.5 to 1012.8 | 1011.8 to 1011.2 (1011.2, 1014.8) | 150 to 153, +3, 2.8 | 123 to 67, -56, 4.5 (8.2) | 2.5 | 0.75 | 0.74 | 0.55 | 0.04 | 0.00 | 0.03 | 0.00 | 0 | 0.72 | 0.0 km | 2.2 km |

## Low 3, a place 15 km to the right of its track (`trace-low3-15km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 32 | 0 | 1013.0 to 1007.3 | 1014.5 to 1008.0 (1008.0, 1014.5) | 16 to 17, +2, 1.3 | 8 to 11, +3, 3.7 (8.5) | 3.7 | 1.00 | 1.00 | 0.90 | 0.00 | 0.00 | 0.13 | 1.00 | 8 | 0.91 | 0.0 km | 1.0 km |
| ahead of the warm front (30 to 2 km) | 29 | 0 | 1007.1 to 987.7 | 1007.8 to 988.7 (988.7, 1007.8) | 17 to 24, +7, 6.2 | 12 to 39, +27, 5.2 (11.0) | 1.6 | 0.70 | 0.48 | 0.34 | 0.02 | 0.00 | 0.00 | 0.00 | 0 | 0.76 | 0.0 km | 1.4 km |
| at the warm front (2 km either side) | 5 | 0 | 987.3 to 985.7 | 988.3 to 986.8 (986.8, 988.3) | 23 to 89, +66, 7.5 | 38 to 46, +8, 10.2 (13.0) | 9.0 | 0.31 | 0.54 | 0.65 | 0.65 | 0.22 | 0.00 | 0.00 | 0 | 1.00 | 30.0 km | 1.2 km |
| warm sector | 12 | 0 | 985.7 to 985.0 | 986.7 to 986.3 (986.3, 987.0) | 90 to 59, -30, 7.1 | 29 to 77, +48, 6.0 (9.0) | 2.0 | 0.06 | 0.05 | 0.05 | 0.00 | 0.57 | 0.01 | 0.00 | 0 | 0.94 | 30.0 km | 53.9 km |
| at the cold front (3 km either side) | 5 | 0 | 984.8 to 986.4 | 986.1 to 987.8 (985.4, 987.8) | 54 to 169, +114, 8.4 | 75 to 160, +85, 11.7 (17.6) | 9.0 | 0.05 | 0.05 | 0.05 | 0.00 | 0.03 | 0.17 | 0.00 | 0 | 0.96 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 31 | 1 | 986.9 to 1007.9 | 988.4 to 1009.7 (988.4, 1009.7) | 171 to 173, +2, 6.1 | 160 to 25, -135, 4.0 (9.4) | 2.2 | 0.28 | 0.17 | 0.04 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.56 | 30.0 km | 70.0 km |
| well behind (30 km+) | 19 | 0 | 1008.1 to 1012.5 | 1009.9 to 1014.6 (1009.9, 1014.6) | 173 to 180, +7, 1.6 | 27 to 10, -17, 3.6 (5.3) | 6.2 | 1.00 | 1.00 | 1.00 | 0.00 | 0.00 | 0.07 | 1.00 | 18 | 0.94 | 30.0 km | 1.4 km |

## Low 3, a place 30 km to the right of its track (`trace-low3-30km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 23 | 0 | 1013.0 to 1011.1 | 1015.5 to 1012.5 (1012.5, 1015.5) | 24 to 27, +4, 0.6 | 9 to 105, +96, 3.4 (7.1) | 5.0 | 1.00 | 1.00 | 1.00 | 0.00 | 0.00 | 0.17 | 1.00 | 15 | 0.80 | 0.0 km | 1.1 km |
| ahead of the warm front (30 to 2 km) | 28 | 0 | 1011.0 to 998.6 | 1012.4 to 999.1 (999.1, 1012.4) | 27 to 20, -8, 4.2 | 103 to 44, -59, 3.0 (8.3) | 4.5 | 0.73 | 0.61 | 0.37 | 0.01 | 0.00 | 0.12 | 1.00 | 12 | 0.65 | 0.0 km | 1.1 km |
| at the warm front (2 km either side) | 4 | 0 | 998.2 to 996.8 | 998.8 to 997.5 (997.4, 998.8) | 19 to 100, +81, 6.2 | 44 to 98, +54, 8.4 (11.6) | 7.4 | 0.40 | 0.78 | 0.75 | 0.73 | 0.14 | 0.00 | 0.00 | 0 | 0.64 | 30.0 km | 1.2 km |
| warm sector | 34 | 1 | 996.9 to 996.1 | 997.6 to 998.9 (997.5, 999.1) | 102 to 71, -31, 7.5 | 74 to 87, +14, 8.0 (12.1) | 4.2 | 0.79 | 0.73 | 0.58 | 0.00 | 0.58 | 0.08 | 1.00 | 16 | 0.97 | 30.0 km | 1.5 km |
| at the cold front (3 km either side) | 5 | 1 | 995.9 to 997.7 | 998.8 to 1000.7 (998.3, 1000.7) | 65 to 170, +105, 8.0 | 84 to 158, +73, 12.6 (17.3) | 8.4 | 0.00 | 0.00 | 0.00 | 0.00 | 0.02 | 0.17 | 0.00 | 0 | 0.93 | 30.0 km | 53.9 km |
| behind the cold front (3 to 30 km) | 32 | 1 | 998.2 to 1012.2 | 1001.3 to 1015.2 (1001.3, 1015.2) | 171 to 156, -15, 3.8 | 157 to 8, -149, 4.2 (9.7) | 2.4 | 0.69 | 0.57 | 0.44 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.67 | 3.0 km | 53.9 km |
| well behind (30 km+) | 6 | 0 | 1012.3 to 1012.7 | 1015.3 to 1015.8 (1015.3, 1015.8) | 156 to 155, -1, 0.6 | 30 to 134, +104, 4.1 (4.5) | 8.6 | 1.00 | 1.00 | 1.00 | 0.00 | 0.00 | 0.16 | 1.00 | 10 | 1.00 | 30.0 km | 1.2 km |

## Low 3, a place 45 km to the right of its track (`trace-low3-45km.csv`)

| stage | minutes | other lows near | own hPa first to last | felt hPa first to last (low, high) | own wind from, veer, speed | felt wind from, veer, speed (max) | spread | cirrus | high | mid | rain sheet | stratus | tops | storm max | rain rows | humidity | sees min | air sees min |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| far ahead (30 km+ before the warm front) | 39 | 0 | 1013.0 to 1008.0 | 1016.8 to 1013.3 (1009.7, 1016.8) | 32 to 149, +116, 1.5 | 139 to 78, -61, 3.8 (7.4) | 2.2 | 0.75 | 0.69 | 0.55 | 0.00 | 0.00 | 0.15 | 1.00 | 18 | 0.62 | 0.0 km | 1.0 km |
| ahead of the warm front (30 to 2 km) | 7 | 0 | 1009.0 to 1005.9 | 1009.4 to 1006.2 (1006.2, 1009.4) | 38 to 30, -8, 5.2 | 29 to 38, +8, 6.5 (9.9) | 1.6 | 0.69 | 0.69 | 0.63 | 0.06 | 0.00 | 0.00 | 0.00 | 0 | 0.53 | 30.0 km | 1.8 km |
| at the warm front (2 km either side) | 4 | 0 | 1005.6 to 1004.6 | 1005.9 to 1005.0 (1004.9, 1005.9) | 30 to 99, +69, 6.2 | 38 to 56, +18, 9.1 (10.7) | 7.1 | 0.69 | 0.70 | 0.72 | 0.59 | 0.19 | 0.01 | 0.00 | 0 | 0.91 | 30.0 km | 1.3 km |
| warm sector | 54 | 1 | 1004.6 to 1005.2 | 1005.1 to 1010.5 (1005.1, 1010.5) | 100 to 107, +7, 5.8 | 32 to 96, +63, 6.1 (10.2) | 6.9 | 0.79 | 0.76 | 0.73 | 0.00 | 0.58 | 0.08 | 0.35 | 1 | 0.99 | 30.0 km | 2.3 km |
| at the cold front (3 km either side) | 4 | 0 | 1005.4 to 1006.4 | 1010.7 to 1011.7 (1010.7, 1011.7) | 107 to 141, +34, 9.2 | 93 to 115, +22, 9.5 (10.2) | 5.8 | 0.07 | 0.02 | 0.00 | 0.00 | 0.05 | 0.15 | 0.00 | 0 | 0.78 | 30.0 km | 58.0 km |
| behind the cold front (3 to 30 km) | 25 | 0 | 1008.4 to 1012.9 | 1013.7 to 1017.4 (1013.7, 1017.4) | 148 to 153, +5, 2.0 | 73 to 16, -57, 3.9 (8.3) | 1.6 | 0.07 | 0.07 | 0.06 | 0.00 | 0.00 | 0.00 | 0.00 | 0 | 0.56 | 0.0 km | 84.1 km |

