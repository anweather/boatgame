# E1148: woods graded at their inland edges

Issue: https://github.com/anweather/boatgame/issues/1148 (from the Far Cry 5 world-generation talk, its "age" field).

## The question

Would a made island's woods read as real from the boat if each wood were graded at its inland edges, with
short young trees and thicker undergrowth outside and the tallest trees at its heart? Today a canopy tree's height
depends only on its place (exposure, height, slope, the last 40 m to the sea), so a wood ends against grass or a
field as a wall of full-height trees.

## What was built

`core/Experiments/E1148/` (reads the core, changes nothing the game runs):

- `IslandGrowthTrial.cs`: `IslandGrowth` from `MadeIslands/Growth.cs`, copied and renamed, with one change behind a
  flag. When it is on, each tile works out an **edge field**: the island's 4 m cells (the grass's own grid) marked
  open or wooded, then the distance from each cell to the nearest open cell (a two-pass chamfer, capped at D).
  The field covers the tile, the canopy's margin and D beyond, and each cell's open or wooded mark is read once an
  island and kept, so a tile's field depends only on its place and the seed. The tiles may be laid in any order (D2).
  A canopy tree's height is then multiplied by `lerp(0.45, 1, smoothstep(0, D, distance))`. The palms are left as
  they are. Inside the wood within D/2 of the edge, an undergrowth cell that today stays empty gets a plant with a
  chance of up to 0.25 more (seeded, `R(44)` and `R(45)`).
- Three rules for what counts as "open", so as an edge:
  - **any**: every place inland the wood does not stand on: grass, a field, a way, a clearing, and also a cliff, rock,
    steep ground and high ground. This is the issue's wording.
  - **flat**: flat open land only: low or mid ground, a field or a road, under the forest's steepest and rock limits,
    that is not wood. This takes in pasture, fields, ways, the trail and the clearings round sites.
  - **wide**: *flat* with a morphological opening (3 by 3 cells) taken off, so a strip under about 12 m across is no
    edge. A path or a lane through a wood then leaves it whole.
- `Program.cs`: lays each island three ways: with the game's own `IslandGrowth`, with the trial's flag off (it must
  give the same plan, plant for plant) and with the flag on. It prints the canopy's height against its distance to
  the edge, the undergrowth near the edge, the trail and its view, the ground reads the laying took, and the skyline
  seen from the sea. It also draws the pictures. Its `lay-*` modes only lay, to be timed from the shell.

```sh
dotnet run --project core/Experiments/E1148 -c Release -- <folder> <D> <any|flat|wide> [draw|nodraw|lay-none|lay-game|lay-graded]
```

The five islands (world seed 1): three wild ones, **jungle** (canopy 25 m), **pines** (18 m) and **fungus** (14 m),
from `IslandGrowthTests.Six`; and two city islands whose hinterlands have woods beside pasture and fields: **Rik**
(the bone city, downs, the oak as its woods' tree, 20 m) and **Niras** (the cone city, ash garden, 18 m).

## What was measured

In every run the trial with its flag off laid the game's plan exactly (same plants, places and heights) on all five
islands. On all five, with every rule and every D, **the trail and its view were the same**: the same line, the same
landing and view point, the same sea bearings in sight (28, 20, 12, 13 and 24 of 72), and no plant in the trail's,
the view's or the landing's clearing.

### The wall is gone where an edge is found

The canopy's mean height against the distance to the edge. Rule *wide*, D = 20 m (`wide-20/run.txt`; the last row is
the heart, 20 m or more in):

| from the edge | Rik before | after | Niras before | after | fungus before | after |
|---|---|---|---|---|---|---|
| 0 to 4 m | 946 trees, 18.0 m | 10.8 m | 1211, 14.4 m | 8.4 m | 99, 12.1 m | 5.7 m |
| 4 to 8 m | 481, 18.8 m | 11.2 m | 769, 15.4 m | 9.2 m | 71, 12.5 m | 7.5 m |
| 8 to 16 m | 839, 19.2 m | 15.7 m | 1446, 15.4 m | 12.5 m | 170, 12.1 m | 10.0 m |
| 16 to 20 m | 326, 19.4 m | 19.1 m | 723, 15.4 m | 15.2 m | 85, 12.0 m | 11.8 m |
| heart | 1335, 19.2 m | 19.2 m | 8235, 15.3 m | 15.3 m | 18047, 13.2 m | 13.2 m |

"The wall" is the mean height within 8 m of the edge over the mean at the heart. It is 0.93 to 0.98 before on every
island and every rule: today's woods do stop as a wall. After, it is 0.45 to 0.60. Rik's and Niras's ratio stays
higher (0.57) because some of their woods' trees are the biome's lone trees, which the trial does not grade.

### How much of each wood is "edge" depends on the rule

The mean canopy height of the whole island, before and after, and the skyline seen from the sea. The skyline's
change is the mean of |before - after| of the highest top in each 4 m column, over the 8 bearings, in metres.

