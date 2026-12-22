# #1207: beaches in the bays, cliffs on the points

**Verdict: take it, the half without the bend.** Putting a made island's beaches in the bays its outline
already has, and its cliffs on its points, does what the question asks at no cost: today 38% of the beaches sit
on a point and 39% of the cliff shore lies in a bay; with the trial 8% and 19%, every island keeps a landing, and
an island takes about a quarter longer to make, once. **Don't** bend the bays into half-hearts: on our rounded islands it cut the land
by 6% (up to 21%), left jagged straight-edged cuts and detached slivers, and three islands lost their landing.

## The question

Issue #1207, after Artifexian's "Coastal Landforms for Fantasy Mapping": would a made island's coast read as real
if its beaches lay in the bays and its rock stood on the points, each beach curved into a half-heart bay in the lee
of its headland? Today `IslandShape` puts the beaches on even bearings round the island from the recipe's first
bearing (with a little jitter), each a fixed `beachArc` wide, and its cliffs on seeded noise by bearing; neither
looks at the shore's own outline.

## What was built

`core/Experiments/E1207/`, its own console program; it reads the core and changes nothing.

- `core/Experiments/E1207/Shore.cs` reads an island's shore: the waterline traced off `IslandShape.Inland`
  (marching squares, the longest loop, walked at even steps with the land on its left), and at each place how far
  it stands out of the chord across its neighbours, 0.45 of the island's radius each way (30 to 150 m), less the
  island's mean. More than 0.06 of that chord out is a **point**, as far in a **bay**, between **straight**. Each
  whole bearing from the middle takes the outermost shore on it (the shore a boat meets).
