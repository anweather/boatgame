# #1329: the numbers

`dotnet run -c Release --project core/Experiments/E1329 -- all <folder>` (or `lever`, `storm`, `storm-sloped`, `storm-now`): every table below and the pictures beside it. The storm runs keep each run in `runs-*.txt` in the folder, so a second call only redraws. About 27 minutes a storm on four cores. "Heel a second before" reads 0 for a run that went over in its first second.

## The righting lever in still water

| raft | mass with crew (kg) | stiffness upright (m a radian) | greatest lever (m) | at (deg) | lever vanishes at (deg) | greatest lever holding her over (m) | at (deg) | stiffness upside down (m a radian) |
|---|---|---|---|---|---|---|---|---|
| 2.4 m nobody aboard | 745 | 5.88 | 0.782 | 24 | 90.4 | 0.786 | 158 | -6.15 |
| 2.4 m one on her middle | 820 | 5.32 | 0.741 | 23 | 86.0 | 0.798 | 156 | -5.65 |
| 2.4 m two on her middle | 895 | 4.83 | 0.706 | 22 | 82.2 | 0.806 | 155 | -5.22 |
| 2.4 m two on her high side | 895 | 4.83 | 0.846 | 21 | 83.4 | 0.943 | 157 | -5.22 |
| 3.0 m nobody aboard | 950 | 9.05 | 1.018 | 22 | 90.3 | 1.020 | 160 | -9.51 |
| 3.0 m two on her middle | 1100 | 7.82 | 0.951 | 20 | 85.1 | 1.024 | 158 | -8.29 |
| 3.0 m two on her high side | 1100 | 7.82 | 1.105 | 19 | 85.7 | 1.176 | 159 | -8.29 |
| 3.5 m nobody aboard | 1121 | 12.16 | 1.214 | 20 | 90.3 | 1.215 | 161 | -12.85 |
| 3.5 m two on her middle | 1271 | 10.79 | 1.151 | 19 | 86.4 | 1.210 | 160 | -11.40 |
| 3.5 m two on her high side | 1271 | 10.78 | 1.314 | 18 | 86.8 | 1.371 | 161 | -11.40 |
| the ship, nobody aboard | 142925 | 1.26 | 0.921 | 66 | 117.2 | 0.530 | 154 | -1.48 |

Every 5 degrees (m; above 0 rights her, below 0 turns her on over):

