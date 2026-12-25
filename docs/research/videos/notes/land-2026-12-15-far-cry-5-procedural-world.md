# Procedural World Generation of Ubisoft's Far Cry 5

- **Link:** https://youtu.be/NfizT369g60
- **Channel:** Houdini (SideFX, 148k followers); the speaker is Etienne Carrier, technical artist at Ubisoft Montreal,
  at the Houdini HIVE in Utrecht.
- **Numbers:** 99,600 views, 2,160 likes (2.2% of views, high for an hour-long talk), 71 comments, 66 min, 2018-06-19.
  The same talk at GDC (https://youtu.be/JBp8zvLVsgg) has 65,500 views and 1,390 likes; this one was taken for its
  larger audience.
- **Why picked:** the curator named land and asked for a different channel and question from the last land note
  (Josh's Channel, mountain shapes). The last note kept Far Cry 5's talk for a later run. It is a studio's own talk on
  what sits on the shape: cliffs as rock over the slope, the ground's colour, and plants placed by the terrain's
  numbers. Also seen: Frostbite's terrain tools (27k), Ghost Recon Wildlands' terrain (a 47k re-upload), Far Cry 4's
  virtual texturing (29k, a rendering talk, too far from us).
- **Tags:** cliffs, rocks, ground-layers, plant-colour

## What it teaches

- **One pipeline, rebuilt every night (3:00 to 7:00).** The terrain changed for two and a half years, so hand-painted
  forests kept going wrong. Every tool (fresh water, cliffs, biomes, roads, fences, power lines, fog density, the world
  map) reads the terrain and the masks the tools before it wrote. Build machines bake the world, one 64 m sector at a
  time and always the same for the same input. A change of height is followed by the cliffs and woods the next
  morning.
- **Cliffs as a rock skin over the slope (20:45 to 27:10).** Keep the terrain's faces steeper than a threshold, remesh
  them evenly, and slice them into **strata** of random thickness at a dip angle the artist paints in four presets.
  Straight strata look false, so a coarse, chunky noise splits the face into two groups, and each group is sliced with
  its own seed, which breaks the lines. Each stratum is pushed out by its own thickness and displaced, then cut into a
  mesh per sector. The rock begins where the player can no longer walk, so it is also a sign.
- **The cliff's colour stays on the ground and runs down it (27:20 to 30:15).** The cliffs are drawn with the
  terrain's own shader, so the cliff mask and each stratum's id are baked down onto the terrain. A tint per stratum
  stays visible on the land even when the mesh is too far to be loaded. Points scattered on the face **flow down the
  slope** like water and leave an erosion streak that keeps the stratum's colour, with fallen rocks along it. Two
  cliff textures are mixed by noise. Ledges facing up with open sky above get trees.
- **The terrain's "abiotic" maps (31:50 to 33:30).** From the heights: occlusion, a flow map (how much water passes),
  slope, curvature, **illumination** (how much sun a face gets), height, and a wind map that bends around hills.
  Everything after reads these.
- **Species compete for ground (33:40 to 38:20).** A main biome splits itself into forest and grass sub-biomes by
  those maps, so the large patterns follow the land. Each species has a **viability**: its liked ranges of each map,
  each with a power, multiplied together, plus noise warped by the terrain's normal and minus the exclusion masks of
  roads, water and cliffs. Where two species meet, the higher viability wins within its radius. A priority with its
  own smaller radius lets bushes and grass stand under trees.
- **Tree size from viability and age (41:30 to 45:00).** A species has several sizes (a 50 m conifer, 40, 30...) laid
  on bands of viability, each allowed a little scale to hide the steps. An **age**, a signed distance from the stand's
  edge, makes the young, short trees and an edge species grow at the border, the tallest in the heart, and a little
  young regrowth inside. Density from a ramp by size, age, or the sun's exposure (46:15: the shaded face thinner and
  shorter).
- **Each grass tuft tinted from a ramp (46:40 to 47:40)**, for example the distance to water. Grass leans toward water
  (the bank's slope) and wheat along the wind map (47:50 to 49:50).
- **Plants change the ground under them (50:20 to 55:30).** From the laid trees, back onto the terrain: roots lift the
  ground a metre, needles turn the ground's texture, a tint is laid round the trunk, and a mask lets cones, branches
  and forest rocks gather by those trees. A humidity tint, an average grey that darkens or lightens, varies dry brown
  to lush green and is passed on to the grass (56:30 to 58:30). About 600,000 things on a square kilometre.
- **Lessons (59:00 to 62:00).** Keep a forest only as dense as the gameplay allows. Listen to users: artists preferred
  to cut riverbeds by hand. Automate only what is worth it.

## Against ours

Ours: the made islands' ground and its look (`Scripts/IslandMaker/`, `MadeIslands/Growth.cs`, `Land/Shaders/Land.shader`),
the ground's layers (`LandPlan/GroundLayers.cs`), the rocks (`LandPlan/IslandRocks.cs`), the forest island's cliffs
(`LandPlan/ForestCliffs.cs`, `docs/design/studies/cliffs.md`), a cliff's relief (`IslandMaker/CliffRelief.cs`, C171).

- **Ahead (how cliffs are made):** the forest island's sea cliffs are cut by a model of the sea, rockfall, rain and
  frost on beds of different hardness, with notches, overhangs, caves, arches and a hollow behind the fall
  (C184 and C185). Far Cry 5's rock is a slope threshold with sliced bands on it, and its talk says nothing of why a
  ledge is where it is. `CliffRelief` also has joints, clefts and fallen blocks per rock kind.
- **Ahead (one world from the seed):** the whole pipeline's point, that the terrain can change and everything follows it,
  is how our islands already work: every plant, rock and ground layer is worked out from the island's shape and seed
  (D2) on a worker, in tiles that come out the same in any order (`Growth`'s 64 m tiles, like their 64 m sectors).
- **Level (the ground's maps):** `GroundLayers` works out lush hollows, dry ridges, the weather side and the lee, the
  heights and worn spots, and `Growth` thins and shortens trees by exposure, height, slope and the shore. These are
  Far Cry's curvature, wind and height maps under other names. The grass takes the ground's look and grain (F42) as
  theirs takes the terrain's tint, and a forest's floor gets leaf litter (`_Litter`, L14), as theirs gets needles.
- **Level (scree at the foot):** `IslandRocks` lays scree, boulders, columns and blocks at the foot of steep ground,
  in the biome's stone (F39).
- **Behind (a wood's edge):** a made island's canopy tree is tapered only toward the sea (the last 40 m) and on
  exposed, high or steep ground. Where a wood meets grass, a field, a way or a clearing it stops at full height, like a
  wall. Far Cry's age field grades every edge. The forest island's `ForestTrees` has edge resin trees by the shore,
  but no inland grading either. Experiment #1148.
- **Behind (the cliffs' beds and what runs off them):** on made islands a cliff's bands are `CliffGrain`'s noise in
  `y`. They are level on average and change from one face to the next, so a headland's two faces don't share a bed,
  and nothing tilts. The ground under the face takes no colour from it. Far Cry's tilted, broken strata and their
  stain flowing down the slope tie a coast together and point to where the rock fell from. Experiment #1149.
- **Behind, already filed (a place's plant colour and the sun's side):** illumination as an input to density and
  tint is the one map we lack. It is added as a comment on #1123 (a plant's green from where it stands), not filed
  again.
- **Not for us:** competing species by viability with radii and priorities. Our `Growth` gives each biome a few roles
  (canopy, undergrowth, ground, shore, hedge, grass) and is rule-based and cheap, and a crew sails past most
  islands. The large forest and grass split by the land is the part worth having, and our maps already make it.
  Roots that lift the ground and wind-bent wheat are below what a crew sees from the deck. Power lines and fences have
  no use here.

## Experiments

- #1148: a made island's woods graded at their inland edges, short and young outside, tallest at the heart (S, outside).
- #1149: one tilted set of beds across a made island's cliffs, each its own shade, washed down the slope below as a
  stain (M, Unity).
- A comment on #1123 adds the sun's exposure as an input to a plant's green.
