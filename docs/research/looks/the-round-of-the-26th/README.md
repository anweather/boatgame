# The full round of 2026-12-26 on the Mac (e416472db)

Not green. Nothing of it is on develop.

| Check | Result |
|---|---|
| Build, Editor's tests, body, hands, arms, fly, places, foam | pass |
| Hands with two players, before twice, everything new twice | pass |
| Scripted run | the same number, 0db0cef24e6d |
| Golden views | 15 as approved, 9 moved (`golden-sheet.jpg`: approved left, taken right). The causes in the sheet are read from the pictures, not bisected |
| Horizon | black, flat, near, block pass. Haze: `hz-2000-wind4` newly red, 1.1667 against 0.5, the same in two takes |
| Dock, the guard (game of before) | red: the second joiner's pennant 13.9 degrees, limit 10 |
| Dock, everything new, three runs | 1 froze and parted, 2 passed, 3 parted |

**The haze view** (`hz-2000-wind4-develop-then-now.jpg`: the last round's build above, this one's below): no band of haze to the eye. The far
whitecaps are thinner and greyer. That this moved the number is a reading, not proved.

**The freeze.** A joiner at the village dock stands still while the driver prepares what it draws for the first time. With the driver's
kept store put aside it came in every run with everything new (3 of 3); with the store kept, in none (3 of 3: runs 2, 3 and the one after a fresh one).
Run 1 was the new build's first at the dock: single stops of 6.6 and 4.7 s for one joiner, 6.6, 6.8 and 3.3 s for the other. The host never stopped over 0.6 s.

Develop's game (8d8d47c8c) does the same. It writes no STOP lines, so this is read off the players' half-second rows, the clock's jumps in seconds,
always with a fresh store:

| | first joiner | second joiner |
|---|---|---|
| develop, everything new, 1 | 3.5, 9.5, 3 | 4, 1.5, 8, 2.5, 1.5, 3 |
| develop, everything new, 2 | 3.5, 8.5, 2.5 | 4, 10, 2.5, 3.5 |
| the round, everything new, 1 | 4, 8.5, 2.5 | 4, 9.5, 2.5, 4, 1.5 |
| the round, everything new, 2 | 4.5, 9, 2.5 | 4, 9.5, 3, 3.5 |
| the round, everything new, 3 | 4, 8, 2.5 | 4, 10.5, 2.5, 3.5 |
| develop, the game of before | 3 | 2 |
| the round, the game of before, 3 runs | 3 each | 3.5 each |

Three copies of the game ran at once on one Mac; one player alone was not measured.

**The parting.** The log raft 2 to 4 m apart between two screens (limit 2): in both games, and on develop too (2 of its 3 fresh runs).

**Frame rates** (one take each, 1920x1080, everything new; the last round in brackets): fair sea 32.7 (31.0), sunset 38.5 (36.0), beach walk 32.5 (31.0),
beach down 24.3 (24.4), dusk 36.6 (34.5). **The start:** one can move 13.5 to 13.9 s after the click; the last round's figures were lower (about 11 to 12 s). Cause not looked for.
