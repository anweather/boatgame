# #1178: the numbers

Made by `dotnet run -c Release --project core/Experiments/E1178`. Seconds are of play, at the 20-minute day.

## The twilights at each latitude

| latitude | clock | sunset to 6 down | to 12 down | to 18 down | sun over the line, a day | sun under 12 down, a night | the sun's speed the rest of the day | sunset, by an even clock | farthest from the even clock |
|---|---|---|---|---|---|---|---|---|---|
| 0 | today | 20 | 40 | 60 | 600 | 520 | 1.00 | 18:00 | 0 min |
| 0 | half | 40 | 80 | 98 | 564 | 476 | 1.09 | 17:38 | 30 min |
| 0 | third | 60 | 120 | 137 | 528 | 432 | 1.20 | 17:17 | 59 min |
| 0 | quarter, 0 to 9 down | 80 | 128 | 145 | 505 | 438 | 1.19 | 17:03 | 57 min |
| 15 | today | 21 | 41 | 62 | 600 | 517 | 1.00 | 18:00 | 0 min |
| 15 | half | 41 | 83 | 102 | 562 | 472 | 1.10 | 17:37 | 31 min |
| 15 | third | 62 | 124 | 141 | 525 | 427 | 1.21 | 17:15 | 62 min |
| 15 | quarter, 0 to 9 down | 83 | 133 | 150 | 502 | 432 | 1.20 | 17:01 | 59 min |
| 30 | today | 23 | 46 | 70 | 600 | 507 | 1.00 | 18:00 | 0 min |
| 30 | half | 46 | 93 | 114 | 558 | 457 | 1.11 | 17:35 | 35 min |
| 30 | third | 69 | 139 | 158 | 515 | 407 | 1.25 | 17:09 | 69 min |
| 30 | quarter, 0 to 9 down | 92 | 148 | 167 | 490 | 414 | 1.23 | 16:54 | 66 min |
| 45 | today | 28 | 57 | 86 | 600 | 486 | 1.00 | 18:00 | 0 min |
| 45 | half | 57 | 114 | 140 | 547 | 425 | 1.14 | 17:28 | 43 min |
| 45 | third | 85 | 171 | 193 | 493 | 365 | 1.33 | 16:56 | 87 min |
| 45 | quarter, 0 to 9 down | 113 | 182 | 204 | 462 | 375 | 1.30 | 16:37 | 82 min |
| 60 | today | 40 | 82 | 127 | 600 | 436 | 1.00 | 18:00 | 0 min |
| 60 | half | 80 | 164 | 201 | 519 | 354 | 1.23 | 17:11 | 65 min |
| 60 | third | 121 | 246 | 274 | 437 | 272 | 1.61 | 16:22 | 130 min |
| 60 | quarter, 0 to 9 down | 161 | 257 | 287 | 397 | 289 | 1.51 | 15:58 | 122 min |

## The pole star and the sea's line together, home, no moon

Steps of 255 on the screen. The star is the pole star's middle against the sky behind it, plain at 25 steps; the line is the sky half a degree over it against the sea under it, plain at 10. No sea is drawn without Unity: its brightness is 0.1 of the sky over the line and 0.0095 of its own, laid to five golden views (dawn, low-sun, horizon-sunset, night-north, dock-night).

| sun's height | pole star | the line |
|---|---|---|
| 0.0 | 0 | 80 |
| -2.0 | 0 | 87 |
| -3.0 | 12 | 96 |
| -4.0 | 59 | 94 |
| -5.0 | 142 | 55 |
| -6.0 | 202 | 21 |
| -7.0 | 220 | 15 |
| -8.0 | 226 | 9 |
| -9.0 | 229 | 2 |
| -9.7 | 228 | 3 |
| -10.5 | 227 | 4 |
| -12.0 | 226 | 4 |
| -15.0 | 226 | 4 |
| -18.0 | 226 | 4 |
| -30.0 | 226 | 4 |

| clock | both plain from | to | seconds, a dusk | the raft goes in it | the ship |
|---|---|---|---|---|---|
| today | -3.5 | -7.8 | 16 | 26 m | 74 m |
| half | -3.4 | -7.8 | 31 | 53 m | 149 m |
| third | -3.4 | -7.8 | 47 | 79 m | 223 m |
| quarter, 0 to 9 down | -3.4 | -7.8 | 62 | 105 m | 298 m |

The same seconds if the line, or the star, must stand out less or more to be plain:

| clock | star plain at | line at 5 | line at 7.5 | line at 10 | line at 15 | line at 20 |
|---|---|---|---|---|---|---|
| today | 15 | 20 | 18 | 17 | 14 | 11 |
| today | 25 | 19 | 17 | 16 | 13 | 10 |
| today | 60 | 17 | 15 | 14 | 11 | 8 |
| half | 15 | 38 | 36 | 33 | 27 | 21 |
| half | 25 | 36 | 34 | 31 | 25 | 19 |
| half | 60 | 32 | 29 | 26 | 20 | 14 |
| third | 15 | 58 | 54 | 50 | 40 | 31 |
| third | 25 | 55 | 51 | 47 | 37 | 28 |
| third | 60 | 48 | 44 | 40 | 30 | 21 |
| quarter, 0 to 9 down | 15 | 77 | 71 | 65 | 53 | 41 |
| quarter, 0 to 9 down | 25 | 73 | 68 | 62 | 49 | 38 |
| quarter, 0 to 9 down | 60 | 64 | 59 | 53 | 40 | 29 |

## How much the western sky changes

The mean change of a channel, steps of 255, between two looks 5 s apart, from sunset on (a held picture is 0; a step is about the least an eye sees side by side).

| seconds after sunset | 0 | 10 | 20 | 30 | 40 | 50 | 60 | 70 | 80 | 90 | 100 | 110 | 120 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| today | 32.2 | 22.0 | 33.3 | 5.7 | 0.9 | 0.1 | 0.0 | 0.0 | 0.0 | 0.0 | 0.0 | 0.0 | 0.0 |
| half | 16.6 | 6.9 | 3.2 | 29.4 | 19.3 | 9.9 | 3.9 | 1.6 | 0.7 | 0.1 | 0.0 | 0.0 | 0.0 |
| third | 10.5 | 9.8 | 2.4 | 2.2 | 16.7 | 21.9 | 13.5 | 8.9 | 5.3 | 3.1 | 1.5 | 0.8 | 0.5 |
| quarter, 0 to 9 down | 8.0 | 9.0 | 4.4 | 1.4 | 1.5 | 6.9 | 14.0 | 17.5 | 10.4 | 7.6 | 5.5 | 3.6 | 3.4 |
