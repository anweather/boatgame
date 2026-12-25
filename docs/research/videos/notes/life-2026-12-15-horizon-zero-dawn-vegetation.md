# Between Tech and Art: The Vegetation of Horizon Zero Dawn

- **Link:** https://youtu.be/wavnKZNSYqU
- **Channel:** GDC (Gilbert Sanders, principal artist, Guerrilla Games), 555k followers
- **Numbers:** 176,026 views, 4,440 likes, 196 comments, 58 min, uploaded 2020-02-06
- **Why picked:** the best received of the theme's searches (boids, procedural trees, fish schooling, foliage
  wind): a studio's own talk at 176k, high for a GDC talk, on plants moving in the wind and lit, which is most of what
  the islands' life shows. The other candidates were God of War's wind and vegetation (105k), Ghost of Tsushima's wind
  (41k) and The Witcher 4's foliage (71k); the boids and fish videos were tutorials, nearer to what we already have.
- **Tags:** plant-sway, leaves-light, plant-colour

## What it teaches

- **One wind field for everything (8:00 to 10:00).** A compute pass at the start of each frame simulates the wind's
  force on four kinds of spring (trees, plants, grass, and banners and tarps), into 3D textures centred on the camera
  in cascades, finer near. Every shader samples it; the weather drives it by blending fields made for 0, 10, 20 and
  30 m/s (56:00).
- **Three levels of motion stored in the vertex colours (11:00 to 15:00).** From GPU Gems 3: the whole plant bends by
  its height (stiffer at the foot); branches by blue (distance back to the trunk), each offset in time by an index in
  green; leaves by red (distance to their branch), moved by a small 3D noise drifted through the object. Alpha holds
  baked ambient occlusion. Five numbers per asset were enough: stiffness, branch bend (along the wind), sway (across
  it), lift (up and down), and a ramp so one kind (the aspen) moves earlier at low wind.
- **Grass that never stands still (16:00 to 20:00).** The wind sampled at the clump's centre bends it by height, but
  80% of its motion is ambient: two slow waves tracing a figure eight, and a small wave along the normals, so it never
  leans one way for long. The cards tilt away from a camera looking down, and each vertex is pushed onto the
  terrain's height so a 1.5 m clump neither floats nor sinks.
- **Alpha-tested leaves made cheap (21:00 to 28:00).** A depth-only pass with the alpha test first, then the lit pass
  with a plain depth compare: it halved the cost. Mip maps whose coverage is kept by a histogram (an offline tool)
  replaced resizing the alpha in the shader, saving 2% of the frame on shadows. Grass textures small enough for the
  cache.
- **Normals and colour (29:00 to 34:00).** A canopy's normals transferred from a smooth surface around it, and never
  facing away from the camera, so cards don't read as cards. All plants, rocks and ground coloured from 64 strips of
  colour picked by world data where each thing stands (one sample an object, a vertex for grass), laid over a grey
  albedo.
- **Light through leaves (34:00 to 36:00).** Translucency from a thickness map, scattering locked, and the scattered
  light boosted past physical for the game's look.
- **Making and shadows (36:00 to 48:00).** Build the lowest level of detail first and add detail only while it holds
  up in game. Shadow maps pick a plant's level as if it stood at a fixed distance in each cascade (5 m, 25 m), so
  shadows don't pop; shadow casters are their own cheaper meshes (two against six visual levels), the far one neither
  alpha-tested nor animated.
- **Placement (6:30, 51:00).** Placement is deterministic and data-driven: density maps multiplied from world data
  (slope, water, roads), rules made by one artist and painted by the rest. The speaker's wish: rotate trees by the
  data, so they overhang a river.

## Against ours

- **Ahead: the wind is the sail's wind.** Ours moves palms, trees and grass by the same wind and gusts the sail feels
  (`_SeaWind`, `GrassGust`, the squall's front in `GrassWind.hlsl`), and the grass's bands run down that wind, so a
  gust can be seen coming across a slope before it reaches the boat: a sign to read (D2). HZD's field is richer in
  space but is only for looks.
- **Ahead: the wind's strength by level.** `SwayPlan` gives a ladder from calm to hurricane: still in a calm, the trunks
  bent over and every frond streaming to leeward in a gale (`SwaySwept`), each tree in its own phase. HZD scales one
  motion by the wind's strength.
- **Level: motion data per vertex.** Ours carries each vertex's share of the trunk's bend, how far out along its frond,
  its phase and its length (uv3), and a frond's crown (uv4), much as HZD's vertex colours do. We have the trunk and
  the frond or leaf clump; a forest tree has no separate branch level, which hardly shows on our palms.
- **Level: a pale underside.** Ours flicks a leaf's pale underside over in strong wind (`_LeafFlash`, `_Undersides`),
  which the talk does not have; HZD's normals trick is not needed, our leaves being geometry.
- **Level: placement from numbers.** Ours places plants from the island's plan by zones (`FloraZones`, `Seeded`),
  deterministic as theirs; their wish (trees leaning over the water) is one we could try one day.
- **Behind: no light through leaves.** `ForestTree.shader` lights a leaf by the sun on its face and the sky, and
  `Palm.shader` is URP's Lit: with the sun behind a palm its fronds go dark. The flora study asks for the glow
  ("banana leaves, young taro and ti glow when the sun is behind them"). Experiment #1122.
- **Behind: colour from the ground.** HZD picks a plant's colour from the world's data where it stands; ours turns the
  hue and brightness within the kind's range by a hash of the place (`_Tint`, `FloraPalette.ShaderTint`), so a kind is
  the same green on the wet windward slope and the dry lee, where the flora study says the two sides differ across one
  ridge. Experiment #1123.
- **Behind, small: baked shade in a crown.** HZD bakes ambient occlusion into each vertex; ours darkens only by height
  near the ground (`_FootLight`, `under`), so the inside of a crown is as lit as its rim. Not filed: it would come with
  #1122's pictures, if a crown reads flat there.
- **Not measured: shadows.** HZD's fixed shadow level per cascade and cheaper shadow meshes fix popping and cost; ours
  casts with the same swayed mesh and cross-fades levels by a dither (`TreeLevels`, `StandIn.hlsl`). No popping or
  shadow cost has been reported, so nothing filed.
- **Not for us: alpha-tested cards.** The depth prepass, the coverage-kept mips and the cache-sized textures are for
  alpha-tested leaves and grass cards; ours are opaque geometry and shells of grass on the ground, so the problem
  doesn't arise.
- **Not for us: grass that never stops.** Our grass is still in a calm, by design: the wind it shows is the wind the
  boat feels, and a meadow moving in no wind would be a false sign.

## Experiments

- #1122: would sunlight through leaves and fronds when the sun is behind them make the plants read as living? (S)
- #1123: should a plant's green come from where it stands (wet windward, dry lee, salt edge), a sign of where the rain
  falls? (M)
