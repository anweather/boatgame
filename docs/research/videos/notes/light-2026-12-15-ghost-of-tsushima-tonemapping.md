# Light: "Real-Time Samurai Cinema: Lighting, Atmosphere, and Tonemapping in Ghost of Tsushima" (Jasmin Patry)

- **Link:** https://youtu.be/GOee6lcEbWg
- **Channel:** SIGGRAPH Advances in Real-Time Rendering (9,630 followers), the course's own upload of its 2021 talks.
- **Numbers:** 17,144 views, 410 likes, 4 comments; 59:28; 2021-10-30.
- **Why this one:** a studio's own talk (Sucker Punch's lead rendering engineer) on an open-world game with an island,
  a coast, a sky that drives all its light, a continuous day and dynamic weather: our case. The last `sky` run named it
  for this theme. 17k for an hour-long course talk is high. Searches: "tonemapping games", "real time shadows cascaded
  shadow maps GDC", "global illumination games explained", "aerial perspective rendering", "tone mapping explained
  game rendering ACES AgX", "open world lighting GDC talk".
- **Read beside it (short, same question):** runevision (Rune Skovbo Johansen), "Tone mapping investigation / tool
  showcase / rant", https://youtu.be/k1dJGVgCB7c, 14,701 views, 370 likes, 14:00, 2026-09-03: a Unity developer of an
  outdoor game measuring Unity's tone curves against his sky. Also seen and left: Digital Foundry's "Global
  Illumination" explainer (yEkryaaAsBU, 144k, 5.8% likes), AI Angel's "How Games are HACKING Color Theory"
  (j68UW21Nx6g, 493k; tonemapping for Unreal, mostly a pitch for a paid preset, its one teaching point the Granger
  rainbow test chart, 5:44), and "Rendering Assassin's Creed Shadows" (yj5pYktC3X8, GDC 2025, 30k).
- **Tags:** tone-curve, exposure, shade-and-bounce, haze, indoor-light

## What it teaches

- **Ambient from the sky, shut out where the sky is hidden (4:25 to 7:00).** A grid of probes over the island (12.5 m
  apart, at 1.5, 10 and 30 m up) stores in spherical harmonics (SH) how much sky each point sees, captured offline;
  at run time it is multiplied by the sky's own SH, so ambient follows the time and the weather but stays dark in a
  doorway. Villages get denser probe meshes.
- **Sky light bounced (7:10 to 8:45).** The same capture lit by a uniform white sky gives "bounce sky visibility";
  times the average sky colour, it adds the sky's light thrown off nearby things (yellow from autumn leaves).
- **Sun bounce, cheaply (8:46 to 10:57).** Most bounced sun comes off the ground or a wall, so they mirror the sun's
  direction in an imaginary ground plane and wall plane, put those directions in SH, scale by the sun's colour after
  cloud shadow, and add it. "It makes quite a dramatic difference"; inside the temple it "warms it up nicely".
- **A directionality boost (11:30 to 12:00).** Quadratic SH light looks flat; a 25% push toward its strongest
  direction gives normal maps back their relief.
- **Leaks through thin walls (13:40 to 15:40).** Probes marked inside or outside, surfaces given an "interior mask"
  weight (shader value, vertex colour or a decal), the probe weights re-normalised by it. Cheap and authored.
- **Reflection probes relit (16:15 to 23:20).** Cube maps of albedo, normal and depth relit one a frame; shadowing by
  tracing in the cube's own depth; a horizon-occlusion term so bumps' backs don't glow; roughness corrected for
  parallax.
- **The air lights everything (23:50 to 26:30).** Their sky tables (Bruneton, Elek, Yusov, with multiple scattering)
  also light clouds, haze and fog particles, through parallel "irradiance" tables, Mie light shadowed and Rayleigh
  light occluded. Multiple scattering changes sunrise and sunset most.
- **A colour space for the air (26:30 to 28:45).** Rayleigh scattering worked out in three spectral primaries fitted
  to the true spectrum, not in Rec.709 RGB; closer to spectral rendering, and "reduce[s] the greenish hue" at sunrise.
- **Clouds' phase blended by depth (30:00 to 31:40).** A Henyey-Greenstein lerped from back to forward scattering by
  the product of the transmittance to the sun and the step's own; the back lobe times 2.16. Silver linings and dark
  edges "without the use of [the] powdered sugar heuristic".
- **Haze in a froxel grid (31:40 to 38:20).** 128 by 64 by 64 over 100 km; storing light divided by opacity and
  recomputing the analytic density per pixel removes banding along the water at the horizon; tricubic sampling.
- **Exposure from illuminance, not from the picture (40:50 to 41:55).** So artists' albedos stop drifting dark.
- **Local tonemapping (42:00 to 48:20).** Up to 10 EV between rooms and outdoors; a bilateral grid (64 by 32 by 64,
  0.25 ms on a PS4) lowers the overall contrast while keeping local detail, blended 40/60 with a wide Gaussian to stop
  ringing on clouds and soft shadows. Keeps the sky's colour where a global curve would grey it.
