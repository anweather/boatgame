# Water Rendering in Far Cry 5

- **Link:** https://youtu.be/4oDtGnQNCx4
- **Channel:** GDC Festival of Gaming (555k followers); the speakers are Branislav Grujic, 3D team lead programmer at
  Ubisoft Toronto, and Cristian Cutocheras of AMD's developer technology group, at GDC 2018.
- **Numbers:** 56,088 views, 1,091 likes, 114 comments, 49 min, put up 2019-12-26.
- **Why picked:** the fresh-water theme had five notes, none of them a studio's own talk on drawing rivers, lakes and
  waterfalls in play; the earlier notes read how rivers are laid out (Sapiens, Devote), how they look (a GTA VI fan
  analysis), deltas and springs. This one is the studio that shipped a world of fast rivers, rapids and 50 waterfalls
  saying how it drew them. Two earlier notes passed it over for a later run (the land and sea themes); nobody read it.
- **Tags:** stream-beds, waterfalls, lakes, streams

## What it teaches

**Why they rebuilt it (1:01 to 3:05).** Their earlier games drew all water as flat planes with a scrolling normal map,
placed by hand sector by sector, and every waterfall and its joins to the river were made by hand and broke whenever
the ground changed. Montana's fast, sloped rivers and rapids could not be done that way. So they wanted water that
slopes, joins itself up, and is remade when the ground changes.

**Placed by a line, made by a button (5:06 to 7:57).** An artist drops points for a lake, or draws a line for a river
with a width and a depth at each point; the line digs the ground under it, and one button makes the water, its bed's
materials (rocks, moss, dirt matched to the ground round it) and its joins to the next water body (in Houdini). A
waterfall is a line and the same button. A river's foam is driven by its depth and width at that spot (7:20), and
follows round rocks.

**One question for the water level (3:20 to 4:40).** The whole engine asks one function for the water's height and its
flow direction at a point. Everything the GPU does with the flow is copied on the CPU, so a floating thing is carried
by the same flow the eye sees.

**The flow map, baked once (21:10 to 22:55).** Foam is a noise texture moved along a flow map, read at two phases half a
cycle apart so it does not pulse. Where foam shows comes from a signed distance to the shore and to the rocks, mixed
with splash foam. The flow map itself is made offline for the whole world by a flood fill from source to mouth; a plain
flood fill reaches some cells too soon, so the distance to the banks and rocks steers it round corners and stones. It
is kept at two sizes: a fine one streamed in near the player and a coarse one for the whole world.

**Water types, not colours (24:35 to 25:05).** Artists stopped picking a water colour; they pick a water type, a red,
green and blue scattering number with a muddiness (turbidity), from a table (clear, muddy, the sea), and the light is
worked out from that. Two rivers of different types meeting blend over a set distance (about 6 m) instead of meeting at
a seam (23:27, 45:22).

**The drawing (8:37 to 20:00, 41:00 to 46:30).** Low-poly water bodies are tessellated in screen space in 32 by 32 pixel
tiles, only where water shows; small waves are nine layers of noise near and three far; a wider field of view in the
water's own pass stops the surface clipping against a camera at the waterline; normals are filtered to stop glints
sparkling. Writing the water's depth meant keeping two depth buffers, "a lot of bugs". Budget 2 ms, 1.3 ms with async
compute. AMD's half of the talk (25:50 to 40:50) is on half precision in shaders saving registers (25% faster for the
water's lighting pass).

## Against ours

- **Behind:** our stream's water runs one way down its ribbon at one speed (a scroll along its length), white by how
  steep it is alone; Far Cry 5's flows round its rocks and banks by a baked flow map, and its white comes from depth,
  width and the distance to rocks and shore. Our own test of a parting map round the stones (#1152) worked at no cost
  but showed round nothing, because the white over the whole steep width buries it; Far Cry's foam by distance to the
  rock is the answer to that test's second step.
- **Behind:** our stream's water is near opaque, a dark colour with the sky's reflection, the same everywhere; theirs
  is a water type (clear, muddy) that shows its bed in the shallows and blends where two waters meet. A clear spring
  stream and a muddy delta look the same in ours.
- **Behind:** a made island's river is cut at one width and depth from source to mouth (#1485); theirs is a line with
  a width and depth at each point that digs its own bed and dresses it.
- **Level:** our pool under the falls already moves its foam outward from the fall's foot at two phases half a cycle
  apart, the same trick as their flow map in a circle, and our waterfall (sheet, ropes, mist, rainbow, roar) is beyond
  what the talk shows of theirs.
- **Level:** like their one water-level question, our sea answers height for every floater; but nothing floats down
  our streams yet, so a flow on the CPU has nothing to carry.
- **Not for us:** screen-space tessellation and the two depth buffers are for a first-person world of 600 water bodies;
  our streams are a few ribbons on an island, and the sea has its own drawing. Half precision is a craft question, kept
  for a profiling run that finds a register-bound shader.
- **Lakes:** none in ours (#1119); their lake is points dropped by hand, ours would be a hollow filled to its spill
  point, which suits a world made from numbers better.

## Experiments

None filed: the open pile is large, and the talk's best ideas are already open. It speaks to:

- #1152 (the stream parting round its stones): Far Cry 5's foam placed by distance to the rocks and the banks, not by
  slope, is the second step that test's verdict asks for.
- #1485 (a river's cross-section changing down its length): their river is a line with a width and a depth at each
  point that digs its own bed, and its foam follows that width and depth.
- #1131 (a foam ring where the water meets a rock or a pile): their foam comes from a signed distance to every rock and
  shore, the same field that steers the flow, on rivers and lakes as on the sea.
