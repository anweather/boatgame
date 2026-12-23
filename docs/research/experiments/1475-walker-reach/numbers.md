# #1475's table: the made islands of seeds 1 to 50

The island of square (1, 0) of each world seed, settled as the game settles it (`IslandMaker.For`, `Settle(SiteGrant.Own)`), its height `IslandShape.Height` on a 1 m grid, flooded from every landing (`IslandCheck.Landings`). Printed by `WalkerReachTests.TheMadeIslandsOfFiftySeeds`; 300 uphill walks a seed from points on the reached ground. A lower top is "a knoll" when it stands 2 m above the lowest ground 15 m round it; a top lower than that is a bump on a slope or a flat (the 0 m ones are bumps on the beach). Unreached pieces under 25 m2 are left out.

| seed | island | landings | land m2 | reached | top m | top reached | uphill walks: summit / lower top (of them a knoll standing 2 m) / cliff rim | lower tops' median height, share of the top | largest unreached pieces: m2, top m, walled by |
|---|---|---|---|---|---|---|---|---|
| 1 | jungle Ridge r 123 peak 86 cliffs 0.47 | 9 | 77036 | 100.0% | 84 | yes | 186 / 61 (61) / 53 | 39 m, 46% | - |
| 2 | palms Ridge r 81 peak 22 cliffs 0.03 | 16 | 23262 | 100.0% | 23 | yes | 287 / 13 (13) / 0 | 0 m, 1% | - |
| 3 | palms Crescent r 30 peak 16 cliffs 0.00 | 1 | 2743 | 100.0% | 17 | yes | 93 / 63 (63) / 144 | 6 m, 35% | - |
| 4 | thorn Mesa r 90 peak 14 cliffs 0.36 | 2 | 36603 | 100.0% | 15 | yes | 134 / 155 (131) / 11 | 6 m, 42% | - |
| 5 | birdmount Dome r 293 peak 75 cliffs 0.82 | 1 | 403653 | 100.0% | 78 | yes | 24 / 265 (264) / 11 | 69 m, 89% | - |
| 6 | downs Rolling r 217 peak 18 cliffs 0.12 | 1 | 219503 | 100.0% | 16 | yes | 20 / 280 (217) / 0 | 11 m, 71% | - |
| 7 | palms Twins r 95 peak 30 cliffs 0.02 | 11 | 18879 | 100.0% | 30 | yes | 99 / 177 (175) / 24 | 20 m, 67% | - |
| 8 | downs Rolling r 332 peak 37 cliffs 0.22 | 3 | 578027 | 100.0% | 37 | yes | 9 / 289 (269) / 2 | 23 m, 63% | - |
| 9 | palms Ridge r 341 peak 46 cliffs 0.00 | 24 | 415981 | 100.0% | 45 | yes | 230 / 70 (67) / 0 | 25 m, 56% | - |
| 10 | palms Crescent r 304 peak 31 cliffs 0.17 | 2 | 328873 | 100.0% | 33 | yes | 109 / 191 (136) / 0 | 30 m, 91% | - |
| 11 | ashgarden Dome r 62 peak 14 cliffs 0.08 | 1 | 17733 | 100.0% | 14 | yes | 276 / 24 (10) / 0 | 0 m, 2% | - |
| 12 | jungle Dome r 185 peak 94 cliffs 0.55 | 5 | 180536 | 100.0% | 95 | yes | 173 / 113 (111) / 14 | 40 m, 42% | - |
| 13 | downs Rolling r 628 peak 71 cliffs 0.46 | 6 | 1945360 | 100.0% | 57 | yes | 5 / 293 (236) / 2 | 39 m, 68% | - |
| 14 | thorn Dome r 76 peak 18 cliffs 0.23 | 15 | 19088 | 100.0% | 19 | yes | 267 / 33 (29) / 0 | 0 m, 1% | - |
| 15 | downs Rolling r 40 peak 11 cliffs 0.15 | 2 | 7489 | 100.0% | 8 | yes | 59 / 238 (233) / 3 | 5 m, 67% | - |
| 16 | jungle Dome r 159 peak 124 cliffs 0.56 | 5 | 140482 | 100.0% | 118 | yes | 107 / 142 (140) / 51 | 63 m, 53% | - |
| 17 | downs Ridge r 563 peak 44 cliffs 0.24 | 2 | 1086165 | 100.0% | 45 | yes | 2 / 298 (149) / 0 | 30 m, 68% | - |
| 18 | mangrove Shelf r 263 peak 4 cliffs 0.12 | 1 | 356922 | 100.0% | 5 | yes | 269 / 31 (13) / 0 | 0 m, 5% | - |
| 19 | downs Rolling r 42 peak 14 cliffs 0.27 | 4 | 7514 | 100.0% | 11 | yes | 31 / 263 (263) / 6 | 7 m, 62% | - |
| 20 | downs Ridge r 108 peak 23 cliffs 0.46 | 5 | 54108 | 100.0% | 19 | yes | 180 / 117 (117) / 3 | 10 m, 53% | - |
| 21 | thorn Ridge r 44 peak 22 cliffs 0.18 | 4 | 10465 | 100.0% | 19 | yes | 221 / 79 (75) / 0 | 14 m, 75% | - |
| 22 | downs Rolling r 860 peak 63 cliffs 0.30 | 3 | 3256154 | 100.0% | 54 | yes | 18 / 282 (97) / 0 | 34 m, 63% | - |
| 23 | palms Ridge r 170 peak 17 cliffs 0.00 | 19 | 136934 | 100.0% | 17 | yes | 273 / 27 (7) / 0 | 0 m, 1% | - |
| 24 | palms Twins r 30 peak 18 cliffs 0.03 | 2 | 1535 | 43.8% | 17 | no | 0 / 240 (239) / 60 | 12 m, 67% | 863, 17, the sea |
| 25 | palms Dome r 197 peak 27 cliffs 0.00 | 6 | 139178 | 100.0% | 28 | yes | 214 / 86 (66) / 0 | 14 m, 49% | - |
| 26 | downs Rolling r 629 peak 82 cliffs 0.28 | 24 | 1431213 | 100.0% | 62 | yes | 14 / 286 (257) / 0 | 47 m, 77% | - |
| 27 | palms Twins r 109 peak 25 cliffs 0.00 | 12 | 23696 | 100.0% | 24 | yes | 95 / 201 (190) / 4 | 16 m, 68% | - |
| 28 | downs Rolling r 39 peak 12 cliffs 0.32 | 2 | 5966 | 100.0% | 10 | yes | 39 / 256 (256) / 5 | 6 m, 65% | - |
| 29 | palms Ridge r 36 peak 22 cliffs 0.03 | 7 | 5834 | 100.0% | 20 | yes | 132 / 168 (167) / 0 | 16 m, 80% | - |
| 30 | birdmount Dome r 150 peak 39 cliffs 0.76 | 2 | 89241 | 100.0% | 39 | yes | 118 / 165 (164) / 17 | 18 m, 46% | - |
| 31 | birdmount Spires r 153 peak 43 cliffs 0.58 | 4 | 84679 | 100.0% | 32 | yes | 0 / 239 (118) / 61 | 7 m, 20% | - |
| 32 | downs Ridge r 231 peak 26 cliffs 0.37 | 5 | 323192 | 100.0% | 24 | yes | 8 / 291 (129) / 1 | 18 m, 76% | - |
| 33 | thorn Mesa r 116 peak 30 cliffs 0.50 | 8 | 58072 | 100.0% | 32 | yes | 65 / 152 (117) / 83 | 14 m, 43% | - |
| 34 | downs Ridge r 238 peak 19 cliffs 0.24 | 3 | 286023 | 100.0% | 18 | yes | 223 / 77 (10) / 0 | 17 m, 91% | - |
| 35 | thorn Ridge r 240 peak 37 cliffs 0.22 | 11 | 269455 | 100.0% | 31 | yes | 265 / 35 (15) / 0 | 2 m, 8% | - |
| 36 | jungle Ridge r 73 peak 69 cliffs 0.32 | 5 | 19732 | 100.0% | 64 | yes | 1 / 48 (48) / 251 | 23 m, 36% | - |
| 37 | thorn Ridge r 666 peak 53 cliffs 0.46 | 12 | 1736411 | 100.0% | 54 | yes | 4 / 295 (121) / 1 | 31 m, 58% | - |
| 38 | palms Dome r 127 peak 33 cliffs 0.26 | 4 | 60254 | 100.0% | 33 | yes | 234 / 63 (61) / 3 | 11 m, 32% | - |
| 39 | downs Rolling r 292 peak 28 cliffs 0.33 | 6 | 309749 | 100.0% | 23 | yes | 9 / 291 (241) / 0 | 18 m, 78% | - |
| 40 | downs Ridge r 53 peak 21 cliffs 0.22 | 2 | 10740 | 100.0% | 19 | yes | 184 / 114 (111) / 2 | 12 m, 63% | - |
| 41 | downs Rolling r 440 peak 33 cliffs 0.14 | 2 | 628529 | 100.0% | 26 | yes | 27 / 273 (150) / 0 | 17 m, 66% | - |
| 42 | downs Rolling r 165 peak 31 cliffs 0.35 | 6 | 119581 | 100.0% | 24 | yes | 30 / 267 (250) / 3 | 18 m, 73% | - |
| 43 | downs Rolling r 303 peak 46 cliffs 0.16 | 1 | 512194 | 100.0% | 36 | yes | 20 / 280 (261) / 0 | 28 m, 78% | - |
| 44 | downs Rolling r 177 peak 20 cliffs 0.18 | 1 | 106697 | 100.0% | 16 | yes | 23 / 277 (253) / 0 | 11 m, 71% | - |
| 45 | thorn Mesa r 40 peak 18 cliffs 0.26 | 1 | 7880 | 100.0% | 18 | yes | 56 / 152 (117) / 92 | 8 m, 44% | - |
| 46 | jungle Ridge r 606 peak 270 cliffs 0.65 | 2 | 1628633 | 100.0% | 279 | yes | 3 / 291 (290) / 6 | 165 m, 59% | - |
| 47 | downs Rolling r 152 peak 24 cliffs 0.40 | 4 | 100651 | 100.0% | 21 | yes | 29 / 267 (262) / 4 | 14 m, 68% | - |
| 48 | thorn Mesa r 436 peak 42 cliffs 0.43 | 6 | 786435 | 100.0% | 44 | yes | 24 / 264 (117) / 12 | 19 m, 44% | - |
| 49 | downs Rolling r 110 peak 21 cliffs 0.42 | 3 | 59378 | 100.0% | 19 | yes | 12 / 284 (274) / 4 | 13 m, 69% | - |
| 50 | jungle Dome r 337 peak 202 cliffs 0.52 | 6 | 429907 | 100.0% | 216 | yes | 2 / 192 (188) / 106 | 162 m, 75% | - |

WALKER REACH 50 seeds: mean 98.9% of the land reached, 49 with over 99%, top reached on 49; uphill walks 15000: summit 4903 (33%), lower top 9058 (60%; 7348 on a knoll standing 2 m over 15 m round), cliff rim 1039 (7%); 50 seeds with a walk stuck on a lower top, 0 with every walk at the summit, 15 with over half
