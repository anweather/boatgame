# What the water carries off ends up somewhere (#1819, brief 519)

Behind `-dirt-stays` (beside `-land-first`), off. On the benches only; nobody has seen it in the game.

| Look at | |
|---|---|
| `jungle-sizes.jpg`, `chalk-sizes.jpg` | the jungle island (seed 1, 537591808) and the chalk city's (seed 21): today's worn land beside the new, red boulders, yellow gravel, purple mud, the sea's floor too |
| `jungle-lit.jpg`, `chalk-lit.jpg` | the same, lit as in `../erosion/real.jpg` |
| `fan.jpg` | a valley's mouth, its stream coming out over its fan |
| `delta.jpg` | from a boat: a gravel bar before a mouth |
| `boulders.jpg` | a stream below a steep reach |
| `mud-flat.jpg` | a flat in the lee of a cliff |
| `lagoon.jpg`, `chalk-shallows.jpg` | the shallows from 60 m up |
| `city-plan.jpg` | the chalk city on both lands; blue dots are landings |
| `city-from-a-boat.jpg` | the city on the new land |
| `storm.jpg` | the jungle's greatest stream after a storm, and what changed: red dug, blue laid; dark dots are its stones |

## The budget

Each stuff is counted once, where it lies at the end. A stone knocked small on its way counts as what it became.

| the jungle island | made | lies on land | lies in the sea | deep water |
|---|---|---|---|---|
| boulders | 0.17 M m3 | 38.1% | 23.9% | 38.0% |
| gravel | 20.6 M m3 | 1.2% | 4.3% | 94.4% |
| mud | 35.3 M m3 | 0.1% | 2.3% | 97.6% |
| all | 56.1 M m3 | 0.6% | 3.1% | 96.3% |

| the chalk city's island | made | lies on land | lies in the sea | deep water |
|---|---|---|---|---|
| boulders | 0.010 M m3 | 21.3% | 78.6% | under 0.1% |
| gravel | 1.20 M m3 | 7.9% | 22.2% | 69.9% |
| mud | 2.73 M m3 | 1.1% | 15.5% | 83.4% |
| all | 3.94 M m3 | 3.2% | 17.7% | 79.1% |

Beside today, counted as the issue did (every step of all four grids summed, so ground cut twice counts twice):

| laid on land | today | with it |
|---|---|---|
| the jungle island | 2.0% | 8.9% |
| the chalk city's island | 12.0% | 40.5% |

**Most still goes to deep water.** There is far more of it than the low ground and the shelf can hold: the jungle island's would cover its land 36 m deep.

| relief at three sizes, % of the peak | today's worn | with it |
|---|---|---|
| the jungle island | 4.1 / 2.4 / 1.2 | 4.6 / 3.0 / 1.6 |
| the chalk city's island | 4.5 / 2.8 / 1.4 | 4.5 / 2.9 / 1.4 |

**Time:** about 0.4 s more on the jungle island (0.4 s today), 0.2 s more on the chalk one.

## What is seen

- **Boulders:** 484 on the jungle island and 26 on the chalk one, the game's own rocks, an eighth to a third sunk. Beside them 501 and 60 smaller stones, most in the bare beds. They come on top of the rocks the game already strews.
- **Ground:** a stream's bed and new land in the sea are bare; a fan is stonier turf; mud is greener, open in patches where it is deep.
- **Shallows:** paler where gravel lies, browner where mud does.

## The city (`dotnet run ... E1770 -- city <folder> <seed ...>`)

| the chalk city, seed 21 | today | with it |
|---|---|---|
| landings, and places a ship can lie | 9 and 9 | 9 and 9 |
| sea deep enough for a ship within 100 m of the shore | 28.8 ha | 27.7 ha |
| ships' water from the harbour | 32 m off | 20 m off |
| homes | 117 | 135 |
| streets | 44, 2346 m | 42, 2106 m |
| main ways | 4 | 5 |
| a ship gets out of the yard | yes | yes |

