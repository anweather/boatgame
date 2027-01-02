# Two players get the same rocks, and two islands hold nobody (728, #1832)

Branch `bugfix/1832-rocks-by-threads`, from `stack/play-full-speed-7-unity` at 7de423e40. Made on a cloud machine (4 cores, 16 GB, Linux, .NET 8), without Unity.

**Two players did not get other rocks. The test was wrong, and is mended.** **Both islands that held a player hold nobody now.** One of the two causes stood by the falls of rivers in general, the other by boulders in general.

## What is not right, worst first

1. **The volcano 3/536150048 holds a player: 1.2 m² of sea water in a shaft 20 m deep, at (62.5, -9.6).** It did before this branch too (0.9 m² in the same shaft, 5 m further north). `VolcanoesHoldNobodyTests` fails on it with and without my work. 716 never asked it. Not mended: I do not know why the look gives it up.
2. **A third island holds a player: 6/536412240, pines, 0.5 m² at (88.1, 61.2, 809.6), a slit 13.5 m deep in the rock.** It is one of those the PC had no memory for, so nobody had asked it. The code before this branch gives the same place to the decimetre. Not mended.
3. **Three islands are still not answered**, for they ran out of memory here too, at 13 GB: 4/538771488, 5/536280976, 6/536281136.
4. **The second look for hollows costs about a quarter more on the jungle island: 60 s of work, before 48.** Why: it now walks the boulders too, 2.0 million triangles where there were 0.8. It runs in the background once the island stands. Leaving out small stones would be cheaper, and blind again.
5. **No one has seen this in Unity.** The water beside falls changes, so somebody should look at one (below).
6. Lint ends with one error that is not mine: `Boat.City.Tests` references `Boat.Kit` and uses nothing of it. I did not touch that file.

## 1. The rocks (#1832)

The test fails here as on the PC, each time: the home island, rock 25 of 173.

- **First rock that differs:** rock 25, a great outcrop at (33.0, 11.3, -58.3). Every number of it is the same: place, size, turn, shape, seed. What differs is `told`, its tones and moss. That is a small object of its own, and the test asked whether it is the same *object*, not whether it says the same.
- **Proof:** two runs on one thread each differ in the same 19 rocks, and all their tones, moss, corners and colours are equal.
- **Came with:** 333e2864f (684, 31 December), which gave each great outcrop that object. The grown home passes because none of its rocks has one.
- **Mended:** two such objects that say the same count as equal (`CragTold.Equals`). No rock has moved.

**Is it so for all else on an island?** I did not trust one test, so I made 22 whole islands as if on three machines, one with 1 thread, one with 4 and one with 17: home, 16 small ones of 14 kinds, and five great ones (the jungle and the volcano of part 2 among them). All prints are the same to the last bit.

| What | Looked at |
|---|---|
| ground, its looks and fine skin | every height, corner, colour |
| broken cliffs, fallen and wedged stones | every triangle one stands on, after the second look |
| loose rocks | every rock and every corner |
| palms, plants, the islands' own plants | every piece |
| houses, steps, path stones, planks, brooks, river stones and trunks | every piece as placed and every solid side |

I also went through the 297 loops that run on several threads in the folders that make land, with a script that names whatever a loop writes outside its own row, and read the 24 it named. Each keeps to its own row, adds up whole numbers, or is given its loop by name. One gathers in order of arrival (`RockSkin`, for rocks out at sea) and sorts before it uses anything.

**New test:** `SameForEveryPlayerTests` makes seven small islands by one, two and all threads in every run, and five great ones in the long set. I checked that it can fail: with one thread placing rocks a centimetre aside, it does.

## 2. The two islands

### 3/534970256, jungle, by a waterfall

