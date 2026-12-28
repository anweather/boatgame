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

1. **Shade above the clouds:** 0.4 to 1.2 million triangles in two rings, now of rock and houses; the people are parted by place (brief 444, below).
2. **The hall drawn again under the lake:** 50 to 410 thousand triangles and up to 300 draws, at every detail, wherever the lake can be seen. Leaving out its rock at low is a choice: lamps behind pillars would then shine in the water.

Smaller: the rock above the clouds is not drawn in at low (at 0.55 the picture has some 12% fewer triangles, up to a fifth; no other cliff in the game is, and how it looks was not pictured). Under the sea the lamps' soft glows lie over the screen up to three and a half times, hidden ones counted. Each handful of growth and people there has a box of its own, but who throws a shade there stands within 9 m of the eye, or is kelp seen all round, so nearly every ring holds them still.
The cave's walkers are drawn to any distance.

## The people's shade, before and after (brief 444)

Thousand triangles of shade, low / middle / high, all kinds together; counted, not timed.

| City | What changed | Before | Now |
|---|---|---|---|
| In the cave, 20 eyes where no sun comes | nobody throws a shade but near the sun's spot, as the houses, and in reach of the one torch that has a shadow | up to 481 / 729 / 1090 | 0 |
| In the cave, the market with the beam | the same | 693 / 868 / 1456 | 649 / 713 / 1299 |
| Above the clouds, 20 eyes | people in parts, 32 m and 16 people at most | 504 to 1291 / 652 to 1427 / 1092 to 2391 | 360 to 1162 / 536 to 1305 / 829 to 2228 |
| Under the sea, 10 eyes | a box round each handful, not round the city | 38 to 199 / 46 to 276 / 75 to 524 | the same but for 4 to 14 thousand less at three eyes |

The picture above the clouds is 4 to 143 thousand triangles lighter too, for 1 to 24 draws more. Draws of shade rise there by 1 to 25.
A cure under the sea would be a rule for who throws a shade in the far rings, which changes the look: not done.
At the cave's water gate one person stood in the open day and threw a shade; by the rule they do not now.

The cave's bench draws the chair's Light the same to the dot by the old rule and the new (`chair-views` 4 and 7), where all who are near enough to be in its picture of the shade are near the light. The sea's bench draws the same to the dot too (eyes 3 and 9), but it does not know the new boxes, so that shows only that nothing else changed. Both draw middle and high alike. Above the clouds there is no bench with the game's people: `ShadeOfThePeopleTests` holds that the parts are the same corners in the same colours. Nothing was seen in Unity.

