# Clouds: "Creating vast skyscapes using volumetric clouds" (Daniel Elliot Jones, NZGDC 23)

- **Link:** https://youtu.be/FYs8mihcuYY
- **Channel:** New Zealand Game Developers Association (NZGDA), 1.3k followers; the conference's own upload of a talk
  by a technical artist on Fortnite's team. No note had read this channel.
- **Numbers:** 2,421 views, 82 likes (3.4%), 2 comments; 50:09; 2023-10-20.
- **Why this one:** clouds had five notes, tied fewest with most themes, and first of them in the table's order. The
  five read how AAA clouds are lit (SimonDev), the kinds and a storm's life (the weather service, a storm chaser) and
  clouds from the weather (X-Plane, 2kliksphilip). None was a maker's talk on how a cloud's *shape* is sculpted. This
  is a conference talk by someone who builds them, well liked for its kind (3.4%), on how a cloud's density is carved:
  coverage, height ramps, erosion, warping, layers, distance fields, skipping empty air, and cards past the trace.
  Three searches ("volumetric clouds real time talk", "Nubis clouds Horizon Schneider", "cloud rendering game GDC").
  Left: Sebastian Lague's "Coding Adventure: Clouds" (4QOcCGI6xOU, 1.4M, but its channel is read already, for smoke,
  and it is a hobby build of the same method), Ghislain Girardot's sky flow map (2EnBx8YRaL4, left by two notes already, painted
  skies), SIGGRAPH 2019's "Advances" (a re-upload) and Bonkahe's Godot plugin (one more tutorial of the same method).
- **Tags:** cloud-drawing, cloud-kinds, seeing-the-wind

## What it teaches

- **A cloud is a density read at each step of a march (2:09 to 3:10).** Every pixel marches up from the layer's base
  to its top; at each step the material says how much cloud is there, and the engine does the light. Everything else
  in the talk is how to write that one number.
- **Gaps by remapping, not contrast (8:56 to 9:25, 23:08 to 24:32).** A 3D noise alone gives an overcast grey; cutting
  it with a hard contrast opens gaps but with hard edges. Remapping a chosen band of the noise to 0..1 keeps the values
  between as a ramp, so edges stay soft, and the band can move with the weather in play.
- **Real units get you close (10:07 to 10:36).** He put in a real cloud's water, about half a gram a cubic metre, and
  the picture landed in the right ballpark without tuning.
- **Soften the base with the layer's own height (10:48 to 13:02).** A 0..1 ramp from base to top, bent by a power
  curve, multiplied over the density takes off the flat cut where the texture meets the layer's floor.
- **Measure the world for the heights (13:39 to 15:45).** He found the cloud base by walking out, seeing clouds touch
  a range, and reading the range's height off a map (800 m); then re-fitted the noise's scale and the shadow's trace
  length to the thinner layer.
- **Erode the edges with a finer noise (15:58 to 17:06).** A second noise at its own scale is taken off the shape, so
  the big cloud and its detail are sized apart.
- **Flat clouds cheaply (17:18 to 19:06).** On weak hardware a 2D texture projected down, with a rounded fall-off at top
  and bottom (a centred ramp, absolute, one minus, squared), stands in for a 3D shape.
- **Warp, don't only erode (19:18 to 22:57).** Push the point by a vector noise before reading the shape, borrowed
  from advecting a fluid: instead of holes, the edge is pulled into curly wisps. A small, weak warp gives wisps; a
  broad, strong one gives brush-stroke clouds; a warp up and down by a smooth 2D noise gives rolling tops.
- **The air's scattering finishes the look (24:45 to 26:57).** The atmosphere's haze (Mie) ties a soft overcast to the
  clouds; its colour scattering (Rayleigh) gives the evening; a low sun is dimmed by the long path.
- **Several kinds in one layer (27:13 to 30:35).** The one 0..1 height is cut into bands by remapping, a kind of cloud
  in each, composited by adding or taking the larger; the very high thin ones are best a flat texture on the sky.