- `core/Experiments/E1207/IslandShapeTrial.cs` copies `IslandShape`'s natural ground for an island with no grown
  land and no works (the ring, the landforms, beaches, cliffs, reef, sea floor). In the game's mode it is the
  game's ground to the bit: **0.000 m apart** from `IslandShape.Natural` on all 120 islands, and the same landings.
  Two trial modes:
  - **placed:** the bays found (runs of bay, widened to the highest point within a chord either side), biggest
    first, take the recipe's beaches; when there are fewer bays than beaches the rest go to the most hollow
    stretch left. Each beach spans its bay from headland to headland. The cliffs go on the most outstanding
    bearings, as many of them as the game's own cliffs take on that island, so the cliff share is the same. The
    reef's gap follows the first (biggest) bay's beach, as it follows the first beach today.
  - **half-heart:** that, and each bay's outline bent toward a half-heart: tight in the lee of the headland the
    belt wind comes past (`WindBelts.Wind` at the island's place), opening down the coast. Islets (under 60 m) are
    left as the game makes them: they have no bays to read.
- `core/Experiments/E1207/Program.cs` takes 24 islands from each of worlds 1 to 5 (one of each landform and size
  each world rolls, in a seeded order across the world, no grown land), 120 in all, 87 of 60 m or more. Run:
  `dotnet run --project core/Experiments/E1207 -c Release -- <folder> 24`. The whole output is
  `docs/research/experiments/1207-beaches-in-bays/run.txt`.

## What was measured

On the 87 islands of 60 m or more (the 33 islets are the same in every mode). Where on the outline (read once,
from the game's outline):

| | beaches' middles on points / straight / bays | beach shore | cliff shore |
|---|---|---|---|
| the whole shore | 39 / 26 / 36% | | |
| today | **38** / 27 / 35% (165 beaches) | 39 / 25 / 36% | 35 / 26 / **39%** |
| placed | **8** / 11 / 81% (160) | 21 / 21 / 57% | 55 / 26 / **19%** |
| half-heart | 9 / 10 / 81% (160) | 21 / 21 / 57% | 55 / 26 / 19% |

Today's beaches and cliffs fall on the outline as the shore itself does: they do not look at it. Five beaches are
lost in the trial, on islands with more beaches asked for than room left between bays.

**Landings** (`IslandCheck.Landings` on the trial's ground): today 321 (3.7 an island); placed 368 (4.2), **no
island without one**; half-heart 375, but three islands with none.

**Those three, and a fault in the landing check.** On each, 119 of the 120 rays the check casts are landable: the
check (`IslandCheck.Landings`) bridges a single unlandable ray inside a run of landable ones, so when every
unlandable ray stands alone no run ever begins, and it gives no landing at all. The game's own islands never show
it, since one would be rolled again; a real task that changes beaches or shallows should fix it first.

**The half-heart's bend**: bay depth over width 0.14 as found, 0.15 bent (median 0.11 to 0.12); land down 6.0% on
average, 21% at worst.

**Cost** (the heights of an island's grid, 241 x 241, the processor's time, the best of two runs of 250 ms or
more): today 29.2 ms an island; placed 20.7 ms (the cliff's noise by bearing becomes a lookup), plus 15.8 ms once
to read the shore and find the bays: 36.5 ms, a quarter more, paid once an island. Half-heart 22.7 ms plus the
same.

## The pictures

Each row one island, north up, the belt wind's way the white arrow in its corner (`pictures.txt` names each).
Columns: the shore read (red points, blue bays, grey straight; today's beaches' middles yellow), today, placed,
half-heart.

- `docs/research/experiments/1207-beaches-in-bays/plan-1.png`: a thorn-scrub dome, a risen-reef caldera, a
  cloud-jungle ridge (half-heart at its worst: jagged straight cuts), and a salt-pan crescent (today's one beach on
  the tip of a horn; placed, in the crescent's bite).
- `docs/research/experiments/1207-beaches-in-bays/plan-2.png`: a moor mesa (cliffs on its many small points draw
  more of the sea floor's dark rays), a green downs (its one beach from the east point to the south-west bay), an
  organ-pipe spires island (its beaches off the north and south tips, into the east and west bays), and a twin
  island in two lobes (the half-heart cuts one lobe hard).
- `docs/research/experiments/1207-beaches-in-bays/plan-3.png`: a mangrove shelf, a downs, glass dunes, and palm
  twins: the reading takes the longest shore only, so a twin's second lobe is not read (the real task must read
  every loop).
- `docs/research/experiments/1207-beaches-in-bays/close.png`: two at 400 pixels, today, placed, half-heart. The
  half-heart's straight cut off the north-east of the first and the sliver it leaves are the bend's fault.

## How it went

1. A true log spiral from the updrift headland (pitch 0.3 to 0.6, as the issue asks), cutting the outline to it:
   bays half as deep as wide, the land down 41%, islands cut in two.
2. The spiral squashed to a depth of a fifth to a third of the bay's width and laid as the new outline: the
   original shore beyond the chord was cut away, leaving straight chords and faceted islands.
3. The shore moved landward only where a half-heart profile (steep in the lee, peak a quarter to two-fifths of
   the way, long and gentle to the downdrift headland) lies behind it, the land behind eased: the bays keep their
   own wiggles, but neighbouring bays pinch their headlands into needles and straight cuts.
4. Islets left alone, the lee eased: what is shown. The placed half has held since the first round.

So the sand and rock follow the outline cheaply; bending the outline into a half-heart needs a shoreline that is
made with its bays in it (the ring's own noise), not cut after.

## The real task

Behind a recipe flag in `IslandShape`, for islands of 60 m or more: read the shore once (as `Shore` does, about 16 ms, but every loop of it, a twin's two lobes),
take the beach bearings and arcs from its bays, biggest first (the reef's gap follows the first), and the cliffs
from its points at the game's cliff share; leave the outline as it is. Before it, fix `IslandCheck.Landings` so a
ring landable but for lone rays is one landing. Then, as the issue asks, look from the sea at 500 m on two
islands in Unity, and redraw the sea floor's slope off a cliff by the distance to it rather than by bearing (the
radial rays off the points). The half-heart bay is not part of it.
