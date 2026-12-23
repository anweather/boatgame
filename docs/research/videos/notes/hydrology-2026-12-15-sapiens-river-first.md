# River Based Terrain Generation (Sapiens Devlog 36), with Locally Generated Procedural Rivers

Two short videos on the same question: how to make rivers from numbers that always run downhill to the sea or a lake.

- **Main:** "River Based Terrain Generation - Sapiens Devlog 36", https://youtu.be/yZHe-2Gg6zA
  - **Channel:** Dave Frampton (majicDave) (34k followers), who makes Sapiens.
  - **Numbers:** 89,700 views, 3,730 likes (4.2%), 410 comments, 16 min, 2019-08-23.
- **Second:** "Locally Generated Procedural Rivers That Always Flow Downhill", https://youtu.be/4Ai_13znvgg
  - **Channel:** Davismk3 (1,880 followers); its technical summary is on GitHub (Davismk3/plate-local-river-generation).
  - **Numbers:** 50,000 views, 5,260 likes (10.5%, very high), 372 comments, 11 min, 2026-06-03.
- **Why picked:** the theme is hydrology, the first run on it. Three searches (procedural rivers, hydraulic erosion,
  water flow in games) gave Sebastian Lague's "Hydraulic Erosion" (994k views) and runevision's erosion filter (97k),
  but erosion belongs with the land runs (which read noise and ridges) and Lague is a channel others will read; the
  two picked are on rivers as a network, from people who built one in a shipped or working game, both well received
  for their size, from channels no note has read. Sapiens says the method; Davismk3 shows the result in play
  (its transcript is mostly a fly-over, so the two together make one reading). Also seen: Artifexian's "How To River"
  (178k, worldbuilding science, a good later `world` run).
- **Tags:** streams

## What it teaches

- **Rivers first, land from them (Sapiens 3:05 to 5:20).** His first rivers were lakes at each low-resolution vertex
  joined by rivers; from far away it was all lakes. He threw that out: put a few points at the bottom of the oceans,
  grow rivers inland from them a step at a time, branching as they go, until they cover the world. Only then make
  height: each point higher the farther it is up its river tree; pick a sea level from that; then add noise on top
  (a "feature scale" slider for how much). Every river can be traced to the sea because the land was built to drain
  into it. The whole network takes half a second on a planet.
- **What it gives play (Sapiens 10:30 to 12:00).** Lakes strung along a river; a river through a dry land makes it
  greener (an oasis), a place to start a tribe; a long river worth following. He notes the risk: a river, a lake,
  another the same, so it needs variety.
- **Local networks, made where you go (Davismk3 0:15 to 3:00).** Each continent (a plate) is its own set of river
  basins; they never cross a mountain range or the sea to another, so the rivers are made one plate at a time, when
  the player comes near, and the cost doesn't grow with the world. Rivers are kept as lines (geometry), cached, and
  cut into each chunk of ground as it loads.
- **Always downhill (Davismk3 3:30 to 6:10).** Rivers join coherently, from the snow to the sea, still downhill over
  long flat stretches and across the seams of his cube planet, where blending the ground once made them run uphill.
  He would like them thin where they rise and wider as tributaries add up.
- **Lakes where water can't get out (Davismk3 7:30 to 8:00).** A local low the rivers can't find a way down from
  becomes a lake, well above sea level, with rivers running into it.

## Against ours

Ours: the island maker's one river (`Scripts/IslandMaker/Gorge.cs`, `Gorge.River`, laid by `IslandMaker.Rivers`),
its lakes (`IslandShape.OwnNatural`), the grown home island's three streams (`unity/docs/islands-and-land.md`, "The
streams"), the forest island's stream and falls (B151), and the valley isle's lake and river cells read from the 5e
game's file (`Scripts/ValleyChem/`).

- **Ahead:** our islands are each their own basin by nature, so Davismk3's chief problem (keeping a planet's rivers
  local) does not arise; each island is made whole on a worker, and `Gorge.River` drains every cell to the sea by a
  priority flood, so our river never sticks in a hollow or runs uphill, by construction, the guarantee both videos
  work for. Our home island's streams are walked down the fall line in valleys shaped round them, with floodplain,
  meanders, a delta and a hanging valley's falls: finer, near the eye, than either video's.
- **Level:** rivers fixed by the seed and the shape (D2), cut into the ground as it is made; ours as works on the
  shape (`RiverWork`), theirs as cached lines cut per chunk.
- **Behind:** a made island has at most one river, of one width (`StreamHalf` 2.5 m), from its highest cell, and only
  on wet islands with a peak of 45 m or more or a gorge site; no tributaries, no widening toward the sea, though the
  flood already knows where every cell drains. Our lakes are only inland ground under sea level (a low pond, no
  outlet), never a high lake where water pools, with a stream in and one out. On screen: a made island seen from a
  hilltop has one line of water, not the branching streams and the odd tarn a wet high island has.
- **Not for us:** Sapiens's sliders for players to shape the world (the world is the seed's). Building the land from
  the rivers (Sapiens's main idea) is a whole new island shape; it goes as a second column beside the ridges grown by
  DLA in #1117 (commented there), not an experiment of its own.

## Experiments

- #1118: streams as a branching network from the flood's drained area, each as wide as its catchment.
- #1119: lakes as hollows filled to their spill point, flat, with an outlet stream.
- A comment on #1117 (ridges by DLA): Sapiens's rivers-first land as the same test's other column.
