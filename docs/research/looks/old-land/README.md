# Every island shaped by thousands of years of water (#1770, briefs 544 and 557)

Before anything is laid on an island its hills are worn by water, behind one switch, **`-old-land`, off**. This is the second round: the tops, the lakes, the valleys' floors, the coast, the great islands and the cone.
In each picture today is on the left and the new land on the right, in the same light, drawn by the game's own shaders without Unity.

**Look first at** `walk-pines.jpg`, `rust.jpg`, `walk-thorn.jpg`; then `above.jpg` (ten kinds from above) and `great-above.jpg` (six great islands).
The third row of each kind's picture is the view its own footpath leads to.

## Which walk would you rather take?

| Walk | Today | New | I would take |
|---|---|---|---|
| `pines` | 466 m over grass; the view is through birches | 274 m of log steps beside cliffs, a crag ahead all the way, then a headland, a bay and cliffs below | **new, by far** |
| `thorn` | 288 m over a flat top; the view is a flat top | 164 m to a leaning crag, up its back, the whole plain below | **new, by far** |
| `moor` | 389 m through heather to a seat with stones round it | 446 m past two crags and a ring of boulders, to an edge over the bay and its headland | **new, narrowly**: today's top is the prettier spot, the new one has the better view |

That is my eye only; nobody else was asked. No kind seemed worse enough to take out.

## What was wrong, and what a player sees now

1. **The tops.** Low crags of the island's own rock stand on the crests, small wind-bent trees and fallen stones at their feet, heather or gorse between. The footpath ends at the edge from which most of the valleys are seen, with the view kept free of trees and the cairn behind you. *Weakest:* `organ`, whose view is a green slope to the sea, and `moor` as said.
2. **The lakes: 23 today, 2 last round, 62 now** over the same 160 islands. Each has its reason: a bar of rock across a valley, a slide that dammed one, a hollow under the summit. A stream leaves each over its lip.
3. **The low ground.** Valleys have flat floors that widen with the water, a terrace or two beside them and fans where brooks come out. Ground flat enough to build on: **6,306 hectares** (today 6,065, last round 4,711).
4. **The coast.** Bays with beaches lie between headlands with cliffs. On the ten islands pictured about two thirds of the water comes out in a bay and a sixth at a point (`organ` nearly all at a point); on the six great ones four fifths in a bay. **Landings: 899** (today 768).
5. **The great islands** are worn too, the same to the bit in .NET and Mono.
6. **`cone`:** two or three deep gullies on its wet side, its dry side whole.

## Counted

The first two columns are the 160 islands of 20 worlds the first round counted; the last two are 18 great islands of 6 worlds.

| | today | new | great, today | great, new |
|---|---|---|---|---|
| landings | 768 | 899 | 106 | 142 |
| shore one can land on, degrees | 36,231 | 38,211 | 1,362 | 2,412 |
| farmsteads, hamlets, villages | 64 | **63** | 11 | 11 |
| homes | 178 | 186 | 42 | **35** |
| ways, km | 242 | 224 | 107 | 111 |
| views a way leads to | 279 | 275 | 61 | 59 |
| finds at the ways' ends | 219 | 234 | 23 | 21 |
| lakes | 23 | 62 | 0 | 13 |
| streams | 52 | 200 | 150 | 110 |
| ground flatter than 1 in 5, hectares | 6,065 | 6,306 | 5,113 | 5,376 |
| a way's steepest 3 m: middle, one in ten, worst | 0.26, 1.00, 5.69 | 0.23, 0.75, 2.12 | 0.40, 1.13, 2.07 | 0.34, 1.29, 3.11 |
| the footpath to the view, steepest: middle, worst | 0.49, 0.60 | 0.57, 0.60 | 0.58, 0.60 | 0.60, 0.60 |
| the view's height, m | 46 | 42 | 141 | 139 |

