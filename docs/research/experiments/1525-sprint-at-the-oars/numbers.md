# #1525: the numbers

The trial's rule: sprint x1.5 power, stroke 1.5 s (40 a minute) against the design's; weariness fills in 90 s of sprinting, empties in 240 s rowing steady or 90 s resting; spent, the crew row at 1 - 0.5 x weariness of their steady power.

## the ship from rest

| plan | 90 s: distance (m) | 180 s: distance (m) | 300 s: distance (m) | top speed (knots) | speed 90 to 150 s, mean (knots) | least speed after the sprint (knots) |
|---|---|---|---|---|---|---|
| steady | 226 | 516 | 902 | 6.35 | 6.25 |  |
| sprinted from the start until spent | 267 | 528 | 882 | 7.21 | 5.75 | 5.28 |
| sprinted 45 s | 246 | 527 | 914 | 6.72 | 6.00 | 5.84 |

Speed every 5 s (knots), steady / sprinted from the start:

| s | 0 | 25 | 50 | 75 | 100 | 125 | 150 | 175 | 200 | 225 | 250 | 275 | 300 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| steady | 0.00 | 4.44 | 5.80 | 6.10 | 6.31 | 6.24 | 6.24 | 6.34 | 6.22 | 6.27 | 6.31 | 6.19 | 6.30 |
| sprinted from the start until spent | 0.00 | 5.42 | 6.84 | 7.03 | 6.30 | 5.42 | 5.34 | 5.44 | 5.47 | 5.70 | 5.80 | 5.88 | 6.12 |

## the log raft from rest

| plan | 90 s: distance (m) | 180 s: distance (m) | 300 s: distance (m) | top speed (knots) | speed 90 to 150 s, mean (knots) | least speed after the sprint (knots) |
|---|---|---|---|---|---|---|
| steady | 219 | 441 | 736 | 5.23 | 4.78 |  |
| sprinted from the start until spent | 283 | 469 | 743 | 6.73 | 3.96 | 3.55 |
| sprinted 45 s | 244 | 460 | 756 | 6.73 | 4.63 | 4.10 |

Speed every 5 s (knots), steady / sprinted from the start:

| s | 0 | 25 | 50 | 75 | 100 | 125 | 150 | 175 | 200 | 225 | 250 | 275 | 300 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| steady | 0.00 | 5.04 | 4.77 | 4.59 | 5.05 | 4.64 | 4.71 | 5.03 | 4.54 | 4.85 | 4.95 | 4.52 | 5.00 |
| sprinted from the start until spent | 0.00 | 6.31 | 6.38 | 5.88 | 3.87 | 3.74 | 4.09 | 4.29 | 4.06 | 4.56 | 4.48 | 4.42 | 4.93 |

## the ship rams a moored canoe, from her cruising speed

Arrival time (s), speed at the canoe (m/s) and the canoe's hole (litres a second, `Ramming.Strike` beam-on) by when the sprint begins.

| from (m) | never sprinted | sprinted from the start | sprinted for the last 50 m | sprinted for the last 100 m | the hardest blow: sprinted with this much left (m) |
|---|---|---|---|---|---|
| 100 | 31 s, 3.21 m/s, 4.4 L/s | 29 s, 3.62 m/s, 6.1 L/s | 30 s, 3.48 m/s, 5.5 L/s | 29 s, 3.62 m/s, 6.1 L/s | 84 m left: 29 s, 3.63 m/s, 6.2 L/s |
| 200 | 62 s, 3.23 m/s, 4.5 L/s | 56 s, 3.71 m/s, 6.5 L/s | 61 s, 3.54 m/s, 5.8 L/s | 60 s, 3.66 m/s, 6.3 L/s | 200 m left: 56 s, 3.71 m/s, 6.5 L/s |
| 300 | 93 s, 3.25 m/s, 4.6 L/s | 83 s, 3.72 m/s, 6.6 L/s | 92 s, 3.56 m/s, 5.9 L/s | 91 s, 3.63 m/s, 6.2 L/s | 300 m left: 83 s, 3.72 m/s, 6.6 L/s |
| 500 | 155 s, 3.24 m/s, 4.5 L/s | 149 s, 2.72 m/s, 2.7 L/s | 154 s, 3.54 m/s, 5.7 L/s | 152 s, 3.64 m/s, 6.2 L/s | 242 m left: 148 s, 3.72 m/s, 6.6 L/s |
| 800 | 248 s, 3.19 m/s, 4.3 L/s | 254 s, 3.00 m/s, 3.6 L/s | 247 s, 3.52 m/s, 5.7 L/s | 246 s, 3.64 m/s, 6.2 L/s | 284 m left: 239 s, 3.72 m/s, 6.6 L/s |

## the log raft rams a moored canoe, from her cruising speed

Arrival time (s), speed at the canoe (m/s) and the canoe's hole (litres a second, `Ramming.Strike` beam-on) by when the sprint begins.

