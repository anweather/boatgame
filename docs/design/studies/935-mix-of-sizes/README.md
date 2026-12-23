# A real mix of island sizes (#935, D63): the numbers and the pictures

All plain C#, no Unity, seeds 1 to 20. Made by `dotnet run --project core/Islands -c Release -- sizes <what>`; "before" is
`develop` at `570c5117` with the same tool. Land, breadth and shore are measured on a sample of the islands as shaped (every
broad, vast and city island); walking is 1.5 m/s, sailing 3 m/s. A hill stands 12 m or more over the ground round it.
"Sea not in sight" is the middle island's share of ground from which a standing person sees no sea.

- `classes-from-above-and-from-the-sea.png`: the home island, then one of each class, the seventh the largest island there
  was before (460 ha), the last two broad and vast. 6 m a pixel, the white bar 1 km; below, from the sea, heights three times.
- `seed-1` to `seed-4-before-above-after-below.png`: the whole world, 100 m a pixel, cities ringed orange, home white.

## Before

seeds 1 to 20: 533 islands a world, 80.9 km2 of land; in archipelagos 74% of the islands, 51% of the land
| class | a world | share of islands | share of land | land ha: least, middle, most | breadth m | walk across | walk round | hills | sea not in sight |
|---|---|---|---|---|---|---|---|---|---|
| Islet | 162.5 | 31% | 1% | 0.1, 0.6, 2.0 | 113 | 1 min | 4 min | 1 | 0% |
| Small | 166.5 | 32% | 8% | 0.8, 3.9, 16.5 | 288 | 3 min | 10 min | 1 | 0% |
| Medium | 139.7 | 26% | 31% | 5.1, 18.6, 64.2 | 624 | 7 min | 21 min | 1 | 1% |
| Large | 51.6 | 10% | 42% | 27.0, 67.7, 201.2 | 1184 | 13 min | 37 min | 1 | 6% |
| Huge | 7.7 | 1% | 17% | 73.9, 302.3, 460.3 | 2347 | 26 min | 73 min | 3 | 13% |

On the way between places (each great site and city to its three nearest, 79 legs a world, the middle one 17.1 km, 1.6 h at 3 m/s):
  27% of the way is through archipelagos; islands in sight from the deck in clear air: middle 20, a tenth of the time 4 or fewer, a tenth 70 or more
  the widest island in sight fills 13 degrees of the horizon in the middle look, 42 in the widest tenth; 30% of the way has one over 20 degrees

## After

seeds 1 to 20: 329 islands a world, 256.1 km2 of land; in archipelagos 42% of the islands, 6% of the land
| class | a world | share of islands | share of land | land ha: least, middle, most | breadth m | walk across | walk round | hills | sea not in sight |
|---|---|---|---|---|---|---|---|---|---|
| Islet | 61.1 | 19% | 0% | 0.1, 0.7, 1.9 | 121 | 1 min | 4 min | 1 | 0% |
| Small | 63.0 | 19% | 1% | 0.8, 4.2, 16.5 | 302 | 3 min | 10 min | 1 | 0% |
| Medium | 70.3 | 22% | 5% | 5.9, 17.7, 62.1 | 611 | 7 min | 20 min | 1 | 2% |
| Large | 60.7 | 19% | 15% | 20.3, 66.1, 223.0 | 1191 | 13 min | 39 min | 1 | 3% |
| Huge | 43.7 | 13% | 27% | 87.5, 228.5, 472.4 | 2238 | 25 min | 76 min | 4 | 11% |
| Broad | 18.9 | 6% | 30% | 222.5, 371.9, 610.7 | 2529 | 28 min | 87 min | 8 | 12% |
| Vast | 6.8 | 2% | 22% | 509.3, 775.9, 1074.9 | 3689 | 41 min | 2.2 h | 19 | 22% |

On the way between places (each great site and city to its three nearest, 97 legs a world, the middle one 16.4 km, 1.5 h at 3 m/s):
  8% of the way is through archipelagos; islands in sight from the deck in clear air: middle 14, a tenth of the time 4 or fewer, a tenth 46 or more
  the widest island in sight fills 21 degrees of the horizon in the middle look, 54 in the widest tenth; 52% of the way has one over 20 degrees

## The cities' islands, after (195 ha before, but the hulks' and those short of room)

