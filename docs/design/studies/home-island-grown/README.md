# The grown home island: how it goes into the game

The curator's plan, 2026-12-10, for the user's ruling of the same day ("the starting island grows",
`docs/work/RULINGS.md`). The shape is the cloud builder's, on the branch `feature/C151-cloud-home-island-grown`
(a ridge of about 300 m west of the village, about 1.65 by 1.1 km, behind a switch that is off). This page is the
inventory of what in the game leans on the home island's shape, size and place, the decisions that follow, and the
tasks in order. The study it follows: `docs/design/studies/island-sizes/README.md`, section 3.

## What the player should get

From the dock, a green ridge with cloud on its top where there was a low hill. The village, the dock, the reef's
gap, the wreck cay and the first sail out are where they were, to the centimetre. Nothing a new player does in the
first ten minutes changes; what changes is that there is somewhere to walk to.

## The five facts that shape the work

1. **The shape's switch moves the island's middle, and twenty systems take the middle to mean "home".** Today the
   plan's `centre` is the island's middle and also home's place (`World.HomeCentre`, 0 by 300). The grown plan's
   middle is about 760 m west of it. The weather cells, the storms, the fog, the chart, the home lane and the
   scripted run all read `IslandPlan.Home(seed).centre` and would move with it. Two meanings share one field; they
   have to be parted before the switch is turned.
2. **The kept ground keeps its heights but not what stands on it.** Palms, beach and inland plants, rocks, the
   reef's coral and the wash-up places are laid on grids and rays counted from the plan's middle. Move the middle
   and every one of them is dealt again, inside the village too; and the cap of 240 palms an island
   (`PalmGroves.Most`) would be spent on the ridge. The grids must stay anchored where they are today.
3. **It is thirty times the land, drawn and made whole.** The ground is one mesh at 3 m (817 by 817 points, about
   1.3 million triangles) drawn whole with shadows from anywhere within 1.6 km of its middle, which is all the time
   a player is at home. Its heights alone take about 2.7 s in .NET; the build runs Mono, about six times slower, and
   a new game starts 650 m from the dock, so the wait would be at the start of every game. The island cache (T124)
   holds only the island maker's islands.
