# Light: "How to Light a Landscape" (James Gurney)

- **Link:** https://youtu.be/a_2D93x9pVU
- **Channel:** James Gurney (581,000 followers), the painter and illustrator who wrote "Color and Light"; he paints
  outdoors and explains light as he goes.
- **Numbers:** 109,641 views, 6,064 likes (5.5%, very high), 192 comments; 15:28; 2021-09-10.
- **Why this one:** the light theme's three notes are tonemapping and sky light (Ghost of Tsushima), ambient occlusion
  (Zenteon) and a night lit for film (Faucher); none asks how light falls by day under cloud: an overcast day lit
  evenly, and the patches of sun a broken sky lays across a landscape. That bears on the storms built yesterday, and on
  the far view from the deck and the hill. A painter's eye, not an engine's, from a channel no note has read, and the
  best liked of what the searches found. He paints on an overcast day and invents the sun patch, saying how. Searches:
  "overcast lighting explained painting", "storm lighting game environment" (casino and asset trailers), "rain wet
  surfaces rendering games" (asset trailers), "lighting overcast vs sunny scene 3d", "James Gurney atmospheric
  perspective", "crepuscular rays explained god rays", "painting stormy seascape light". Also seen and left: Amit
  Patpatia's "How to setup Real Overcast Lighting using Atmosphere in Unreal Engine 5.5" (ODLvok6BTgI, 31k, 3.5%,
  26:45; the engine's settings), Marco Bucci's "Understanding Shadow Colors (Ambient Light Part 2)" (gwLQ0cDb4cE,
  1.57M, 5.2%; the shade's colour, which C149 already answered), SciShow's "The Science of Sunbeams" (KNYd5PV77hs, 334k;
  rays, done by B62 and B68).
- **Tags:** cloud-shadows

## What it teaches

Most of its 15 minutes is the painting and viewers' questions; the teaching is in the first two minutes and a few
lines after.

- **Overcast light is even (0:52 to 1:10).** A high layer of thin stratus diffuses the sun, so the scene has no direct
  light; "if I want any kind of direct or dramatic light, I'm going to have to invent it". An evenly lit scene, all
  sun or all overcast, is the painter's problem to solve.
- **Choose where the light falls (1:10 to 2:10, 2:14 to 2:35).** Russian painters lit only the foreground and led the
  eye back through shadow; Bierstadt lit one area, the middle, dark in front and behind, or moved it to one side and
  darkened toward the other; or the whole front lies in shadow, "leading the viewer back through space to some precious
  light in the very far distance". Each is the sun through a gap in the cloud (5:46 to 5:58: "as if there's an opening
  in the clouds letting direct sunlight through").
- **Carlson's four planes (4:16 to 4:50).** From John Carlson's "Elementary Principles of Landscape Painting": under the
  sky's light, the sky is lightest, then the ground (flat, facing the sky), then the far slopes, and the trees (upright)
  darkest, darkest at their base and lighter going up. Far darks are lighter than near ones, "a little bit of air
  between me and that far row of trees" (5:05 to 5:20).
- **An overcast sky still varies (7:04 to 7:30).** Brighter where the sun tries to peek through or the mist thins,
  darker at a cloud's base "or where the rain is coming". Not pure white.
- **A lit patch: raise everything in it by the same step (8:48 to 9:04).** The grass and the road both raised "to the
  same degree when they come into the light", and the edge between light and shade a gradient.
- **The edge is wide, and the rest must be dark (12:17 to 12:45).** On a landscape the change from fully lit to shade
  "can take up to as much as a city block"; and to make the spot look lit he darkens everything round it (8:23 to 8:30,
  12:35 to 12:45).

## Against ours

- **Behind: under a thick deck the sun is dimmed, never put out, and keeps a sharp shadow.** The clouds' shadow from
  above stops at 0.2 of the sun (`CloudPass.shader`, the "Shadow" pass, `max(exp(-depth * _CloudDensity * 0.45), 0.2)`)
  and the weather dims it further (`Sky.cs`, `Feel`, `sunFelt`: overcast to 0.7, the middle veil to 0.35, stratus to
  0.4, a storm's dark to 0.3), but the sun's shadow map keeps its edge (4096, soft shadows high, C150). So on the
  overcast day he paints, ours would still lay a faint sharp shadow from a sun nobody sees. How faint against the
  sky's light is not measured. The pieces his overcast needs are in: open shade lit by the sky above (C149,
  `SkyAmbient.Below`), the ground's shade at things' feet (X46, #1145). Experiment #1298.
- **Behind: past 4.5 km everything is lit as the boat is.** The clouds' shadows are one map 9 km across round the eye
  (`Sky.cs`, `shadowSpan` 9000, 256 texels); past it `CloudShadow.hlsl` falls back to the light at the eye
  (`_CloudShadowHere`). A far island (`FarIsland.shader` reads only `CloudShadow`) is in sun or shade as the boat is,
  whatever is over it, and a field of fair cumulus casts no patches on the far sea. His "precious light in the very far
  distance" cannot happen. The far sea is half done: `Sea.shader` reads the weather's map by place (`Weather`, 1 km
  texels), so a storm's ground is darker than the sea beyond it (up to 3 times, `shade`), and B138's sun's way lights
  the water under a gap at a low sun. Experiment #1299.
- **Level: the edge of a lit patch.** His "city block" of gradient: our clouds' shadows are 35 m texels read through a
  cubic B-spline (`CloudShadowRead`, F33), the cloud's own soft edge on top, so a shadow's edge on the water is about
  100 m wide.
- **Level: Carlson's planes.** Open shade takes its light from the sky above, the haze below the horizon counted at
  0.15 (C149), so the ground facing the sky is lighter than a wall, and the ground's shade darkens the foot of things
  (X46); far darks are lifted by the haze (`Air`).
- **Level: the overcast sky varies.** The deck's density varies by place (B137, `DeckHeavyAt`), a storm's base is
  darker and its rain shaft greyer (B122), the sun breaks under a deck's edge at a low sun (B138).
- **Not for us: inventing the light.** He moves the sun patch where the picture needs it; ours falls where the seed's
  clouds are, which is the point (D2: nothing out of sight decides it). What we can take is that the patches must show
  at all distances, which #1299 asks.

## Experiments

- #1298: the sun put out under a thick overcast deck, the light all from the sky, measured and pictured (S).
- #1299: the clouds' shadows and the weather's light reaching the far sea and the far islands (M).
