# Nowhere on the new rock holds a player (679)

`-no-columns`, on branch `bugfix/new-rock-holds-nobody`, from the judged rock of 656. **The three known places hold nobody now. Of 1,134 islands with this rock or chalk I asked 235: 234 hold nobody, and one still does**, in 0.4 m² of water at the foot of a small volcano's inner wall (6/536150050). The other 899 were not asked for want of time.
**Nobody has opened this in Unity, and no frame rate is measured.** The pictures are drawn by the ashore bench with the game's own shaders.

## Look at these first

Granite from 2.2 km: the far shape before, the far shape now, and the island itself.

![](4-granite-from-afar.jpg)

Behind a river's wall of rock: one saw through under it, and could fall in behind it.

![](5-river-wall.jpg)

The rock itself, before and now. Not one dot differs, here or from the sea:

![](1-sandstone.jpg)
![](2-granite.jpg)
![](3-dolerite.jpg)

## What the brief asked, and where it stands

| | asked | now |
|---|---|---|
| 1 | the three places, mended by the rule that makes them | done, each had another cause |
| 2 | all islands with cliffs of worlds 1 to 6, on the very last build | **235 of 1,134**; one holds, 0.4 m² |
| 3 | dolerite level with granite at most | **yes in time taken; no beside the pipes**: still half as long again at half a metre, 70 to 85% longer at 1 m |
| 4 | granite's grooves from afar gone | done |
| 5 | the rock looks as in 656's pictures | the same to the dot in all six views compared |

## 1. Why each place held somebody

| world/key | why | the rule now |
|---|---|---|
| 6/539426912 | the rock spares streams and lakes, but only those the island was made with. A river laid later had its pool standing beside an open cleft, 3.7 m deep | the rock under a later river's water, and a metre beside it, stands whole |
| 1/537591888 | not the rock at all: a river's own walls stand on the true ground, but the ground drawn behind them was the coarse grid, up to 2 m lower | the ground is drawn finer along those walls (points a metre apart), and the rock under them stands whole |
| 6/536281136 | the second look for hollows never laid a stair in a steep gully if the gully was deep under the stair, and then tried the same thing until it gave up. **170 m² held there**, not 656's 0.4 m², when I asked it again | a stair starts from the floor just under the lip |

656's own spot on that last island, 0.4 m², only shows when the check's grid is shifted by some centimetres. So the second look now walks every doubtful hollow on four settings of its grid; what the three new ones find must also hold on a grid twice as fine.

## 2. The islands asked

| island | rock | asked | of |
|---|---|---|---|
| jungle | lava | 44 | 85 |
| cones | lava, volcanoes | 43 | 104 |
| bird mountains | sandstone | 39 | 112 |
| pines | granite | 28 | 66 |
| rust | sandstone | 24 | 68 |
| geode | geode rock | 22 | 64 |
| organ | dolerite | 14 | 53 |
| thorn | sandstone | 9 | 80 |
| moor | lava | 5 | 56 |
| palms | lava | 3 | 116 |
| bamboo | lava | 2 | 89 |
| ash garden | lava | 1 | 82 |
| downs | chalk (keeps its old rock) | 1 | 114 |
| glow moss | lava | 0 | 45 |

By world, 1 to 6: 55, 38, 31, 54, 42, 15.

- Not counted in the 1,134: 37 islands lower than 14 m, and the kinds whose cliffs are neither this rock nor chalk (salt, glass, ice and the like).
- **Order:** the greatest and steepest of each kind first, and beside them the small steep ones, which go quickly.
- All switches of the ten start files were on, but for those that only say where and when one begins.
- **The sweep found three more:**
  - 2/537460624, 0.4 m² between a river's wall and the rock: mended (the second half of the river rule above).
  - 2/534577184, 0.6 m²: the program's own error, it held only where its grid happened to fall. It tells no place now from which somebody standing in that very spot gets out on any of four settings.
  - 6/536150050, 0.4 m² of sea water, 5 m down: **not mended, found in the last half hour.** As far as I can see, the second look's own stones, laid to let one out of the crater, leave a chink over the water there.
