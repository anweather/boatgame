# The Most Realistic River Simulation Yet (Devote)

- **Link:** https://youtu.be/NS1FQFzSz4I
- **Channel:** Devote (28,800 followers), a solo developer making Planet Architect, a planet generator in Unity; this
  is one of a six-part series on it.
- **Numbers:** 116,600 views, 7,110 likes (6.1%, high), 252 comments, 9:43, 2025-06-01.
- **Why picked:** hydrology had the fewest notes (four, tied with six others; first in the table's order). The four
  read so far are Sapiens's rivers-first land, GTA VI's river look, the kinds of deltas and how springs work. Searches
  on river flow maps, river networks and step-pool streams gave flow-map tutorials (Ben Cloward 57k, PrismaticaDev
  63k: a shader detail), the SIGGRAPH 2013 hydrology-terrain paper's video (under two minutes, no talk), stream-table
  meander films (no words) and this one: a builder's own breakdown of a river network made from numbers, well liked
  for its views, from a channel no note has read. Its method is lighter than Sapiens's; it was taken for its carve
  and its rain-fed flow, the two parts the earlier notes did not cover. About a minute (5:07 to 6:10) is a sponsor.
- **Tags:** streams, stream-beds

## What it teaches

- **Land and water as two layers (0:14 to 1:20).** The planet's ground and its water are separate meshes, the water
  see-through over the ground so beaches and drowned trenches show; under water the camera is fogged and tinted blue,
  and far mountains fade into the air. Basic, and in the game already.
- **The carve and its power (1:40 to 2:45).** Each river is a spline. The ground near it is cut by a stretched ball:
  height falls with the distance from the river's line raised to a power, and turning that one power changes the
  profile from a narrow notch to a broad trough. The cut is sampled all along the spline, not only at its points.
- **Mouths first (3:20 to 4:10).** Since the seas are made before the rivers, a river could stick in a hollow; so the
  mouths are placed first, only on coasts of chunks that are mostly sea (no great river into a pond), and each river
  is steered toward one.
- **Basins split by mountains (4:10 to 5:00).** Every mouth drains a basin; by nearest mouth alone, a basin spans a
  range, so mouths on the same tectonic plate win and the mountains become the walls between basins.
- **The river as a graph (6:10 to 7:40).** A node every 100 m holds the position, width, depth and speed; the spline
  smooths the path and the values blend between nodes. From a source on a peak it steps to the lowest neighbour
  while steep, then on flatter ground leans toward its mouth and widens its step, since a river on the flat turns
  slowly.
- **Rain-fed flow and tributaries (7:40 to 8:20).** Each node's water is the node above's plus the rain where it
  stands (the planet's rainfall map), and a river that passes close to another merges into it: the drawing of the
  whole graph is a picture of every raindrop finding its way down.
- **Canyons, falls and deltas (8:30 to 9:10).** A river crossing a young range cuts a canyon (with falls); near the
  sea a river sometimes splits into a delta.

## Against ours

Ours: the made island's river (`Gorge.River` and `RiverWork` in `unity/Assets/Boat/Scripts/IslandMaker/Gorge.cs`),
the grown home's streams (`unity/docs/islands-and-land.md`), and the earlier notes' experiments.

- **Ahead:** our river can never stick: `Gorge.River` drains every cell to the sea by a priority flood, so there is no
  mouth to place first and no steering toward it, and an island is its own basin, so there are no basins to split.
  Our gorge (a falls with a gorge cut back behind it, a bridge, B151's ropes and mist) is far beyond his canyon, and
  the home island's streams have floodplain, meanders and a delta he shows only from orbit.
- **Level:** water as its own see-through layer over the ground, fog under water, far land fading into the air; the
  river fixed by the world's seed (D2; his "small chance" of a canyon or a delta is the generator's, never the
  player's).
- **Behind:** a made island's river is one line of one width (#1118 already asks for a network). His flow grows with
  the rain along its way, where #1118 counts only area: commented there, so a windward stream runs larger than a lee
  one. And our cut is one straight-sided trench (`bed + (d - halfWidth) * 0.6`, the same from source to mouth), where
  his one power gives a notch or a trough: on screen ours is a ditch laid on the hillside, not a valley opening
  toward the sea (#1485).
- **Not for us:** a planet's rivers placed from tectonic plates and chunk-wide sea tests (our islands are each made
  whole); his water asset's waves (our sea is our own).

## Experiments

- #1485: the river's cross-section changing down its length, a notch at its head, a broad flat floor with soft
  curved banks toward the sea.
- A comment on #1118 (the branching network): weight each cell's catchment by the rain where it lies, not area alone.
