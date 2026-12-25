# D30. Islands are shaped by the people who live there, come in every size, and some are farmed (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. First proposed (the user, 2026-11-23: "Keep the giant city, and add streets, ramps and paths. Definitely want
the reshaping to feel organic. Like someone worked hard to cut this island into a place where cities can be. I want
a nice pastoral island too. Rolling grass hills. Farmland. Also give a wide variety in sizes of islands.")

- **Decision:**
  - **Ways** (`Way`, `WayFinder`): main streets, streets, ramps and paths, found across the ground by the cheapest
    route, where cost grows hard with any grade steeper than the way allows (main street 1 in 12, street 1 in 8,
    ramp 1 in 7, path 1 in 5) and every turn costs, so a way up a hill winds and switches back in long legs as a
    path walked for centuries does; its line is rounded into curves, its levels kept to its grade, and it is cut
    into the ground or banked up, the banks wider the deeper the cut. No cut deeper than 3 m nor fill higher than
    2.5 m: where the grade can't be kept, the way climbs as **steps**. The sea is never filled. Flat ground gets a
    gentle meander from a 40 m noise, so no way is ruler-straight.
  - **The network:** a city gets a main street from its landing to its middle, 3 to 7 streets out from the middle
    and a ring street joining them; a market town the same; a castle a path to the foot of its crag and a ramp up
    it; every other great and major site, and every minor site worth the walk, a path from the nearest way or
    landing. Ways are laid greatest site first, so later paths join earlier ones.
  - **Organic earthworks:** a city's terraces follow the hill's own contours (the land is cut into 2.5 to 4.5 m
    steps of its own height, each step ending in a short steep face, a retaining wall), inside a level core, and its
    rim is ragged, not a circle; a crag's edge is ragged too.
  - **Farmland** (`FieldPatch`): plots of 30 to 60 m by 28 m in rows set at a slant, each its own crop (wheat,
    barley, green crop, ploughed earth, hay, flax), hedgerows along every edge, a ragged patch edge, no fields on
    ground steeper than 3 in 10 or on beaches, and none in a town's clearing. Round every farmstead and market town,
    and on a farmed biome's islands one patch to every 12 ha of land, up to seven.
  - **The pastoral island** (`Green downs`, a new biome): rolling hills (a new landform, `Rolling`), meadow, sheep
    pasture and downland turf, white chalk cliffs, chalk tracks, a mill pond; farmsteads and their fields, windmills,
    orchards, sheepfolds, haystacks, a giant figure cut in the chalk; its great site a **market town amid its
    fields**. Ordinary and near home: on seed 1 the nearest is 13 km from the village, five more within 25 km.
  - **Island sizes** (`IslandScale`), drawn for each square apart from its biome: islets 25 to 60 m across their
    radius (14%), small 60 to 150 m (30%), medium 150 to 300 m (32%), large 300 to 560 m (18%), huge 560 to 900 m
    (6%), nudged by the biome; peaks grow with size. On seed 1: land from 0.13 ha to 240 ha, median 8 ha.
  - **The giant city** stays: one of the five great cities always stands on a sleeping giant, the largest near one
    of the five marks.
- **Why:** an island shaped only by noise looks like nobody lives there; ways that climb as real ways climb and
  terraces that follow the hill make a place look worked. A sea of one size of island is monotonous; islets make
  quick stops and huge islands are a day's walk.
- **Reopen if:** steps appear where a player expects a ramp (then a gentler grade or more room to wind); farmland
  looks like a grid from the crow's nest (more slant, fewer rows); huge islands crowd their neighbours (the squares'
  4 km spacing assumed islands under 2 km).
- **Built by:** `Scripts/IslandMaker/Way.cs`, `Fields.cs`, the earthworks, `IslandMaker.Shape`; the biome and its
  sites; `core/Tests.Islandmaker/WaysTests.cs`; the island tool's `closeup`, `lineup` and `biome`.
