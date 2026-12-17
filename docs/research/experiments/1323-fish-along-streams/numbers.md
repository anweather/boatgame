# Experiment #1323: the open sea's shoals, today and gathered

Seed 1; the sea from (-10000, -8369) 20 km square, north up; home's middle at (0, 300).
Belts 17412 m wide; the stream's middle 6000 m up the sea at its middle, east (a return belt); its foam lines 2,000 m either side.
Islands in the sea: 6 (25 within 20 km of its middle); channels: 1; eddies: 4 off islands' down-current points, 1 off channels' outflows.

Today: 22900 shoals in the sea, 22012 in open sea (past 400 m from an island), 888 in islands' waters.
Gathered: the rule's multiplier on each open-sea kind's share is 3.086 x (floor 0.25 + edge band 1 + eddy 1), so 0.77 in thin water, up to 3.86 on a foam line; 22902 shoals, 22012 in open sea (today 22012).

Open-sea shoals by kind, today -> gathered: flying fish 11833 -> 11948, skipjack 7204 -> 7128, tuna 2975 -> 2936.

| open sea | area km2 | shoals a km2 today | gathered |
|---|---|---|---|
| within about 470 m of a foam line (edge share 0.3 or more) | 33.8 | 54.8 | 157.3 |
| an eddy off a point or an outflow (0.3 or more) | 2.6 | 58.4 | 149.5 |
| thin water (both under 0.05) | 327.0 | 57.1 | 44.9 |
| all open sea | 386.0 | 57.0 | 57.0 |

Run 1 along the north foam line: from (-10000, -877) to (9930, 799), at most 334 m off the foam line; 24% of it within an island's waters.
Run 2 along the south foam line: from (-10000, -4877) to (9930, -3201), at most 334 m off the foam line; 0% of it within an island's waters.
Run 3 open water, 7 km north of the stream: from (-10000, 4123) to (9930, 5799); 0% of it within an island's waters.
Run 4 open water, 5 km north of the stream: from (-10000, 2123) to (9930, 3799); 0% of it within an island's waters.
Run 5 open water, 9 km north of the stream: from (-10000, 6123) to (9930, 7799); 9% of it within an island's waters.
Run 6 open water, 5 km south of the stream: from (-10000, -7877) to (9930, -6201); 0% of it within an island's waters.
Run 7 across the belts, south to north through the sea's middle: from (0, -8369) to (0, 11631); 8% of it within an island's waters.

Shoals within reach of each run (all shoals / open-sea shoals), today and gathered:

| run | 100 m today | 100 m gathered | 250 m today | 250 m gathered | 500 m today | 500 m gathered |
|---|---|---|---|---|---|---|
| 1 along the north foam line | 265 / 180 | 600 / 515 | 623 / 416 | 1448 / 1241 | 1205 / 889 | 2676 / 2357 |
| 2 along the south foam line | 223 / 223 | 608 / 608 | 532 / 532 | 1502 / 1502 | 1058 / 1055 | 2683 / 2680 |
| 3 open water, 7 km north of the stream | 229 / 229 | 181 / 181 | 597 / 597 | 476 / 476 | 1146 / 1146 | 905 / 905 |
| 4 open water, 5 km north of the stream | 231 / 231 | 167 / 167 | 567 / 567 | 437 / 437 | 1127 / 1127 | 884 / 884 |
| 5 open water, 9 km north of the stream | 229 / 198 | 196 / 165 | 574 / 503 | 478 / 407 | 1167 / 1045 | 942 / 820 |
| 6 open water, 5 km south of the stream | 217 / 217 | 167 / 167 | 553 / 553 | 443 / 443 | 1116 / 1116 | 875 / 875 |
| 7 across the belts, south to north through the sea's middle | 236 / 212 | 252 / 228 | 603 / 539 | 638 / 574 | 1166 / 1060 | 1236 / 1128 |

Within 100 m, open-sea shoals: along a foam line 201.5 today, 561.5 gathered; an open run 218.8 today, 170 gathered; foam over open 0.9x today, 3.3x gathered.
Within 250 m, open-sea shoals: along a foam line 474 today, 1371.5 gathered; an open run 555 today, 440.8 gathered; foam over open 0.9x today, 3.1x gathered.
Within 500 m, open-sea shoals: along a foam line 972 today, 2518.5 gathered; an open run 1108.5 today, 871 gathered; foam over open 0.9x today, 2.9x gathered.

A line dropped at a spot of the open sea (every 25 m), the share of spots inside a shoal's reach (LineShoal.Holds):

| open sea | today | gathered |
|---|---|---|
| within about 470 m of a foam line | 20% | 50% |
| an eddy off a point or an outflow | 21% | 47% |
| thin water | 21% | 17% |
| all open sea | 21% | 20% |

The floor tried (the rule's weight in thin water against 1 on a foam line), the same count of open-sea shoals each time:

| floor | multiplier | thin water's shoals a km2 (today 57.1) | on a foam line's band | foam run over open run, open-sea shoals within 250 m |
|---|---|---|---|---|
| 1 | 0.925 | 53.2 | 88.4 | 775 over 520, 1.5x |
| 0.5 | 1.727 | 50.0 | 115.8 | 999 over 489, 2.0x |
| 0.25 | 3.086 | 44.9 | 157.3 | 1372 over 441, 3.1x |
| 0.1 | 6.012 | 35.6 | 233.5 | 2021 over 338, 6.0x |
| 0.05 | 9.18 | 27.5 | 296.2 | 2551 over 263, 9.7x |
| 0 | 45.641 | 3.9 | 400.5 | 3527 over 30, 116.6x |

