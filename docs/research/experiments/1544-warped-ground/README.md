# #1544: a made island's ground pushed sideways (a domain warp)

**The question:** does reading a made island's landform at a point pushed sideways by a second slow noise bend its
ridges and crease its flanks, so its high ground stops reading as one smooth spine or cone?

## What was built

- `unity/Assets/Boat/Scripts/IslandMaker/GroundWarp.cs` (core-compiled): the push, a seeded two-channel offset, 40 m at
  most a channel (`Reach`) at a 300 m wavelength. It comes in two kinds:
  - the smooth kind, two octaves of value noise;
  - the cornered kind, a Manhattan-distance cellular noise. Its creases run along the cells' edges.

  The push fades from nothing at 34 m in from the shore (`IslandShape.BeachDeep`, the beach band) to full at 68 m.
- `IslandShape.Raised` reads the landform (its `inland`, its `u` and its local `q`) at `p + push(p)`. Each shape takes
  the kind once, when it is made. The shore (`Inland`), the beaches, the cliffs and the sea floor are not touched.
- `IslandsKept.Fingerprint` gains `+warp1` or `+warp2` when the push is on, so the island cache never hands back an
  island made without it. Off, the fingerprint is as it was.
- The switches are `-warped-ground` (the smooth kind) and `-warped-ground-cells` (the cornered kind), in
  `World/CommandLine.cs`. Both are off by default.
- `core/Tests.Islandmaker/GroundWarpTests.cs`: six tests. The timing test is in the long set.

The islands are the three made islands of seed 1 nearest home that have high ground (a peak of 60 m or more) and hold
no city:
- 537067520, a jungle ridge, 123 m across x1.6, its peak 86 m;
- 536936432, a jungle dome, 132 m across x1.5, its peak 96 m;
- 537460770, a pine fells dome, 282 m across x1.4, its peak 88 m.

## What was measured outside Unity

All the numbers are in `numbers.txt`.

- **Off, bit for bit:** each island's ground on a 4 m grid gives the same digest as the code before the change. This
  was checked by swapping the old `IslandShape.cs` back in.
- **The shore and the beach band stay put:** on 45,000 to 87,000 points per island within 34 m of the shore, the height
  and the distance in from the shore are unchanged, bit for bit, in both kinds. Inland, 95 to 99% of the points move
  by over 0.5 m, by 23 to 42 m at the most.
- **Seeded and repeatable:** the same seed gives the same push. Another seed pushes 99.8 to 100% of the points another
  way. The push averages 25 m (smooth) and 32 m (cornered).
- **The island checks:** each island fits to the same recipe and passes `IslandCheck.Fit` with either kind.
- **How much the slopes turn:** on the high ground, from one point to the next 4 m away:

  | island | off | smooth | cornered |
  |---|---|---|---|
  | ridge | 7.2° | 8.6° | 9.2° |
  | dome | 13.0° | 13.9° | 13.1° |
  | fells | 7.7° | 8.6° | 8.7° |

  The ground's mean bend (its laplacian) rises the same way: on the ridge 0.048, 0.067 and 0.070; on the fells 0.024,
  0.026 and 0.032.
- **The ways:**
  - The island's ways are laid again on the pushed ground. They keep their grade, but where they climb as steps.
  - Off its steps, a way is steeper than a walk (`HillPath.Walkable`, 0.6) over:
    - 0, 0 and 0 m on the ridge (off, smooth, cornered);
    - 0, 3 and 1 m on the dome;
    - 5, 3 and 15 m on the fells.

    That is under 1% of their length everywhere, which is what the test holds.
  - The ways laid on the ground before the push, left where they were, would cross 10 to 180 m of ground steeper
    than a walk. So the ways must be laid on the pushed ground, as the island maker does.
- **Time:** the best of 8 runs, over five runs of the test:
  - The bare ground's own arithmetic costs +3 to +5% more with either kind.
  - Making and settling the three islands costs +4 to +7% more with the cornered kind and +10 to +13% with the smooth
    kind. That is at or over the 10% budget the issue set. Most of the extra is not the push's arithmetic but laying
    the ways again over the changed ground: the smooth kind laid one more way on two of the islands. The test holds the
    ground's own sums under a tenth and the making under a fifth.

**What the numbers say before the pictures:** these islands are small, 120 to 280 m across. A 300 m wavelength is
wider than most of them, so the smooth push mostly slides the landform over and bends it gently. It creases little.
The cornered kind puts its creases along the cells' edges, so it changes the high ground more on the ridge and the
fells. Its cost is that the fells' ways come out steeper in a few more places. The talk's real use, seeding erosion,
was not tried here.

## How to see it

The views file is `docs/research/experiments/1544-warped-ground/views.txt`: each island from the deck 2 km off its middle
(through a narrow lens) and 500 m off it.

    node tools/views/views.mjs docs/research/experiments/1544-warped-ground/views.txt <folder>/off --game -made-islands
    node tools/views/views.mjs docs/research/experiments/1544-warped-ground/views.txt <folder>/smooth --game -made-islands --game -warped-ground
    node tools/views/views.mjs docs/research/experiments/1544-warped-ground/views.txt <folder>/cells --game -made-islands --game -warped-ground-cells

**Verdict: dropped. From the deck the pushed islands read as the same islands, slid a little; the ridges don't bend and the flanks don't crease where it shows.**

1. **What the picture showed (`sheet.jpg`, off, smooth, cornered, from 500 m and 2 km):** at 500 m the dome turns a little lopsided and its waterfall moves or goes. The fells' cliff wall and the ridge's outline are the same. At 2 km you can't tell them apart.
2. **The islands are smaller than the push's wavelength** (120 to 280 m against 300 m), so it moves whole landforms rather than bending them. A shorter wavelength would crease more, but steepen the ways further.
3. **Its cost is over the issue's budget:** 10 to 13% more to make an island, smooth, and a few metres of a way steeper than a walk on two islands. Not worth it for a change no one would see. Take it up again as the seed for erosion (the talk's real use), or on islands wider than a kilometre.

Mac, 2026-12-22. The code is not in the game. It stays on the branch `experiment/1544-warped-ground` (381650f6e), pushed: `GroundWarp` in the core with 6 tests, behind `-warped-ground` and `-warped-ground-cells`. Views `views.txt`, with `--game -made-islands` plus the switch.
