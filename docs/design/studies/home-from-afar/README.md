# Home from afar is the home one knows (#1709, brief 356)

From a few hundred metres home was a green mountain; past the hand-over its far shape was a pale khaki hill under one melted
blanket of green, with no village. Now it is the same island from both.

![noon](pictures/noon-beside.jpg)

Dawn: `pictures/dawn-beside.jpg`; grey: `pictures/grey-beside.jpg`; each picture whole at 1600 x 900 beside them.

## The number

`tools/ashore-bench/alike.py` compares the island itself and its far shape from the same eye: mean colour, colour place by
place, share of leaf, roughness of the outline, how far apart the outlines lie, grain. One number off, 0 the same.
Seed 1, metres from the island's middle:

| Off by | 1.2 km | 1.5 km | 2 km | 3 km | 5 km |
|---|---|---|---|---|---|
| noon, before | 29.6 | 26.2 | 24.6 | 36.6 | 33.3 |
| noon, now | 8.4 | 6.9 | 7.3 | 22.4 | 19.3 |
| dawn, before | 45.8 | 42.3 | 41.5 | 55.0 | 52.6 |
| dawn, now | 11.0 | 9.2 | 7.6 | 14.5 | 12.8 |
| grey, before | 21.9 | 19.1 | 17.8 | 31.3 | 29.0 |
| grey, now | 6.8 | 5.2 | 5.3 | 21.2 | 18.5 |

At 3 and 5 km the island itself is no measure: its trees are not drawn past 2.6 km, so it is bald there and the far shape rightly is not.

## Why the golden view showed khaki, and the bench did not

`docs/golden/mac/home-from-sea.jpg` is the game of before: `tools/views/views.mjs:92` starts the build with `-nothing-new`, where home is not planted, and its far shape
holds its palms and none of its forest. The bench draws the same bald khaki hill from that home (44 off under grey at 2 km). The friends' game has home planted
(`-home-planted`, one of `AllNew`'s parts, set before the scene loads), and its far shape comes by the way mended here; read in the code, not seen in a build.
So the golden view will not show the mend: to see it, take the same eye (`sea:1500,2`) in a build started with `-all-new`.

One hole was found on the way and closed: a game begun far from home kept the bare hill until one came within 3.2 km, for only the raised
island told its woods; now they are worked out on a worker when no island will be raised (`Reach.WoodsAsked`).

## The hand-over

`pictures/hand-over.jpg`: what the game shows from 1.7 to 1.1 km off the dock (2.5 to 2 km from the middle). No jump in colour, outline or
height. One fault found and mended: the waterfall was drawn in the same turn as the fading far shape, and could go out under it.

## The other islands, noon, at 2 km (the hand-over; the forest island hands over at 1.2 to 1.5 km)

| Island | Before | Now |
|---|---|---|
| near village | 32.7 | 25.0 |
| the bone city's | 21.0 | 18.8 |
| pines | 19.7 | 9.6 |
| downs (flax grows there) | 19.2 | 15.4 |
| jungle | 17.2 | 16.1 |
| forest island | 15.9 (17.7 at 1.5 km) | the same |
| mangrove | 2.0 | 1.3 |

`pictures/others.jpg`, at 1.5 km. Two rules mended these: the far ground takes the colour the near shader gives a made island's grass, and palms
stand by themselves, where at a low shore they were a cliff of sand.

**Not mended:**

- The made islands' trees are drawn to 1.5 km only, and the hand-over is at 2 to 2.5 km: past 1.5 km those islands are bald, near shape and far
  (at 1.5 km they are 22 to 29 off). It wants the trees drawn to 2.6 km as home's are, and their crowns on the far shape once planted. That costs triangles on every
  island and wants a graphics card to time it: the curator's to decide.
- The forest island is one dark slab. Single crowns were tried and were worse (tall trees floating over bare earth): taken out.
- The jungle's far paths are broken brown dashes.

## Cost

- Triangles: 160,700, 170,300 before. Corners: 173,500, 85,900 before (about 3 MB more, and more to hand to the graphics card in the one frame it is raised).
- Making it, on a worker: 0.5 s, 0.4 before. At the start of a new game only the bare hill is made: 0.10 s, 0.43 before.
- Shader: one small sum more a pixel.

## Strangers

Two, shown near and far without being told which. Both: the same island ("98% sure"), 3 to 4 of 10 different; the old far shape 7 of 10,
"melted wax draped over the hill", no village. They pointed at a smooth red dome for the tree and at trees too thin: both mended after, and not shown to them again.

## Not seen here

No Unity ran: these are the bench's pictures, by the game's own shaders. The smoke is not in them. The files a build ships for a quick first start are named by
the build's code, so `node tools/make/island-files.mjs` must be run on each platform's new build.

## For whoever takes it

- It holds look/1709-homes-fall-and-palms, and with it home's cut leaves and home's grain, none of which stack/1224-after had: 28 files were in conflict. The stack itself is merged in at acbda5e32.
  Both lines had a `KitGrain`; the towns' keeps the name, home's is `HomeGrain`. The village's kit pieces are laid with it before they are put together
  (`KitTogether`), so fewer of them share a draw: not counted here.
- The lint has nine errors, all from that merge: counts over what `inside-known.txt` and `browser-first.txt` hold, which are the curator's to raise.
