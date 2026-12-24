# The three cities at low detail (brief 439)

Counted on 2026-12-24, **not timed**: no graphics card was here. `cities-cost` (core/Islands) goes by the distances the game goes by, at its own 72 degrees, 16 to 9.

**What nobody had said:** the city under the sea asked nothing of the detail setting, so low drew all that high did but for two rings of shade. The other two went by the game's rule where a thing has a plainer form, and nowhere else.

## What low does now

| City | Before | Now |
|---|---|---|
| Under the sea | nothing | rock, houses, small things and people plain at 0.55 of the distance (the plainest body still from 9 m); cloths throw shade to 38 m for 70; the water looked through in 10 steps for 14, five texture reads a step, at every dot of the screen |
| In the cave | houses and rock plain at 0.55 | rock the same; the houses keep their form to 66 m, for from 36 m they were slabs with gaps and diamonds for lamps; rooms' insides to 19 m for 34, people to 72 m for 130 |
| Above the clouds | houses and ground plain at 0.55 | the same, and rooms' insides to 34 m for 62 |

Middle and high draw what they drew: `CitiesAtLowDetailTests` holds the old lines.

## What is still dear at low, worst first

1. **Shade weighs as much as the picture above the clouds:** 0.5 to 1.3 million triangles in two rings, 200 to 300 thousand of them people, who are one mesh drawn whole into every ring from anywhere (`TownFolkShown`). The cave parts its people by place (`HollowLaying.Parted`).
2. **In the cave people throw a sun's shade where no sun comes:** up to 480 thousand triangles at low, most of the shade there. `HollowLaid` says nothing but the houses near the beam does, but `TownFolkShown.Stood` leaves it on. `chair-views` and the beam at noon need it; elsewhere it could be off. How things cast shade is the PC's, so it is left.
3. **The hall drawn again under the lake:** 50 to 410 thousand triangles and up to 300 draws, at every detail, wherever the lake can be seen. Leaving out its rock at low is a choice: lamps behind pillars would then shine in the water.

Smaller: the rock above the clouds is not drawn in at low (at 0.55 the picture has some 12% fewer triangles, up to a fifth; no other cliff in the game is, and how it looks was not pictured). Under the sea the lamps' soft glows lie over the screen up to three and a half times, hidden ones counted. The growth and people there are handed to every ring of shade whole.
The cave's walkers are drawn to any distance.

## Six eyes, low on the left, middle on the right, a cut at full size below

By the benches that draw the game's own shaders. **None is of the city above the clouds:** its bench draws the town's shapes by the page's distances, not the game's.

| | |
|---|---|
| ![](over-the-edge.jpg) | ![](the-market.jpg) |
| ![](the-deep-street.jpg) | ![](the-first-sight.jpg) |
| ![](the-first-street.jpg) | ![](the-highest-row.jpg) |

Two judges told nothing. The first leaned to low as the poorer in all six (in the first sight barely), and called two things broken: the cave's far houses and a box for hair under the sea. Both were mended. The second, on the new pictures, picked low in four, could not tell in the first sight, and took **middle** for the poorer at the highest row.
Missing at low: leaves of the near kelp and coral, thin poles by the stalls, fish on the drying racks, somebody on the tower. The blue water has a slightly stronger pattern of dots; at 8 steps it was plainly worse.

**To look at in Unity:** from the cave's highest row, at middle, black patches on the ground and a stair half in the rock on the left; at low the same stair stands clear of the ground. The judges disagreed which is right.

## Start and measure

