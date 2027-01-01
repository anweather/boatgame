# Islands made faster (#1827)

**No Unity was here.** Everything was counted with the game's own code under .NET on the PC, 31 December. Nobody has yet seen in the game what is said here of coarse rock.

"Plain sums" is what the test counts in: the processor's work on all cores together, divided by a fixed piece of work done beside it. "Before" is develop ahead of round 35. "Grown" is the seventh play build's branch as this began.

The test itself (the middle of its seven rounds), one number a run: before **10.5, 10.3**; grown **15.1, 15.4**; now **11.4, 12.2, 11.5, 12.7**. So the wish of 12 or less is met about half the time, not surely. The test's own limit is 17.6.

## Not done, worst first

1. **On home the first visit may still show coarse rock for more than ten seconds.** Nothing finer can be drawn until the second look for hollows is over. Under .NET on this PC it takes 2.5 to 3.2 s on home, 1.4 to 3.4 on the jungle, 0.8 to 1.9 on the pines. Our notes say the game's Mono is two to four times slower, so home's could be 5 to 13 s. It was not shortened. A second start reads what it found from the file.
2. **The ten seconds were not measured.** They need the game: arrive at home and at the jungle with an empty island cache, and time it until the rock at one's feet is fine.
3. **A player's islands still cost more than before**, by about a fifth on home and two fifths on the pines (the table). What is left is mostly the search for clefts that would hold somebody (brief 601), which works out the metre rock of the whole island. It is a new feature, not a waste, though its price may come down further.
4. **The rocks' step is still about three to six times what it was** (great outcrops, worn edges). It is under a second of one core on home.
5. Valley Island could not be set beside the older build: the tool does not build there. It was not asked with its worn mountains, whose rock comes from a file.

## What grew, and where it is now

In plain sums. Two runs each before and grown; now four, the last two on the finished code. Runs that differ by more than a tenth: Valley Island grown, the pines now and the castle now. In one more run of Valley Island the plain sum beside it was measured wrong (0.27 s for 0.47); it is left out.

| Island | Before | Grown | Now |
|---|---|---|---|
| The test's jungle island, the test's setting | 9.6, 9.6 | 15.0, 14.2 | **10.6, 11.6, 11.1, 10.8** |
| Home, as a player has it | 32.3, 33.0 | 54.2, 54.8 | **38.7, 37.9, 41.0, 39.3** |
| A pine island, as a player has it | 7.1, 7.7 | 13.4, 14.4 | **10.3, 9.8, 11.4, 10.1** |
| Valley Island, as a player has it | not measured | 5.9, 6.7 | 5.8, 5.5, 5.5 |
| The castle's island (made whole, not by steps) | was not there | 2.4, 2.4 | 1.8, 2.5, 2.5, 2.4: nothing was changed in it |

By step, the middle of two runs (now: the first two):

| Step | Test's island: before, grown, now | Home: before, grown, now | Pines: before, grown, now |
|---|---|---|---|
| The ground, and the rock worked out with it | 4.1, 8.4, **5.7** | 19.8, 33.9, **25.2** | 2.1, 5.8, **4.8** |
| The cliffs as drawn from afar | 4.1, 4.0, **3.3** | 10.4, 15.3, **8.9** | 2.9, 5.3, **2.6** |
| The rocks | under 0.3, 0.8, **0.7** | 0.3, 2.6, **1.8** | under 0.3, 0.7, **0.7** |

The castle's island has no broken cliffs of this kind, and there was none before to set it beside.

## What was taken out

- **The rock asked cube by cube.** Rock without layers had no quick way, and the new search for clefts asks for a great deal of it. A column is now asked as one stretch. This was the greatest part on the test's island.
- **The heaps worked out ten times over.** Every tile of a heap at a cliff's foot was spilled forward ten times and the ground under it looked up, also where nothing spills. Now it stops when nothing moves, and the ground is asked only where something did. This was the greatest part on a player's islands.
- **The same heights asked again.** The search for clefts asked a column's ground and heap anew for each floor and roof; the cubes knew them.
- **Full records made and thrown away** where only "rock or air" was wanted.
- **Memory.** The test of it was already red on this branch (441 MB, where 419 is allowed). It is 396 to 398 now: lists that grew from nothing for every row and tile are filled once, and a table only columned rock reads is no longer made for all rock.
- **Smaller:** whether a great outcrop holds somebody, how its edges agree, and the walk that finds hollows.

## Coarse rock near the player: the cause, and what was mended

Three things came one after another, and only then was finer rock begun:

1. the second look for hollows, over the whole island;
2. all its 2 m rock made and handed to the game's own thread in the order of a list, wherever one stood;
3. the last piece of that, even on the far side of the island.

Now the nearest piece is made and handed over first, and the finer rock near the eye is made beside the rest. It is still one piece of work a frame. Nothing finer is made before the second look is over, or it would be cut from rock that is about to change.

How many pieces of work the game's own thread does before the rock within 34 m is at its finest, for twelve eyes along the cliffs (the middle, and the worst):

| Island | All first, as it was | Nearest first, now |
|---|---|---|
| Home | 839 (940) | **247** (425) |
| The jungle | 409 (485) | **109** (184) |
| The pines | 349 (463) | **208** (357) |

With the play build's switches: home 633 and 60, the jungle 318 and 102, the pines 272 and 64. This is a count by the game's own rule of what comes next, not a time.

## Is every island the same?

Yes, as far as it was asked. 391 printed lines are the same as before this work began: nine islands as a player has them, five more with the play build's switches, and the rock and ground of home and the jungle. The tests that hold home, a made island and a city of seeds 1 to 20 to the bit pass. So do the tests of the rock (105), of its layers and the plants (201), of the islands raised (93) and of home's kept rock (1). "No stone in the air" was stopped at seed 11 of 20 for want of time: 49 islands, none failed.

One thing did slip and was mended: the quick way asked how deep a place lies also under the heaps, where nobody needs it. No rock moved by it, but the valley's kept file holds those depths and no longer matched. `HeapBlocksTests` found it. The test of a column's stretches now compares with the full answer, not with the other quick one, and asks the valley's rock too.

## To measure again

- `dotnet run --project core/Islands -c Release -- island-sums 537460720 9` is the test's island step by step; `island-sums home,537460770,valley,castle 3 -all-new` a player's.
- `island-sums later home,537460720 -all-new` is what near rock waits for.
- The test is `StartsQuicklyTests.MakingAnIslandTakesNoMoreThanATenthLonger`. Its limit was not touched.