| island | before | any, D 32 | flat, D 32 | wide, D 32 | wide, D 20 | skyline Δ any 32 | wide 20 |
|---|---|---|---|---|---|---|---|
| jungle | 23.5 m | 15.1 | 19.6 | 23.1 | 23.3 | 1.8 to 2.2 | 0.0 |
| pines | 14.9 m | 10.3 | 13.8 | 14.9 | 14.9 | 3.5 to 4.5 | 0.0 |
| fungus | 13.2 m | 12.0 | 12.7 | 13.1 | 13.1 | 1.3 to 1.8 | 0.0 to 0.2 |
| Rik | 18.9 m | 12.6 | 12.6 | 13.9 | 15.4 | 2.6 to 4.5 | 1.5 to 2.2 |
| Niras | 15.3 m | 12.8 | 12.8 | 13.2 | 13.9 | 0.8 to 1.3 | 0.4 to 0.8 |

- With **any** (the issue's own rule), the wild islands' woods lose a third of their height. Jungle's 2,262 canopy
  trees: 1,047 stand within 8 m of something counted open and only 110 are 32 m or more in. These woods are narrow
  bands on low and mid ground, between the high ground above, the cliffs, the 40 m the shore already tapers and the
  ways. Grading against all of that does not draw an edge. It shrinks the whole wood to scrub
  (`any-32/jungle-section.png`, `any-32/jungle-from-sea-close.png`).
- **flat** keeps the wild islands' hearts but still shortens trees along every path and the trail through a wood:
  jungle's terrace wood reads thinned along its ways from the sea.
- **wide** leaves the three wild islands as they were: on them a wood meets no open flat land 12 m across or more.
  Only 25 jungle trees, 10 pines and 170 fungus trees stand within 8 m of one. All of the change falls where the
  issue's picture is, on the farmed islands: Rik's and Niras's woods against pasture and fields.
- On the farmed islands the woods are belts about 60 to 80 m wide (`wide-20/rik-plan.png`). With D = 32 m most of a
  belt is graded and Rik's woods lose a quarter of their height (18.9 to 13.9 m). With D = 20 m they lose 18% (15.4 m),
  and a heart stands in every belt.

### The undergrowth

Rik and Niras have no undergrowth growth to thicken, and pines none at all. Where there is some (jungle, fungus) the
extra plants follow the rule. With *any*, D 32, jungle's undergrowth within D/2 of the edge goes from 1,106 to 1,635,
which is a quarter more undergrowth on the whole island. With *wide*, D 20, it goes from 26 to 31, and fungus's from
34 to 52.

### The time to lay

The lint refuses a stopwatch in code outside the island tool (D17, the game's clock), so the program does not time
itself. It is timed from the shell instead. `lay-none` builds the five islands and stops. `lay-game` and `lay-graded`
then lay every tile of all five, the trail included, five times over, each run in its own process, one at a time, the
best of three:

| run | seconds | the laying alone | a tile |
|---|---|---|---|
| `lay-none` (the islands made, nothing laid) | 25.8 | | |
| `lay-game` | 36.8 | 11.1 s | 0.22 ms |
| `lay-graded`, wide, D 20 | 39.6 | 13.8 s, **+25%** | 0.28 ms |
| `lay-graded`, any, D 32 | 38.9 | 13.1 s, **+19%** | 0.26 ms |

```sh
dotnet core/Experiments/E1148/bin/Release/net8.0/e1148.dll <folder> 20 wide lay-none|lay-game|lay-graded
```

The extra is about 0.05 ms a tile, over the issue's 10% bar. Earlier rounds timed in the process (removed for the
lint) gave +4% to +25% island by island, and moved by about 10% from run to run. The first round searched the nearby
cells for each tree and cost +25% to +187%; the per-tile field and an array of the cells' marks brought it down.

The work, counted (it does not move with the machine's load): the ground read at a point (`Read`: the height, the
slope, the rock, the ground) while laying every tile and the trail, the flag off and on (wide, D 20, `wide-20/run.txt`):

| island | off | on |
|---|---|---|
| jungle | 71,668 | 110,492 (+54%) |
| pines | 55,936 | 93,834 (+68%) |
| fungus | 93,078 | 143,963 (+55%) |
| Rik | 272,351 | 368,069 (+35%) |
| Niras | 180,879 | 271,144 (+50%) |

The cost left is reading each 4 m cell's ground once for the open-or-wooded mark. The tile's grass reads the very same
points (`Grass`, 4 m cells on the same grid), and a tile's field reaches past the tile, so a neighbour's cells are read
before that neighbour is laid. A real task could read each cell once for both and take most of it back.

## The pictures

Every picture shows before above (or left) and after below (or right). The setting is *wide*, D = 20 m, unless named.

- `wide-20/rik-section.png`: a 240 m by 20 m strip from the pasture into Rik's wood, side on at 1:1, ticks every
  10 m, and under it a bar (tan open, green wood). Before, a wall of 19 m oaks stands at the pasture's edge. After,
  the wood rises from about 8 m at the edge to full height about 20 m in.
- `wide-20/niras-section.png`: the same across a pine wood on Niras.
- `wide-20/rik-from-sea-close.png`, `niras-from-sea-close.png`: 500 m of the island seen from the sea, square on,
  where the skyline changes most. On Rik the hilltop clump and the belt's ends come down in a slope where they stood
  as blocks.
- `wide-20/rik-plan.png`, `niras-plan.png`: the island from above, each canopy tree a dot from pale yellow (short)
  to dark green (tallest), with the section's line in red. The belts' edges go pale.
- `wide-20/{jungle,pines,fungus}-*`: the wild islands, unchanged.
- `any-32/jungle-section.png`, `any-32/jungle-from-sea-close.png`, `any-32/rik-plan.png`: the issue's own rule. The
  jungle's terrace wood is shrunk along its whole length, and Rik's belts are graded almost through.

The pictures are drawn by the program: orthographic, flat crowns (a cone for pine and spruce, a round crown, a cap),
hazed with depth, no light. They show the shape of the skyline, not how it looks in play.

Not done: the issue asked for a photograph of a real wood's edge against pasture beside the strips. No photograph
was fetched into the repository (there is none here and its licence would need checking). In words: a real
broadleaf wood's edge against pasture has a mantle of shrubs and young trees about one to two tree heights deep
before the closed canopy. That is the scale of D = 20 m here, not the 25 to 40 m the issue proposed.

## The verdict

**Needs Unity to tell.** The outside half says the idea is worth trying, but only narrowed:

- **Grade only against wide, flat open land** (pasture, fields, open ground and clearings 12 m or more across), not
  against cliffs, high ground, rock or paths. Graded against everything (the issue's wording), the wild islands'
  narrow woods lose 9 to 36% of their height and read as scrub, because almost every tree there is near something
  that is not wood.
- **Use D of about 20 m.** At 32 m the farmed islands' belts of wood (60 to 80 m wide) are graded nearly through.
- Then the change falls only on islands with a hinterland (the city islands), where the woods meet pasture and fields
  and today stand as walls: 0.95 of the heart's height at the edge before, 0.57 after. Rik's skyline from the sea
  moves 1.5 to 2.2 m on average, Niras's 0.4 to 0.8 m. The wild islands do not change.
- The trail and its view are untouched. The cost is about +20 to 25% of the laying time (0.05 ms a tile), over the
  10% bar until the grass and the edge share their reads.

Whether the graded edge reads as a real wood from the boat, at 300 m to 2 km in the game's light with the drawn
trees' crowns, flat drawings cannot say. On Rik's section the wall is plainly gone, but from the sea the change is
2 m on a 19 m canopy.

**For Unity:** port the *wide* rule with D = 20 m into `IslandGrowth` behind a flag (or switch). Look at Rik and
Niras from the sea at 300 m, 800 m and 2 km, morning and evening, flag off and on. Also stand at a pasture's edge on
Rik. If it reads better, the real task would:

- make it `IslandGrowth`'s own;
- let the grass and the edge mark share their 4 m reads;
- add the "wood's edge" to the glossary;
- carry a test that the tiles are the same in any order and that the trail is unchanged.

## The game half

**Not built: stopped, because the game does not draw these woods.** No switch, no views file, no change to the game.
Verdict: still open. It cannot be pictured until the woods stand in the game.

This README asks for the rule in `IslandGrowth` behind a flag, then pictures of Rik and Niras. But `IslandGrowth`
(`unity/Assets/Boat/Scripts/MadeIslands/Growth.cs`) is only a plan. Nothing in the game calls it, only the core's tests and
this experiment. `unity/docs/islands-and-land.md` says the growth is "planned ... but not yet raised", and
`IslandMaker/CLAUDE.md` lists raising it under "Not yet" as "Not built". No other code draws the hinterland's woods. In the game
Rik's and Niras's woods are bare ground, so both pictures, off and on, would be the same.

**What has to come first** is the Unity half of I09 (https://github.com/anweather/boatgame/issues/202; the city
hinterland's own is C96, https://github.com/anweather/boatgame/issues/845). For this question the trees alone are enough:

- **A raising step** that asks for the island's `IslandGrowth` on its worker, with the plan's own `MadeGround`, and hands
  every tile's trees to `ForestStand`. The tiles already hold the type it takes (`ForestTrees.Tree`).
- **A way across the modules.** The raising steps are in `Boat.Land`, which may not name `Boat.MadeIslands`, where the
  growth is. It needs a face, filled as the game loads.
- **The trees' cost in a frame.** Niras has over 12,000 canopy trees, where the grown home keeps to 9,000 (`GrownForest.Most`).
- **The city kept clear,** checked in Unity: the plan clears a site's radius, not a street.

By `docs/work/how-we-work.md`'s sizes that is an **M** (a new system, its drawing and a frame rate to hold), against the S
this experiment was. The palms, the grass and the worn ways are the rest of I09 and are not needed here.

**After that, this rule is small:** the *wide* rule and its 20 m reach are written and tested here
(`core/Experiments/E1148/IslandGrowthTrial.cs`). Its laying time is still 25% over today's, against a bar of 10%, until the grass and the
edge share their reads. That sharing was not tried either.
