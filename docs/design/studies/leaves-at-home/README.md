# Leaves with a drawn edge, all of home (#1709)

`-cut-leaves` and `-soft-flames` (the huts' hearths only; the gathering fire stays the game's own) are in `-all-new`. Every tree, bush, fern, cane and garden plant one meets
on home is now cut from three sheets of pictures. Three strangers told nothing chose the new picture in all six pairs.

| Look at (left before, right now; morning, noon, dusk, rain clouds) | |
|---|---|
| `path.jpg`, `grove.jpg`, `old-wood.jpg`, `wood-edge.jpg`, `taro.jpg` | the path up, the breadfruit grove, inside the old wood, its edge, the taro gardens |
| `hill-from-the-sea.jpg`, `hill-1-km-and-3-km.jpg` | the wooded hill from 300 m, 1 km and 3 km |
| `under-the-big-tree.jpg`, `village-garden.jpg` | the flame tree from the path and from under it; the village's taro and bananas |

"Rain" is the sky of a wet afternoon: this bench draws no falling drops and no wet leaves.

## What changed

- **Three sheets** (`Kit/SprayPaint.cs`, `SprayPaintGreens.cs`, `SprayPaintShore.cs`), eight pictures each, 2.8 MB each on the card, painted and packed on workers as the game starts.
- **A crown** is a fan of a few sprays at the end of each bough: sky between the boughs, dark within, lit at the rim. A hill tree is 570 triangles where it was 3,950, a breadfruit 1,040 where it was 3,410.
- **Far off** a tree is five sprays of the same picture in place of three lumps, so its colour and edge no longer change as one walks: 12 triangles where there were 32 to 82.
- **Dusk:** the darkness of a crown's heart is the sun's; with the sun low the sky's light comes in and through, by the land's own sums (`LeafLight.hlsl`).
- **Wind:** a bough with all that hangs on it, then the spray, then the leaves within it.
- **Taro** differs leaf from leaf in tone, side and size; the flame tree's boughs end in leaf; a spray seen edge on thins away sooner.
- **Low detail** keeps every plant as it was. It is read once, as the game starts; the cut shader is then never asked for.

## What it costs, by count (`pixels.py`: trunks, stems and leaves on a 1920 x 1080 picture; not a timing)

| | Triangles | Layers over a pixel | Pixels worked out, by blocks of four |
|---|---|---|---|
| path up | 661,000, now 397,000 | 5.8, now 8.4 | 2.76 M, now 3.31 M |
| grove | 150,000, now 67,000 | 4.1, now 5.0 | 2.60 M, now 3.38 M |
| old wood | 713,000, now 415,000 | 8.4, now 11.9 | 5.78 M, now 6.16 M |
| wood's edge | 835,000, now 457,000 | 8.8, now 11.6 | 4.62 M, now 5.29 M |
| taro gardens | 73,000, now 47,000 | 2.9, now 3.7 | 2.60 M, now 3.31 M |
| hill from 300 m | 588,000, now 438,000 | 9.4, now 12.0 | 0.64 M, now 0.88 M |
| hill from 1 km | 484,000, now 361,000 | 7.5, now 9.4 | 0.27 M, now 0.38 M |

- The old wood came to 10.2 M at first. It fell by drawing the nearest squares first (`IslandPlantStand`), cutting the cards closer, and going to the far crown at 90 to 100 m in place of 130 to 210 m.
- "Now" counts that order and "before" does not: the old plants would gain from it too. It helps only where the card can turn a hidden pixel away before working it out, which a cut edge can hinder.
- **So the hill from the sea is fewer triangles but some 40% more pixels: not "no dearer" by that count.**

**For the Mac and the PC to time,** with and without `-cut-leaves`, 1920 x 1080, noon, seed 1, `-home-planted`: the old wood at the stream (the bench's `wood`), the wood's edge (`woodway`), the grove (`grove`), and
300 m off the dock looking at the hill. First number wanted: the old wood on the Mac.

## What strangers said

| | Before | Now |
|---|---|---|
| path | "torn scraps of pale paper floating off the branches", "plastic aquarium plants" | "it looks like a place" |
| grove | "dark solid lumps with folded-paper leaves stuck on" | "lobed leaves make it breadfruit at once" |
| old wood | "dark green discs like lily pads or umbrellas" | "feels shady and alive"; the bamboo "like woven matting" |
| taro | "plastic guitar picks or balloons" | "like a real crop" |
| hill from the sea | "model-railway trees", but crisper | softer, chosen narrowly by all three |

They found four faults, mended after they looked and **not shown to strangers again**: a leaf cut off dead straight at its picture's edge, fruit in empty air, crowns lit too evenly, bamboo like matting.

## Not done, or not known

- Nothing here has run in Unity: it compiles for the Editor, Windows and the Mac, and its shader for both cards' languages. The movement in the wind has not been seen.
- **At 3 km** home is drawn as its far shape, which has none of these plants and is unchanged. At 1 km the wood looks slightly thinner than it did, with more ground between the trees.
- **The flame tree at dusk** is dark red now, no longer nearly black, but still dim seen from the village (`under-the-big-tree.jpg`).
- The plants a storm strips, the spider lilies, the orchids, the vines, the palms and the grass are as they were. Strangers named the lilies ("paper cut-outs"), the palms ("near-black") and the waterfall ("a white stick").
- A few middle-distance plants have more triangles than before (banana, frangipani); the totals above hold them.
- The other islands share the buttress tree, tree fern, bamboo, banana, taro and hibiscus shapes, and the shore's trees; brief 307's branch draws its own for some of them, and both branches change `IslandPlantStand.cs`.

Draw them again: `node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --leaf 1 --hour 12 --eyes path60,grove,wood,woodway,gardens,sea300 [--cut-leaves] [--laid <kept>]`, then `python3 pixels.py <kept>`; the
village: `node tools/kit-bench/scenes.mjs docs/design/studies/leaves-at-home/views.json <folder> [--cut-leaves]`.
