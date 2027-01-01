# Nobody is held, second round (716)

Branch `bugfix/nobody-held`, from `bugfix/shafts-let-out` (708) with the seventh play build as it stood at 02:08 UTC merged in. **The broken ledge on 1/538116115 is mended, the three islands by rivers hold nobody, and of 187 islands asked here none holds a player.**

**But the seventh build's cities do hold players, and did not before it.** The worst is a pit of 363 m² in world 4's cone city. It is not from this branch: the seventh build alone gives the same places to the decimetre. Not mended here (below, 1).

Nobody has opened this in Unity, and there are no pictures: the brief asked for none.

## What is not right, worst first

1. **Six cities hold more than they may since the seventh build.** I asked each with and without this branch's work, and the answers are the same. On 708's branch 4/cone held 1.1 and 0.3 m², and 3/cone nothing; the other four I did not ask there. The cause is not known. It is not the new heaps: without `-real-heaps` 2, 3, 4 and 5/cone and 5/stilt hold the same.

   | city | holds | where |
   |---|---|---|
   | 4/cone | **363 m²**, 3.6 m deep, and 0.4 m² | (228, 10, -505) |
   | 5/stilt | 16 m², by the honey seller | (17.5, 1.9, 550) |
   | 5/cone | 8.1 and 1.2 m² | (-768, 9, 266) |
   | 1/cone | 4.3, 1.1 and 0.7 m² | (-520, 21, -292) |
   | 3/cone | 1.9 m² | (-344, 81, -6) |
   | 2/cone | 1.3 m² | (676, 25, 332) |

   1/cliff (21 m) and 2/537198560 (1 m) also have a shore with no way out near by, just as without this branch. So `NoPlaceHoldsTests` fails on these eight places. I left `left.txt` as strict as it was.
2. **This branch and #1827 meet in one file.** #1827 came into the seventh build while I worked; `CliffsLater.cs` conflicts, the rest merges by itself. Keep #1827's order and its `Settled`. After `LookAgain` and before `settled = true`, the blocks that are new in `rock.Chunks.At(CliffKey.Feet)` must join `keys` and `made`, and `Arriving` must wait for `Done`, not for `Left`. `CliffsLaterTests` says whether it is right.
3. **549 islands are still open:** 133 nobody has ever asked, 416 that the PC asked once and whose rivers this check has not seen. 13 of them ran out of memory here, with three programs at once; their names are at the end.
4. **On 2/538116032 one hardly sees the way out from below:** 7% of it from the best place. It is 462 m long and climbs 217 m. The volcanoes' test asks for a quarter, so I did not put this island into it.
5. **By the water a bank can still hang**, for a square the river lies in or within half a metre of stays. The worst over the sea is one square by 6.2 m. Nobody is held by one on the islands asked.
6. `MakingAnIslandAsksForNoMoreMemoryThanATenthMore` fails: 437 MB, limit 419. The seventh build without this branch fails by the same 437; #1827 says it has mended that.

## 1. The broken ledge (1/538116115)

- **Cause:** an island lists its blocks of rock once, when it is made. The second look lays its stones later, and some rise into a block where no rock was. Nobody listed that block, so it was neither drawn nor solid. The look itself walked over it happily, for it works out its own blocks. Two blocks were missing on this volcano, and all the open spots lay along the edge of one.
- **Rule now:** after the second look the new blocks are listed and made. This holds for every fallen stone, not for ledges alone.
- **And:** each ledge is walked by itself the moment it lies, in small steps with nothing else to stand on. If it cannot be walked it is taken away again and a wider one tried. If none can, the island keeps the way it had.
- **Now:** 104 spots over nothing before, none now, and the ledge is walked from the lake to the rim.
- With the seventh build's rock one crater (1/536674192) had lost its ledge, for no way was found. It is now looked for a second time with stone up to 20 m deep instead of 14, and is there again.

## 2. Ground that hangs by rivers

- **The merge alone had freed all three** (4/539295632, 1/537460770, 1/536543104): 694's rule for brooks reached them. They are off `left.txt`.
- **Rivers still had no such rule**, because everything within 6 m of a river counted as a street, which keeps its ground. Now a square of a river's bank that hangs more than a metre over the rock is left to the rock, and the ground beside it comes down onto it.

