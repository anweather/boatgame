# How I made better foliage than 99% of games

- **Link:** https://youtu.be/GOfttJQ-FGw (read with https://youtu.be/MJ5inx-6uPE, "why do video game trees look so
  bad?", Stylized Station, 512k followers: 185,047 views, 8,257 likes, 5 min, 2023-03-06)
- **Channel:** kodiakwhale (a one-person studio making Starboard, a sailing and base-building game on islands), 8k
  followers
- **Numbers:** 357,791 views, 27,162 likes (7.6%), 996 comments, 4 min, uploaded 2025-07-16
- **Why picked:** the four earlier life notes asked about plants in the wind, fish, flocks and sharks; none asked how
  a tree's crown and a tuft of grass are drawn so they read as leaves, the thing a crew sees most on every island.
  Searches on procedural trees, tree talks and stylized foliage found Houdini and Unreal tool tutorials (16k to 40k),
  Stylized Station's 38-minute foliage breakdown (421k, a hand-modelling course) and these two short ones. This one
  has by far the highest like rate of the lot, shows its result step by step on screen, and is by someone making an
  island sailing game; no note has read either channel. The Stylized Station essay is mostly an advert, but its one
  point, the cost of layered leaf cards, is the warning this video needs beside it, so both are read. This note adds
  a tag to the life area, `tree-crowns`: nothing named how a crown's leaves are shaped and lit.
- **Tags:** tree-crowns, leaves-light, plant-sway

## What it teaches

**Grass lit as the ground (0:38 to 0:50).** Each grass tuft's normals are set to point straight up, so the sun lights
the tuft as it lights the ground under it rather than blade by blade; the tufts are turned, moved and made denser at
random, then a shader takes the colour from a palette by a noise, not from the texture.

**Wind as a scrolling smooth texture (1:10 to 1:30).** A smooth, tiling noise sampled over time both bends the
vertices and adds a little colour, "the illusion of more complex shading"; anything with edges in it looks unnatural.

**Batches by chunk, detail by distance (1:40 to 2:45).** Millions of blades in one batch are cheap but can't change;
the island is cut into chunks so building on one only rebuilds that chunk, and far chunks swap to plainer models.

**The fluffy tree in four steps (2:53 to 3:55).** The Witness's trees are the model: leaf cards of a few scattered
leaves. (1) Each leaf clump's normals point away from the clump's middle, "so that light doesn't bounce around
inside": the clump is lit as one round shape. (2) The clumps don't take their own shadows (it "looks a lot
smoother") but still cast on the ground. (3) The cards are drawn on both sides. (4) Each card fades out as it turns
edge-on to the camera, which takes away the hard edges; too much fade and the tree vanishes. After that, taste: a
darker inside to each clump and a bluish shade on the side away from the sun.

**The cost (Stylized Station, 3:00 to 3:45).** Leaf cards are cheap as shapes but each layer draws the same pixel
again (overdraw), so a dense crown of cards is dear on the graphics card; that is why game trees often look thin.
Its guess for the future is real leaf shapes drawn many at a time, as Ghost of Tsushima does its grass (4:15).

## Against ours

- **Level: grass lit as the ground.** `Grass.shader` lights its shells by the ground's normal plus 1.5 up, which is the
  video's first step; and it takes its colour from the ground's layers, much as the video's palette by noise.
- **Ahead: the wind.** The video's wind is a scrolling noise with no cause; ours is the sail's wind, from calm to
  hurricane, on every palm, tree and blade (`SwayPlan`, `GrassWind.hlsl`; `plant-sway`, level 4 already).
- **Level: grass and trees by chunk and distance.** Our grass is drawn near the view only; the forest by squares and
  the palms by island, each cross-fading whole to plain to distant (`TreeLevels`, F49), much as the video's chunks.
- **Level: a forest clump's normals.** `ForestShapes.Lumpy` already points each lump's normals out from its middle
  plus a little up, the video's first tree step; its vertex colours darken the lump's underside.
- **Ahead: no overdraw.** Our crowns are solid lumps and our fronds solid leaflets, with no cut-out cards, so the cost
  the second video warns of is not ours; a fringe of cards (below) must be measured for it.
- **Behind: a crown's outline and its inside.** Each forest crown is a heap of solid lumps of 6 by 3 corners: against
  the sky its edge is a smooth polygon line with no leaf breaking it, and its forward pass takes the sun's shadow from
  its own clumps, so within the 50 m of shadows a crown has hard dark patches inside. The video's cards at the rim,
  faded edge-on, and its crowns without their own shadow are what would change it. Filed as #1499.
- **Behind: palms lit leaflet by leaflet.** The palms, the trees a crew sees most, do neither of the video's normal
  steps: `PalmShape` builds each leaflet folded and two-sided, lit by its own face (URP's Lit). Near, that glint is
  right; from 50 m on, a crown has no lit side and dark side, only a speckle, and the plain and distant palms keep the
  same light on fewer, broader leaflets. Filed as #1500 (bend the frond normals toward the crown's outward, more with
  distance); it sits beside #1122 (light through the fronds), which it may help.
- **Not for us: palette by noise at random.** The video colours its grass by a noise; ours should come from where a
  plant stands (`plant-colour`, #1123), not more noise.

## Experiments

- #1499: a fringe of leaf cards round the forest crowns' clumps, faded edge-on, and the crowns lit without their own
  shadow (M).
- #1500: palms' frond normals bent toward the crown's outward, more with distance (S).