- **PC:** `node tools/make/three-cities.mjs eyes sea --detail 0`, then `--detail 1`; the same for `cave` and `clouds`. Pictures and times in `unity/Builds/three-cities/eyes/`.
- **Mac:** files by `node tools/make/three-cities.mjs files <folder>`, `Towns` laid beside `Boat.app`; then `open -n Boat.app --args <the city's line from "node tools/make/three-cities.mjs flags"> -the-deep-try <folder> -detail 0` (`-town-try <folder>` above the clouds; `eyes` itself starts the PC's build).

The counts again: `dotnet core/Islands/bin/Release/net8.0/islands.dll cities-cost <peak-hanging.town> <the-deep.town> <hollow.town>`; the pictures: `--detail 0` on `tools/deep-bench/bench.mjs` and `tools/dark-bench/hollow.mjs`.

## Every eye

Each number is low / middle / high, or one where all are the same. Shade is summed over its rings: two at low and middle, four at high. Lamps: above the clouds those within 60 m, under the sea all, for all are drawn.
The dearest look on the screen is the water under the sea; in the cave the rock (counted before, 4,200 to 6,400 instructions a dot, and 1,400 on the lake's own dots); above the clouds the clouds, not counted here. How much of the picture the lake or the clouds cover was not counted: the counting bench stops with this shader compiler.

**Above the clouds, half past four**

| Eye | Thousand triangles | Draws | Shade: thousand triangles | Shade: draws | People | Lamps | Dearest at low, thousand triangles | The picture under something soft |
|---|---|---|---|---|---|---|---|---|
| the lift's head | 941 / 974 / 974 | 275 | 1291 / 1423 / 2391 | 254 / 359 / 613 | 66 | 160 | shade of rock 518, rock 486, shade of houses 461, shade of people 311 | the clouds |
| the plank street | 656 / 724 / 724 | 151 / 211 / 211 | 991 / 1172 / 2032 | 207 / 279 / 487 | 66 | 199 | shade of houses 412, shade of rock 368, houses 234, rock 223 | the clouds |
| the market | 588 / 624 / 624 | 162 / 200 / 200 | 963 / 1049 / 1913 | 231 / 270 / 485 | 66 | 288 | shade of rock 391, shade of houses 368, houses 221, shade of people 203 | the clouds |
| the goats' ledge | 1167 / 1208 / 1208 | 299 / 363 / 363 | 966 / 1249 / 2034 | 233 / 308 / 495 | 66 | 230 | rock 509, houses 448, shade of rock 411, shade of houses 347 | the clouds |
| the hollow | 538 / 554 / 554 | 147 / 178 / 178 | 777 / 907 / 1619 | 197 / 240 / 406 | 66 | 237 | shade of rock 321, shade of houses 259, houses 241, shade of people 196 | the clouds |
| the reader's bridge | 1050 / 1123 / 1123 | 292 / 343 / 343 | 868 / 1152 / 1817 | 203 / 275 / 439 | 66 | 206 | rock 594, shade of rock 333, shade of houses 331, houses 250 | the clouds |
| the reader's bench | 1099 / 1171 / 1171 | 306 / 357 / 357 | 817 / 1078 / 1709 | 191 / 256 / 402 | 66 | 205 | rock 642, shade of houses 331, shade of rock 286, houses 250 | the clouds |
| the Lip | 218 | 57 | 504 / 652 / 1092 | 110 / 146 / 235 | 66 | 126 | shade of rock 234, shade of people 189, people 94, shade of houses 80 | the clouds |
| the Lip, looking back | 1106 / 1123 / 1123 | 230 / 301 / 301 | 776 / 990 / 1579 | 129 / 202 / 331 | 66 | 100 | rock 558, houses 342, shade of rock 310, shade of houses 270 | the clouds |
| the kite maker's rock | 1305 / 1420 / 1420 | 371 / 438 / 438 | 966 / 1298 / 2056 | 238 / 318 / 502 | 66 | 264 | rock 662, houses 432, shade of houses 383, shade of rock 379 | the clouds |
| crown 1 | 833 / 896 / 896 | 210 / 243 / 243 | 721 / 1133 / 1715 | 141 / 218 / 322 | 66 | 48 | houses 379, rock 331, shade of rock 280, shade of houses 238 | the clouds |
| crown 2 | 841 / 959 / 959 | 210 / 263 / 263 | 694 / 1042 / 1709 | 132 / 224 / 352 | 66 | 48 | houses 363, rock 359, shade of rock 263, shade of houses 230 | the clouds |
| crown 3 | 857 / 953 / 953 | 223 / 282 / 282 | 779 / 1042 / 1666 | 132 / 209 / 317 | 66 | 74 | shade of houses 392, rock 379, houses 359, shade of people 194 | the clouds |
| crown 4 | 772 / 880 / 880 | 200 / 271 / 271 | 887 / 1237 / 2019 | 169 / 279 / 436 | 66 | 119 | shade of houses 421, houses 361, rock 295, shade of rock 263 | the clouds |
| crown 5 | 621 / 747 / 747 | 188 / 280 / 280 | 910 / 1199 / 1955 | 193 / 295 / 451 | 66 | 148 | shade of houses 418, shade of rock 287, houses 277, rock 239 | the clouds |
| crown 6 | 1024 / 1149 / 1149 | 212 / 293 / 293 | 994 / 1427 / 2340 | 202 / 333 / 530 | 66 | 71 | houses 534, shade of houses 432, shade of rock 352, rock 280 | the clouds |
| crown 7 | 1245 / 1368 / 1368 | 264 / 356 / 356 | 948 / 1304 / 2049 | 196 / 311 / 475 | 66 | 94 | houses 592, rock 425, shade of houses 389, shade of rock 349 | the clouds |
| crown 8 | 1264 / 1470 / 1470 | 293 / 368 / 368 | 805 / 1096 / 1809 | 168 / 269 / 433 | 66 | 63 | houses 536, rock 501, shade of houses 334, shade of rock 265 | the clouds |
| crown 9 | 1056 / 1156 / 1156 | 264 / 339 / 339 | 919 / 1256 / 2058 | 179 / 292 / 460 | 66 | 76 | houses 455, shade of houses 449, rock 384, shade of rock 260 | the clouds |
| crown 10 | 777 / 883 / 883 | 227 / 285 / 285 | 784 / 1094 / 1745 | 169 / 259 / 395 | 66 | 56 | shade of houses 351, rock 339, houses 321, shade of rock 227 | the clouds |

**Under the sea, noon**

| Eye | Thousand triangles | Draws | Shade: thousand triangles | Shade: draws | People | Lamps | Dearest at low, thousand triangles | The picture under something soft |
|---|---|---|---|---|---|---|---|---|
| 2-over-the-edge | 396 / 447 / 447 | 182 / 196 / 196 | 160 / 177 / 322 | 52 / 80 / 129 | 33 | 276 | houses 143, small things 104, shade of cloth and rods 100, people 79 | all of it by the water, 10 / 14 / 14 looks a dot; glows 274% more |
| 34-a-house | 418 / 510 / 510 | 172 / 188 / 188 | 171 / 225 / 411 | 51 / 85 / 144 | 45 | 276 | houses 135, people 111, small things 109, shade of cloth and rods 90 | all of it by the water, 10 / 14 / 14 looks a dot; glows 317% more |
| 6-the-ship | 468 / 499 / 499 | 190 / 204 / 204 | 142 / 171 / 313 | 48 / 86 / 136 | 37 | 276 | houses 215, small things 110, shade of cloth and rods 92, people 81 | all of it by the water, 10 / 14 / 14 looks a dot; glows 351% more |
| 9-the-deep-street | 481 / 575 / 575 | 211 / 224 / 224 | 183 / 276 / 524 | 58 / 111 / 193 | 48 | 276 | houses 175, people 142, shade of people 94, small things 83 | all of it by the water, 10 / 14 / 14 looks a dot; glows 342% more |
| 10-looking-up | 296 / 345 / 345 | 134 / 146 / 146 | 108 / 195 / 345 | 51 / 111 / 173 | 13 | 276 | houses 132, small things 84, shade of cloth and rods 76, rock 42 | all of it by the water, 10 / 14 / 14 looks a dot; glows 88% more |
| 11-the-arch | 97 / 99 / 99 | 88 / 92 / 92 | 38 / 46 / 75 | 32 / 40 / 66 | 3 | 276 | houses 43, shade of cloth and rods 36, small things 28, rock 19 | all of it by the water, 10 / 14 / 14 looks a dot; glows 36% more |
| 19-the-grotto | 301 / 318 / 318 | 153 / 162 / 162 | 123 / 157 / 268 | 55 / 80 / 125 | 55 | 276 | people 136, shade of cloth and rods 75, houses 65, rock 53 | all of it by the water, 10 / 14 / 14 looks a dot; glows 165% more |
| 3-the-market | 457 / 464 / 464 | 191 / 199 / 199 | 179 / 234 / 438 | 55 / 95 / 154 | 75 | 276 | people 207, houses 111, shade of people 111, rock 85 | all of it by the water, 10 / 14 / 14 looks a dot; glows 263% more |
| 8-the-bell-of-air | 517 / 592 / 592 | 185 / 197 / 197 | 199 / 234 / 428 | 58 / 97 / 160 | 57 | 276 | houses 171, people 148, small things 118, shade of cloth and rods 99 | all of it by the water, 10 / 14 / 14 looks a dot; glows 158% more |
| 37-along-the-wall | 141 / 161 / 161 | 101 / 105 / 105 | 41 / 57 / 100 | 28 / 41 / 65 | 0 | 276 | small things 63, houses 51, shade of small things 30, rock 26 | all of it by the water, 10 / 14 / 14 looks a dot; glows 96% more |

**In the cave, at each eye's own hour**

| Eye | Thousand triangles | Draws | Shade: thousand triangles | Shade: draws | People | Lamps | Dearest at low, thousand triangles | The picture under something soft |
|---|---|---|---|---|---|---|---|---|
| From the ledge, the first sight | 830 / 896 / 896 | 713 / 721 / 721 | 0 / 57 / 59 | 0 / 14 / 15 | 36 / 60 / 60 | laid once | all again under the lake 349, houses 226, rock 185, people 68 | the lake |
| Down in the first street | 1188 / 1406 / 1406 | 695 / 709 / 709 | 152 / 354 / 559 | 34 / 55 / 81 | 61 / 156 / 156 | laid once | houses 481, all again under the lake 396, rock 160, shade of people 152 | the lake |
| The market, before | 913 / 1075 / 1075 | 401 / 421 / 421 | 693 / 868 / 1456 | 122 / 149 / 233 | 126 / 184 / 184 | laid once | shade of people 462, houses 360, people 232, shade of houses 230 | the lake, the beam |
| The market, in the Light | 913 / 1075 / 1075 | 401 / 421 / 421 | 700 / 877 / 1468 | 112 / 138 / 220 | 126 / 184 / 184 | laid once | shade of people 459, houses 360, shade of houses 241, people 232 | the lake, the beam |
| The market, after | 913 / 1075 / 1075 | 401 / 421 / 421 | 691 / 829 / 1398 | 96 / 122 / 190 | 126 / 184 / 184 | laid once | shade of people 441, houses 360, shade of houses 249, people 232 | the lake, the beam |
| The narrowest lane | 797 / 919 / 919 | 320 / 334 / 334 | 481 / 650 / 1017 | 40 / 64 / 89 | 83 / 109 / 109 | laid once | shade of people 481, houses 389, people 159, all again under the lake 113 | the lake |
| A home, from its door | 294 / 338 / 338 | 135 / 138 / 138 | 155 / 358 / 509 | 32 / 49 / 75 | 23 | laid once | shade of people 155, houses 128, all again under the lake 48, people 43 | the lake |
| On its roof, from the bed | 1256 / 1471 / 1471 | 728 / 740 / 740 | 159 / 363 / 542 | 34 / 54 / 80 | 69 / 167 / 167 | laid once | houses 503, all again under the lake 411, rock 174, shade of people 159 | the lake |
| A hung house, from its ladder | 849 / 1079 / 1079 | 340 / 353 / 353 | 275 / 510 / 698 | 20 / 35 / 45 | 108 / 186 / 186 | laid once | houses 405, shade of people 275, people 206, rock 116 | the lake |
| The lake, from a boat | 782 / 1138 / 1138 | 405 / 427 / 427 | 165 / 516 / 696 | 24 / 60 / 78 | 78 / 235 / 235 | laid once | houses 338, all again under the lake 208, shade of people 165, people 147 | the lake |
| The smithy | 434 / 487 / 487 | 194 / 200 / 200 | 29 / 56 / 83 | 10 / 13 / 22 | 8 | laid once | houses 207, all again under the lake 153, rock 56, shade of people 29 | the lake |
| The water gate | 286 / 306 / 306 | 99 / 102 / 102 | 9 / 15 / 26 | 1 / 3 / 5 | 0 / 1 / 1 | laid once | all again under the lake 126, houses 112, rock 46, shade of people 9 | the lake |
| The green day outside | 226 / 235 / 235 | 50 | 3 / 3 / 6 | 2 / 2 / 4 | 1 | laid once | houses 103, all again under the lake 101, rock 19, shade of people 3 | the lake |
| The Light, from the ledge | 811 / 867 / 867 | 700 / 708 / 708 | 0 / 51 / 52 | 12 / 46 / 47 | 21 / 39 / 39 | laid once | all again under the lake 350, houses 228, rock 189, people 40 | the lake, the beam |
| The school and its steps | 821 / 920 / 920 | 355 / 366 / 366 | 394 / 529 / 794 | 25 / 44 / 59 | 66 / 87 / 87 | laid once | shade of people 394, houses 365, all again under the lake 207, people 126 | the lake |
| The lane nobody lights | 725 / 832 / 832 | 273 / 284 / 284 | 434 / 594 / 941 | 40 / 60 / 86 | 50 / 63 / 63 | laid once | houses 439, shade of people 434, people 97, all again under the lake 88 | the lake |
| Under the hole, looking up | 296 / 357 / 357 | 217 / 223 / 223 | 206 / 432 / 552 | 15 / 32 / 42 | 17 | laid once | shade of people 206, houses 129, rock 107, people 32 | the lake |
| The washing pans | 440 / 534 / 534 | 190 / 197 / 197 | 253 / 467 / 683 | 32 / 52 / 79 | 41 / 42 / 42 | laid once | shade of people 253, houses 221, people 78, all again under the lake 63 | the lake |
| The fall, from the market | 550 / 607 / 607 | 313 / 320 / 320 | 180 / 276 / 385 | 17 / 28 / 43 | 17 / 24 / 24 | laid once | houses 212, all again under the lake 188, shade of people 180, rock 101 | the lake |
| Down the year stair | 1252 / 1465 / 1465 | 573 / 592 / 592 | 474 / 729 / 1090 | 34 / 67 / 91 | 112 / 164 / 164 | laid once | houses 544, shade of people 474, all again under the lake 331, people 214 | the lake |
| The lamp house, from the market | 893 / 1118 / 1118 | 326 / 337 / 337 | 375 / 628 / 966 | 29 / 58 / 77 | 132 / 221 / 221 | laid once | houses 418, shade of people 375, people 252, all again under the lake 107 | the lake |
| On the hung row | 1105 / 1385 / 1385 | 433 / 458 / 458 | 402 / 625 / 954 | 32 / 58 / 80 | 121 / 164 / 164 | laid once | houses 610, shade of people 402, people 233, rock 117 | the lake |
| From the highest row, over the city | 1439 / 1761 / 1761 | 808 / 827 / 827 | 195 / 500 / 709 | 26 / 58 / 78 | 99 / 216 / 216 | laid once | houses 614, all again under the lake 402, shade of people 195, people 191 | the lake |
| The stone, from two metres | 87 / 115 / 115 | 73 / 78 / 78 | 0 / 12 / 12 | 0 / 5 / 5 | 1 | laid once | rock 54, all again under the lake 15, houses 14, people 1 | the lake |