| seed | city | kind | km from home | land ha | breadth m | hills | sea not in sight | walk round |
|---|---|---|---|---|---|---|---|---|
| 1 | Per | giant | 102.9 | 359 | 2528 | 1 | 0% | 79 min |
| 1 | Niras | cone | 80.6 | 361 | 2521 | 3 | 3% | 81 min |
| 1 | Rik | bone | 21.8 | 361 | 2414 | 9 | 16% | 85 min |
| 1 | Magoth | hulks | 51.5 | 109 | 1371 | 1 | 33% | 44 min |
| 1 | Fan | cliff | 89.0 | 359 | 2506 | 7 | 29% | 83 min |
| 2 | Lori | giant | 86.5 | 361 | 2396 | 4 | 1% | 84 min |
| 2 | Motar | hulks | 126.3 | 30 | 867 | 5 | 6% | 32 min |
| 2 | Kekil | cone | 58.5 | 360 | 2424 | 2 | 1% | 79 min |
| 2 | Wolo | chalk | 23.7 | 361 | 2641 | 8 | 17% | 88 min |
| 2 | Nelor | cliff | 75.8 | 360 | 2476 | 16 | 15% | 83 min |
| 3 | Marith | giant | 72.0 | 360 | 2411 | 1 | 13% | 82 min |
| 3 | Niri | grid | 20.2 | 361 | 2560 | 1 | 24% | 82 min |
| 3 | Perinen | bone | 50.8 | 361 | 2414 | 7 | 13% | 83 min |
| 3 | Petath | cone | 74.6 | 360 | 2508 | 2 | 7% | 81 min |
| 3 | Kath | caps | 103.1 | 361 | 2314 | 6 | 11% | 81 min |
| 4 | Sunosel | giant | 102.7 | 361 | 2819 | 1 | 0% | 88 min |
| 4 | Nir | cliff | 111.6 | 361 | 2593 | 6 | 16% | 84 min |
| 4 | Vidukin | caps | 95.4 | 361 | 2546 | 1 | 18% | 81 min |
| 4 | Ran | chalk | 6.2 | 360 | 2764 | 1 | 10% | 87 min |
| 4 | Magoth | cone | 51.1 | 361 | 2722 | 11 | 11% | 87 min |
| 5 | Sane | giant | 113.5 | 360 | 2418 | 2 | 0% | 84 min |
| 5 | Topath | hulks | 65.5 | 55 | 1240 | 0 | 0% | 41 min |
| 5 | Sagorith | chalk | 23.4 | 361 | 2511 | 4 | 10% | 84 min |
| 5 | Kes | stilt | 55.3 | 362 | 2432 | 2 | 1% | 86 min |
| 5 | Kar | cone | 97.3 | 359 | 2562 | 6 | 16% | 84 min |
| 6 | Sumer | giant | 121.8 | 360 | 2843 | 1 | 2% | 83 min |
| 6 | Hahoth | cone | 109.8 | 360 | 2648 | 8 | 15% | 84 min |
| 6 | Tonos | chalk | 18.9 | 360 | 2504 | 8 | 14% | 84 min |
| 6 | Mahogo | hulks | 33.2 | 34 | 800 | 1 | 26% | 25 min |
| 6 | Lolo | caps | 112.3 | 361 | 2398 | 7 | 7% | 81 min |
| 7 | Moth | giant | 112.5 | 360 | 2765 | 1 | 3% | 84 min |
| 7 | Sagok | stilt | 56.4 | 360 | 2493 | 4 | 8% | 79 min |
| 7 | Wovaner | hulks | 22.0 | 20 | 625 | 1 | 0% | 20 min |
| 7 | Favadun | cone | 56.8 | 360 | 2342 | 8 | 9% | 78 min |
| 7 | Kath | caps | 102.3 | 361 | 2606 | 4 | 5% | 81 min |
| 8 | Wol | giant | 114.0 | 362 | 2499 | 1 | 8% | 83 min |
| 8 | Sagok | hulks | 56.9 | 44 | 933 | 1 | 0% | 29 min |
| 8 | Zer | chalk | 13.1 | 360 | 2551 | 1 | 8% | 86 min |
| 8 | Magoth | grid | 52.1 | 360 | 2609 | 7 | 15% | 80 min |
| 8 | Sun | cliff | 80.2 | 360 | 2478 | 15 | 18% | 79 min |
| 9 | Woval | bone | 72.1 | 360 | 2583 | 4 | 18% | 79 min |
| 9 | Karas | cliff | 51.9 | 360 | 2634 | 9 | 9% | 85 min |
| 9 | Sus | chalk | 7.1 | 360 | 2462 | 1 | 11% | 82 min |
| 9 | Nineduk | grid | 62.5 | 360 | 2516 | 1 | 22% | 82 min |
| 9 | Lol | cone | 78.7 | 360 | 2271 | 6 | 12% | 78 min |
| 10 | Lopath | giant | 108.3 | 360 | 2533 | 1 | 0% | 1.5 h |
| 10 | Pokik | cone | 109.1 | 361 | 2608 | 1 | 9% | 79 min |
| 10 | Topath | grid | 64.7 | 361 | 2493 | 6 | 5% | 84 min |
| 10 | Malok | chalk | 17.8 | 359 | 2594 | 4 | 7% | 81 min |
| 10 | Rahos | caps | 63.7 | 361 | 2388 | 3 | 6% | 82 min |
| 11 | Kakin | giant | 106.8 | 360 | 2494 | 0 | 0% | 80 min |
| 11 | Fame | caps | 70.8 | 360 | 2438 | 12 | 9% | 81 min |
| 11 | Ken | chalk | 18.5 | 360 | 2714 | 10 | 9% | 88 min |
| 11 | Moth | cone | 47.9 | 361 | 2573 | 8 | 11% | 87 min |
| 11 | Suth | cliff | 104.5 | 360 | 2505 | 8 | 13% | 83 min |
| 12 | Nigo | giant | 103.2 | 362 | 2530 | 1 | 13% | 78 min |
| 12 | Wol | cone | 114.3 | 361 | 2662 | 5 | 14% | 83 min |
| 12 | Kepa | grid | 84.6 | 361 | 2446 | 1 | 18% | 78 min |
| 12 | Sukil | caps | 18.4 | 360 | 2489 | 6 | 6% | 83 min |
| 12 | Magoth | hulks | 51.8 | 96 | 1373 | 0 | 6% | 45 min |
| 13 | Poras | giant | 105.2 | 360 | 2659 | 1 | 0% | 85 min |
| 13 | Tos | cliff | 48.4 | 360 | 2341 | 12 | 5% | 80 min |
| 13 | Rar | cone | 22.6 | 361 | 2502 | 9 | 7% | 1.6 h |
| 13 | Tagol | caps | 56.9 | 360 | 2394 | 11 | 16% | 82 min |
| 13 | Mawas | bone | 104.0 | 361 | 2433 | 1 | 22% | 1.5 h |
| 14 | Woho | giant | 104.6 | 361 | 3003 | 1 | 5% | 86 min |
| 14 | Pego | caps | 95.1 | 360 | 2620 | 5 | 8% | 87 min |
| 14 | Molon | grid | 54.1 | 361 | 2338 | 1 | 20% | 80 min |
| 14 | Sal | chalk | 17.2 | 361 | 2534 | 6 | 22% | 87 min |
| 14 | Sanon | cone | 104.9 | 360 | 2750 | 7 | 9% | 81 min |
| 15 | Moth | caps | 112.4 | 361 | 2323 | 5 | 16% | 80 min |
| 15 | Ras | hulks | 80.8 | 22 | 973 | 2 | 0% | 30 min |
| 15 | Rik | cliff | 21.8 | 360 | 2504 | 16 | 17% | 81 min |
| 15 | Fapa | chalk | 40.5 | 361 | 2579 | 1 | 7% | 82 min |
| 15 | Nelo | bone | 79.9 | 360 | 2452 | 1 | 4% | 81 min |
| 16 | Rath | giant | 115.2 | 361 | 2550 | 1 | 0% | 79 min |
| 16 | Rivath | caps | 92.8 | 359 | 2613 | 6 | 9% | 81 min |
| 16 | Nirir | grid | 58.1 | 361 | 2543 | 0 | 2% | 81 min |
| 16 | Rar | cone | 21.2 | 360 | 2378 | 1 | 8% | 85 min |
| 16 | Wos | hulks | 69.1 | 142 | 1537 | 2 | 19% | 53 min |
| 17 | Maneth | giant | 118.4 | 362 | 2561 | 1 | 0% | 82 min |
| 17 | Pelir | caps | 49.5 | 360 | 2505 | 3 | 2% | 86 min |
| 17 | Sus | chalk | 21.7 | 360 | 2413 | 1 | 24% | 81 min |
| 17 | Fapa | cliff | 40.6 | 361 | 2498 | 7 | 14% | 82 min |
| 17 | Fan | cone | 88.0 | 360 | 2403 | 11 | 16% | 84 min |
| 18 | Morar | giant | 116.6 | 360 | 3039 | 1 | 2% | 89 min |
| 18 | Zeratal | cone | 85.8 | 360 | 2464 | 3 | 6% | 83 min |
| 18 | Wovaner | chalk | 22.3 | 361 | 2570 | 2 | 16% | 83 min |
| 18 | Tal | bone | 24.6 | 361 | 2432 | 8 | 8% | 84 min |
| 18 | Tanol | hulks | 78.2 | 165 | 1906 | 0 | 1% | 61 min |
| 19 | Tor | giant | 110.3 | 360 | 2654 | 1 | 13% | 80 min |
| 19 | Niras | hulks | 79.7 | 71 | 1077 | 1 | 9% | 39 min |
| 19 | Tonos | chalk | 18.4 | 361 | 2746 | 2 | 4% | 87 min |
| 19 | Moth | grid | 47.0 | 360 | 2414 | 1 | 6% | 80 min |
| 19 | Tovath | cone | 94.2 | 360 | 2607 | 4 | 11% | 85 min |
| 20 | Vilivas | giant | 91.0 | 359 | 2644 | 1 | 11% | 85 min |
| 20 | Per | cliff | 102.6 | 360 | 2439 | 5 | 14% | 81 min |
| 20 | Niras | caps | 79.7 | 360 | 2377 | 6 | 8% | 81 min |
| 20 | Tal | chalk | 23.6 | 361 | 2421 | 10 | 8% | 82 min |
| 20 | Sun | cone | 80.6 | 360 | 2480 | 8 | 11% | 83 min |

