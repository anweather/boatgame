# #1130 (B418, B419): the numbers

`dotnet run -c Release --project core/Experiments/E1130 -- <sea|held|free|ablate|towed|sail> <out.md> [-sea-drift]`

## The sea's drift

Down the waves' way, m/s: at fixed points on the surface over whole periods (64 points over 300 m, 600 s), and a speck carried by the water's velocity (32 specks, 600 s); real water's Stokes drift at the surface is sum a^2 k omega for the speck and half that at a fixed point.

| sea | sharpness q | Stokes (real speck) | real fixed point | fixed point, now | speck, now | fixed point, drift on | speck, drift on |
|---|---|---|---|---|---|---|---|
| the scripted run's swell (1.29 m, 101 m) | 4.00 | 0.024 | 0.012 | -0.048 | -0.036 | 0.012 | 0.024 |
| that swell under a level 2 wind sea the same way | 1.98 | 0.101 | 0.050 | -0.100 | -0.050 | 0.050 | 0.104 |
| a 1.5 m swell 60 m long | 3.59 | 0.064 | 0.032 | -0.115 | -0.083 | 0.032 | 0.064 |
| a 3 m swell 60 m long | 2.28 | 0.242 | 0.121 | -0.275 | -0.162 | 0.121 | 0.246 |

## Each hull held in place

Held from moving along or turning, free to heave, roll and pitch, 5 minutes after 20 s settling; the mean push of each kind down the waves' way, N (+ down-wave). Breaking crests on where the sea has wind.

| boat | sea | heading off the waves | drift | buoyancy | skin | pressure | suction | eddies | slamming | wave-making | all | all per tonne |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| the raft | swell | 0 | off | 1 | -1 | -0 | -0 | 0 | 0 | -0 | -0 | -0.5 |
| the raft | swell | 0 | on | 1 | -0 | 0 | -0 | 0 | 0 | 0 | 1 | 1.1 |
| the raft | swell | 90 | off | 1 | -1 | -0 | -0 | 0 | 0 | 0 | 0 | 0.3 |
| the raft | swell | 90 | on | 1 | -0 | 0 | 0 | 0 | 0 | -0 | 2 | 1.8 |
| the raft | swell + level 2 | 0 | off | 24 | -2 | -2 | -1 | -1 | -1 | -0 | 18 | 21.7 |
| the raft | swell + level 2 | 0 | on | 24 | 0 | 0 | -0 | -1 | -1 | 0 | 23 | 28.3 |
| the raft | swell + level 2 | 90 | off | 14 | -2 | -2 | -1 | -2 | 0 | 0 | 7 | 8.9 |
| the raft | swell + level 2 | 90 | on | 14 | 0 | 0 | 0 | -2 | 0 | 0 | 13 | 16.2 |
| the dugout | swell | 0 | off | 2 | -0 | 0 | -0 | 0 | 0 | -0 | 1 | 5.1 |
| the dugout | swell | 0 | on | 1 | -0 | 0 | -0 | 0 | 0 | 0 | 2 | 6.8 |
| the dugout | swell | 90 | off | 2 | -0 | -9 | -5 | 0 | 0 | 0 | -12 | -45.1 |
| the dugout | swell | 90 | on | 2 | -0 | 3 | 1 | 0 | 0 | 0 | 7 | 25.1 |
| the dugout | swell + level 2 | 0 | off | 14 | -0 | -62 | -36 | 4 | -0 | 0 | -79 | -305.8 |
| the dugout | swell + level 2 | 0 | on | 10 | 0 | 5 | 1 | -1 | 0 | 0 | 16 | 60.5 |
| the dugout | swell + level 2 | 90 | off | 9 | -1 | -39 | -13 | 0 | 0 | -0 | -44 | -167.9 |
| the dugout | swell + level 2 | 90 | on | 9 | 0 | 2 | 6 | 1 | 0 | 0 | 18 | 68.4 |
| the village canoe | swell | 0 | off | 2 | -0 | 0 | -0 | 0 | 0 | -0 | 2 | 4.7 |
| the village canoe | swell | 0 | on | 2 | -0 | 0 | 0 | 0 | 0 | 0 | 2 | 6.3 |
| the village canoe | swell | 90 | off | 2 | -0 | -15 | -9 | -0 | 0 | -0 | -22 | -68.5 |
| the village canoe | swell | 90 | on | 2 | -0 | 4 | 1 | -0 | 0 | -0 | 7 | 20.1 |
| the village canoe | swell + level 2 | 0 | off | 18 | -1 | -1 | -1 | -2 | 0 | -0 | 13 | 32.8 |
| the village canoe | swell + level 2 | 0 | on | 17 | 0 | 1 | -0 | -2 | 0 | 0 | 15 | 38.2 |
| the village canoe | swell + level 2 | 90 | off | 21 | -1 | -61 | -29 | -1 | 0 | 0 | -69 | -213.1 |
| the village canoe | swell + level 2 | 90 | on | 21 | 0 | 26 | 10 | -1 | 0 | 0 | 56 | 99.0 |
| the ship | swell | 0 | off | -22 | -13 | 3 | -3 | 40 | 0 | -0 | 5 | 0.0 |
| the ship | swell | 0 | on | -22 | -3 | 4 | -2 | 40 | 0 | 0 | 17 | 0.1 |
| the ship | swell | 90 | off | 13 | -9 | -756 | -315 | -19 | 0 | 0 | -1087 | -7.6 |
| the ship | swell | 90 | on | 18 | -4 | -120 | 31 | -18 | -0 | -0 | -93 | -0.7 |
| the ship | swell + level 2 | 0 | off | 613 | -26 | 31 | -15 | -339 | 27 | -0 | 292 | 2.0 |
| the ship | swell + level 2 | 0 | on | 609 | 21 | 56 | -4 | -340 | 28 | 0 | 370 | 2.6 |
| the ship | swell + level 2 | 90 | off | -74 | -21 | -937 | -660 | -54 | 70 | -0 | -1674 | -11.7 |
| the ship | swell + level 2 | 90 | on | -208 | 12 | 1347 | 429 | -32 | 73 | 0 | 1620 | 11.3 |

