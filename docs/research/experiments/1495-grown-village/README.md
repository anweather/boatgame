# 1495: villages grown from a hand-made one's own pieces

Issue #1495, from the note on "Beyond Wave Function Collapse: Procedural Modeling without Tiles" (Paul Merrell).

## The question

Could the hand-made villages themselves be the rules? The idea, in Merrell's graph grammar:
- cut a village's plan into its small pieces;
- grow new plans by gluing only pieces the example has, so every small part matches the old one while the whole is
  new.

Would the result read as the same people's village, but a different one? Today each test-ground village is one fixed
plan, and #1120 would need its rules written by hand for each biome.

## What was built

`core/Experiments/E1495/` is a console program on the core. It changes no game type.

- **`VillageGraph.cs`** reads the hand-made fjord village (`TestGroundVillages.Fjord`) as a graph.
  - **Nodes:** its ways' corners, ends and meetings. A way's end within 5 m of another way is joined to it; corners
    within 1.5 m are one node.
  - **Edges:** each stretch between nodes, of its way's kind (lane, alley, track, path). The doors' short worn paths
    are left out; they are a building's front.
  - **Buildings:** each is hung on its nearest edge by where along it, which side, how far back and how turned.
  - **Ends:** each is tagged by what it ends at (the shore within 10 m, a door within 4 m, or nothing).
  - **Its pieces:** each node with the kinds of its edges and the angles between them (an end with its tag), and each
    building with its edge's kind, side, set-back and turn. A piece may be turned as a whole; the angles between its
    edges are its own.
- **`Grower.cs`** is Merrell's way in its simplest form.
  - It starts at the example's landing: its own piece, at the same place and bearing.
  - It takes the open way-ends one at a time in an order fixed by the seed (`Seeded.Unit`, D2). Each gets a node whose
    piece is one of the example's with an edge of the same kind, turned so that edge meets it.
  - The edge's length is one of the example's lengths for that kind.
  - A try is thrown away where its edge would cross a way or come within 2.5 m of a way or node.
  - Once the plan has 0.8 to 1.4 times the example's nodes (by the seed), only ends are taken, so every way ends as the
    example's do.
  - A plan where an open end can take no piece is thrown away and the next seed tried.
  - Then each example building is laid again at every node of its own piece, turned with it. It is kept only where it
    hangs on its way as it did in the example and overlaps no building or way.
  - **The check** (`Check`) does not trust the grower. It reads the grown plan again from its lines and buildings with
    the same reader as the example, and counts every node and building whose piece is not one of the example's.
- **`GroundFit.cs`** steers the plan by a cost, the control Merrell says the method lacks.
  - **The cost:** the slope under each building's footprint, each way's grade past its kind's steepest
    (`FjordVillage.LaneSteepest`, `AlleySteepest`, `PathSteepest`), anything in the water, and the landing away from
    0.3 to 2.5 m up at the water's edge.
  - **The fit:** the whole plan is turned (every 10 degrees) and moved over every landable shore cell of the ground.
    Then it is refined. Then each node is nudged by 1 or 0.5 m, a step taken only if it lowers the cost and every
    touched piece still matches the example's within 10 degrees, with nothing crossing or overlapping.
- **`InletGround.cs`** is the second ground: fjord island 2's second inlet head, the 640 m square #1120's maker laid
  its island 2 village in. It holds cached heights, the water and the distance to it.

Re-run it with `dotnet run --project core/Experiments/E1495 -c Release -- <folder>`. It takes about 7 s and gives the
same plans and numbers every time.

## What it shows

### (a) The hand-made village and four grown ones

![The hand-made fjord village (left) and the plans grown from seeds 6, 8, 14 and 15. Each panel is 480 m square, centred on the landing (red ring), with grid lines every 50 m. Ways: lane dark brown, track olive, alley and path lighter. Buildings: cottages red, better houses yellow, boat sheds blue, fish store cyan, byre and barns purple, stores orange, privies grey](grown.png)

### (b) The counts

The example as a graph:
- 32 nodes (5 ends, 22 bends, 5 meetings), 32 edges and 39 buildings;
- **one closed loop**: the block of cottages between the shore lane, the cottage alley and the back way.

Read again by the check, every one of its own 32 node pieces is found. One building of the 39 hangs on a different way
when read again; it stands between two.

Growing: seeds 1 to 15 gave **4 plans kept, 11 thrown away**. Every throw is an open way-end where no piece of its
kind fits without crowding what is laid.

| plan | nodes | way | buildings | cottages / better houses / boat sheds | loops | pieces not in the example |
|---|---|---|---|---|---|---|
| hand-made | 32 | 452 m | 39 | 15 / 3 / 4 | 1 | 0 of 32 |
| seed 6 | 31 | 558 m | 33 | 18 / 0 / 3 | 0 | **0** of 31 nodes, 0 of 33 buildings |
| seed 8 | 36 | 573 m | 27 | 12 / 0 / 5 | 0 | **0** of 36, 0 of 27 |
| seed 14 | 32 | 507 m | 28 | 16 / 0 / 2 | 0 | **0** of 32, 0 of 28 |
| seed 15 | 39 | 632 m | 45 | 22 / 0 / 2 | 0 | **0** of 39, 0 of 45 |

