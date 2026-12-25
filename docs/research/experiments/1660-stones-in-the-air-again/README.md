# #1660 again: stones still hung in the air, and now none do

**Files kept from before must be made anew:** run `node tools/make/island-files.mjs` after the next build, as for every release (the build names its files by its own code, so an
old file is not found, never wrongly read). `rock.bin` (the Evening Door) need not: it is made from its own cubes, and `RockHold`'s sums for it are unchanged.

`NoStoneInTheAirTests.EverySeedsIslandStandsAndItsStonesLie` fell on worlds 11, 12 and 13 on this branch's base (10 passed). It is a long test, so no gate ran it.
In every picture **before is above, after below**, from the same eye 1.6 m over the ground or the sea, drawn by the experiment's own ray tracer (`core/Experiments/E1660Stands`)
from the chunks the game would hand over, in plain paint: the ashore bench draws broken cliffs only beside a gorge. Nothing here has been seen in Unity.

1. [World 11, the pines](1-world-11.jpg): 18 m3 hung on the face; what is left stands.
2. [World 13, the columns](2-world-13-the-blade.jpg): the smooth wall with a slit in it was a blade of scree half a metre thick.
3. [World 25, the thorn](3-world-25-the-slab.jpg): 1,147 m3 of undercut slab, found once the worlds past 20 were asked.
4. [World 12, the columns](4-world-12.jpg): 6.5 m3 under an arch.

## Why, and what was mended

| Root | What was seen | Mended in |
|---|---|---|
| **A neighbour let go.** Rock is asked a tile at a time (16 m). What fell in a tile was told to 6 of the 26 round it, once | world 11: a stone lying across two tiles lost one half | `CliffHold`: told to all 26, asked three times |
| **The tile looked too near.** It saw 8 m past its edge, and took rock at the floor of its view for held | world 25: the slab's neck lay further off; a wall undercut by the sea counted as standing | `CliffHold`: sees a whole tile every way, and follows each column down to the ground (`Footed`) |
| **A mark blended into a height.** "No scree here" is -1,000,000; between two laid places and an unlaid one the line itself came out as laid | world 13: blades and needles of scree up to the old ground, along the grid's lines | `BrokenCliffs.LaidBetween`, `CliffFoot.At` |
| **A face broken after.** The bitten edges (#1661) and sharp corners cut up to 0.42 m into stone 0.5 m thick, after it had been asked what holds | world 13: a pillar off its foot; 25 crumbs round it | `BrokenSkin.Bares`: where stone is thinner than three cubes the skin keeps 0.15 m off each cube's middle |
| **A prop that ended in the air.** The rock under a path never falls, but its prop went 26 m down and no further | worlds 40, 46, 47: a path over a deep undercut, with up to 2,700 m3 hanging on it | `KeptHere.Propped`, `Firm`: a prop goes down to the ground |

The finest rock is also trusted with 0.8 of its weight, not 0.9 (`TrustedFine`): a neck is thinner as drawn than as cubes, as was already so for the coarser.

## Worlds 1 to 60

Each world's home and its highest made island of four of the five rocks, a stretch 128 m wide round the tallest face, stones of a cubic metre or more:

| | islands asked | with a stone in the air | the largest | crumbs under 1 m3 in the skin |
|---|---|---|---|---|
| before, worlds 1 to 25 | 124 | 6 (worlds 11, 12, 13, 18, 24, 25) | 1,147 m3 | 156 |
| after, worlds 1 to 60 | 300 (6 have no cliff) | **0** | | 50 |

Asked by the test's own measure (`IsleStanding`: the rock as cubes, the skin as drawn, the loose stones' three places), on the code as it is committed. The whole test, with its paths, trees
and far shapes, was run on worlds 2 to 20: 95 of 95 passed. In an earlier run of the whole test one thing fell past world 20, and is **not mended**: on world 32's downs 2 of 51 trees at the brink stand on a slab that falls when
seen close by (home 7 of 5,251 on world 13, 6 before). At an island's start only the 2 m rock is asked, and there its neck looks thick enough. The test allows one in 200.

