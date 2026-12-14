# Cliffs as they form: the forest island's sea cliffs and the rock behind its fall (C184)

The user's wish (2026-12-13): "For Forest island, let's use this as the first place we get cliffs right. Think about
hydrologic models and how cliffs really form. We should support overhangs, so height maps are complicated."

This study says how real basalt sea cliffs come to look as they do, what the papers on making terrain offer, and the
model this game takes: the forest island's cliff zone is cut once, when the island is made, by the sea, the falling
rock, the rain and the frost, and kept as a signed distance beside the height map so it can hold notches, overhangs,
caves and the hollow behind the fall. Part two (C185) draws it and makes it solid.

## How real basalt cliffs form

The forest island is a volcanic island in a wet climate, so its coast is stacked lava: the nearest real places are the
Faroes (Enniberg, Vestmanna), south Iceland (Reynisfjara, Dyrhólaey), Staffa and Fingal's Cave, the Giant's Causeway,
and Kauaʻi's Nā Pali. For the rock behind a fall, Seljalandsfoss and Svartifoss.

- **Beds.** A lava plateau is built of flows a few metres to tens of metres thick, one on another, each cooled from its
  top and bottom. A thick flow cools into a **colonnade** of upright columns (0.5 to 1.5 m across, Staffa's and the
  Causeway's) under an **entablature** of thin crooked columns (Long and Wood 1986). Its top is broken, bubbly
  **scoria**; between flows lie red weathered soil (**bole**) and **tuff** (ash). Massive **sheeted** flows break into
  slabs. The hard beds are colonnade, entablature and sheeted lava; scoria, bole and tuff are weak, and hold water.
- **The sea's notch.** Waves cut hardest a little above the still water, where they break and throw stones
  (Sunamura 1992, *Geomorphology of Rocky Coasts*: the cut goes as the waves' force over the rock's strength, and is
  nothing below a threshold). A notch grows until the rock over it hangs too far, then the rock falls along its joints.
  The face goes back by the notch-and-fall cycle; where the face faces the weather it goes back fastest.
- **Falls along joints.** Basalt falls a column or a slab at a time, so a cliff's face is the joints' face: upright in
  colonnade, flat ledges where a hard bed holds out over a soft one, a soft bed's band set back. Columns barely hang over
  a notch (they have nothing holding them side by side); a massive sheet can reach out metres (Faroese overhangs,
  Dyrhólaey's arch).
- **Blocks and talus.** What falls lies at the foot: big blocks first, then a cone of talus at its angle of rest (about
  34 degrees). It guards the foot from the waves until they wear it away, so a face with a fresh fall goes back
  slower for a while.
- **The platform.** As the face retreats the sea leaves a **wave-cut platform**, a bench at about low water running out
  from the foot (Trenhaile 1987), with the fallen blocks on it.
- **Caves, arches and stacks.** The sea finds a weakness: a fault's crushed rock, a soft dyke's edge. It cuts a cave
  there; two caves through a headland, or a cave through a **dyke** (an upright wall of harder rock cutting the beds)
  left standing out, make an arch; an arch's roof falls and leaves a stack (Dyrhólaey, Reynisdrangar).
- **Rain, gullies and the top.** Water from the land above runs to the lip in valleys; where much runs over, it cuts a
  gully back into the face (stream power, erosion going as the drained area's power times the slope). Frost breaks the
  top few metres to a rougher, set-back edge, and water seeping out of a soft bed under a hard one saps it from behind.
- **The recess behind a fall.** A fall over a hard cap on soft beds wears the soft beds back faster than the cap,
  from the plunge pool's spray and its churn, so the cap hangs out over a hollow (Seljalandsfoss, which you can walk
  behind, and Svartifoss's columns over its alcove). The fall retreats when the cap, undercut far enough, breaks off
  (Lamb and Dietrich 2009, for basalt falls retreating by toppling blocks).

Pictures of these places: Wikimedia Commons' pages "Fingal's Cave", "Giant's Causeway", "Dyrhólaey", "Reynisfjara",
"Seljalandsfoss" and "Svartifoss". They are not copied here (their licences would have to travel with them).

## The papers

- **Peytavie, Galin, Grosjean and Mérillou 2009, "Arches: a framework for modeling complex terrains"**. The ground as a
  grid of columns, each a stack of material layers (bedrock, rock, sand, air), so a column can hold an overhang or a
  cave; erosion and falling move material between stacks. The idea we take, turned on its side.
- **Génevaux, Galin, Guérin, Peytavie and Benes 2013, "Terrain generation using procedural models based on
  hydrology"**. Rivers laid first, the land fitted to them; the drained area decides a river's size. We take the drained
  area from the island's own ground instead (the island is already made).
- **Cordonnier, Braun, Cani, Benes, Galin, Peytavie and Guérin 2016, "Large scale terrain generation from tectonic uplift
  and fluvial erosion"**. The stream power law (erosion as area to a power times slope) run to a steady state. We use it
  for the gullies and the fall's power.
- **Cordonnier, Cani, Benes, Braun and Galin 2018, "Sculpting mountains: interactive terrain modeling based on
  subsurface geology"**. Rock layers of different hardness under the ground, eroded at different rates, so hard beds
  stand as ledges. Our beds are this.
- **Paris, Galin, Peytavie, Guérin and Gain 2019, "Terrain amplification with implicit 3D features"**, and **Paris,
  Peytavie, Guérin, Collon and Galin 2020, "Modeling rocky scenery using implicit blocks"**. Arches, caves and
  overhangs added to a height map as a signed-distance field, and rock made of blocks split along joints. Our answer to
  "height maps are complicated": the height map stays, and the cliff zone is a signed distance beside it.
- **Galin, Guérin, Peytavie, Cordonnier, Cani, Benes and Gain 2019, "A review of digital terrain modeling"**
  (Eurographics). The map of the field: height maps, layered stacks, voxels, implicit surfaces, and which can hold an
  overhang.
- **Schott, Paris, Lucas, Galin and Peytavie 2023, "Large-scale terrain authoring through interactive erosion
  simulation"**. Stream power on the GPU, interactively. A reach for later; the forest island needs one run.

## The approach

**One run when the island is made, not a field drawn by hand.** The island's ground is already a height map with a
cliff along its weather shore. The cliff zone, a strip about 40 m inland to 70 m out to sea along that shore, is cut
again from a coast that stood 45 m further out, by the processes above, until its face stands where the height map's
does (within a few metres on average, more where the sea found a weakness). Then a second, smaller zone across the
fall's step is cut by the fall alone.

**The cliff as rows** (`CliffFace`). In a frame along the cliff's foot (along it, out to sea, up), each row (half a
metre along, half a metre up) holds how far out the rock reaches. This is Arches' stacks turned on their side: a row
can reach further than the row under it, so an overhang, a notch, a cave and the hollow behind the fall are all just
numbers in a row. Over it, a height grid of the top (the land above, gullied) and one of the floor (the platform and
the talus), and the fallen blocks as rounded boxes.

**The beds** (`CliffBeds`), from the seed: flows of colonnade under entablature, their scoria tops, red bole and tuff
between, and sheeted flows, each with its thickness, hardness and joint spacing, dipping gently. At the fall they are
pinned: a colonnade bench at the pool, soft tuff and scoria over it, a massive sheeted cap at the lip.

**The run** (`ForestCliffs`), each step:

1. the sea cuts each row by the waves' height band, the place's exposure to the weather, the bed's hardness, and a cave
   damp (the deeper a notch, the less wave reaches its back); fallen talus guards the foot;
2. the rock over a notch falls a joint block at a time when it hangs further than its bed holds: columns barely, a
   sheet several metres, frost halving it near the top; side support only from rock of the same hardness; the fall
   snaps the face to the joint planes and adds blocks and talus at the foot;
3. every sixth step the rain: gullies cut back where the island's flow (`IslandFlow`, a priority flood and each cell's
   drained area with more rain on the weather side) reaches the lip, and weathering wears soft beds back where they
   are open and where water seeps from them under a hard bed;
4. the talus and blocks wear.

It stops when the face's middle reaches the height map's face. Then dykes standing out become arches or stacks, the
platform and floor are laid, the gullies cut into the top, and slopes settle. The fall's zone runs the same rows with
the fall's churn in place of the sea until the soft beds are 4 to 6.5 m back under the cap.

**The query** (`ForestCliffs.Distance`): a signed distance, bounded so a ray or a mesher can trust it, the height map's
own ground outside the zones and a blend across their last 8 m so the two meet with no seam.

**Why this and not the others.** A full voxel simulation (cells of rock in 3D) would hold everything but costs memory
and a mesher everywhere; the rows are 2D arrays, hold every shape a sea cliff makes (no cliff has a hole running along
it), and their cut is cheap. A height map with painted relief (C171's) cannot hang over anything. Pure procedural
signed-distance shapes (Paris 2019) look right in one place but say nothing of why the notch is where it is.

## What it gives (seed 1)

![Views](cliffs/views.jpg)

Views: the weather face close at the foot (0, 3), from the sea (1, 2, 4), among the fallen blocks (5), the fall's step
with its curtain (6) and from behind the fall under the cap (7).

![Slices](cliffs/slices.jpg)

Slices across the face: rock dark, the beds' bands, the sea blue. The notch at the waves (0, 4), ledges where hard beds
hold over soft ones (all), an overhang (0, 1, 5), an arch through a dyke (3), and the fall's step (6) with its cap
over the hollow behind the fall.

![Plan](cliffs/plan.jpg)

The face from above along its length: how far the sea took it back.

The numbers (`core/Tests.Landplan/ForestCliffsTests.cs`, `forest-cliffs <folder> [seed]` in `core/Islands`):

- made in about 1.4 s on the PC (the sea's 339 steps and the fall's 10), once an island;
- the face 1,177 m long, its middle 1.4 m inside the height map's face, gone back 52 m where the weather comes from and
  25 m where it is sheltered;
- the notch 6.8 m deep where open, 2 m where sheltered, after the same six steps on a made-up face;
- a hard bed over soft tuff reaching out 7.8 m, over hard rock 2.9 m; columns over a notch at most 0.33 m;
- caves up to 33 m in, two arches or stacks, 1,268 fallen blocks;
- the largest gully drains 14,300 m2 and sets the face back 1.6 m more than its neighbours, the ground over it 9 m lower;
- behind the fall the hollow is 4.9 m deep, the floor on the colonnade bench, 3 m of headroom under the cap;
- at the zone's edges the model's ground within 0.14 m of the height map's.

## What it costs and what is left

1.4 s is too long to make on the game's thread as the island comes near: part two runs it on a worker as the forest
island is made, or keeps it with the island. The seeds 2 to 5 take 1.1 to 1.6 s, each with caves and an arch or stack.
Left for part two: the mesh near the player and a coarser one further off, joined to the ground with no seam; collision
with the same mesh; paint by bed; a walker under an overhang and behind the fall; the bench.