- **Cause:** a stream's water level reaches 3 m past its banks. Beside a fall, the pool below had cut that bank 3 m lower, and the stream's level stayed. So 3 m of water stood there with nothing to hold it. One swam in, dropped out of its side into a slit, and could not get up.
- **This was by every fall** I made up for the test, six of six.
- **Rule now:** where the pool under a fall cuts ground more than half a metre below the stream's level, the stream's water ends there (`RiverLand`, `CutDown`).

### 4/539426816, cone, between boulders

- **Cause:** the rock's second look walks the cliffs for hollows, but never saw the loose boulders on them. A boulder shut the way out of this one. The check saw it, the look did not.
- **Rule now:** the look sees the boulders, and lays them anew near each stone it wedges.
- **That brought out a third fault:** the ledge out of a crater was kept clear only where stone had been laid for it, not where it ran over rock that was there. On 2/537591670 it got blocked. It is now kept clear over its whole width, and this volcano passes its test, which it did not before (42% of the ledge is seen from below, before 17%).

### Asked again

| | before | now |
|---|---|---|
| the two islands | 0.3 m², 5.1 m² | 0, 0 |
| 27 other jungles and cones ([answers](answers.txt)) | 0 hold (the PC) | 0 hold |
| 20 great cities of the test's list | 1/hulks 1.3, 2/hulks 0.4, 3/caps 0.5, 4/cone 0.4, 5/hulks 0.6, 6/caps 4.9, 6/hulks 2.3 m² | the same, each |
| 20 volcanoes of the test's list | 2 fail (the two I ran there) | 1 fails (1 above) |

**The islands too great for the PC:** `answers.txt` of that night has 33 such lines, not seven. I asked all, one at a time, 6 to 13 GB each: **29 hold nobody, one holds (2 above), three not answered (3 above)**. The first seven on the list hold nobody. [Every answer](answers-too-great-for-the-pc.txt).

The five cone cities were asked again after the crater's rule; the other cities were not.

## Time and memory

Seconds of work, the middle of the second and third making in two runs each. The machine swings by about a tenth.

| island | made, before | made, now | second look, before | second look, now | memory at most, before | now |
|---|--:|--:|--:|--:|--:|--:|
| 6/535756688, small | 1.0 | 1.0 | 0.3 | 0.3 | 1.2 to 1.7 GB | 1.0 to 1.2 GB |
| 4/539426816, cone | 6.7 | 6.3 | 16.2 | 17.7 | 1.5 to 1.7 GB | 1.4 to 1.5 GB |
| 3/534970256, jungle | 18.7 | 18.9 | 47.7 | 59.6 | 2.0 to 2.5 GB | 2.3 to 3.0 GB |

Measured before the crater's rule, which only remembers a height a square. Making an island costs the same. The second look is dearer for the reason in 4 above, on the cone by about a tenth. The memory is the whole program's and swings as much from run to run.

## Checks

- **Passed, without the long ones:** land 390; land plan 1,242 (5 skip themselves); islands 2,139; holds 36; island maker, in two goes, for the first ended for want of memory. The crater's rule and a cheaper way to lay the boulders anew came after that; then all of land and land plan passed again, and the islands' tests of rock, rivers and kept files (228).
- **Passed, long:** `RaisedTheSameTests` 60 of 60 before and after, so home, the near isle and a great city of seeds 1 to 20 stand as they did; `SameForEveryPlayerTests` 12 of 12; volcanoes 19 of 20.
- **New tests:** `SameForEveryPlayerTests`, `WaterByAFallTests` (fails without the mend). Both islands are in `places.txt`.
- All 90 assemblies compile as Unity would. No shader was touched.
- **Not run:** the rest of the long set.

## For the PC or the Mac

1. A fall from the side: 3/534970256 at (-442, 39, -374). Look for an edge where the stream's sheet ends, or a gap in the water.
2. The boulders on 4/539426816 at (123, 70, -117): the hollow is filled with fallen stone.
3. Two machines: `noplaceholds print 16 <world>/<key>` on both must print the same lines. I have only one kind of machine here, so threads are tested and other processors are not.