| heel (deg) | 2.4 m nobody aboard | 2.4 m one on her middle | 2.4 m two on her middle | 2.4 m two on her high side | 3.0 m nobody aboard | 3.0 m two on her middle | 3.0 m two on her high side | 3.5 m nobody aboard | 3.5 m two on her middle | 3.5 m two on her high side | the ship, nobody aboard |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | -0.000 | -0.000 | -0.000 | 0.151 | -0.000 | -0.000 | 0.163 | -0.000 | -0.000 | 0.171 | 0.001 |
| 5 | 0.469 | 0.432 | 0.399 | 0.549 | 0.675 | 0.612 | 0.775 | 0.854 | 0.796 | 0.967 | 0.110 |
| 10 | 0.662 | 0.629 | 0.599 | 0.747 | 0.896 | 0.841 | 1.002 | 1.096 | 1.046 | 1.214 | 0.216 |
| 15 | 0.738 | 0.704 | 0.674 | 0.819 | 0.982 | 0.926 | 1.084 | 1.188 | 1.137 | 1.302 | 0.321 |
| 20 | 0.772 | 0.736 | 0.704 | 0.846 | 1.016 | 0.951 | 1.105 | 1.214 | 1.150 | 1.311 | 0.420 |
| 25 | 0.781 | 0.739 | 0.700 | 0.837 | 1.011 | 0.934 | 1.083 | 1.197 | 1.124 | 1.279 | 0.512 |
| 30 | 0.767 | 0.718 | 0.674 | 0.805 | 0.982 | 0.897 | 1.039 | 1.158 | 1.078 | 1.226 | 0.593 |
| 35 | 0.738 | 0.683 | 0.635 | 0.759 | 0.939 | 0.846 | 0.980 | 1.103 | 1.018 | 1.158 | 0.663 |
| 40 | 0.698 | 0.639 | 0.587 | 0.702 | 0.884 | 0.786 | 0.911 | 1.037 | 0.947 | 1.078 | 0.723 |
| 45 | 0.649 | 0.586 | 0.531 | 0.638 | 0.820 | 0.717 | 0.833 | 0.961 | 0.867 | 0.988 | 0.774 |
| 50 | 0.593 | 0.528 | 0.470 | 0.567 | 0.748 | 0.642 | 0.747 | 0.876 | 0.779 | 0.889 | 0.817 |
| 55 | 0.532 | 0.464 | 0.405 | 0.491 | 0.670 | 0.561 | 0.655 | 0.783 | 0.685 | 0.783 | 0.843 |
| 60 | 0.466 | 0.396 | 0.336 | 0.411 | 0.586 | 0.475 | 0.557 | 0.685 | 0.585 | 0.671 | 0.884 |
| 65 | 0.396 | 0.324 | 0.263 | 0.327 | 0.497 | 0.385 | 0.454 | 0.580 | 0.481 | 0.553 | 0.921 |
| 70 | 0.322 | 0.250 | 0.189 | 0.240 | 0.404 | 0.292 | 0.348 | 0.471 | 0.372 | 0.431 | 0.892 |
| 75 | 0.245 | 0.173 | 0.112 | 0.151 | 0.307 | 0.196 | 0.239 | 0.358 | 0.260 | 0.305 | 0.830 |
| 80 | 0.167 | 0.095 | 0.035 | 0.061 | 0.208 | 0.099 | 0.128 | 0.242 | 0.147 | 0.177 | 0.755 |
| 85 | 0.087 | 0.016 | -0.043 | -0.030 | 0.108 | 0.001 | 0.015 | 0.125 | 0.032 | 0.047 | 0.669 |
| 90 | 0.006 | -0.063 | -0.121 | -0.121 | 0.006 | -0.097 | -0.097 | 0.006 | -0.083 | -0.083 | 0.576 |
| 95 | -0.074 | -0.142 | -0.197 | -0.210 | -0.095 | -0.194 | -0.209 | -0.113 | -0.198 | -0.213 | 0.476 |
| 100 | -0.154 | -0.219 | -0.272 | -0.298 | -0.196 | -0.290 | -0.319 | -0.230 | -0.311 | -0.340 | 0.371 |
| 105 | -0.233 | -0.295 | -0.345 | -0.384 | -0.295 | -0.384 | -0.426 | -0.346 | -0.421 | -0.465 | 0.263 |
| 110 | -0.310 | -0.368 | -0.415 | -0.467 | -0.392 | -0.474 | -0.530 | -0.460 | -0.528 | -0.587 | 0.155 |
| 115 | -0.384 | -0.438 | -0.482 | -0.546 | -0.486 | -0.561 | -0.630 | -0.569 | -0.631 | -0.704 | 0.048 |
| 120 | -0.455 | -0.505 | -0.544 | -0.620 | -0.575 | -0.643 | -0.725 | -0.674 | -0.729 | -0.815 | -0.058 |
| 125 | -0.522 | -0.567 | -0.603 | -0.689 | -0.660 | -0.720 | -0.814 | -0.773 | -0.822 | -0.920 | -0.159 |
| 130 | -0.584 | -0.624 | -0.655 | -0.752 | -0.739 | -0.791 | -0.896 | -0.866 | -0.907 | -1.017 | -0.254 |
| 135 | -0.640 | -0.676 | -0.702 | -0.809 | -0.811 | -0.855 | -0.970 | -0.952 | -0.985 | -1.106 | -0.342 |
| 140 | -0.690 | -0.720 | -0.742 | -0.858 | -0.876 | -0.911 | -1.036 | -1.029 | -1.054 | -1.185 | -0.418 |
| 145 | -0.732 | -0.757 | -0.774 | -0.898 | -0.932 | -0.958 | -1.092 | -1.097 | -1.113 | -1.254 | -0.479 |
| 150 | -0.764 | -0.783 | -0.796 | -0.927 | -0.978 | -0.995 | -1.137 | -1.152 | -1.161 | -1.310 | -0.519 |
| 155 | -0.783 | -0.797 | -0.806 | -0.942 | -1.009 | -1.018 | -1.167 | -1.194 | -1.195 | -1.351 | -0.529 |
| 160 | -0.784 | -0.792 | -0.796 | -0.938 | -1.020 | -1.022 | -1.176 | -1.215 | -1.210 | -1.371 | -0.497 |
| 165 | -0.760 | -0.761 | -0.759 | -0.904 | -1.001 | -0.994 | -1.152 | -1.202 | -1.191 | -1.357 | -0.407 |
| 170 | -0.696 | -0.686 | -0.675 | -0.823 | -0.930 | -0.909 | -1.070 | -1.130 | -1.109 | -1.277 | -0.266 |
| 175 | -0.528 | -0.502 | -0.477 | -0.627 | -0.737 | -0.690 | -0.853 | -0.918 | -0.874 | -1.044 | -0.130 |
| 180 | -0.041 | -0.037 | -0.034 | -0.185 | -0.050 | -0.043 | -0.207 | -0.058 | -0.051 | -0.222 | -0.000 |

