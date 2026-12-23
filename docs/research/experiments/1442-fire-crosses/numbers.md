# The numbers of #1442

Made by `dotnet run -c Release --project core/Experiments/E1442 -- docs/research/experiments/1442-fire-crosses`.

### The four cases

| numbers | 1. raft to windward: her side smokes, catches (smoke) | 2. raft to leeward | 3. huts 2 m apart: smokes, catches (smoke) | 4. rained on till soaked (12.5 min) | rained on 3 min (damp) |
|---|---|---|---|---|---|
| the issue's, share 0.018 | 1.3 min, 158 s (80 s) | never, never | 36 s, 41 s (4 s) | never, never | 36 s, 46 s (10 s) |
| the issue's, share 0.02 | 1.3 min, 109 s (34 s) | never, never | 36 s, 40 s (4 s) | never, never | 36 s, 46 s (10 s) |
| with the limit | 57 s, 111 s (54 s) | 1.7 min, never | 41 s, never | never, never | 41 s, never |

### The issue's numbers: reach 1.5 m, share 0.02, downwind 3, upwind 0.3

Catches after the first flame's lantern or torch (the smoke before it).

| layout, wind level | 0 m | 0.25 m | 0.5 m | 0.75 m | 1 m | 1.25 m | 1.5 m | 2 m | 3 m |
|---|---|---|---|---|---|---|---|---|---|
| raft to windward, wind 1 | 124 s (55 s) | 158 s (80 s) | smokes, never | smokes, never | never | never | never | never | never |
| raft to windward, wind 2 | 83 s (26 s) | 92 s (24 s) | 109 s (34 s) | smokes, never | smokes, never | smokes, never | never | never | never |
| raft to windward, wind 3 | 79 s (25 s) | 87 s (21 s) | 101 s (28 s) | smokes, never | smokes, never | smokes, never | never | never | never |
| raft to windward, wind 4 | 79 s (25 s) | 87 s (21 s) | 101 s (28 s) | smokes, never | smokes, never | smokes, never | never | never | never |
| raft to windward, wind 5 | 79 s (25 s) | 87 s (21 s) | 101 s (28 s) | smokes, never | smokes, never | smokes, never | never | never | never |
| raft to leeward, wind 1 | smokes, never | never | never | never | never | never | never | never | never |
| raft to leeward, wind 2 | smokes, never | smokes, never | never | never | never | never | never | never | never |
| raft to leeward, wind 3 | smokes, never | smokes, never | never | never | never | never | never | never | never |
| raft to leeward, wind 4 | smokes, never | smokes, never | never | never | never | never | never | never | never |
| raft to leeward, wind 5 | smokes, never | smokes, never | never | never | never | never | never | never | never |
| leeward hut, wind 1 | 33 s (1 s) | 33 s (1 s) | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 35 s (1 s) | 36 s (2 s) | 43 s (6 s) | never |
| leeward hut, wind 2 | 33 s (1 s) | 33 s (1 s) | 33 s (1 s) | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 40 s (4 s) | never |
| leeward hut, wind 3 | 33 s (1 s) | 33 s (1 s) | 33 s (1 s) | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 40 s (4 s) | never |
| leeward hut, wind 4 | 33 s (1 s) | 33 s (1 s) | 33 s (1 s) | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 40 s (4 s) | never |
| leeward hut, wind 5 | 33 s (1 s) | 33 s (1 s) | 33 s (1 s) | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 40 s (4 s) | never |
| windward hut, wind 1 | 34 s (2 s) | 34 s (2 s) | 35 s (1 s) | 35 s (2 s) | 36 s (2 s) | 37 s (2 s) | 39 s (4 s) | smokes, never | never |
| windward hut, wind 2 | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (2 s) | 37 s (2 s) | 40 s (4 s) | 43 s (7 s) | smokes, never | never |
| windward hut, wind 3 | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 37 s (2 s) | 40 s (4 s) | 45 s (8 s) | never | never |
| windward hut, wind 4 | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 37 s (2 s) | 40 s (4 s) | 45 s (8 s) | never | never |
| windward hut, wind 5 | 34 s (1 s) | 34 s (1 s) | 35 s (1 s) | 36 s (1 s) | 37 s (2 s) | 40 s (4 s) | 45 s (8 s) | never | never |

### With the limit: reach 1.5 m, share 0.05, downwind 3, upwind 0.3, at most 0.035 of its catch heat a second

Catches after the first flame's lantern or torch (the smoke before it).

