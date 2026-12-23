# Terrain Generation (Ari Danesh, GDC 2019)

- **Link:** https://youtu.be/dL67N67YgJg
- **Channel:** Houdini (SideFX's own, 148k followers); the speaker is Ari Danesh, SideFX's lead instructor, who
  designed Houdini's terrain tools.
- **Numbers:** 14,400 views, 276 likes (1.9% of views), 9 comments, 51 min, 2019-04-05.
- **Why picked:** land had the fewest notes (tied at five with seven other themes; next in the table's order after
  today's fire run). The five land notes read mountain shapes without erosion, Far Cry's cliffs and plants, coastal
  landforms, a flank collapse and A Short Hike's walking: none how an artist actually runs erosion to get land that
  looks worn. This is a talk by the maker of a terrain tool used across the industry, from a channel no note has
  read, with a transcript. Its numbers are modest for a GDC talk, but it is a niche tools talk. Also seen: Acerola's
  "Sculpting Terrain With Math" (186k; that channel is read twice already, and it covers fBm basics the Josh note
  read), Fractal Philosophy's tectonic maps (331k, a world map rather than an island), GDC's Path of Exile and
  No Man's Sky world talks.
- **Tags:** ridges-and-valleys, rocks, island-sides

## What it teaches

- **A massing model first, bigger than the result (2:37 to 4:50).** Block the land out with plain shapes (boxes,
  spheres, a painted proxy, a lidar image at its true scale) instead of stacking twenty erosions to make a shape.
  Make it taller and wider than wanted, because erosion set to carry its soil away (the default) eats it; if the soil
  is kept instead it settles as "mashed potatoes" on the ridges. For carved alpine ridges, let the debris leave.
- **Seeding: dirty it up sideways (4:50 to 8:10).** A clean shape eroded is "saran wrap with water dripping on it":
  the water slides off and cuts ugly straight runnels. So first push the ground with a second noise *sideways*, not
  only up and down (Houdini's "distort by layer", a domain warp). The creases and dull hollows it folds in don't look
  like erosion themselves, but they steer the rain into unique shapes later. A cornered (Manhattan) noise gives crisp
  creases.
- **Lobing: coarse erosion with the relief stretched (8:14 to 12:05).** Erode first at low resolution (1k grid,
  every other cell, about a second a frame) with heavy rain, high cut angles and high sediment capacity, to cut the
  big scars that make one mountain read as three lobes of one ridge. Stretch the heights up for this pass so the
  slopes are steep enough to cut deep grooves, then press them back down; add a second layer of higher ground for the
  peaks and repeat. Not physical, he says, but it works.
- **Resample and erode again, twice (12:05 to 16:10).** Real ranges show three scales: the big lobes, the ravines
  with their fans and log-jam deposits, and the fine feathering. So resample two to three times, add a little more
  shape and seeding, erode; resample once more and erode with no new noise for the feathering. A mud ridge part way
  down a flank is real: forest hides it (he saw it on burnt hills).
- **Paths come out lumpy (16:10 to 17:40).** Erosion looks good from far but a walked or driven path is bumpy; a
  game's 0.25 m step rule stops a jeep. Mask where slope and curvature are both low (where paths would be) and blur.
- **Masks on everything, rain on one side (21:00 to 22:00).** Rain, its amount, cut angles, sediment and bedrock are
  all maskable, so one side of a mountain can be rained on more than the other and two neighbouring mountains differ.
- **Slump (22:44 to 25:00).** Settling the ground to a steady state: smooth (good under snow) or granular, leaving
  boulders and small lumps.
- **Cut-out (25:00 to 33:00).** A heightfield cut to any outline and extruded with top, side and base groups (floating
  rock islands).
- **Hierarchical scattering (34:26 to 39:20).** Points placed first stay locked (landmark trees put down for
  wayfinding, then the rest filled round them); each kind has a hard radius (its trunk) and a soft one (its canopy);
  rocks round trees and twigs round both, none touching unless allowed; a share per kind (70% mustard, 20% poppies,
  10% violets), kept as point attributes for the engine.
- **Where it was going (39:20 to 46:00).** Machine-learned sketch brushes per region; tile seams between artists'
  tiles, which he hides by keeping rain off the seams; volumes for cliff and cave detail a heightfield can't hold.

## Against ours

Ours: the made islands' ground (`unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs`, plain arithmetic a point,
no grid), the mountain test ground (`IslandMaker/City/Grounds/MountainGround.cs`: droplet rain, talus and a steadying
of steep rock), the forest island's cliffs (C184, stream-power erosion on the cliffs), its trees
(`unity/docs/islands-and-land.md`, the forest island).

- **Behind (no erosion on made islands):** a made island is a landform (dome, ridge, caldera...) with noise lifted
  straight up on it; nothing rains on it, so it has no lobes, ravines or fans at any scale. The only real erosion we
  run is the mountain test ground's, and it is one pass at one resolution. The talk's loop (coarse with the relief
  stretched, then two finer passes) is the cheap way to get all three scales, and a made island, a few km and made
  whole on a worker, can afford a 16 m, 8 m and 4 m grid. Experiment #1543, to be judged beside #1117's ridges grown
  from the summit, which go at the same lack from another side.
- **Behind (noise only lifts):** `Raised`'s noise moves the ground up and down; nothing pushes it sideways, so ridges
  stay straight and flanks even. A domain warp is plain arithmetic a point and fits how `IslandShape` works now, alone
  or as the seeding before #1543. Experiment #1544.
- **Level (masks per side):** the talk rains more on one side; the grown home already has a weather side (wetness,
  ridge toward the weather), and #1301 already asks for it on made islands; the masked rain of #1543 is how #1301
  could be built.
- **Level (slump and scree):** the mountain test ground sheds rock to its angle of repose as talus and steadies
  steep faces; the island rocks lay scree and blocks at the foot of steep ground.
- **Level (scattering):** the forest island already places in an order with spacing: resin trees first and 9 m from
  any, timber 5.5 m apart, the growth under a canopy thinned near a spruce and none at a trunk, palms in groves with
  the old in the middle; no tree, rock or palm is checked against every other kind, but none shows through another.
- **Ahead (paths):** our ways and streets are cut their own beds (`StreetBeds`, `Earthwork`, `Embankment`,
  `TerraceAlong`) rather than blurred from a low-slope mask, so they are smooth by making.
- **Not for us:** tile seams (an island is made whole, never split between artists); machine-learned brushes (land is
  made from numbers and a seed, D26); the cut-out of floating islands; Houdini's heightfield-to-volume plans.

## Experiments

- #1543: coarse-to-fine erosion on a made island (three passes, the first with its heights stretched), against the
  island now and #1117's grown ridges. M.
- #1544: a sideways domain warp of a made island's high ground, alone and as the seeding before #1543. S.
