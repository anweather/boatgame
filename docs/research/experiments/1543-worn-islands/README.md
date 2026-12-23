# #1543: a made island's high ground rained on, coarse to fine

**Verdict: take the grown ridges (#1117's tree); don't take the rain.** The ridges are built behind `-worn-islands`,
off by default, and wait for a look in Unity.

| | today | the rain | the grown ridges | real (Moorea, Kauai) |
|---|---|---|---|---|
| relief at three sizes, 139 or 93 islands, % of the peak | 3.1 / 1.5 / 0.7 | 3.2 / 2.0 / 1.3 | **4.3 / 2.9 / 1.6** | 4.3 / 3.3 / 2.2 |
| streams from 0.02 km2 that join | 23% (21% on the rain's 93) | 20% | **31%** | - |
| streams from 0.2% of the land that join, median | 35% (42% on the 93) | 60% | **62%** | 57 to 74% |
| the largest islands' own time | - | 1.1 to 1.4 s | **0.2 to 0.35 s** | - |
| the start nudged by a hundredth of a millimetre | - | **moves the ground by metres** | - | - |

- **The ridges pass every line of the bar.** From the deck 2 km off, a smooth cone becomes cut faces, spurs and
  valley heads. All 1,696 high islands of seeds 1 to 20 stay fit.
- **The rain fails the bar's second line:** its valleys run side by side to the sea and join no more often than today's.
  It is also far too touchy for two players' machines (below).
- **By eye it is closer than that.** From above, the rain's crisp spurs look the more like water's work, and the ridges
  are lumpier. The numbers, the cost and the safety are what decide it, so the user may want to look at `above.png`.

## The question

Would a made island's high ground read as worn real land if it were rained on coarse to fine: a rough erosion at 16 m
with its heights stretched, pressed back, then the grid doubled to 8 m and to 4 m and eroded again at each size?

## The bar, written before the run

Three made islands of seed 1: the pine fells' ridge 537198688 (401 m, peak 119 m), the jungle's dome 537591808
(291 m x1.7, peak 168 m) and the cone's caldera 536674192 (147 m x1.4, peak 153 m). Five grounds: today's, #1117's
ridges grown from the summit, the same weighted to the weather side (#1301), the rain, and the rain on the ridges.
Every ground, and Moorea and Kauai, is measured on the same grid (a cell a 64th of the radius of a disc of its land).

A way is a **yes** when all of these hold:

1. **Relief at three sizes.** Its valleys and spurs, as the height left between blurs of a 4th, an 8th, a 16th and a
   32nd of the radius over the peak, come nearer the two real islands than today's at two of the three sizes at least,
   on every one of the three islands.
2. **Water that joins.** From 0.2% of the land a stream, a larger share of its streams join than today, and from
   0.02 km2 (#1118's measure, 1 of 36 today) more join than today.
3. **By eye,** the change shows from a boat's deck 2 km off the weather side, not only from above.
4. **Time:** two seconds of processor time an island at most.
5. **Play is kept:** no island of 20 seeds that is fit today is unfit; the shore ring's ground does not move; the ways
   and sites are still laid.
6. **The same everywhere:** one seed gives one ground to the bit, run after run, and nothing in it hangs on a
   machine's own sine or power.

Failing 1, 2 or 3 is a **no** for that way. Failing 4 to 6 alone is a no unless the cure is small. If two ways pass,
the nearer to the real islands wins, and the cheaper if they are level.

## What was built

`core/Experiments/E1543/` (reads the core; uses #1116's `Relief.cs`, `RaisedTrial.cs` and `real.py`, #1117's
`RidgeTree.cs`, #1118's `Flood.cs` and `Streams.cs`):

- `RainTrial.cs`: the rain. Droplets start at places fixed by the island's seed on a 16 m grid with the heights times
  2.5, then the heights are pressed back to the island's own peak; then on 8 m and 4 m grids at the true height. Each
  droplet carves where it speeds up and lays soil where it slows. Nothing is touched within 6 m of the shore or under
  the beach top, and the grid is 40 m wider than the land. A cut takes 45, 55 and 60% of the height at most. The mountain
  test ground's numbers were the start; nine sets were tried on the three islands (`Tune.cs`), since the first shaved the
  flanks flat and left needles at the summit.
- `Reading.cs`: one way of measuring made and real islands alike. `Eye.cs`: what an eye sees, with no trees.
- `Many.cs`, `Settled.cs`, `Costs.cs`: the many-seed checks and the time.

In the game, behind `-worn-islands`: `IslandMaker/WornIslands.cs`, #1117's tree made fit for every island:

- It is faded out from 34 m to 12 m in from the shore, so the shore ring does not move at all.
- A second root is planted on each separate piece of land. #1117's walkers never came home on twins, and one island took
  minutes.
- The bend that hides the grid is worked out once, not at every reading. The crests are read smoothly, which took the
  teeth off them.
- It wears a Dome, Ridge, Caldera, Twins or Crescent of 40 m or more. Mesas, spires, rolling land and every city's island
  stay as they are.

## What was measured

The three islands (`run-three.txt`). Relief is what is left between blurs of the radius's 4th, 8th, 16th and 32nd,
in % of the peak:

| ground | pines' ridge | jungle's dome | cone's caldera | joined, from 0.2% of the land |
|---|---|---|---|---|
| real: Moorea | 4.4 / 3.2 / 2.0 | the same | the same | 74% |
| real: Kauai | 4.2 / 3.4 / 2.4 | the same | the same | 57% |
| today | 2.1 / 1.2 / 0.6 | 2.6 / 1.1 / 0.5 | 10.2 / 4.8 / 2.0 | 71, 27, 17% |
| #1117's ridges | 3.4 / 2.7 / 1.8 | 3.5 / 2.6 / 1.6 | 8.8 / 4.7 / 2.1 | 77, 61, 24% |
| the ridges weighted to the weather side | 3.0 / 2.7 / 1.8 | 3.3 / 2.5 / 1.6 | 9.6 / 5.0 / 2.1 | 74, 52, **11%** |
| the rain | 2.3 / 1.6 / 1.2 | 2.9 / 2.1 / 1.4 | 7.0 / 4.2 / 2.1 | 79, 38, 29% |
| the rain on the ridges | 2.4 / 2.0 / 1.6 | 2.9 / 2.3 / 1.7 | 7.4 / **5.1 / 2.6** | 76, 48, 36% |
| **the ridges as built** | 3.4 / 2.7 / 1.8 | 3.5 / 2.6 / 1.6 | 8.6 / 4.6 / 2.0 | 78, 62, 24% |

- **Bar 1, relief.** The ridges and the rain pass on all three islands. The rain on the ridges fails on the caldera,
  farther from the real islands than today at two sizes.
- **Bar 2, water that joins.** On these three islands alone, from 0.02 km2, the ridges join 2 streams and today's ground
  and the rain 1 each: too few to tell. The rain's many-seed run settles it (`run-rain-many.txt`, the 93 high islands of
  seed 2, which it was not tuned on): 77 of 381 join, today 77 of 367. #1117's ridges on the same islands: 125 of 447.
  The ridges as built, on 139 islands of 20 seeds: 208 of 673, today 125 of 544. The weather-side weight fails on the caldera.
- **Fans.** By eye, the rain leaves smooth aprons at the foot of its spurs, the ridges flat valley floors; neither has a
  true fan at a valley's mouth. By number, a stream's fall at its foot over its fall at its head is 0.12 (Moorea) and 0.32
  (Kauai); today 0.31, 0.71 and 0.62; the rain 0.44, 0.67 and 0.40; the ridges as built 0.35, 0.59 and 0.34. No way
  makes streams flatten as they gather the way real ones do (0.39 to 0.54 there; 0.01 to 0.22 on the worn grounds).

**Many seeds, the ridges as built:**

- **Every high island of seeds 1 to 20** (`run-fit.txt`): all 1,696 are fit, from the
  same recipes as today; 7,215 landings against 7,216, and none without one. Five more hold a city and are left unworn.
- **One in 12 of them settled whole** (139 islands, `run-settled.txt`):
  - all fit, none without a landing or a way; 642 landings against 647, fewer on 12 islands;
  - the same 1,211 sites, 856 with a way to them against 848;
  - 992 ways, 261 km long, against 1,003 and 258 km;
  - **2.3% of the ways' length is steeper than a walk, against 1.2%.** This counts steps too.
- **The shore ring** (12 m) does not move at all.
- An earlier build of the ridges, a little different, left one of the 139 islands with no ways: its only wide landing is
  narrow, and the maker takes every way off an island whose landings they block. The build here lost none in the sample,
  but the full set was not settled, so expect it now and then.

**Time** (processor time on one thread, `run-cost.txt`): growing takes 45 ms on a middling island and 0.35 s on the largest;
settling a whole island 0.5 to 1.6 s against 0.5 to 1.0 s. The largest islands' settling was not timed. The rain takes 90 ms to
1.4 s.

**The same on every machine:**

- Both ways give the same ground to the bit when run twice, and the ridges on four threads at once.
- **The rain must not start from the game's own heights.** Nudged by under 0.01 mm, it came out up to 47 m different
  somewhere, 12 m on the middling island: one droplet that turns the other way opens another valley. The heights use the machine's own sine,
  power and exponential, so a PC and a Mac could draw different valleys. It would need its start worked out in arithmetic
  of its own.
- **The ridges** take from the machine only the sine and cosine of the island's turn and which cell is the highest. All
  else is the seed's hash and plain sums. This was reasoned, not tried on two machines.

## The tests

- `WornIslandsTests` (8): off, the ground is develop's bit for bit (digests taken from develop's own code); on, the ring
  does not move, valleys are cut, the same on four threads, twins worn on both pieces, checks passed, kept and read back
  the same, cities and low islands left alone.
- The whole plain core set: 2,909 tests in 35 projects, all pass. The long tests of the seeds' islands, the island
  cache, the ways and the sites: 21, all pass. The other long tests were not run.
- The tools' tests: 616, none fail (28 skipped). The lint: no errors.
- **Not checked:** nothing was compiled or pictured in Unity. `WornIslands.cs` uses `Array.Fill`, a `volatile` field and
  a `switch` expression, which Unity 6 should take. The far shape of a worn island was not looked at. `OutlinePeak`
  keeps to the unworn ground on purpose, so nothing slows the game's start.

## The pictures

- `above.png`: the three islands from above; left to right today, #1117's ridges, those weighted to the weather side,
  the rain, the rain on the ridges, the ridges as built.
- `pines-ridge.png`, `jungle-dome.png`, `cone-caldera.png`: from the boat's eye 2 km off the weather side (left) and
  from the ridge top (right); top to bottom today, the rain, the ridges as built.
- `*-sea-all.png`: the same view from the sea, all six ways in `above.png`'s order.
- The real islands: `../1116-slope-faded-bumps/moorea.png`, `kauai.png`. No photograph was set beside them.

## How to see it in the game

The views are in `tools/views/far/e1543-worn-islands-views.txt`: eight, 2 km and 500 m off the three islands.

    node tools/views/views.mjs tools/views/far/e1543-worn-islands-views.txt <folder>/off --game -made-islands
    node tools/views/views.mjs tools/views/far/e1543-worn-islands-views.txt <folder>/worn --game -made-islands --game -worn-islands

Look for the cut faces under the forest: the pictures here have no trees, and trees may hide the finer spurs.

## The real task

1. Look at the eight views, off and worn. If the change does not show through the forest, drop it.
2. Walk one worn island's ways, for the steeper stretches.
3. Settle all 1,696 islands off the clock and mend any left without a way (keep the ways that block no landing).
4. If two players' made islands agree today by each making their own, compare one worn island's digest on a PC and a Mac.
5. Send the switch from the host, or turn it on for all: two players must both start with `-worn-islands`.
6. Then #1118's streams have valleys to lie in. #1301's age and weather side can weigh the valleys' depth, but not as
   tried here.

## Running it

    python3 core/Experiments/E1116/real.py <real>
    dotnet run --project core/Experiments/E1543 -c Release -- <folder> <real>
    ... <folder> <real> cost 6
    ... <folder> <real> many 2 2 r
    ... <folder> <real> settled 1 20 12 settle r
    ... <folder> <real> settled 1 20 1 fit

The last two take about four and eight minutes on four cores.