| layout, wind level | 0 m | 0.25 m | 0.5 m | 0.75 m | 1 m | 1.25 m | 1.5 m | 2 m | 3 m |
|---|---|---|---|---|---|---|---|---|---|
| raft to windward, wind 1 | 96 s (55 s) | 108 s (54 s) | 119 s (53 s) | 127 s (54 s) | smokes, never | smokes, never | smokes, never | never | never |
| raft to windward, wind 2 | 86 s (57 s) | 98 s (55 s) | 111 s (54 s) | 124 s (55 s) | 133 s (58 s) | smokes, never | smokes, never | never | never |
| raft to windward, wind 3 | 86 s (57 s) | 98 s (55 s) | 111 s (54 s) | 120 s (52 s) | 130 s (54 s) | smokes, never | smokes, never | never | never |
| raft to windward, wind 4 | 86 s (57 s) | 98 s (55 s) | 111 s (54 s) | 120 s (52 s) | 130 s (54 s) | smokes, never | smokes, never | never | never |
| raft to windward, wind 5 | 86 s (57 s) | 98 s (55 s) | 111 s (54 s) | 120 s (52 s) | 130 s (54 s) | smokes, never | smokes, never | never | never |
| raft to leeward, wind 1 | 124 s (52 s) | 159 s (79 s) | smokes, never | smokes, never | smokes, never | never | never | never | never |
| raft to leeward, wind 2 | 135 s (60 s) | smokes, never | smokes, never | smokes, never | never | never | never | never | never |
| raft to leeward, wind 3 | 136 s (61 s) | smokes, never | smokes, never | smokes, never | never | never | never | never | never |
| raft to leeward, wind 4 | 136 s (61 s) | smokes, never | smokes, never | smokes, never | never | never | never | never | never |
| raft to leeward, wind 5 | 136 s (61 s) | smokes, never | smokes, never | smokes, never | never | never | never | never | never |
| leeward hut, wind 1 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| leeward hut, wind 2 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| leeward hut, wind 3 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| leeward hut, wind 4 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| leeward hut, wind 5 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| windward hut, wind 1 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| windward hut, wind 2 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| windward hut, wind 3 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| windward hut, wind 4 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |
| windward hut, wind 5 | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | smokes, never | never |

### Poled off, the issue's numbers

The raft 0.5 m to windward, moved 10 m off this long after her side first smokes; does her side catch?

| wind level | 5 s | 10 s | 15 s | 20 s | 25 s | 30 s | 40 s | 50 s |
|---|---|---|---|---|---|---|---|---|
| 1 | saved | saved | saved | saved | saved | saved | saved | saved |
| 2 | saved | saved | saved | saved | saved | saved | catches | catches |
| 3 | saved | saved | saved | saved | saved | catches | catches | catches |
| 4 | saved | saved | saved | saved | saved | catches | catches | catches |
| 5 | saved | saved | saved | saved | saved | catches | catches | catches |

### Poled off, with the limit

The raft 0.5 m to windward, moved 10 m off this long after her side first smokes; does her side catch?

| wind level | 5 s | 10 s | 15 s | 20 s | 25 s | 30 s | 40 s | 50 s |
|---|---|---|---|---|---|---|---|---|
| 1 | saved | saved | saved | saved | saved | saved | saved | saved |
| 2 | saved | saved | saved | saved | saved | saved | saved | saved |
| 3 | saved | saved | saved | saved | saved | saved | saved | saved |
| 4 | saved | saved | saved | saved | saved | saved | saved | saved |
| 5 | saved | saved | saved | saved | saved | saved | saved | saved |

### A raft already burning when it comes alongside, the issue's numbers, a fresh wind

| burning for, before it touches (0.5 m) | her side smokes after | catches after | the smoke before it |
|---|---|---|---|
| 0 s | 1.3 min | 1.8 min | 34 s |
| 30 s | 46 s | 1.3 min | 34 s |
| 60 s | 16 s | 49 s | 34 s |
| 90 s | 6 s | 33 s | 27 s |
| 120 s | 6 s | 34 s | 28 s |
| 180 s | 6 s | 34 s | 28 s |
| 240 s | 6 s | 34 s | 28 s |
| 300 s | 6 s | 34 s | 28 s |

### A raft already burning when it comes alongside, with the limit, a fresh wind

| burning for, before it touches (0.5 m) | her side smokes after | catches after | the smoke before it |
|---|---|---|---|
| 0 s | 57 s | 1.8 min | 54 s |
| 30 s | 27 s | 1.3 min | 54 s |
| 60 s | 9 s | 60 s | 51 s |
| 90 s | 8 s | 59 s | 51 s |
| 120 s | 8 s | 59 s | 51 s |
| 180 s | 8 s | 59 s | 51 s |
| 240 s | 8 s | 59 s | 51 s |
| 300 s | 8 s | 59 s | 51 s |

