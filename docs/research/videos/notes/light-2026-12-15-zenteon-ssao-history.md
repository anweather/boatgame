# Light: "SSAO, \"Close Enough\" since 2007 | A Brief History" (Zenteon)

- **Link:** https://youtu.be/g4or1fDadqk
- **Channel:** Zenteon (8,440 followers), a graphics programmer who writes ReShade shaders (GI, AO) and explains them.
- **Numbers:** 98,677 views, 5,799 likes (5.9%, very high), 356 comments; 10:42; 2025-07-14.
- **Why this one:** the light theme's one note so far (Ghost of Tsushima) was tonemapping, sky light and bounce, and
  today's light work is the tone curve (#1113), the night round a fire (X42) and the sun-to-shade balance (#1136). Ambient
  occlusion is a question none of them asks, and we run it on every frame. A new channel, and the best liked of the
  searches by far. Searches: "eye adaptation auto exposure game rendering" (Unreal how-to-turn-it-off videos only),
  "ambient occlusion explained games GTAO", "global illumination open world GDC light probes", "physically based exposure
  game lighting talk". Also seen and left: Unreal Fest 2024's "You're Probably Lighting Wrong: Physically Based Lighting
  in UE5" (nlbJwMoj1Dg, 32k, 43:40; exposure and real light levels, close to #1136's question), Zenteon's "Global
  Illumination for Poor People" (dmdyqzelBIY, 124k; a ReShade GI devlog), GDC's "Marvel's Spider-Man: Procedural
  Lighting Tools" (HnguuY9IRro, 20k).
- **Tags:** ambient-occlusion, sun-shadows, indoor-light

## What it teaches

- **What ambient occlusion is for (4:56 to 5:50).** In the rendering equation, keep only two parts: does a ray from
  this point in this direction reach the sky (1) or hit something (0), and the cosine (light from straight above
  counts more than light at a grazing angle). AO is that integral over the hemisphere; it has a physical answer, a
  ray-traced reference, and a method is good as far as it matches it. Raising its contrast "for artistic purposes" (an
  exponent on the result) is, in his words, just wrong.
- **Crytek's SSAO, 2007 (1:20 to 2:10).** Points in a sphere round the pixel, counted by how many lie behind the depth
  buffer. Crevices dark, but edges bright and flat faces grey.
- **The hemisphere and the cosine (2:10 to 2:44).** With the normals, sample a hemisphere over the surface (flat faces
  no longer shaded), and with a cosine spread (points above weigh more). Better, but slow and too dark in places.
- **HBAO, 2008 (2:44 to 3:30).** March across the screen in slices, keep the highest horizon angle, work the AO out
  from it: every sample counts, not only the ones that hit. Full of trig, half resolution, flickered.
- **Alchemy AO / scalable ambient obscurance, "HBAO+" (3:30 to 4:55).** A few lines: points round the pixel through
  one formula, averaged. Cheap and low-noise, used until recently, but it under-occludes, worst at a large radius, so
  intensity and contrast sliders were added to push it back by eye.
- **GTAO, Activision 2018 (6:08 to 7:44).** HBAO with the costly maths moved out of the inner loop (once a slice), the
  cosine of the normal counted, and a heuristic so thin things (foliage) don't over-occlude; with TAA's motion vectors,
  accumulated over frames. It matches a ray-traced reference in some cases; now the standard.
- **Visibility bitmasks, 2023 (7:44 to 9:50).** Like GTAO, but each slice keeps up to 32 directions as the bits of one
  integer and marks which are hidden, at about GTAO's cost. Horizon methods treat the depth buffer as infinitely thick,
  so everything in front of a far background throws a dark halo on it, hidden by a distance falloff that breaks the
  physics; with bits, each surface has a thickness (thin, growing a little with distance), and the halo goes. The
  cosine is put back by warping the bits. "Pretty much state of the art" for the AO operator itself.

## Against ours

- **Behind: the ground does not read the occlusion at all.** URP's AO pass runs every frame on the PC
  (`unity/Assets/Settings/PC_Renderer.asset`, `ScreenSpaceAmbientOcclusion`), and the land and the cliffs are drawn into
  the normals prepass it reads, but only the shaders built on URP's Lit read its result (`Kit`, `Sail`, `Palm`,
  `PalmStand`, `TestGround`). `Land.shader` lights its shade as `SampleSH(n) * (1 - palmShade.g)` and `Grass.shader`
  the same, so at a hut's foot on an island, under a beached boat's edge or round a rock in the grass the ground is as
  bright in the sky's light as open sand; the wall gets its half of the crease and the ground not. The home village has
  its own baked contact shade (C150), the cliffs their baked openness (`CliffRock`'s `open`), the forest's trees their
  foot light, so it is the rest of the islands' ground. On screen, things would sit on the ground in overcast and in
  shade. Experiment #1145.
- **Behind: our AO operator is the generation he calls "close enough".** We use URP 17's feature as it comes: blue
  noise, normals, radius 0.3 m, intensity 0.4, direct lighting 0.25, medium samples. URP's SSAO is, as far as I know
  from its source (not read in this run: no Library in the worktree), an Alchemy-style estimator with a fixed contrast,
  the family he says under-occludes at larger radii and is then tuned by eye. A 30 cm radius catches a seam, not the
  shade under a rail, a thwart, a hut's raised floor or between a hull and the dock. Unity's URP has no GTAO (HDRP
  does). Experiment #1146 asks whether a bitmask AO comes closer to a reference at the same cost.
- **Level: what AO is for.** We already keep large-scale sky occlusion out of the screen pass, baked by place: a
  building's rooms dimmer away from the door (`KitIndoors.hlsl`, C66), the cliffs' openness, the village's contact
  shade, the trees' foot. That is the "visibility" half done the world-space way, which the video names as the better
  but costlier class (VXAO, distance-field AO).
- **Level: the sun's own contact shadows.** C150 sharpened the cascades so an eave or a post throws a crisp shadow near
  its foot and judged screen-space contact shadows not needed (`unity/docs/sky-and-light.md`, "The sun's shadows
  near"). AO is the sky's part of that crease, not the sun's.
- **Not for us: a ReShade layer.** His shaders run over any game's depth buffer as an injector; ours would be a URP
  renderer feature writing the same texture Lit reads.

## Experiments

- #1145: the island's ground and grass read the screen's AO on their sky light (S).
- #1146: URP's AO against a visibility-bitmask AO and a many-ray reference, by picture difference and cost (M).
