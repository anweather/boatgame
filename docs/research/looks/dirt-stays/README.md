# What the water carries off ends up somewhere (#1819, brief 519)

**After its first sight in the game (brief 522):** the beaches, the streams, the edges, the mud and the wait: `../dirt-after-the-game/README.md`.

**Since then (brief 520):** life before the city reads this, the runnels are drainage that never closes, and the sea takes its floor's colour: `../dirt-and-life/README.md`.

Behind `-dirt-stays` (beside `-land-first`), off. On the benches only; nobody has seen it in the game.

| Look at | |
|---|---|
| `jungle-sizes.jpg`, `chalk-sizes.jpg` | the jungle island (seed 1, 537591808) and the chalk city's (seed 21): today's worn land beside the new, red boulders, yellow gravel, purple mud, the sea's floor too |
| `jungle-lit.jpg`, `chalk-lit.jpg` | the same, lit as in `../erosion/real.jpg` |
| `fan.jpg` | a valley's mouth, its stream coming out over its fan |
| `delta.jpg` | from a boat: a gravel bar before a mouth |
| `boulders.jpg` | a stream below a steep reach |
| `mud-flat.jpg` | mud on the chalk shore, dark and wet, with runnels; pale gravel behind it |
| `gravel.jpg`, `gravel-to-mud.jpg` | a gravel bar on the jungle island; where gravel gives way to mud |
| `cliff-foot.jpg` | one spot today and with it: the wedges at the cliff's foot |
| `lagoon.jpg`, `chalk-shallows.jpg` | the shallows from 60 m up; the jungle lagoon is open again |
| `city-plan.jpg` | the chalk city on both lands; blue dots are landings |
| `city-from-a-boat.jpg` | the city on the new land |
| `storm.jpg` | the jungle's greatest stream after a storm, and what changed: red dug, blue laid; dark dots are its stones |

## The budget

Each stuff is counted once, where it lies at the end. A stone knocked small on its way counts as what it became.

| the jungle island | made | lies on land | lies in the sea | deep water |
|---|---|---|---|---|
| boulders | 0.17 M m3 | 38.1% | 13.1% | 48.8% |
| gravel | 20.6 M m3 | 1.2% | 2.0% | 96.7% |
| mud | 35.3 M m3 | 0.1% | 1.8% | 98.0% |
| all | 56.1 M m3 | 0.6% | 1.9% | 97.4% |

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

**The jungle lagoon stays open.** A tongue lies before each big mouth and thins out before it is half way to the reef; mud lies in the lee. What no longer fits, 1.2% of all that was made, goes to deep water. The chalk island's sea is as it was.

**Most still goes to deep water.** There is far more of it than the low ground and the shelf can hold: the jungle island's would cover its land 36 m deep.

| relief at three sizes, % of the peak | today's worn | with it |
|---|---|---|
| the jungle island | 4.1 / 2.4 / 1.2 | 4.6 / 3.0 / 1.6 |
| the chalk city's island | 4.5 / 2.8 / 1.4 | 4.5 / 2.9 / 1.4 |

**Time:** about 0.46 s more on the jungle island (0.46 s today), just under the half second allowed; 0.27 s more on the chalk one (0.21 s today).

## What is seen

- **Boulders:** 484 on the jungle island and 26 on the chalk one, the game's own rocks, an eighth to a third sunk. Beside them 501 and 60 smaller stones, most in the bare beds. They come on top of the rocks the game already strews.
- **Gravel:** pebbles of four sizes in the island's own stone colour, the largest only where boulders came down with it, so coarser near a mouth. They are the pebbles the game already draws on trodden ground.
- **Mud:** darker, smooth and wet, with small runnels that run with the slope. Close to, both are drawn by `WaterLeft.hlsl` in a form of the land's shader (`LAND_LEFT`) that only an island with something left wears, and only near the eye; further off they are the ground's colour alone.
- **Ground:** a stream's bed and new land in the sea are bare; a fan is stonier turf, its grass thinner; mud is open in patches where it is deep.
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

**Fourteen islands counted** (seeds 1 to 12, 18 and 21): none loses a landing or a place to lie.

### Which islands take a city

**One cause was the planner's, and is mended.** On seeds 2, 6, 9 and 10 the best harbour it found was on a gravel bar with water all round it. The city was laid there, had 10 m of street and next to no homes. Now a harbour must join the main land (`LandRead`, asked only where the dirt stays).

**The rest is chance.** Eighty islands (seeds 1 to 19, 21 and 22 to 81), `E1770 -- why <folder> <seed ...>`:

| | today | with it |
|---|---|---|
| take the chalk city | 48 | 59 |
| refused: the pier would stand dry | 17 | 0 |
| refused: too few homes | 13 | 8 |
| refused: a street too steep for a cart | 8 | 14 |
| refused: some doors not reached | 1 | 0 |

24 islands gain a city and 13 lose theirs. An island can be refused for two reasons.

Of the first thirteen, 2 and 10 have their city back. 3, 8 and 9 still refuse:
- **3:** the best harbour is now on another coast, where 102 homes fit of the 105 asked.
- **8** (and 16): two level street corners lie close together on a climbing street, and the step between them is too steep.
- **9:** the market's edge is 4 m from a low bridge, so the street drops 1.6 m between them.

The steep streets are not the new flats read wrongly, and today's land has them too. I left that rule alone: it would change today's cities as well.

The game tries its next island when one refuses; world 1's own is seed 21. No other kind of city was tried.

## A storm (`E1770 -- dirt-storm <folder>`)

40 steps along the jungle's greatest stream (`StormGroundDirt`, `StormStones`), on the bench only:

| | dug | lies in the bed | on the bar | gone out |
|---|---|---|---|---|
| boulders | 28 m3 | 25 | 2 | 0 |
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

- **The wedges at the cliff's foot are today's.** `cliff-foot.jpg` has the same spot both ways: the cliff is made of 4 m triangles, and their lowest points stand out of the beach like tents. Today they are sand-coloured, here brown. They belong to the cliff's own mesh, so I left them.
- In the pictures the bench's streams break where the ground covers them, and mud ends at the water in straight 4 m edges.
- The delta is one bar at most mouths; few arms are seen from a boat.
- In the pictures the stream and the sea are the bench's stand-ins. **In the game the sea does not yet take the floor's colour.** As its shader reads, clear water near the eye looks through to the ground drawn under it; further off, and wherever that look is off, the water is coloured by depth alone. It would need:
  - one small picture beside the sea bed's own (`_SeaBed`, made in `SurfStep`), with how much gravel and mud lies at each place, from `shape.Left.At`;
  - `Sea.shader` to turn its shallow colour paler by the first and browner by the second, in a form only such an island asks for.
- Nothing was opened in Unity.

## Again

```sh
dotnet run --project core/Experiments/E1770 -c Release -- dirt <folder> [dome|chalk]
node tools/ashore-bench/bench.mjs draw 1 dirtjungle <folder> --underfoot --eyes fan,delta,reach3,flat,bar2,mouth3     # or: 21 dirtchalk; wornjungle, wornchalk: today's
dotnet run --project core/Experiments/E1770 -c Release -- why <folder> <seed ...>
BENCH_DIRT_STAYS=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --eyes f1,f9
```