## By sea from home to the nearest city, before and after

| seed | nearest city | straight km | by sea km | by sea km |
|---|---|---|---|---|
| 1 | Rik | 21.8 | 21.3 | 21.3 |
| 2 | Wolo | 23.7 | 25.2 | 25.1 |
| 3 | Niri | 20.2 | 20.2 | 20.2 |
| 4 | Ran | 6.2 | 6.0 | 6.0 |
| 5 | Sagorith | 23.4 | 24.2 | 24.1 |
| 6 | Tonos | 18.9 | 18.8 | 18.8 |
| 7 | Wovaner | 22.0 | 22.4 | 22.4 |
| 8 | Zer | 13.1 | 13.0 | 13.0 |
| 9 | Sus | 7.1 | 8.1 | 7.8 |
| 10 | Malok | 17.8 | 18.4 | 18.4 |
| 11 | Ken | 18.5 | 18.7 | 18.7 |
| 12 | Sukil | 18.4 | 18.4 | 18.4 |
| 13 | Rar | 22.6 | 23.4 | 23.3 |
| 14 | Sal | 17.2 | 17.5 | 17.5 |
| 15 | Rik | 21.8 | 21.6 | 21.6 |
| 16 | Rar | 21.2 | 21.1 | 21.1 |
| 17 | Sus | 21.7 | 22.3 | 22.3 |
| 18 | Wovaner | 22.3 | 23.7 | 23.5 |
| 19 | Tonos | 18.4 | 19.1 | 19.1 |
| 20 | Tal | 23.6 | 23.3 | 23.3 |