| The Light, by the new rule | The market under the sea |
|---|---|
| ![](shade-in-the-cave.jpg) | ![](shade-under-the-sea.jpg) |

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
| the lift's head | 805 / 838 / 838 | 281 | 1162 / 1305 / 2228 | 266 / 374 / 638 | 66 | 160 | shade of rock 518, rock 486, shade of houses 461, houses 244 | the clouds |
| the plank street | 555 / 623 / 623 | 158 / 218 / 218 | 956 / 1057 / 1875 | 219 / 292 / 510 | 66 | 199 | shade of houses 412, shade of rock 368, houses 234, rock 223 | the clouds |
| the market | 473 / 509 / 509 | 166 / 204 / 204 | 925 / 1018 / 1825 | 241 / 281 / 504 | 66 | 288 | shade of rock 391, shade of houses 368, houses 221, rock 167 | the clouds |
| the goats' ledge | 1056 / 1097 / 1097 | 303 / 367 / 367 | 931 / 1121 / 1825 | 243 / 318 / 512 | 66 | 230 | rock 509, houses 448, shade of rock 411, shade of houses 347 | the clouds |
| the hollow | 395 / 411 / 411 | 149 / 180 / 180 | 710 / 876 / 1518 | 205 / 251 / 424 | 66 | 237 | shade of rock 321, shade of houses 259, houses 241, shade of people 130 | the clouds |
| the reader's bridge | 925 / 998 / 998 | 296 / 347 / 347 | 797 / 1027 / 1611 | 212 / 286 / 457 | 66 | 206 | rock 594, shade of rock 333, shade of houses 331, houses 250 | the clouds |
| the reader's bench | 977 / 1049 / 1049 | 311 / 362 / 362 | 747 / 938 / 1485 | 200 / 266 / 419 | 66 | 205 | rock 642, shade of houses 331, shade of rock 286, houses 250 | the clouds |
| the Lip | 145 | 58 | 360 / 536 / 829 | 113 / 151 / 242 | 66 | 126 | shade of rock 234, shade of houses 80, houses 71, rock 52 | the clouds |
| the Lip, looking back | 1026 / 1043 / 1043 | 239 / 310 / 310 | 692 / 815 / 1314 | 137 / 210 / 345 | 66 | 100 | rock 558, houses 342, shade of rock 310, shade of houses 270 | the clouds |
| the kite maker's rock | 1207 / 1322 / 1322 | 380 / 447 / 447 | 927 / 1162 / 1840 | 250 / 329 / 520 | 66 | 264 | rock 662, houses 432, shade of houses 383, shade of rock 379 | the clouds |
| crown 1 | 829 / 892 / 892 | 226 / 259 / 259 | 551 / 900 / 1298 | 146 / 228 / 333 | 66 | 48 | houses 379, rock 331, shade of rock 280, shade of houses 238 | the clouds |
| crown 2 | 834 / 952 / 952 | 225 / 278 / 278 | 528 / 903 / 1390 | 138 / 235 / 365 | 66 | 48 | houses 363, rock 359, shade of rock 263, shade of houses 230 | the clouds |
| crown 3 | 829 / 925 / 925 | 236 / 295 / 295 | 595 / 893 / 1333 | 133 / 217 / 326 | 66 | 74 | shade of houses 392, rock 379, houses 359, shade of rock 192 | the clouds |
| crown 4 | 737 / 845 / 845 | 211 / 282 / 282 | 737 / 1101 / 1720 | 177 / 291 / 452 | 66 | 119 | shade of houses 421, houses 361, rock 295, shade of rock 263 | the clouds |
| crown 5 | 565 / 691 / 691 | 194 / 286 / 286 | 764 / 1063 / 1653 | 200 / 305 / 464 | 66 | 148 | shade of houses 418, shade of rock 287, houses 277, rock 239 | the clouds |
| crown 6 | 968 / 1094 / 1094 | 230 / 311 / 311 | 847 / 1287 / 2044 | 211 / 344 / 547 | 66 | 71 | houses 534, shade of houses 432, shade of rock 352, rock 280 | the clouds |
| crown 7 | 1224 / 1347 / 1347 | 287 / 379 / 379 | 794 / 1158 / 1725 | 202 / 319 / 485 | 66 | 94 | houses 592, rock 425, shade of houses 389, shade of rock 349 | the clouds |
| crown 8 | 1250 / 1455 / 1455 | 317 / 392 / 392 | 635 / 964 / 1495 | 171 / 278 / 442 | 66 | 63 | houses 536, rock 501, shade of houses 334, shade of rock 265 | the clouds |
| crown 9 | 965 / 1065 / 1065 | 281 / 356 / 356 | 776 / 1127 / 1776 | 185 / 302 / 473 | 66 | 76 | houses 455, shade of houses 449, rock 384, shade of rock 260 | the clouds |
| crown 10 | 742 / 848 / 848 | 237 / 295 / 295 | 634 / 958 / 1435 | 177 / 271 / 409 | 66 | 56 | shade of houses 351, rock 339, houses 321, shade of rock 227 | the clouds |

**Under the sea, noon**

