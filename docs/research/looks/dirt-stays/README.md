# What the water carries off ends up somewhere (#1819, brief 519)

Behind `-dirt-stays`, off. On the bench only; nobody has seen it in the game.

| Look at | |
|---|---|
| `jungle-sizes.jpg` | the jungle island (seed 1, 537591808), today's worn land beside the new: red boulders, yellow gravel, purple mud, the sea's floor too |
| `chalk-sizes.jpg` | the chalk city's island (seed 21), the same |

## The budget

Each stuff is counted once, where it lies at the end. A stone knocked small on its way counts as what it became.

| the jungle island | made | lies on land | lies in the sea | deep water |
|---|---|---|---|---|
| boulders | 0.17 M m3 | 38.1% | 10.4% | 51.5% |
| gravel | 20.6 M m3 | 1.2% | 3.7% | 95.1% |
| mud | 35.3 M m3 | 0.1% | 3.3% | 96.6% |
| all | 56.1 M m3 | 0.6% | 3.5% | 95.9% |

| the chalk city's island | made | lies on land | lies in the sea | deep water |
|---|---|---|---|---|
| boulders | 0.010 M m3 | 21.3% | 41.0% | 37.6% |
| gravel | 1.20 M m3 | 7.9% | 17.8% | 74.2% |
| mud | 2.73 M m3 | 1.1% | 15.4% | 83.6% |
| all | 3.94 M m3 | 3.2% | 16.2% | 80.6% |

Beside today, counted as the issue did (every step of all four grids summed, so ground cut twice counts twice):

| laid on land | today | with it |
|---|---|---|
| the jungle island | 2.0% | 8.9% |
| the chalk city's island | 12.0% | 40.5% |

**Most still goes to deep water**, for there is far more of it than the low ground and the shelf can hold: the jungle island's would cover its land 36 m deep.

| relief at three sizes, % of the peak | today's worn | with it |
|---|---|---|
| the jungle island | 4.1 / 2.4 / 1.2 | 4.6 / 3.0 / 1.6 |
| the chalk city's island | 4.5 / 2.8 / 1.4 | 4.5 / 2.9 / 1.4 |

**Time:** 0.43 s more on the jungle island (0.42 s today), 0.20 s more on the chalk one.

## The rule (`LandPlan/Erosion/`)

- `LongAgesDirt`: the same water over the same four grids. What it cuts breaks into the three sizes: hard rock into more of the large, soil into none. Boulders come only off steep ground, and are knocked to gravel as they go. Each size lies down where the water no longer bears it and the ground is flatter than its kind lies; then it slides out sideways, which opens a fan. In flood a gentle stream leaves mud beside itself. A bed under its own gravel is cut less, and a big stream with stones in it cuts more.
- `SeaFilled`: what comes to the sea leaves each mouth a little at a time, from cell to cell: outward, and along the shore the way the waves drive it. Gravel builds a shelf with bars before the mouth, mud lies in the lee, a reef is left bare. What passes the shelf's edge lies on its foot, far under any keel, or is gone.
- `DirtLaid`: the whole, and the budget. **Ask `At(east, north)` what lies at a place**, in metres of each; `FreshLand.dirt` holds it, null with the switch off.
- Whole numbers only, as in `../erosion/README.md`.

## Proved

`DirtLaidTests`, `DirtStaysTests`: the budget closes to the bit for each size on the made dome and on both islands, reckoned anew from the ground itself; the large lie steeper than the small; with the switch off the chalk island is today's sum to the bit. Beside that, by hand: the whole chalk city (its land, its levelled ground, its homes and its quay) on seeds 21, 18 and 7 gave the same digest before and after this work with the switch off.

## Again

`dotnet run --project core/Experiments/E1770 -c Release -- dirt <folder> [dome|chalk]`
