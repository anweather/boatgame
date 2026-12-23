# #1272: islands coming into sight, seeds 1, 2, 3

The made world's layout (`IslandLayout.All`, the hand-made islands left out as the census leaves them), the census's rules (`Horizon`): over the curve of a 2000 km world, through clear air (60 km reach, seen to 97 km) or damp (18 km, seen to 29 km), over 0.1 degree wide. The deck's eye 2.5 m; the summit's the island's peak (and its trees' 16 m where it grows them, as the census's top) plus 1.7 m, at its middle.

Seed 1: 547 islands, 16 open ocean, 130 scattered seas, 401 archipelago.
Seed 2: 550 islands, 24 open ocean, 119 scattered seas, 407 archipelago.
Seed 3: 542 islands, 21 open ocean, 108 scattered seas, 413 archipelago.

The paces, in metres a minute: hurried is a minute of play with the crew seated (W16's in-play passage to the first city: the raft 22 km in 59 minutes, the ship 21.3 km in 36), at the helm a minute of the world's own time (the raft 6.7 hours, the ship 4.0 for the same).
- raft, hurried: 373 m
- ship, hurried: 592 m
- raft, at the helm: 55 m
- ship, at the helm: 89 m

Lines: from each island's landing toward the 6 nearest islands its summit shows in that air, until 300 m off it or aground on another; and 300 random headings a seed from random points at sea, 30 km or till aground or the world's north or south edge. Sampled a minute at a time; an island new to the line is one not in sight at its first minute nor seen since on it.

"Clear, standing out" counts only an island in clear air over 0.5 degree wide (about 15 pixels at 1440p, where the census's 0.1 degree is 3) whose part over the curve stands over 0.2 degree tall (about 6 pixels): one a player would pick out without looking for it.

## Sailing, random headings, the three seeds together

| boat | air | seascape | lines | minutes sailed | new islands an hour | minutes between new islands, median | longest tenth from | in sight at once, median (tenth to ninth tenth) | none in sight | minutes in blanks of 15+ min | in blanks of 30+ min | longest blank on a line, median |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| raft, hurried | clear | open ocean | 487 | 36180 | 3.7 | 6 | 29 | 3 (1 to 9) | 5% | 72% | 48% | 36 |
| raft, hurried | clear | scattered seas | 326 | 22451 | 17.2 | 2 | 9 | 14 (4 to 47) | 0% | 37% | 18% | 18 |
| raft, hurried | clear | archipelago | 87 | 4773 | 40.2 | 1 | 4 | 57 (31 to 88) | 0% | 7% | 1% | 8 |
| raft, hurried | damp | open ocean | 487 | 36180 | 3.6 | 6 | 29 | 3 (1 to 8) | 6% | 73% | 49% | 36 |
| raft, hurried | damp | scattered seas | 326 | 22451 | 17.1 | 2 | 9 | 14 (4 to 46) | 0% | 38% | 18% | 18 |
| raft, hurried | damp | archipelago | 87 | 4773 | 40.2 | 1 | 4 | 57 (30 to 87) | 0% | 7% | 1% | 8 |
| raft, hurried | clear, standing out | open ocean | 487 | 36180 | 1.9 | 11 | 44 | 1 (0 to 3) | 28% | 84% | 63% | 44 |
| raft, hurried | clear, standing out | scattered seas | 326 | 22451 | 9.9 | 3 | 14 | 5 (1 to 18) | 3% | 50% | 28% | 24 |
| raft, hurried | clear, standing out | archipelago | 87 | 4773 | 26.8 | 2 | 5 | 23 (13 to 36) | 0% | 12% | 5% | 9 |
| ship, hurried | clear | open ocean | 487 | 22826 | 5.8 | 4 | 19 | 3 (1 to 9) | 5% | 57% | 29% | 22 |
| ship, hurried | clear | scattered seas | 326 | 14267 | 27.2 | 1 | 6 | 14 (4 to 47) | 0% | 24% | 8% | 11 |
| ship, hurried | clear | archipelago | 87 | 3117 | 64.0 | 1 | 3 | 59 (31 to 88) | 0% | 1% | 0% | 5 |
| ship, hurried | damp | open ocean | 487 | 22826 | 5.7 | 4 | 19 | 3 (1 to 8) | 6% | 58% | 29% | 22 |
| ship, hurried | damp | scattered seas | 326 | 14267 | 27.1 | 1 | 6 | 14 (4 to 46) | 0% | 24% | 8% | 11 |
| ship, hurried | damp | archipelago | 87 | 3117 | 64.0 | 1 | 3 | 59 (31 to 87) | 0% | 1% | 0% | 5 |
| ship, hurried | clear, standing out | open ocean | 487 | 22826 | 3.0 | 7 | 28 | 1 (0 to 3) | 28% | 71% | 41% | 28 |
| ship, hurried | clear, standing out | scattered seas | 326 | 14267 | 15.7 | 2 | 9 | 5 (1 to 18) | 3% | 36% | 12% | 15 |
| ship, hurried | clear, standing out | archipelago | 87 | 3117 | 42.9 | 1 | 3 | 24 (13 to 36) | 0% | 6% | 2% | 5 |
| raft, at the helm | clear | open ocean | 487 | 243993 | 0.6 | 34 | 186 | 3 (1 to 9) | 5% | 96% | 92% | 245 |
| raft, at the helm | clear | scattered seas | 326 | 149425 | 2.5 | 9 | 51 | 14 (4 to 46) | 0% | 88% | 72% | 122 |
| raft, at the helm | clear | archipelago | 87 | 29801 | 5.9 | 6 | 23 | 56 (29 to 86) | 0% | 60% | 35% | 49 |
| raft, at the helm | damp | open ocean | 487 | 243993 | 0.5 | 34 | 190 | 3 (1 to 8) | 6% | 96% | 92% | 245 |
| raft, at the helm | damp | scattered seas | 326 | 149425 | 2.5 | 9 | 51 | 13 (4 to 45) | 0% | 88% | 73% | 122 |
| raft, at the helm | damp | archipelago | 87 | 29801 | 5.9 | 6 | 23 | 56 (29 to 85) | 0% | 60% | 36% | 49 |
| raft, at the helm | clear, standing out | open ocean | 487 | 243993 | 0.3 | 74 | 297 | 1 (0 to 3) | 28% | 98% | 97% | 301 |
| raft, at the helm | clear, standing out | scattered seas | 326 | 149425 | 1.5 | 15 | 84 | 5 (1 to 18) | 3% | 94% | 83% | 166 |
| raft, at the helm | clear, standing out | archipelago | 87 | 29801 | 3.9 | 9 | 32 | 22 (12 to 35) | 0% | 73% | 47% | 53 |
| ship, at the helm | clear | open ocean | 487 | 150800 | 0.9 | 21 | 116 | 3 (1 to 9) | 5% | 93% | 87% | 151 |
| ship, at the helm | clear | scattered seas | 326 | 92361 | 4.1 | 6 | 32 | 14 (4 to 46) | 0% | 78% | 60% | 76 |
| ship, at the helm | clear | archipelago | 87 | 18422 | 9.6 | 4 | 14 | 56 (29 to 86) | 0% | 42% | 21% | 30 |
| ship, at the helm | damp | open ocean | 487 | 150800 | 0.9 | 21 | 118 | 3 (1 to 8) | 6% | 93% | 87% | 151 |
| ship, at the helm | damp | scattered seas | 326 | 92361 | 4.1 | 6 | 32 | 13 (4 to 45) | 0% | 78% | 61% | 76 |
| ship, at the helm | damp | archipelago | 87 | 18422 | 9.6 | 4 | 14 | 56 (29 to 85) | 0% | 43% | 21% | 30 |
| ship, at the helm | clear, standing out | open ocean | 487 | 150800 | 0.5 | 46 | 184 | 1 (0 to 3) | 28% | 97% | 94% | 186 |
| ship, at the helm | clear, standing out | scattered seas | 326 | 92361 | 2.4 | 10 | 53 | 5 (1 to 18) | 3% | 87% | 72% | 102 |
| ship, at the helm | clear, standing out | archipelago | 87 | 18422 | 6.4 | 5 | 20 | 22 (12 to 35) | 0% | 56% | 31% | 32 |

## Sailing, island to island, the three seeds together

| boat | air | seascape | lines | minutes sailed | new islands an hour | minutes between new islands, median | longest tenth from | in sight at once, median (tenth to ninth tenth) | none in sight | minutes in blanks of 15+ min | in blanks of 30+ min | longest blank on a line, median |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| raft, hurried | clear | open ocean | 315 | 22347 | 6.7 | 4 | 18 | 4 (1 to 11) | 2% | 51% | 21% | 22 |
| raft, hurried | clear | scattered seas | 2141 | 45772 | 18.8 | 2 | 7 | 13 (4 to 43) | 0% | 23% | 6% | 8 |
| raft, hurried | clear | archipelago | 7326 | 48938 | 37.8 | 1 | 3 | 56 (28 to 90) | 0% | 1% | 0% | 2 |
| raft, hurried | damp | open ocean | 288 | 20131 | 6.8 | 3 | 17 | 4 (1 to 12) | 1% | 49% | 20% | 21 |
| raft, hurried | damp | scattered seas | 2137 | 45056 | 18.9 | 2 | 7 | 13 (4 to 43) | 0% | 24% | 6% | 8 |
| raft, hurried | damp | archipelago | 7326 | 48909 | 37.9 | 1 | 3 | 56 (28 to 89) | 0% | 1% | 0% | 2 |
| raft, hurried | clear, standing out | open ocean | 148 | 10078 | 6.1 | 4 | 17 | 3 (1 to 10) | 3% | 46% | 18% | 19 |
| raft, hurried | clear, standing out | scattered seas | 1852 | 40766 | 12.8 | 2 | 9 | 7 (2 to 19) | 1% | 26% | 7% | 9 |
| raft, hurried | clear, standing out | archipelago | 7326 | 49385 | 24.6 | 1 | 4 | 22 (12 to 35) | 0% | 2% | 0% | 3 |
| ship, hurried | clear | open ocean | 315 | 14146 | 10.4 | 3 | 12 | 4 (1 to 11) | 3% | 32% | 2% | 14 |
| ship, hurried | clear | scattered seas | 2141 | 29327 | 29.0 | 1 | 5 | 14 (4 to 43) | 0% | 10% | 1% | 5 |
| ship, hurried | clear | archipelago | 7326 | 32550 | 54.6 | 1 | 2 | 56 (28 to 90) | 0% | 0% | 0% | 1 |
| ship, hurried | damp | open ocean | 288 | 12742 | 10.6 | 2 | 11 | 4 (1 to 12) | 1% | 30% | 2% | 13 |
| ship, hurried | damp | scattered seas | 2137 | 28876 | 29.0 | 1 | 5 | 13 (4 to 43) | 0% | 10% | 1% | 5 |
| ship, hurried | damp | archipelago | 7326 | 32532 | 54.8 | 1 | 2 | 56 (28 to 89) | 0% | 0% | 0% | 1 |
| ship, hurried | clear, standing out | open ocean | 148 | 6393 | 9.6 | 3 | 11 | 3 (1 to 10) | 3% | 29% | 2% | 12 |
| ship, hurried | clear, standing out | scattered seas | 1852 | 26196 | 19.8 | 2 | 6 | 7 (2 to 19) | 1% | 11% | 1% | 6 |
| ship, hurried | clear, standing out | archipelago | 7326 | 32845 | 35.6 | 1 | 3 | 22 (12 to 35) | 0% | 0% | 0% | 2 |
| raft, at the helm | clear | open ocean | 315 | 150476 | 1.0 | 20 | 110 | 4 (1 to 11) | 2% | 90% | 84% | 152 |
| raft, at the helm | clear | scattered seas | 2141 | 303941 | 2.9 | 8 | 40 | 13 (4 to 43) | 0% | 84% | 64% | 55 |
| raft, at the helm | clear | archipelago | 7326 | 306943 | 6.3 | 5 | 16 | 56 (28 to 90) | 0% | 45% | 17% | 15 |
| raft, at the helm | damp | open ocean | 288 | 135451 | 1.0 | 18 | 102 | 4 (1 to 12) | 1% | 88% | 81% | 144 |
| raft, at the helm | damp | scattered seas | 2137 | 299071 | 2.9 | 8 | 40 | 13 (4 to 43) | 0% | 84% | 64% | 55 |
| raft, at the helm | damp | archipelago | 7326 | 306749 | 6.4 | 5 | 16 | 56 (28 to 89) | 0% | 44% | 17% | 15 |
| raft, at the helm | clear, standing out | open ocean | 148 | 67888 | 0.9 | 25 | 99 | 3 (1 to 10) | 2% | 86% | 79% | 131 |
| raft, at the helm | clear, standing out | scattered seas | 1852 | 270890 | 2.0 | 13 | 54 | 7 (2 to 19) | 0% | 92% | 74% | 63 |
| raft, at the helm | clear, standing out | archipelago | 7326 | 309983 | 4.1 | 6 | 21 | 22 (12 to 35) | 0% | 57% | 25% | 18 |
| ship, at the helm | clear | open ocean | 315 | 93158 | 1.6 | 13 | 69 | 4 (1 to 11) | 2% | 86% | 75% | 94 |
| ship, at the helm | clear | scattered seas | 2141 | 188216 | 4.7 | 5 | 26 | 13 (4 to 43) | 0% | 71% | 48% | 34 |
| ship, at the helm | clear | archipelago | 7326 | 191075 | 10.1 | 3 | 10 | 56 (28 to 90) | 0% | 25% | 7% | 9 |
| ship, at the helm | damp | open ocean | 288 | 83889 | 1.7 | 11 | 64 | 4 (1 to 12) | 1% | 84% | 73% | 89 |
| ship, at the helm | damp | scattered seas | 2137 | 185212 | 4.7 | 5 | 25 | 13 (4 to 43) | 0% | 71% | 49% | 34 |
| ship, at the helm | damp | archipelago | 7326 | 190955 | 10.2 | 3 | 10 | 56 (28 to 89) | 0% | 25% | 7% | 9 |
| ship, at the helm | clear, standing out | open ocean | 148 | 41975 | 1.5 | 16 | 62 | 3 (1 to 10) | 2% | 82% | 68% | 81 |
| ship, at the helm | clear, standing out | scattered seas | 1852 | 167692 | 3.2 | 8 | 34 | 7 (2 to 19) | 0% | 81% | 56% | 39 |
| ship, at the helm | clear, standing out | archipelago | 7326 | 192974 | 6.6 | 4 | 14 | 22 (12 to 35) | 0% | 35% | 10% | 11 |

## Seed by seed: the raft hurried, random headings, clear air

| seed | seascape | lines | minutes sailed | new islands an hour | minutes between, median | longest tenth from | in sight, median (tenth to ninth tenth) | none in sight | in blanks of 15+ min | in blanks of 30+ min | longest blank on a line, median |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | open ocean | 163 | 11961 | 4.1 | 5 | 27 | 3 (1 to 10) | 9% | 71% | 50% | 37 |
| 1 | scattered seas | 112 | 7171 | 21.1 | 2 | 7 | 20 (5 to 55) | 0% | 29% | 13% | 13 |
| 1 | archipelago | 25 | 1801 | 34.5 | 1 | 5 | 53 (29 to 68) | 0% | 6% | 2% | 9 |
| 2 | open ocean | 168 | 12373 | 3.9 | 5 | 29 | 3 (1 to 10) | 4% | 72% | 47% | 35 |
| 2 | scattered seas | 100 | 7106 | 16.3 | 2 | 9 | 15 (5 to 38) | 1% | 36% | 16% | 17 |
| 2 | archipelago | 32 | 1399 | 37.1 | 1 | 4 | 64 (29 to 87) | 0% | 14% | 0% | 10 |
| 3 | open ocean | 156 | 11846 | 3.1 | 8 | 30 | 3 (1 to 7) | 3% | 74% | 47% | 35 |
| 3 | scattered seas | 114 | 8174 | 14.5 | 2 | 11 | 8 (3 to 38) | 0% | 47% | 24% | 25 |
| 3 | archipelago | 30 | 1573 | 49.4 | 1 | 3 | 63 (34 to 103) | 0% | 2% | 0% | 6 |

## From each island: other islands in sight

| seed | seascape | islands | from the summit, clear: none | median | from the summit, damp: none | median | from the summit, clear, standing out: none | median | from the landing's deck, clear: none | median | from the landing's deck, damp: none | median | from the landing's deck, clear, standing out: none | median |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | open ocean | 16 | 0 (0%) | 8 | 0 (0%) | 7 | 3 (19%) | 3 | 2 (13%) | 3 | 2 (13%) | 3 | 7 (44%) | 1 |
| 1 | scattered seas | 130 | 0 (0%) | 57 | 0 (0%) | 48 | 3 (2%) | 13 | 0 (0%) | 20 | 0 (0%) | 20 | 8 (6%) | 7 |
| 1 | archipelago | 401 | 0 (0%) | 107 | 0 (0%) | 103 | 0 (0%) | 32 | 0 (0%) | 50 | 0 (0%) | 50 | 0 (0%) | 21 |
| 2 | open ocean | 24 | 0 (0%) | 8 | 0 (0%) | 5 | 7 (29%) | 1 | 3 (13%) | 2 | 3 (13%) | 2 | 10 (42%) | 1 |
| 2 | scattered seas | 119 | 0 (0%) | 47 | 0 (0%) | 37 | 2 (2%) | 12 | 0 (0%) | 14 | 0 (0%) | 14 | 4 (3%) | 7 |
| 2 | archipelago | 407 | 0 (0%) | 123 | 0 (0%) | 115 | 0 (0%) | 38 | 0 (0%) | 62 | 0 (0%) | 60 | 0 (0%) | 26 |
| 3 | open ocean | 21 | 0 (0%) | 8 | 0 (0%) | 7 | 5 (24%) | 1 | 4 (19%) | 2 | 4 (19%) | 2 | 10 (48%) | 1 |
| 3 | scattered seas | 108 | 0 (0%) | 35 | 0 (0%) | 29 | 0 (0%) | 6 | 1 (1%) | 9 | 1 (1%) | 9 | 8 (7%) | 3 |
| 3 | archipelago | 413 | 0 (0%) | 143 | 0 (0%) | 140 | 0 (0%) | 36 | 0 (0%) | 68 | 0 (0%) | 67 | 0 (0%) | 25 |
| all three | open ocean | 61 | 0 (0%) | 8 | 0 (0%) | 7 | 15 (25%) | 2 | 9 (15%) | 2 | 9 (15%) | 2 | 27 (44%) | 1 |
| all three | scattered seas | 357 | 0 (0%) | 46 | 0 (0%) | 39 | 5 (1%) | 10 | 1 (0%) | 16 | 1 (0%) | 16 | 20 (6%) | 6 |
| all three | archipelago | 1221 | 0 (0%) | 124 | 0 (0%) | 117 | 0 (0%) | 35 | 0 (0%) | 58 | 0 (0%) | 58 | 0 (0%) | 23 |

## The islands whose summit or landing shows no other island

By scale, the three seeds together:

| scale | islands | summit shows none, clear | summit shows none, damp | summit shows none, clear, standing out | landing shows none, clear | landing shows none, damp | landing shows none, clear, standing out |
|---|---|---|---|---|---|---|---|
| Islet | 500 | 0 | 0 | 6 | 2 | 2 | 10 |
| Small | 554 | 0 | 0 | 7 | 2 | 2 | 15 |
| Medium | 390 | 0 | 0 | 5 | 2 | 2 | 9 |
| Large | 170 | 0 | 0 | 1 | 2 | 2 | 8 |
| Huge | 25 | 0 | 0 | 1 | 2 | 2 | 5 |

Each island whose summit shows none in some air, or whose landing shows none in clear air, and its nearest island (edge to edge), with the rule that hides that one:

| seed | seascape | island | summit eye m | summit sees, clear / damp / standing out | landing sees, clear | nearest island | its edge km off | its top m | from the summit in damp air | from the landing in clear air |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | open ocean | Mushroom wood, Islet Caldera | 40 | 7 / 7 / 0 | 1 | Singing bamboo, Medium | 16.6 | 61 | seen | seen |
| 1 | open ocean | Thorn scrub, Medium Dome | 43 | 3 / 2 / 0 | 0 | Ash garden, Large | 18.4 | 58 | seen | the curve |
| 1 | open ocean | Palm isle, Small Crescent | 38 | 3 / 2 / 0 | 0 | Green downs, Small | 14.7 | 29 | seen | the curve |
| 1 | scattered seas | Salt pans, Small Caldera | 23 | 7 / 4 / 0 | 1 | Salt pans, Small | 7.8 | 21 | seen | seen |
| 1 | scattered seas | Singing bamboo, Medium Dome | 52 | 24 / 20 / 0 | 2 | Green downs, Small | 13.5 | 34 | seen | seen |
| 1 | scattered seas | Ice-bound skerry, Medium Shelf | 30 | 8 / 8 / 0 | 1 | Whalefall, Small | 16.4 | 28 | seen | the curve |
| 2 | open ocean | Bird mountain, Huge Dome | 158 | 6 / 1 / 1 | 0 | Bird mountain, Large | 25.5 | 123 | seen | the curve |
| 2 | open ocean | Smoking cone, Small Dome | 151 | 8 / 1 / 0 | 1 | Lodestone red, Islet | 12.9 | 32 | seen | seen |
| 2 | open ocean | Palm isle, Small Twins | 33 | 3 / 2 / 0 | 0 | Mangrove maze, Medium | 19.8 | 23 | seen | the curve |
| 2 | open ocean | Green downs, Small Rolling | 39 | 6 / 5 / 0 | 2 | Green downs, Islet | 13.4 | 30 | seen | seen |
| 2 | open ocean | Green downs, Islet Rolling | 31 | 4 / 4 / 0 | 1 | Green downs, Small | 13.4 | 37 | seen | seen |
| 2 | open ocean | Pine fells, Small Twins | 83 | 5 / 5 / 0 | 1 | Whalefall, Small | 7.4 | 25 | seen | seen |
| 2 | open ocean | Ice-bound skerry, Islet Shelf | 30 | 1 / 1 / 0 | 1 | Pine fells, Small | 21.1 | 81 | seen | seen |
| 2 | open ocean | Ice-bound skerry, Islet Dome | 35 | 2 / 2 / 0 | 0 | Wind moor, Small | 18.2 | 57 | seen | the curve |
| 2 | scattered seas | Glass dunes, Medium Dome | 27 | 9 / 7 / 0 | 4 | Glass dunes, Medium | 10.1 | 33 | seen | seen |
| 2 | scattered seas | Geode isle, Small Caldera | 45 | 8 / 8 / 0 | 2 | Ash garden, Islet | 13.7 | 31 | seen | seen |
| 3 | open ocean | Palm isle, Large Ridge | 59 | 5 / 3 / 0 | 0 | Risen reef, Small | 21.7 | 27 | seen | the curve |
| 3 | open ocean | Salt pans, Medium Crescent | 23 | 2 / 2 / 0 | 0 | Singing bamboo, Large | 18.6 | 54 | seen | the curve |
| 3 | open ocean | Smoking cone, Islet Caldera | 52 | 10 / 9 / 0 | 1 | Green downs, Small | 14.0 | 35 | seen | seen |
| 3 | open ocean | Whalefall, Huge Dome | 49 | 2 / 1 / 0 | 0 | Wind moor, Small | 23.4 | 44 | seen | the curve |
| 3 | open ocean | Whalefall, Islet Crescent | 30 | 5 / 4 / 0 | 0 | Ice-bound skerry, Small | 18.7 | 39 | seen | the curve |
| 3 | scattered seas | Singing bamboo, Large Dome | 55 | 9 / 9 / 1 | 0 | Mangrove maze, Small | 11.3 | 19 | seen | the curve |

