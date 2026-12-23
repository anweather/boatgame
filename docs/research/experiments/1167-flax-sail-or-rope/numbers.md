# #1167: the numbers

## P12 played out by search

The most coins each craft can earn with the whole strip known (every lane, cut-through and job tried), and how. Read on the page's own rules: a raft keeps its goods dry at sea 4 but not at 5; the catamaran's beams and its shipping both count the south lane's sea 2 lower; past turn 10 the wind is 2.

### A crew of 2

| strip | raft, own sail | raft, woven sail (12 flax) | catamaran, cord | catamaran, flax rope (6 flax) | best |
|---|---|---|---|---|---|
| A | 4 (t6, 4 goods) | 8 (t4, 4 goods) | 4 (t6, 4 goods) | 4 (t6, 4 goods) | raft, woven sail (12 flax) |
| B | 4 (t5, 2 goods) | 4 (t7, 4 goods) | 0 (t-1, 0 goods) | 8 (t5, 4 goods) | catamaran, flax rope (6 flax) |
| C | 4 (t7, 4 goods) | 8 (t5, 4 goods) | 4 (t7, 4 goods) | 4 (t7, 4 goods) | raft, woven sail (12 flax) |

### A crew of 3

| strip | raft, own sail | raft, woven sail (12 flax) | catamaran, cord | catamaran, flax rope (6 flax) | best |
|---|---|---|---|---|---|
| A | 4 (t6, 4 goods) | 8 (t4, 4 goods) | 4 (t6, 4 goods) | 4 (t6, 4 goods) | raft, woven sail (12 flax) |
| B | 4 (t5, 2 goods) | 4 (t7, 4 goods) | 0 (t-1, 0 goods) | 8 (t5, 4 goods) | catamaran, flax rope (6 flax) |
| C | 4 (t7, 4 goods) | 8 (t5, 4 goods) | 4 (t7, 4 goods) | 4 (t7, 4 goods) | raft, woven sail (12 flax) |

### A crew of 4

| strip | raft, own sail | raft, woven sail (12 flax) | catamaran, cord | catamaran, flax rope (6 flax) | best |
|---|---|---|---|---|---|
| A | 4 (t6, 4 goods) | 8 (t4, 4 goods) | 4 (t6, 4 goods) | 4 (t6, 4 goods) | raft, woven sail (12 flax) |
| B | 4 (t5, 2 goods) | 4 (t7, 4 goods) | 0 (t-1, 0 goods) | 8 (t5, 4 goods) | catamaran, flax rope (6 flax) |
| C | 4 (t7, 4 goods) | 8 (t5, 4 goods) | 4 (t7, 4 goods) | 4 (t7, 4 goods) | raft, woven sail (12 flax) |

How the best play goes on B and C (a crew of 3):

- B, raft, own sail: `t1 N; t2 N; t3 N; t4 N; t5 N LANDS 2;`
- B, raft, woven sail (12 flax): `t1 N; t2 N; t3 S cut reefed; t4 S reefed; t5 S reefed; t6 S reefed; t7 S LANDS 4;`
- B, catamaran, cord: `t1 N; t2 N; t3 lost;`
- B, catamaran, flax rope (6 flax): `t1 N; t2 N; t3 N; t4 N; t5 N LANDS 4;`
- C, raft, own sail: `t1 N; t2 N; t3 N; t4 N; t5 N; t6 N; t7 N LANDS 4;`
- C, raft, woven sail (12 flax): `t1 N; t2 N; t3 N; t4 N; t5 N LANDS 4;`
- C, catamaran, cord: `t1 N; t2 N; t3 N; t4 N; t5 N; t6 N; t7 N LANDS 4;`
- C, catamaran, flax rope (6 flax): `t1 N; t2 N; t3 N; t4 N; t5 N; t6 N; t7 N LANDS 4;`

### When the blow comes and how long it lasts (a crew of 3)

Wind 2, then wind 5 from the turn shown for the turns shown, then 3, then 2 (the lore: "a blow in 1 to 4 turns that lasts several"). Each cell: the sail's coins against the rope's, and which wins.

| blow from turn | lasts 1 | lasts 2 | lasts 3 | lasts 4 | lasts 6 |
|---|---|---|---|---|---|
| 2 | 6 / 4: sail | 4 / 8: rope | 2 / 8: rope | 0 / 8: rope | 0 / 8: rope |
| 3 | 6 / 4: sail | 4 / 8: rope | 4 / 8: rope | 4 / 8: rope | 4 / 8: rope |
| 4 | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail |
| 5 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |
| 6 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |
| 7 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |

Of these 30 blows: 8 rope, 22 sail.

The same at wind 4 (a lesser blow):

| blow from turn | lasts 1 | lasts 2 | lasts 3 | lasts 4 | lasts 6 |
|---|---|---|---|---|---|
| 2 | 8 / 4: sail | 8 / 8: even | 8 / 8: even | 8 / 8: even | 8 / 8: even |
| 3 | 8 / 4: sail | 8 / 8: even | 8 / 8: even | 8 / 8: even | 8 / 8: even |
| 4 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |
| 5 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |
| 6 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |
| 7 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |

## Two hulls lashed side by side, held in a sea (the core)

Four beams as the game lashes them, their strength `LashPlan.Strength(800, ...)`: two dugouts 800 N m, two log rafts 5887 N m. Held 180 s at each heading to the swell, sail down, one bailing, from 2 starts 60 s apart. Each cell: the most strain on a beam as a share of its strength (1 snaps it), the most of the 2 starts; the greatest at any heading last.

| pair | wind level | abeam | on the quarter | astern | most | over |
|---|---|---|---|---|---|---|
| two dugout canoes | 3 | 0.18 | 0.17 | 0.17 | 0.18 |  |
| two dugout canoes | 4 | 0.28 | 0.28 | 0.17 | 0.28 | 1 of 6 |
| two dugout canoes | 5 | 0.23 | 0.16 | 0.22 | 0.23 | 4 of 6 |
| two dugout canoes | 6 | 0.49 | 0.19 | 0.44 | 0.49 | 5 of 6 |
| two log rafts | 3 | 0.11 | 0.16 | 0.25 | 0.25 |  |
| two log rafts | 4 | 0.08 | 0.18 | 0.24 | 0.24 |  |
| two log rafts | 5 | 0.07 | 0.17 | 0.31 | 0.31 |  |
| two log rafts | 6 | 0.12 | 0.22 | 0.29 | 0.29 |  |

## The raft running before the wind, her own sail and the woven one (the core)

Her heading held downwind, sail full, 60 s to settle, then 120 s measured, from 2 starts. The mast holds 6665 N m under her own sail and 34506 N m under the woven one (1.5 times her sail's area).

| wind level | own sail (knots) | woven sail (knots) | woven over own | mast broken (own / woven, of 2) | over (own / woven) |
|---|---|---|---|---|---|
| 1 | 3.67 | 4.08 | +11% | 0 / 0 | 0 / 0 |
| 2 | 7.57 | 7.96 | +5% | 0 / 0 | 0 / 0 |
| 3 | 10.67 | 11.77 | +10% | 0 / 0 | 1 / 1 |
| 4 | 10.30 | 14.99 | +45% | 1 / 0 | 1 / 2 |
| 5 | 7.44 | 0.20 | -97% | 2 / 0 | 0 / 2 |
| 6 | 7.69 | 3.86 | -50% | 2 / 0 | 0 / 2 |