- **Per-channel tonemapping bends colours (48:27 to 50:58).** Tone-mapping each channel on its own sends saturated
  colours to cyan, magenta and yellow: "the saturated yellow at sunset and specular highlight". They tonemap in ACEScg
  instead, with the red primary moved from x 0.713 to 0.75 because ACEScg still bent reds to yellow; the art director
  "really disliked how sunsets tended towards this yellow".
- **White balance as the grade (50:58 to 53:20).** Artists pick the colour white should become; a Von Kries
  chromatic adaptation in Bradford LMS, folded into the tonemapping matrix, free.
- **Night that reads as night (53:20 to 59:00).** The Purkinje shift (Cao et al.): rods taking over at low light,
  modelled as a shift in opponent colour space, three lines of shader. Dark blues of water and sky brighten and go
  bluer at 0.05 lux, and the player can still see.
- **From runevision:** clipping changes colour, a golden-orange sunset clips to yellow (1:15 to 1:45); Unity's ACES
  and the AgX variants grey and darken a blue sky, and no common curve ever reaches a bright saturated cyan (2:30 to
  7:00, 10:10 to 11:40); a curve that keeps hue keeps the sky but makes the sunrise flat, and he has no answer yet
  (12:48 to 14:00). His tool's overlays (clipped share, brightness change, saturation change, hue change) are the
  measure to borrow.

## Against ours

- **Behind: tonemapping.** We have none. The camera runs no post-processing (`docs/design/studies/fire-rendering.md`,
  checked; the 2026-11-22 audit's pipeline, step 8), the PC pipeline keeps HDR but grades in LDR
  (`m_ColorGradingMode: 0`), so every channel is cut at 1.0 on its own: the worst case of the talk's 48:27 slide. It
  shows already: `unity/docs/sky-and-light.md` says the low sun's glare "is itself near the screen's limit in red and
  green, so a disc brighter than it reads pale gold, not deep orange", and the ice wall needed its own shoulder
  (`IceShoulder`, `Far/Shaders/IceFace.hlsl`) to stop clipping white. Shaders work round the missing curve one by one.
  The fire's work (X36, #1096) may turn URP's tonemapping on with its glow; which curve, judged on sky and sea, is
  experiment #1113.
- **Behind: sun bounce.** Shade is lit by the sky's SH alone (`SkyAmbient`, "The shade's colour" in
  `sky-and-light.md`), with the haze below the horizon counted at 0.15; only the cliffs have a hand term for light off
  the sea (`Bounce`, `unity/docs/islands-and-land.md`). A white beach throws no warmth under a hut's eaves or onto a beached
  hull. The talk's mirrored-plane lobe is a few lines in `SkyAmbient`: experiment #1114.
- **Behind, by hand: sky shut out indoors.** Our rooms are "a shade darker" by their material (`KitMesh.Sheltered`,
  `ShelteredShade`, `unity/docs/building-kit.md`) and by their walls' shadows, not by the sky they can't see. Ghost's
  interior mask is the same idea done in the light rather than the paint. Not filed: the hand version holds while
  rooms are few and near; worth one if the cities' rooms read wrong.
- **Level: exposure.** `Sky.cs` brightens dim skies by `adapt`, the square root of the noon horizon's light over the
  horizon's light now (1 to 8 times), from the sky's light, not the picture: the same choice as the talk's
  illuminance-based exposure, simpler.
- **Level: night.** Ours tints moonlight blue by hand (`MoonTint` 0.62, 0.74, 1) and adds a faint blue night glow
  (`NightGlow`); the Purkinje shift is the principled version and also lifts the darkest blues. Not filed: our nights
  are lit by the moon and stars for steering, and the hand tint reads; a later run on night may take it up.
- **Level: clouds and the air lit by the same tables.** Our clouds and haze read the air's transmittance and
  multiple-scattering tables (`SkyCommon.hlsl`, `SunAt`, `Air.hlsl`), as theirs do. Their phase blend by depth is a
  second way to the dark edges of experiment #1108; added there as a comment.
- **Ahead, for us: haze without a grid.** Our haze is worked out per pixel from analytic sums on the pixel's bearing
  (`Air.hlsl`, F25's one colour on each bearing), so the banding along the water at the horizon their froxel grid
  fought can't arise; we have no light shafts through haze from local lights, which the open sea rarely needs.
- **Not for us now: relit reflection probes, horizon occlusion, parallax-corrected roughness.** Built for many
  glossy interiors; our water's reflection is its own sky picture (`Sky.cs`'s probe), and our rooms are few.
- **Not for us now: local tonemapping.** It answers a 10 EV gap between dark rooms and outdoors; at sea it matters
  less. If a global curve (#1113) greys the sky, it is the next thing to try.
- **Not for us now: an LMS colour space for Rayleigh.** Belongs to the `sky` theme; worth checking whether our
  sunrises go greenish before trying it (left for a `sky` run).

## Experiments

- #1113: which tone curve keeps a low sun orange and the sky and sea their hue, where now each channel is cut at 1.0
  (with runevision's overlays as the measure).
- #1114: sunlight thrown back off the ground and the sea, one more SH lobe in the shade's light.
- A comment on #1108 (clouds' dark edges): Ghost's phase blend as a second way, no powder term.
