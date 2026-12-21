# 1320: the fishing quarter's lanes laid as the ways feet wear

Issue #1320, from the note on "HISTORY OF ARCHITECTURE IN SKETCHES: Medieval Town" (Grim Dream).

## The question

In the fishing quarter today:
- the lanes are set every 30 to 40 m along the road and run straight up the hill with a small sine wobble;
- each hill-row house has only a 1.4 to 2.2 m stub from its door, which need not reach any lane.

Would ways laid as feet wear them read as a place that grew? Each would run from a door by the easiest grade down to
the road, two ways would join where they run close, and the joined way would be wider and more worn.

Is every door reached by a drawn way? Does the busiest way read as the lane and the rest as paths off it?

A second variant: lay the ways first and keep only the hill-row houses that front one.

## What was built

`core/Experiments/E1320/` is a console program on the core. It changes no game type.

- **The plan.** It lays the game's quarter (`FishingQuarter.Lay`) on the valley ground. The worked ground is
  `GroundWorks` over the plan's pads, so the houses' terraces and retaining walls are in the heights.
- **`WornWays.cs`** is the plan pass beside `FishingQuarter.Houses`. The road stays as it is. For each hill-row door
  (row 1 and up, 52 doors) it searches a 1 m grid (16 neighbours, so slants are possible) from the cell 1.2 m out of the
  door to the road.
  - **A step's cost** is its length × (1 + (grade / 1 in 8)²). Steeper than 1 in 2 it costs more again, as a flight of
    steps.
  - **Closed cells:** the houses (0.4 m round them) and the water.
  - **The order:** the farthest door from the road goes first.
  - **Joining:** a cell already worn costs 0.35 of its price, so later ways join earlier ones.
  - **Width and wear:** each cell counts the doors whose way crosses it. The drawn width is
    0.45 + 0.22 × √(doors) m, up to the lane's 1.2 m half width, and the wear shows in the colour.
  - There is no seed.
- **The same pass with a walker who minds the slope half as much** (easy grade 1 in 4).
- **The ways-first variant:** a *trunk* is a cell carrying 3 doors or more. A hill house is kept only where its door is
  within 6 m of a trunk (or the road) along its own way.
- **`E1320Eye.cs`** is the small eye-height drawer from #1319, its own copy: the ground tinted by the ways, the houses
  as boxes.

Re-run it with `dotnet run --project core/Experiments/E1320 -c Release -- <folder>`. It takes about 7 s and gives the
same result every time.

## What it shows