- Every island still has a way to a view.
- **On single islands things are lost:** world 12's pine twins (537067568) lose their only farmstead and three of four landings; world 2's great cone (536936368) keeps its village but has 6 homes for 13. About a quarter of the islands count a landing or more fewer, more of them count more.
- The islands are a tenth lower at the top, most of all the low downs.

## The wait, and the same land for everybody

- **The same to the bit** in .NET and Mono on 40 ordinary and 20 great islands, prints of the whole ground. The shore is now read in plain sums too (`OldShore`). A Mac was not tried.
- On Mono, on this cloud machine: **a great island takes 0.37 s more** on average, 18 of 20 within the asked 1 s; **two wet moors go over, 1.3 and 1.5 s**. An ordinary island takes 0.4 s more on average; the slowest, wet palms, 1.6 s. It is on the worker, and a kept island is read as before. The PC was not timed.
- With the switch off every island, home and city of 20 worlds is what it was to the bit (`RaisedTheSameTests`, all 60).
- **The frame was not measured.** More rock, more trees on slopes and up to 34 crags on a great island must be paid for.

## How it works

`IslandMaker/OldLand/`, in order: the shore gets coves and headlands from the seed (`IslandShape.Cove`), so the hills' water runs to the bays by itself; `OldShore` reads it and puts beaches in bays, cliffs on points; the long ages wear the hills (`LongAges`; a great island's from `GreatHills`, a cone's from `YoungGullies`);
`ValleyFloors`, `OldLakes`, `OldOutlets` (any other hollow is filled or cut open to the sea) and `OldTors` shape what is left. The numbers a kind: `OldLandKind`.
The footpath's view: `IslandGrowth.AtTheEdge`; what grows on the tops: `PlantRulesTops`; the rock under the footpath is kept by `CliffsKept.Footpath`, or the cliffs broke it away and its steps hung in the air.

**For the workers of the rivers and brooks (551, 553):** `IValleyLines.ValleyLines` in `LandPlan/IslandSource.cs`, answered by `MadeGround`: a line a stream from its head to the sea, points of x, z and half its breadth in metres from the island's middle. The water drawn is still the first round's; nothing new is drawn.

## What is not right, worst first

1. Not seen in Unity, not walked by a body, the frame not measured.
2. On the pines the last steps pass close under an overhanging block; a body should try it.
3. Small dark pits show in some slopes where the ground is just steep enough for the broken cliffs (`walk-moor.jpg` at 200 m). I did not look whether today's slopes have them as well.
4. The two moors over the second, and the slowest ordinary islands.
5. From the sea `downs`, `bamboo` and `cone` still look much as today.
6. The valley floors' edges on the great cone are too straight from above.

## Proved

`OldLandTests` (16), and the hill lakes', the island cache's, the growth's, the planting's and the broken cliffs' tests pass; `unity-compile`: all 79 assemblies; the lint: no errors. The whole core was not run.

## Home, the cities and the rest

Home, the Valley Island, the cities' islands and the dinosaurs' keep today's land, as do craters, spires, shelves, islands under 60 m in radius or 20 m high, and salt, glass, geode, whale, ice, coral, mangrove, mushroom, bird and giant islands. `home-trial.jpg` is the first round's trial of home.

## Again

```sh
E="dotnet run --project core/Experiments/E1770Old -c Release --"
$E sheet <folder> 1:538247296 [soft=90000 ...]      # islands from above, any dial turned
$E count 1 20 8 on > new.tsv                         # and `off`; `great` after it for the great ones; then counted.py today.tsv -- new.tsv
$E bits 1 5 8 [great]                                # prints of the ground, and the wait
$E cost 1:537853920                                  # the wait, part by part
$E eyes 1 538247296; $E walk 1 538247296 on          # the eyes and the walk, for:
node tools/ashore-bench/bench.mjs draw 1 538247296 out/ --old-land --plants --cliffs --size 1280x720 --eyes "<eye>,<eye>"   # a great island: four eyes at a time
```