Without the breaking crests' surge (the level 2 sea):

| boat | heading | drift | all, N | all per tonne |
|---|---|---|---|---|
| the raft | 0 | off | 17 | 21.3 |
| the raft | 0 | on | 23 | 27.8 |
| the raft | 90 | off | 7 | 8.5 |
| the raft | 90 | on | 13 | 15.7 |
| the dugout | 0 | off | 6 | 19.1 |
| the dugout | 0 | on | 20 | 77.3 |
| the dugout | 90 | off | -47 | -181.5 |
| the dugout | 90 | on | 14 | 52.1 |
| the village canoe | 0 | off | 12 | 33.5 |
| the village canoe | 0 | on | 15 | 39.1 |
| the village canoe | 90 | off | -62 | -191.6 |
| the village canoe | 90 | on | 42 | 127.4 |
| the ship | 0 | off | 291 | 2.0 |
| the ship | 0 | on | 369 | 2.6 |
| the ship | 90 | off | -1705 | -11.9 |
| the ship | 90 | on | 1587 | 11.1 |

## Each hull let go with no drive

No sail, oars or wind, free in every way, 5 minutes after 20 s settling: m a minute down the waves' way, across it, and along her mean keel; then the speck's drift for the same sea (m a minute) beside it.

| boat | sea | heading off the waves | drift | down-wave | across | along keel | speck |
|---|---|---|---|---|---|---|---|
| the raft | swell | 0 | off | -1.4 | 2.9 | 2.7 | -2.1 |
| the raft | swell | 0 | on | 2.2 | 2.6 | 2.8 | 1.5 |
| the raft | swell | 90 | off | -1.5 | -3.5 | 3.4 | -2.1 |
| the raft | swell | 90 | on | 2.6 | -6.7 | 6.8 | 1.5 |
| the raft | swell + level 2 | 0 | off | 7.6 | -19.3 | 20.7 | -3.0 |
| the raft | swell + level 2 | 0 | on | 25.2 | 8.7 | 25.4 | 6.2 |
| the raft | swell + level 2 | 90 | off | 15.9 | -7.0 | 16.5 | -3.0 |
| the raft | swell + level 2 | 90 | on | 18.0 | -11.1 | 19.0 | 6.2 |
| the dugout | swell | 0 | off | 5.4 | -2.7 | 6.0 | -2.1 |
| the dugout | swell | 0 | on | 9.5 | -1.7 | 9.7 | 1.5 |
| the dugout | swell | 90 | off | -1.0 | -1.8 | 1.7 | -2.1 |
| the dugout | swell | 90 | on | 2.2 | -1.5 | 1.3 | 1.5 |
| the dugout | swell + level 2 | 0 | off | 36.0 | -2.2 | 36.1 | -3.0 |
| the dugout | swell + level 2 | 0 | on | 35.9 | 0.3 | 35.9 | 6.2 |
| the dugout | swell + level 2 | 90 | off | -1.1 | -2.6 | 2.8 | -3.0 |
| the dugout | swell + level 2 | 90 | on | 12.4 | -10.3 | 12.7 | 6.2 |
| the village canoe | swell | 0 | off | 2.6 | 3.0 | 3.9 | -2.1 |
| the village canoe | swell | 0 | on | 5.7 | 2.4 | 6.0 | 1.5 |
| the village canoe | swell | 90 | off | -1.2 | -1.6 | 1.3 | -2.1 |
| the village canoe | swell | 90 | on | 2.2 | -1.9 | 2.0 | 1.5 |
| the village canoe | swell + level 2 | 0 | off | 11.5 | 7.5 | 12.9 | -3.0 |
| the village canoe | swell + level 2 | 0 | on | 14.6 | 4.7 | 11.0 | 6.2 |
| the village canoe | swell + level 2 | 90 | off | 2.1 | -8.7 | 8.8 | -3.0 |
| the village canoe | swell + level 2 | 90 | on | 11.1 | -8.6 | 10.1 | 6.2 |
| the ship | swell | 0 | off | -5.4 | 0.0 | -4.3 | -2.1 |
| the ship | swell | 0 | on | -2.4 | -0.2 | -1.9 | 1.5 |
| the ship | swell | 90 | off | -2.5 | -5.9 | 6.0 | -2.1 |
| the ship | swell | 90 | on | 1.5 | -4.2 | 4.2 | 1.5 |
| the ship | swell + level 2 | 0 | off | 20.6 | 26.9 | 33.8 | -3.0 |
| the ship | swell + level 2 | 0 | on | 37.9 | 37.5 | 53.3 | 6.2 |
| the ship | swell + level 2 | 90 | off | -0.3 | -43.8 | 43.5 | -3.0 |
| the ship | swell + level 2 | 90 | on | 5.6 | -32.3 | 27.1 | 6.2 |