4. **The grown ground's square reaches the wreck cay's.** Four lookups in `Islands` (the height, the plan, the
   solid ground and the ground's part at a place) take whichever island comes first where two squares overlap; the
   place where the game begins is in the overlap.
5. **The ridge has no looks yet.** Trees, the waterfall and the cloud cap are drawn only for the forest island's
   kind (`TallLand`); the game's plant zones (`FloraZones`) read the old peak of 27 m and would call nearly the
   whole ridge a hilltop; nothing draws the new streams or the zones' ground colours.

## Decisions (the curator's, inside the user's ruling; each can be reopened)

- **What is kept exactly is what the ruling names, not the whole old island:** the village's ground and the new
  village's footprint, the landing beach, the dock and its water, the reef's gap and the lane through it, the
  wreck cay and the first crossing, and every lane the game's own runs sail. The old island's three hills, its west
  and south shores and the west half of its reef may change, so the two read as one island (round 3 of the shape).
- **Home's place and the island's middle are two things.** Home's place stays `World.HomeCentre` for everything
  that means "where the game is centred" (weather, storms, fog, the chart's crew, the home lane, the runs). The
  island's middle and its extent are the grown island's own, for everything that means "this island" (the
  hand-over, the far shape, the swell's lee, the breeze, the whirlpools' edge, the colony, the chart's drawing).
- **What stands on the kept ground does not move.** Every grid and ray that places a thing keeps today's anchor,
  so a palm, a rock or a wash-up place inside the kept ground is the same before and after; the tables that hold
  them are compared inside the kept ground with the switch off and on.
- **One shape for every seed.** The home island is hand-shaped, as the valley isle is (D55); the seed moves only
  its small detail. No seed may cut a channel through the land (seed 6 does today).
- **The switch is a builder's flag until the swap, and then it is gone.** It is never a player's setting and never
  differs between two players: when the grown island is the default, the old shape is deleted. During the work it
  is a command-line flag read before the first island is made.
- **Old saves are kept playable by lifting, not by moving.** A save's places are world places and the kept ground
  has not moved. Anything a save holds that is now under new ground (a thing left on the old west beach) is lifted
  onto the ground when the save is loaded. The save notes which shape it was made on.
- **Cost is measured before it is solved.** One task measures making and drawing on a Mono build on both machines
  with the flag on; the next acts on what it finds. The likely answers are named below so the measurer knows what
  to look at, not so anyone builds them unmeasured.
- **The golden views are taken once.** They move for the island and for the new village together, on both
  machines, and only the user approves them.

## The tasks, in order

Each is small, each leaves the game as it was with the flag off, and each is proved before the next starts. The
ids are in the backlog under the feature "The home island grown".

| Step | What | Who | Proved by |
|---|---|---|---|
| 1 | **Home's place named apart from the island's middle.** No behaviour changes. | cloud (core) | every kept number and hash unchanged |
| 2 | **The grown island reads as one island** (round 3 of the shape): the kept ground shrunk to what the ruling names, a skyline with two tops from the dock. | cloud (core) | its tests, its pictures to the user |
| 3 | **The grown plan tells the truth about its size**: its peak, its extent and its shore, reader by reader (the far reach, the swell's lee, the breeze, the whirlpools, the colony, the chart, the plant zones, the bench's reef view). One shape for every seed. | cloud (core) | the core's tests run on a grown world |
| 4 | **What stands on the kept ground stays**: grids and rays anchored as today, the palm cap by area, the wash-up places on the village's shore unchanged. | cloud (core) | the kept tables equal inside the kept ground, flag off and on |
| 5 | **The flag, read early, and overlapping islands chosen by their ground.** | PC | the wrecked start, the landing and the gust's probes with the flag on |
| 6 | **Cost measured** on a Mono build, both machines: the wait at a new game, the worst frame arriving, the frame rate at the village and on the ridge, memory. | PC, then Mac | a table in the task's report |
| 7 | **Cost solved**, as step 6 says. Expected: the ground made in strips on workers and kept in the island cache; the near ground drawn in tiles with their own distance levels; the far ground from the shore, not the middle. | PC | the arrival guard under 16.6 ms, every bench line held on both machines |
| 8 | **The ridge's looks**: the zones' ground colours, the plants by zone (the Mac's flora work), trees on the wet side, the streams' water and a fall, the cloud cap. | Mac | before and after from the dock, the reef's gap and the ridge |
| 9 | **Saves**: the shape noted, things lifted onto the ground on load. | PC | an old save with a thing on the old west beach loads with it on the ground |
| 10 | **The swap**: the grown island the default, the old shape and the flag deleted, the new village (C149) on it, every kept number re-recorded on each machine, the golden views retaken. | PC and Mac | the user's approval of the golden views |

Steps 1 to 4 need no Editor and run in the cloud, two at a time. Step 8 can start as soon as step 5 is in. Step 10
is the only one that moves a golden view.

## What was found leaning on the island (the inventory)

**Reads the plan's middle to mean home** (must read home's place after step 1): the storms and the weather cells,
the fog, the home lane, the chart's crew and its key for home, the open-sea skip, the scripted run's seam scene,
the first flax island.

**Reads the middle and the radius to mean this island** (must be told the truth in step 3): the far reach's tallest
(it takes the peak, still 27), the swell's lee (an ellipse of 190 m, which would sit in the middle of the ridge),
the land and sea breeze (a disc of 118 m), the whirlpools' edge, the birds' colony, the chart's yardstick, the
plant zones' hilltop and dry line, the bench's view under the reef (it would be inside the ridge).

**Laid on grids or rays from the middle** (anchored in step 4): the palm groves and their cap, the beach and
inland plants, the island's rocks and its headland boulders, the shore and garden plants, the reef's coral
patches, the wash-up places and the strewn things' shore, the places kept clear for them.

**Worked out from the village and the dock** (stay put, inside the kept ground): the huts, the fire, the bench and
logs, the gong, the shrine with its bowl and stone, the game post, the mould shelf, the flax rack, the loom, the
mast, the bollards and the bell, the torches, the canoe yard, the resting places, the own rafts' berths, the charm
shelf, the starting wind and the gust, the wreck cay and the forest island (both placed from the dock's head).

**Scales with the ground** (step 6 measures): the ground's mesh and its four collider tiles, the ground's layers,
the sea bed's and the shore's two float maps, the far shape (about 613 by 613 samples), the plants' and palms'
placing over thirty times the land, the reef's coral sampled on the main thread.

**Kept numbers that will move at the swap, and whose they are:** the islands' twenty fingerprints and the tables
of rocks, palms, plants, paths and far triangles (a builder re-records, reviewed); the scripted run's kept numbers
(each machine its own, the curator moves them); the bench's lines (the curator, both machines); the golden views
(the user alone). Certain to move: the home island from the sea, the village from the sea, the village from the
hill. Likely: the grey day, the fog bank, the low sun (it looks west, at the ridge), the wreck island, the palm
and dock views.

## The riskiest unknowns

- The wait at the start of a game on a Mono build; nothing but the heights has been timed.
- The frame rate at the village on the Mac, whose line for the island's view is 18 frames a second today.
- Whether the weather side should be the wet side in the game's own ground layers as it is in the grown shape's
  zones (task F61 settles it for tall islands; the two must agree before step 8).
- The island maker's islands near home: a bigger square for home can move or drop one of them.
