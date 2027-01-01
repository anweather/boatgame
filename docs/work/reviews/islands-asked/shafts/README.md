# No volcano holds a player in its shaft (708)

Branch `bugfix/shafts-let-out`, from the sixth play build. **Both known volcanoes hold nobody now, and a closed crater has a ledge from its lake over the rim.** The asking is far from done: **39 of the 238 islands nobody had asked, and 54 of the river islands asked before.** That asking found **three more islands that hold a player**, all by a river or a brook, all there before this branch, **none mended**. One of them is a volcano (4/539295632, 30 m²).

**Do not merge the ledges before 1/538116115 is mended.** On that volcano the new ledge is broken: it cannot be walked, and the check finds 104 spots there with no ground under them. It had none before this branch. Found in the last ten minutes; the cause is not known.

**Nobody has opened this in Unity and no frame rate is measured.** The pictures are drawn by the ashore bench with the game's own shaders.

## Look at this first

The crater of 4/539426786 from over its lake. The ledge begins at the water right of the middle and climbs to the upper left:

![](2-crater-from-over-the-lake.jpg)

From the lake itself it is hard to pick out as *the* way; it reads as one more shelf of rock:

![](1-crater-from-the-lake.jpg)

## What the brief asked, and where it stands

| | asked | now |
|---|---|---|
| 1 | the two known places, by the rule | done, each had another cause |
| 2 | a way out made on purpose in every crater and shaft, seen from within | craters: done, a ledge. Shafts: no new thing is made, they get the fallen stones of the second look, which now finds them |
| 3 | the 238, and every island with a river or brook again | **39 of 238; 54 river islands again; 98 more found dry; 733 not looked at.** Three hold |
| 4 | a test for the two and for twenty volcanoes; the check's time | test written, **5 of its 20 run as the test, and 1/538116115 would fail it**, the others asked by the sweep (below); some 35 hours of one core for all islands |

## 1. Why the two held

| world/key | why | the rule now |
|---|---|---|
| 3/535887856, 7.6 m² | the look with metre cubes saw a way out through a tunnel under 15 m of rock, so it called the shaft "surely out". On the finer rock one walks, that tunnel is shut. The second look's window ended in the shaft, believed it, and found nothing to mend | nothing passed under a roof of rock counts as sure |
| 6/536150050, 0.4 m² | where two fallen stones met, only the higher underside counted, so a chink under the higher one could not be filled however often it was tried | each stone counts from its own foot |

## 2. The way out of a crater

- **Where:** wherever the ground closes round a hollow more than 6 m deep, with no gentle slope out. It is found from the height map, on every island with the rock without columns, not on volcanoes alone.
- **What:** one ledge of fallen slabs, about 3 m wide and 3 m thick, from the broadest low place (the lake) over the rim, half a metre a step at most. It uses what is easy already and lays stone only where it must.
- **The check alone was not enough.** It let one out of 2/537591670 by some hundred jumps of a metre up a sheer wall. So each ledge is also walked by itself, with small steps, and nothing but the ledge to stand on.
- **On the final code the sweep found ledges on 13 volcanoes; on 12 each ledge can be walked, on 1/538116115 it cannot.** One big crater asked only on an earlier build of today (2/538116032) had four ledges of which two could be walked; it should be asked again.
- From the best place below, 37 to 100% of a ledge is seen on the five volcanoes where I measured it.
- Two things came to light on the way: fallen stone laid higher than the old ground was silently lost, and the second look dropped stones onto the new ledge and shut it. Both are mended.

## 3. The islands asked

- **Three hold, all from one cause:** a river's or brook's finely drawn ground hangs like a shelf over rock that was cut from under it, and one gets in behind. I asked all three on the old code too: the same places held.

  | island | holds |
  |---|---|
  | 4/539295632, a volcano with a river | 30 m², 3.4 m deep |
  | 1/537460770, pines with a brook | 1.3 m² |
  | 1/536543104, palms with a river | 0.4 and 0.3 m² |

  Cities have a rule for this (`SkinOffTheRock`), but it drops ground laid in single squares and a river's comes in long strips. It was too big a change for the time left. The three are in `left.txt`, so they may not get worse.
- Every answer: [`answers.txt`](answers.txt). **Not all are on the final code:** I changed the crater's rule while the sweep ran. 16 volcanoes were asked on the last form, the others before the ledge was made of slabs. An island with no crater is not touched by that.
- Left: [`not-asked.txt`](not-asked.txt) (199), [`river-or-dry-not-known.txt`](river-or-dry-not-known.txt) (733); known dry, [`dry.txt`](dry.txt) (98).

## 4. The test and the time

- `CraterWayTests`: a made-up volcano, 12 s, in every run. `VolcanoesHoldNobodyTests`: twenty volcanoes, slow (category Long): nobody held, a ledge where the crater is closed, no step over half a metre, a quarter of it seen from below. As the test itself I ran five, and they pass: 4/539426786, 2/537591667, 6/536543282, 6/536543219, 6/535887889 on its last or last but one form. Of the twenty, 1/538116115 would fail, and 3/536150048 and 6/536543216 were never asked with the ledge.
- **For all islands:** `noplaceholds sweep all <answers> --part 1/4 --most 3`. A line an island, it goes on where it was stopped, and ends after a few islands to give its memory back (run it again while it ends with code 3).
- **An island costs about 115 s of one core, a large volcano up to 750.** That is some 35 hours of one core for 1,134, or two to three hours on the PC's 16 threads: fine for once a week. My sample leans to large volcanoes, so it may be less.

## What is not right, worst first

1. **1/538116115: 104 spots over nothing by the new ledge.** I tried two causes, and neither was it: stone at the edge of the rock's opening, and the ceiling of the next block of rock. Neither try is in the code. `noplaceholds wayall 1/538116115 <x:y:z>` shows the ledge.
1. **4/539295632 is a volcano and still holds**, and so do two more islands by rivers. With three in 69 islands with water, more are likely.
2. 199 islands were never asked, and for 733 it is not even known whether they have a river.
3. The ledge is hard to recognise from the water. It has no sign of its own, such as paler stone or growth.
4. Some craters get two or three ledges where one would do (2/537591670 has three).
5. The second look costs about a fifth more on 3/535887856 (60 to 72 s of work). On small volcanoes it is as slow as it was: 6/536150050 still takes minutes, in the background, once.
6. Not run: the whole `Long` set, the prints of twenty worlds, memory and start time (`StartsQuicklyTests`), and the tests that timed out on this machine beside the sweep (`NoStoneInTheAirTests`, `CliffPieceTests`, `CliffStreamTests`). `RockMassesTests` passed before the ledge was made of slabs, not after.

## What comes next

- Find what is open by the ledge on 1/538116115, then ask the twenty volcanoes again.
- Let a river's ground give way where rock is cut from under it, by the square, as a city's does. Then the three hold nobody, by one rule.
- Run the sweep on the PC over night for what is left.
- Give the ledge a look of its own, and see it once in Unity.

## Checks

- Passed on the last code: crater, wedged stones and hollows 22; before the last tidying of the code `BrokenCliffsTests` with them, 43; the check's own 27.
- All 88 assemblies compile as Unity would. Lint: no errors. No shader was touched.
