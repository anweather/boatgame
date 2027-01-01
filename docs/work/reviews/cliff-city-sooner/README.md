# The cliff city stands sooner (722)

Branch `bugfix/cliff-city-sooner`, from `stack/play-full-speed-7-unity` (939a7d9a5). **The city no longer waits for the rock: laid beside the fallen-stone pass as in play, the cliff city's pieces were all in after 28 s and are now after 5 s.** The ground step takes a quarter less, the pass that lays the fallen stones somewhat over a quarter. Every city asked is the same to the bit.

**No Unity was here.** All seconds are of the game's own C# under .NET, on a cloud machine with 4 cores. The game's Mono is two to four times slower. Nobody has timed the real start again.

## What is not right, worst first

1. **The wait on the Mac is not measured.** That the 111 s of laying were a queue is my reading, and it fits: the second look begins in the moment the city does, took all the workers, and ran about as long (104 s on the PC). Without Unity the same queue shows, but shorter: the last pieces were in after 28 s, not 111, and what one sees first from 300 m off was in after 5 s then as now. What the drawing thread adds I could not see.
2. **The island itself is only some 4 s of 22 s sooner.** The ground step stays the longest part, 11 s here. If the Mac's 80 s shrink as they do here, some 60 are left.
3. **The fallen-stone pass is still long:** 48 s by the clock here, 67 before. So near rock stays coarse in the cliff city for most of a minute or more. What is left is mostly rock that is truly asked for: some 3,200 blocks of near skin in the first round, and about 1,400 places walked on four settings of their columns.
4. **The houses' shapes from afar** cost the cliff city 43 to 50 s of work, the chalk city 29 to 32. They come after the city stands and hold nobody up, so I left them. A tenth or more of it is emptying arrays.
5. **The plan of island and city,** 13 s on one thread, is as it was. It is the same for both cities, and a second start reads it from a file.

## Why this city costs more than the chalk city

- **Rock.** The chalk city has next to none. The cliff city's island has broken rock under and beside the whole city.
- **The second look** is the great difference: 215 s of work against 10. Every wall's foot and every street's edge over rock is a doubt it must walk.
- **The city's own sums are no dearer:** 3.3 s against 4.5.

## What is made as a whole, by the piece, and on one thread

| | |
|---|---|
| For the city as a whole | its plan, its sums (streets, plots, paving, steps, fronts, furniture) |
| By the piece, on several workers | the houses' tiles, rock in blocks of 32 steps, the ground row by row, each doubtful place of the second look |
| On one thread | the plan (13 s), most of the city's sums, the castle's and the dam's islands (below), a few passes over the ground's grid |

## What was mended

- **The city's work goes first.** Its sums, pieces and colliders stood in the same queue as the second look and waited for whole rounds of it. They now go before it, as the castle town's do.
- **Every island made the castle's island and the dam's island** (about 4 s on one thread, once a start), only to see that it was neither. Now it asks whether they have been made.
- **A laid stone had nine squares of 32 m made anew.** Now a block of skin is kept while no stone within 4 m of it and no rock in it has changed, and so is what is known to have fallen.
- **A skin one only stands on** was also finished for drawing, and that thrown away. No longer.
- **The kept places near a spot** (ways, doors, trees) were looked for among all within 16 m squares, now 4 m, during the second look only.
- Smaller: two passes over the ground's grid run on several workers; near rock that is let go at once is not worked out first; the walker's sums are leaner.

## The same city?

**Yes, to the last bit, in all nine cities asked:** every great city of worlds 1 and 4 and world 2's cliff city. For each, up to 54 sums over its heights, worn ground, rock at 4, 2 and 1 m (a ninth of the last), fallen stones, plan, planting and the city's sums are the same as before. So there is no picture.

One quickening was not: it moved one corner of one block in world 2's cliff city by 11 cm. The rock's answer hangs a little on what was asked just before. I took it out again.

## Before

Measured by turns with "after", on the same machine, each the middle of three runs, from nothing, no file read. Clock and work of all cores in seconds, memory asked for in MB.

| | Cliff: clock | work | MB | Chalk: clock | work | MB |
|---|--:|--:|--:|--:|--:|--:|
| The plan of island and city | 12.5 | 15.1 | 1,213 | 13.1 | 14.2 | 927 |
| The ground step, with the rock worked out | 14.5 | 39.8 | 1,632 | 8.2 | 18.5 | 1,284 |
| The rock as seen from afar | 3.7 | 14.1 | 338 | 0.5 | 1.7 | 118 |
| Loose rocks | 0.8 | 1.8 | 118 | 1.3 | 2.9 | 187 |
| Planting | 1.7 | 5.0 | 455 | 1.9 | 3.9 | 573 |
| Other plants | 0.9 | 1.8 | 53 | 1.0 | 1.7 | 47 |
| **All steps of raising the island** | 22.1 | 63.2 | 2,853 | 13.3 | 29.2 | 2,261 |
| The city's sums | 3.3 | 8.6 | 842 | 4.5 | 11.2 | 1,070 |
|   of them the houses' tiles | 1.6 |  |  | 1.6 |  |  |
| The houses' shapes, near and from afar | 13.1 | 49.6 | 1,054 | 9.2 | 32.2 | 3,440 |
| **The second look, with the fallen stones** | 67.2 | 214.8 | 22,350 | 4.0 | 10.3 | 1,378 |
| The rock at 2 m | 5.0 | 19.4 | 781 | 0.3 | 1.3 | 56 |