## What making one costs (one thread of a 4-core cloud machine)

Before, seed 1's largest and its cities:

| island | land ha | half m | grid | shape s | coarse s | sites s | ground s | whole s | ground held MB | made MB |
|---|---|---|---|---|---|---|---|---|---|---|
| Huge bamboo | 185 | 2528 | 1265 at 4.0 m | 0.21 | 0.06 | 3.94 | 2.38 | 6.52 | 34 | 91 |
| Huge cone | 177 | 1312 | 657 at 4.0 m | 0.04 | 0.03 | 0.88 | 0.68 | 1.60 | 9 | 27 |
| Huge glowmoss | 147 | 1224 | 613 at 4.0 m | 0.04 | 0.03 | 0.86 | 0.52 | 1.43 | 9 | 23 |
| cone ashgarden | 195 | 1584 | 793 at 4.0 m | 0.00 | 0.18 | 6.91 | 4.88 | 11.79 | 13 | 278 |
| hulks downs | 78 | 1032 | 517 at 4.0 m | 0.05 | 0.05 | 7.02 | 0.58 | 7.65 | 6 | 670 |
| giant giant | 195 | 1760 | 881 at 4.0 m | 0.00 | 0.21 | 4.68 | 5.19 | 9.87 | 17 | 413 |
| bone downs | 195 | 1680 | 841 at 4.0 m | 0.00 | 0.20 | 13.44 | 5.55 | 18.99 | 16 | 1260 |
| cliff organ | 195 | 1488 | 745 at 4.0 m | 0.00 | 0.22 | 5.71 | 4.63 | 10.34 | 12 | 448 |