## Adrift beam-on in the scripted run's storm before B515 (level 5.4, the sea at it, a 6 m swell 260 m long), Hs 12.9 m, five minutes from each of twelve starts, laid level and still as #1350 laid her

| beam (m) | crew | flipped over | stayed over 30 s on | most heel, median (deg) | the greatest crest at her weather edge, median (m) | the hardest breaking at her weather edge, median |
|---|---|---|---|---|---|---|
| 2.4 | nobody aboard | 0 of 12 | 0 of 0 | 49 | 7.4 | 0.98 |
| 2.4 | one on her middle | 2 of 12 | 2 of 2 | 41 | 6.2 | 0.75 |
| 2.4 | two on her middle | 2 of 12 | 2 of 2 | 39 | 6.4 | 0.75 |
| 2.4 | one on her weather side | 1 of 12 | 1 of 1 | 37 | 6.7 | 0.76 |
| 2.4 | two on her weather side | 1 of 12 | 1 of 1 | 37 | 6.8 | 0.81 |
| 3.0 | nobody aboard | 0 of 12 | 0 of 0 | 41 | 7.2 | 1.00 |
| 3.0 | one on her middle | 0 of 12 | 0 of 0 | 35 | 7.2 | 0.81 |
| 3.0 | two on her middle | 0 of 12 | 0 of 0 | 34 | 7.3 | 0.82 |
| 3.0 | one on her weather side | 0 of 12 | 0 of 0 | 33 | 7.3 | 0.82 |
| 3.0 | two on her weather side | 0 of 12 | 0 of 0 | 36 | 7.4 | 0.83 |
| 3.5 | nobody aboard | 0 of 12 | 0 of 0 | 40 | 7.8 | 0.97 |
| 3.5 | one on her middle | 0 of 12 | 0 of 0 | 34 | 7.3 | 0.87 |
| 3.5 | two on her middle | 0 of 12 | 0 of 0 | 35 | 7.3 | 0.87 |
| 3.5 | one on her weather side | 0 of 12 | 0 of 0 | 37 | 7.5 | 0.80 |
| 3.5 | two on her weather side | 0 of 12 | 0 of 0 | 36 | 7.2 | 0.86 |

Every run that flipped over, at the moment her heel passed 90 degrees:

| beam (m) | crew | start | when (m:ss) | heel a second before (deg) | the sea at her weather edge (m) | at her lee edge (m) | the sea's slope across her (deg) | breaking at her weather edge | the most of it in the 3 s before | the highest crest at her weather edge in the 3 s before (m) | the greatest crest at her weather edge in the run before (m) | went over | stayed over |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 2.4 | one on her middle | 6 | 0:01 | 60 | -4.6 | -4.6 | -3 | 0.00 | 0.02 | 0.0 | 0.0 | lee side up | yes |
| 2.4 | one on her middle | 8 | 0:00 | 0 | -3.1 | -3.1 | -5 | 0.00 | 0.00 | 0.0 | 0.0 | lee side up | yes |
| 2.4 | two on her middle | 6 | 0:01 | 38 | -4.3 | -4.3 | -3 | 0.00 | 0.02 | 0.0 | 0.0 | lee side up | yes |
| 2.4 | two on her middle | 8 | 0:00 | 0 | -3.1 | -3.1 | -2 | 0.00 | 0.00 | 0.0 | 0.0 | lee side up | yes |
| 2.4 | one on her weather side | 8 | 0:00 | 0 | -3.3 | -3.3 | -6 | 0.00 | 0.00 | 0.0 | 0.0 | lee side up | yes |
| 2.4 | two on her weather side | 8 | 0:00 | 0 | -3.7 | -3.6 | -6 | 0.00 | 0.00 | 0.0 | 0.0 | lee side up | yes |

## Adrift beam-on in the scripted run's storm before B515 (level 5.4, the sea at it, a 6 m swell 260 m long), Hs 12.9 m, five minutes from each of twelve starts, laid along the sea's slope and moving with its water