## After

| | Cliff: clock | work | MB | Chalk: clock | work | MB |
|---|--:|--:|--:|--:|--:|--:|
| The plan of island and city | 13.0 | 15.4 | 1,213 | 13.2 | 14.3 | 927 |
| The ground step, with the rock worked out | 10.8 | 32.3 | 1,041 | 4.9 | 13.0 | 695 |
| The rock as seen from afar | 3.8 | 14.6 | 339 | 0.5 | 1.8 | 116 |
| Loose rocks | 0.7 | 1.8 | 118 | 1.2 | 2.7 | 187 |
| Planting | 1.6 | 4.6 | 455 | 1.8 | 3.8 | 573 |
| Other plants | 0.9 | 1.6 | 53 | 0.8 | 1.5 | 47 |
| **All steps of raising the island** | 18.6 | 56.5 | 2,263 | 9.7 | 23.1 | 1,669 |
| The city's sums | 3.3 | 8.6 | 842 | 4.5 | 11.0 | 1,070 |
|   of them the houses' tiles | 1.6 |  |  | 1.6 |  |  |
| The houses' shapes, near and from afar | 11.4 | 42.9 | 1,055 | 8.2 | 28.5 | 3,437 |
| **The second look, with the fallen stones** | 48.1 | 152.2 | 18,250 | 3.4 | 9.4 | 1,156 |
| The rock at 2 m | 4.6 | 17.8 | 781 | 0.3 | 1.2 | 56 |

The first runs, from before anything was changed: [before.txt](before.txt). The machine's pace wanders by a tenth and more, so read the two tables against each other only.

**The city laid while the second look goes on,** seconds from the moment its island stands, the middle of three:

| | Its sums done | Seen whole | All laid | Second look and 2 m rock done |
|---|--:|--:|--:|--:|
| Cliff, before | 4.2 | 4.6 | 28.4 | 83.1 |
| Cliff, now | 3.8 | 4.1 | 4.9 | 67.5 |
| Chalk, before | 6.7 | 8.5 | 11.0 | 7.7 |
| Chalk, now | 5.9 | 7.5 | 10.2 | 8.0 |

## Memory

- **Making an ordinary island** asks for 393 MB, as before (the test's island).
- **Held at most,** asked every two seconds, one run each:

| MB | Cliff: made | during the second look | Chalk: made | during the second look |
|---|--:|--:|--:|--:|
| before | 488 | 3,781 | 444 | 813 |
| now | 367 | 2,049 | 309 | 519 |

**The 3.8 GB may be part of what the seventh build looks for** (its heap of 10 GB). That was seen at home and at the dam, not here, so it is a hint and no more.

## Who is held

719's own check, on the eight great cities of worlds 1 and 4: nobody in 1/chalk, 1/cliff, 1/cone, 1/giant, 4/cliff and 4/chalk; 1/hulks 0.8 and 0.5 m², 4/cone 0.4, all as before and as they may. The open shores at 1/cliff (21 m) and 1/cone (1 m) are as 719 left them. It was run one small change before the last; the last code gives the same rock.

## For Unity and the Mac

1. **Start 11 on the Mac, first start:** seconds until the island stands, until the city is laid, and whether the jump still gives up at 300 s.
2. **Frames while the city is laid,** at the quay: its pieces now arrive much faster. The 2 ms a frame is unchanged.
3. **Kept files:** a new version makes its own; none of the content changed.

## Checks

- On the last code, all passed: the quick tests of the city (`Tests.Islandmaker`, 2,622), the land plan (1,233, and 5 that skip themselves), the land (390), the held places (29), the castle's and the dam's islands (17 and 7), and of the islands' set a start's memory, the cliff city's rock and what is let go (21).
- The nine cities' sums, on the last code. All 90 assemblies compile as Unity does. Lint: no errors. `test-projects.mjs --check` names 25 problems, the same 25 as on the branch this began from.
- **Not run:** Unity, a build, the `Long` sets, so neither `RaisedTheSameTests` nor the test of how long an island takes. I did not time a player's ordinary island either; its memory I did.

To measure again: `dotnet run --project core/Experiments/CitySooner -c Release -- steps 1/cliff` (also `look`, `beside`, `memory`, `print`).
