# D20. The sea and the horizon are drawn from the world, not from the screen (2026-11-22)

**Status:** Accepted (the user, 2026-11-22, on the audit: "I want to have their reflections based on the world and
the horizon based on the world and not what the camera sees." "Bending the sea is the right path because then we
can do cool things later like oddly shaped worlds." "Seeing through the water is a screen read I think that that
is fine.")

- **Decision:** what the sea shows of the far view and of things mirrored in it is worked out from the world (the
  eye, the clock, the seed, the weather, the things themselves), never read back from the picture the camera has
  already drawn.
- **The far field has one owner:** the air (`Air`, `AirInPlay`, `Air.hlsl`). One function gives the far haze's
  colour for a direction; the sky, the sea's far edge, far islands, far rain, fog walls and storms all ask it. One
  function gives the horizon's dip. No far shader works out a far colour for itself.
- **The sea is bent by the world's shape,** in the drawing only: it asks the shape (`IWorldShape`) how far the
  surface drops at a distance and never assumes a sphere, so a world of another shape is a new shape and not a new
  sea. A new game's world bends as one of 2,000 km radius (the horizon 2.8 km from the deck). The boats, the waves'
  sums and the sailed world stay as they are.
- **Reflections:** the sky from the sky itself; far islands and storms from the far field's own shapes; near things
  (docks, boats, players, animals) from a small second view of the world mirrored in the sea's level, read at a spot
  pushed by each wave's tilt and blurred by the water's roughness.
- **The one screen read left:** seeing down through near water to the hull, the seabed and the reef. Only the
  near-water part of the sea may read the screen, and lint holds that.
- **Layers:** every piece of drawing code is near, middle, far or sky (`tools/layers.txt`). Far and sky read nothing
  of near or middle. Each is pictured and checked alone.
- **Height:** the far view is right for an eye up to 500 m; above that a simpler level of detail made for height
  takes over (later).
- **Why:** the audit of 2026-11-22 (`docs/studies/audit-2026-11-22/report.md`) found one cause under the black wave
  shapes, the grey band and the muddy horizon behind a near thing: a flat sea under a round sky, the gap filled by a
  copy of the screen. Seven tasks patched it and none removed it.
- **Built by:** F01 to F10 (the far field), F11 to F14 (reflections), F15 to F22 (detail at a distance), checked by
  T52 to T54 (the build's own pictures and the horizon's rules).
- **As built (2026-11-22, F02, F05, F04, F06):** the far haze is a ring of 128 bearings filled on the CPU from the
  sky's own sums (`FarHaze`, core), read by `Air.hlsl`'s `FarHaze`; its mean is the fog colour, and `unity_FogColor` is
  read in no shader but `Air.hlsl`. The bend is `Air.hlsl`'s `WorldDrop` (the shape's numbers, `_WorldShape`; in C#
  `IWorldShape.Drop`), written once (lint, `tools/lib/far.mjs`); the sea, the islands' ground, trees, grass, reef and
  palms take it; URP's Lit things do not. No far or sky shader reads the screen (lint); the sea's own screen reads
  left are the near water's and the calm water's reflections (F11 to F14).
- **As built (2026-11-22, F24, F25, F26):** far clouds, storm towers and the sky's rain melt toward `FarHaze` on their
  bearing (the night's glow in it) and are drawn down to the horizon; the far haze and the sky's shaders share one table
  of numbers (`SkySums`, its HLSL made from it, lint holding it); near land greys toward the haze on its own bearing.
  The air is spread down to the world's horizon inside the air's own sum, the sun's disc drawn where the sun is.
