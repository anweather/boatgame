# Edges of rock that are chipped and worn (brief 697)

**No Unity was here.** Every picture is the game's own shaders on the ashore bench. Nobody has seen this in the game, and no graphics card has timed it.

## In short

1. **The knife edges of great outcrops and of the blocks and split stones between them are gone,** in the light and in the outline, with no triangle added.
2. **Fresh readers chose the new rock 38 times of 40** in the last round. They were AI readers told nothing, not people, and most of those ten places are ones I had tuned on.
3. **It is inside the cost asked for:** at most 4.5% more sums a dot near by, 4% fewer on average over 16 views. That is not because wear is free: the rocks' own form of the shader now leaves out a path lookup no rock needs.
4. **The broken cliffs (656) are not done,** and neither is the cliff city's rock. Why is below.
5. **Lava changes little.** Its edges are the sharpest by intent, and in the forest's shade one hardly sees it.

**Look first at** `2-before-and-now.jpg`, `6-what-is-still-wrong.jpg`, `3-two-to-forty-metres.jpg`.

## How it works

- As a rock is made, each triangle is told its four nearest edges: how far each corner lies from them, how sharply the stone turns there, and how wide that edge may wear (`RockEdges`, `RockEdgesOfOne`).
- Near an edge, a dot knows its own flat face and the planes beyond. The stone there is what lies under all of them, with the meeting worn round and bites broken off. The look is followed in to that stone (`WornEdge.hlsl`). Where it passes over it and out again, nothing is drawn, so the outline is worn too.
- A rubbed edge is paler and loses its lichen. An inner corner is dark, with moss where moss grows.
- **How round:** lava least, then flat-bedded stone, then crumbly, sandstone and granite most; a great rock more than a small one. A narrow face gets narrow wear.
- Stones that were already round (most boulders) have no edges and are told of none.

## The outline (point 2 of the brief)

Cutting the picture's own dots was enough; no triangle was moved. The outline is cut out to 40 m, and not only within 6. Two things follow:

- **The shadow is still the uncut rock's.**
- **Feet and hands meet the uncut rock,** so at a worn edge one may stand up to about a hand's breadth on air.

## What it costs

| | Before | Now |
|---|---|---|
| Sums a dot, 16 views at 2 to 5 m | 2,394 to 2,960 | from 12% fewer to 4.5% more, 4% fewer on average |
| 15 m, 40 m (one view each) | 2,264, 2,413 | 2,183, 2,312 |
| Triangles | | the same |
| On the card, a corner of the near shapes | 72 bytes | 80 |
| Home island (886,992 corners), forest island (309,411) | | 7.1 MB and 2.5 MB more |
| Making the rocks' edges, on the worker | 0 | 490 ms home, 200 ms forest |

- Dots worked out and then thrown away are counted in.
- **Not counted: the depth pass before the picture,** which now has the same cut in it, and what a card loses because a shader that throws dots away cannot hide what is behind it early. Only the PC can say.
- Beyond 41 to 48 m from a square of rocks (128 m wide) its material is the plain one and none of this is compiled in. In a nearer square, a rock past 40 m takes a short way out. At low detail there is none.
- **The making time is the dearest part.** The whole of the rocks took about 1,260 ms at home with this in it. The game's Mono may take two to four times that. While an island is made, 28 bytes a corner more are held, and let go after.
- 683 had pushed no table here, so "before" is 684's branch, counted by the same tool.

## What the readers said

Four fresh AI readers a round, sides mixed. I changed the rock after each round, so there are four rounds and not two.

| Round | New chosen | What they said |
|---|---|---|
| 1 | 17 of 32 | rounder is better, but torn slabs and shards in the sky lose to plain blocks |
| 2 | 31 of 40 | one shard, one thin spike |
| 3 | 27 of 40 | one slit with sky in it |
| 4, as it stands | **38 of 40** | one spike at a peak; three pairs nearly alike |

Nine views of outcrops I had never looked at (four of them in `5-lava-and-places-nobody-tuned.jpg` with the lava) show no hole. The change is milder there, and no reader saw them.

## What is not right, worst first

1. **The broken cliffs are untouched.** Their skin is a grid of small triangles that do not follow the edges, so this way of telling edges does not carry over; their corner has no room either (20 bytes). 656's rock is also not on this branch. I looked at today's cliffs and stopped there.
2. **A spike is left at some peaks** where more than four edges meet (`6-what-is-still-wrong.jpg`, above), and small nibs at other corners.
3. **Dark fold lines** show across one shaded jungle outcrop (the last row of `5-lava-and-places-nobody-tuned.jpg`).
4. **Some blocks stay nearly sharp:** those with narrow faces, because wide wear there tore the rock.
5. Shadow and feet, as said above.
6. The black squiggle on a pale block of the dry plain is an old crack that lies along the face; it was there before.

## Proved, and not

- New: `RockEdgesTests` (eight; among them that the two sides of a seam agree how deep the wear is: 114 of 69,250 places differ by more than 3 cm) and `NearRockCornerTests` (the record lies as Unity lays it).
- `IslandRocksTests` pass with **no kept print moved**; so do `RockFormTests`, `CragBlocksTests`, `RockLichenTests`, `FootMapTests`, `RaisingMadeTests` and `WhatGivesItAwayTests`.
- All 88 assemblies and all 24 shaders compile. The older compiler took one form of the new shader; I stopped its run over all forms after more than ten minutes.
- **Walking past, 24 pictures** (`7-walking-past-24-pictures.jpg`): nothing swims to my eye, and the change from picture to picture that is not steady is 13.98, where it was 14.22.
- **Not run:** the rest of every project, and the near isles' and cities' prints 684 already listed as failing.

## What comes next

1. The PC: time the depth pass and a frame before the dry plain's outcrops, and the making of the home island.
2. The new form of `Land.shader` needs to be in the PC's and the Mac's recording of forms, or its first sight may be a stop.
3. The cliffs: work out the edges from the blocks they are broken into, before the skin is laid over them.
4. If a spike bothers, a fifth edge at such corners, or one triangle to blunt the peak as the rock is made.

## The photographs

The three of 684, from the US National Park Service, credited as its pages do; its robots file allows these pages, and they state no licence beside the picture.

- "Hike the Ledges Trail", NPS / Tim Fenner: https://www.nps.gov/thingstodo/hike-the-ledges-trail.htm
- "8-Mile Loop Trail", NPS Photo / John Zuke: https://www.nps.gov/thingstodo/8-mile-loop-trail.htm
- "Glacial Erratic on the Forest Loop Trail", NPS Photo: https://www.nps.gov/places/glacial-erratic-forest-loop-trail.htm

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 537329568 <folder> --plants --underfoot --size 1000x562 --hour 10 --eyes "stoneOutcrop1:3:200,stoneOutcrop2:3:300"
    BENCH_PLAIN_EDGES=1 node tools/ashore-bench/bench.mjs draw ...     (the same without the wear)
    BENCH_ONLY_ROCKS=1 BENCH_COUNT_THROWN=1 node tools/ashore-bench/bench.mjs draw ... --count landworn     (its cost; with BENCH_PLAIN_EDGES=1, --count land)