One change to the test: its cubes are counted only inside the hole, where the broken rock is what is drawn, as its skin already was (world 49: 200 m3 "hung" under a sea bed that is drawn
whole).

## All else that lies on the ground, worlds 1 to 20

`ashorelaid grounded 1 20 --made 2`: home, the starting cay, the near isle and the two nearest made islands of each world, their cliffs broken, 2.27 million things of 186 kinds, each
by its own shape against the ground under it. It floats where its lowest corner is over 15 cm up.

| | asked | float before | after | highest before | after |
|---|---|---|---|---|---|
| ledges on a bank | 571 | 46 | 0 of 254 | 4.3 m | 0 |
| hanging roots | 337 | 36 | 0 of 126 | 0.5 m | 0 |
| trees on home's hills | 88,629 | 2 | 0 | 13.7 m | 0.05 m |
| thrift | 6,639 | 1 | 0 | 12.2 m | 0 |
| palms | 33,142 | 3 | 3 | 0.3 m | 0.3 m |
| storm wreckage | 973 | 1 | 1 | 5.2 m | 5.2 m |
| bilberry | 349 | 2 | 2 | 1.8 m | 1.8 m |
| a hill bush, a cloud harp, a burrow, a picking pole, a trail's log | 21,702 | 1 each | 1 each | 0.4 m | 0.4 m |
| driftwood, an end in the air | 8,259 | 6 | 6 | 0.3 m | 0.3 m |
| fallen palms, an end in the air | 1,392 | 18 | 18 | 0.7 m | 0.7 m |
| huts, benches, fires, boats and canoes pulled up, wells, stalls, racks | every world's | 0 | 0 | | |

- **One root, mended:** a plant was set by the rock under its middle alone, so trees stood on needles of rock 0.3 m thick and 15 to 35 m tall. Now nothing is set where the rock falls away
  on both sides within 0.45 m (`BrokenCliffs.Slender`, part of `Changed`), nor a ledge or roots on a bank that has broken away.
- **Left as they are:** the wreckage (world 15) and the bilberries (world 12) lie on an edge and reach out over it; the logs bridge a hollow; three palms stand by the plan's height, not by the ground
  as drawn, up to 0.3 m above it.
- **Off the ground and meant to be:** the kite, the net lane, the swing, the hung flax; the gleaners' raft is afloat.
- **Sunk** by over 15 cm: only what is set so. Trees go 0.1 to 0.25 m down by their rule and half the palms 0.15 m and a little more; the deepest is a palm, 0.63 m (world 10).
- Not asked: things on the farther islands, and inside the great cities.

## What it costs

Seconds of processor on this machine (4 cores), before and after:

| | home | world 13's columns | world 13's cone, 2,000 chunks |
|---|---|---|---|
| the island's start (the rock, 4 m, trees) | 14.0, 14.4 | 9.0, 10.8 | 34.1, 43.5 |
| the 2 m chunks | 6.3, 6.2 | 4.4, 4.8 | 24.3, 25.9 |
| the 1 m chunks within 130 m | 1.7, 4.9 | 2.9, 5.1 | 1.7, 2.8 |
| the 0.5 m chunks within 34 m | 1.2, 3.9 | 2.3, 5.0 | 1.5, 3.9 |

The two finest cost about two to three times as much, off the main thread, as one walks along a cliff. `StartsQuicklyTests` holds: memory and time within a tenth, and 768 tiles asked at the start
where it was 933 (what lies deep under all ground near is no longer asked). Whether the game keeps up with a runner under Unity's slower runtime is not known.

## Again

```sh
dotnet test core/Tests.Landplan -c Release --filter "FullyQualifiedName~SmallHeadland"        # the quick test: 4 s; it falls on the old code
dotnet test core/Tests.Landplan -- "NUnit.Where=cat == Long && class == NoStoneInTheAirTests"  # worlds 2 to 20
dotnet tools/ashore-bench/build/laid/ashorelaid.dll grounded 1 20 --made 2                     # the table, half a minute a world
```