(A first version of the grower let a short end double back beside its own way. The check found it on seed 10 as a
piece the example has not got: a straight path node with an end beside it. The grower now keeps an end clear of the
ways at its own node too.)

**Are any two alike?** No. Of one plan's buildings, only 2 to 9% have a building of the same use within 4 m in another
plan, all grown from the same landing at the same bearing. Each grown plan shares 3 to 7% with the hand-made one.

**What the buildings did:**
- **Better houses: none in any grown plan.** The three better houses hang on the zig-zag path's nodes, which a grown
  plan reached once in four. That one try lay across a way.
- **Too many privies:** 26 privies in four plans against the example's 4. A privy's piece is a common bend of the
  alley.
- **Cottages:** 68 laid of 123 tried. 49 would have hung on another way, the rest overlapped.

### (c) The best fitted to fjord island 2's second inlet

![Seed 14 fitted to fjord island 2's second inlet (left) and the hand-made village fitted the same way (right): hillshade with 1 m and 5 m contours, water blue](fitted.png)

| plan on island 2's inlet | buildings | pads cut or filled past 0.5 m | deepest fill | ways steeper than their kind | landing | cost (turned and moved, then nudged) |
|---|---|---|---|---|---|---|
| seed 6 | 33 | 1 (2 before nudging) | 1.11 m (2.42) | 0 | 1.0 m up, at the water | 144, then 67 |
| seed 8 | 27 | 1 | 0.86 m | 0 | 0.9 m up, 4 m off | 25, then 22 |
| **seed 14** | 28 | **0** | 0.35 m | 0 | 1.8 m up, 7 m off | 29, then 12 |
| seed 15 | 45 | 6 | 4.15 m | 0 | 1.1 m up, 10 m off | 379, then 70 |
| the hand-made plan itself | 39 | 2 | 0.59 m | 0 | 1.6 m up, 6 m off | 63, then 63 |
| #1120's rule-made village (its README) | 19 pads | 0 | 0.38 m | 0 (1 in 6.6 at worst) | on the delta's front | - |

- **The cost and nudging are strong.** The best grown plan (seed 14) sits the ground as well as #1120's rule-made
  village: no pad past 0.5 m, its deepest fill 0.35 m against #1120's 0.38 m. The nudges halved the cost of three
  plans, and no piece left the example's within 10 degrees (one or two buildings came to hang on the neighbouring way).
- **The fit took the inlet's stream for the shore.** Both plans' landings are on the stream in the middle of the delta,
  not on the fjord. Their ways cross the stream. #1120 learned the same: a landing must be on the open sea.

## The verdict: **don't** (not in this form)

The grammar does what it promises. Every grown plan is made only of the example's pieces (0 not found, checked
independently), no two are alike, and a cost fits them to new ground as well as #1120's maker.

But the plans don't read as the same people's village. They read as a few lanes straggling 150 to 250 m with houses
strung along them, where the hand-made village is a tight block of cottages behind the shore lane. The pieces are
local, and what makes the fjord village a village is not:
- **The one closed loop.** The cottage block between the shore lane, the cottage alley and the back way is a loop. In
  this simplest form nothing ever closes a loop, so no grown plan has a block (Merrell's "hard case", 26:20).
- **The rare pieces.** The better houses on their terraces up the zig-zag come from three nodes of 32. A random growth
  seldom reaches them, so no grown plan has them, while the common pieces (privies on alley bends) multiply.
- **The landing.** The cost alone put it on a stream.

Mending these is Merrell's full method, not a small step:
- closing loops by joining two open ends (and solving edge lengths and angles together so they meet);
- weighting the pieces to the example's counts;
- a landing on the open water.

#1120's rule maker already lays a believable village on new ground for each biome's few rules. So the grammar is not
worth taking for #1120 now. It may be worth trying again for one thing: dressing a rule-made village's clusters (the
yards, privies and lean-tos round each cottage) from the example, where pieces are local by nature.

## What a Unity builder would still have to do

Nothing, unless the curator wants to see a grown plan in play. The plain half already says the plans don't read as a
village, and that is visible on the plan. If wanted: lay seed 14's fitted plan through `FjordVillage.Settlement` on
fjord island 2 and walk it.

## Not done, or unsure

- **Merrell's own method** solves edge lengths and angles together and grows by swapping parts with the same boundary
  in parallel. Here each new edge's length is drawn from the example's lengths and thrown away if it crowds. The
  angles are exactly the example's. A fuller version might grow longer chains less and close loops.
- **Pieces may be turned as a whole.** With bearings kept (Merrell's edges keep their directions), each grown plan
  would keep the example's bearings, which on a new ground would fit worse.
- **The plans are on paper.** Meadows, yards, plots, works and racks are not grown, only ways and buildings.
- **"Alike" is a crude count** (a building of the same use within 4 m, all grown from one place and bearing).
