# The towns made light

Every town laid from its own recipes, unchanged, by one general step in the building kit (`unity/docs/building-kit.md`, "Thinned"). Each
picture here is the town before (above) and light (below), from the same eye. Not yet drawn by Unity.

## What each town costs (triangles)

The levels are the whole town at that level; only a ring round the player is drawn at each. "Worst sight on foot" is the most in view
from a grid of places 8 m apart, looking twelve ways, against a budget of 150,000. The furnished rooms are left out of the levels
(the caps': 524,000 in 43 homes) and are in the worst sight.

| Town | Whole / plain before | Near | Plain | Middle | Skyline | Sea | Far block | Worst sight on foot | Its draws |
|---|---|---|---|---|---|---|---|---|---|
| the caps | 6,215,000 / 885,000 | 2,361,000 | 1,559,000 | 630,000 | 111,000 | 18,500 | 4,000 | 138,000 | 163 |
| the stilts | 1,352,000 / 312,000 | 707,000 | 583,000 | 328,000 | 118,000 | 18,600 | 3,600 | 142,000 | 75 |
| the lashed ships | 1,591,000 / 176,000 | 1,109,000 | 948,000 | 582,000 | 28,000 | 15,500 | 4,900 | 139,000 | 137 |
| the giant's back | 3,830,000 / 1,225,000 | 2,291,000 | 1,514,000 | 625,000 | 56,000 | 17,700 | 4,500 | 140,000 | 414 |
| the fjord town | 1,043,000 / 548,000 | 580,000 | 463,000 | 291,000 | 122,000 | 19,300 | 3,400 | 98,000 | 125 |

Used to 8, 24, 55, 130 and 500 m, the far block past that. Where a place would pass the budget the first lines are drawn in
(`TownLight.DrawnIn`): in the caps 52% of places need none and 4% go to half or less; in the ships 15% need none and 46% go to half
or less, so the ships show it most.

## How much of each picture changed by more than a just-seen amount (CIE76 over 2.3; over 10 in brackets), at 2560 x 1440

| | sea | landing | market | narrowest lane | far |
|---|---|---|---|---|---|
| the caps | 6.3% (3.2) | 11.7% (5.5) | 9.0% (4.3) | 6.2% (1.9) | 4.8% (2.2) |
| the lashed ships | 1.9% (1.1) | 8.6% (3.9) | 7.8% (3.6) | 11.7% (5.1) | |
| the giant's back | 1.7% (0.9) | 5.0% (2.5) | 7.7% (4.7) | 9.2% (4.3) | |
| the stilts | 3.2% (2.2) | 11.3% (7.0) | 7.7% (4.1) | 20.9% (9.7) | |

## What a person could notice

- **The caps:** gills gone from the caps past about 55 m; the bridges' boards one dark band and their nets gone; flat facets on far
  caps' edges and on fruit and lamps a few metres off; crates' slats closed up; fewer small mushrooms from the sea.
- **The ships: not good enough yet.** Dark smears and slits between the planks of the nearest hulls, and hulls at 25 to 50 m that look
  slatted. The planks are bent strips the step thins one by one; the hull wants one skin of its own.
- **The giant's back:** the plain shapes its houses already have are greener in the wall and striped in the roof, from about 50 m.
- **The stilts:** shingles and deck boards run together into long bands, nearer than one would like in the needle lane.

## What is shared

At the caps' plain level 28,929 shapes are placed 45,325 times: the 60 moss lamps are 19 shapes placed 638 times, the undergrowth 13,637
placed 23,900 (each small cap has its own waves, so few are alike). `towns-light <key> sight` prints the table for any town.

## After the towns were laid with their people and rooms (2026-12-23, `stack/1223-places`)

| Town | Near | Plain | Middle | Skyline | Sea | Far block | Worst sight on foot (the test's) |
|---|---|---|---|---|---|---|---|
| the caps | 2,662,000 | 1,766,000 | 716,000 | 138,000 | 17,100 | 4,300 | 137,000 |
| the lashed ships | 1,368,000 | 1,177,000 | 713,000 | 32,000 | 16,700 | 4,600 | 139,000 |
| the giant's back | 2,023,000 | 1,585,000 | 801,000 | 39,000 | 19,800 | 3,000 | 140,000 |
| the stilts | 1,017,000 | 852,000 | 498,000 | 185,000 | 18,300 | 3,100 | 149,000 |
| the rookery | 716,000 | 650,000 | 536,000 | 182,000 | 18,400 | 4,300 | 143,000 |
| the fjord town | 567,000 | 455,000 | 300,000 | 131,000 | 16,400 | 3,600 | 100,000 |
| the home village | | | | | | 4,600 | 141,000 |

- The ships passed the budget by 10,000 in the flagship, with every line drawn in as near as it goes: there a cell past 24 m is now drawn
  at the skyline's level by itself (`TownLight.DrawnInLast`, `Group.Laid`), before the whole wide cell round it is far.
- The far block had lost the ships' masts and the giant's flukes and fin. A broad thin thing is no longer dropped for its thinness
  (`KitThin.Across`), and a tall spar keeps its thickness.
- **What the ships still need:** one skin of their own for the hull in their recipe, painted with its planks. From about 25 m the hulls
  come out pale and smooth, and near by dark slits show between the planks; the step thins each bent plank by itself.
- Any place's list of pictures is drawn as it is laid light with `node tools/kit-bench/scenes.mjs <views.json> <folder> --thin`.
