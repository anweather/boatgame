# Settlements in the world: three ways of making a village, and how they become one

The curator's survey and plan, 2026-12-10, behind D56 (accepted by the user, 2026-12-10). The user's rulings it answers: 2026-12-09 ("start
over": the starting village and, when they resume, the cities are rebuilt on the test grounds' way of building) and
2026-12-10 (the starting island grows; a fjord city too).

## What the player should get

Sailing to an island and finding the villages the user has been approving on the test grounds: houses cut into
their slope, a household's things in the yard, a gate where the path meets the wall, a door to walk through and a
bed inside. Today none of that can be sailed to. It is drawn in an Editor scene only.

## The three ways, as they stand

| | The great cities | The test grounds' villages | The starting village |
|---|---|---|---|
| **Where the plan is made** | `CityLayouts.Lay` on a made island's shape, from its seed and its city kind; streets, plots, quarters, a quay, a wall, a hinterland | one plan type a ground (seven of them, and the fishing quarter), hand-placed with fixed hashes, each reading its own ground by name | today `Village` with `HutPlan`; rebuilt (C149, not merged) as a plain plan handed the village's place and a height function |
| **Ground** | levelled discs, street beds and embankments baked into the island's heights | pads cut and filled with scars and retaining walls (`GroundWorks`), worn ways, cleared and painted ground | today a levelled round and a sand disc; C149: one pad, worn ways and damp ground painted into the island's own ground |
| **Drawn by** | `CityScene`, the kit's meshes by `KitDrawn`, in 64 m tiles with three levels and a skyline from 12 km (D53) | `TestGroundScattered`: the kit's meshes with no walls to stop a body and no distance levels, on a ground shader of its own | today one object a part; C149: the kit's meshes with solid walls, the round huts still by the land's own older kit |
| **Lives** | its own scene, and in the world when made islands are on (off by default) | one Editor scene, not in a build | on the home island, always |
| **Play** | doors, rooms, people, lit windows, two players | none | walk-in huts, beds, the dock and every game piece |
| **Size** | about 43,000 lines | about 25,000 lines | about 2,300, and C149 adds 3,200 |

What they share: the kit (`KitParts`, `KitMesh`, `KitDrawn`, `CityLooks`, the kit's shader). The test grounds and
C149 both stand on it, and it lives inside the paused city's look.

What is built more than once: two building kits (the land's older one and the kit); thatch three ways; earthwork
four ways; a household's furnishing three ways; village plans in ten types; distance levels twice, and not at all on
the test grounds; grass and the ground's shader twice.

## What does not fit together

1. **No test-ground village can be laid anywhere but its own ground.** `FjordVillage` reads `FjordGround.Height`
   by name. The grounds have no seed and no tie to an island's recipe or biome.
2. **The plans share only their drawing.** `VillageDrawing` is the one common type, and it is made at the last
   step, by an adapter a village.
3. **What is drawn cannot be played.** No walls, no doors, no beds, no levels by distance, a test-only shader.
4. **The kit lives in a paused module.** Everything new is built on `KitDrawn` and `CityLooks`, which belong to
   the city's look, whose own work is paused.
5. **The village site the islands already plan is empty.** D28's major site "a small village" has no work and no
   drawer; play only clears the growth round it.
6. **Made islands are off by default,** though the ruling of 2026-11-28 says they are on for everyone. A village
   on a made island is seen by nobody until that is settled.
7. **C149's seam is the nearest thing to the answer,** and it is written for the home island alone: a plain plan
   handed a height function, with two hooks into the land (the pads into the island's heights, the ground map into
   its shader and grass).

## The plan (D56)

One plan type, a ground handed in, a site ground kept exact inside an island, one drawer, one kit. The decision
and its reasons are in `docs/design/adr/0056-one-way-to-make-a-settlement.md`. The order of work:

| Step | What | Who | Proved by |
|---|---|---|---|
| 1 | The grown home island and the starting village on it (the feature "The home island grown") | cloud, PC, Mac | the user's approval of the golden views |
| 2 | **The ground a plan is handed**: the small face, filled by a test ground, the home island and a made island; the village makers read it and no ground by name. No picture moves. | cloud (core) | every village's plan the same, value for value |
| 3 | **The plan type**: `VillageDrawing` becomes the plan every maker gives; the adapters end. No picture moves. | cloud (core) | the same |
| 4 | **The kit in a module of its own**, below the city and the settlements. | PC | the module map's lint, no picture moves |
| 5 | **The drawer**: walls, floors and steps solid, doors and rooms with beds, hearths by the clock, the ground map and the pads handed to any island; the test-ground scene drawn by it. | PC | a body walks a test-ground village and cannot pass a wall; the pictures unchanged |
| 6 | **Distance levels** for a settlement (D53): whole, plain and block by tile, far in the island's far shape. | PC | the bars held for the largest village; the near look unchanged |
| 7 | **The starting village moved onto the drawer.** | PC | no picture moves, every probe passes |
| 8 | **A site ground kept inside an island's shape**: the fjord ground in a fjord island fixed from home (the island sizes study's fjord island), blended with no seam. Core half built (C168): `fjord-island/`. | cloud (core), then PC | a hillshade beside the test ground's; sailing in |
| 9 | **The fjord village in the world.** | PC | the user sails to it |
| 10 | The other villages by biome on made islands; the fjord town; the cities as quarters. | later | |

Steps 2 and 3 touch the files the village rounds are changing, so they wait for a quiet hour on the PC's lane or
are merged the same day they are built. Step 8 touches only the islands' shapes and can start at once.

## What the first counts say (the PC's distance-levels round, 2026-12-10)

Counted in the test-ground scene with every part drawn whole, before any levels:

| | Coastal village | Field village |
|---|---|---|
| The ground | 2.5 million triangles | 2.5 million |
| Plants (hedges, grass, trees: the test ground's own scatter) | 6.8 million | 36.5 million |
| Stones | 1.5 million | 0.9 million |
| Houses | 149,000 | 268,000 |
| Thatch | 244,000 | 610,000 |
| Furniture inside | 438,000 | 400,000 |
| Yard things | 460,000 | 253,000 |

Three things follow for a village in the world:

- **A village takes its dressing from the island, not from its test ground.** The test grounds' grass, hedges, trees
  and stones are a scene's scatter, drawn whole, and cost a hundred times what the houses do. In the world the
  island's own grass, plants and rocks dress the site ground (as the starting village is dressed by the home
  island's); only what the plan itself places (a hedge that is a plot's bound, an orchard, a hedgerow oak) comes
  with the settlement, by the island's batched plant drawing.
- **The houses are within reach of D53's bars and the households are not.** A village's houses and thatch whole are
  about 400,000 to 900,000 triangles against a bar of 150,000; with levels by tile the near tiles hold it. The
  furniture and yard things are more than the houses and must be drawn only near and through an open door.
- **The ground at half a metre is a test scene's ground.** A site ground in an island takes the island's grid (3 m,
  finer only where a pad's edge or a wall's foot needs it), so step 8 must show the earthworks still read at the
  island's grid or say what finer patch they need.

### After the first distance levels (the PC, 2026-12-10)

The test-ground villages now draw by distance: the kit in 40 m cells, whole and fringed to 70 m, bare thatch and no
yard things to 160 m, plain blocks in one draw a cell to 520 m, skyline shapes to 1.6 km, and the furniture inside
only within 22 m (it had been drawn at every distance, up to 1.37 million triangles in the fishing quarter). The
coastal village's kit goes from 1.29 million triangles at any distance to 728,000 at 3 m, 80,000 at 250 m and 9,400
at 1 km, with the near views the same to the pixel and under 1% of pixels moved from 60 to 900 m. So the second
consequence above is answered for the houses and their households: D53's block and far bars are met, the whole bar
(150,000) is not yet at arm's length, and the draws near went up (63 to 222 in the quarter, to be timed on a build).
What is left is on the distance levels' task (C166's issue): the lines set to D53's, furniture by what a doorway
shows, a cell's lines measured from its houses.

## Questions for the user, and their answers (2026-12-10)

The user chose the curator's recommendation on each: yes, with the first village, the fjord village.

1. **Is one hand-made village on several islands acceptable at first,** turned, mirrored and peopled by the seed?
   The curator recommends yes: it is the only way the approved look reaches the world without being judged again.
2. **Are made islands on for everyone?** The ruling of 2026-11-28 says so; the game's setting says no. The
   curator recommends leaving them off until the first village in the world is ready, then turning them on with it.
3. **Where is the first village in the world?** The curator recommends the fjord village, on a fjord island fixed
   from home in the cold band, since the user asked for fjord islands and a fjord town.