## Let go, one part taken away

The scripted run's swell under a level 2 wind sea the same way, the drift on, bow down the waves, 5 minutes: m a minute down the waves and along her mean keel.

| boat | part | down-wave | along keel |
|---|---|---|---|
| the raft | as is | 25.2 | 25.4 |
| the raft | no breaking crests | 26.1 | 26.8 |
| the raft | no slamming | 29.0 | 30.7 |
| the raft | no eddies | 14.2 | 20.7 |
| the raft | suction as pressure | 23.0 | 22.1 |
| the raft | no wave-making drag | 30.7 | 33.1 |
| the raft | half the time step | 28.9 | 29.1 |
| the raft | yaw held | 36.8 | 36.8 |
| the dugout | as is | 35.9 | 35.9 |
| the dugout | no breaking crests | 32.2 | 32.2 |
| the dugout | no slamming | 33.5 | 33.6 |
| the dugout | no eddies | 28.9 | 28.9 |
| the dugout | suction as pressure | 31.9 | 31.9 |
| the dugout | no wave-making drag | 31.8 | 31.8 |
| the dugout | half the time step | 39.3 | 39.3 |
| the dugout | yaw held | 22.0 | 21.9 |
| the ship | as is | 37.9 | 53.3 |
| the ship | no breaking crests | 38.0 | 53.2 |
| the ship | no slamming | 37.4 | 53.2 |
| the ship | no eddies | 31.2 | 60.0 |
| the ship | suction as pressure | 37.5 | 48.3 |
| the ship | no wave-making drag | 37.9 | 53.3 |
| the ship | half the time step | 38.0 | 53.2 |
| the ship | yaw held | 44.3 | 44.6 |

## Towed through still water

Each hull held at a steady speed along her keel on flat water for 30 s: the water's mean drag along the keel and the body's own damping (mass times linearDamping times speed), N.

| boat | speed m/s | water's drag | damping | together |
|---|---|---|---|---|
| the raft | 0.25 | 3 | 2 | 5 |
| the raft | 0.50 | 10 | 4 | 15 |
| the raft | 1.00 | 35 | 8 | 44 |
| the dugout | 0.25 | 1 | 1 | 2 |
| the dugout | 0.50 | 3 | 1 | 4 |
| the dugout | 1.00 | 10 | 3 | 12 |
| the village canoe | 0.25 | 1 | 1 | 2 |
| the village canoe | 0.50 | 4 | 2 | 5 |
| the village canoe | 1.00 | 12 | 3 | 15 |
| the ship | 0.25 | 26 | 35 | 61 |
| the ship | 0.50 | 85 | 70 | 155 |
| the ship | 1.00 | 298 | 140 | 438 |

## Under sail, the sea's drift off