| Eye | Thousand triangles | Draws | Shade: thousand triangles | Shade: draws | People | Lamps | Dearest at low, thousand triangles | The picture under something soft |
|---|---|---|---|---|---|---|---|---|
| 2-over-the-edge | 396 / 447 / 447 | 182 / 196 / 196 | 156 / 177 / 318 | 51 / 80 / 128 | 33 | 276 | houses 143, small things 104, shade of cloth and rods 100, people 79 | all of it by the water, 10 / 14 / 14 looks a dot; glows 274% more |
| 34-a-house | 418 / 510 / 510 | 172 / 188 / 188 | 171 / 225 / 397 | 51 / 85 / 143 | 45 | 276 | houses 135, people 111, small things 109, shade of cloth and rods 90 | all of it by the water, 10 / 14 / 14 looks a dot; glows 317% more |
| 6-the-ship | 468 / 499 / 499 | 190 / 204 / 204 | 138 / 171 / 309 | 47 / 86 / 135 | 37 | 276 | houses 215, small things 110, shade of cloth and rods 92, people 81 | all of it by the water, 10 / 14 / 14 looks a dot; glows 351% more |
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
| From the ledge, the first sight | 830 / 896 / 896 | 713 / 721 / 721 | 0 | 0 | 36 / 60 / 60 | laid once | all again under the lake 349, houses 226, rock 185, people 68 | the lake |
| Down in the first street | 1188 / 1406 / 1406 | 695 / 709 / 709 | 0 | 0 | 61 / 156 / 156 | laid once | houses 481, all again under the lake 396, rock 160, people 113 | the lake |
| The market, before | 913 / 1075 / 1075 | 401 / 421 / 421 | 649 / 713 / 1299 | 111 / 121 / 204 | 126 / 184 / 184 | laid once | shade of people 419, houses 360, people 232, shade of houses 230 | the lake, the beam |
| The market, in the Light | 913 / 1075 / 1075 | 401 / 421 / 421 | 661 / 721 / 1310 | 104 / 113 / 194 | 126 / 184 / 184 | laid once | shade of people 420, houses 360, shade of houses 241, people 232 | the lake, the beam |
| The market, after | 913 / 1075 / 1075 | 401 / 421 / 421 | 656 / 659 / 1203 | 86 / 94 / 157 | 126 / 184 / 184 | laid once | shade of people 406, houses 360, shade of houses 249, people 232 | the lake, the beam |
| The narrowest lane | 797 / 919 / 919 | 320 / 334 / 334 | 0 | 0 | 83 / 109 / 109 | laid once | houses 389, people 159, all again under the lake 113, rock 91 | the lake |
| A home, from its door | 294 / 338 / 338 | 135 / 138 / 138 | 0 | 0 | 23 | laid once | houses 128, all again under the lake 48, people 43, rock 38 | the lake |
| On its roof, from the bed | 1256 / 1471 / 1471 | 728 / 740 / 740 | 0 | 0 | 69 / 167 / 167 | laid once | houses 503, all again under the lake 411, rock 174, people 129 | the lake |
| A hung house, from its ladder | 849 / 1079 / 1079 | 340 / 353 / 353 | 0 | 0 | 108 / 186 / 186 | laid once | houses 405, people 206, rock 116, all again under the lake 94 | the lake |
| The lake, from a boat | 782 / 1138 / 1138 | 405 / 427 / 427 | 0 | 0 | 78 / 235 / 235 | laid once | houses 338, all again under the lake 208, people 147, rock 88 | the lake |
| The smithy | 434 / 487 / 487 | 194 / 200 / 200 | 0 | 0 | 8 | laid once | houses 207, all again under the lake 153, rock 56, people 15 | the lake |
| The water gate | 286 / 306 / 306 | 99 / 102 / 102 | 0 | 0 | 0 / 1 / 1 | laid once | all again under the lake 126, houses 112, rock 46, small things 0 | the lake |
| The green day outside | 226 / 235 / 235 | 50 | 0 | 0 | 1 | laid once | houses 103, all again under the lake 101, rock 19, people 1 | the lake |
| The Light, from the ledge | 811 / 867 / 867 | 700 / 708 / 708 | 0 / 9 / 9 | 12 / 35 / 35 | 21 / 39 / 39 | laid once | all again under the lake 350, houses 228, rock 189, people 40 | the lake, the beam |
| The school and its steps | 821 / 920 / 920 | 355 / 366 / 366 | 0 | 0 | 66 / 87 / 87 | laid once | houses 365, all again under the lake 207, people 126, rock 87 | the lake |
| The lane nobody lights | 725 / 832 / 832 | 273 / 284 / 284 | 0 | 0 | 50 / 63 / 63 | laid once | houses 439, people 97, all again under the lake 88, rock 74 | the lake |
| Under the hole, looking up | 296 / 357 / 357 | 217 / 223 / 223 | 0 | 0 | 17 | laid once | houses 129, rock 107, people 32, small things 16 | the lake |
| The washing pans | 440 / 534 / 534 | 190 / 197 / 197 | 0 | 0 | 41 / 42 / 42 | laid once | houses 221, people 78, all again under the lake 63, rock 56 | the lake |
| The fall, from the market | 550 / 607 / 607 | 313 / 320 / 320 | 0 | 0 | 17 / 24 / 24 | laid once | houses 212, all again under the lake 188, rock 101, people 31 | the lake |
| Down the year stair | 1252 / 1465 / 1465 | 573 / 592 / 592 | 0 | 0 | 112 / 164 / 164 | laid once | houses 544, all again under the lake 331, people 214, rock 141 | the lake |
| The lamp house, from the market | 893 / 1118 / 1118 | 326 / 337 / 337 | 0 | 0 | 132 / 221 / 221 | laid once | houses 418, people 252, all again under the lake 107, rock 91 | the lake |
| On the hung row | 1105 / 1385 / 1385 | 433 / 458 / 458 | 0 | 0 | 121 / 164 / 164 | laid once | houses 610, people 233, rock 117, all again under the lake 110 | the lake |
| From the highest row, over the city | 1439 / 1761 / 1761 | 808 / 827 / 827 | 0 | 0 | 99 / 216 / 216 | laid once | houses 614, all again under the lake 402, people 191, rock 186 | the lake |
| The stone, from two metres | 87 / 115 / 115 | 73 / 78 / 78 | 0 | 0 | 1 | laid once | rock 54, all again under the lake 15, houses 14, people 1 | the lake |