- **What "the very last build" means here:** the river rule came last. The 19 islands asked before it whose rivers have walls were asked again after it; the others it cannot change.
- The check now stands on the fine ground where the game has it; before, it knew only the coarse grid.
- On 44 of the islands some metres of shore lie over 40 m from a way out of the water; on 30 of them 20 m at a stretch or less.
- **Volcano islands with a lake in the crater:** whoever falls in gets out only by climbing the whole inner wall. Six of those asked have such a lake (6/536543281, 1/538116115, 2/537591670 for three). On 1/536674192 the coarse look says no, the fine one yes; 656's build gives the same answer there. Nobody is held by the program's measure, but a player may well feel so.

## 3. The time a piece takes

Processor time for the pieces round the greatest wall, 1 m and half a metre, on one machine, one run after the other. The machine's own spread is some 15%.

| kind | before | now |
|---|---|---|
| dolerite | 240 and 580 ms | 260 and **320** |
| granite | 410 and 1490 | 350 and **840** |
| lava | 720 and 2040 | 770 and **1130** |
| sandstone | 350 and 1140 | 450 and **640** |
| geode rock | 1350 and 3570 | 1540 and **2100** |
| the pipes, for dolerite | 130 and 200 | 140 and 210 |

- The half-metre pieces of all five kinds take 40 to 45% less time. They asked three times over what falls; the second and third time never changed a cube, for the 1 m rock had settled it. They are only drawn, never stood on.
- **The 1 m pieces are no quicker.** Dolerite's still take 70 to 85% longer than the pipes, for leaning rock must be asked whether it holds.
- The shape is the same to the bit on all five islands.

## What is not right, worst first

1. **Only 235 of 1,134 islands were asked,** few of them palms, bamboo, ash, glow moss and thorn, whose cliffs are low. The sweep found two more real chinks of half a square metre in 235, so some more are likely among the rest.
2. **6/536150050 still holds**, above.
3. **The second look costs more:** 15 to 45% more work on three islands measured (17 to 19 s, 22 to 31 s, 82 to 98 s). It runs in the background once an island and is kept in its file.
4. **It is very slow on craters**, now as before: a small volcano island, 2/537591670, took 276 s of work before and 390 s now. It lays its stair up the inner wall six metres at a time. How that looks, before and now:

   ![](6-crater.jpg)

5. Dolerite's 1 m pieces, above.
6. From afar granite's walls are plainer than close by: no cracks, no single boulders. The sandstone's thin bands and the overhangs are still missing from afar; I did not touch them.
7. The finer ground along river walls costs triangles; I did not count how many.

## Not done

- The `Long` tests, among them the list of places of `NoPlaceHoldsTests` (two of the three places are new in it).
- The paths were not walked again. The rock changed only beside later rivers' water and where stones are wedged.
- The cities, home and the castle were not asked again.

## What comes next

- 6/536150050, then the other 899 islands, a night's work or two: `dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask <world>/<key> ...`, many of one world in one go, for each start lays that world's cities first (a minute).
- A crater needs a way out made on purpose, one worn gully say, in place of a stair of fallen stones.
- Start the build in Unity once.

## Checks

- Passed after the last change: the new rock, wedged stones and islands let go 84, the check itself 24, rivers walked and drawn 33.
- Passed earlier today, before the second look and the river rule took their last form, and not run again: cliffs, no way into the rock, no stone in the air, what holds a stone 116; far shapes, raised cliffs and big islands 118; the far view 60.
- **Two fail, as 656 said they did before:** `AnIslandReadFromItsFilesIsTheSame`, both values (four files kept where two are expected).
- All 88 assemblies compile as Unity would. Lint: no errors. No shader was touched.

`noplaceholds` has new words: `why <world>/<key> <x:z>` says what makes a spot hold, `second <world>/<key>` what the second look costs, `walls <world>/<key>` how many walls its rivers have.