| 34 islands with rivers, worlds 1 to 5 | before | now |
|---|--:|--:|
| sheets hanging over a metre | 115 | 38 |
| squares in them | 391 | 55 |
| the worst over the sea | 23.9 m | 6.2 m |
| work to make them all | 217 s | 215 s |

(One sheet of 11.7 m is left at a river's mouth, 11 m under the sea.)

## 3. 2/538116032

One ledge where there were four, and it is walked; nobody is held. The first two of the four had been fine until the next was laid over them. The first ledge that can be walked is now a crater's only one. Asking this island costs 456 s of work, before 594.

## 4. The islands asked

| | |
|---|--:|
| asked, all on this branch | **187** |
| hold a player | **0** |
| with a spot over nothing | 0 |
| with a river or brook | 147 |
| volcanoes | 23 |
| ledges that can be walked | 22 of 22 |
| of the 199 nobody had asked | 66 asked, 133 left |
| of the 731 whose water was not known | 99 asked, 216 found dry, 416 left |

- Nearest home first, those with water before the dry ones; just under three hours of the machine.
- **Not all on the very last code:** some 20 were asked before the second search for a way (1) came in. It only acts where no way was found, and the one crater that touched was asked again. After the sweep only the word for "done" changed, which these answers do not ask.
- 30 islands have a shore over 40 m from a way out of the water. I looked at four of them: three are the same without this branch's work, and on the fourth, 1/538116115, the spot is a fault of the half-metre columns, for there is solid rock and no water.
- Every answer: [`answers.txt`](answers.txt). Left: [`not-asked.txt`](not-asked.txt), [`rivers-not-asked-again.txt`](rivers-not-asked-again.txt). Known dry: [`dry.txt`](dry.txt).

## 5. The same to the bit, and the time

- **Prints:** all 60 of `RaisedTheSameTests` are as they were. So are 13 of 13 river islands where nothing hung.
- **Time:** this branch's work adds nothing that can be measured. The merge does: about 0.3 s an island.

| seconds by the clock, second and third time | 708 | with the seventh build | now |
|---|--:|--:|--:|
| 1/537591904, moor, river | 2.8, 2.2 | 2.9, 2.6 | 2.9, 2.6 |
| 1/537460770, pines, brook | 2.5, 2.4 | 2.8, 2.6 | 2.9, 2.9 |
| 1/536543104, palms, river | 1.6, 1.6 | 2.0, 1.8 | 1.9, 1.8 |
| 1/538116144, pines, river | 3.3, 3.4 | 3.5, 3.7 | 3.7, 3.6 |
| 2/537591667, volcano | 0.4, 0.4 | 0.5, 0.6 | 0.5, 0.6 |

The second look, in the background: 1.7 to 5 s on these, as with the seventh build alone; on 708 it was 1.9 to 8.4.

## Checks

- **Passed:** all quick tests of `Tests.Land` (390) and `Tests.Landplan` (LANDPLAN), on the last code. 65 of 67 of the islands' (rivers, broken cliffs, quick starts); the one of the two that was mine is mended and passes. `NoBankHangsTests` (5). `VolcanoesHoldNobodyTests` on 1/538116115.
- **Failed, not from this branch:** the eight places in 1 and the memory in 6.
- **New tests:** a block only since stone fell is listed and made; a broken way is not called walked; a crater gets one ledge; a river's bank over a cut gives way and the water's own ground does not.
- All 88 assemblies compile as Unity would. Lint: no errors. No shader was touched.
- **Not run:** the other eighteen volcanoes as the test itself (the sweep asked all but 3/536150048, 6/536543216, 6/536543219 and 6/536543282), the rest of the `Long` set.

## What comes next

1. Find what opened the pit in world 4's cone city, before the seventh build goes to players.
2. Join this with #1827 (2 above).
3. The 549 islands, on the PC over night: `noplaceholds sweep <list> <answers> --part 1/4 --most 3`.

To look again: `noplaceholds ledges <world>/<key>` shows each ledge, unlisted blocks and every spot over nothing; `riverbanks <world> <part> <of>` what hangs by rivers; `near <list> <world> <most>` the nearest to home with their water; `making <world>/<key>` the cost.

Out of memory here, to be asked alone: 1/537722720, 1/535494768, 1/537591872, 4/537853936, 4/537722960, 1/535101520, 1/538771536, 1/539164688, 4/538771392, 5/536543344, 2/537722816, 5/536018880, 2/536674176.