| beam (m) | crew | flipped over | stayed over 30 s on | most heel, median (deg) | the greatest crest at her weather edge, median (m) | the hardest breaking at her weather edge, median |
|---|---|---|---|---|---|---|
| 2.4 | nobody aboard | 0 of 12 | 0 of 0 | 43 | 7.2 | 0.96 |
| 2.4 | one on her middle | 1 of 12 | 1 of 1 | 38 | 6.9 | 0.77 |
| 2.4 | two on her middle | 1 of 12 | 1 of 1 | 39 | 6.7 | 0.77 |
| 2.4 | one on her weather side | 0 of 12 | 0 of 0 | 38 | 7.2 | 0.84 |
| 2.4 | two on her weather side | 0 of 12 | 0 of 0 | 37 | 7.0 | 0.78 |
| 3.0 | nobody aboard | 0 of 12 | 0 of 0 | 38 | 7.3 | 0.86 |
| 3.0 | one on her middle | 0 of 12 | 0 of 0 | 34 | 7.2 | 0.85 |
| 3.0 | two on her middle | 0 of 12 | 0 of 0 | 34 | 7.3 | 0.78 |
| 3.0 | one on her weather side | 0 of 12 | 0 of 0 | 36 | 7.3 | 0.85 |
| 3.0 | two on her weather side | 0 of 12 | 0 of 0 | 36 | 7.3 | 0.79 |
| 3.5 | nobody aboard | 0 of 12 | 0 of 0 | 39 | 7.6 | 0.97 |
| 3.5 | one on her middle | 0 of 12 | 0 of 0 | 36 | 7.4 | 0.82 |
| 3.5 | two on her middle | 0 of 12 | 0 of 0 | 37 | 7.1 | 0.78 |
| 3.5 | one on her weather side | 0 of 12 | 0 of 0 | 40 | 7.1 | 0.81 |
| 3.5 | two on her weather side | 0 of 12 | 0 of 0 | 35 | 7.0 | 0.83 |

Every run that flipped over, at the moment her heel passed 90 degrees:

| beam (m) | crew | start | when (m:ss) | heel a second before (deg) | the sea at her weather edge (m) | at her lee edge (m) | the sea's slope across her (deg) | breaking at her weather edge | the most of it in the 3 s before | the highest crest at her weather edge in the 3 s before (m) | the greatest crest at her weather edge in the run before (m) | went over | stayed over |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 2.4 | one on her middle | 2 | 0:02 | 51 | -0.6 | -0.6 | -1 | 0.00 | 0.15 | 0.8 | 0.8 | lee side up | yes |
| 2.4 | two on her middle | 2 | 0:02 | 48 | -0.6 | -0.6 | 1 | 0.00 | 0.16 | 0.8 | 0.8 | lee side up | yes |

## Adrift beam-on in the scripted run's storm since B515 (ForcedStorm: level 5.4, the sea a level under it, a 6 m swell 320 m long), Hs 9.9 m, five minutes from each of twelve starts, laid along the sea's slope and moving with its water

| beam (m) | crew | flipped over | stayed over 30 s on | most heel, median (deg) | the greatest crest at her weather edge, median (m) | the hardest breaking at her weather edge, median |
|---|---|---|---|---|---|---|
| 2.4 | nobody aboard | 0 of 12 | 0 of 0 | 38 | 6.0 | 0.85 |
| 2.4 | one on her middle | 0 of 12 | 0 of 0 | 37 | 5.5 | 0.70 |
| 2.4 | two on her middle | 0 of 12 | 0 of 0 | 40 | 5.5 | 0.79 |
| 2.4 | one on her weather side | 0 of 12 | 0 of 0 | 34 | 5.7 | 0.71 |
| 2.4 | two on her weather side | 0 of 12 | 0 of 0 | 36 | 5.7 | 0.76 |
| 3.0 | nobody aboard | 0 of 12 | 0 of 0 | 34 | 6.0 | 0.79 |
| 3.0 | one on her middle | 0 of 12 | 0 of 0 | 31 | 5.5 | 0.73 |
| 3.0 | two on her middle | 0 of 12 | 0 of 0 | 35 | 5.7 | 0.78 |
| 3.0 | one on her weather side | 0 of 12 | 0 of 0 | 31 | 5.5 | 0.71 |
| 3.0 | two on her weather side | 0 of 12 | 0 of 0 | 36 | 5.7 | 0.76 |
| 3.5 | nobody aboard | 0 of 12 | 0 of 0 | 38 | 5.9 | 0.84 |
| 3.5 | one on her middle | 0 of 12 | 0 of 0 | 31 | 5.6 | 0.75 |
| 3.5 | two on her middle | 0 of 12 | 0 of 0 | 31 | 5.6 | 0.73 |
| 3.5 | one on her weather side | 0 of 12 | 0 of 0 | 33 | 5.6 | 0.75 |
| 3.5 | two on her weather side | 0 of 12 | 0 of 0 | 34 | 5.6 | 0.76 |

Every run that flipped over, at the moment her heel passed 90 degrees:

| beam (m) | crew | start | when (m:ss) | heel a second before (deg) | the sea at her weather edge (m) | at her lee edge (m) | the sea's slope across her (deg) | breaking at her weather edge | the most of it in the 3 s before | the highest crest at her weather edge in the 3 s before (m) | the greatest crest at her weather edge in the run before (m) | went over | stayed over |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|