Every boat off a level 2 wind and its sea, every sail set, steered (B285's reach):

| boat | off the wind | knots | leeway, degrees | to windward, knots | heel |
|---|---|---|---|---|---|
| the raft | 45 | 4.54 | 25.7 | +0.05 | 3.4 |
| the raft | 60 | 5.99 | 26.9 | -1.72 | 4.2 |
| the raft | 90 | 7.82 | 18.4 | -4.14 | 3.9 |
| the raft | 135 | 8.15 | 9.3 | -7.11 | 2.7 |
| the raft | 180 | 7.98 | 2.5 | -7.96 | 1.4 |
| the dugout | 45 | 4.76 | 1.1 | -3.30 | 171.7 |
| the dugout | 60 | 4.64 | 0.2 | -2.31 | 173.1 |
| the dugout | 90 | 4.08 | 2.3 | -0.21 | 163.5 |
| the dugout | 135 | 7.93 | 0.4 | -5.67 | 7.6 |
| the dugout | 180 | 7.64 | 0.2 | -7.64 | 8.1 |
| the village canoe | 45 | 4.39 | 6.3 | +2.33 | 4.0 |
| the village canoe | 60 | 6.04 | 3.9 | +2.28 | 4.3 |
| the village canoe | 90 | 7.84 | 1.8 | -0.48 | 4.9 |
| the village canoe | 135 | 7.67 | 0.0 | -5.40 | 3.6 |
| the village canoe | 180 | 7.08 | 0.7 | -7.08 | 3.4 |
| the ship | 45 | 4.08 | 7.7 | +2.00 | 3.4 |
| the ship | 60 | 7.56 | 4.2 | +2.80 | 3.3 |
| the ship | 90 | 15.00 | 1.9 | -1.01 | 4.7 |
| the ship | 135 | 16.60 | 0.3 | -11.52 | 3.3 |
| the ship | 180 | 12.54 | 0.1 | -12.54 | 0.7 |

The raft in the scripted run's swell, sail trimmed, wind level 1 toward +z (m/s down the wind, across it):

| way | down | across | heading |
|---|---|---|---|
| no swell | 1.947 | 0.673 | 20.4 |
| the swell astern | 1.912 | 0.126 | 2.1 |
| the swell on the quarter | 2.040 | -0.247 | -3.7 |
| the swell abeam | 2.004 | -0.066 | -4.6 |

The ship on her courses in the scripted run's swell, wind level 2:

| course | knots | leeway, degrees | heel |
|---|---|---|---|
| across | 14.99 | 1.9 | 4.9 |
| broad | 16.83 | 0.2 | 3.1 |
| running | 12.43 | 0.1 | 1.9 |

## Under sail, the sea's drift on

Every boat off a level 2 wind and its sea, every sail set, steered (B285's reach):

| boat | off the wind | knots | leeway, degrees | to windward, knots | heel |
|---|---|---|---|---|---|
| the raft | 45 | 4.41 | 28.2 | -0.09 | 3.8 |
| the raft | 60 | 5.98 | 29.3 | -1.93 | 4.1 |
| the raft | 90 | 7.65 | 21.6 | -4.49 | 4.3 |
| the raft | 135 | 8.25 | 11.1 | -7.35 | 3.3 |
| the raft | 180 | 7.92 | 3.2 | -7.89 | 1.3 |
| the dugout | 45 | 4.97 | 1.6 | -3.61 | 172.6 |
| the dugout | 60 | 4.58 | 3.4 | -2.53 | 173.2 |
| the dugout | 90 | 2.45 | 4.8 | -0.52 | 143.1 |
| the dugout | 135 | 7.39 | 0.9 | -5.29 | 9.7 |
| the dugout | 180 | 7.65 | 0.1 | -7.65 | 8.4 |
| the village canoe | 45 | 4.11 | 9.1 | +2.02 | 4.0 |
| the village canoe | 60 | 5.71 | 6.4 | +1.90 | 4.3 |
| the village canoe | 90 | 5.10 | 1.3 | -0.84 | 37.7 |
| the village canoe | 135 | 7.02 | 1.6 | -5.07 | 3.8 |
| the village canoe | 180 | 7.40 | 0.2 | -7.40 | 3.3 |
| the ship | 45 | 3.86 | 11.1 | +1.72 | 3.8 |
| the ship | 60 | 7.35 | 6.0 | +2.54 | 3.3 |
| the ship | 90 | 14.59 | 2.5 | -0.99 | 4.9 |
| the ship | 135 | 16.52 | 1.1 | -11.90 | 3.2 |
| the ship | 180 | 12.07 | 0.3 | -12.07 | 0.8 |

The raft in the scripted run's swell, sail trimmed, wind level 1 toward +z (m/s down the wind, across it):

| way | down | across | heading |
|---|---|---|---|
| no swell | 1.944 | 0.611 | 21.8 |
| the swell astern | 2.131 | 0.063 | 1.0 |
| the swell on the quarter | 2.125 | -0.322 | -6.5 |
| the swell abeam | 2.155 | 0.040 | -1.2 |

The ship on her courses in the scripted run's swell, wind level 2:

| course | knots | leeway, degrees | heel |
|---|---|---|---|
| across | 15.12 | 2.6 | 4.6 |
| broad | 16.45 | 0.0 | 3.2 |
| running | 12.37 | 0.5 | 1.8 |