After, seed 1's three largest and its cities, then seed 4's two largest and its cities:

| island | land ha | half m | grid | shape s | coarse s | sites s | ground s | whole s | ground held MB | made MB |
|---|---|---|---|---|---|---|---|---|---|---|
| Vast rust | 976 | 2696 | 1349 at 4.0 m | 0.15 | 0.12 | 3.62 | 4.34 | 8.11 | 40 | 94 |
| Vast fungus | 971 | 2888 | 1445 at 4.0 m | 0.19 | 0.10 | 4.67 | 4.28 | 9.13 | 45 | 112 |
| Vast fungus | 874 | 2888 | 1445 at 4.0 m | 0.17 | 0.08 | 4.21 | 4.66 | 9.04 | 45 | 109 |
| cone ashgarden | 360 | 2424 | 1213 at 4.0 m | 0.00 | 0.17 | 8.33 | 5.98 | 14.30 | 31 | 312 |
| hulks downs | 78 | 1032 | 517 at 4.0 m | 0.04 | 0.03 | 3.64 | 0.37 | 4.04 | 6 | 669 |
| giant giant | 361 | 2536 | 1269 at 4.0 m | 0.00 | 0.11 | 4.22 | 5.36 | 9.58 | 34 | 447 |
| bone downs | 361 | 2248 | 1125 at 4.0 m | 0.00 | 0.12 | 12.44 | 6.54 | 18.98 | 28 | 1282 |
| cliff organ | 361 | 2304 | 1153 at 4.0 m | 0.00 | 0.16 | 5.71 | 6.44 | 12.16 | 29 | 480 |
| Vast bamboo | 915 | 2656 | 1329 at 4.0 m | 0.14 | 0.09 | 3.13 | 3.72 | 6.99 | 38 | 89 |
| Vast downs | 892 | 2920 | 1461 at 4.0 m | 0.16 | 0.08 | 5.09 | 3.96 | 9.22 | 45 | 111 |
| caps fungus | 362 | 2328 | 1165 at 4.0 m | 0.00 | 0.14 | 7.96 | 6.10 | 14.05 | 29 | 375 |
| cone cone | 361 | 2680 | 1341 at 4.0 m | 0.00 | 0.15 | 5.93 | 6.69 | 12.61 | 38 | 357 |
| chalk downs | 360 | 2744 | 1373 at 4.0 m | 0.00 | 0.12 | 13.19 | 5.92 | 19.11 | 40 | 937 |
| giant giant | 361 | 2808 | 1405 at 4.0 m | 0.00 | 0.07 | 4.15 | 6.67 | 10.83 | 42 | 353 |
| cliff geode | 361 | 2624 | 1313 at 4.0 m | 0.00 | 0.12 | 5.12 | 5.80 | 10.92 | 38 | 328 |

The dearest is 9.2 s against 6.5 (1.4 times) and 45 MB of ground against 34 (1.3 times), measured against the dearest
there was, seed 1's long bamboo twins; an ordinary huge island was 1.6 s and 9 MB. A city's island takes about what it did,
though it is nearly twice the land, but holds up to 42 MB of ground where it held 17 at most. Two savings paid for it: the far sea's
floor, which is flat, is not worked out, and whether a city's own or its grown ground stands higher is asked once a point.
Laying a world out (its sites and cities) takes about 5.5 s against 3.3 with the tool's start, once a session.

## The crews' economy (the played crew's long tests)

The first try took small islands away within the canoe's reach of home: on seed 8 the crew then had its canoe at 16 hours, not
2, for the stepping stones it crossed by were gone. So the waters within 12 km of home stay as they were laid and no cluster
within 24 km is thinned: the canoe comes when it did and the ship, the middle of eight seeds, at 11.4 hours (11.2 before). One
target is still missed: on seed 5, with a barter village, the crew's share of the coins climbs 3 points over the last 30 of 150
hours' days where under 2 is asked (it ends lower than before, 12% against 15%). Its test,
`TheEconomysTargetsHoldAtAHundredAndFiftyHoursWithABarterVillageAndHomesMarketRuns`, fails on this branch.

## Checked

`sizes sound 1 4`: all 104 broad and vast islands of four seeds have two landings or more, an anchorage (the middle row
ashore 136 m), a stream, their paths and, where granted, their great site; one breaks a site rule (seed 2's island
537722816: a gorge moved onto a farmstead after the sites were placed).