**What moved:** the city turns to the next cove west. The landing goes 222 m, the great house 330 m, the market 82 m, the shipyard 44 m.

**Thirteen other seeds** (1 to 12 and 18): none loses a landing or a place to lie. But **which islands take a city changes**: 1, 7 and 18 now do and did not; 2, 3, 8, 9 and 10 no longer do, for want of homes (8: too steep a street). I did not find out why. The game then tries its next island; world 1's own is seed 21. No other kind of city was tried.

## A storm (`E1770 -- dirt-storm <folder>`)

40 steps along the jungle's greatest stream (`StormGroundDirt`, `StormStones`), on the bench only:

| | dug | lies in the bed | on the bar | gone out |
|---|---|---|---|---|
| boulders | 27 m3 | 25 | 2 | 0 |
| gravel | 288 m3 | 74 | 100 | 114 |
| mud | 275 m3 | 0 | 97 | 178 |

**A stone let go by its bank rolls down, and on while the flood is strong enough for it.** Few are: on the eight greatest streams 4 of 344 stones moved, all under a metre broad, by 1 to 9 m and lying 0.6 to 1.1 m lower. A step takes 3 to 5 ms. A storm asked without what was left is as it was: the same digest before and after, on the jungle and the Valley Island. The game does not run storms on this ground yet.

## The rule (`LandPlan/Erosion/`)

- `LongAgesDirt`: the same water over the same four grids. What it cuts breaks into the three sizes: hard rock into more of the large, soil into none. Boulders come only off steep ground, and are knocked to gravel as they go. Each size lies down where the water no longer bears it and the ground is flatter than its kind lies; then it slides out sideways, which opens a fan. In flood a gentle stream leaves mud beside itself. A bed under its own gravel is cut less, and a big stream with stones in it cuts more.
- `SeaFilled`: what comes to the sea leaves each mouth a little at a time, from cell to cell: outward, and along the shore the way the waves drive it. Gravel builds a shelf with bars between the stream's arms, mud lies in the lee, a reef is left bare. What passes the shelf's edge lies on its foot, far under any keel, or is gone.
- `DirtLaid`: the whole, and the budget.
- `WaterLeft` (`IslandMaker/LandFirst/`): what the island keeps of it. **Ask `shape.Left.At(place)` what lies at a place**, in metres of boulders, gravel and mud, and `Bare(place)` whether a stream keeps it bare. `Left` is null with the switch off.
- The sums are whole numbers, as in `../erosion/README.md`.

## Proved

- `DirtLaidTests`, `DirtStaysTests`, `WaterLeftTests`: the budget closes to the bit for each size on the made dome and on both islands, reckoned anew from the ground itself; the large lie steeper than the small; no landing is lost and a ship gets out; boulders stand where boulders lie. `StormDirtTests`: what a storm digs of each size lies again or is gone, a boulder let go lies lower, one on firm ground stays, ten storms keep to the old bound. With the switch off the chalk island is today's sum to the bit.
- By hand: the whole chalk city on seeds 21, 18 and 7 gave the same digest before and after this work with the switch off.

## Not right, or not done

- The gravel is a smooth brown: no pebbles are drawn in it.
- The delta is one bar at most mouths; few arms are seen from a boat.
- In the pictures the stream and the sea are the bench's stand-ins. **In the game the sea does not yet take the floor's colour**; only the ground under it does.
- Nothing was opened in Unity.

## Again

```sh
dotnet run --project core/Experiments/E1770 -c Release -- dirt <folder> [dome|chalk]
node tools/ashore-bench/bench.mjs draw 1 dirtjungle <folder> --eyes fan,delta,reach3,flat,mouth3     # or: 21 dirtchalk; wornjungle, wornchalk: today's
BENCH_DIRT_STAYS=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --eyes f1,f9
```
