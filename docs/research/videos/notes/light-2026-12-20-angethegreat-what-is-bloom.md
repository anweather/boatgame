# Light: "What is bloom? (And how is it simulated?)" (AngeTheGreat)

- **Link:** https://youtu.be/QWqb5Gewbx8
- **Channel:** AngeTheGreat (225,000 followers), an engineer who writes physics simulations (engines, light) and
  explains them with his own tools.
- **Numbers:** 96,085 views, 7,605 likes (7.9%, very high), 242 comments; 12:36; 2021-07-11.
- **Why this one:** the light theme's four notes are tonemapping (Ghost of Tsushima), ambient occlusion (Zenteon), a
  night lit for film (Faucher) and light under cloud (Gurney); none reads the glow round bright lights, which the theme
  names (bloom) and the game draws on every frame (X36). This is the best liked of the searches by far, from a channel
  no note has read, and it explains what the glow is in the eye, not one engine's knobs. Searches: "bloom rendering
  explained games", "bloom post processing talk", "physically based camera exposure lighting game".
- **Read beside it (short, same question):** SimonDev, "How Big Budget AAA Games Render Bloom",
  https://youtu.be/ml-5OGZC7vE, 130,096 views, 7,001 likes (5.4%), 13:23, 2023-01-23: how games make it, from the 2000s
  threshold-and-blur to Call of Duty's (2014, now Unity's) and Unreal's. SimonDev's channel was read once before (clouds).
  Also seen and left: The Cherno's "Bloom." (tI70-HIc5ro, 128k, 26 min, one engine's code), Unreal Fest 2024's "You're
  Probably Lighting Wrong" (nlbJwMoj1Dg, left before by the Zenteon note), Never fStop's exposure lesson (r33iwr0nrjU,
  1.7M, a photographer's camera settings).
- **Tags:** glow, tone-curve, moonlight

## What it teaches

This note added the tag `glow` to the light area of `../ontology.json`: nothing named the glow round bright lights.

**AngeTheGreat: what the glow is.**

- **Not overflowing receptors (1:09 to 2:15).** Only old CCD camcorders leak, and only up and down; bloom spreads every
  way in every eye and sensor, so it is something else.
- **Light bends at the opening (2:20 to 4:30).** A wave through a gap spreads into rings (water through a gap in a
  wall). Light through a camera's aperture or the eye's pupil does the same, and the pattern on the sensor or retina is
  the 2D Fourier transform of the opening's shape.
- **The shape decides the pattern (8:01 to 8:50).** A seven-bladed aperture gives a fourteen-armed star, an even count
  fewer arms; his own photograph matches.
- **All the colours (9:08 to 9:36).** One wavelength gives one pattern; longer waves give a larger one, so summing the
  visible spectrum gives coloured fringes.
- **Always there, seen only when bright (9:57 to 10:40).** The picture convolved with the pattern only looks a touch
  softer (the limit of what a lens resolves); raise the brightness and the glow "appears to be growing" though the
  pattern is the same: most of its energy is at the centre and the arms show only when the light is very bright. No
  threshold.
- **The eye (10:47 to 11:20).** With a pupil-like aperture, a bright point light becomes fine radial needles with
  coloured artefacts, "pretty similar to what I see when I look at a bright point source".
- **A dirty lens (11:22 to 11:53)** makes the glare broad and blotchy; the name is Fraunhofer diffraction.

**SimonDev: how games draw it.**

- **The old way (0:39 to 5:40):** pick the bright parts by a threshold, shrink, blur (box or Gaussian, two passes of one
  direction each), add back on top. With 8-bit colour a threshold cannot tell a white object from a glowing hot one, the
  source of the mid-2000s haze.
- **Kawase (6:21 to 7:10):** a few bilinear taps a pass at growing offsets gives a wide Gaussian cheaply; the root of
  what came after.
- **Call of Duty 2014, now Unity's (7:10 to 9:10):** no threshold, since the picture is full range; a chain of halvings
  with a 13-tap weighted filter (a luminance-weighted average on the first to keep one bright pixel from flickering),
  then back up with a tent filter, each level summed in, and the result blended (lerp) with the picture: subtle, "more as
  a glow rather than a weird haze".
- **Unreal (9:11 to 10:13):** the same chain with a blur size and tint a level, for an artist's control.
- **Convolution bloom (10:13 to 13:00):** the picture times a drawn kernel in Fourier space, any shape (stars,
  streaks); costly, but the physical answer of AngeTheGreat's video.

## Against ours

- **Behind: the glow cannot tell a bright light from a blinding one.** Our tone curve runs before the glow
  (`ToneCurveFeature`, "a screen pass ... before the post-processing"; `GlowShown`), so URP's bloom sees a picture
  already held under white, and its threshold is `ToneCurve.GlowFrom` (0.96, where the curve puts 1.2). A torch at 1.5
  times white and the sun at hundreds of times white both arrive between 0.96 and 1.0: the glow's size and strength
  barely differ. This is the fault SimonDev names in the old threshold, by a different road. On screen: the sun's halo,
  a fire's and a torch's look alike, and the eye cannot judge a light by its glow. Experiment #1465. (A smaller thing
  seen in passing: `ToneCurve.shader`'s top line says it runs "after the glow", the C# and the topic doc say before.)
- **Ahead: what glows.** Only what is past white glows (`GlowLook`), so a white cloud or sunlit sail stays clean; the
  sinking sun's disc blooms into its glare in the sky's own shader (`SinkingSun`, `LowSunBloom`), and a fire's glow in
  fog is drawn by the village shader with the fog's reach (`GlowAt`, `GlowReach`). Neither video's games have a glow
  that changes with the air.
- **Level: the method.** URP's bloom is the chain of halvings and back up that SimonDev describes (six steps,
  `MostSteps`; a quarter-size start), the modern family; ours adds it on top (URP's `scatter`) where Call of Duty blends.
- **Behind: no eye's glare round a point light at night.** A fire or torch far off is a dot and a soft blur; the eye's
  needles and coloured ring (AngeTheGreat, 10:47) are what make a far light at night read as a light. For a game where
  a crew may steer for a village's fire by night, that is play, not polish. Experiment #1466.
- **Not for us: lens dirt and the camera's aperture star.** Our view is a sailor's eye, not a camera; a dirty lens or a
  seven-bladed star would be a camera's (D2's honesty of signs: nothing between the eye and the world). The eye's own
  glare is ours to take (#1466).
- **Not for us: convolution bloom by Fourier transform each frame.** The physical answer, but a full-screen FFT a frame
  is too dear for what it adds; a stamped glare at a few bright points (#1466) gets the eye's look for the lights that
  matter.

## Experiments

- #1465: the glow drawn from the light before the tone curve, so its reach follows brightness: sun, fire, torch (S).
- #1466: the eye's glare (needles and a faint coloured ring) round a far fire or torch at night, found from farther (M).