![Today's lanes (left) and the worn ways (right). Worn ways are coloured by the doors they carry: pale 1, yellow 2 to 4, orange 5 to 9, dark red 10 or more. Front-row houses are pale, hill-row houses grey](plan.png)

![Left: the walker who minds the slope half as much. Right: the ways first, with the hill houses more than 6 m from a trunk struck out in red](plan-variants.png)

Each row of the views is today (left) and worn (right):
1. from the road up today's lane at x 212 (`lane-up`);
2. from the road up the mouth of the busiest worn way at (277, 198);
3. from a hill-row door down to the road (`terrace-down`).

![Eye-height views: today left, worn right](views.png)

### The numbers

| | today's lanes | worn ways | worn, walker minding slope half as much |
|---|---|---|---|
| hill-row doors joined to the road by a drawn way | **2 of 52** | **52 of 52** | 52 of 52 |
| the walk from door to road | 37.1 m (the 2) | 51.1 m, 1.56 times the straight line | 43.0 m, 1.31 times |
| steepest stretch | 1 in 1.0 (11 m of lane steeper than 1 in 2) | 1 in 2.1, no steps | 1 in 2.0 |
| way laid | 6 lanes | 636 m | 539 m |
| mouths on the road | 6 lanes | 10 | 10 |
| the busiest way | - | 14 doors | 13 doors |

How the 636 m of worn way splits by the doors each stretch carries:

| doors carried | metres |
|---|---|
| 1 | 372 |
| 2 to 4 | 161 |
| 5 to 9 | 62 |
| 10 or more | 41 |

Three mouths on the road take 13, 14 and 13 doors. Seven take 1 to 4.

Along a door's own way to the nearest trunk (3 doors or more):

| doors | within |
|---|---|
| a quarter | 8 m |
| half | 14 m |
| three quarters | 21 m |

The ways-first variant at 6 m keeps 8 hill houses and drops 44. At 12 m it would keep 17, at 20 m 37.

### Reading it

- **Every door is reached.** Today 50 of the 52 hill doors have only a stub reaching nothing. Only the two whose
  stub happens to touch one of the six straight lanes are reached by a drawn way.
- **It branches as a lane with paths off it.** Three trunks (dark red) climb from the road and fork into yellow ways
  that run along the terraces, with pale spurs to single doors. From the road (second row of views) a trodden mouth
  opens and splits uphill. Today that spot is grass with houses on it and no way.
- **The ways keep to the grade.** No stretch is steeper than 1 in 2, so no steps are needed. Today's straight lanes
  climb the terrace walls at 1 in 1.
- **The cost is a longer walk,** half again the straight line, because the ways run along the terraces' contour. At the
  top of the hill some run 30 to 40 m sideways to a trunk. The walker who minds the slope half as much cuts that to 1.31
  times with the same branching. Real hill villages sit between the two: paths slant, then take steps.
- **The cells show as steps in the plan.** The 1 m grid draws the ways as zig-zags. The real pass would straighten a
  run where the straight line keeps off the pads and under the grade, as #1120's maker did.
- **Today's straight lanes are gone.** The `lane-up` view has no lane now: no door's easiest way goes there. The
  quarter has fewer, busier mouths among more single-door paths. That is what the issue hoped for, but it is a different
  look from the regular one the brief asked for (C145).
- **The ways first:** don't. On these terraced rows a door's own way runs a median 14 m before it meets a trunk.
  Keeping only the houses that front a trunk strips the hill (44 of 52 dropped). The rows were laid before the ways, so
  the houses don't front them. That variant only makes sense if the houses are also laid along the ways (a maker like
  #1120's), not by rows.

## The verdict: **take it** (the worn ways); **don't** (the ways first)

Wearing the ways from the doors reaches every hill door (2 of 52 today). It gives a lane-and-paths branching with three
busy lanes and needs no steps. It costs 7 s of plan time once and no seed. Whether it reads as "a place that grew" at
eye height in the game's look still needs a Unity view (below), but the measurable part of the question is answered.

### The real task

A plan pass in `FishingQuarter`:
- **`Ways`, after `Houses`:** the worn search above, on the plan's own ground with the pads' works, for every hill-row
  door.
- **Straightening:** each run straightened where the straight line keeps off the pads and under 1 in 2.5.
- **Width and wear:** each stretch handed to the path kit as a `WornPath` with `halfWide` and `wear` from the doors it
  carries.
- **Today's six lanes dropped.** The stubs become the first metres of each door's way.
- **`Climbs` takes the worn ways,** so a flight of steps is laid where a way crosses a retaining wall. At the 1 in 8
  cost none did; pick the cost between 1 in 8 and 1 in 4 by looking.

The kept quarter digests (`SettlementPlansKeptTests`, `SettlementMeshesKeptTests`) are retaken for this one village.
The rule goes to the village maker (#1120), whose ways are already worn the same way.

## What a Unity builder would still have to do

- Lay the worn ways in the valley quarter through the path kit (`WornPath.Along`) and take
  `ground-views-valley-quarter.txt`'s `lane-up` and `terrace-down` views.
- Take a view from the road up the busiest mouth at about (277, 198).
- Then: does the busiest way read as the lane and the rest as paths off it? Does the quarter read as grown, not planned?

## Not done, or unsure

- **The front row's own paths to the road** (through the fence gates) are the game's as they were. Only hill-row doors
  were worn.
- **The 1 m grid's zig-zags** are not straightened, so the plan and views show stepped edges.
- **The drawer is boxes in flat light,** not the path kit's look.