| from (m) | never sprinted | sprinted from the start | sprinted for the last 50 m | sprinted for the last 100 m | the hardest blow: sprinted with this much left (m) |
|---|---|---|---|---|---|
| 100 | 41 s, 2.59 m/s, 1.1 L/s | 32 s, 3.13 m/s, 2.1 L/s | 36 s, 3.03 m/s, 1.9 L/s | 32 s, 3.13 m/s, 2.1 L/s | 26 m left: 38 s, 3.33 m/s, 2.6 L/s |
| 200 | 81 s, 2.33 m/s, 0.8 L/s | 63 s, 3.09 m/s, 2.0 L/s | 77 s, 3.34 m/s, 2.6 L/s | 72 s, 3.23 m/s, 2.3 L/s | 52 m left: 77 s, 3.34 m/s, 2.6 L/s |
| 300 | 122 s, 2.60 m/s, 1.1 L/s | 96 s, 1.89 m/s, 0.3 L/s | 117 s, 3.03 m/s, 1.9 L/s | 113 s, 3.18 m/s, 2.2 L/s | 29 m left: 119 s, 3.34 m/s, 2.6 L/s |
| 500 | 203 s, 2.60 m/s, 1.1 L/s | 193 s, 2.13 m/s, 0.5 L/s | 198 s, 3.04 m/s, 1.9 L/s | 194 s, 3.21 m/s, 2.3 L/s | 32 m left: 200 s, 3.35 m/s, 2.6 L/s |
| 800 | 325 s, 2.35 m/s, 0.8 L/s | 323 s, 2.33 m/s, 0.8 L/s | 306 s, 3.23 m/s, 2.4 L/s | 306 s, 3.23 m/s, 2.4 L/s | 258 m left: 301 s, 3.33 m/s, 2.6 L/s |

The canoe's hole by the blow's speed (m/s): 1.0: ship 0.0, raft 0.0 L/s, 1.5: ship 0.3, raft 0.1 L/s, 2.0: ship 1.0, raft 0.4 L/s, 2.5: ship 2.1, raft 1.0 L/s, 3.0: ship 3.6, raft 1.9 L/s, 3.5: ship 5.6, raft 3.0 L/s

## the ship chasing her like, both cruising

The one behind sprints at 0 s; the one ahead answers after the delay. The gap (m) the one behind closes at most, when, and her speed over the one ahead's then (m/s); a chase that starts closer than that is a ram.

| the one ahead | the gap closed at most (m) | at (s) | closing then (m/s) |
|---|---|---|---|
| never answers | 36.9 | 100 | 0.50 at half that gap |
| answers after 0 s | 0.0 | 0 | 0.00 at half that gap |
| answers after 5 s | 2.2 | 76 | 0.07 at half that gap |
| answers after 10 s | 4.6 | 88 | 0.13 at half that gap |
| answers after 20 s | 9.2 | 89 | 0.33 at half that gap |
| answers after 30 s | 13.9 | 89 | 0.41 at half that gap |
| answers after 60 s | 27.0 | 91 | 0.43 at half that gap |

Neither sprints, or both at once: the gap holds. The one ahead sprinting first and the one behind after the delay: she opens the gap by the same amounts.

## the log raft chasing her like, both cruising

The one behind sprints at 0 s; the one ahead answers after the delay. The gap (m) the one behind closes at most, when, and her speed over the one ahead's then (m/s); a chase that starts closer than that is a ram.

| the one ahead | the gap closed at most (m) | at (s) | closing then (m/s) |
|---|---|---|---|
| never answers | 64.3 | 92 | 0.95 at half that gap |
| answers after 0 s | 0.0 | 0 | 0.00 at half that gap |
| answers after 5 s | 3.8 | 11 | 0.85 at half that gap |
| answers after 10 s | 7.5 | 16 | 1.01 at half that gap |
| answers after 20 s | 14.6 | 25 | 0.92 at half that gap |
| answers after 30 s | 21.9 | 35 | 0.43 at half that gap |
| answers after 60 s | 43.5 | 64 | 0.65 at half that gap |

Neither sprints, or both at once: the gap holds. The one ahead sprinting first and the one behind after the delay: she opens the gap by the same amounts.

## Her oars seen from her beam

A view 1920 px wide across 60 degrees (1663 px a radian); the oars' outboard 3.8 m, swept 22 degrees each way at a full stroke, the blade lifted 0.45 m in the recovery.

| from (m) | her length (px) | a blade's sweep fore and aft (px) | its lift (px) | the loom's thickness (px) | the blade's width (px) |
|---|---|---|---|---|---|
| 100 | 466 | 42.0 | 7.5 | 1.33 | 3.66 |
| 300 | 155 | 14.0 | 2.5 | 0.44 | 1.22 |
| 600 | 78 | 7.0 | 1.2 | 0.22 | 0.61 |
| 1000 | 47 | 4.2 | 0.7 | 0.13 | 0.37 |
| 2000 | 23 | 2.1 | 0.4 | 0.07 | 0.18 |

Steady: a stroke every 2.2 s (27 a minute); sprinting, every 1.5 s (40 a minute). In 10 s a watcher counts 4.5 strokes against 6.7.

## The game's own calm rowing beside these

- B349 the Log raft rowed ahead in a calm by one: 4.789 knots
- B273 Ship in a calm, one player at the rowing places, every oar pulling: 6.3 knots