### The starting village, as play has it

| | nearest neighbour | patch to patch |
|---|---|---|
| the weaver's hut | the walk-in hut | 5.8 m |
| the net-mender's hut | the weaver's hut | 11.0 m |
| the walk-in hut | the weaver's hut | 5.8 m |
| the old folk's hut | the walk-in hut | 6.9 m |
| the reef fishers' hut | the walk-in hut | 11.0 m |
| the smokehouse | the dock | 6.9 m |
| the dock | the smokehouse | 6.9 m |

Each building lit in turn, the wind from 4 ways: how many others lose their roof, at most (on the mean).

| numbers | wind 1 | wind 3 | wind 5 |
|---|---|---|---|
| the issue's, reach 1.5 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 2 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 3 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 4 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 6 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| the limited one, reach 1.5 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| the limited one, reach 4 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |

### The starting village, its long houses burning too (play gives them no patches)

| | nearest neighbour | patch to patch |
|---|---|---|
| the weaver's hut | the walk-in hut | 5.8 m |
| the net-mender's hut | the fishers' long house | 1.6 m |
| the walk-in hut | the weaver's hut | 5.8 m |
| the old folk's hut | the walk-in hut | 6.9 m |
| the reef fishers' hut | the walk-in hut | 11.0 m |
| the smokehouse | the dock | 6.9 m |
| the fishers' long house | the net-mender's hut | 1.6 m |
| the young fishers' house | the net-mender's hut | 6.7 m |
| the boatwright's house | the smokehouse | 7.2 m |
| the dock | the smokehouse | 6.9 m |

Each building lit in turn, the wind from 4 ways: how many others lose their roof, at most (on the mean).

| numbers | wind 1 | wind 3 | wind 5 |
|---|---|---|---|
| the issue's, reach 1.5 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 2 m | 1 (0.0) | 1 (0.1) | 1 (0.1) |
| reach 3 m | 1 (0.2) | 1 (0.2) | 1 (0.2) |
| reach 4 m | 1 (0.2) | 1 (0.2) | 1 (0.2) |
| reach 6 m | 1 (0.2) | 1 (0.2) | 1 (0.2) |
| the limited one, reach 1.5 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| the limited one, reach 4 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |

### The old ring of six huts (HutPlan, before the village was laid again)

| | nearest neighbour | patch to patch |
|---|---|---|
| hut 0 | hut 1 | 3.2 m |
| hut 1 | hut 0 | 3.2 m |
| hut 2 | hut 3 | 3.1 m |
| hut 3 | hut 4 | 2.8 m |
| hut 4 | hut 3 | 2.8 m |
| hut 5 | hut 4 | 2.9 m |

Each building lit in turn, the wind from 4 ways: how many others lose their roof, at most (on the mean).

| numbers | wind 1 | wind 3 | wind 5 |
|---|---|---|---|
| the issue's, reach 1.5 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 2 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 3 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |
| reach 4 m | 5 (3.6) | 5 (2.0) | 5 (2.0) |
| the limited one, reach 4 m | 0 (0.0) | 0 (0.0) | 0 (0.0) |

### What the step costs

The ship, a raft either side of her, the dock along her bow and six huts 2 m apart in reach of the dock; the processor's time for one patch step (four a second), on the mean.

| burning | patches burning | pairs in reach | the crossing | all the things' own fire step, as today |
|---|---|---|---|---|
| nothing | 0 | 0 | 0.00 ms | 0.20 ms |
| one raft | 263 | 5710 | 0.75 ms | 0.20 ms |
| a tenth of everything | 2806 | 2810 | 0.88 ms | 0.50 ms |
| half of everything | 14029 | 9516 | 3.30 ms | 0.40 ms |

### The share looked for, reach 1.5 m, downwind 3.0, upwind 0.3, a fresh wind (8 m/s)