- **Distance fields for shapes (32:41 to 35:45).** Store the distance to a cloud's surface, not its density; remap the
  distance to density, and the band's width is the edge's softness, which can grow and shrink without a new texture.
- **Skip empty air (35:45 to 39:13).** A cheap first guess (inside or outside the distance field) tells the march
  where cloud may be: long strides through clear air, the full material only inside.
- **Fizz from too few steps (39:58 to 42:23).** Few steps jittered over frames fizz; more steps, or lower contrast,
  hide it; fit the step distance to the game's scale.
- **Cards past the trace (42:40 to 44:05).** Trace only so far, and fill the horizon with flat cards whose height map
  is shadowed from the sun's way, matched in colour to the near clouds.
- **Advice (44:05 to 46:31).** Vary softness and edge detail across the sky, never the same everywhere; keep reads
  few, and dependent reads (a warp then a read) small for the cache; most of the look is one good texture; go out and
  look at clouds.
- **A tornado (49:01 to 49:37).** A cone-shaped distance field twisted as it rises, reading an animated noise.

## Against ours

- **Ahead: clouds to the horizon, made by the weather.** Ours are traced all the way to the horizon (steps of 30 m
  overhead to 400 m far off, strides over empty air, half resolution, one pixel in four a frame, `CloudFeature`), so
  there is no seam where a card begins, and a far tower is the same cloud that comes overhead. Where his clouds stand
  is a texture an artist places; ours are the weather's (`Sky.Region`), the same for every player.
- **Ahead: coverage from the air's damp.** His remap of a noise band, moved by gameplay, is our footprints cut by how
  damp the air is (`Footprints`, damp joins cells into a deck with cracks), ramped from 1 in the middle to 0 at the rim.
- **Level: the envelope is a distance field.** Ours already is what he builds with distance fields: a cloud's
  envelope is how far inside it a point is from its rim, top and base, and noise is taken off it (Nubis's value
  erosion), so the heart stays whole and the edge softness is a ramp width (`BaseSoft`, `TallSoftSide`).
- **Level: base softened, detail eroded at its own scale.** Our base curls and softens over `BaseCurl`/`BaseSoft`;
  the detail noise (600 m and 150 m) erodes the outside and fades with distance.
- **Level: skipping empty air.** The march strides 2.5 steps at a time after 4 empty ones, at most 250 m (B194); the
  shadow march reads the four layers' heights only.
- **Level: real-unit density.** Our `_CloudDensity` (0.03 a metre times a density near 1 to 2) is 30 to 60 a
  kilometre, near a cumulus's real extinction for his half gram a cubic metre.
- **Level: kinds in bands of the layer, cirrus flat.** Heaps, deck, rain sheet, the middle layer and anvil share the
  march by height; the cirrus and veils are drawn per pixel on the sky, as he advises.
- **Behind: no warp of the edge.** Our large warp only moves where footprints stand, and the deck has its push; the
  detail that carves a heap's edge is read unwarped, so an edge is billows, never wisps or a sheared, wind-torn
  outline, in a calm and a gale alike. Experiment #1531 (wind-torn heaps in a blow).
- **Behind (for storms): edge softness doesn't vary with age.** His advice to vary softness over the sky, and the
  distance field's band, fit #1140's question (a dying tower softening); added to #1140 as a comment, not a new one.
- **Not for us: cards past the trace, Houdini-baked shapes.** Our trace reaches the horizon already, and shapes baked
  in a tool are not made from numbers in the game (D22's modules, the seed's world).
- **Not for us now: a tornado.** A waterspout would be the sea's form of his twisted cone; no task asks for one.

## Experiments

- #1531: would heaped clouds' edges torn into wisps streaming downwind in a strong wind let a crew read a rising wind
  from the heaps? (S)
- #1140 (open, commented): softening a dying storm tower by widening the distance-to-density band.
