# E1295 numbers

The boats: the raft sails 3.6, 6.0, 7.8, 8.2, 8.0 knots at 40, 60, 90, 135 and 180 degrees off a fresh wind (sailing.mjs speeds, as #1143) and is rowed by one at 4.79 knots (QuickRun.RowedInACalm); the ship 6.2, 10.3, 13.5, 13.9, 14.2 knots (ShipPlan.PlannedKnots across, broad and running; closer to the wind the raft's shares of her reach) and is rowed at 6.27 knots (QuickRun.ShipRowedInACalm, one at her station).

## Sight

The world's radius in the drawing is 2000 km (worldRadiusKm), so the sea falls away and the horizon is near. One pixel at 1280x720 and 60 degrees is 0.083 degrees. The glassy disc shows as a band between its near edge and its far edge (or the horizon); it is seen when the band is one pixel tall or more.

| eye | height | horizon | sighted at, 2 km disc | 5 km disc | 8 km disc | band at 5 km off | 2 km | 1 km | 0.5 km |
|---|---|---|---|---|---|---|---|---|---|
| raft's deck | 1.8 m | 2.7 km | 686 m | 686 m | 686 m | 0.0 px | 0.0 px | 0.5 px | 1.6 px |
| ship's wheel | 6.7 m | 5.2 km | 1803 m | 1875 m | 1875 m | 0.0 px | 0.9 px | 3.0 px | 7.5 px |
| ship's crow's nest | 14.9 m | 7.7 km | 3031 m | 3323 m | 3323 m | 0.3 px | 2.8 px | 7.7 px | 17.8 px |

## How much of the time a place is in a calm

Today's calm holds a place (its wind under half) 9.9 % of the time. The trial's calms behind storms 2.7 %; its own lattice, 14.0 km apart, gave 19.1 %, so it is set 22.7 km apart for 7.0 %: 9.6 % in all, the same budget of still air as today.

## Crossings

Seeds 1, 2, 3; 16 places over the open sea 25 and 50 km round home; a 12 km crossing through each on 8 courses, one starting every 15 minutes over days 2 to 18 of the pace. A boat is held while the wind there is under half its own. Her crew either rows (one hand at the oars whenever rowing is faster than sailing, calm or not) or waits for the wind. The wind blows along the seed's steering way: light is 0.55 of the fresh wind's sailing speeds.

Today's calm (Calm.Regional, the real one), holding her course (there is nothing to steer by):

| wind | crew | boat | crossings | met a calm | calms an hour | in the calm, median | delay when met, median / 90% |
|---|---|---|---|---|---|---|---|
| light | rows | raft | 8448 | 81 % | 0.60 | 9.8 min | -0.0 / -0.0 min |
| light | rows | ship | 8448 | 70 % | 0.74 | 8.3 min | 1.3 / 3.2 min |
| light | waits | raft | 8448 | 88 % | 0.38 | 16.0 min | 12.6 / 25.7 min |
| light | waits | ship | 8448 | 75 % | 0.53 | 10.2 min | 10.4 / 22.4 min |
| fresh | rows | raft | 8448 | 72 % | 0.69 | 8.7 min | 2.9 / 6.7 min |
| fresh | rows | ship | 8448 | 58 % | 0.85 | 7.8 min | 2.8 / 6.9 min |
| fresh | waits | raft | 8448 | 74 % | 0.55 | 10.0 min | 10.1 / 21.7 min |
| fresh | waits | ship | 8448 | 59 % | 0.75 | 8.3 min | 8.2 / 16.3 min |

The calm discs, holding her course against skirting the disc she sees (its near edge one pixel or more tall at 1280x720 and 60 degrees from her eye, and at least half settled; she steers for a line 300 m clear of its edge, allowing for its drift), or out of one settling round her. Choosing well is the better of holding on and skirting, crossing by crossing. Every column after the first two counts only the crossings that met a calm when held:

| wind | crew | boat, eye | met a calm (held) | discs an hour | in the calm, median | delay held, median / 90% | sighted from outside | at, median | of those, cleared | of those, her mark in the calm | cleared in all | delay always skirting, median / 90% | delay choosing well, median / 90% | saved by skirting, median / 90% |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| light | rows | raft, deck | 38 % | 0.33 | 16.2 min | -0.0 / -0.0 min | 55 % | 672 m | 73 % | 11 % | 44 % | 3.3 / 26.6 min | -0.0 / -0.0 min | -3.3 / 0.0 min |
| light | rows | ship, wheel | 36 % | 0.44 | 13.3 min | 1.1 / 4.7 min | 60 % | 1847 m | 71 % | 14 % | 46 % | 3.6 / 27.0 min | 0.9 / 4.3 min | -1.8 / 0.2 min |
| light | rows | ship, crow's nest | 36 % | 0.44 | 13.3 min | 1.1 / 4.7 min | 62 % | 2932 m | 69 % | 14 % | 46 % | 3.6 / 27.0 min | 0.8 / 4.3 min | -1.8 / 0.3 min |
| light | waits | raft, deck | 43 % | 0.24 | 41.8 min | 28.3 / 79.2 min | 49 % | 676 m | 69 % | 11 % | 37 % | 24.9 / 78.8 min | 24.7 / 75.1 min | 0.0 / 18.7 min |
| light | waits | ship, wheel | 38 % | 0.32 | 37.7 min | 36.0 / 88.6 min | 56 % | 1848 m | 71 % | 15 % | 44 % | 23.3 / 76.3 min | 20.9 / 71.3 min | 0.5 / 44.2 min |
| light | waits | ship, crow's nest | 38 % | 0.32 | 37.7 min | 36.0 / 88.6 min | 57 % | 2615 m | 70 % | 15 % | 44 % | 23.1 / 76.3 min | 20.9 / 71.6 min | 0.5 / 44.7 min |
| fresh | rows | raft, deck | 37 % | 0.41 | 16.2 min | 3.1 / 13.4 min | 58 % | 669 m | 73 % | 13 % | 47 % | 5.5 / 28.8 min | 1.9 / 11.4 min | -1.2 / 4.3 min |
| fresh | rows | ship, wheel | 34 % | 0.57 | 13.3 min | 4.1 / 14.4 min | 63 % | 1837 m | 70 % | 16 % | 48 % | 5.1 / 29.0 min | 2.2 / 11.2 min | 0.0 / 7.2 min |
| fresh | rows | ship, crow's nest | 34 % | 0.57 | 13.3 min | 4.1 / 14.4 min | 64 % | 3206 m | 69 % | 16 % | 48 % | 5.1 / 29.3 min | 2.2 / 11.2 min | 0.0 / 7.2 min |
| fresh | waits | raft, deck | 38 % | 0.33 | 37.2 min | 35.6 / 88.1 min | 55 % | 670 m | 75 % | 13 % | 46 % | 22.2 / 75.5 min | 20.1 / 70.7 min | 0.7 / 43.5 min |
| fresh | waits | ship, wheel | 35 % | 0.46 | 34.5 min | 33.2 / 80.2 min | 60 % | 1836 m | 73 % | 17 % | 48 % | 16.0 / 67.8 min | 14.3 / 64.2 min | 1.3 / 49.5 min |
| fresh | waits | ship, crow's nest | 35 % | 0.46 | 34.5 min | 33.2 / 80.2 min | 61 % | 3169 m | 72 % | 17 % | 48 % | 16.0 / 68.0 min | 14.2 / 64.2 min | 1.3 / 50.0 min |

## The views

Drawn at 1280x720, 60 degrees up and down as the game's camera, the eye level; the insets at the top left are the red box round the horizon in the middle, 6 times, this view over the same view with no calm. The sea: the core's waves for a wind level 1.25 (about 5 m/s) with the default swell, its ripples by that wind; inside the calm the waves of no wind (the swell alone) and the ripples of none. The calm disc is 5 km across. The rows changed are the rows of the middle 200 columns whose brightness the calm moves by 3% or more against the same view with no calm.

| view | sky | eye | to the near edge | rows changed by the calm (3% or more) | most change in a row |
|---|---|---|---|---|---|
| view-raft-5km-clear.png | clear | 1.8 m | 5000 m | 0 | 0% |
| view-raft-2km-clear.png | clear | 1.8 m | 2000 m | 0 | 0% |
| view-raft-0.5km-clear.png | clear | 1.8 m | 500 m | 2 | +82% |
| view-raft-edge-clear.png | clear | 1.8 m | 50 m | 47 | +90% |
| view-nest-5km-clear.png | clear | 14.9 m | 5000 m | 0 | 0% |
| view-nest-2km-clear.png | clear | 14.9 m | 2000 m | 3 | +71% |
| view-today-raft-2km-clear.png | clear | 1.8 m | 2000 m | 0 | +1% |
| view-today-raft-0.5km-clear.png | clear | 1.8 m | 500 m | 320 | +38% |
| view-raft-5km-overcast.png | overcast | 1.8 m | 5000 m | 0 | 0% |
| view-raft-2km-overcast.png | overcast | 1.8 m | 2000 m | 0 | 0% |
| view-raft-0.5km-overcast.png | overcast | 1.8 m | 500 m | 2 | +21% |
| view-raft-edge-overcast.png | overcast | 1.8 m | 50 m | 35 | +22% |
| view-nest-5km-overcast.png | overcast | 14.9 m | 5000 m | 0 | 0% |
| view-nest-2km-overcast.png | overcast | 14.9 m | 2000 m | 3 | +20% |
| view-today-raft-2km-overcast.png | overcast | 1.8 m | 2000 m | 0 | 0% |
| view-today-raft-0.5km-overcast.png | overcast | 1.8 m | 500 m | 85 | +13% |