| share | 1. raft to windward: lit, her side smokes, catches, warning, a square metre alight, where | 2. raft to leeward catches | 3. huts 2 m apart: lit, smokes, catches, warning, a square metre alight, where | 4. rained on 12 min catches |
|---|---|---|---|---|
| 0.0025 | 1 s, never, never, -, never,  | never | 13 s, 50 s, never, -, never,  | never  |
| 0.005 | 1 s, never, never, -, never,  | never | 13 s, 40 s, never, -, never,  | never  |
| 0.0075 | 1 s, never, never, -, never,  | never | 13 s, 38 s, 50 s, 12 s, 51 s, the hut's thatch | never  |
| 0.01 | 1 s, 1.9 min, never, -, never,  | never | 13 s, 38 s, 47 s, 9 s, 48 s, the hut's thatch | never  |
| 0.015 | 1 s, 1.6 min, never, -, never,  | never | 13 s, 37 s, 43 s, 6 s, 44 s, the hut's thatch | never  |
| 0.02 | 1 s, 1.3 min, 1.8 min, 34 s, 1.9 min, the ship, port side | never | 13 s, 36 s, 40 s, 4 s, 41 s, the hut's thatch | never  |
| 0.03 | 1 s, 1.1 min, 1.5 min, 21 s, 1.5 min, the ship, port side | never | 13 s, 36 s, 38 s, 3 s, 39 s, the hut's thatch | never  |
| 0.05 | 1 s, 57 s, 1.2 min, 18 s, 1.3 min, the ship, port side | never | 13 s, 35 s, 37 s, 2 s, 38 s, the hut's thatch | never  |
| 0.1 | 1 s, 53 s, 1.1 min, 15 s, 1.2 min, the ship, port side | 1.8 min | 13 s, 35 s, 36 s, 1 s, 37 s, the hut's thatch | never  |
| 0.2 | 1 s, 48 s, 1.0 min, 12 s, 1.0 min, the ship, port side | 1.4 min | 13 s, 35 s, 35 s, 1 s, 36 s, the hut's thatch | never  |
| 0.4 | 1 s, 39 s, 52 s, 12 s, 54 s, the ship, port side | 1.2 min | 13 s, 34 s, 35 s, 1 s, 36 s, the hut's thatch | never  |

### Reach and share, as the issue describes it

Each cell: the ship's side catches after, with this much smoke first; the leeward hut catches after, with this much smoke first.

| reach \ share | 0.002 | 0.004 | 0.008 | 0.012 | 0.016 | 0.018 | 0.02 | 0.025 |
|---|---|---|---|---|---|---|---|---|
| 1 | never; never | never; never | never; never | never; never | never; never | never; never | never; never | never; never |
| 1.25 | never; never | never; never | never; never | never; never | never; never | never; never | never; never | 119 s (44 s); never |
| 1.5 | never; never | never; never | never; 47 s (10 s) | never; 45 s (8 s) | never; 42 s (6 s) | 158 s (80 s); 41 s (4 s) | 109 s (34 s); 40 s (4 s) | 92 s (24 s); 39 s (3 s) |
| 2 | never; never | never; 43 s (6 s) | never; 38 s (2 s) | never; 37 s (2 s) | 101 s (30 s); 36 s (2 s) | 92 s (24 s); 36 s (1 s) | 84 s (18 s); 36 s (2 s) | 74 s (20 s); 36 s (1 s) |
| 3 | never; 40 s (4 s) | never; 36 s (2 s) | never; 35 s (2 s) | 106 s (33 s); 34 s (1 s) | 68 s (24 s); 34 s (1 s) | 64 s (23 s); 34 s (1 s) | 54 s (26 s); 34 s (1 s) | 45 s (23 s); 33 s (1 s) |

### A limit on what one patch takes a second

Each cell: the ship's side catches after, with this much smoke first; the leeward hut catches after, with this much smoke first.

| limit \ share | 0.02 | 0.03 | 0.05 | 0.1 | 0.2 |
|---|---|---|---|---|---|
| 0.033 | 130 s (54 s); never | 121 s (52 s); never | 111 s (54 s); never | 105 s (52 s); never | 102 s (54 s); never |
| 0.035 | 130 s (54 s); never | 121 s (52 s); never | 111 s (54 s); never | 105 s (52 s); never | 102 s (54 s); never |
| 0.04 | 112 s (37 s); never | 102 s (34 s); never | 94 s (37 s); never | 87 s (35 s); never | 83 s (35 s); never |
| 0.05 | 109 s (34 s); never | 93 s (25 s); never | 84 s (27 s); never | 78 s (25 s); never | 72 s (24 s); never |
| 0.07 | 109 s (34 s); never | 89 s (21 s); never | 77 s (20 s); never | 71 s (18 s); never | 64 s (15 s); never |
| 0.1 | 109 s (34 s); 46 s (9 s) | 89 s (21 s); 45 s (9 s) | 75 s (18 s); 45 s (9 s) | 68 s (16 s); 45 s (9 s) | 60 s (12 s); 45 s (9 s) |

### The same every time

Three minutes of the raft and the ship, twice, and once with the pairs taken the other way round: 0795485294b14534, 0795485294b14534, 0795485294b14534: the same.
